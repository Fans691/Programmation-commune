-- hey
-- ============================================================
-- VIDAGE : MOUVEMENTS ET RECETTES DE LA COMMUNE (pour tester proprement)
--
-- VIDE  : les actes enregistres (registre : naissances, certificats, mariages... = recettes du budget),
--         leurs details, participants, mentions marginales, et les MOUVEMENTS.
-- GARDE : les TYPES D'ACTES et leurs prix, communes, fokontany, logements, personnes, menus, utilisateurs.
--
-- Flexible :
--   * les tables liees aux actes sont trouvees automatiquement (cles etrangeres vers ACTE_CIVIL) :
--     un nouveau type d'acte avec sa table de detail est vide sans modifier ce script ;
--   * parametres ci-dessous : une seule commune, a partir d'une date, simulation (rien n'est efface) ;
--   * les actes lies a ceux qui sont vides suivent (bulletin -> naissance, divorce -> mariage,
--     demenagement rattache -> mariage) : jamais d'acte orphelin.
--
-- Les personnes gardent leur etat actuel (logement, date de deces, CIN) : seul l'historique disparait
-- (la situation matrimoniale, calculee depuis les actes de mariage, repasse a Celibataire ;
--  les adresses (table ADRESSE) sont recalculees : une periode ouverte dans le logement actuel).
-- Rejouable. Lancer : sqlplus -s -L UTILISATEUR/MOTDEPASSE@localhost:1521/ORCL @vidage.sql
-- ============================================================

SET SERVEROUTPUT ON SIZE 100000
SET SQLBLANKLINES ON
SET DEFINE OFF
SET FEEDBACK OFF

DECLARE
    -- ===================== PARAMETRES (a modifier) =====================
    p_commune    VARCHAR2(100) := NULL;   -- NULL = toutes ; sinon ID ou nom de la commune (ex. 'Ambohidratrimo')
    p_depuis     VARCHAR2(10)  := NULL;   -- NULL = toutes les dates ; sinon 'JJ/MM/AAAA' (actes a partir de cette date)
    p_simulation BOOLEAN       := FALSE;  -- TRUE = compte seulement, puis annule (ROLLBACK)
    -- ===================================================================

    ids SYS.ODCIVARCHAR2LIST;
    n   NUMBER;
BEGIN
    -- 1. actes choisis + leurs actes principaux, puis tout ce qui en depend (actes lies et rattaches)
    SELECT DISTINCT a.ID BULK COLLECT INTO ids
    FROM ACTE_CIVIL a
    START WITH a.ID IN (
        SELECT NVL(x.ID_ACTE_PRINCIPAL, x.ID)
        FROM ACTE_CIVIL x
        LEFT JOIN COMMUNE c ON c.ID = x.ID_COMMUNE
        WHERE (p_commune IS NULL OR x.ID_COMMUNE = p_commune OR UPPER(c.NOM) = UPPER(p_commune))
          AND (p_depuis IS NULL OR x.DATE_ACTE >= TO_DATE(p_depuis, 'DD/MM/YYYY')))
    CONNECT BY NOCYCLE PRIOR a.ID IN (a.ID_ACTE_LIE, a.ID_ACTE_PRINCIPAL);

    DBMS_OUTPUT.PUT_LINE('Actes a vider : ' || ids.COUNT
        || ' (commune : ' || NVL(p_commune, 'toutes') || ', depuis : ' || NVL(p_depuis, 'toujours') || ')');

    -- 2. toutes les tables qui referencent ACTE_CIVIL (details, participants, mentions, mouvements...)
    FOR fk IN (SELECT c.TABLE_NAME, cc.COLUMN_NAME
               FROM USER_CONSTRAINTS c
               JOIN USER_CONSTRAINTS p ON p.CONSTRAINT_NAME = c.R_CONSTRAINT_NAME
               JOIN USER_CONS_COLUMNS cc ON cc.CONSTRAINT_NAME = c.CONSTRAINT_NAME
               WHERE c.CONSTRAINT_TYPE = 'R' AND p.TABLE_NAME = 'ACTE_CIVIL' AND c.TABLE_NAME <> 'ACTE_CIVIL'
               ORDER BY c.TABLE_NAME, cc.COLUMN_NAME) LOOP
        EXECUTE IMMEDIATE 'DELETE FROM ' || fk.TABLE_NAME || ' WHERE ' || fk.COLUMN_NAME
                          || ' IN (SELECT COLUMN_VALUE FROM TABLE(:ids))' USING ids;
        n := SQL%ROWCOUNT;
        IF n > 0 THEN DBMS_OUTPUT.PUT_LINE('  ' || RPAD(fk.TABLE_NAME || '.' || fk.COLUMN_NAME, 40) || n); END IF;
    END LOOP;

    -- 3. mouvements sans acte, seulement quand on vide tout
    IF p_commune IS NULL AND p_depuis IS NULL THEN
        DELETE FROM MOUVEMENT;
        n := SQL%ROWCOUNT;
        IF n > 0 THEN DBMS_OUTPUT.PUT_LINE('  ' || RPAD('MOUVEMENT (sans acte)', 40) || n); END IF;
    END IF;

    -- 4. les actes eux-memes (une seule instruction : les liens entre actes du lot sont controles a la fin)
    DELETE FROM ACTE_CIVIL WHERE ID IN (SELECT COLUMN_VALUE FROM TABLE(ids));
    DBMS_OUTPUT.PUT_LINE('  ' || RPAD('ACTE_CIVIL', 40) || SQL%ROWCOUNT);

    -- 5. adresses des personnes (table ADRESSE) recalculees depuis les mouvements restants
    --    (sans mouvement : une periode ouverte dans le logement actuel, sans date de debut)
    DELETE FROM ADRESSE WHERE ID_LOGEMENT IS NOT NULL;
    INSERT INTO ADRESSE (ID, IDPERSONNE, ID_LOGEMENT, ADRESSE, DATE_DEBUT, DATE_FIN, MOTIF_ENTREE, ID_ACTE, ETAT)
    SELECT 'ADR' || LPAD(GETSEQ_ADRESSE, 6, '0'), IDPERSONNE, ID_LOGEMENT, ADRESSE, DATE_DEBUT, DATE_FIN, MOTIF_ENTREE, ID_ACTE, ETAT
    FROM ADRESSE_CALCUL;
    DBMS_OUTPUT.PUT_LINE('  ' || RPAD('ADRESSE (recalculee)', 40) || SQL%ROWCOUNT);

    SELECT COUNT(*) INTO n FROM ACTE_CIVIL;  DBMS_OUTPUT.PUT_LINE('Reste : ' || n || ' acte(s) enregistre(s)');
    SELECT COUNT(*) INTO n FROM MOUVEMENT;   DBMS_OUTPUT.PUT_LINE('Reste : ' || n || ' mouvement(s)');
    SELECT COUNT(*) INTO n FROM TYPE_ACTE;   DBMS_OUTPUT.PUT_LINE('Garde : ' || n || ' type(s) d acte (prix)');
    SELECT COUNT(*) INTO n FROM COMMUNE;     DBMS_OUTPUT.PUT_LINE('Garde : ' || n || ' commune(s)');
    SELECT COUNT(*) INTO n FROM LOGEMENT;    DBMS_OUTPUT.PUT_LINE('Garde : ' || n || ' logement(s)');
    SELECT COUNT(*) INTO n FROM PERSONNE;    DBMS_OUTPUT.PUT_LINE('Garde : ' || n || ' personne(s)');

    IF p_simulation THEN
        ROLLBACK;
        DBMS_OUTPUT.PUT_LINE('SIMULATION : rien n a ete efface (ROLLBACK).');
    ELSE
        COMMIT;
        DBMS_OUTPUT.PUT_LINE('Vidage termine (COMMIT).');
    END IF;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        DBMS_OUTPUT.PUT_LINE('ERREUR, rien n a ete efface : ' || SQLERRM);
END;
/

EXIT

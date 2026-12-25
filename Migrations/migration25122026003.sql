-- ============================================================
-- MIGRATION 25/12/2026 n°003 : NOUVELLE CAISSE
--
--   * Chaque commune garde sa propre caisse, creee avec elle et a son nom : « Caisse Commune Antananarivo » (migration 002).
--     C'est la premiere caisse de la commune (plus petit ID) : elle recoit les actes payes.
--   * D'autres caisses peuvent s'ajouter a cote (page « Nouvelle caisse ») : especes, compte bancaire ou mobile money.
--     La migration 002 n'acceptait qu'une seule caisse en especes par commune : cette limite disparait.
--
-- Script REJOUABLE ; il donne aussi sa caisse a une commune qui n'en a pas (commune ajoutee directement en base, DataTest).
-- Prerequis : migrations 25122026001 et 25122026002, a ne plus rejouer apres celle-ci.
-- ============================================================

SET SQLBLANKLINES ON
SET DEFINE OFF

-- ============================================================
-- 1. STRUCTURE
-- ============================================================
DECLARE
    PROCEDURE ddl(p_sql VARCHAR2) IS
    BEGIN
        EXECUTE IMMEDIATE p_sql;
    EXCEPTION
        WHEN OTHERS THEN
            -- deja fait : contrainte deja la (-2261, -2264), index ou contrainte deja supprime (-1418, -2443)
            IF SQLCODE NOT IN (-2261, -2264, -1418, -2443) THEN RAISE; END IF;
    END;

    -- Colonne ajoutee en trois temps : ajoutee d'un coup avec DEFAULT ... NOT NULL, Oracle 11.2 lit parfois sa valeur
    -- par defaut a la place de la vraie (vues avec GROUP BY).
    PROCEDURE colonne(p_nom VARCHAR2, p_type VARCHAR2, p_defaut VARCHAR2) IS
        n NUMBER;
    BEGIN
        SELECT COUNT(*) INTO n FROM USER_TAB_COLUMNS WHERE TABLE_NAME = 'CAISSE_COMMUNE' AND COLUMN_NAME = p_nom;
        IF n > 0 THEN RETURN; END IF;
        EXECUTE IMMEDIATE 'ALTER TABLE CAISSE_COMMUNE ADD (' || p_nom || ' ' || p_type || ')';
        EXECUTE IMMEDIATE 'UPDATE CAISSE_COMMUNE SET ' || p_nom || ' = ' || p_defaut;
        EXECUTE IMMEDIATE 'ALTER TABLE CAISSE_COMMUNE MODIFY (' || p_nom || ' DEFAULT ' || p_defaut || ' NOT NULL)';
    END;
BEGIN
    -- plusieurs caisses en especes par commune
    ddl('ALTER TABLE CAISSE_COMMUNE DROP CONSTRAINT UQ_CSE_COMMUNE');
    ddl('DROP INDEX UQ_CSE_COMMUNE');

    -- type et statut d'une caisse, un nom par caisse de la commune, virement entre caisses (remis s'ils manquent)
    colonne('TYPE_CAISSE', 'VARCHAR2(20)', '''ESPECES''');
    colonne('ACTIF', 'NUMBER(1)', '1');
    ddl('ALTER TABLE CAISSE_COMMUNE ADD CONSTRAINT CK_CSE_TYPE CHECK (TYPE_CAISSE IN (''ESPECES'', ''BANQUE'', ''MOBILE_MONEY''))');
    ddl('ALTER TABLE CAISSE_COMMUNE ADD CONSTRAINT CK_CSE_ACTIF CHECK (ACTIF IN (0, 1))');
    ddl('ALTER TABLE CAISSE_COMMUNE ADD CONSTRAINT UQ_CSE_NOM UNIQUE (ID_COMMUNE, NOM)');
    ddl('ALTER TABLE CAISSE_MOUVEMENT DROP CONSTRAINT CK_CMV_NATURE');
    ddl('ALTER TABLE CAISSE_MOUVEMENT ADD CONSTRAINT CK_CMV_NATURE CHECK (
               (NATURE = ''VENTE'' AND ID_FACTURE_CLIENT IS NOT NULL)
            OR (NATURE = ''ACHAT'' AND ID_FACTURE_ACHAT IS NOT NULL)
            OR (NATURE IN (''AUTRE'', ''VIREMENT'') AND ID_FACTURE_CLIENT IS NULL AND ID_FACTURE_ACHAT IS NULL))');
END;
/

-- ============================================================
-- 2. LA CAISSE D'UNE COMMUNE QUI N'EN A PAS
-- ============================================================
INSERT INTO CAISSE_COMMUNE (ID, NOM, ID_COMMUNE, TYPE_CAISSE, SOLDE_INITIAL, ACTIF)
SELECT 'CSE' || LPAD(GETSEQ_CAISSE_COMMUNE, 6, '0'), 'Caisse Commune ' || co.NOM, co.ID, 'ESPECES', 0, 1
FROM COMMUNE co
WHERE NOT EXISTS (SELECT 1 FROM CAISSE_COMMUNE c WHERE c.ID_COMMUNE = co.ID);

COMMIT;

-- ============================================================
-- 3. VUES
-- ============================================================

-- Toutes les entrees et sorties d'argent : mouvements de caisse, et actes payes (dans la premiere caisse de leur commune, la sienne).
-- Un mouvement annule reste visible, sans effet (ENTREE et SORTIE a 0).
CREATE OR REPLACE VIEW TRESORERIE_JOURNAL AS
SELECT m.ID, m.ID_CAISSE, c.NOM AS NOM_CAISSE, c.ID_COMMUNE, co.NOM AS NOM_COMMUNE, m.DATE_MOUVEMENT,
       EXTRACT(YEAR FROM m.DATE_MOUVEMENT) AS ANNEE, EXTRACT(MONTH FROM m.DATE_MOUVEMENT) AS MOIS,
       m.SENS, m.NATURE,
       CASE m.NATURE WHEN 'VENTE' THEN 'Vente' WHEN 'ACHAT' THEN 'Achat' WHEN 'VIREMENT' THEN 'Virement' ELSE 'Autre' END AS NATURE_LIB,
       m.MONTANT,
       CASE WHEN m.ETAT = 11 AND m.SENS = 'ENTREE' THEN m.MONTANT ELSE 0 END AS ENTREE,
       CASE WHEN m.ETAT = 11 AND m.SENS = 'SORTIE' THEN m.MONTANT ELSE 0 END AS SORTIE,
       m.MODE_PAIEMENT,
       CASE m.MODE_PAIEMENT WHEN 'CHEQUE' THEN TO_CHAR(UNISTR('Ch\00E8que')) WHEN 'VIREMENT' THEN 'Virement' WHEN 'MOBILE_MONEY' THEN 'Mobile money'
                            WHEN 'AVOIR' THEN 'Avoir' ELSE TO_CHAR(UNISTR('Esp\00E8ces')) END AS MODE_LIB,
       m.REFERENCE, m.LIBELLE, m.ID_FACTURE_CLIENT, m.ID_FACTURE_ACHAT, m.ID_MOUVEMENT_LIE, CAST(NULL AS VARCHAR2(36)) AS ID_ACTE, m.ETAT,
       CASE m.ETAT WHEN 0 THEN TO_CHAR(UNISTR('Annul\00E9')) ELSE TO_CHAR(UNISTR('Valid\00E9')) END AS ETAT_LIB
FROM CAISSE_MOUVEMENT m
JOIN CAISSE_COMMUNE c ON c.ID = m.ID_CAISSE
JOIN COMMUNE co ON co.ID = c.ID_COMMUNE
UNION ALL
SELECT a.ID, c.ID, c.NOM, a.ID_COMMUNE, a.NOM_COMMUNE, a.DATE_ACTE, a.ANNEE, a.MOIS,
       'ENTREE', 'ACTE', 'Acte', a.MONTANT, a.MONTANT, 0, 'ESPECES', TO_CHAR(UNISTR('Esp\00E8ces')),
       NULL, a.NOM_TYPE || ' ' || a.NUMERO_REGISTRE || ' - ' || a.NOM_DEMANDEUR, NULL, NULL, NULL, a.ID, 11, TO_CHAR(UNISTR('Valid\00E9'))
FROM RECETTE_ACTE a
LEFT JOIN (SELECT ID_COMMUNE, MIN(ID) AS ID, MIN(NOM) KEEP (DENSE_RANK FIRST ORDER BY ID) AS NOM
           FROM CAISSE_COMMUNE GROUP BY ID_COMMUNE) c ON c.ID_COMMUNE = a.ID_COMMUNE
WHERE a.MONTANT > 0;

-- NOM_SOLDE (listes deroulantes) : « Caisse Commune Antananarivo (solde 24 000 Ar) » ;
-- la commune est ajoutee devant un nom qui ne la dit pas : « Antananarivo - Caisse du marche (solde 0 Ar) »
CREATE OR REPLACE VIEW CAISSE_COMMUNE_LIB AS
SELECT x.ID, x.NOM, x.ID_COMMUNE, x.TYPE_CAISSE, x.SOLDE_INITIAL, x.ACTIF, x.NOM_COMMUNE,
       CASE x.TYPE_CAISSE WHEN 'BANQUE' THEN 'Compte bancaire' WHEN 'MOBILE_MONEY' THEN 'Mobile money' ELSE TO_CHAR(UNISTR('Esp\00E8ces')) END AS TYPE_LIB,
       CASE x.ACTIF WHEN 1 THEN 'Active' ELSE TO_CHAR(UNISTR('Ferm\00E9e')) END AS ACTIF_LIB,
       x.ENTREES, x.SORTIES, x.SOLDE,
       CASE WHEN INSTR(x.NOM, x.NOM_COMMUNE) = 0 THEN x.NOM_COMMUNE || ' - ' END || x.NOM
         || ' (solde ' || TO_CHAR(x.SOLDE, 'FM999G999G999G999G990', 'NLS_NUMERIC_CHARACTERS='', ''') || ' Ar)' AS NOM_SOLDE
FROM (SELECT c.ID, c.NOM, c.ID_COMMUNE, c.TYPE_CAISSE, c.SOLDE_INITIAL, c.ACTIF, co.NOM AS NOM_COMMUNE,
             NVL(j.ENTREES, 0) AS ENTREES, NVL(j.SORTIES, 0) AS SORTIES,
             c.SOLDE_INITIAL + NVL(j.ENTREES, 0) - NVL(j.SORTIES, 0) AS SOLDE
      FROM CAISSE_COMMUNE c
      JOIN COMMUNE co ON co.ID = c.ID_COMMUNE
      LEFT JOIN (SELECT ID_CAISSE, SUM(ENTREE) AS ENTREES, SUM(SORTIE) AS SORTIES
                 FROM TRESORERIE_JOURNAL GROUP BY ID_CAISSE) j ON j.ID_CAISSE = c.ID) x;

-- ============================================================
-- 4. MENU « Virement entre caisses » (remis s'il manque)
-- ============================================================
INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
SELECT 'MENDYNTRESORCOM05', 'Virement entre caisses', 'swap_horiz', 'module.jsp?but=tresorerie/virement-saisie.jsp', 4, 2, 'MENDYNTRESORCOM01'
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM MENUDYNAMIQUE WHERE ID = 'MENDYNTRESORCOM05');

COMMIT;

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

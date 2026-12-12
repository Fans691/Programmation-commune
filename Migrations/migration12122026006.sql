-- ============================================================
-- MIGRATION 12/12/2026 n°006 : MARIAGE (QUI REJOINT QUI) + ACTES RATTACHES + EN-TETE DES ACTES
--   * ACTE_CIVIL.ID_ACTE_PRINCIPAL : acte rattache a un autre, paye / valide / annule / supprime avec lui
--     (le demenagement de l'epoux qui rejoint l'autre est rattache a l'acte de mariage)
--   * ACTE_MARIAGE.EPOUX_REJOINT : 'TITULAIRE' (le titulaire rejoint le conjoint) ou 'CONJOINT'
--     (le conjoint rejoint le titulaire) ; le foyer = logement de l'autre epoux
--   * COMMUNE.REGION / DISTRICT / OFFICIER_ETAT_CIVIL : en-tete et signature des actes
--     (Repoblikan'i Madagasikara > Faritra > Distrika > Kaominina)
-- Script REJOUABLE. Prerequis : migrations 10122026001, 12122026002 a 005.
-- ============================================================

DECLARE
    PROCEDURE ddl(s VARCHAR2) IS
    BEGIN
        EXECUTE IMMEDIATE s;
    EXCEPTION WHEN OTHERS THEN
        -- ORA-01430 : colonne deja ajoutee ; ORA-00955 : objet existant ; ORA-01442 : deja NOT NULL
        IF SQLCODE NOT IN (-1430, -955, -1442, -2275) THEN RAISE; END IF;
    END;
BEGIN
    ddl('ALTER TABLE ACTE_CIVIL ADD (ID_ACTE_PRINCIPAL VARCHAR2(36))');
    ddl('ALTER TABLE ACTE_CIVIL ADD CONSTRAINT FK_ACTE_CIVIL_PRINCIPAL FOREIGN KEY (ID_ACTE_PRINCIPAL) REFERENCES ACTE_CIVIL(ID)');
    ddl('ALTER TABLE ACTE_MARIAGE ADD (EPOUX_REJOINT VARCHAR2(10))');
    ddl('ALTER TABLE COMMUNE ADD (REGION VARCHAR2(100))');
    ddl('ALTER TABLE COMMUNE ADD (DISTRICT VARCHAR2(100))');
    ddl('ALTER TABLE COMMUNE ADD (OFFICIER_ETAT_CIVIL VARCHAR2(150))');
END;
/

-- mariages existants : le conjoint a rejoint le titulaire (foyer = logement du titulaire, regle precedente)
UPDATE ACTE_MARIAGE m SET EPOUX_REJOINT = 'CONJOINT' WHERE EPOUX_REJOINT IS NULL;

-- communes de test : region et district (decoupage administratif de Madagascar)
UPDATE COMMUNE SET REGION = 'Analamanga', DISTRICT = 'Antananarivo Renivohitra'
 WHERE NOM = 'Antananarivo Renivohitra' AND REGION IS NULL;
UPDATE COMMUNE SET REGION = 'Analamanga', DISTRICT = 'Ambohidratrimo'
 WHERE NOM = 'Ambohidratrimo' AND REGION IS NULL;

-- description du type mariage
UPDATE TYPE_ACTE SET DESCRIPTION = 'Un homme et une femme majeurs, dont un au moins reside dans la commune. '
    || 'On choisit l epoux qui rejoint l autre : s ils n habitent pas le meme logement, un demenagement '
    || '(interne dans la meme commune, externe sinon) est cree et paye avec le mariage.'
 WHERE CODE = 'MARIAGE';

CREATE OR REPLACE VIEW COMMUNE_LIB AS
SELECT c.ID, c.NOM, c.ADRESSE, c.TELEPHONE, c.REGION, c.DISTRICT, c.OFFICIER_ETAT_CIVIL,
       (SELECT COUNT(*) FROM FOKONTANY f WHERE f.ID_COMMUNE = c.ID) AS NB_FOKONTANY
FROM COMMUNE c;

CREATE OR REPLACE VIEW ACTE_CIVIL_LIB AS
SELECT a.ID, a.NUMERO_ACTE, a.ANNEE_REGISTRE, a.ID_TYPE_ACTE, a.ID_COMMUNE, a.ID_TITULAIRE,
       a.ID_DEMANDEUR, a.ID_ACTE_LIE, a.ID_ACTE_PRINCIPAL, a.DATE_ACTE, a.MONTANT, a.ETAT, a.IDUSER, a.OBSERVATION,
       a.NUMERO_ACTE || '/' || a.ANNEE_REGISTRE AS NUMERO_REGISTRE,
       t.CODE AS CODE_TYPE,
       t.NOM AS NOM_TYPE,
       c.NOM AS NOM_COMMUNE,
       pt.NOM || NVL2(pt.PRENOM, ' ' || pt.PRENOM, '') AS NOM_TITULAIRE,
       pd.NOM || NVL2(pd.PRENOM, ' ' || pd.PRENOM, '') AS NOM_DEMANDEUR,
       CASE a.ETAT WHEN 0 THEN 'Annule' WHEN 1 THEN 'Non paye' WHEN 11 THEN 'Paye' ELSE 'Autre' END AS ETAT_LIB
FROM ACTE_CIVIL a
JOIN TYPE_ACTE t ON t.ID = a.ID_TYPE_ACTE
JOIN COMMUNE c   ON c.ID = a.ID_COMMUNE
JOIN PERSONNE pt ON pt.ID = a.ID_TITULAIRE
JOIN PERSONNE pd ON pd.ID = a.ID_DEMANDEUR;

-- PERSONNE_ACTE_LIB depend de ACTE_CIVIL_LIB : recompilee
CREATE OR REPLACE VIEW PERSONNE_ACTE_LIB AS
SELECT al.*, i.ID_PERSONNE, i.ROLE
FROM ACTE_IMPLICATION i
JOIN ACTE_CIVIL_LIB al ON al.ID = i.ID_ACTE;

-- vues invalidees par les ALTER TABLE : recompilees
BEGIN
    FOR v IN (SELECT object_name FROM user_objects WHERE object_type = 'VIEW' AND status <> 'VALID'
              AND object_name IN ('PERSONNE_LIB', 'MOUVEMENT_LIB', 'LOGEMENT_LIB', 'FOKONTANY_LIB', 'ACTE_IMPLICATION',
                                  'ACTE_PERSONNE_LIB', 'TYPE_ACTE_LIB', 'BUDGET_ACTE')) LOOP
        EXECUTE IMMEDIATE 'ALTER VIEW ' || v.object_name || ' COMPILE';
    END LOOP;
END;
/

COMMIT;

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

-- ============================================================
-- MIGRATION 12/12/2026 n°008 : FICHE PERSONNE + TABLEAU DE BORD DU BUDGET
--   * ACTE_CIVIL.ID_FOKONTANY : fokontany ou l'acte est enregistre (fige a la creation, comme le montant)
--     -> repartition des recettes par fokontany
--   * RECETTE_ACTE   : une ligne par acte PAYE (etat 11) = une entree d'argent (montant = prix applique)
--                      avec type, commune, fokontany, demandeur, beneficiaire ; source du tableau de bord
--   * HABITATION_LIB : historique des logements d'une personne, deduit des mouvements
--   * PERSONNE_LIB.STATUT : Resident / Decede / Parti / Sans logement
--   * PERSONNE_ACTE_LIB.ROLE_LIB : role lisible (Beneficiaire, Demandeur, Conjoint, Pere, Mere...)
-- Script REJOUABLE. Prerequis : migrations 12122026002 a 007.
-- ============================================================

DECLARE
    PROCEDURE ddl(s VARCHAR2) IS
    BEGIN
        EXECUTE IMMEDIATE s;
    EXCEPTION WHEN OTHERS THEN
        IF SQLCODE NOT IN (-1430, -2275) THEN RAISE; END IF;   -- colonne / contrainte deja ajoutee
    END;
BEGIN
    ddl('ALTER TABLE ACTE_CIVIL ADD (ID_FOKONTANY VARCHAR2(36))');
    ddl('ALTER TABLE ACTE_CIVIL ADD CONSTRAINT FK_ACTE_CIVIL_FOKONTANY FOREIGN KEY (ID_FOKONTANY) REFERENCES FOKONTANY(ID)');
END;
/

-- actes existants : fokontany du logement actuel du titulaire, s'il est dans la commune de l'acte
UPDATE ACTE_CIVIL a SET ID_FOKONTANY = (
    SELECT l.ID_FOKONTANY FROM PERSONNE p JOIN LOGEMENT l ON l.ID = p.ID_LOGEMENT JOIN FOKONTANY f ON f.ID = l.ID_FOKONTANY
    WHERE p.ID = a.ID_TITULAIRE AND f.ID_COMMUNE = a.ID_COMMUNE)
WHERE a.ID_FOKONTANY IS NULL;

CREATE OR REPLACE VIEW ACTE_CIVIL_LIB AS
SELECT a.ID, a.NUMERO_ACTE, a.ANNEE_REGISTRE, a.ID_TYPE_ACTE, a.ID_COMMUNE, a.ID_FOKONTANY, a.ID_TITULAIRE,
       a.ID_DEMANDEUR, a.ID_ACTE_LIE, a.ID_ACTE_PRINCIPAL, a.DATE_ACTE, a.MONTANT, a.ETAT, a.IDUSER, a.OBSERVATION,
       a.NUMERO_ACTE || '/' || a.ANNEE_REGISTRE AS NUMERO_REGISTRE,
       t.CODE AS CODE_TYPE,
       t.NOM AS NOM_TYPE,
       c.NOM AS NOM_COMMUNE,
       f.NOM AS NOM_FOKONTANY,
       pt.NOM || NVL2(pt.PRENOM, ' ' || pt.PRENOM, '') AS NOM_TITULAIRE,
       pd.NOM || NVL2(pd.PRENOM, ' ' || pd.PRENOM, '') AS NOM_DEMANDEUR,
       CASE a.ETAT WHEN 0 THEN 'Annule' WHEN 1 THEN 'Non paye' WHEN 11 THEN 'Paye' ELSE 'Autre' END AS ETAT_LIB
FROM ACTE_CIVIL a
JOIN TYPE_ACTE t ON t.ID = a.ID_TYPE_ACTE
JOIN COMMUNE c   ON c.ID = a.ID_COMMUNE
LEFT JOIN FOKONTANY f ON f.ID = a.ID_FOKONTANY
JOIN PERSONNE pt ON pt.ID = a.ID_TITULAIRE
JOIN PERSONNE pd ON pd.ID = a.ID_DEMANDEUR;

CREATE OR REPLACE VIEW PERSONNE_ACTE_LIB AS
SELECT al.*, i.ID_PERSONNE, i.ROLE,
       CASE
           WHEN i.ROLE = 'TITULAIRE' AND al.ID_DEMANDEUR = al.ID_TITULAIRE THEN 'Beneficiaire et demandeur'
           WHEN i.ROLE = 'TITULAIRE' THEN 'Beneficiaire'
           WHEN i.ROLE = 'DEMANDEUR' THEN 'Demandeur'
           WHEN i.ROLE = 'CONJOINT'  THEN 'Conjoint (beneficiaire)'
           WHEN i.ROLE = 'PERE'      THEN 'Pere'
           WHEN i.ROLE = 'MERE'      THEN 'Mere'
           ELSE INITCAP(i.ROLE)
       END AS ROLE_LIB
FROM ACTE_IMPLICATION i
JOIN ACTE_CIVIL_LIB al ON al.ID = i.ID_ACTE;

-- une ligne par entree d'argent : acte paye, au prix applique
CREATE OR REPLACE VIEW RECETTE_ACTE AS
SELECT a.ID, a.DATE_ACTE, EXTRACT(YEAR FROM a.DATE_ACTE) AS ANNEE, EXTRACT(MONTH FROM a.DATE_ACTE) AS MOIS,
       a.MONTANT, a.ID_TYPE_ACTE, t.CODE AS CODE_TYPE, t.NOM AS NOM_TYPE,
       a.ID_COMMUNE, c.NOM AS NOM_COMMUNE, a.ID_FOKONTANY, NVL(f.NOM, 'Hors fokontany') AS NOM_FOKONTANY,
       a.ID_DEMANDEUR, pd.NOM || NVL2(pd.PRENOM, ' ' || pd.PRENOM, '') AS NOM_DEMANDEUR,
       a.ID_TITULAIRE, pt.NOM || NVL2(pt.PRENOM, ' ' || pt.PRENOM, '') AS NOM_TITULAIRE,
       a.NUMERO_ACTE || '/' || a.ANNEE_REGISTRE AS NUMERO_REGISTRE
FROM ACTE_CIVIL a
JOIN TYPE_ACTE t ON t.ID = a.ID_TYPE_ACTE
JOIN COMMUNE c   ON c.ID = a.ID_COMMUNE
LEFT JOIN FOKONTANY f ON f.ID = a.ID_FOKONTANY
JOIN PERSONNE pt ON pt.ID = a.ID_TITULAIRE
JOIN PERSONNE pd ON pd.ID = a.ID_DEMANDEUR
WHERE a.ETAT = 11;

CREATE OR REPLACE VIEW PERSONNE_LIB AS
SELECT p.ID, p.NOM, p.PRENOM, p.DATE_NAISSANCE, p.LIEU_NAISSANCE, p.SEXE,
       p.NUMERO_CIN, p.NATIONALITE, p.PROFESSION, p.TELEPHONE, p.ADRESSE,
       p.ID_LOGEMENT, p.DATE_DECES,
       p.NOM || NVL2(p.PRENOM, ' ' || p.PRENOM, '') || ' (' || p.ID || ')' AS NOM_COMPLET,
       l.ADRESSE AS ADRESSE_LOGEMENT,
       l.ID_FOKONTANY,
       f.NOM AS NOM_FOKONTANY,
       f.ID_COMMUNE,
       c.NOM AS NOM_COMMUNE,
       CASE
           WHEN p.DATE_DECES IS NOT NULL THEN 'Decede'
           WHEN p.ID_LOGEMENT IS NOT NULL THEN 'Resident'
           WHEN EXISTS (SELECT 1 FROM MOUVEMENT m WHERE m.ID_PERSONNE = p.ID AND m.TYPE_MOUVEMENT = 'DEMENAGEMENT_EXTERNE'
                        AND m.ID_LOGEMENT_ARRIVEE IS NULL) THEN 'Parti (hors registre)'
           ELSE 'Sans logement'
       END AS STATUT
FROM PERSONNE p
LEFT JOIN LOGEMENT l  ON l.ID = p.ID_LOGEMENT
LEFT JOIN FOKONTANY f ON f.ID = l.ID_FOKONTANY
LEFT JOIN COMMUNE c   ON c.ID = f.ID_COMMUNE;

-- historique des logements : chaque mouvement qui fait entrer la personne dans un logement ouvre une periode,
-- le mouvement suivant qui change son logement (demenagement, depart, deces) la ferme.
-- Logement actuel sans mouvement d'entree (donnee anterieure au registre) : periode sans date de debut.
CREATE OR REPLACE VIEW HABITATION_LIB AS
SELECT h.ID, h.ID_PERSONNE, h.ID_LOGEMENT, h.DATE_DEBUT, h.DATE_FIN, h.MOTIF_ENTREE, h.ID_ACTE,
       l.ADRESSE AS ADRESSE_LOGEMENT, f.NOM AS NOM_FOKONTANY, c.NOM AS NOM_COMMUNE,
       CASE WHEN h.DATE_FIN IS NULL AND p.ID_LOGEMENT = h.ID_LOGEMENT THEN 'Actuel' ELSE 'Ancien' END AS SITUATION
FROM (
    SELECT m.ID, m.ID_PERSONNE, m.ID_LOGEMENT_ARRIVEE AS ID_LOGEMENT, m.DATE_MOUVEMENT AS DATE_DEBUT,
           LEAD(m.DATE_MOUVEMENT) OVER (PARTITION BY m.ID_PERSONNE ORDER BY m.DATE_MOUVEMENT, m.ID) AS DATE_FIN,
           m.TYPE_MOUVEMENT AS MOTIF_ENTREE, m.ID_ACTE
    FROM MOUVEMENT m
    WHERE m.ID_LOGEMENT_ARRIVEE IS NOT NULL OR m.ID_LOGEMENT_DEPART IS NOT NULL
) h
JOIN PERSONNE p  ON p.ID = h.ID_PERSONNE
JOIN LOGEMENT l  ON l.ID = h.ID_LOGEMENT
JOIN FOKONTANY f ON f.ID = l.ID_FOKONTANY
JOIN COMMUNE c   ON c.ID = f.ID_COMMUNE
UNION ALL
SELECT p.ID, p.ID, p.ID_LOGEMENT, NULL, NULL, 'AVANT LE REGISTRE', NULL,
       l.ADRESSE, f.NOM, c.NOM, 'Actuel'
FROM PERSONNE p
JOIN LOGEMENT l  ON l.ID = p.ID_LOGEMENT
JOIN FOKONTANY f ON f.ID = l.ID_FOKONTANY
JOIN COMMUNE c   ON c.ID = f.ID_COMMUNE
WHERE NOT EXISTS (SELECT 1 FROM MOUVEMENT m WHERE m.ID_PERSONNE = p.ID AND m.ID_LOGEMENT_ARRIVEE IS NOT NULL);

-- vues dependantes recompilees
BEGIN
    FOR v IN (SELECT object_name FROM user_objects WHERE object_type = 'VIEW' AND status <> 'VALID'
              AND object_name IN ('BUDGET_ACTE', 'ACTE_IMPLICATION', 'MOUVEMENT_LIB', 'LOGEMENT_LIB', 'COMMUNE_LIB')) LOOP
        EXECUTE IMMEDIATE 'ALTER VIEW ' || v.object_name || ' COMPILE';
    END LOOP;
END;
/

COMMIT;

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

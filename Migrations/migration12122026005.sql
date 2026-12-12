-- ============================================================
-- MIGRATION 12/12/2026 n°005 : VUES POUR L'AFFICHAGE (listes sans debordement)
--   * ACTE_CIVIL_LIB.ETAT_LIB raccourci : 'Non paye' / 'Paye' / 'Annule'
--   * MOUVEMENT_LIB : ADRESSE_DEPART / ADRESSE_ARRIVEE incluent fokontany et commune
--     (la liste des mouvements n'a plus besoin des colonnes commune separees)
-- Script REJOUABLE (CREATE OR REPLACE VIEW). Prerequis : migration12122026002.sql
-- ============================================================

CREATE OR REPLACE VIEW ACTE_CIVIL_LIB AS
SELECT a.ID, a.NUMERO_ACTE, a.ANNEE_REGISTRE, a.ID_TYPE_ACTE, a.ID_COMMUNE, a.ID_TITULAIRE,
       a.ID_DEMANDEUR, a.ID_ACTE_LIE, a.DATE_ACTE, a.MONTANT, a.ETAT, a.IDUSER, a.OBSERVATION,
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

CREATE OR REPLACE VIEW MOUVEMENT_LIB AS
SELECT m.ID, m.ID_PERSONNE, m.TYPE_MOUVEMENT, m.DATE_MOUVEMENT, m.ID_LOGEMENT_DEPART,
       m.ID_LOGEMENT_ARRIVEE, m.ID_ACTE, m.DESCRIPTION, m.IDUSER,
       p.NOM || NVL2(p.PRENOM, ' ' || p.PRENOM, '') AS NOM_PERSONNE,
       ld.ADRESSE || NVL2(fd.NOM, ' - ' || fd.NOM, '') || NVL2(cd.NOM, ' (' || cd.NOM || ')', '') AS ADRESSE_DEPART,
       cd.ID AS ID_COMMUNE_DEPART,
       cd.NOM AS NOM_COMMUNE_DEPART,
       la.ADRESSE || NVL2(fa.NOM, ' - ' || fa.NOM, '') || NVL2(ca.NOM, ' (' || ca.NOM || ')', '') AS ADRESSE_ARRIVEE,
       ca.ID AS ID_COMMUNE_ARRIVEE,
       ca.NOM AS NOM_COMMUNE_ARRIVEE
FROM MOUVEMENT m
JOIN PERSONNE p       ON p.ID = m.ID_PERSONNE
LEFT JOIN LOGEMENT ld  ON ld.ID = m.ID_LOGEMENT_DEPART
LEFT JOIN FOKONTANY fd ON fd.ID = ld.ID_FOKONTANY
LEFT JOIN COMMUNE cd   ON cd.ID = fd.ID_COMMUNE
LEFT JOIN LOGEMENT la  ON la.ID = m.ID_LOGEMENT_ARRIVEE
LEFT JOIN FOKONTANY fa ON fa.ID = la.ID_FOKONTANY
LEFT JOIN COMMUNE ca   ON ca.ID = fa.ID_COMMUNE;

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

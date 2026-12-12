-- ============================================================
-- MIGRATION 12/12/2026 n°009 : HISTORIQUE DES LOGEMENTS COMPLET (vue HABITATION_LIB)
--   Periodes d'habitation deduites des mouvements :
--   1. chaque mouvement qui fait entrer la personne dans un logement ouvre une periode,
--      fermee par le mouvement suivant qui change son logement (demenagement, depart, deces) ;
--   2. logement quitte par le PREMIER mouvement (sans entree enregistree avant) : periode sans date de debut
--      (logement occupe avant la tenue du registre) ;
--   3. personne sans aucun mouvement de logement : son logement actuel, sans date de debut.
-- Script REJOUABLE (CREATE OR REPLACE). Remplace la vue de migration12122026008.sql.
-- ============================================================

CREATE OR REPLACE VIEW HABITATION_LIB AS
WITH mvt AS (
    SELECT m.ID, m.ID_PERSONNE, m.ID_LOGEMENT_DEPART, m.ID_LOGEMENT_ARRIVEE, m.DATE_MOUVEMENT, m.TYPE_MOUVEMENT, m.ID_ACTE,
           LEAD(m.DATE_MOUVEMENT) OVER (PARTITION BY m.ID_PERSONNE ORDER BY m.DATE_MOUVEMENT, m.ID) AS DATE_SUIVANT,
           ROW_NUMBER() OVER (PARTITION BY m.ID_PERSONNE ORDER BY m.DATE_MOUVEMENT, m.ID) AS RANG
    FROM MOUVEMENT m
    WHERE m.ID_LOGEMENT_ARRIVEE IS NOT NULL OR m.ID_LOGEMENT_DEPART IS NOT NULL
), periode AS (
    SELECT ID, ID_PERSONNE, ID_LOGEMENT_ARRIVEE AS ID_LOGEMENT, DATE_MOUVEMENT AS DATE_DEBUT, DATE_SUIVANT AS DATE_FIN,
           TYPE_MOUVEMENT AS MOTIF_ENTREE, ID_ACTE
    FROM mvt WHERE ID_LOGEMENT_ARRIVEE IS NOT NULL
    UNION ALL
    SELECT ID || '-AVANT', ID_PERSONNE, ID_LOGEMENT_DEPART, NULL, DATE_MOUVEMENT, 'AVANT LE REGISTRE', NULL
    FROM mvt WHERE RANG = 1 AND ID_LOGEMENT_DEPART IS NOT NULL
    UNION ALL
    SELECT p.ID || '-AVANT', p.ID, p.ID_LOGEMENT, NULL, NULL, 'AVANT LE REGISTRE', NULL
    FROM PERSONNE p
    WHERE p.ID_LOGEMENT IS NOT NULL AND NOT EXISTS (SELECT 1 FROM mvt WHERE mvt.ID_PERSONNE = p.ID)
)
SELECT h.ID, h.ID_PERSONNE, h.ID_LOGEMENT, h.DATE_DEBUT, h.DATE_FIN, h.MOTIF_ENTREE, h.ID_ACTE,
       l.ADRESSE AS ADRESSE_LOGEMENT, f.NOM AS NOM_FOKONTANY, c.NOM AS NOM_COMMUNE,
       CASE WHEN h.DATE_FIN IS NULL AND p.ID_LOGEMENT = h.ID_LOGEMENT THEN 'Actuel' ELSE 'Ancien' END AS SITUATION
FROM periode h
JOIN PERSONNE p  ON p.ID = h.ID_PERSONNE
JOIN LOGEMENT l  ON l.ID = h.ID_LOGEMENT
JOIN FOKONTANY f ON f.ID = l.ID_FOKONTANY
JOIN COMMUNE c   ON c.ID = f.ID_COMMUNE;

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

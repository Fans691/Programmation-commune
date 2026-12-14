-- ============================================================
-- MIGRATION 14/12/2026 n°005 : PLUS D'ADRESSE « AVANT LE REGISTRE » (DATE DE DEBUT TOUJOURS REMPLIE)
--   Une adresse dont l'entree n'est pas connue par un mouvement (personne deja la avant ses actes)
--   commence a la DATE DE NAISSANCE de la personne (on considere qu'elle y habite depuis sa naissance),
--   jamais apres la date de fin ; motif d'entree INSTALLATION (au lieu de AVANT LE REGISTRE).
--   Personne sans date de naissance : date du premier mouvement qui la fait partir, sinon reste vide.
--   La vue ADRESSE_CALCUL change, puis les adresses du registre (ID_LOGEMENT renseigne) sont recalculees.
-- Script REJOUABLE. Prerequis : migration 14122026004.
-- ============================================================

CREATE OR REPLACE VIEW ADRESSE_CALCUL AS
WITH mvt AS (
    SELECT m.ID, m.ID_PERSONNE, m.ID_LOGEMENT_DEPART, m.ID_LOGEMENT_ARRIVEE, m.DATE_MOUVEMENT, m.TYPE_MOUVEMENT, m.ID_ACTE,
           LEAD(m.DATE_MOUVEMENT) OVER (PARTITION BY m.ID_PERSONNE ORDER BY m.DATE_MOUVEMENT, m.ID) AS DATE_SUIVANT,
           ROW_NUMBER() OVER (PARTITION BY m.ID_PERSONNE ORDER BY m.DATE_MOUVEMENT, m.ID) AS RANG
    FROM MOUVEMENT m
    WHERE m.ID_LOGEMENT_ARRIVEE IS NOT NULL OR m.ID_LOGEMENT_DEPART IS NOT NULL
), periode AS (
    -- 1. entree par un mouvement (naissance, arrivee, demenagement, nouvelle adresse...)
    SELECT mvt.ID, mvt.ID_PERSONNE, mvt.ID_LOGEMENT_ARRIVEE AS ID_LOGEMENT, mvt.DATE_MOUVEMENT AS DATE_DEBUT,
           mvt.DATE_SUIVANT AS DATE_FIN, mvt.TYPE_MOUVEMENT AS MOTIF_ENTREE, mvt.ID_ACTE
    FROM mvt WHERE mvt.ID_LOGEMENT_ARRIVEE IS NOT NULL
    UNION ALL
    -- 2. logement quitte par le premier mouvement : habite depuis la naissance (au plus tard jusqu'a la date de fin)
    SELECT mvt.ID || '-INSTALL', mvt.ID_PERSONNE, mvt.ID_LOGEMENT_DEPART,
           LEAST(NVL(p.DATE_NAISSANCE, mvt.DATE_MOUVEMENT), mvt.DATE_MOUVEMENT), mvt.DATE_MOUVEMENT, 'INSTALLATION', NULL
    FROM mvt JOIN PERSONNE p ON p.ID = mvt.ID_PERSONNE
    WHERE mvt.RANG = 1 AND mvt.ID_LOGEMENT_DEPART IS NOT NULL
    UNION ALL
    -- 3. aucun mouvement de logement : logement actuel depuis la naissance
    SELECT p.ID || '-INSTALL', p.ID, p.ID_LOGEMENT, p.DATE_NAISSANCE, NULL, 'INSTALLATION', NULL
    FROM PERSONNE p
    WHERE p.ID_LOGEMENT IS NOT NULL AND NOT EXISTS (SELECT 1 FROM mvt WHERE mvt.ID_PERSONNE = p.ID)
)
SELECT h.ID, h.ID_PERSONNE AS IDPERSONNE, h.ID_LOGEMENT, l.ADRESSE, h.DATE_DEBUT, h.DATE_FIN, h.MOTIF_ENTREE, h.ID_ACTE, 1 AS ETAT
FROM periode h
JOIN LOGEMENT l ON l.ID = h.ID_LOGEMENT;

-- Recalcul (rejouable) des adresses du registre ; les lignes Cinema (sans logement) ne sont pas touchees
DELETE FROM ADRESSE WHERE ID_LOGEMENT IS NOT NULL;
INSERT INTO ADRESSE (ID, IDPERSONNE, ID_LOGEMENT, ADRESSE, DATE_DEBUT, DATE_FIN, MOTIF_ENTREE, ID_ACTE, ETAT)
SELECT 'ADR' || LPAD(GETSEQ_ADRESSE, 6, '0'), IDPERSONNE, ID_LOGEMENT, ADRESSE, DATE_DEBUT, DATE_FIN, MOTIF_ENTREE, ID_ACTE, ETAT
FROM ADRESSE_CALCUL;
COMMIT;

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

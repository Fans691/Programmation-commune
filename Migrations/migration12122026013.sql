-- ============================================================
-- MIGRATION 12/12/2026 n°013 : LES AUTRES ACTES DANS LES MOUVEMENTS DU TITULAIRE
--   Desormais tout acte valide (certificat de residence, legalisation, CIN, bulletin...) cree un mouvement
--   pour son titulaire, a la date de l'acte (ActeCivil.historiser). Les actes qui historisent deja leurs effets
--   (naissance, mariage, demenagement, deces, divorce, arrivee) ne sont pas doubles.
--   Ici : reprise des actes deja valides.
-- Script REJOUABLE (NOT EXISTS). Prerequis : migrations 10122026001 a 12122026012.
-- ============================================================

-- Tout acte valide sans mouvement pour son titulaire (certificat, legalisation, CIN...) : un mouvement a la date de l'acte
INSERT INTO MOUVEMENT (ID, ID_PERSONNE, TYPE_MOUVEMENT, DATE_MOUVEMENT, ID_LOGEMENT_DEPART, ID_LOGEMENT_ARRIVEE, ID_ACTE, DESCRIPTION, IDUSER)
SELECT 'MVT' || LPAD(GETSEQ_MOUVEMENT, 6, '0'), a.ID_TITULAIRE, t.CODE, a.DATE_ACTE, NULL, NULL, a.ID, t.NOM, a.IDUSER
FROM ACTE_CIVIL a
JOIN TYPE_ACTE t ON t.ID = a.ID_TYPE_ACTE
WHERE a.ETAT = 11
  AND NOT EXISTS (SELECT 1 FROM MOUVEMENT m WHERE m.ID_ACTE = a.ID AND m.ID_PERSONNE = a.ID_TITULAIRE);

COMMIT;

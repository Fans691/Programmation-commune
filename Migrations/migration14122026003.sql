-- ============================================================
-- MIGRATION 14/12/2026 n°003 : MENU « NOUVELLE ADRESSE »
--   Commune > Nouvelle adresse (commune/habitation-saisie) : personne, logement, date de debut ;
--   l'adresse precedente recoit la date de fin (personne.NouvelleAdresse). Droits : menu Commune (UMCOMMUNE01).
-- Script REJOUABLE. Prerequis : migration 14122026001.
-- ============================================================

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
SELECT 'MENDYNCOMMUNE08', 'Nouvelle adresse', 'add_home', 'module.jsp?but=commune/habitation-saisie.jsp', 7, 2, 'MENDYNCOMMUNE01' FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM MENUDYNAMIQUE WHERE ID = 'MENDYNCOMMUNE08');

COMMIT;

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

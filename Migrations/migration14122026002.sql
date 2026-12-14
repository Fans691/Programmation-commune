-- ============================================================
-- MIGRATION 14/12/2026 n°002 : MENU « HISTORIQUE DES LOGEMENTS »
--   Commune > Historique des logements (commune/habitation-liste) : qui a habite quel logement,
--   du ... au ... (table HABITATION, migration 14122026001). Droits : ceux du menu Commune (UMCOMMUNE01).
-- Script REJOUABLE. Prerequis : migration 14122026001.
-- ============================================================

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
SELECT 'MENDYNCOMMUNE07', 'Historique des logements', 'history', 'module.jsp?but=commune/habitation-liste.jsp', 6, 2, 'MENDYNCOMMUNE01' FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM MENUDYNAMIQUE WHERE ID = 'MENDYNCOMMUNE07');

COMMIT;

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

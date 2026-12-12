-- ============================================================
-- MIGRATION 12/12/2026 n°012 : STATUT VIVANT / DECEDE DANS LA LISTE DES PERSONNES
--
-- PERSONNE_LIB.VIE = 'Vivant' (pas de date de deces) ou 'Decede' : filtre et colonne de la liste des personnes.
-- (STATUT detaille reste disponible : Resident / Decede / Parti (hors registre) / Sans logement.)
-- Reprend la vue de la migration 12122026011 (situation matrimoniale) en ajoutant la colonne.
-- Rejouable (CREATE OR REPLACE). Prerequis : migrations 10122026001, 12122026002 a 011.
-- ============================================================

SET SQLBLANKLINES ON

CREATE OR REPLACE VIEW PERSONNE_LIB AS
SELECT x.*,
       CASE
           WHEN x.ID_DERNIER_MARIAGE IS NULL THEN 'Celibataire'
           WHEN EXISTS (SELECT 1 FROM ACTE_CIVIL dv JOIN TYPE_ACTE td ON td.ID = dv.ID_TYPE_ACTE
                        WHERE td.CODE = 'DIVORCE' AND dv.ETAT = 11 AND dv.ID_ACTE_LIE = x.ID_DERNIER_MARIAGE)
               THEN CASE WHEN x.SEXE = 'F' THEN 'Divorcee' ELSE 'Divorce' END
           WHEN EXISTS (SELECT 1 FROM ACTE_CIVIL a, ACTE_MARIAGE am, PERSONNE q
                        WHERE am.ID_ACTE = a.ID AND a.ID = x.ID_DERNIER_MARIAGE AND q.DATE_DECES IS NOT NULL
                          AND q.ID = CASE WHEN a.ID_TITULAIRE = x.ID THEN am.ID_CONJOINT ELSE a.ID_TITULAIRE END)
               THEN CASE WHEN x.SEXE = 'F' THEN 'Veuve' ELSE 'Veuf' END
           ELSE CASE WHEN x.SEXE = 'F' THEN 'Mariee' ELSE 'Marie' END
       END AS SITUATION_MATRIMONIALE
FROM (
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
           END AS STATUT,
           CASE WHEN p.DATE_DECES IS NULL THEN 'Vivant' ELSE 'Decede' END AS VIE,
           (SELECT MAX(a.ID) KEEP (DENSE_RANK LAST ORDER BY a.DATE_ACTE, a.ID)
            FROM ACTE_CIVIL a
            JOIN TYPE_ACTE t ON t.ID = a.ID_TYPE_ACTE
            JOIN ACTE_MARIAGE am ON am.ID_ACTE = a.ID
            WHERE t.CODE = 'MARIAGE' AND a.ETAT = 11
              AND (a.ID_TITULAIRE = p.ID OR am.ID_CONJOINT = p.ID)) AS ID_DERNIER_MARIAGE
    FROM PERSONNE p
    LEFT JOIN LOGEMENT l  ON l.ID = p.ID_LOGEMENT
    LEFT JOIN FOKONTANY f ON f.ID = l.ID_FOKONTANY
    LEFT JOIN COMMUNE c   ON c.ID = f.ID_COMMUNE
) x;

-- vues dependantes recompilees
BEGIN
    FOR v IN (SELECT object_name FROM user_objects WHERE object_type = 'VIEW' AND status <> 'VALID'
              AND object_name IN ('BUDGET_ACTE', 'ACTE_IMPLICATION', 'MOUVEMENT_LIB', 'LOGEMENT_LIB', 'COMMUNE_LIB',
                                  'PERSONNE_ACTE_LIB', 'HABITATION_LIB', 'RECETTE_ACTE', 'ACTE_CIVIL_LIB')) LOOP
        EXECUTE IMMEDIATE 'ALTER VIEW ' || v.object_name || ' COMPILE';
    END LOOP;
END;
/

COMMIT;

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

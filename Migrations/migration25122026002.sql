-- ============================================================
-- MIGRATION 25/12/2026 n°002 : CHAQUE COMMUNE A SA PROPRE CAISSE
--   « Caisse Commune Antananarivo », « Caisse Commune Ambohidratrimo »... a la place de « Caisse principale ».
--
--   * Une commune = une caisse, creee avec elle et portant son nom (commune.Commune, caisse.Caisse.deLaCommune).
--     C'est la caisse de type ESPECES : la base en accepte une seule par commune.
--   * Elle recoit les actes payes, les ventes au comptant et, par defaut, tous les paiements.
--   * La colonne PRINCIPALE disparait. BANQUE et MOBILE_MONEY sont des comptes que la commune peut avoir en plus.
--
-- Script REJOUABLE ; il donne aussi sa caisse a une commune qui n'en a pas (commune ajoutee directement en base, DataTest).
-- Prerequis : migration 25122026001, a ne plus rejouer apres celle-ci (elle utilise la colonne PRINCIPALE).
-- ============================================================

SET SQLBLANKLINES ON
SET DEFINE OFF

-- ============================================================
-- 1. STRUCTURE : une seule caisse par commune, plus de caisse principale
-- ============================================================
DECLARE
    n NUMBER;

    PROCEDURE ddl(p_sql VARCHAR2) IS
    BEGIN
        EXECUTE IMMEDIATE p_sql;
    EXCEPTION
        WHEN OTHERS THEN
            -- deja fait : index ou contrainte deja cree (-955, -2264) ou deja supprime (-1418, -2443)
            IF SQLCODE NOT IN (-955, -2264, -1418, -2443) THEN RAISE; END IF;
    END;
BEGIN
    -- caisses en especes ajoutees a cote de la premiere : reunies a elle, avec leurs mouvements (aucun ariary perdu)
    FOR x IN (SELECT c.ID, c.SOLDE_INITIAL, g.ID AS ID_GARDEE
              FROM CAISSE_COMMUNE c
              JOIN (SELECT ID_COMMUNE, MIN(ID) AS ID FROM CAISSE_COMMUNE WHERE TYPE_CAISSE = 'ESPECES' GROUP BY ID_COMMUNE) g
                ON g.ID_COMMUNE = c.ID_COMMUNE AND g.ID <> c.ID
              WHERE c.TYPE_CAISSE = 'ESPECES') LOOP
        UPDATE CAISSE_MOUVEMENT SET ID_CAISSE = x.ID_GARDEE WHERE ID_CAISSE = x.ID;
        UPDATE CAISSE_COMMUNE SET SOLDE_INITIAL = SOLDE_INITIAL + x.SOLDE_INITIAL WHERE ID = x.ID_GARDEE;
        DELETE FROM CAISSE_COMMUNE WHERE ID = x.ID;
    END LOOP;

    SELECT COUNT(*) INTO n FROM USER_TAB_COLUMNS WHERE TABLE_NAME = 'CAISSE_COMMUNE' AND COLUMN_NAME = 'PRINCIPALE';
    IF n = 1 THEN
        ddl('DROP INDEX UQ_CSE_PRINCIPALE');
        ddl('ALTER TABLE CAISSE_COMMUNE DROP CONSTRAINT CK_CSE_ACTIF');
        ddl('ALTER TABLE CAISSE_COMMUNE DROP COLUMN PRINCIPALE');
    END IF;
    ddl('ALTER TABLE CAISSE_COMMUNE ADD CONSTRAINT CK_CSE_ACTIF CHECK (ACTIF IN (0, 1))');

    -- « Caisse Commune » + le nom de la commune (COMMUNE.NOM : 150 caracteres)
    ddl('ALTER TABLE CAISSE_COMMUNE MODIFY NOM VARCHAR2(200)');
    ddl('CREATE UNIQUE INDEX UQ_CSE_COMMUNE ON CAISSE_COMMUNE (CASE WHEN TYPE_CAISSE = ''ESPECES'' THEN ID_COMMUNE END)');
END;
/

-- ============================================================
-- 2. LA CAISSE DE CHAQUE COMMUNE
-- ============================================================
UPDATE CAISSE_COMMUNE c
SET c.NOM = 'Caisse Commune ' || (SELECT co.NOM FROM COMMUNE co WHERE co.ID = c.ID_COMMUNE), c.ACTIF = 1
WHERE c.TYPE_CAISSE = 'ESPECES';

INSERT INTO CAISSE_COMMUNE (ID, NOM, ID_COMMUNE, TYPE_CAISSE, SOLDE_INITIAL, ACTIF)
SELECT 'CSE' || LPAD(GETSEQ_CAISSE_COMMUNE, 6, '0'), 'Caisse Commune ' || co.NOM, co.ID, 'ESPECES', 0, 1
FROM COMMUNE co
WHERE NOT EXISTS (SELECT 1 FROM CAISSE_COMMUNE c WHERE c.ID_COMMUNE = co.ID AND c.TYPE_CAISSE = 'ESPECES');

COMMIT;

-- ============================================================
-- 3. VUES
-- ============================================================

-- Toutes les entrees et sorties d'argent : mouvements de caisse, et actes payes (dans la caisse de leur commune).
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
LEFT JOIN CAISSE_COMMUNE c ON c.ID_COMMUNE = a.ID_COMMUNE AND c.TYPE_CAISSE = 'ESPECES'
WHERE a.MONTANT > 0;

-- NOM_SOLDE (listes deroulantes) : « Caisse Commune Antananarivo (solde 24 000 Ar) » ; pour un compte, la commune est ajoutee devant.
CREATE OR REPLACE VIEW CAISSE_COMMUNE_LIB AS
SELECT x.ID, x.NOM, x.ID_COMMUNE, x.TYPE_CAISSE, x.SOLDE_INITIAL, x.ACTIF, x.NOM_COMMUNE,
       CASE x.TYPE_CAISSE WHEN 'BANQUE' THEN 'Compte bancaire' WHEN 'MOBILE_MONEY' THEN 'Mobile money' ELSE TO_CHAR(UNISTR('Esp\00E8ces')) END AS TYPE_LIB,
       CASE x.ACTIF WHEN 1 THEN 'Active' ELSE TO_CHAR(UNISTR('Ferm\00E9e')) END AS ACTIF_LIB,
       x.ENTREES, x.SORTIES, x.SOLDE,
       CASE WHEN x.TYPE_CAISSE <> 'ESPECES' THEN x.NOM_COMMUNE || ' - ' END || x.NOM
         || ' (solde ' || TO_CHAR(x.SOLDE, 'FM999G999G999G999G990', 'NLS_NUMERIC_CHARACTERS='', ''') || ' Ar)' AS NOM_SOLDE
FROM (SELECT c.ID, c.NOM, c.ID_COMMUNE, c.TYPE_CAISSE, c.SOLDE_INITIAL, c.ACTIF, co.NOM AS NOM_COMMUNE,
             NVL(j.ENTREES, 0) AS ENTREES, NVL(j.SORTIES, 0) AS SORTIES,
             c.SOLDE_INITIAL + NVL(j.ENTREES, 0) - NVL(j.SORTIES, 0) AS SOLDE
      FROM CAISSE_COMMUNE c
      JOIN COMMUNE co ON co.ID = c.ID_COMMUNE
      LEFT JOIN (SELECT ID_CAISSE, SUM(ENTREE) AS ENTREES, SUM(SORTIE) AS SORTIES
                 FROM TRESORERIE_JOURNAL GROUP BY ID_CAISSE) j ON j.ID_CAISSE = c.ID) x;

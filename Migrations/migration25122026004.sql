-- ============================================================
-- MIGRATION 25/12/2026 n°004 : LE CLIENT D'UNE VENTE EST UNE PERSONNE DU REGISTRE
--
--   * VENTE_FACTURE.ID_CLIENT et VENTE_COMMANDE.ID_CLIENT designent une PERSONNE, habitant d'une des communes
--     (regle : vente.Facture.controlerClient).
--   * Plus de clients a part : la table VENTE_CLIENT (« Client de passage » compris), sa vue, sa sequence et le menu
--     « Clients » disparaissent. Les factures, les devis et le releve d'une personne sont sur sa fiche.
--
-- Un document fait pour un client lie a une personne (VENTE_CLIENT.ID_PERSONNE) passe a cette personne. S'il existe un document
-- dont le client n'est pas une personne du registre, le script s'arrete avant de changer quoi que ce soit.
--
-- Script REJOUABLE. Prerequis : migrations 25122026001 a 003. La 001 recree la table des clients : si on la rejoue, rejouer
-- ensuite la 003 puis celle-ci.
-- ============================================================

SET SQLBLANKLINES ON
SET DEFINE OFF
-- une erreur arrete le script : la table des clients ne part que si les documents ont ete convertis
WHENEVER SQLERROR EXIT FAILURE ROLLBACK

-- ============================================================
-- 1. LE CLIENT DES FACTURES ET DES DEVIS
-- ============================================================
DECLARE
    n NUMBER;

    PROCEDURE ddl(p_sql VARCHAR2) IS
    BEGIN
        EXECUTE IMMEDIATE p_sql;
    EXCEPTION
        WHEN OTHERS THEN
            -- deja fait : contrainte deja la (-2264, -2275) ou deja supprimee (-2443)
            IF SQLCODE NOT IN (-2264, -2275, -2443) THEN RAISE; END IF;
    END;
BEGIN
    SELECT COUNT(*) INTO n FROM USER_TABLES WHERE TABLE_NAME = 'VENTE_CLIENT';
    IF n = 1 THEN
        EXECUTE IMMEDIATE '
            SELECT COUNT(*) FROM (SELECT ID_CLIENT FROM VENTE_FACTURE UNION ALL SELECT ID_CLIENT FROM VENTE_COMMANDE) d
            WHERE NOT EXISTS (SELECT 1 FROM PERSONNE p WHERE p.ID = d.ID_CLIENT)
              AND NOT EXISTS (SELECT 1 FROM VENTE_CLIENT c WHERE c.ID = d.ID_CLIENT AND c.ID_PERSONNE IS NOT NULL)' INTO n;
        IF n > 0 THEN
            RAISE_APPLICATION_ERROR(-20001, n || ' facture(s) ou devis ont un client qui n''est pas une personne du registre : '
                || 'indiquer sa personne (VENTE_CLIENT.ID_PERSONNE) avant de relancer. Rien n''a ete change.');
        END IF;

        ddl('ALTER TABLE VENTE_FACTURE DROP CONSTRAINT FK_VFA_CLIENT');
        ddl('ALTER TABLE VENTE_COMMANDE DROP CONSTRAINT FK_VCO_CLIENT');
        EXECUTE IMMEDIATE 'UPDATE VENTE_FACTURE d SET ID_CLIENT = (SELECT c.ID_PERSONNE FROM VENTE_CLIENT c WHERE c.ID = d.ID_CLIENT)
            WHERE ID_CLIENT IN (SELECT ID FROM VENTE_CLIENT)';
        EXECUTE IMMEDIATE 'UPDATE VENTE_COMMANDE d SET ID_CLIENT = (SELECT c.ID_PERSONNE FROM VENTE_CLIENT c WHERE c.ID = d.ID_CLIENT)
            WHERE ID_CLIENT IN (SELECT ID FROM VENTE_CLIENT)';
    END IF;

    -- Lien controle au COMMIT (DEFERRED) : un script qui efface les personnes puis les communes (DataTest) reste possible, les
    -- factures partent avec leur commune. Dans l'application, une personne qui a des factures ne se supprime pas
    -- (Personne.controlerDelete).
    ddl('ALTER TABLE VENTE_FACTURE ADD CONSTRAINT FK_VFA_CLIENT FOREIGN KEY (ID_CLIENT) REFERENCES PERSONNE(ID) DEFERRABLE INITIALLY DEFERRED');
    ddl('ALTER TABLE VENTE_COMMANDE ADD CONSTRAINT FK_VCO_CLIENT FOREIGN KEY (ID_CLIENT) REFERENCES PERSONNE(ID) DEFERRABLE INITIALLY DEFERRED');
END;
/

-- ============================================================
-- 2. VUES : NOM_CLIENT = nom et prenom de la personne (le reste est identique a la migration 001)
-- ============================================================

-- ---------- bons de stock ----------
CREATE OR REPLACE VIEW STOCK_BON_LIB AS
SELECT b.ID, b.NUMERO, b.TYPE_BON, b.ID_COMMUNE, b.DATE_BON, b.ID_FACTURE_CLIENT, b.ID_COMMANDE_ACHAT, b.ID_FACTURE_ACHAT,
       b.REFERENCE, b.REMARQUE, b.ETAT, b.IDUSER,
       co.NOM AS NOM_COMMUNE,
       CASE b.TYPE_BON
            WHEN 'LIVRAISON' THEN 'Livraison'
            WHEN 'RECEPTION' THEN TO_CHAR(UNISTR('R\00E9ception'))
            WHEN 'RETOUR_CLIENT' THEN 'Retour du client'
            WHEN 'RETOUR_FOURNISSEUR' THEN 'Retour au fournisseur'
            WHEN 'ENTREE_DIVERSE' THEN TO_CHAR(UNISTR('Entr\00E9e diverse'))
            WHEN 'SORTIE_DIVERSE' THEN 'Sortie diverse'
            ELSE 'Inventaire' END AS TYPE_LIB,
       COALESCE(cl.NOM || NVL2(cl.PRENOM, ' ' || cl.PRENOM, ''), fc.NOM, ff.NOM) AS NOM_TIERS,
       COALESCE(vf.NUMERO, ac.NUMERO, af.NUMERO) AS NUMERO_ORIGINE,
       NVL(l.NB_ARTICLE, 0) AS NB_ARTICLE,
       CASE b.ETAT WHEN 0 THEN TO_CHAR(UNISTR('Annul\00E9')) ELSE TO_CHAR(UNISTR('Valid\00E9')) END AS ETAT_LIB
FROM STOCK_BON b
JOIN COMMUNE co ON co.ID = b.ID_COMMUNE
LEFT JOIN VENTE_FACTURE vf ON vf.ID = b.ID_FACTURE_CLIENT
LEFT JOIN PERSONNE cl ON cl.ID = vf.ID_CLIENT
LEFT JOIN ACHAT_COMMANDE ac ON ac.ID = b.ID_COMMANDE_ACHAT
LEFT JOIN ACHAT_FOURNISSEUR fc ON fc.ID = ac.ID_FOURNISSEUR
LEFT JOIN ACHAT_FACTURE af ON af.ID = b.ID_FACTURE_ACHAT
LEFT JOIN ACHAT_FOURNISSEUR ff ON ff.ID = af.ID_FOURNISSEUR
LEFT JOIN (SELECT ID_BON, COUNT(*) AS NB_ARTICLE FROM STOCK_BON_LIGNE GROUP BY ID_BON) l ON l.ID_BON = b.ID;

-- ---------- factures clients ----------
-- QUANTITE_AVOIR   : deja reprise par des avoirs ; RESTE_AVOIR : encore facturee (peut etre mise en avoir)
-- QUANTITE_LIVREE  : livraisons moins retours ; RESTE_A_LIVRER : articles stockes d'une facture validee
CREATE OR REPLACE VIEW VENTE_FACTURE_LIGNE_LIB AS
SELECT l.ID, l.ID_FACTURE, l.ID_ARTICLE, l.DESIGNATION, l.QUANTITE, l.PRIX_UNITAIRE, l.REMISE, l.TVA,
       l.MONTANT_HT, l.MONTANT_TVA, l.MONTANT_TTC, l.ID_COMMANDE_LIGNE, l.ID_LIGNE_ORIGINE,
       a.CODE AS CODE_ARTICLE, a.LIBELLE AS NOM_ARTICLE, a.UNITE, a.EST_STOCKE, c.NOM AS NOM_CATEGORIE,
       f.TYPE_FACTURE, f.NUMERO, f.DATE_FACTURE, f.ETAT, f.ID_COMMUNE, f.ID_CLIENT,
       cl.NOM || NVL2(cl.PRENOM, ' ' || cl.PRENOM, '') AS NOM_CLIENT,
       CASE f.TYPE_FACTURE WHEN 'AVOIR' THEN -l.QUANTITE ELSE l.QUANTITE END AS QUANTITE_NETTE,
       CASE f.TYPE_FACTURE WHEN 'AVOIR' THEN -l.MONTANT_TTC ELSE l.MONTANT_TTC END AS MONTANT_NET,
       NVL(av.QUANTITE, 0) AS QUANTITE_AVOIR,
       CASE f.TYPE_FACTURE WHEN 'FACTURE' THEN l.QUANTITE - NVL(av.QUANTITE, 0) ELSE 0 END AS RESTE_AVOIR,
       NVL(lv.QUANTITE, 0) AS QUANTITE_LIVREE,
       CASE WHEN a.EST_STOCKE = 1 AND f.TYPE_FACTURE = 'FACTURE' AND f.ETAT = 11
            THEN GREATEST(l.QUANTITE - NVL(av.QUANTITE, 0) - NVL(lv.QUANTITE, 0), 0) ELSE 0 END AS RESTE_A_LIVRER
FROM VENTE_FACTURE_LIGNE l
JOIN VENTE_FACTURE f ON f.ID = l.ID_FACTURE
JOIN PERSONNE cl ON cl.ID = f.ID_CLIENT
JOIN ARTICLE a ON a.ID = l.ID_ARTICLE
JOIN ARTICLE_CATEGORIE c ON c.ID = a.ID_CATEGORIE
LEFT JOIN (SELECT al.ID_LIGNE_ORIGINE, SUM(al.QUANTITE) AS QUANTITE
           FROM VENTE_FACTURE_LIGNE al JOIN VENTE_FACTURE af ON af.ID = al.ID_FACTURE
           WHERE af.TYPE_FACTURE = 'AVOIR' AND af.ETAT = 11
           GROUP BY al.ID_LIGNE_ORIGINE) av ON av.ID_LIGNE_ORIGINE = l.ID
LEFT JOIN (SELECT bl.ID_FACTURE_LIGNE, SUM(bl.SORTIE - bl.ENTREE) AS QUANTITE
           FROM STOCK_BON_LIGNE bl JOIN STOCK_BON b ON b.ID = bl.ID_BON
           WHERE b.ETAT = 11 AND bl.ID_FACTURE_LIGNE IS NOT NULL
           GROUP BY bl.ID_FACTURE_LIGNE) lv ON lv.ID_FACTURE_LIGNE = l.ID;

-- MONTANT_PAYE  : encaissements moins remboursements ; MONTANT_RESTE = TTC - avoirs - paye (negatif : a rembourser)
-- SITUATION     : paiement ; LIVRAISON : livraison des articles stockes ; JOURS_RETARD : echeance depassee et reste a payer
CREATE OR REPLACE VIEW VENTE_FACTURE_LIB AS
SELECT x.ID, x.TYPE_FACTURE, x.NUMERO, x.ID_COMMUNE, x.ID_CLIENT, x.DATE_FACTURE, x.DATE_ECHEANCE, x.ID_COMMANDE,
       x.ID_FACTURE_ORIGINE, x.RETOUR_STOCK, x.REMARQUE, x.ETAT, x.IDUSER,
       NVL(x.NUMERO, 'Brouillon') AS NUMERO_LIB,
       co.NOM AS NOM_COMMUNE, cl.NOM || NVL2(cl.PRENOM, ' ' || cl.PRENOM, '') AS NOM_CLIENT,
       cd.NUMERO AS NUMERO_COMMANDE, fo.NUMERO AS NUMERO_ORIGINE,
       x.MONTANT_HT, x.MONTANT_TVA, x.MONTANT_TTC, x.MONTANT_AVOIR, x.MONTANT_PAYE, x.MONTANT_RESTE,
       x.RESTE_A_LIVRER, x.RESTE_AVOIR,
       CASE WHEN x.ETAT = 0 THEN TO_CHAR(UNISTR('Annul\00E9e'))
            WHEN x.ETAT = 1 THEN 'Brouillon'
            WHEN x.TYPE_FACTURE = 'AVOIR' THEN 'Avoir'
            WHEN x.MONTANT_RESTE < 0 THEN TO_CHAR(UNISTR('\00C0 rembourser'))
            WHEN x.MONTANT_RESTE = 0 THEN TO_CHAR(UNISTR('Sold\00E9e'))
            WHEN x.MONTANT_PAYE > 0 THEN TO_CHAR(UNISTR('Pay\00E9e en partie'))
            ELSE TO_CHAR(UNISTR('Impay\00E9e')) END AS SITUATION,
       CASE WHEN x.ETAT <> 11 OR x.TYPE_FACTURE = 'AVOIR' THEN '-'
            WHEN x.RESTE_A_LIVRER > 0 AND x.QUANTITE_LIVREE > 0 THEN 'En partie'
            WHEN x.RESTE_A_LIVRER > 0 THEN TO_CHAR(UNISTR('\00C0 livrer'))
            WHEN x.QUANTITE_LIVREE > 0 THEN TO_CHAR(UNISTR('Livr\00E9e'))
            ELSE 'Sans livraison' END AS LIVRAISON,
       CASE WHEN x.MONTANT_RESTE > 0 AND x.DATE_ECHEANCE < TRUNC(SYSDATE) THEN TRUNC(SYSDATE) - x.DATE_ECHEANCE ELSE 0 END AS JOURS_RETARD
FROM (SELECT f.ID, f.TYPE_FACTURE, f.NUMERO, f.ID_COMMUNE, f.ID_CLIENT, f.DATE_FACTURE, f.DATE_ECHEANCE, f.ID_COMMANDE,
             f.ID_FACTURE_ORIGINE, f.RETOUR_STOCK, f.REMARQUE, f.ETAT, f.IDUSER,
             NVL(l.MONTANT_HT, 0) AS MONTANT_HT, NVL(l.MONTANT_TVA, 0) AS MONTANT_TVA, NVL(l.MONTANT_TTC, 0) AS MONTANT_TTC,
             NVL(av.MONTANT, 0) AS MONTANT_AVOIR, NVL(p.MONTANT, 0) AS MONTANT_PAYE,
             CASE WHEN f.TYPE_FACTURE = 'FACTURE' AND f.ETAT = 11
                  THEN NVL(l.MONTANT_TTC, 0) - NVL(av.MONTANT, 0) - NVL(p.MONTANT, 0) ELSE 0 END AS MONTANT_RESTE,
             NVL(l.RESTE_A_LIVRER, 0) AS RESTE_A_LIVRER, NVL(l.QUANTITE_LIVREE, 0) AS QUANTITE_LIVREE, NVL(l.RESTE_AVOIR, 0) AS RESTE_AVOIR
      FROM VENTE_FACTURE f
      LEFT JOIN (SELECT ID_FACTURE, SUM(MONTANT_HT) AS MONTANT_HT, SUM(MONTANT_TVA) AS MONTANT_TVA, SUM(MONTANT_TTC) AS MONTANT_TTC,
                        SUM(RESTE_A_LIVRER) AS RESTE_A_LIVRER, SUM(QUANTITE_LIVREE) AS QUANTITE_LIVREE, SUM(RESTE_AVOIR) AS RESTE_AVOIR
                 FROM VENTE_FACTURE_LIGNE_LIB GROUP BY ID_FACTURE) l ON l.ID_FACTURE = f.ID
      LEFT JOIN (SELECT a.ID_FACTURE_ORIGINE, SUM(al.MONTANT_TTC) AS MONTANT
                 FROM VENTE_FACTURE a JOIN VENTE_FACTURE_LIGNE al ON al.ID_FACTURE = a.ID
                 WHERE a.TYPE_FACTURE = 'AVOIR' AND a.ETAT = 11
                 GROUP BY a.ID_FACTURE_ORIGINE) av ON av.ID_FACTURE_ORIGINE = f.ID
      LEFT JOIN (SELECT ID_FACTURE_CLIENT, SUM(CASE SENS WHEN 'ENTREE' THEN MONTANT ELSE -MONTANT END) AS MONTANT
                 FROM CAISSE_MOUVEMENT WHERE ETAT = 11 AND ID_FACTURE_CLIENT IS NOT NULL
                 GROUP BY ID_FACTURE_CLIENT) p ON p.ID_FACTURE_CLIENT = f.ID) x
JOIN COMMUNE co ON co.ID = x.ID_COMMUNE
JOIN PERSONNE cl ON cl.ID = x.ID_CLIENT
LEFT JOIN VENTE_COMMANDE cd ON cd.ID = x.ID_COMMANDE
LEFT JOIN VENTE_FACTURE fo ON fo.ID = x.ID_FACTURE_ORIGINE;

-- ---------- devis et commandes des clients ----------
CREATE OR REPLACE VIEW VENTE_COMMANDE_LIB AS
SELECT d.ID, d.NUMERO, d.ID_COMMUNE, d.ID_CLIENT, d.DATE_COMMANDE, d.DATE_VALIDITE, d.REMARQUE, d.ETAT, d.IDUSER,
       co.NOM AS NOM_COMMUNE, cl.NOM || NVL2(cl.PRENOM, ' ' || cl.PRENOM, '') AS NOM_CLIENT,
       NVL(l.MONTANT_HT, 0) AS MONTANT_HT, NVL(l.MONTANT_TVA, 0) AS MONTANT_TVA, NVL(l.MONTANT_TTC, 0) AS MONTANT_TTC,
       NVL(l.RESTE_A_FACTURER, 0) AS RESTE_A_FACTURER,
       CASE WHEN d.ETAT = 0 THEN TO_CHAR(UNISTR('Annul\00E9e'))
            WHEN d.ETAT = 1 THEN 'Devis'
            WHEN NVL(l.RESTE_A_FACTURER, 0) = 0 THEN TO_CHAR(UNISTR('Factur\00E9e'))
            WHEN NVL(l.QUANTITE_FACTUREE, 0) > 0 THEN 'En partie'
            ELSE TO_CHAR(UNISTR('\00C0 facturer')) END AS SITUATION
FROM VENTE_COMMANDE d
JOIN COMMUNE co ON co.ID = d.ID_COMMUNE
JOIN PERSONNE cl ON cl.ID = d.ID_CLIENT
LEFT JOIN (SELECT ID_COMMANDE, SUM(MONTANT_HT) AS MONTANT_HT, SUM(MONTANT_TVA) AS MONTANT_TVA, SUM(MONTANT_TTC) AS MONTANT_TTC,
                  SUM(QUANTITE_FACTUREE) AS QUANTITE_FACTUREE, SUM(RESTE_A_FACTURER) AS RESTE_A_FACTURER
           FROM VENTE_COMMANDE_LIGNE_LIB GROUP BY ID_COMMANDE) l ON l.ID_COMMANDE = d.ID;

-- vues construites sur celles qui viennent de changer (Oracle les a invalidees)
ALTER VIEW STOCK_BON_LIGNE_LIB COMPILE;
ALTER VIEW STOCK_ETAT COMPILE;
ALTER VIEW TIERS_RELEVE COMPILE;

-- ============================================================
-- 3. PLUS DE CLIENTS A PART : vue, table, cle et menu
-- ============================================================
DECLARE
    PROCEDURE supprimer(p_sql VARCHAR2) IS
    BEGIN
        EXECUTE IMMEDIATE p_sql;
    EXCEPTION
        WHEN OTHERS THEN
            -- deja supprime : table ou vue (-942), sequence (-2289), fonction (-4043)
            IF SQLCODE NOT IN (-942, -2289, -4043) THEN RAISE; END IF;
    END;
BEGIN
    supprimer('DROP VIEW VENTE_CLIENT_LIB');
    supprimer('DROP TABLE VENTE_CLIENT');
    supprimer('DROP FUNCTION GETSEQ_VENTE_CLIENT');
    supprimer('DROP SEQUENCE SEQ_VENTE_CLIENT');

    DELETE FROM USERMENU WHERE IDMENU = 'MENDYNVENTECOM07';
    DELETE FROM MENUDYNAMIQUE WHERE ID = 'MENDYNVENTECOM07';
END;
/

COMMIT;

WHENEVER SQLERROR CONTINUE NONE

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

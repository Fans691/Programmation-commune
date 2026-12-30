-- ============================================================
-- DONNEES DE TEST (30/12/2026) : ARTICLES POUR LES VENTES ET LES ACHATS
--
-- Ajoute seulement 12 articles et services. N'efface rien : ni commune, ni personne, ni acte.
-- Aucun fournisseur, aucun stock, aucun document : ils se saisissent dans l'interface.
-- Rejouable : un article dont le libelle existe deja n'est ni ajoute ni modifie.
-- Prerequis : migrations 25122026001 a 004 (table ARTICLE et ses categories).
-- Accents ecrits avec UNISTR : sqlplus ne lit pas l'UTF-8.
-- ============================================================

SET SERVEROUTPUT ON
SET SQLBLANKLINES ON
WHENEVER SQLERROR EXIT FAILURE ROLLBACK

DECLARE
    piece CONSTANT VARCHAR2(30) := UNISTR('Pi\00E8ce');
    ajoutes NUMBER := 0;

    -- categorie : debut de son nom ; stocke : 1 = suivi en stock, 0 = service
    PROCEDURE article(p_libelle VARCHAR2, p_categorie VARCHAR2, p_unite VARCHAR2, p_stocke NUMBER, p_usage VARCHAR2,
                      p_achat NUMBER, p_vente NUMBER, p_seuil NUMBER, p_tva NUMBER DEFAULT 0) IS
        v_n NUMBER;
        v_categorie VARCHAR2(36);
        v_id VARCHAR2(36);
    BEGIN
        SELECT COUNT(*) INTO v_n FROM ARTICLE WHERE UPPER(LIBELLE) = UPPER(p_libelle);
        IF v_n > 0 THEN RETURN; END IF;
        SELECT MIN(ID) INTO v_categorie FROM ARTICLE_CATEGORIE WHERE NOM LIKE p_categorie || '%';
        IF v_categorie IS NULL THEN RAISE_APPLICATION_ERROR(-20001, 'Categorie introuvable : ' || p_categorie); END IF;
        v_id := 'ART' || LPAD(GETSEQ_ARTICLE, 6, '0');
        INSERT INTO ARTICLE (ID, CODE, LIBELLE, ID_CATEGORIE, UNITE, EST_STOCKE, USAGE_ARTICLE, PRIX_ACHAT, PRIX_VENTE, TVA, SEUIL_ALERTE, ACTIF)
        VALUES (v_id, v_id, p_libelle, v_categorie, p_unite, p_stocke, p_usage, p_achat, p_vente, p_tva, p_seuil, 1);
        ajoutes := ajoutes + 1;
    END;
BEGIN
    -- achetes puis revendus
    article('Livret de famille',            'Imprim',      piece,     1, 'LES_DEUX',  2000,  5000, 10);
    article('Plan de la commune',           'Imprim',      piece,     1, 'LES_DEUX',  3000,  8000,  5);
    article('Cahier 100 pages',             'Fournitures', piece,     1, 'LES_DEUX',  1000,  1500, 20);
    article('Stylo bleu',                   'Fournitures', piece,     1, 'LES_DEUX',   500,   800, 20);
    article('Chaise en plastique',          'Mobilier',    piece,     1, 'LES_DEUX', 25000, 30000,  5, 20);
    -- achetes seulement (consommes par la commune)
    article('Ramette de papier A4',         'Fournitures', 'Ramette', 1, 'ACHAT',    22000,     0,  5);
    article('Cartouche d''encre',           'Fournitures', piece,     1, 'ACHAT',    85000,     0,  2, 20);
    article('Sac de ciment',                'Entretien',   'Sac',     1, 'ACHAT',    38000,     0,  5);
    article('Gasoil',                       'Carburant',   'Litre',   1, 'ACHAT',     4900,     0, 50);
    -- services (pas de stock)
    article('Location salle communale',     'Services',    'Jour',    0, 'VENTE',        0, 50000,  0);
    article('Location de tente',            'Services',    'Jour',    0, 'VENTE',        0, 30000,  0);
    article(UNISTR('R\00E9paration de mat\00E9riel'), 'Services', 'Forfait', 0, 'ACHAT', 60000, 0,  0);
    COMMIT;
    DBMS_OUTPUT.PUT_LINE(ajoutes || ' article(s) ajoute(s)');
END;
/

WHENEVER SQLERROR CONTINUE NONE

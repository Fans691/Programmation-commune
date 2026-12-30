-- ============================================================
-- DONNEES DE TEST (30/12/2026) : ENTREES ET SORTIES DE STOCK
--
-- Dans chaque commune : 2 entrees (stock de depart, don) et 3 sorties (bureau, voirie, perte), a la date du jour.
-- N'efface rien et ne touche pas a la caisse : une entree ou une sortie diverse n'est ni payee ni vendue.
-- Rejouable : un bon de meme motif deja present dans la commune n'est pas ajoute une deuxieme fois.
-- Prerequis : datatest30122026001.sql (articles).
-- Memes regles que stock.Ajustement : numero MS-annee-0001 par commune, valeur = prix d'achat, stock jamais negatif.
-- Accents ecrits avec UNISTR : sqlplus ne lit pas l'UTF-8.
-- ============================================================

SET SERVEROUTPUT ON
SET SQLBLANKLINES ON
WHENEVER SQLERROR EXIT FAILURE ROLLBACK

DECLARE
    jour CONSTANT DATE := TRUNC(SYSDATE);
    serie CONSTANT VARCHAR2(10) := 'MS-' || TO_CHAR(SYSDATE, 'YYYY') || '-';
    v_bon VARCHAR2(36);   -- bon en cours ; NULL : deja present, ses lignes sont ignorees
    v_type VARCHAR2(20);
    ajoutes NUMBER := 0;
    v_n NUMBER;

    PROCEDURE bon(p_commune VARCHAR2, p_type VARCHAR2, p_motif VARCHAR2) IS
        n NUMBER;
    BEGIN
        v_bon := NULL;
        v_type := p_type;
        SELECT COUNT(*) INTO n FROM STOCK_BON WHERE ID_COMMUNE = p_commune AND TYPE_BON = p_type AND REMARQUE = p_motif;
        IF n > 0 THEN RETURN; END IF;
        SELECT NVL(MAX(TO_NUMBER(SUBSTR(NUMERO, LENGTH(serie) + 1))), 0) + 1 INTO n
        FROM STOCK_BON WHERE ID_COMMUNE = p_commune AND NUMERO LIKE serie || '%';
        v_bon := 'BST' || LPAD(GETSEQ_STOCK_BON, 6, '0');
        INSERT INTO STOCK_BON (ID, NUMERO, TYPE_BON, ID_COMMUNE, DATE_BON, REMARQUE, ETAT, IDUSER)
        VALUES (v_bon, serie || LPAD(n, 4, '0'), p_type, p_commune, jour, p_motif, 11, '1060');
        ajoutes := ajoutes + 1;
    END;

    PROCEDURE ligne(p_article VARCHAR2, p_quantite NUMBER) IS
        v_id VARCHAR2(36);
        v_prix NUMBER;
        v_ligne VARCHAR2(36);
    BEGIN
        IF v_bon IS NULL THEN RETURN; END IF;
        SELECT ID, PRIX_ACHAT INTO v_id, v_prix FROM ARTICLE WHERE LIBELLE = p_article AND EST_STOCKE = 1;
        v_ligne := 'BSL' || LPAD(GETSEQ_STOCK_BON_LIGNE, 6, '0');
        INSERT INTO STOCK_BON_LIGNE (ID, ID_BON, ID_ARTICLE, DESIGNATION, QUANTITE, ENTREE, SORTIE, PRIX_UNITAIRE)
        VALUES (v_ligne, v_bon, v_id, p_article, p_quantite, CASE v_type WHEN 'ENTREE_DIVERSE' THEN p_quantite ELSE 0 END,
                CASE v_type WHEN 'SORTIE_DIVERSE' THEN p_quantite ELSE 0 END, v_prix);
    END;
BEGIN
    FOR co IN (SELECT ID FROM COMMUNE ORDER BY ID FOR UPDATE) LOOP
        bon(co.ID, 'ENTREE_DIVERSE', UNISTR('Stock de d\00E9part'));
        ligne('Livret de famille', 50);
        ligne('Plan de la commune', 20);
        ligne('Cahier 100 pages', 100);
        ligne('Stylo bleu', 100);
        ligne('Chaise en plastique', 30);
        ligne('Ramette de papier A4', 20);
        ligne('Cartouche d''encre', 5);
        ligne('Sac de ciment', 40);
        ligne('Gasoil', 200);

        bon(co.ID, 'ENTREE_DIVERSE', UNISTR('Don de la R\00E9gion'));
        ligne('Cahier 100 pages', 50);
        ligne('Chaise en plastique', 10);

        bon(co.ID, 'SORTIE_DIVERSE', UNISTR('Consommation du bureau d''\00E9tat civil'));
        ligne('Ramette de papier A4', 3);
        ligne('Cartouche d''encre', 1);
        ligne('Stylo bleu', 10);

        bon(co.ID, 'SORTIE_DIVERSE', 'Travaux de la voirie');
        ligne('Sac de ciment', 15);
        ligne('Gasoil', 60);

        bon(co.ID, 'SORTIE_DIVERSE', UNISTR('Perte : cahiers ab\00EEm\00E9s'));
        ligne('Cahier 100 pages', 5);
    END LOOP;

    SELECT COUNT(*) INTO v_n FROM STOCK_ETAT WHERE QUANTITE < 0 OR DISPONIBLE < 0;
    IF v_n > 0 THEN RAISE_APPLICATION_ERROR(-20001, 'Stock negatif : rien n''est ajoute'); END IF;
    COMMIT;
    DBMS_OUTPUT.PUT_LINE(ajoutes || ' bon(s) de stock ajoute(s)');
END;
/

WHENEVER SQLERROR CONTINUE NONE

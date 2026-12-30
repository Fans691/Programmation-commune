-- ============================================================
-- DONNEES DE TEST (30/12/2026) : FOURNISSEURS POUR LES ACHATS
--
-- Ajoute seulement 5 fournisseurs fictifs. N'efface rien. Aucun document d'achat : ils se saisissent dans l'interface.
-- Rejouable : un fournisseur dont le nom existe deja n'est ni ajoute ni modifie.
-- Prerequis : migrations 25122026001 a 004 (table ACHAT_FOURNISSEUR).
-- Accents ecrits avec UNISTR : sqlplus ne lit pas l'UTF-8.
-- ============================================================

SET SERVEROUTPUT ON
SET SQLBLANKLINES ON
WHENEVER SQLERROR EXIT FAILURE ROLLBACK

DECLARE
    ajoutes NUMBER := 0;

    PROCEDURE fournisseur(p_nom VARCHAR2, p_contact VARCHAR2, p_telephone VARCHAR2, p_email VARCHAR2, p_adresse VARCHAR2,
                          p_nif VARCHAR2, p_stat VARCHAR2, p_compte VARCHAR2) IS
        v_n NUMBER;
        v_id VARCHAR2(36);
    BEGIN
        SELECT COUNT(*) INTO v_n FROM ACHAT_FOURNISSEUR WHERE UPPER(NOM) = UPPER(p_nom);
        IF v_n > 0 THEN RETURN; END IF;
        v_id := 'FRN' || LPAD(GETSEQ_ACHAT_FOURNISSEUR, 6, '0');
        INSERT INTO ACHAT_FOURNISSEUR (ID, NOM, NIF, STAT, ADRESSE, TELEPHONE, EMAIL, CONTACT, COMPTE_BANCAIRE, ACTIF)
        VALUES (v_id, p_nom, p_nif, p_stat, p_adresse, p_telephone, p_email, p_contact, p_compte, 1);
        ajoutes := ajoutes + 1;
    END;
BEGIN
    -- papeterie : cahiers, stylos, ramettes, cartouches
    fournisseur('Librairie Soa', 'Hery', '034 00 000 01', 'librairie.soa@example.com', 'Lot 12 Analakely, Antananarivo', '9000000001', '90000 11 2026 0 00001', 'TEST-0001');
    -- livrets de famille, plans de la commune
    fournisseur(UNISTR('Imprimerie Fan\00E9va'), 'Voahangy', '034 00 000 02', 'imprimerie.faneva@example.com', 'Lot 8 Ankorondrano, Antananarivo', '9000000002', '90000 11 2026 0 00002', 'TEST-0002');
    -- ciment, reparation de materiel
    fournisseur('Quincaillerie Mahitsy', 'Rado', '034 00 000 03', 'quincaillerie.mahitsy@example.com', 'Route nationale 4, Mahitsy', '9000000003', '90000 11 2026 0 00003', 'TEST-0003');
    -- gasoil
    fournisseur('Station Ambohidratrimo', 'Lanto', '034 00 000 04', 'station.ambohidratrimo@example.com', 'Route nationale 4, Ambohidratrimo', '9000000004', '90000 11 2026 0 00004', 'TEST-0004');
    -- chaises
    fournisseur('Meubles Tiana', 'Tiana', '034 00 000 05', 'meubles.tiana@example.com', 'Lot 25 Andraharo, Antananarivo', '9000000005', '90000 11 2026 0 00005', 'TEST-0005');
    COMMIT;
    DBMS_OUTPUT.PUT_LINE(ajoutes || ' fournisseur(s) ajoute(s)');
END;
/

WHENEVER SQLERROR CONTINUE NONE

-- ============================================================
-- MIGRATION 12/12/2026 n°001 : DONNEES DE TEST
-- Communes > fokontany > logements > personnes (fictives).
--
-- Script REJOUABLE : chaque ligne est cherchee par sa cle
-- naturelle (nom, adresse, CIN...) avant d'etre inseree.
-- Identifiants generes comme le framework (construirePK) :
-- prefixe + GETSEQ_<TABLE> sur 6 chiffres (COM000002, FKT000003...).
-- Prerequis : migration10122026001.sql
-- ============================================================

SET SQLBLANKLINES ON

DECLARE
    v_tana  VARCHAR2(36);
    v_ambo  VARCHAR2(36);
    v_fok   VARCHAR2(36);
    v_log   VARCHAR2(36);

    FUNCTION commune(p_nom VARCHAR2, p_adresse VARCHAR2, p_tel VARCHAR2) RETURN VARCHAR2 IS
        v_id VARCHAR2(36);
    BEGIN
        SELECT MAX(ID) INTO v_id FROM COMMUNE WHERE NOM = p_nom;
        IF v_id IS NULL THEN
            v_id := 'COM' || LPAD(GETSEQ_COMMUNE, 6, '0');
            INSERT INTO COMMUNE (ID, NOM, ADRESSE, TELEPHONE) VALUES (v_id, p_nom, p_adresse, p_tel);
        END IF;
        RETURN v_id;
    END;

    FUNCTION fokontany(p_nom VARCHAR2, p_commune VARCHAR2) RETURN VARCHAR2 IS
        v_id VARCHAR2(36);
    BEGIN
        SELECT MAX(ID) INTO v_id FROM FOKONTANY WHERE NOM = p_nom AND ID_COMMUNE = p_commune;
        IF v_id IS NULL THEN
            v_id := 'FKT' || LPAD(GETSEQ_FOKONTANY, 6, '0');
            INSERT INTO FOKONTANY (ID, NOM, ID_COMMUNE) VALUES (v_id, p_nom, p_commune);
        END IF;
        RETURN v_id;
    END;

    FUNCTION logement(p_adresse VARCHAR2, p_lat NUMBER, p_long NUMBER, p_fok VARCHAR2) RETURN VARCHAR2 IS
        v_id VARCHAR2(36);
    BEGIN
        SELECT MAX(ID) INTO v_id FROM LOGEMENT WHERE ADRESSE = p_adresse AND ID_FOKONTANY = p_fok;
        IF v_id IS NULL THEN
            v_id := 'LOG' || LPAD(GETSEQ_LOGEMENT, 6, '0');
            INSERT INTO LOGEMENT (ID, ADRESSE, LATITUDE, LONGITUDE, ID_FOKONTANY)
            VALUES (v_id, p_adresse, p_lat, p_long, p_fok);
        END IF;
        RETURN v_id;
    END;

    -- p_cin NULL pour un mineur ; personne retrouvee par nom + prenom + date de naissance
    PROCEDURE personne(p_nom VARCHAR2, p_prenom VARCHAR2, p_naissance VARCHAR2, p_lieu VARCHAR2,
                       p_sexe VARCHAR2, p_cin VARCHAR2, p_profession VARCHAR2, p_tel VARCHAR2, p_logement VARCHAR2) IS
        n NUMBER;
    BEGIN
        SELECT COUNT(*) INTO n FROM PERSONNE
        WHERE NOM = p_nom AND PRENOM = p_prenom AND DATE_NAISSANCE = TO_DATE(p_naissance, 'DD/MM/YYYY');
        IF n = 0 THEN
            INSERT INTO PERSONNE (ID, NOM, PRENOM, DATE_NAISSANCE, LIEU_NAISSANCE, SEXE, NUMERO_CIN,
                                  NATIONALITE, PROFESSION, TELEPHONE, ID_LOGEMENT)
            VALUES ('PRS' || LPAD(GETSEQ_PERSONNE, 6, '0'), p_nom, p_prenom, TO_DATE(p_naissance, 'DD/MM/YYYY'),
                    p_lieu, p_sexe, p_cin, 'Malagasy', p_profession, p_tel, p_logement);
        END IF;
    END;
BEGIN
    -- ========================================================
    -- COMMUNES
    -- ========================================================
    v_tana := commune('Antananarivo Renivohitra', 'Hotel de ville, Avenue de l''Independance, Analakely', '020 22 200 00');
    v_ambo := commune('Ambohidratrimo', 'Mairie, Route Nationale 4, Ambohidratrimo', '020 22 480 00');

    -- ========================================================
    -- ANTANANARIVO RENIVOHITRA
    -- ========================================================
    v_fok := fokontany('Analakely', v_tana);
    v_log := logement('Lot IVD 12 Analakely', -18.9055, 47.5255, v_fok);
    personne('Rakotomalala', 'Jean Claude', '14/02/1975', 'Antananarivo', 'M', '101211000001', 'Commercant', '034 11 222 01', v_log);
    personne('Rasoanirina', 'Hanta', '03/09/1979', 'Antsirabe', 'F', '101212000002', 'Enseignante', '034 11 222 02', v_log);
    personne('Rakotomalala', 'Tiana', '21/06/2012', 'Antananarivo', 'M', NULL, 'Eleve', NULL, v_log);
    personne('Rakotomalala', 'Fara', '10/11/2016', 'Antananarivo', 'F', NULL, 'Eleve', NULL, v_log);

    v_log := logement('Lot IVD 45 bis Analakely', -18.9068, 47.5262, v_fok);
    personne('Randrianarisoa', 'Hery', '30/01/1988', 'Fianarantsoa', 'M', '201211000003', 'Chauffeur', '033 12 345 03', v_log);
    personne('Ravelojaona', 'Mialy', '12/12/1990', 'Antananarivo', 'F', '101212000004', 'Couturiere', '033 12 345 04', v_log);

    v_fok := fokontany('Isoraka', v_tana);
    v_log := logement('Lot IVK 8 Isoraka', -18.9142, 47.5218, v_fok);
    personne('Andriamanantena', 'Solofo', '05/05/1965', 'Antananarivo', 'M', '101211000005', 'Medecin', '032 05 111 05', v_log);
    personne('Razafindrakoto', 'Lalao', '18/07/1968', 'Toamasina', 'F', '501212000006', 'Pharmacienne', '032 05 111 06', v_log);
    personne('Andriamanantena', 'Rindra', '22/03/1998', 'Antananarivo', 'M', '101211000007', 'Etudiant', '034 20 300 07', v_log);

    v_log := logement('Lot IVK 21 Isoraka', -18.9150, 47.5225, v_fok);
    personne('Rabe', 'Andry', '09/10/1983', 'Mahajanga', 'M', '401211000008', 'Informaticien', '034 30 400 08', v_log);

    v_fok := fokontany('Ampefiloha', v_tana);
    v_log := logement('Cite Ampefiloha Bloc 12 Porte 3', -18.9120, 47.5130, v_fok);
    personne('Rasolofonirina', 'Voahangy', '27/04/1970', 'Antananarivo', 'F', '101212000009', 'Secretaire', '033 40 500 09', v_log);
    personne('Rasolofonirina', 'Nomena', '15/08/2005', 'Antananarivo', 'F', '101212000010', 'Etudiante', NULL, v_log);

    -- ========================================================
    -- AMBOHIDRATRIMO
    -- ========================================================
    v_fok := fokontany('Ambohidratrimo Centre', v_ambo);
    v_log := logement('Lot 105 Ambohidratrimo Centre', -18.8158, 47.4405, v_fok);
    personne('Ratsimbazafy', 'Naina', '11/01/1972', 'Ambohidratrimo', 'M', '102211000011', 'Cultivateur', '034 50 600 11', v_log);
    personne('Razanamalala', 'Odile', '02/02/1976', 'Ambohidratrimo', 'F', '102212000012', 'Cultivatrice', NULL, v_log);
    personne('Ratsimbazafy', 'Toky', '19/09/2010', 'Ambohidratrimo', 'M', NULL, 'Eleve', NULL, v_log);

    v_fok := fokontany('Mahitsy', v_ambo);
    v_log := logement('Lot 7 Mahitsy Gara', -18.7590, 47.3585, v_fok);
    personne('Rakotondrabe', 'Fidy', '25/12/1985', 'Mahitsy', 'M', '102211000013', 'Mecanicien', '033 60 700 13', v_log);

    -- logement encore vide (pour tester un logement sans habitant)
    v_log := logement('Lot 22 Mahitsy Ambony', -18.7602, 47.3570, v_fok);

    -- fokontany encore vide
    v_fok := fokontany('Antanetibe', v_ambo);
END;
/

COMMIT;

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

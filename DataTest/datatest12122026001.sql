-- ============================================================
-- DONNEES DE TEST n°001 (12/12/2026) : JEU DE DONNEES PROPRE DU MODULE COMMUNE / ACTES
-- (ancien fichier Migrations/migration12122026010.sql : etat des donnees avant les tests par l'interface)
--
-- ATTENTION : supprime TOUTES les donnees du module commune / actes (actes, mouvements, mentions,
-- personnes du module, logements, fokontany, communes) puis recree un jeu coherent :
--   2 communes, 5 fokontany, 10 logements (dont 1 vide pour les tests), 21 personnes fictives,
--   35 actes (historique, 2025 et 2026) avec leurs details, mouvements et mentions marginales,
--   dont 1 acte non paye et 1 acte annule.
-- Relancer ce script = revenir a cet etat initial (les identifiants changent : sequences).
-- Ne touche pas aux tables de Cinema : une personne referencee par ADRESSE n'est pas supprimee.
-- Les types d'acte et leurs prix ne sont pas modifies.
-- Les montants des actes anterieurs a 2026 sont les prix appliques de l'epoque (prix fige dans l'acte).
-- Prerequis : toutes les migrations du dossier Migrations (installer.sql les lance dans l'ordre).
-- ============================================================

SET SQLBLANKLINES ON

DECLARE
    TYPE t_ids IS TABLE OF VARCHAR2(36);
    v_pers t_ids;
    u CONSTANT VARCHAR2(10) := '1060';   -- admin

    -- communes, fokontany, logements
    c_tana VARCHAR2(36); c_ambo VARCHAR2(36);
    f_analakely VARCHAR2(36); f_isoraka VARCHAR2(36); f_ampefiloha VARCHAR2(36); f_centre VARCHAR2(36); f_mahitsy VARCHAR2(36);
    l1 VARCHAR2(36); l2 VARCHAR2(36); l3 VARCHAR2(36); l4 VARCHAR2(36); l5 VARCHAR2(36);
    l6 VARCHAR2(36); l7 VARCHAR2(36); l8 VARCHAR2(36); l9 VARCHAR2(36); l10 VARCHAR2(36);
    -- personnes
    jc VARCHAR2(36); hanta VARCHAR2(36); tiana VARCHAR2(36); fara VARCHAR2(36);
    andry VARCHAR2(36); mialy VARCHAR2(36); kanto VARCHAR2(36);
    solofo VARCHAR2(36); lalao VARCHAR2(36); rindra VARCHAR2(36);
    naina VARCHAR2(36); odile VARCHAR2(36); toky VARCHAR2(36);
    voahangy VARCHAR2(36); nomena VARCHAR2(36);
    hery VARCHAR2(36); fidy VARCHAR2(36); volana VARCHAR2(36); tojo VARCHAR2(36);
    patrick VARCHAR2(36); lova VARCHAR2(36);
    -- actes
    a VARCHAR2(36); m_jc VARCHAR2(36); m_solofo VARCHAR2(36); m_patrick VARCHAR2(36); m_andry VARCHAR2(36);
    n_tiana VARCHAR2(36); n_rindra VARCHAR2(36); dv VARCHAR2(36); dc VARCHAR2(36);


    FUNCTION type_id(p_code VARCHAR2) RETURN VARCHAR2 IS v VARCHAR2(36);
    BEGIN SELECT ID INTO v FROM TYPE_ACTE WHERE CODE = p_code; RETURN v; END;

    FUNCTION commune(p_nom VARCHAR2, p_adresse VARCHAR2, p_tel VARCHAR2, p_district VARCHAR2) RETURN VARCHAR2 IS
        v VARCHAR2(36) := 'COM' || LPAD(GETSEQ_COMMUNE, 6, '0');
    BEGIN
        INSERT INTO COMMUNE (ID, NOM, ADRESSE, TELEPHONE, REGION, DISTRICT) VALUES (v, p_nom, p_adresse, p_tel, 'Analamanga', p_district);
        RETURN v;
    END;

    FUNCTION fokontany(p_nom VARCHAR2, p_commune VARCHAR2) RETURN VARCHAR2 IS
        v VARCHAR2(36) := 'FKT' || LPAD(GETSEQ_FOKONTANY, 6, '0');
    BEGIN
        INSERT INTO FOKONTANY (ID, NOM, ID_COMMUNE) VALUES (v, p_nom, p_commune);
        RETURN v;
    END;

    FUNCTION logement(p_adresse VARCHAR2, p_lat NUMBER, p_long NUMBER, p_fok VARCHAR2) RETURN VARCHAR2 IS
        v VARCHAR2(36) := 'LOG' || LPAD(GETSEQ_LOGEMENT, 6, '0');
    BEGIN
        INSERT INTO LOGEMENT (ID, ADRESSE, LATITUDE, LONGITUDE, ID_FOKONTANY) VALUES (v, p_adresse, p_lat, p_long, p_fok);
        RETURN v;
    END;

    FUNCTION personne(p_nom VARCHAR2, p_prenom VARCHAR2, p_sexe VARCHAR2, p_naissance VARCHAR2, p_lieu VARCHAR2,
                      p_cin VARCHAR2, p_profession VARCHAR2, p_tel VARCHAR2, p_logement VARCHAR2) RETURN VARCHAR2 IS
        v VARCHAR2(36) := 'PRS' || LPAD(GETSEQ_PERSONNE, 6, '0');
    BEGIN
        INSERT INTO PERSONNE (ID, NOM, PRENOM, SEXE, DATE_NAISSANCE, LIEU_NAISSANCE, NUMERO_CIN, NATIONALITE, PROFESSION, TELEPHONE, ID_LOGEMENT)
        VALUES (v, p_nom, p_prenom, p_sexe, TO_DATE(p_naissance, 'DD/MM/YYYY'), p_lieu, p_cin, 'Malagasy', p_profession, p_tel, p_logement);
        RETURN v;
    END;

    -- acte : numero suivant dans le registre (commune, type, annee) ; etat 11 = paye, 1 = non paye, 0 = annule
    FUNCTION acte(p_code VARCHAR2, p_titulaire VARCHAR2, p_demandeur VARCHAR2, p_date VARCHAR2, p_montant NUMBER,
                  p_commune VARCHAR2, p_fok VARCHAR2, p_etat NUMBER DEFAULT 11, p_lie VARCHAR2 DEFAULT NULL,
                  p_principal VARCHAR2 DEFAULT NULL, p_obs VARCHAR2 DEFAULT NULL) RETURN VARCHAR2 IS
        v VARCHAR2(36) := 'ACT' || LPAD(GETSEQ_ACTE_CIVIL, 6, '0');
        v_type VARCHAR2(36) := type_id(p_code);
        v_annee NUMBER := EXTRACT(YEAR FROM TO_DATE(p_date, 'DD/MM/YYYY'));
        v_num NUMBER;
    BEGIN
        SELECT NVL(MAX(NUMERO_ACTE), 0) + 1 INTO v_num FROM ACTE_CIVIL
        WHERE ID_COMMUNE = p_commune AND ID_TYPE_ACTE = v_type AND ANNEE_REGISTRE = v_annee;
        INSERT INTO ACTE_CIVIL (ID, NUMERO_ACTE, ANNEE_REGISTRE, ID_TYPE_ACTE, ID_COMMUNE, ID_FOKONTANY, ID_TITULAIRE, ID_DEMANDEUR,
                                ID_ACTE_LIE, ID_ACTE_PRINCIPAL, DATE_ACTE, MONTANT, ETAT, IDUSER, OBSERVATION)
        VALUES (v, v_num, v_annee, v_type, p_commune, p_fok, p_titulaire, p_demandeur, p_lie, p_principal, TO_DATE(p_date, 'DD/MM/YYYY'), p_montant, p_etat, u, p_obs);
        RETURN v;
    END;

    PROCEDURE mvt(p_personne VARCHAR2, p_type VARCHAR2, p_date VARCHAR2, p_depart VARCHAR2, p_arrivee VARCHAR2, p_acte VARCHAR2, p_desc VARCHAR2) IS
    BEGIN
        INSERT INTO MOUVEMENT (ID, ID_PERSONNE, TYPE_MOUVEMENT, DATE_MOUVEMENT, ID_LOGEMENT_DEPART, ID_LOGEMENT_ARRIVEE, ID_ACTE, DESCRIPTION, IDUSER)
        VALUES ('MVT' || LPAD(GETSEQ_MOUVEMENT, 6, '0'), p_personne, p_type, TO_DATE(p_date, 'DD/MM/YYYY'), p_depart, p_arrivee, p_acte, p_desc, u);
    END;

    PROCEDURE mention(p_acte VARCHAR2, p_origine VARCHAR2, p_date VARCHAR2, p_texte VARCHAR2) IS
    BEGIN
        INSERT INTO MENTION_MARGINALE (ID, ID_ACTE, ID_ACTE_ORIGINE, DATE_MENTION, TEXTE, IDUSER)
        VALUES ('MEN' || LPAD(GETSEQ_MENTION_MARGINALE, 6, '0'), p_acte, p_origine, TO_DATE(p_date, 'DD/MM/YYYY'), p_texte, u);
    END;

    PROCEDURE naissance(p_acte VARCHAR2, p_date VARCHAR2, p_heure VARCHAR2, p_lieu VARCHAR2, p_pere VARCHAR2, p_mere VARCHAR2) IS
    BEGIN
        INSERT INTO ACTE_NAISSANCE (ID_ACTE, DATE_NAISSANCE, HEURE_NAISSANCE, LIEU_NAISSANCE, ID_PERE, ID_MERE)
        VALUES (p_acte, TO_DATE(p_date, 'DD/MM/YYYY'), p_heure, p_lieu, p_pere, p_mere);
    END;

    PROCEDURE mariage(p_acte VARCHAR2, p_conjoint VARCHAR2, p_date VARCHAR2, p_lieu VARCHAR2, p_regime VARCHAR2, p_foyer VARCHAR2) IS
    BEGIN
        INSERT INTO ACTE_MARIAGE (ID_ACTE, ID_CONJOINT, DATE_CELEBRATION, LIEU_CELEBRATION, REGIME_MATRIMONIAL, ID_LOGEMENT_FOYER, EPOUX_REJOINT)
        VALUES (p_acte, p_conjoint, TO_DATE(p_date, 'DD/MM/YYYY'), p_lieu, p_regime, p_foyer, 'CONJOINT');
    END;

    PROCEDURE residence(p_acte VARCHAR2, p_logement VARCHAR2, p_motif VARCHAR2) IS
    BEGIN
        INSERT INTO ACTE_RESIDENCE (ID_ACTE, ID_LOGEMENT, DATE_DEBUT, MOTIF) VALUES (p_acte, p_logement, NULL, p_motif);
    END;

    PROCEDURE certification(p_acte VARCHAR2, p_objet VARCHAR2, p_ref VARCHAR2, p_pages NUMBER) IS
    BEGIN
        INSERT INTO ACTE_CERTIFICATION (ID_ACTE, OBJET_CERTIFICATION, REFERENCE_DOCUMENT, NOMBRE_PAGES) VALUES (p_acte, p_objet, p_ref, p_pages);
    END;

    PROCEDURE cin(p_acte VARCHAR2, p_nature VARCHAR2, p_numero VARCHAR2) IS
    BEGIN
        INSERT INTO ACTE_CIN (ID_ACTE, NATURE, NUMERO_CIN) VALUES (p_acte, p_nature, p_numero);
    END;

    PROCEDURE demenagement(p_acte VARCHAR2, p_depart VARCHAR2, p_arrivee VARCHAR2, p_date VARCHAR2) IS
    BEGIN
        INSERT INTO ACTE_DEMENAGEMENT (ID_ACTE, ID_LOGEMENT_DEPART, ID_LOGEMENT_ARRIVEE, COMMUNE_DESTINATION, ADRESSE_DESTINATION, DATE_DEMENAGEMENT)
        VALUES (p_acte, p_depart, p_arrivee, NULL, NULL, TO_DATE(p_date, 'DD/MM/YYYY'));
    END;

    PROCEDURE arrivee(p_acte VARCHAR2, p_logement VARCHAR2, p_commune VARCHAR2, p_adresse VARCHAR2, p_date VARCHAR2) IS
    BEGIN
        INSERT INTO ACTE_ARRIVEE (ID_ACTE, ID_LOGEMENT_ARRIVEE, COMMUNE_PROVENANCE, ADRESSE_PROVENANCE, DATE_ARRIVEE)
        VALUES (p_acte, p_logement, p_commune, p_adresse, TO_DATE(p_date, 'DD/MM/YYYY'));
    END;
BEGIN
    -- ========================================================
    -- 1. REMISE A ZERO (ordre des cles etrangeres)
    -- ========================================================
    SELECT p.ID BULK COLLECT INTO v_pers FROM PERSONNE p
    WHERE (p.ID_LOGEMENT IS NOT NULL
           OR p.ID IN (SELECT ID_PERSONNE FROM ACTE_IMPLICATION)
           OR p.ID IN (SELECT ID_PERSONNE FROM MOUVEMENT))
      AND NOT EXISTS (SELECT 1 FROM ADRESSE ad WHERE ad.IDPERSONNE = p.ID);

    DELETE FROM MENTION_MARGINALE;
    DELETE FROM ACTE_PERSONNE;
    DELETE FROM ACTE_NAISSANCE;
    DELETE FROM ACTE_MARIAGE;
    DELETE FROM ACTE_DECES;
    DELETE FROM ACTE_JUGEMENT;
    DELETE FROM ACTE_RESIDENCE;
    DELETE FROM ACTE_CERTIFICATION;
    DELETE FROM ACTE_DEMENAGEMENT;
    DELETE FROM ACTE_CIN;
    DELETE FROM ACTE_ARRIVEE;
    DELETE FROM ADRESSE WHERE ID_LOGEMENT IS NOT NULL;
    DELETE FROM MOUVEMENT;
    UPDATE ACTE_CIVIL SET ID_ACTE_LIE = NULL, ID_ACTE_PRINCIPAL = NULL;
    DELETE FROM ACTE_CIVIL;
    FORALL i IN 1 .. v_pers.COUNT DELETE FROM PERSONNE WHERE ID = v_pers(i);
    UPDATE PERSONNE SET ID_LOGEMENT = NULL WHERE ID_LOGEMENT IS NOT NULL;
    DELETE FROM LOGEMENT;
    DELETE FROM FOKONTANY;
    DELETE FROM COMMUNE;

    -- ========================================================
    -- 2. COMMUNES, FOKONTANY, LOGEMENTS (coordonnees GPS pour la carte)
    -- ========================================================
    c_tana := commune('Antananarivo Renivohitra', 'Hotel de ville, Avenue de l''Independance, Analakely', '020 22 200 00', 'Antananarivo Renivohitra');
    c_ambo := commune('Ambohidratrimo', 'Mairie, Route Nationale 4, Ambohidratrimo', '020 22 480 00', 'Ambohidratrimo');

    f_analakely  := fokontany('Analakely', c_tana);
    f_isoraka    := fokontany('Isoraka', c_tana);
    f_ampefiloha := fokontany('Ampefiloha', c_tana);
    f_centre     := fokontany('Ambohidratrimo Centre', c_ambo);
    f_mahitsy    := fokontany('Mahitsy', c_ambo);

    l1  := logement('Lot IVD 12 Analakely', -18.9055, 47.5255, f_analakely);
    l2  := logement('Lot IVD 45 bis Analakely', -18.9068, 47.5262, f_analakely);
    l3  := logement('Lot IVK 8 Isoraka', -18.9142, 47.5218, f_isoraka);
    l4  := logement('Lot IVK 21 Isoraka', -18.9150, 47.5225, f_isoraka);
    l5  := logement('Cite Ampefiloha Bloc 12 Porte 3', -18.9120, 47.5130, f_ampefiloha);
    l6  := logement('Lot II M 40 Ampefiloha', -18.9105, 47.5148, f_ampefiloha);
    l7  := logement('Lot 105 Ambohidratrimo Centre', -18.8296, 47.4384, f_centre);
    l8  := logement('Lot 22 Mahitsy Ambony', -18.7490, 47.3560, f_mahitsy);
    l9  := logement('Lot 7 Mahitsy Gara', -18.7535, 47.3612, f_mahitsy);
    l10 := logement('Lot 3 Mahitsy Tanana', -18.7512, 47.3589, f_mahitsy);   -- vide (tests)

    -- ========================================================
    -- 3. PERSONNES (fictives) dans leur logement ACTUEL
    -- ========================================================
    -- famille Rakotomalala (Analakely, lot IVD 12)
    jc    := personne('Rakotomalala', 'Jean Claude', 'M', '14/02/1975', 'Antananarivo', '101211000001', 'Commercant', '034 11 222 01', l1);
    hanta := personne('Rasoanirina', 'Hanta', 'F', '03/09/1979', 'Antsirabe', '101212000002', 'Enseignante', '034 11 222 02', l1);
    tiana := personne('Rakotomalala', 'Tiana', 'M', '21/06/2012', 'Antananarivo', NULL, 'Eleve', NULL, l1);
    fara  := personne('Rakotomalala', 'Fara', 'F', '10/11/2016', 'Antananarivo', NULL, 'Eleve', NULL, l1);
    -- famille Rabe (Isoraka, lot IVK 21) : mariage 2026, Mialy a rejoint Andry ; Kanto nee en novembre 2026
    andry := personne('Rabe', 'Andry', 'M', '09/10/1983', 'Mahajanga', '401211000008', 'Informaticien', '034 30 400 08', l4);
    mialy := personne('Ravelojaona', 'Mialy', 'F', '12/12/1990', 'Antananarivo', '101212000004', 'Couturiere', '033 12 345 04', l4);
    kanto := personne('Rabe', 'Kanto', 'F', '05/11/2026', 'Antananarivo', NULL, NULL, NULL, l4);
    -- famille Andriamanantena (Isoraka, lot IVK 8) : Solofo decede en juin 2026, Lalao veuve
    solofo := personne('Andriamanantena', 'Solofo', 'M', '05/05/1965', 'Antananarivo', '101211000005', 'Medecin', NULL, NULL);
    lalao  := personne('Razafindrakoto', 'Lalao', 'F', '18/07/1968', 'Toamasina', '501212000006', 'Pharmacienne', '032 05 111 06', l3);
    rindra := personne('Andriamanantena', 'Rindra', 'M', '22/03/1998', 'Antananarivo', '101211000007', 'Etudiant', '034 20 300 07', l3);
    -- famille Ratsimbazafy (Ambohidratrimo Centre)
    naina := personne('Ratsimbazafy', 'Naina', 'M', '11/01/1972', 'Ambohidratrimo', '102211000011', 'Cultivateur', '034 60 700 11', l7);
    odile := personne('Razanamalala', 'Odile', 'F', '02/02/1976', 'Ambohidratrimo', '102212000012', 'Cultivatrice', '034 60 700 12', l7);
    toky  := personne('Ratsimbazafy', 'Toky', 'M', '19/09/2010', 'Ambohidratrimo', NULL, 'Eleve', NULL, l7);
    -- Voahangy et sa fille Nomena (Mahitsy) : venues d'Ampefiloha en novembre 2026
    voahangy := personne('Rasolofonirina', 'Voahangy', 'F', '27/04/1970', 'Antananarivo', '101212000009', 'Secretaire', '033 40 500 09', l8);
    nomena   := personne('Rasolofonirina', 'Nomena', 'F', '15/08/2005', 'Antananarivo', '101212000010', 'Etudiante', '033 40 500 10', l8);
    -- celibataires (mariages a tester)
    hery   := personne('Randrianarisoa', 'Hery', 'M', '30/01/1988', 'Fianarantsoa', '201211000003', 'Chauffeur', '033 12 345 03', l3);
    fidy   := personne('Rakotondrabe', 'Fidy', 'M', '25/12/1985', 'Mahitsy', '102211000013', 'Mecanicien', '034 70 800 13', l9);
    volana := personne('Raharisoa', 'Volana', 'F', '14/05/1995', 'Fianarantsoa', '201212000014', 'Comptable', '034 80 900 14', l5);
    tojo   := personne('Ramanantsoa', 'Tojo', 'M', '08/08/2001', 'Antsirabe', '301211000015', 'Etudiant', '032 90 100 15', l5);
    -- divorces en 2025
    patrick := personne('Randriamahefa', 'Patrick', 'M', '17/03/1980', 'Antananarivo', '101211000016', 'Commercant', '034 15 160 16', l2);
    lova    := personne('Razafy', 'Lova', 'F', '23/09/1984', 'Antsiranana', '701212000017', 'Infirmiere', '034 15 160 17', l6);

    -- ========================================================
    -- 4. ACTES ANTERIEURS (registre ancien, prix de l'epoque)
    -- ========================================================
    m_solofo := acte('MARIAGE', solofo, solofo, '15/02/1992', 5000, c_tana, f_isoraka);
    mariage(m_solofo, lalao, '15/02/1992', 'Hotel de ville Analakely', 'Communaute reduite aux acquets', l3);
    mvt(solofo, 'MARIAGE', '15/02/1992', NULL, NULL, m_solofo, 'Mariage avec Razafindrakoto Lalao');
    mvt(lalao, 'MARIAGE', '15/02/1992', NULL, NULL, m_solofo, 'Mariage avec Andriamanantena Solofo');

    n_rindra := acte('NAISSANCE', rindra, solofo, '24/03/1998', 1000, c_tana, f_isoraka);
    naissance(n_rindra, '22/03/1998', '08:15', 'HJRA Ampefiloha', solofo, lalao);
    mvt(rindra, 'NAISSANCE', '22/03/1998', NULL, l3, n_rindra, 'Naissance a HJRA Ampefiloha');

    a := acte('MARIAGE', naina, naina, '12/08/2005', 6000, c_ambo, f_centre);
    mariage(a, odile, '12/08/2005', 'Mairie Ambohidratrimo', 'Communaute reduite aux acquets', l7);
    mvt(naina, 'MARIAGE', '12/08/2005', NULL, NULL, a, 'Mariage avec Razanamalala Odile');
    mvt(odile, 'MARIAGE', '12/08/2005', NULL, NULL, a, 'Mariage avec Ratsimbazafy Naina');

    m_jc := acte('MARIAGE', jc, jc, '20/03/2010', 6000, c_tana, f_analakely);
    mariage(m_jc, hanta, '20/03/2010', 'Hotel de ville Analakely', 'Communaute reduite aux acquets', l1);
    mvt(jc, 'MARIAGE', '20/03/2010', NULL, NULL, m_jc, 'Mariage avec Rasoanirina Hanta');
    mvt(hanta, 'MARIAGE', '20/03/2010', NULL, NULL, m_jc, 'Mariage avec Rakotomalala Jean Claude');

    a := acte('NAISSANCE', toky, naina, '22/09/2010', 1000, c_ambo, f_centre);
    naissance(a, '19/09/2010', NULL, 'CSB Ambohidratrimo', naina, odile);
    mvt(toky, 'NAISSANCE', '19/09/2010', NULL, l7, a, 'Naissance a CSB Ambohidratrimo');

    n_tiana := acte('NAISSANCE', tiana, jc, '25/06/2012', 1000, c_tana, f_analakely);
    naissance(n_tiana, '21/06/2012', '06:40', 'CHU Befelatanana', jc, hanta);
    mvt(tiana, 'NAISSANCE', '21/06/2012', NULL, l1, n_tiana, 'Naissance a CHU Befelatanana');

    m_patrick := acte('MARIAGE', patrick, patrick, '06/06/2015', 8000, c_tana, f_analakely);
    mariage(m_patrick, lova, '06/06/2015', 'Hotel de ville Analakely', 'Separation de biens', l2);
    mvt(patrick, 'MARIAGE', '06/06/2015', NULL, NULL, m_patrick, 'Mariage avec Razafy Lova');
    mvt(lova, 'MARIAGE', '06/06/2015', NULL, NULL, m_patrick, 'Mariage avec Randriamahefa Patrick');

    a := acte('NAISSANCE', fara, hanta, '14/11/2016', 1000, c_tana, f_analakely);
    naissance(a, '10/11/2016', NULL, 'Maternite Tsaralalana', jc, hanta);
    mvt(fara, 'NAISSANCE', '10/11/2016', NULL, l1, a, 'Naissance a Maternite Tsaralalana');

    -- ========================================================
    -- 5. ANNEE 2025
    -- ========================================================
    a := acte('DEMENAGEMENT_INTERNE', lova, lova, '01/02/2025', 1500, c_tana, f_analakely);
    demenagement(a, l2, l6, '01/02/2025');
    mvt(lova, 'DEMENAGEMENT_INTERNE', '01/02/2025', l2, l6, a, 'Demenagement vers Lot II M 40 Ampefiloha');

    dv := acte('DIVORCE', patrick, patrick, '20/03/2025', 8000, c_tana, f_analakely, 11, m_patrick);
    INSERT INTO ACTE_JUGEMENT (ID_ACTE, DATE_DECISION, JURIDICTION, REFERENCE_DECISION)
    VALUES (dv, TO_DATE('10/03/2025', 'DD/MM/YYYY'), 'Tribunal de premiere instance d''Antananarivo', 'JUG-2025-0312');
    mention(m_patrick, dv, '20/03/2025', 'Divorce prononce le 10/03/2025 par Tribunal de premiere instance d''Antananarivo (JUG-2025-0312). Acte de divorce n. 1/2025');
    mvt(patrick, 'DIVORCE', '10/03/2025', NULL, NULL, dv, 'Divorce de Razafy Lova');
    mvt(lova, 'DIVORCE', '10/03/2025', NULL, NULL, dv, 'Divorce de Randriamahefa Patrick');

    a := acte('RESIDENCE', jc, jc, '15/07/2025', 1500, c_tana, f_analakely);
    residence(a, l1, 'Dossier de pret bancaire');
    a := acte('CIN', rindra, rindra, '10/09/2025', 2000, c_tana, f_isoraka);
    cin(a, 'RENOUVELLEMENT', NULL);
    a := acte('CERTIFICATION', odile, odile, '05/11/2025', 1000, c_ambo, f_centre);
    certification(a, 'Copie conforme du livret de famille', NULL, 4);

    -- ========================================================
    -- 6. ANNEE 2026 (tableau de bord)
    -- ========================================================
    a := acte('BULLETIN_NAISSANCE', tiana, jc, '12/01/2026', 1000, c_tana, f_analakely, 11, n_tiana);
    a := acte('LEGALISATION', hanta, hanta, '20/01/2026', 1000, c_tana, f_analakely);
    certification(a, 'Signature sur une procuration', 'PROC-2026-014', 1);

    a := acte('RESIDENCE', naina, naina, '03/02/2026', 2000, c_ambo, f_centre);
    residence(a, l7, 'Inscription scolaire de Toky');
    a := acte('ARRIVEE', tojo, tojo, '15/02/2026', 2000, c_tana, f_ampefiloha);
    arrivee(a, l5, 'Antsirabe I', 'Lot 12 Antsenakely', '15/02/2026');
    mvt(tojo, 'ARRIVEE', '15/02/2026', NULL, l5, a, 'Arrivee de Antsirabe I');

    a := acte('CIN', hery, hery, '10/03/2026', 3000, c_tana, f_isoraka);
    cin(a, 'DUPLICATA', NULL);
    a := acte('CERTIFICATION', lalao, lalao, '25/03/2026', 1000, c_tana, f_isoraka);
    certification(a, 'Copie conforme du diplome de pharmacie', 'DIP-1991-77', 2);

    -- mariage avec demenagement interne rattache (Mialy rejoint Andry) : 10 000 + 2 000 Ar
    m_andry := acte('MARIAGE', andry, andry, '18/04/2026', 10000, c_tana, f_isoraka);
    mariage(m_andry, mialy, '18/04/2026', NULL, 'Separation de biens', l4);
    a := acte('DEMENAGEMENT_INTERNE', mialy, andry, '18/04/2026', 2000, c_tana, f_analakely, 11, NULL, m_andry,
              'Rejoint Rabe Andry au foyer conjugal (mariage n. 1/2026)');
    demenagement(a, l2, l4, '18/04/2026');
    mvt(mialy, 'DEMENAGEMENT_INTERNE', '18/04/2026', l2, l4, a, 'Demenagement vers Lot IVK 21 Isoraka');
    mvt(andry, 'MARIAGE', '18/04/2026', NULL, NULL, m_andry, 'Mariage avec Ravelojaona Mialy');
    mvt(mialy, 'MARIAGE', '18/04/2026', NULL, NULL, m_andry, 'Mariage avec Rabe Andry');

    a := acte('RESIDENCE', fidy, fidy, '12/05/2026', 2000, c_ambo, f_mahitsy);
    residence(a, l9, 'Dossier d''embauche');

    dc := acte('DECES', solofo, lalao, '04/06/2026', 2000, c_tana, f_isoraka);
    INSERT INTO ACTE_DECES (ID_ACTE, DATE_DECES, HEURE_DECES, LIEU_DECES, CAUSE_DECES)
    VALUES (dc, TO_DATE('03/06/2026', 'DD/MM/YYYY'), '14:20', 'Domicile, Isoraka', 'Maladie');
    UPDATE PERSONNE SET DATE_DECES = TO_DATE('03/06/2026', 'DD/MM/YYYY') WHERE ID = solofo;
    mvt(solofo, 'DECES', '03/06/2026', l3, NULL, dc, 'Deces a Domicile, Isoraka');
    mention(m_solofo, dc, '04/06/2026', 'Mariage dissous par le deces de Andriamanantena Solofo le 03/06/2026');
    a := acte('CERTIFICATION', solofo, lalao, '20/06/2026', 1000, c_tana, f_isoraka);
    certification(a, 'Copie conforme de l acte de deces', 'Dossier succession', 2);

    a := acte('BULLETIN_NAISSANCE', rindra, lalao, '08/07/2026', 1000, c_tana, f_isoraka, 11, n_rindra);
    a := acte('LEGALISATION', jc, jc, '22/07/2026', 1000, c_tana, f_analakely);
    certification(a, 'Signature sur un contrat de bail', 'BAIL-118', 2);

    a := acte('ARRIVEE', volana, volana, '01/08/2026', 2000, c_tana, f_ampefiloha);
    arrivee(a, l5, 'Fianarantsoa I', 'Lot 4 Tsianolondroa', '01/08/2026');
    mvt(volana, 'ARRIVEE', '01/08/2026', NULL, l5, a, 'Arrivee de Fianarantsoa I');
    a := acte('CIN', nomena, voahangy, '18/08/2026', 3000, c_tana, f_ampefiloha);
    cin(a, 'PREMIERE', '101212000010');

    a := acte('RESIDENCE', hery, hery, '09/09/2026', 2000, c_tana, f_isoraka);
    residence(a, l3, 'Inscription au permis de conduire');
    a := acte('LEGALISATION', andry, andry, '14/10/2026', 1000, c_tana, f_isoraka);
    certification(a, 'Signature sur une attestation d emploi', 'ATT-2026-55', 1);

    a := acte('NAISSANCE', kanto, andry, '07/11/2026', 2000, c_tana, f_isoraka);
    naissance(a, '05/11/2026', '23:10', 'CHU Befelatanana', andry, mialy);
    mvt(kanto, 'NAISSANCE', '05/11/2026', NULL, l4, a, 'Naissance a CHU Befelatanana');

    -- demenagement externe avec accompagnant (Nomena suit sa mere)
    a := acte('DEMENAGEMENT_EXTERNE', voahangy, voahangy, '16/11/2026', 5000, c_tana, f_ampefiloha);
    demenagement(a, l5, l8, '16/11/2026');
    INSERT INTO ACTE_PERSONNE (ID, ID_ACTE, ID_PERSONNE, ID_ROLE, NOM, PRENOM)
    SELECT 'APE' || LPAD(GETSEQ_ACTE_PERSONNE, 6, '0'), a, nomena, r.ID, 'Rasolofonirina', 'Nomena' FROM ROLE_PARTICIPANT r WHERE r.NOM = 'ACCOMPAGNANT';
    mvt(voahangy, 'DEMENAGEMENT_EXTERNE', '16/11/2026', l5, l8, a, 'Demenagement vers Lot 22 Mahitsy Ambony');
    mvt(nomena, 'DEMENAGEMENT_EXTERNE', '16/11/2026', l5, l8, a, 'Demenagement vers Lot 22 Mahitsy Ambony');

    a := acte('CERTIFICATION', naina, naina, '02/12/2026', 1000, c_ambo, f_centre);
    certification(a, 'Copie conforme d un titre foncier', 'TF-4521', 3);

    -- non paye (a encaisser) et annule
    a := acte('RESIDENCE', rindra, rindra, '10/12/2026', 2000, c_tana, f_isoraka, 1);
    residence(a, l3, 'Demande de bourse');
    a := acte('LEGALISATION', fidy, fidy, '05/12/2026', 1000, c_ambo, f_mahitsy, 0);
    certification(a, 'Signature sur une demande de stage', NULL, 1);

    COMMIT;
END;
/

-- ============================================================
-- Les autres actes valides dans les mouvements du titulaire (comme ActeCivil.historiser, migration 12122026013)
-- ============================================================
-- Tout acte valide sans mouvement pour son titulaire (certificat, legalisation, CIN...) : un mouvement a la date de l'acte
INSERT INTO MOUVEMENT (ID, ID_PERSONNE, TYPE_MOUVEMENT, DATE_MOUVEMENT, ID_LOGEMENT_DEPART, ID_LOGEMENT_ARRIVEE, ID_ACTE, DESCRIPTION, IDUSER)
SELECT 'MVT' || LPAD(GETSEQ_MOUVEMENT, 6, '0'), a.ID_TITULAIRE, t.CODE, a.DATE_ACTE, NULL, NULL, a.ID, t.NOM, a.IDUSER
FROM ACTE_CIVIL a
JOIN TYPE_ACTE t ON t.ID = a.ID_TYPE_ACTE
WHERE a.ETAT = 11
  AND NOT EXISTS (SELECT 1 FROM MOUVEMENT m WHERE m.ID_ACTE = a.ID AND m.ID_PERSONNE = a.ID_TITULAIRE);

-- ============================================================
-- Adresses des personnes (table ADRESSE : logement, date de debut / fin), deduites des mouvements
-- (comme personne.Adresse.reconstruire, migration 14122026004)
-- ============================================================
DELETE FROM ADRESSE WHERE ID_LOGEMENT IS NOT NULL;
INSERT INTO ADRESSE (ID, IDPERSONNE, ID_LOGEMENT, ADRESSE, DATE_DEBUT, DATE_FIN, MOTIF_ENTREE, ID_ACTE, ETAT)
SELECT 'ADR' || LPAD(GETSEQ_ADRESSE, 6, '0'), IDPERSONNE, ID_LOGEMENT, ADRESSE, DATE_DEBUT, DATE_FIN, MOTIF_ENTREE, ID_ACTE, ETAT
FROM ADRESSE_CALCUL;

COMMIT;

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

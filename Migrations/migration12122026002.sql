-- ============================================================
-- MIGRATION 12/12/2026 n°002 : ACTES, TARIFS, MOUVEMENTS, BUDGET
-- Reprend la conception de migration10122026001.sql (bloc commente),
-- avec ces evolutions :
--   * TYPE_ACTE porte le PRIX (modifiable), la classe C# de detail
--     (CLASSE_DETAIL) et un type d'acte prerequis (ID_TYPE_REQUIS) :
--     un nouveau type d'acte s'ajoute par une simple ligne.
--   * ACTE_CIVIL : un acte lie 2 personnes : ID_DEMANDEUR (celle qui
--     le prend) et ID_TITULAIRE (celle a qui il appartient).
--     MONTANT = prix fige a la creation (le budget ne change pas si
--     le tarif change ensuite). ID_ACTE_LIE : acte de reference
--     (bulletin -> naissance, divorce -> mariage).
--     ETAT : 1 = cree (non paye), 11 = valide (paye, effets appliques),
--     0 = annule. ID_OFFICIER retire (table retiree de la conception).
--   * Tables de detail : PK ID_ACTE -> ACTE_CIVIL, sans colonne
--     ID_TYPE_ACTE : plusieurs types partagent une table (certification
--     et legalisation, demenagement interne et externe) ; la coherence
--     type/detail est garantie par TYPE_ACTE.CLASSE_DETAIL.
--   * MOUVEMENT remplace PERSONNE_LOGEMENT : historique de tous les
--     mouvements d'une personne (naissance, deces, mariage, divorce,
--     demenagements), avec logement de depart et d'arrivee.
--   * PERSONNE.DATE_DECES.
--   * Familles (FAMILLE...) : non reprises ici, les liens parents /
--     conjoint viennent des actes (naissance, mariage).
-- Script REJOUABLE. Prerequis : migration10122026001.sql
-- ============================================================

SET SQLBLANKLINES ON

DECLARE
    PROCEDURE ddl(p_sql VARCHAR2) IS
    BEGIN
        EXECUTE IMMEDIATE p_sql;
    EXCEPTION
        WHEN OTHERS THEN
            IF SQLCODE NOT IN (-955, -1430, -2260, -2261, -2264, -2275, -1408, -1442) THEN
                RAISE;
            END IF;
    END;
BEGIN
    -- ========================================================
    -- 1. PERSONNE : date de deces
    -- ========================================================
    ddl('ALTER TABLE PERSONNE ADD (DATE_DECES DATE)');

    -- ========================================================
    -- 2. TYPES D'ACTES ET TARIFS
    -- ========================================================
    ddl('CREATE TABLE TYPE_ACTE (
            ID             VARCHAR2(36) PRIMARY KEY,
            CODE           VARCHAR2(30) NOT NULL,
            NOM            VARCHAR2(150) NOT NULL,
            DESCRIPTION    VARCHAR2(255),
            PRIX           NUMBER(14,2) DEFAULT 0 NOT NULL,
            CLASSE_DETAIL  VARCHAR2(100),
            ID_TYPE_REQUIS VARCHAR2(36),
            ACTIF          NUMBER(1) DEFAULT 1 NOT NULL,
            RANG           NUMBER(3) DEFAULT 0,
            CONSTRAINT UQ_TYPE_CODE UNIQUE (CODE),
            CONSTRAINT UQ_TYPE_NOM UNIQUE (NOM),
            CONSTRAINT CK_TYPE_PRIX CHECK (PRIX >= 0),
            CONSTRAINT CK_TYPE_ACTIF CHECK (ACTIF IN (0, 1)),
            CONSTRAINT FK_TYPE_REQUIS FOREIGN KEY (ID_TYPE_REQUIS) REFERENCES TYPE_ACTE(ID)
        )');

    ddl('CREATE TABLE ROLE_PARTICIPANT (
            ID      VARCHAR2(36) PRIMARY KEY,
            NOM     VARCHAR2(100) NOT NULL,
            CONSTRAINT UQ_ROLE_PART UNIQUE (NOM)
        )');

    -- ========================================================
    -- 3. TABLE PRINCIPALE DES ACTES
    --    (nommee ACTE_CIVIL : une table ACTE existe deja)
    -- ========================================================
    ddl('CREATE TABLE ACTE_CIVIL (
            ID             VARCHAR2(36) PRIMARY KEY,
            NUMERO_ACTE    NUMBER(6) NOT NULL,
            ANNEE_REGISTRE NUMBER(4) NOT NULL,
            ID_TYPE_ACTE   VARCHAR2(36) NOT NULL,
            ID_COMMUNE     VARCHAR2(36) NOT NULL,
            ID_TITULAIRE   VARCHAR2(36) NOT NULL,
            ID_DEMANDEUR   VARCHAR2(36) NOT NULL,
            ID_ACTE_LIE    VARCHAR2(36),
            DATE_ACTE      DATE NOT NULL,
            MONTANT        NUMBER(14,2) DEFAULT 0 NOT NULL,
            ETAT           NUMBER(2) DEFAULT 1 NOT NULL,
            IDUSER         VARCHAR2(50),
            OBSERVATION    VARCHAR2(1000),
            CONSTRAINT FK_ACT_TYPE      FOREIGN KEY (ID_TYPE_ACTE) REFERENCES TYPE_ACTE(ID),
            CONSTRAINT FK_ACT_COMMUNE   FOREIGN KEY (ID_COMMUNE)   REFERENCES COMMUNE(ID),
            CONSTRAINT FK_ACT_TITULAIRE FOREIGN KEY (ID_TITULAIRE) REFERENCES PERSONNE(ID),
            CONSTRAINT FK_ACT_DEMANDEUR FOREIGN KEY (ID_DEMANDEUR) REFERENCES PERSONNE(ID),
            CONSTRAINT FK_ACT_LIE       FOREIGN KEY (ID_ACTE_LIE)  REFERENCES ACTE_CIVIL(ID),
            CONSTRAINT CK_ACT_NUMERO  CHECK (NUMERO_ACTE > 0),
            CONSTRAINT CK_ACT_ANNEE   CHECK (ANNEE_REGISTRE = EXTRACT(YEAR FROM DATE_ACTE)),
            CONSTRAINT CK_ACT_ETAT    CHECK (ETAT IN (0, 1, 11)),
            CONSTRAINT CK_ACT_MONTANT CHECK (MONTANT >= 0),
            CONSTRAINT CK_ACT_LIE     CHECK (ID_ACTE_LIE IS NULL OR ID_ACTE_LIE <> ID),
            CONSTRAINT UQ_ACT_NUMERO  UNIQUE (ID_COMMUNE, ID_TYPE_ACTE, ANNEE_REGISTRE, NUMERO_ACTE)
        )');

    -- autres participants (temoins, accompagnants d'un demenagement...)
    -- NOM, PRENOM : tels que declares le jour de l'acte
    ddl('CREATE TABLE ACTE_PERSONNE (
            ID          VARCHAR2(36) PRIMARY KEY,
            ID_ACTE     VARCHAR2(36) NOT NULL,
            ID_PERSONNE VARCHAR2(36) NOT NULL,
            ID_ROLE     VARCHAR2(36) NOT NULL,
            NOM         VARCHAR2(150),
            PRENOM      VARCHAR2(150),
            CONSTRAINT FK_AP_ACTE FOREIGN KEY (ID_ACTE)     REFERENCES ACTE_CIVIL(ID),
            CONSTRAINT FK_AP_PERS FOREIGN KEY (ID_PERSONNE) REFERENCES PERSONNE(ID),
            CONSTRAINT FK_AP_ROLE FOREIGN KEY (ID_ROLE)     REFERENCES ROLE_PARTICIPANT(ID),
            CONSTRAINT UQ_AP_PARTICIPANT UNIQUE (ID_ACTE, ID_PERSONNE, ID_ROLE)
        )');

    -- mentions en marge d'un acte valide (deces, mariage, divorce...)
    ddl('CREATE TABLE MENTION_MARGINALE (
            ID              VARCHAR2(36) PRIMARY KEY,
            ID_ACTE         VARCHAR2(36) NOT NULL,
            ID_ACTE_ORIGINE VARCHAR2(36),
            DATE_MENTION    DATE NOT NULL,
            TEXTE           VARCHAR2(1000) NOT NULL,
            IDUSER          VARCHAR2(50),
            CONSTRAINT FK_MM_ACTE    FOREIGN KEY (ID_ACTE)         REFERENCES ACTE_CIVIL(ID),
            CONSTRAINT FK_MM_ORIGINE FOREIGN KEY (ID_ACTE_ORIGINE) REFERENCES ACTE_CIVIL(ID),
            CONSTRAINT CK_MM_ORIGINE CHECK (ID_ACTE_ORIGINE IS NULL OR ID_ACTE_ORIGINE <> ID_ACTE)
        )');

    -- ========================================================
    -- 4. TABLES DE DETAIL (une ligne par acte)
    -- ========================================================
    ddl('CREATE TABLE ACTE_NAISSANCE (
            ID_ACTE         VARCHAR2(36) PRIMARY KEY,
            DATE_NAISSANCE  DATE NOT NULL,
            HEURE_NAISSANCE VARCHAR2(5),
            LIEU_NAISSANCE  VARCHAR2(255),
            ID_PERE         VARCHAR2(36),
            ID_MERE         VARCHAR2(36),
            CONSTRAINT FK_AN_ACTE FOREIGN KEY (ID_ACTE) REFERENCES ACTE_CIVIL(ID),
            CONSTRAINT FK_AN_PERE FOREIGN KEY (ID_PERE) REFERENCES PERSONNE(ID),
            CONSTRAINT FK_AN_MERE FOREIGN KEY (ID_MERE) REFERENCES PERSONNE(ID),
            CONSTRAINT CK_AN_HEURE CHECK (HEURE_NAISSANCE IS NULL
                OR REGEXP_LIKE(HEURE_NAISSANCE, ''^([01][0-9]|2[0-3]):[0-5][0-9]$''))
        )');

    ddl('CREATE TABLE ACTE_MARIAGE (
            ID_ACTE            VARCHAR2(36) PRIMARY KEY,
            ID_CONJOINT        VARCHAR2(36) NOT NULL,
            DATE_CELEBRATION   DATE NOT NULL,
            LIEU_CELEBRATION   VARCHAR2(255),
            REGIME_MATRIMONIAL VARCHAR2(100),
            CONSTRAINT FK_AM_ACTE     FOREIGN KEY (ID_ACTE)     REFERENCES ACTE_CIVIL(ID),
            CONSTRAINT FK_AM_CONJOINT FOREIGN KEY (ID_CONJOINT) REFERENCES PERSONNE(ID)
        )');

    ddl('CREATE TABLE ACTE_DECES (
            ID_ACTE     VARCHAR2(36) PRIMARY KEY,
            DATE_DECES  DATE NOT NULL,
            HEURE_DECES VARCHAR2(5),
            LIEU_DECES  VARCHAR2(255),
            CAUSE_DECES VARCHAR2(255),
            CONSTRAINT FK_AD_ACTE FOREIGN KEY (ID_ACTE) REFERENCES ACTE_CIVIL(ID),
            CONSTRAINT CK_AD_HEURE CHECK (HEURE_DECES IS NULL
                OR REGEXP_LIKE(HEURE_DECES, ''^([01][0-9]|2[0-3]):[0-5][0-9]$''))
        )');

    -- decisions de justice : divorce (adoption, tutelle : types inactifs)
    ddl('CREATE TABLE ACTE_JUGEMENT (
            ID_ACTE            VARCHAR2(36) PRIMARY KEY,
            DATE_DECISION      DATE NOT NULL,
            JURIDICTION        VARCHAR2(150),
            REFERENCE_DECISION VARCHAR2(100),
            CONSTRAINT FK_AJ_ACTE FOREIGN KEY (ID_ACTE) REFERENCES ACTE_CIVIL(ID)
        )');

    ddl('CREATE TABLE ACTE_RESIDENCE (
            ID_ACTE     VARCHAR2(36) PRIMARY KEY,
            ID_LOGEMENT VARCHAR2(36) NOT NULL,
            DATE_DEBUT  DATE,
            MOTIF       VARCHAR2(255),
            CONSTRAINT FK_AR_ACTE     FOREIGN KEY (ID_ACTE)     REFERENCES ACTE_CIVIL(ID),
            CONSTRAINT FK_AR_LOGEMENT FOREIGN KEY (ID_LOGEMENT) REFERENCES LOGEMENT(ID)
        )');

    -- certification de copie conforme et legalisation de signature
    ddl('CREATE TABLE ACTE_CERTIFICATION (
            ID_ACTE             VARCHAR2(36) PRIMARY KEY,
            OBJET_CERTIFICATION VARCHAR2(255) NOT NULL,
            REFERENCE_DOCUMENT  VARCHAR2(100),
            NOMBRE_PAGES        NUMBER(4) DEFAULT 1,
            CONSTRAINT FK_AC_ACTE FOREIGN KEY (ID_ACTE) REFERENCES ACTE_CIVIL(ID),
            CONSTRAINT CK_AC_PAGES CHECK (NOMBRE_PAGES IS NULL OR NOMBRE_PAGES >= 0)
        )');

    -- demenagement interne (entre fokontany) et externe (vers une autre commune,
    -- dans le systeme : ID_LOGEMENT_ARRIVEE, ou hors systeme : COMMUNE_DESTINATION)
    ddl('CREATE TABLE ACTE_DEMENAGEMENT (
            ID_ACTE             VARCHAR2(36) PRIMARY KEY,
            ID_LOGEMENT_DEPART  VARCHAR2(36) NOT NULL,
            ID_LOGEMENT_ARRIVEE VARCHAR2(36),
            COMMUNE_DESTINATION VARCHAR2(150),
            ADRESSE_DESTINATION VARCHAR2(255),
            DATE_DEMENAGEMENT   DATE NOT NULL,
            CONSTRAINT FK_ADM_ACTE    FOREIGN KEY (ID_ACTE)             REFERENCES ACTE_CIVIL(ID),
            CONSTRAINT FK_ADM_DEPART  FOREIGN KEY (ID_LOGEMENT_DEPART)  REFERENCES LOGEMENT(ID),
            CONSTRAINT FK_ADM_ARRIVEE FOREIGN KEY (ID_LOGEMENT_ARRIVEE) REFERENCES LOGEMENT(ID),
            CONSTRAINT CK_ADM_DEST CHECK (ID_LOGEMENT_ARRIVEE IS NOT NULL OR COMMUNE_DESTINATION IS NOT NULL),
            CONSTRAINT CK_ADM_DIFF CHECK (ID_LOGEMENT_ARRIVEE IS NULL OR ID_LOGEMENT_ARRIVEE <> ID_LOGEMENT_DEPART)
        )');

    -- certificat pour la carte d'identite nationale
    ddl('CREATE TABLE ACTE_CIN (
            ID_ACTE    VARCHAR2(36) PRIMARY KEY,
            NATURE     VARCHAR2(20) NOT NULL,
            NUMERO_CIN VARCHAR2(12),
            CONSTRAINT FK_ACIN_ACTE FOREIGN KEY (ID_ACTE) REFERENCES ACTE_CIVIL(ID),
            CONSTRAINT CK_ACIN_NATURE CHECK (NATURE IN (''PREMIERE'', ''DUPLICATA'', ''RENOUVELLEMENT'')),
            CONSTRAINT CK_ACIN_NUMERO CHECK (NUMERO_CIN IS NULL OR REGEXP_LIKE(NUMERO_CIN, ''^[0-9]{12}$''))
        )');

    -- ========================================================
    -- 5. MOUVEMENTS (historique, remplace PERSONNE_LOGEMENT)
    --    TYPE_MOUVEMENT : NAISSANCE, DECES, MARIAGE, DIVORCE,
    --    DEMENAGEMENT_INTERNE, DEMENAGEMENT_EXTERNE (liste ouverte)
    -- ========================================================
    ddl('CREATE TABLE MOUVEMENT (
            ID                  VARCHAR2(36) PRIMARY KEY,
            ID_PERSONNE         VARCHAR2(36) NOT NULL,
            TYPE_MOUVEMENT      VARCHAR2(30) NOT NULL,
            DATE_MOUVEMENT      DATE NOT NULL,
            ID_LOGEMENT_DEPART  VARCHAR2(36),
            ID_LOGEMENT_ARRIVEE VARCHAR2(36),
            ID_ACTE             VARCHAR2(36),
            DESCRIPTION         VARCHAR2(500),
            IDUSER              VARCHAR2(50),
            CONSTRAINT FK_MVT_PERS    FOREIGN KEY (ID_PERSONNE)         REFERENCES PERSONNE(ID),
            CONSTRAINT FK_MVT_DEPART  FOREIGN KEY (ID_LOGEMENT_DEPART)  REFERENCES LOGEMENT(ID),
            CONSTRAINT FK_MVT_ARRIVEE FOREIGN KEY (ID_LOGEMENT_ARRIVEE) REFERENCES LOGEMENT(ID),
            CONSTRAINT FK_MVT_ACTE    FOREIGN KEY (ID_ACTE)             REFERENCES ACTE_CIVIL(ID)
        )');

    -- ========================================================
    -- 6. INDEX
    -- ========================================================
    ddl('CREATE INDEX IDX_ACT_TYPE      ON ACTE_CIVIL(ID_TYPE_ACTE)');
    ddl('CREATE INDEX IDX_ACT_DATE      ON ACTE_CIVIL(DATE_ACTE)');
    ddl('CREATE INDEX IDX_ACT_TITULAIRE ON ACTE_CIVIL(ID_TITULAIRE)');
    ddl('CREATE INDEX IDX_ACT_DEMANDEUR ON ACTE_CIVIL(ID_DEMANDEUR)');
    ddl('CREATE INDEX IDX_AP_PERS       ON ACTE_PERSONNE(ID_PERSONNE)');
    ddl('CREATE INDEX IDX_MM_ACTE       ON MENTION_MARGINALE(ID_ACTE)');
    ddl('CREATE INDEX IDX_AM_CONJOINT   ON ACTE_MARIAGE(ID_CONJOINT)');
    ddl('CREATE INDEX IDX_MVT_PERS      ON MOUVEMENT(ID_PERSONNE)');
    ddl('CREATE INDEX IDX_MVT_DATE      ON MOUVEMENT(DATE_MOUVEMENT)');

    -- ========================================================
    -- 7. SEQUENCES (fonctions GETSEQ_* plus bas)
    --    TAC, ROL, ACT, APE, MEN, MVT
    -- ========================================================
    ddl('CREATE SEQUENCE SEQ_TYPE_ACTE         START WITH 1 INCREMENT BY 1');
    ddl('CREATE SEQUENCE SEQ_ROLE_PARTICIPANT  START WITH 1 INCREMENT BY 1');
    ddl('CREATE SEQUENCE SEQ_ACTE_CIVIL        START WITH 1 INCREMENT BY 1');
    ddl('CREATE SEQUENCE SEQ_ACTE_PERSONNE     START WITH 1 INCREMENT BY 1');
    ddl('CREATE SEQUENCE SEQ_MENTION_MARGINALE START WITH 1 INCREMENT BY 1');
    ddl('CREATE SEQUENCE SEQ_MOUVEMENT         START WITH 1 INCREMENT BY 1');
END;
/

CREATE OR REPLACE FUNCTION GETSEQ_TYPE_ACTE RETURN NUMBER IS RETOUR NUMBER;
BEGIN SELECT SEQ_TYPE_ACTE.NEXTVAL INTO RETOUR FROM DUAL; RETURN RETOUR; END;
/
CREATE OR REPLACE FUNCTION GETSEQ_ROLE_PARTICIPANT RETURN NUMBER IS RETOUR NUMBER;
BEGIN SELECT SEQ_ROLE_PARTICIPANT.NEXTVAL INTO RETOUR FROM DUAL; RETURN RETOUR; END;
/
CREATE OR REPLACE FUNCTION GETSEQ_ACTE_CIVIL RETURN NUMBER IS RETOUR NUMBER;
BEGIN SELECT SEQ_ACTE_CIVIL.NEXTVAL INTO RETOUR FROM DUAL; RETURN RETOUR; END;
/
CREATE OR REPLACE FUNCTION GETSEQ_ACTE_PERSONNE RETURN NUMBER IS RETOUR NUMBER;
BEGIN SELECT SEQ_ACTE_PERSONNE.NEXTVAL INTO RETOUR FROM DUAL; RETURN RETOUR; END;
/
CREATE OR REPLACE FUNCTION GETSEQ_MENTION_MARGINALE RETURN NUMBER IS RETOUR NUMBER;
BEGIN SELECT SEQ_MENTION_MARGINALE.NEXTVAL INTO RETOUR FROM DUAL; RETURN RETOUR; END;
/
CREATE OR REPLACE FUNCTION GETSEQ_MOUVEMENT RETURN NUMBER IS RETOUR NUMBER;
BEGIN SELECT SEQ_MOUVEMENT.NEXTVAL INTO RETOUR FROM DUAL; RETURN RETOUR; END;
/

-- ============================================================
-- 8. DONNEES DE REFERENCE : types d'actes (prix en Ariary,
--    modifiables dans Actes > Types d'actes et tarifs) et roles.
--    Les ID TYPE-00x de la conception sont conserves ; le code C#
--    se base sur CODE, jamais sur ID.
-- ============================================================

MERGE INTO TYPE_ACTE t
USING (
    SELECT 'TYPE-001' ID, 'NAISSANCE' CODE, 'Acte de naissance' NOM, 'Declaration de naissance' DESCRIPTION, 2000 PRIX, 'acte.ActeNaissance' CLASSE_DETAIL, NULL REQUIS, 1 ACTIF, 1 RANG FROM DUAL UNION ALL
    SELECT 'TYPE-013', 'BULLETIN_NAISSANCE', 'Bulletin de naissance', 'Copie d''un acte de naissance enregistre', 1000, NULL, 'TYPE-001', 1, 2 FROM DUAL UNION ALL
    SELECT 'TYPE-003', 'DECES', 'Acte de deces', 'Declaration de deces', 2000, 'acte.ActeDeces', NULL, 1, 3 FROM DUAL UNION ALL
    SELECT 'TYPE-007', 'RESIDENCE', 'Certificat de residence', 'Atteste que la personne reside dans la commune', 2000, 'acte.ActeResidence', NULL, 1, 4 FROM DUAL UNION ALL
    SELECT 'TYPE-002', 'MARIAGE', 'Acte de mariage', 'Un des epoux au moins doit resider dans la commune', 10000, 'acte.ActeMariage', NULL, 1, 5 FROM DUAL UNION ALL
    SELECT 'TYPE-004', 'DIVORCE', 'Acte de divorce', 'Transcription d''un jugement de divorce', 10000, 'acte.ActeJugement', 'TYPE-002', 1, 6 FROM DUAL UNION ALL
    SELECT 'TYPE-008', 'CERTIFICATION', 'Certification de copie conforme', 'Copie conforme d''un document', 1000, 'acte.ActeCertification', NULL, 1, 7 FROM DUAL UNION ALL
    SELECT 'TYPE-009', 'LEGALISATION', 'Legalisation de signature', 'Legalisation d''une signature', 1000, 'acte.ActeCertification', NULL, 1, 8 FROM DUAL UNION ALL
    SELECT 'TYPE-010', 'DEMENAGEMENT_INTERNE', 'Demenagement interne', 'Changement de logement entre fokontany de la meme commune', 2000, 'acte.ActeDemenagement', NULL, 1, 9 FROM DUAL UNION ALL
    SELECT 'TYPE-011', 'DEMENAGEMENT_EXTERNE', 'Demenagement externe', 'Depart vers une autre commune', 5000, 'acte.ActeDemenagement', NULL, 1, 10 FROM DUAL UNION ALL
    SELECT 'TYPE-012', 'CIN', 'Certificat pour CIN', 'Premiere demande, duplicata ou renouvellement de la CIN', 3000, 'acte.ActeCin', NULL, 1, 11 FROM DUAL UNION ALL
    SELECT 'TYPE-005', 'ADOPTION', 'Acte d''adoption', 'Transcription d''un jugement d''adoption', 0, 'acte.ActeJugement', NULL, 0, 20 FROM DUAL UNION ALL
    SELECT 'TYPE-006', 'TUTELLE', 'Acte de tutelle', 'Transcription d''un jugement de tutelle', 0, 'acte.ActeJugement', NULL, 0, 21 FROM DUAL
) s ON (t.ID = s.ID)
WHEN NOT MATCHED THEN INSERT (ID, CODE, NOM, DESCRIPTION, PRIX, CLASSE_DETAIL, ID_TYPE_REQUIS, ACTIF, RANG)
VALUES (s.ID, s.CODE, s.NOM, s.DESCRIPTION, s.PRIX, s.CLASSE_DETAIL, NULL, s.ACTIF, s.RANG);

-- prerequis (apres insertion : cle etrangere vers TYPE_ACTE)
UPDATE TYPE_ACTE SET ID_TYPE_REQUIS = 'TYPE-001' WHERE ID = 'TYPE-013' AND ID_TYPE_REQUIS IS NULL;
UPDATE TYPE_ACTE SET ID_TYPE_REQUIS = 'TYPE-002' WHERE ID = 'TYPE-004' AND ID_TYPE_REQUIS IS NULL;

MERGE INTO ROLE_PARTICIPANT r
USING (
    SELECT 'PART-004' ID, 'DECLARANT' NOM FROM DUAL UNION ALL
    SELECT 'PART-005', 'TEMOIN' FROM DUAL UNION ALL
    SELECT 'PART-014', 'ACCOMPAGNANT' FROM DUAL UNION ALL
    SELECT 'PART-009', 'ADOPTANT' FROM DUAL UNION ALL
    SELECT 'PART-010', 'ADOPTE' FROM DUAL UNION ALL
    SELECT 'PART-011', 'TUTEUR' FROM DUAL UNION ALL
    SELECT 'PART-012', 'PUPILLE' FROM DUAL UNION ALL
    SELECT 'PART-015', 'INTERPRETE' FROM DUAL
) s ON (r.ID = s.ID)
WHEN NOT MATCHED THEN INSERT (ID, NOM) VALUES (s.ID, s.NOM);

-- ============================================================
-- 9. VUES
-- ============================================================

-- personne : etat civil + residence (+ DATE_DECES, NOM_COMPLET pour les listes)
CREATE OR REPLACE VIEW PERSONNE_LIB AS
SELECT p.ID, p.NOM, p.PRENOM, p.DATE_NAISSANCE, p.LIEU_NAISSANCE, p.SEXE,
       p.NUMERO_CIN, p.NATIONALITE, p.PROFESSION, p.TELEPHONE, p.ADRESSE,
       p.ID_LOGEMENT, p.DATE_DECES,
       p.NOM || NVL2(p.PRENOM, ' ' || p.PRENOM, '') || ' (' || p.ID || ')' AS NOM_COMPLET,
       l.ADRESSE AS ADRESSE_LOGEMENT,
       l.ID_FOKONTANY,
       f.NOM AS NOM_FOKONTANY,
       f.ID_COMMUNE,
       c.NOM AS NOM_COMMUNE
FROM PERSONNE p
LEFT JOIN LOGEMENT l  ON l.ID = p.ID_LOGEMENT
LEFT JOIN FOKONTANY f ON f.ID = l.ID_FOKONTANY
LEFT JOIN COMMUNE c   ON c.ID = f.ID_COMMUNE;

-- logement : libelle complet pour les listes deroulantes
CREATE OR REPLACE VIEW LOGEMENT_LIB AS
SELECT l.ID, l.ADRESSE, l.LATITUDE, l.LONGITUDE, l.ID_FOKONTANY,
       f.NOM AS NOM_FOKONTANY,
       f.ID_COMMUNE,
       c.NOM AS NOM_COMMUNE,
       (SELECT COUNT(*) FROM PERSONNE p WHERE p.ID_LOGEMENT = l.ID) AS NB_PERSONNE,
       l.ADRESSE || ' - ' || f.NOM || ' (' || c.NOM || ')' AS LIBELLE_COMPLET
FROM LOGEMENT l
JOIN FOKONTANY f ON f.ID = l.ID_FOKONTANY
JOIN COMMUNE c   ON c.ID = f.ID_COMMUNE;

CREATE OR REPLACE VIEW TYPE_ACTE_LIB AS
SELECT t.ID, t.CODE, t.NOM, t.DESCRIPTION, t.PRIX, t.CLASSE_DETAIL, t.ID_TYPE_REQUIS, t.ACTIF, t.RANG,
       r.NOM AS NOM_TYPE_REQUIS,
       CASE t.ACTIF WHEN 1 THEN 'Actif' ELSE 'Inactif' END AS ACTIF_LIB
FROM TYPE_ACTE t
LEFT JOIN TYPE_ACTE r ON r.ID = t.ID_TYPE_REQUIS;

CREATE OR REPLACE VIEW ACTE_CIVIL_LIB AS
SELECT a.ID, a.NUMERO_ACTE, a.ANNEE_REGISTRE, a.ID_TYPE_ACTE, a.ID_COMMUNE, a.ID_TITULAIRE,
       a.ID_DEMANDEUR, a.ID_ACTE_LIE, a.DATE_ACTE, a.MONTANT, a.ETAT, a.IDUSER, a.OBSERVATION,
       a.NUMERO_ACTE || '/' || a.ANNEE_REGISTRE AS NUMERO_REGISTRE,
       t.CODE AS CODE_TYPE,
       t.NOM AS NOM_TYPE,
       c.NOM AS NOM_COMMUNE,
       pt.NOM || NVL2(pt.PRENOM, ' ' || pt.PRENOM, '') AS NOM_TITULAIRE,
       pd.NOM || NVL2(pd.PRENOM, ' ' || pd.PRENOM, '') AS NOM_DEMANDEUR,
       CASE a.ETAT WHEN 0 THEN 'Annule' WHEN 1 THEN 'Cree (non paye)' WHEN 11 THEN 'Valide (paye)' ELSE 'Autre' END AS ETAT_LIB
FROM ACTE_CIVIL a
JOIN TYPE_ACTE t ON t.ID = a.ID_TYPE_ACTE
JOIN COMMUNE c   ON c.ID = a.ID_COMMUNE
JOIN PERSONNE pt ON pt.ID = a.ID_TITULAIRE
JOIN PERSONNE pd ON pd.ID = a.ID_DEMANDEUR;

CREATE OR REPLACE VIEW ACTE_PERSONNE_LIB AS
SELECT ap.ID, ap.ID_ACTE, ap.ID_PERSONNE, ap.ID_ROLE, ap.NOM, ap.PRENOM, r.NOM AS NOM_ROLE
FROM ACTE_PERSONNE ap
JOIN ROLE_PARTICIPANT r ON r.ID = ap.ID_ROLE;

-- toutes les personnes impliquees dans un acte, avec leur role
CREATE OR REPLACE VIEW ACTE_IMPLICATION AS
SELECT a.ID AS ID_ACTE, a.ID_TITULAIRE AS ID_PERSONNE, 'TITULAIRE' AS ROLE FROM ACTE_CIVIL a
UNION ALL SELECT a.ID, a.ID_DEMANDEUR, 'DEMANDEUR' FROM ACTE_CIVIL a WHERE a.ID_DEMANDEUR <> a.ID_TITULAIRE
UNION ALL SELECT m.ID_ACTE, m.ID_CONJOINT, 'CONJOINT' FROM ACTE_MARIAGE m
UNION ALL SELECT n.ID_ACTE, n.ID_PERE, 'PERE' FROM ACTE_NAISSANCE n WHERE n.ID_PERE IS NOT NULL
UNION ALL SELECT n.ID_ACTE, n.ID_MERE, 'MERE' FROM ACTE_NAISSANCE n WHERE n.ID_MERE IS NOT NULL
UNION ALL SELECT ap.ID_ACTE, ap.ID_PERSONNE, r.NOM FROM ACTE_PERSONNE ap JOIN ROLE_PARTICIPANT r ON r.ID = ap.ID_ROLE;

-- actes d'une personne (fiche personne)
CREATE OR REPLACE VIEW PERSONNE_ACTE_LIB AS
SELECT al.*, i.ID_PERSONNE, i.ROLE
FROM ACTE_IMPLICATION i
JOIN ACTE_CIVIL_LIB al ON al.ID = i.ID_ACTE;

CREATE OR REPLACE VIEW MOUVEMENT_LIB AS
SELECT m.ID, m.ID_PERSONNE, m.TYPE_MOUVEMENT, m.DATE_MOUVEMENT, m.ID_LOGEMENT_DEPART,
       m.ID_LOGEMENT_ARRIVEE, m.ID_ACTE, m.DESCRIPTION, m.IDUSER,
       p.NOM || NVL2(p.PRENOM, ' ' || p.PRENOM, '') AS NOM_PERSONNE,
       ld.ADRESSE || NVL2(fd.NOM, ' - ' || fd.NOM, '') AS ADRESSE_DEPART,
       cd.ID AS ID_COMMUNE_DEPART,
       cd.NOM AS NOM_COMMUNE_DEPART,
       la.ADRESSE || NVL2(fa.NOM, ' - ' || fa.NOM, '') AS ADRESSE_ARRIVEE,
       ca.ID AS ID_COMMUNE_ARRIVEE,
       ca.NOM AS NOM_COMMUNE_ARRIVEE
FROM MOUVEMENT m
JOIN PERSONNE p       ON p.ID = m.ID_PERSONNE
LEFT JOIN LOGEMENT ld  ON ld.ID = m.ID_LOGEMENT_DEPART
LEFT JOIN FOKONTANY fd ON fd.ID = ld.ID_FOKONTANY
LEFT JOIN COMMUNE cd   ON cd.ID = fd.ID_COMMUNE
LEFT JOIN LOGEMENT la  ON la.ID = m.ID_LOGEMENT_ARRIVEE
LEFT JOIN FOKONTANY fa ON fa.ID = la.ID_FOKONTANY
LEFT JOIN COMMUNE ca   ON ca.ID = fa.ID_COMMUNE;

-- budget : recettes des actes VALIDES (payes) par commune, type et mois
CREATE OR REPLACE VIEW BUDGET_ACTE AS
SELECT a.ID_COMMUNE, c.NOM AS NOM_COMMUNE, a.ID_TYPE_ACTE, t.CODE AS CODE_TYPE, t.NOM AS NOM_TYPE,
       EXTRACT(YEAR FROM a.DATE_ACTE) AS ANNEE, EXTRACT(MONTH FROM a.DATE_ACTE) AS MOIS,
       COUNT(*) AS NB_ACTE, SUM(a.MONTANT) AS MONTANT_TOTAL
FROM ACTE_CIVIL a
JOIN COMMUNE c   ON c.ID = a.ID_COMMUNE
JOIN TYPE_ACTE t ON t.ID = a.ID_TYPE_ACTE
WHERE a.ETAT = 11
GROUP BY a.ID_COMMUNE, c.NOM, a.ID_TYPE_ACTE, t.CODE, t.NOM,
         EXTRACT(YEAR FROM a.DATE_ACTE), EXTRACT(MONTH FROM a.DATE_ACTE);

-- ============================================================
-- 10. MENU : Actes + carte des logements (sous Commune)
-- ============================================================

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
SELECT 'MENDYNACTE01', 'Actes', 'description', NULL, 22, 1, NULL FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM MENUDYNAMIQUE WHERE ID = 'MENDYNACTE01');

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
SELECT 'MENDYNACTE02', 'Nouvel acte', 'note_add', 'module.jsp?but=acte/acte-choix.jsp', 1, 2, 'MENDYNACTE01' FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM MENUDYNAMIQUE WHERE ID = 'MENDYNACTE02');

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
SELECT 'MENDYNACTE03', 'Registre des actes', 'list_alt', 'module.jsp?but=acte/acte-liste.jsp', 2, 2, 'MENDYNACTE01' FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM MENUDYNAMIQUE WHERE ID = 'MENDYNACTE03');

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
SELECT 'MENDYNACTE04', 'Mouvements', 'swap_horiz', 'module.jsp?but=acte/mouvement-liste.jsp', 3, 2, 'MENDYNACTE01' FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM MENUDYNAMIQUE WHERE ID = 'MENDYNACTE04');

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
SELECT 'MENDYNACTE05', 'Budget (recettes)', 'payments', 'module.jsp?but=acte/budget.jsp', 4, 2, 'MENDYNACTE01' FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM MENUDYNAMIQUE WHERE ID = 'MENDYNACTE05');

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
SELECT 'MENDYNACTE06', 'Types d''actes et tarifs', 'sell', 'module.jsp?but=acte/typeacte-liste.jsp', 5, 2, 'MENDYNACTE01' FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM MENUDYNAMIQUE WHERE ID = 'MENDYNACTE06');

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
SELECT 'MENDYNCOMMUNE06', 'Carte des logements', 'map', 'module.jsp?but=commune/logement-carte.jsp', 5, 2, 'MENDYNCOMMUNE01' FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM MENUDYNAMIQUE WHERE ID = 'MENDYNCOMMUNE06');

INSERT INTO USERMENU (ID, REFUSER, IDMENU, INTERDIT)
SELECT 'UMACTE01', '*', 'MENDYNACTE01', 0 FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM USERMENU WHERE ID = 'UMACTE01');

COMMIT;

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

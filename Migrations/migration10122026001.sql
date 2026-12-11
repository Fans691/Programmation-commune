-- ============================================================
-- PROJET : GESTION DES ACTES COMMUNAUX
-- SGBD   : ORACLE 11G
--
-- Les utilisateurs et leurs roles ne sont pas crees ici : ce sont
-- les tables UTILISATEUR et ROLES du framework APJ (login).
-- ============================================================

-- SQL*Plus : accepter les lignes vides a l'interieur des CREATE TABLE
SET SQLBLANKLINES ON

-- ============================================================
-- 1. GESTION ADMINISTRATIVE ET GEOGRAPHIQUE
-- ============================================================

CREATE TABLE COMMUNE (
    ID          VARCHAR2(36) PRIMARY KEY,
    NOM         VARCHAR2(150) NOT NULL,
    ADRESSE     VARCHAR2(255),
    TELEPHONE   VARCHAR2(30),

    CONSTRAINT UQ_COMMUNE_NOM UNIQUE (NOM)
);

CREATE TABLE FOKONTANY (
    ID          VARCHAR2(36) PRIMARY KEY,
    NOM         VARCHAR2(150) NOT NULL,
    ID_COMMUNE  VARCHAR2(36) NOT NULL,

    CONSTRAINT FK_FOK_COMMUNE
        FOREIGN KEY (ID_COMMUNE)
        REFERENCES COMMUNE(ID),

    CONSTRAINT UQ_FOK_COMMUNE
        UNIQUE (ID_COMMUNE, NOM)
);

-- Maire, adjoint ou delegue qui signe les actes
CREATE TABLE OFFICIER_ETAT_CIVIL (
    ID          VARCHAR2(36) PRIMARY KEY,
    NOM         VARCHAR2(150) NOT NULL,
    PRENOM      VARCHAR2(150),
    FONCTION    VARCHAR2(100) NOT NULL,
    ID_COMMUNE  VARCHAR2(36) NOT NULL,
    DATE_DEBUT  DATE NOT NULL,
    DATE_FIN    DATE,

    CONSTRAINT FK_OEC_COMMUNE
        FOREIGN KEY (ID_COMMUNE)
        REFERENCES COMMUNE(ID),

    CONSTRAINT CK_OEC_DATES
        CHECK (DATE_FIN IS NULL OR DATE_FIN >= DATE_DEBUT)
);

-- ============================================================
-- 2. GESTION DES LOGEMENTS
-- ============================================================

CREATE TABLE LOGEMENT (
    ID           VARCHAR2(36) PRIMARY KEY,
    TYPE         VARCHAR2(100),
    ADRESSE      VARCHAR2(255) NOT NULL,
    SUPERFICIE   NUMBER(10,2),
    PRIX         NUMBER(14,2),
    LATITUDE     NUMBER(10,7),
    LONGITUDE    NUMBER(10,7),
    ID_FOKONTANY VARCHAR2(36) NOT NULL,

    CONSTRAINT FK_LOG_FOK
        FOREIGN KEY (ID_FOKONTANY)
        REFERENCES FOKONTANY(ID),

    CONSTRAINT CK_LOG_SUP
        CHECK (SUPERFICIE IS NULL OR SUPERFICIE >= 0),

    CONSTRAINT CK_LOG_PRIX
        CHECK (PRIX IS NULL OR PRIX >= 0),

    CONSTRAINT CK_LOG_LAT
        CHECK (LATITUDE IS NULL OR LATITUDE BETWEEN -90 AND 90),

    CONSTRAINT CK_LOG_LONG
        CHECK (LONGITUDE IS NULL OR LONGITUDE BETWEEN -180 AND 180)
);

-- ============================================================
-- 3. GESTION DES PERSONNES
-- Situation ACTUELLE de la personne. Ce qui a ete declare dans un
-- acte est fige dans ACTE_PERSONNE et dans la table de detail.
-- ============================================================

CREATE TABLE PERSONNE (
    ID              VARCHAR2(36) PRIMARY KEY,
    NOM             VARCHAR2(150) NOT NULL,
    PRENOM          VARCHAR2(150),
    DATE_NAISSANCE  DATE,
    LIEU_NAISSANCE  VARCHAR2(255),
    SEXE            VARCHAR2(10),
    NUMERO_CIN      VARCHAR2(12),
    NATIONALITE     VARCHAR2(100),
    PROFESSION      VARCHAR2(150),
    TELEPHONE       VARCHAR2(30),
    ADRESSE         VARCHAR2(255),

    CONSTRAINT CK_PERS_SEXE
        CHECK (SEXE IS NULL OR SEXE IN ('M', 'F', 'AUTRE')),

    -- NULL autorise (mineurs), mais deux personnes ne peuvent pas avoir le meme CIN
    CONSTRAINT UQ_PERS_CIN UNIQUE (NUMERO_CIN),

    CONSTRAINT CK_PERS_CIN
        CHECK (NUMERO_CIN IS NULL OR REGEXP_LIKE(NUMERO_CIN, '^[0-9]{12}$'))
);

-- ============================================================
-- 4. HISTORIQUE DES OCCUPATIONS DES LOGEMENTS
-- ============================================================

CREATE TABLE PERSONNE_LOGEMENT (
    ID              VARCHAR2(36) PRIMARY KEY,
    ID_PERSONNE     VARCHAR2(36) NOT NULL,
    ID_LOGEMENT     VARCHAR2(36) NOT NULL,
    -- TRUNC : sans l'heure, sinon une DATE_FIN le meme jour viole CK_PL_DATES
    DATE_DEBUT      DATE DEFAULT TRUNC(SYSDATE) NOT NULL,
    DATE_FIN        DATE,
    TYPE_OCCUPATION VARCHAR2(50),

    CONSTRAINT FK_PL_PERS
        FOREIGN KEY (ID_PERSONNE)
        REFERENCES PERSONNE(ID),

    CONSTRAINT FK_PL_LOG
        FOREIGN KEY (ID_LOGEMENT)
        REFERENCES LOGEMENT(ID),

    CONSTRAINT CK_PL_DATES
        CHECK (DATE_FIN IS NULL OR DATE_FIN >= DATE_DEBUT)
);

-- ============================================================
-- 5. GESTION DES FAMILLES
-- ============================================================

CREATE TABLE FAMILLE (
    ID          VARCHAR2(36) PRIMARY KEY,
    NOM         VARCHAR2(150) NOT NULL,
    DESCRIPTION VARCHAR2(255)
);

CREATE TABLE ROLE_FAMILLE (
    ID      VARCHAR2(36) PRIMARY KEY,
    NOM     VARCHAR2(100) NOT NULL,

    CONSTRAINT UQ_ROLE_FAM UNIQUE (NOM)
);

CREATE TABLE FAMILLE_MEMBRE (
    ID              VARCHAR2(36) PRIMARY KEY,
    ID_FAMILLE      VARCHAR2(36) NOT NULL,
    ID_PERSONNE     VARCHAR2(36) NOT NULL,
    ID_ROLE         VARCHAR2(36) NOT NULL,
    DATE_DEBUT      DATE,
    DATE_FIN        DATE,

    CONSTRAINT FK_FM_FAM
        FOREIGN KEY (ID_FAMILLE)
        REFERENCES FAMILLE(ID),

    CONSTRAINT FK_FM_PERS
        FOREIGN KEY (ID_PERSONNE)
        REFERENCES PERSONNE(ID),

    CONSTRAINT FK_FM_ROLE
        FOREIGN KEY (ID_ROLE)
        REFERENCES ROLE_FAMILLE(ID),

    CONSTRAINT CK_FM_DATES
        CHECK (DATE_FIN IS NULL OR DATE_DEBUT IS NULL
               OR DATE_FIN >= DATE_DEBUT),

    CONSTRAINT UQ_FM_MEMBRE
        UNIQUE (ID_FAMILLE, ID_PERSONNE, ID_ROLE)
);

-- ============================================================
-- 6. TYPES D'ACTES ET ROLES DES PARTICIPANTS
-- ============================================================

CREATE TABLE TYPE_ACTE (
    ID          VARCHAR2(36) PRIMARY KEY,
    CODE        VARCHAR2(30) NOT NULL,
    NOM         VARCHAR2(150) NOT NULL,
    DESCRIPTION VARCHAR2(255),

    CONSTRAINT UQ_TYPE_CODE UNIQUE (CODE),
    CONSTRAINT UQ_TYPE_NOM UNIQUE (NOM)
);

CREATE TABLE ROLE_PARTICIPANT (
    ID      VARCHAR2(36) PRIMARY KEY,
    NOM     VARCHAR2(100) NOT NULL,

    CONSTRAINT UQ_ROLE_PART UNIQUE (NOM)
);

-- ============================================================
-- 7. TABLE PRINCIPALE DES ACTES
-- Nommee ACTE_CIVIL : une table ACTE (facturation) existe deja.
--   ETAT   : etats du framework (ClassEtat) : 1 = cree (brouillon),
--            11 = vise (enregistre), 0 = annule
--   IDUSER : UTILISATEUR.REFUSER de l'agent, rempli par le framework.
--            VARCHAR2 comme partout dans la base, donc sans cle
--            etrangere possible (REFUSER est un NUMBER)
--   DATE_ACTE           : jour ou l'acte est dresse
--   DATE_ENREGISTREMENT : jour de la saisie dans l'application
-- ============================================================

CREATE TABLE ACTE_CIVIL (
    ID                  VARCHAR2(36) PRIMARY KEY,
    NUMERO_ACTE         NUMBER(6) NOT NULL,
    ANNEE_REGISTRE      NUMBER(4) NOT NULL,
    ID_TYPE_ACTE        VARCHAR2(36) NOT NULL,
    ID_COMMUNE          VARCHAR2(36) NOT NULL,
    ID_OFFICIER         VARCHAR2(36),
    DATE_ACTE           DATE NOT NULL,
    DATE_ENREGISTREMENT DATE DEFAULT SYSDATE NOT NULL,
    ETAT                NUMBER(2) DEFAULT 1 NOT NULL,
    IDUSER              VARCHAR2(50),
    OBSERVATION         VARCHAR2(1000),

    CONSTRAINT FK_ACT_TYPE
        FOREIGN KEY (ID_TYPE_ACTE)
        REFERENCES TYPE_ACTE(ID),

    CONSTRAINT FK_ACT_COMMUNE
        FOREIGN KEY (ID_COMMUNE)
        REFERENCES COMMUNE(ID),

    CONSTRAINT FK_ACT_OFFICIER
        FOREIGN KEY (ID_OFFICIER)
        REFERENCES OFFICIER_ETAT_CIVIL(ID),

    CONSTRAINT CK_ACT_NUMERO
        CHECK (NUMERO_ACTE > 0),

    -- le registre est celui de l'annee ou l'acte est dresse
    CONSTRAINT CK_ACT_ANNEE
        CHECK (ANNEE_REGISTRE = EXTRACT(YEAR FROM DATE_ACTE)),

    CONSTRAINT CK_ACT_ETAT
        CHECK (ETAT IN (0, 1, 11)),

    CONSTRAINT UQ_ACT_NUMERO
        UNIQUE (ID_COMMUNE, ID_TYPE_ACTE,
                ANNEE_REGISTRE, NUMERO_ACTE),

    -- cible des cles etrangeres des tables de detail (sections 10 a 15)
    CONSTRAINT UQ_ACT_ID_TYPE
        UNIQUE (ID, ID_TYPE_ACTE)
);

-- ============================================================
-- 8. PARTICIPANTS AUX ACTES
-- NOM, PRENOM, PROFESSION, ADRESSE : tels que declares le jour de
-- l'acte, ils ne changent plus si PERSONNE est modifiee ensuite.
-- ============================================================

CREATE TABLE ACTE_PERSONNE (
    ID              VARCHAR2(36) PRIMARY KEY,
    ID_ACTE         VARCHAR2(36) NOT NULL,
    ID_PERSONNE     VARCHAR2(36) NOT NULL,
    ID_ROLE         VARCHAR2(36) NOT NULL,
    NOM             VARCHAR2(150),
    PRENOM          VARCHAR2(150),
    PROFESSION      VARCHAR2(150),
    ADRESSE         VARCHAR2(255),

    CONSTRAINT FK_AP_ACTE
        FOREIGN KEY (ID_ACTE)
        REFERENCES ACTE_CIVIL(ID),

    CONSTRAINT FK_AP_PERS
        FOREIGN KEY (ID_PERSONNE)
        REFERENCES PERSONNE(ID),

    CONSTRAINT FK_AP_ROLE
        FOREIGN KEY (ID_ROLE)
        REFERENCES ROLE_PARTICIPANT(ID),

    CONSTRAINT UQ_AP_PARTICIPANT
        UNIQUE (ID_ACTE, ID_PERSONNE, ID_ROLE)
);

-- ============================================================
-- 9. MENTIONS MARGINALES
-- Un acte enregistre ne se modifie pas : mariage, divorce, deces,
-- adoption ou rectification s'ajoutent en marge de l'acte.
--   ID_ACTE         : acte sur lequel la mention est portee
--   ID_ACTE_ORIGINE : acte qui la provoque (NULL si hors commune)
-- ============================================================

CREATE TABLE MENTION_MARGINALE (
    ID              VARCHAR2(36) PRIMARY KEY,
    ID_ACTE         VARCHAR2(36) NOT NULL,
    ID_ACTE_ORIGINE VARCHAR2(36),
    DATE_MENTION    DATE NOT NULL,
    TEXTE           VARCHAR2(1000) NOT NULL,
    IDUSER          VARCHAR2(50),

    CONSTRAINT FK_MM_ACTE
        FOREIGN KEY (ID_ACTE)
        REFERENCES ACTE_CIVIL(ID),

    CONSTRAINT FK_MM_ORIGINE
        FOREIGN KEY (ID_ACTE_ORIGINE)
        REFERENCES ACTE_CIVIL(ID),

    CONSTRAINT CK_MM_ORIGINE
        CHECK (ID_ACTE_ORIGINE IS NULL OR ID_ACTE_ORIGINE <> ID_ACTE)
);

-- ============================================================
-- TABLES DE DETAIL (sections 10 a 15) : une ligne par acte.
-- ID_TYPE_ACTE + cle etrangere double : la base refuse, par
-- exemple, un detail de naissance sur un acte de mariage.
-- La valeur est mise par DEFAULT : ne pas declarer ce champ dans
-- les classes C# (sauf pour ACTE_JUGEMENT).
-- ============================================================

-- ============================================================
-- 10. DETAILS DES ACTES DE NAISSANCE
-- ============================================================

CREATE TABLE ACTE_NAISSANCE (
    ID_ACTE         VARCHAR2(36) PRIMARY KEY,
    ID_TYPE_ACTE    VARCHAR2(36) DEFAULT 'TYPE-001' NOT NULL,
    DATE_NAISSANCE  DATE NOT NULL,
    HEURE_NAISSANCE VARCHAR2(5),
    LIEU_NAISSANCE  VARCHAR2(255),

    CONSTRAINT FK_AN_ACTE
        FOREIGN KEY (ID_ACTE, ID_TYPE_ACTE)
        REFERENCES ACTE_CIVIL(ID, ID_TYPE_ACTE),

    CONSTRAINT CK_AN_TYPE
        CHECK (ID_TYPE_ACTE = 'TYPE-001'),

    -- heure au format HH:MM
    CONSTRAINT CK_AN_HEURE
        CHECK (HEURE_NAISSANCE IS NULL
               OR REGEXP_LIKE(HEURE_NAISSANCE, '^([01][0-9]|2[0-3]):[0-5][0-9]$'))
);

-- ============================================================
-- 11. DETAILS DES ACTES DE MARIAGE
-- ============================================================

CREATE TABLE ACTE_MARIAGE (
    ID_ACTE             VARCHAR2(36) PRIMARY KEY,
    ID_TYPE_ACTE        VARCHAR2(36) DEFAULT 'TYPE-002' NOT NULL,
    DATE_CELEBRATION    DATE NOT NULL,
    LIEU_CELEBRATION    VARCHAR2(255),
    REGIME_MATRIMONIAL  VARCHAR2(100),

    CONSTRAINT FK_AM_ACTE
        FOREIGN KEY (ID_ACTE, ID_TYPE_ACTE)
        REFERENCES ACTE_CIVIL(ID, ID_TYPE_ACTE),

    CONSTRAINT CK_AM_TYPE
        CHECK (ID_TYPE_ACTE = 'TYPE-002')
);

-- ============================================================
-- 12. DETAILS DES ACTES DE DECES
-- ============================================================

CREATE TABLE ACTE_DECES (
    ID_ACTE         VARCHAR2(36) PRIMARY KEY,
    ID_TYPE_ACTE    VARCHAR2(36) DEFAULT 'TYPE-003' NOT NULL,
    DATE_DECES      DATE NOT NULL,
    HEURE_DECES     VARCHAR2(5),
    LIEU_DECES      VARCHAR2(255),

    CONSTRAINT FK_AD_ACTE
        FOREIGN KEY (ID_ACTE, ID_TYPE_ACTE)
        REFERENCES ACTE_CIVIL(ID, ID_TYPE_ACTE),

    CONSTRAINT CK_AD_TYPE
        CHECK (ID_TYPE_ACTE = 'TYPE-003'),

    -- heure au format HH:MM
    CONSTRAINT CK_AD_HEURE
        CHECK (HEURE_DECES IS NULL
               OR REGEXP_LIKE(HEURE_DECES, '^([01][0-9]|2[0-3]):[0-5][0-9]$'))
);

-- ============================================================
-- 13. DETAILS DES ACTES ISSUS D'UN JUGEMENT
-- Divorce (TYPE-004), adoption (TYPE-005) et tutelle (TYPE-006).
--   ID_ACTE_CONCERNE : mariage dissous ou naissance de l'enfant
--                      (NULL si cet acte est dans une autre commune)
-- ============================================================

CREATE TABLE ACTE_JUGEMENT (
    ID_ACTE             VARCHAR2(36) PRIMARY KEY,
    ID_TYPE_ACTE        VARCHAR2(36) NOT NULL,
    DATE_DECISION       DATE NOT NULL,
    JURIDICTION         VARCHAR2(150),
    REFERENCE_DECISION  VARCHAR2(100),
    ID_ACTE_CONCERNE    VARCHAR2(36),

    CONSTRAINT FK_AJ_ACTE
        FOREIGN KEY (ID_ACTE, ID_TYPE_ACTE)
        REFERENCES ACTE_CIVIL(ID, ID_TYPE_ACTE),

    CONSTRAINT FK_AJ_CONCERNE
        FOREIGN KEY (ID_ACTE_CONCERNE)
        REFERENCES ACTE_CIVIL(ID),

    CONSTRAINT CK_AJ_TYPE
        CHECK (ID_TYPE_ACTE IN ('TYPE-004', 'TYPE-005', 'TYPE-006')),

    CONSTRAINT CK_AJ_CONCERNE
        CHECK (ID_ACTE_CONCERNE IS NULL OR ID_ACTE_CONCERNE <> ID_ACTE)
);

-- ============================================================
-- 14. DETAILS DES CERTIFICATS DE RESIDENCE
-- ============================================================

CREATE TABLE ACTE_RESIDENCE (
    ID_ACTE          VARCHAR2(36) PRIMARY KEY,
    ID_TYPE_ACTE     VARCHAR2(36) DEFAULT 'TYPE-007' NOT NULL,
    ID_LOGEMENT      VARCHAR2(36),
    ADRESSE_DECLAREE VARCHAR2(255),
    DATE_DEBUT       DATE,
    DATE_FIN         DATE,

    CONSTRAINT FK_AR_ACTE
        FOREIGN KEY (ID_ACTE, ID_TYPE_ACTE)
        REFERENCES ACTE_CIVIL(ID, ID_TYPE_ACTE),

    CONSTRAINT FK_AR_LOGEMENT
        FOREIGN KEY (ID_LOGEMENT)
        REFERENCES LOGEMENT(ID),

    CONSTRAINT CK_AR_TYPE
        CHECK (ID_TYPE_ACTE = 'TYPE-007'),

    CONSTRAINT CK_AR_DATES
        CHECK (DATE_FIN IS NULL OR DATE_DEBUT IS NULL
               OR DATE_FIN >= DATE_DEBUT)
);

-- ============================================================
-- 15. DETAILS DES ACTES DE CERTIFICATION
-- ============================================================

CREATE TABLE ACTE_CERTIFICATION (
    ID_ACTE             VARCHAR2(36) PRIMARY KEY,
    ID_TYPE_ACTE        VARCHAR2(36) DEFAULT 'TYPE-008' NOT NULL,
    OBJET_CERTIFICATION VARCHAR2(255),
    REFERENCE_DOCUMENT  VARCHAR2(100),

    CONSTRAINT FK_AC_ACTE
        FOREIGN KEY (ID_ACTE, ID_TYPE_ACTE)
        REFERENCES ACTE_CIVIL(ID, ID_TYPE_ACTE),

    CONSTRAINT CK_AC_TYPE
        CHECK (ID_TYPE_ACTE = 'TYPE-008')
);

-- ============================================================
-- 16. INDEX POUR AMELIORER LES RECHERCHES
-- (les PRIMARY KEY et UNIQUE ont deja leur index)
-- ============================================================

CREATE INDEX IDX_LOG_FOK
    ON LOGEMENT(ID_FOKONTANY);

CREATE INDEX IDX_PERS_NOM
    ON PERSONNE(NOM, PRENOM);

CREATE INDEX IDX_PL_PERS
    ON PERSONNE_LOGEMENT(ID_PERSONNE);

CREATE INDEX IDX_PL_LOG
    ON PERSONNE_LOGEMENT(ID_LOGEMENT);

CREATE INDEX IDX_FM_PERS
    ON FAMILLE_MEMBRE(ID_PERSONNE);

CREATE INDEX IDX_ACT_TYPE
    ON ACTE_CIVIL(ID_TYPE_ACTE);

CREATE INDEX IDX_ACT_DATE
    ON ACTE_CIVIL(DATE_ACTE);

CREATE INDEX IDX_AP_PERS
    ON ACTE_PERSONNE(ID_PERSONNE);

CREATE INDEX IDX_MM_ACTE
    ON MENTION_MARGINALE(ID_ACTE);

CREATE INDEX IDX_AJ_CONCERNE
    ON ACTE_JUGEMENT(ID_ACTE_CONCERNE);

CREATE INDEX IDX_AR_LOG
    ON ACTE_RESIDENCE(ID_LOGEMENT);

-- ============================================================
-- 17. GENERATION DES IDENTIFIANTS (framework APJ)
-- Pour chaque table : sequence SEQ_<TABLE> et fonction
-- GETSEQ_<TABLE>, a utiliser dans construirePK de la classe C#.
-- Exemple : preparePk("PERS", "getseq_personne") -> PERS000001
-- ============================================================

DECLARE
    TYPE LISTE IS TABLE OF VARCHAR2(30);
    TABLES LISTE := LISTE(
        'COMMUNE', 'FOKONTANY', 'OFFICIER_ETAT_CIVIL',
        'LOGEMENT', 'PERSONNE', 'PERSONNE_LOGEMENT',
        'FAMILLE', 'ROLE_FAMILLE', 'FAMILLE_MEMBRE',
        'TYPE_ACTE', 'ROLE_PARTICIPANT',
        'ACTE_CIVIL', 'ACTE_PERSONNE', 'MENTION_MARGINALE');
BEGIN
    FOR I IN 1 .. TABLES.COUNT LOOP
        EXECUTE IMMEDIATE 'CREATE SEQUENCE SEQ_' || TABLES(I)
            || ' START WITH 1 INCREMENT BY 1';
        EXECUTE IMMEDIATE 'CREATE FUNCTION GETSEQ_' || TABLES(I)
            || ' RETURN NUMBER IS RETOUR NUMBER; BEGIN'
            || ' SELECT SEQ_' || TABLES(I) || '.NEXTVAL INTO RETOUR FROM DUAL;'
            || ' RETURN RETOUR; END;';
    END LOOP;
END;
/

-- ============================================================
-- 18. INSERTION DES TYPES D'ACTES
-- Ne pas changer les ID : les tables de detail s'y referent.
-- ============================================================

INSERT INTO TYPE_ACTE (ID, CODE, NOM)
VALUES ('TYPE-001', 'NAISSANCE', 'Acte de naissance');

INSERT INTO TYPE_ACTE (ID, CODE, NOM)
VALUES ('TYPE-002', 'MARIAGE', 'Acte de mariage');

INSERT INTO TYPE_ACTE (ID, CODE, NOM)
VALUES ('TYPE-003', 'DECES', 'Acte de deces');

INSERT INTO TYPE_ACTE (ID, CODE, NOM)
VALUES ('TYPE-004', 'DIVORCE', 'Acte de divorce');

INSERT INTO TYPE_ACTE (ID, CODE, NOM)
VALUES ('TYPE-005', 'ADOPTION', 'Acte d''adoption');

INSERT INTO TYPE_ACTE (ID, CODE, NOM)
VALUES ('TYPE-006', 'TUTELLE', 'Acte de tutelle');

INSERT INTO TYPE_ACTE (ID, CODE, NOM)
VALUES ('TYPE-007', 'RESIDENCE', 'Certificat de residence');

INSERT INTO TYPE_ACTE (ID, CODE, NOM)
VALUES ('TYPE-008', 'CERTIFICATION', 'Acte de certification');

-- ============================================================
-- 19. INSERTION DES ROLES FAMILIAUX
-- ============================================================

INSERT INTO ROLE_FAMILLE (ID, NOM) VALUES ('ROLE-001', 'PERE');
INSERT INTO ROLE_FAMILLE (ID, NOM) VALUES ('ROLE-002', 'MERE');
INSERT INTO ROLE_FAMILLE (ID, NOM) VALUES ('ROLE-003', 'ENFANT');
INSERT INTO ROLE_FAMILLE (ID, NOM) VALUES ('ROLE-004', 'TUTEUR');
INSERT INTO ROLE_FAMILLE (ID, NOM) VALUES ('ROLE-005', 'AUTRE');

-- ============================================================
-- 20. INSERTION DES ROLES DES PARTICIPANTS
-- ============================================================

INSERT INTO ROLE_PARTICIPANT (ID, NOM) VALUES ('PART-001', 'ENFANT');
INSERT INTO ROLE_PARTICIPANT (ID, NOM) VALUES ('PART-002', 'PERE');
INSERT INTO ROLE_PARTICIPANT (ID, NOM) VALUES ('PART-003', 'MERE');
INSERT INTO ROLE_PARTICIPANT (ID, NOM) VALUES ('PART-004', 'DECLARANT');
INSERT INTO ROLE_PARTICIPANT (ID, NOM) VALUES ('PART-005', 'TEMOIN');
INSERT INTO ROLE_PARTICIPANT (ID, NOM) VALUES ('PART-006', 'EPOUX');
INSERT INTO ROLE_PARTICIPANT (ID, NOM) VALUES ('PART-007', 'EPOUSE');
INSERT INTO ROLE_PARTICIPANT (ID, NOM) VALUES ('PART-008', 'DEFUNT');
INSERT INTO ROLE_PARTICIPANT (ID, NOM) VALUES ('PART-009', 'ADOPTANT');
INSERT INTO ROLE_PARTICIPANT (ID, NOM) VALUES ('PART-010', 'ADOPTE');
INSERT INTO ROLE_PARTICIPANT (ID, NOM) VALUES ('PART-011', 'TUTEUR');
INSERT INTO ROLE_PARTICIPANT (ID, NOM) VALUES ('PART-012', 'PUPILLE');
INSERT INTO ROLE_PARTICIPANT (ID, NOM) VALUES ('PART-013', 'DEMANDEUR');

COMMIT;

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

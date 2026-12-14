-- ============================================================
-- MIGRATION 14/12/2026 n°001 : HABITATION (DATE DE DEBUT / DATE DE FIN DANS UN LOGEMENT)
--   * table HABITATION : une ligne = une periode d'une personne dans un logement
--       DATE_DEBUT : entree (vide = avant la tenue du registre)
--       DATE_FIN   : sortie (vide = la personne habite toujours ce logement)
--     tenue a jour par l'application a chaque mouvement qui change le logement
--     (mouvement.Mouvement.enregistrer -> personne.Habitation.reconstruire)
--   * vue HABITATION_CALCUL : periodes deduites des mouvements (ancienne logique de HABITATION_LIB,
--     migration 12122026009), triees par date : sert a remplir la table, quelle que soit la date saisie
--   * vue HABITATION_LIB : lit maintenant la table (+ nom de la personne pour la fiche du logement)
-- Script REJOUABLE. Prerequis : migrations 10122026001 a 12122026013.
-- ============================================================

DECLARE
    PROCEDURE ddl(s VARCHAR2) IS
    BEGIN
        EXECUTE IMMEDIATE s;
    EXCEPTION WHEN OTHERS THEN
        -- ORA-00955 : objet existant ; ORA-02275 : contrainte deja presente
        IF SQLCODE NOT IN (-955, -2275) THEN RAISE; END IF;
    END;
BEGIN
    ddl('CREATE TABLE HABITATION (
            ID            VARCHAR2(36) PRIMARY KEY,
            ID_PERSONNE   VARCHAR2(36) NOT NULL,
            ID_LOGEMENT   VARCHAR2(36) NOT NULL,
            DATE_DEBUT    DATE,
            DATE_FIN      DATE,
            MOTIF_ENTREE  VARCHAR2(30),
            ID_ACTE       VARCHAR2(36)
         )');
    ddl('ALTER TABLE HABITATION ADD CONSTRAINT FK_HABITATION_PERSONNE FOREIGN KEY (ID_PERSONNE) REFERENCES PERSONNE(ID)');
    ddl('ALTER TABLE HABITATION ADD CONSTRAINT FK_HABITATION_LOGEMENT FOREIGN KEY (ID_LOGEMENT) REFERENCES LOGEMENT(ID)');
    ddl('CREATE SEQUENCE SEQ_HABITATION START WITH 1 INCREMENT BY 1');
END;
/

CREATE OR REPLACE FUNCTION GETSEQ_HABITATION RETURN NUMBER IS RETOUR NUMBER;
BEGIN SELECT SEQ_HABITATION.NEXTVAL INTO RETOUR FROM DUAL; RETURN RETOUR; END;
/

-- Periodes deduites des mouvements :
--   1. chaque mouvement qui fait entrer la personne dans un logement ouvre une periode,
--      fermee par le mouvement suivant (par date) qui change son logement (demenagement, depart, deces) ;
--   2. logement quitte par le PREMIER mouvement (sans entree enregistree avant) : periode sans date de debut ;
--   3. personne sans aucun mouvement de logement : son logement actuel, sans date de debut.
CREATE OR REPLACE VIEW HABITATION_CALCUL AS
WITH mvt AS (
    SELECT m.ID, m.ID_PERSONNE, m.ID_LOGEMENT_DEPART, m.ID_LOGEMENT_ARRIVEE, m.DATE_MOUVEMENT, m.TYPE_MOUVEMENT, m.ID_ACTE,
           LEAD(m.DATE_MOUVEMENT) OVER (PARTITION BY m.ID_PERSONNE ORDER BY m.DATE_MOUVEMENT, m.ID) AS DATE_SUIVANT,
           ROW_NUMBER() OVER (PARTITION BY m.ID_PERSONNE ORDER BY m.DATE_MOUVEMENT, m.ID) AS RANG
    FROM MOUVEMENT m
    WHERE m.ID_LOGEMENT_ARRIVEE IS NOT NULL OR m.ID_LOGEMENT_DEPART IS NOT NULL
)
SELECT ID, ID_PERSONNE, ID_LOGEMENT_ARRIVEE AS ID_LOGEMENT, DATE_MOUVEMENT AS DATE_DEBUT, DATE_SUIVANT AS DATE_FIN,
       TYPE_MOUVEMENT AS MOTIF_ENTREE, ID_ACTE
FROM mvt WHERE ID_LOGEMENT_ARRIVEE IS NOT NULL
UNION ALL
SELECT ID || '-AVANT', ID_PERSONNE, ID_LOGEMENT_DEPART, NULL, DATE_MOUVEMENT, 'AVANT LE REGISTRE', NULL
FROM mvt WHERE RANG = 1 AND ID_LOGEMENT_DEPART IS NOT NULL
UNION ALL
SELECT p.ID || '-AVANT', p.ID, p.ID_LOGEMENT, NULL, NULL, 'AVANT LE REGISTRE', NULL
FROM PERSONNE p
WHERE p.ID_LOGEMENT IS NOT NULL AND NOT EXISTS (SELECT 1 FROM mvt WHERE mvt.ID_PERSONNE = p.ID);

CREATE OR REPLACE VIEW HABITATION_LIB AS
SELECT h.ID, h.ID_PERSONNE, h.ID_LOGEMENT, h.DATE_DEBUT, h.DATE_FIN, h.MOTIF_ENTREE, h.ID_ACTE,
       l.ADRESSE AS ADRESSE_LOGEMENT, f.NOM AS NOM_FOKONTANY, c.NOM AS NOM_COMMUNE,
       CASE WHEN h.DATE_FIN IS NULL THEN 'Actuel' ELSE 'Ancien' END AS SITUATION,
       p.NOM || NVL2(p.PRENOM, ' ' || p.PRENOM, '') AS NOM_PERSONNE
FROM HABITATION h
JOIN PERSONNE p  ON p.ID = h.ID_PERSONNE
JOIN LOGEMENT l  ON l.ID = h.ID_LOGEMENT
JOIN FOKONTANY f ON f.ID = l.ID_FOKONTANY
JOIN COMMUNE c   ON c.ID = f.ID_COMMUNE;

-- Remplissage (rejouable) : la table reprend les periodes deduites des mouvements existants
DELETE FROM HABITATION;
INSERT INTO HABITATION (ID, ID_PERSONNE, ID_LOGEMENT, DATE_DEBUT, DATE_FIN, MOTIF_ENTREE, ID_ACTE)
SELECT 'HAB' || LPAD(GETSEQ_HABITATION, 6, '0'), ID_PERSONNE, ID_LOGEMENT, DATE_DEBUT, DATE_FIN, MOTIF_ENTREE, ID_ACTE
FROM HABITATION_CALCUL;
COMMIT;

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

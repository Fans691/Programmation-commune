-- ============================================================
-- MIGRATION 14/12/2026 n°004 : LES ADRESSES D'UNE PERSONNE DANS LA TABLE ADRESSE
--   Conception demandee : une table ADRESSE (id, personne, id logement, date debut, date fin).
--   La table ADRESSE existe deja (Cinema : ID, IDPERSONNE, ADRESSE, ETAT, vide) : on la complete
--   (colonnes ajoutees, rien de supprime : Cinema continue de fonctionner).
--     IDPERSONNE   : la personne (colonne existante, cle etrangere vers PERSONNE)
--     ID_LOGEMENT  : le logement habite
--     ADRESSE      : adresse du logement (texte, colonne existante)
--     DATE_DEBUT   : entree (vide = avant la tenue du registre)
--     DATE_FIN     : sortie (vide = la personne habite toujours ce logement)
--     MOTIF_ENTREE / ID_ACTE : ce qui a fait entrer la personne (naissance, demenagement, nouvelle adresse...)
--   Remplace la table HABITATION (migration 14122026001) : ses lignes sont recalculees dans ADRESSE,
--   puis HABITATION, HABITATION_CALCUL, HABITATION_LIB, SEQ_/GETSEQ_HABITATION sont supprimes.
--   Vues : ADRESSE_CALCUL (periodes deduites des mouvements), ADRESSE_LIB (libelles).
-- Script REJOUABLE. Prerequis : migrations 10122026001 a 14122026003.
-- ============================================================

DECLARE
    PROCEDURE ddl(s VARCHAR2) IS
    BEGIN
        EXECUTE IMMEDIATE s;
    EXCEPTION WHEN OTHERS THEN
        -- ORA-01430 : colonne deja ajoutee ; ORA-02275 : contrainte deja presente
        IF SQLCODE NOT IN (-1430, -2275) THEN RAISE; END IF;
    END;
BEGIN
    ddl('ALTER TABLE ADRESSE ADD (ID_LOGEMENT VARCHAR2(36))');
    ddl('ALTER TABLE ADRESSE ADD (DATE_DEBUT DATE)');
    ddl('ALTER TABLE ADRESSE ADD (DATE_FIN DATE)');
    ddl('ALTER TABLE ADRESSE ADD (MOTIF_ENTREE VARCHAR2(30))');
    ddl('ALTER TABLE ADRESSE ADD (ID_ACTE VARCHAR2(36))');
    ddl('ALTER TABLE ADRESSE ADD CONSTRAINT FK_ADRESSE_LOGEMENT FOREIGN KEY (ID_LOGEMENT) REFERENCES LOGEMENT(ID)');
END;
/

-- Periodes deduites des mouvements (meme logique que l'ancienne HABITATION_CALCUL) :
--   1. chaque mouvement qui fait entrer la personne dans un logement ouvre une periode,
--      fermee par le mouvement suivant (par date) qui change son logement ;
--   2. logement quitte par le PREMIER mouvement (sans entree enregistree avant) : periode sans date de debut ;
--   3. personne sans aucun mouvement de logement : son logement actuel, sans date de debut.
CREATE OR REPLACE VIEW ADRESSE_CALCUL AS
WITH mvt AS (
    SELECT m.ID, m.ID_PERSONNE, m.ID_LOGEMENT_DEPART, m.ID_LOGEMENT_ARRIVEE, m.DATE_MOUVEMENT, m.TYPE_MOUVEMENT, m.ID_ACTE,
           LEAD(m.DATE_MOUVEMENT) OVER (PARTITION BY m.ID_PERSONNE ORDER BY m.DATE_MOUVEMENT, m.ID) AS DATE_SUIVANT,
           ROW_NUMBER() OVER (PARTITION BY m.ID_PERSONNE ORDER BY m.DATE_MOUVEMENT, m.ID) AS RANG
    FROM MOUVEMENT m
    WHERE m.ID_LOGEMENT_ARRIVEE IS NOT NULL OR m.ID_LOGEMENT_DEPART IS NOT NULL
), periode AS (
    SELECT ID, ID_PERSONNE, ID_LOGEMENT_ARRIVEE AS ID_LOGEMENT, DATE_MOUVEMENT AS DATE_DEBUT, DATE_SUIVANT AS DATE_FIN,
           TYPE_MOUVEMENT AS MOTIF_ENTREE, ID_ACTE
    FROM mvt WHERE ID_LOGEMENT_ARRIVEE IS NOT NULL
    UNION ALL
    SELECT ID || '-AVANT', ID_PERSONNE, ID_LOGEMENT_DEPART, NULL, DATE_MOUVEMENT, 'AVANT LE REGISTRE', NULL
    FROM mvt WHERE RANG = 1 AND ID_LOGEMENT_DEPART IS NOT NULL
    UNION ALL
    SELECT p.ID || '-AVANT', p.ID, p.ID_LOGEMENT, NULL, NULL, 'AVANT LE REGISTRE', NULL
    FROM PERSONNE p
    WHERE p.ID_LOGEMENT IS NOT NULL AND NOT EXISTS (SELECT 1 FROM mvt WHERE mvt.ID_PERSONNE = p.ID)
)
SELECT h.ID, h.ID_PERSONNE AS IDPERSONNE, h.ID_LOGEMENT, l.ADRESSE, h.DATE_DEBUT, h.DATE_FIN, h.MOTIF_ENTREE, h.ID_ACTE, 1 AS ETAT
FROM periode h
JOIN LOGEMENT l ON l.ID = h.ID_LOGEMENT;

CREATE OR REPLACE VIEW ADRESSE_LIB AS
SELECT a.ID, a.IDPERSONNE AS ID_PERSONNE, a.ID_LOGEMENT, a.DATE_DEBUT, a.DATE_FIN, a.MOTIF_ENTREE, a.ID_ACTE,
       l.ADRESSE AS ADRESSE_LOGEMENT, f.NOM AS NOM_FOKONTANY, c.NOM AS NOM_COMMUNE,
       CASE WHEN a.DATE_FIN IS NULL THEN 'Actuel' ELSE 'Ancien' END AS SITUATION,
       p.NOM || NVL2(p.PRENOM, ' ' || p.PRENOM, '') AS NOM_PERSONNE
FROM ADRESSE a
JOIN PERSONNE p  ON p.ID = a.IDPERSONNE
JOIN LOGEMENT l  ON l.ID = a.ID_LOGEMENT
JOIN FOKONTANY f ON f.ID = l.ID_FOKONTANY
JOIN COMMUNE c   ON c.ID = f.ID_COMMUNE;

-- Remplissage (rejouable) : les adresses des personnes du registre (ID_LOGEMENT renseigne),
-- recalculees depuis les mouvements ; les lignes Cinema (sans logement) ne sont pas touchees.
DELETE FROM ADRESSE WHERE ID_LOGEMENT IS NOT NULL;
INSERT INTO ADRESSE (ID, IDPERSONNE, ID_LOGEMENT, ADRESSE, DATE_DEBUT, DATE_FIN, MOTIF_ENTREE, ID_ACTE, ETAT)
SELECT 'ADR' || LPAD(GETSEQ_ADRESSE, 6, '0'), IDPERSONNE, ID_LOGEMENT, ADRESSE, DATE_DEBUT, DATE_FIN, MOTIF_ENTREE, ID_ACTE, ETAT
FROM ADRESSE_CALCUL;
COMMIT;

-- Ancienne table HABITATION (creee par 14122026001, remplacee par ADRESSE) et ses objets
DECLARE
    PROCEDURE supprimer(s VARCHAR2) IS
    BEGIN
        EXECUTE IMMEDIATE s;
    EXCEPTION WHEN OTHERS THEN
        -- ORA-00942 : table / vue absente ; ORA-04043 : objet absent ; ORA-02289 : sequence absente
        IF SQLCODE NOT IN (-942, -4043, -2289) THEN RAISE; END IF;
    END;
BEGIN
    supprimer('DROP VIEW HABITATION_LIB');
    supprimer('DROP VIEW HABITATION_CALCUL');
    supprimer('DROP TABLE HABITATION');
    supprimer('DROP FUNCTION GETSEQ_HABITATION');
    supprimer('DROP SEQUENCE SEQ_HABITATION');
END;
/

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

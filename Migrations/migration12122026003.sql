-- ============================================================
-- MIGRATION 12/12/2026 n°003 : LOGIQUE DES ACTES
--   * Une personne n'est creee QUE par un acte :
--       - acte de naissance : cree l'enfant (pere et mere maries obligatoires)
--       - acte d'arrivee (nouveau) : cree une personne venue d'une commune hors registre
--         et l'installe dans un logement (table ACTE_ARRIVEE)
--   * Commune qui delivre l'acte : deduite par le type d'acte (plus saisie)
--       naissance -> commune de la mere ; arrivee -> commune du logement d'arrivee ;
--       mariage -> commune de residence d'un epoux ; divorce / bulletin -> commune de l'acte lie ;
--       demenagement -> commune de depart ; autres -> commune de residence du titulaire.
--   * Mariage : ACTE_MARIAGE.ID_LOGEMENT_FOYER (logement du couple, dans la commune) ;
--     a la validation, l'epoux qui habite hors de la commune y emmenage automatiquement.
-- Script REJOUABLE. Prerequis : migration12122026002.sql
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
    -- mariage : logement du foyer
    ddl('ALTER TABLE ACTE_MARIAGE ADD (ID_LOGEMENT_FOYER VARCHAR2(36))');
    ddl('ALTER TABLE ACTE_MARIAGE ADD CONSTRAINT FK_AM_FOYER FOREIGN KEY (ID_LOGEMENT_FOYER) REFERENCES LOGEMENT(ID)');

    -- arrivee d'une personne venue d'une commune hors registre (titulaire cree par l'acte)
    ddl('CREATE TABLE ACTE_ARRIVEE (
            ID_ACTE             VARCHAR2(36) PRIMARY KEY,
            ID_LOGEMENT_ARRIVEE VARCHAR2(36) NOT NULL,
            COMMUNE_PROVENANCE  VARCHAR2(150) NOT NULL,
            ADRESSE_PROVENANCE  VARCHAR2(255),
            DATE_ARRIVEE        DATE NOT NULL,
            CONSTRAINT FK_AAR_ACTE     FOREIGN KEY (ID_ACTE)             REFERENCES ACTE_CIVIL(ID),
            CONSTRAINT FK_AAR_LOGEMENT FOREIGN KEY (ID_LOGEMENT_ARRIVEE) REFERENCES LOGEMENT(ID)
        )');
END;
/

-- foyer des mariages deja enregistres : logement du titulaire
UPDATE ACTE_MARIAGE m
SET m.ID_LOGEMENT_FOYER = (SELECT p.ID_LOGEMENT FROM ACTE_CIVIL a JOIN PERSONNE p ON p.ID = a.ID_TITULAIRE WHERE a.ID = m.ID_ACTE)
WHERE m.ID_LOGEMENT_FOYER IS NULL;

-- nouveau type d'acte
MERGE INTO TYPE_ACTE t
USING (SELECT 'TYPE-014' ID, 'ARRIVEE' CODE, 'Arrivee dans la commune' NOM,
              'Installation d''une personne venue d''une commune hors registre (cree la personne)' DESCRIPTION,
              2000 PRIX, 'acte.ActeArrivee' CLASSE_DETAIL, 1 ACTIF, 9 RANG FROM DUAL) s
ON (t.ID = s.ID)
WHEN NOT MATCHED THEN INSERT (ID, CODE, NOM, DESCRIPTION, PRIX, CLASSE_DETAIL, ACTIF, RANG)
VALUES (s.ID, s.CODE, s.NOM, s.DESCRIPTION, s.PRIX, s.CLASSE_DETAIL, s.ACTIF, s.RANG);

-- descriptions mises a jour (regles visibles au choix du type)
UPDATE TYPE_ACTE SET DESCRIPTION = 'Declaration de naissance : cree la personne de l''enfant ; pere et mere maries obligatoires'
WHERE ID = 'TYPE-001';
UPDATE TYPE_ACTE SET DESCRIPTION = 'Un des epoux au moins reside dans la commune ; l''autre emmenage au foyer a la validation'
WHERE ID = 'TYPE-002';
UPDATE TYPE_ACTE SET DESCRIPTION = 'Vers un logement d''une autre commune (enregistree ou non)'
WHERE ID = 'TYPE-011';

-- menu : la creation de personne se fait par les actes
UPDATE MENUDYNAMIQUE SET LIBELLE = 'Personnes (population)' WHERE ID = 'MENDYNCOMMUNE05';

COMMIT;

-- ============================================================
-- FIN DU SCRIPT
-- ============================================================

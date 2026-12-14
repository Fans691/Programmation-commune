-- ============================================================
-- INSTALLATION DE LA BASE DU PROJET COMMUNE (Oracle 11g)
--
-- Lance dans l'ordre toutes les migrations (structure + donnees de reference : menu, types d'actes, roles)
-- puis le jeu de donnees de test. A lancer DEPUIS LE DOSSIER DU PROJET (chemins relatifs) :
--     sqlplus utilisateur/motdepasse@localhost:1521/ORCL @installer.sql
-- ou plus simplement : installer.bat utilisateur motdepasse [chemin\base.dmp]
--
-- Prerequis : le schema contient la base du framework APJ (base.dmp du projet Cinema importe :
-- UTILISATEUR, MENUDYNAMIQUE, USERMENU, PERSONNE, MaSociete...).
-- Rejouable : les migrations le sont ; le jeu de donnees de test REMET A ZERO les donnees du module.
-- Journal : installer.log
--
-- A CHAQUE NOUVELLE MIGRATION : ajouter sa ligne ci-dessous (ordre chronologique) ;
-- a chaque nouveau jeu de donnees de test : remplacer la ligne du dossier DataTest.
-- ============================================================

SET DEFINE OFF
SET SQLBLANKLINES ON
SET FEEDBACK OFF
SET SERVEROUTPUT ON
WHENEVER SQLERROR CONTINUE
SPOOL installer.log

PROMPT === Migrations (structure) ===
PROMPT migration10122026001 : commune, fokontany, logement, personne
@Migrations/migration10122026001.sql
PROMPT migration12122026002 : actes, tarifs, mouvements, budget
@Migrations/migration12122026002.sql
PROMPT migration12122026003 : logique des actes, arrivee
@Migrations/migration12122026003.sql
PROMPT migration12122026004 : nettoyage, regle du mariage
@Migrations/migration12122026004.sql
PROMPT migration12122026005 : vues d'affichage
@Migrations/migration12122026005.sql
PROMPT migration12122026006 : mariage (qui rejoint qui), actes rattaches, en-tete
@Migrations/migration12122026006.sql
PROMPT migration12122026007 : titres des documents
@Migrations/migration12122026007.sql
PROMPT migration12122026008 : fiche personne, budget
@Migrations/migration12122026008.sql
PROMPT migration12122026009 : historique des logements
@Migrations/migration12122026009.sql
PROMPT migration12122026011 : situation matrimoniale
@Migrations/migration12122026011.sql
PROMPT migration12122026012 : vivant / decede
@Migrations/migration12122026012.sql
PROMPT migration12122026013 : autres actes dans les mouvements
@Migrations/migration12122026013.sql
PROMPT migration14122026001 : habitation (date debut / date fin dans un logement)
@Migrations/migration14122026001.sql
PROMPT migration14122026002 : menu historique des logements
@Migrations/migration14122026002.sql
PROMPT migration14122026003 : menu nouvelle adresse
@Migrations/migration14122026003.sql
PROMPT migration14122026004 : adresses dans la table ADRESSE (remplace HABITATION)
@Migrations/migration14122026004.sql
PROMPT migration14122026005 : date de debut des adresses (plus d avant le registre)
@Migrations/migration14122026005.sql

PROMPT === Donnees de test ===
@DataTest/datatest12122026001.sql

PROMPT === Verification ===
SET PAGESIZE 50
SET LINESIZE 120
SELECT (SELECT COUNT(*) FROM COMMUNE) AS COMMUNES, (SELECT COUNT(*) FROM FOKONTANY) AS FOKONTANY,
       (SELECT COUNT(*) FROM LOGEMENT) AS LOGEMENTS, (SELECT COUNT(*) FROM PERSONNE_LIB) AS PERSONNES,
       (SELECT COUNT(*) FROM ACTE_CIVIL) AS ACTES, (SELECT COUNT(*) FROM TYPE_ACTE) AS TYPES_ACTE,
       (SELECT COUNT(*) FROM MENUDYNAMIQUE WHERE ID LIKE 'MENDYNCOMMUNE%' OR ID LIKE 'MENDYNACTE%') AS MENUS
FROM DUAL;
PROMPT Vues du module invalides (doit etre vide) :
SELECT object_name FROM user_objects
WHERE object_type = 'VIEW' AND status <> 'VALID'
  AND object_name IN ('COMMUNE_LIB', 'FOKONTANY_LIB', 'LOGEMENT_LIB', 'PERSONNE_LIB', 'TYPE_ACTE_LIB', 'ACTE_CIVIL_LIB',
                      'ACTE_IMPLICATION', 'PERSONNE_ACTE_LIB', 'ACTE_PERSONNE_LIB', 'MOUVEMENT_LIB', 'BUDGET_ACTE',
                      'RECETTE_ACTE', 'HABITATION_LIB');
PROMPT Installation terminee (journal : installer.log). Attendu : 2 communes, 5 fokontany, 10 logements, 21 personnes, 35 actes.

SPOOL OFF
EXIT

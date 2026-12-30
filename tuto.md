# Tutoriel : ajouter un module à la Gestion de commune

Ce guide montre, pas à pas, comment ajouter une fonctionnalité complète : la table dans la base, la classe métier en C#, puis l'affichage en Angular (liste avec filtres, saisie, modification, suppression, fiche, page personnalisée, menu).

**Exemple suivi tout au long du guide : les équipements de la commune** (salles, terrains, matériel) **et leurs réservations**. Une personne réserve un équipement pour quelques jours. Le montant est calculé automatiquement (nombre de jours × tarif), et la réservation est ensuite payée ou annulée.

**Sommaire**

0. Comment l'application est organisée (et où est le code de l'API)
1. La base : une migration
2. Les classes métier (C#)
3. L'API : rien à écrire (et comment l'affichage et le serveur communiquent)
4. L'affichage (Angular) en détail : lister, filtrer, colonnes et liens, créer / modifier, fiche, boutons, page Angular, onglets, exemple complet, document à lignes
5. Déclarer les pages et le menu
6. Compiler et tester
7. Erreurs fréquentes
8. Récapitulatif

> Le code de l'exemple est complet et prêt à copier. Il n'est **pas** installé dans le projet : à vous de le créer en suivant les étapes.

---

## 0. Comment l'application est organisée

```
 Base Oracle            Back-end C# (CommuneApp)                         Affichage Angular (CommuneWeb)
 ───────────            ────────────────────────                         ──────────────────────────────
 tables, vues   <──>    Metier/<module>/*.cs        <──>  Web/Api/*.cs   <──>   src/app/pages/<module>/*.ts, *.html
 (Migrations/)          vos classes : règles métier      l'API JSON            vos pages : ce qu'on voit
                        (framework APJ)                  (déjà écrite)
```

| Couche | Dossier | Vous y touchez ? |
|---|---|---|
| Base de données | `Migrations/migrationJJMMAAAANNN.sql` | **Oui** : une migration par évolution (tables, vues, menu) |
| Classes métier | `CommuneApp/Metier/<module>/` | **Oui** : une classe par table, les règles (contrôles, calculs) |
| API (webservice JSON) | `CommuneApp/Web/Api/` | **Non** : elle sert automatiquement toutes vos classes |
| Affichage | `CommuneWeb/src/app/pages/<module>/` + `src/app/routes.ts` | **Oui** : vos pages Angular |
| Framework APJ | `Framework/` | **Jamais** |

### Où est le code de l'API (le webservice) ?

Dans `CommuneApp/Web/Api/`. Ce sont des **servlets du framework APJ**, qui reçoivent une requête HTTP et renvoient du JSON :

| Fichier | Adresses | Rôle |
|---|---|---|
| `ApiServlet.cs` | — | base commune : sécurité (session obligatoire, en-tête `X-Requested-With`), erreurs (`400 {"erreur": "..."}`), conversion des objets en JSON (`ApjJson`), lecture des filtres (`Criteres`) |
| `DonneesApi.cs` | `/api/rechercher`, `/api/objet`, `/api/champs`, `/api/liste`, `/api/crud` | **générique** : listes, fiches, formulaires, listes déroulantes, création / modification / suppression / validation / annulation, pour **n'importe quelle** classe métier |
| `MethodeApi.cs` | `/api/methode` | **générique** : appelle une méthode de votre classe métier marquée `[ApiMethode]` |
| `SessionApi.cs` | `/api/connexion`, `/api/session`, `/api/deconnexion`, `/api/menu` | connexion et menu dynamique |
| `ActeApi.cs`, `PersonneApi.cs` | `/api/acte/...`, `/api/personne/...`, `/api/budget` | servlets propres aux actes et aux personnes (écrites avant `/api/methode`) |

Le trajet complet d'une requête, avec le code des deux côtés, est montré à la section 3 (« Comment les deux applications communiquent »).

**Pour un nouveau module, vous n'écrivez rien dans `Web/Api`** :

- toute classe d'un dossier `Metier/<module>/` est accessible tout de suite (sauf les classes techniques `user` et `societe`) ;
- pour un calcul propre à votre module (statistique, résumé, action spéciale), écrivez une méthode dans **votre classe métier** et marquez-la `[ApiMethode]` (étape 3).

---

## 1. La base : une migration

Créez `Migrations/migration22122026001.sql` (date du jour + numéro), puis exécutez-la sur la base.

Règles à respecter :

- **nom de colonne = nom du champ C#** (`TARIF_JOUR` → champ `tarif_jour`) ;
- clé `ID VARCHAR2(36)` + une séquence `SEQ_<TABLE>` + une fonction `GETSEQ_<TABLE>` (utilisée pour fabriquer `EQP000001`) ;
- une table avec un état (créé / validé / annulé) a les colonnes `ETAT NUMBER` et `IDUSER` ;
- une **vue `<TABLE>_LIB`** ajoute les libellés des clés étrangères (nom du fokontany, nom de la personne...) pour les listes et les fiches ;
- script **rejouable** : le relancer ne casse rien (`ddl(...)` ignore « existe déjà », `CREATE OR REPLACE`, `WHERE NOT EXISTS`) ;
- le menu se crée aussi dans la migration (fin du script).

```sql
-- ============================================================
-- MIGRATION 22/12/2026 n°001 : EQUIPEMENTS COMMUNAUX ET RESERVATIONS
--   EQUIPEMENT_COMMUNAL    : salle, terrain, materiel de la commune, dans un fokontany, avec un tarif par jour
--   RESERVATION_EQUIPEMENT : reservation d'un equipement par une personne (etat 1 creee, 11 payee, 0 annulee)
-- Script REJOUABLE (relancer ne casse rien).
-- ============================================================

SET SQLBLANKLINES ON

DECLARE
    -- execute un ordre DDL ; ignore "existe deja" pour pouvoir relancer le script
    PROCEDURE ddl(p_sql VARCHAR2) IS
    BEGIN
        EXECUTE IMMEDIATE p_sql;
    EXCEPTION
        WHEN OTHERS THEN
            IF SQLCODE NOT IN (-955, -1430, -2260, -2261, -2264, -2275, -1408) THEN
                RAISE;
            END IF;
    END;
BEGIN
    ddl('CREATE TABLE EQUIPEMENT_COMMUNAL (
            ID                VARCHAR2(36) PRIMARY KEY,
            NOM               VARCHAR2(150) NOT NULL,
            TYPE_EQUIPEMENT   VARCHAR2(20) NOT NULL,
            CAPACITE          NUMBER(6),
            TARIF_JOUR        NUMBER(12,2) DEFAULT 0 NOT NULL,
            ID_FOKONTANY      VARCHAR2(36) NOT NULL,
            DATE_MISE_SERVICE DATE,
            OBSERVATION       VARCHAR2(500),
            CONSTRAINT FK_EQP_FKT FOREIGN KEY (ID_FOKONTANY) REFERENCES FOKONTANY(ID),
            CONSTRAINT CK_EQP_TYPE CHECK (TYPE_EQUIPEMENT IN (''SALLE'', ''TERRAIN'', ''MATERIEL''))
        )');

    ddl('CREATE TABLE RESERVATION_EQUIPEMENT (
            ID             VARCHAR2(36) PRIMARY KEY,
            ID_EQUIPEMENT  VARCHAR2(36) NOT NULL,
            ID_PERSONNE    VARCHAR2(36) NOT NULL,
            DATE_DEBUT     DATE NOT NULL,
            DATE_FIN       DATE NOT NULL,
            MONTANT        NUMBER(12,2) DEFAULT 0 NOT NULL,
            MOTIF          VARCHAR2(255),
            ETAT           NUMBER(2) DEFAULT 1 NOT NULL,
            IDUSER         VARCHAR2(50),
            CONSTRAINT FK_RSV_EQP  FOREIGN KEY (ID_EQUIPEMENT) REFERENCES EQUIPEMENT_COMMUNAL(ID),
            CONSTRAINT FK_RSV_PERS FOREIGN KEY (ID_PERSONNE)   REFERENCES PERSONNE(ID)
        )');

    -- une sequence par table (cle EQP000001, RSV000001...)
    ddl('CREATE SEQUENCE SEQ_EQUIPEMENT_COMMUNAL    START WITH 1 INCREMENT BY 1');
    ddl('CREATE SEQUENCE SEQ_RESERVATION_EQUIPEMENT START WITH 1 INCREMENT BY 1');
END;
/

-- fonctions lues par construirePK : preparePk("EQP", "getseq_equipement_communal")
CREATE OR REPLACE FUNCTION GETSEQ_EQUIPEMENT_COMMUNAL RETURN NUMBER IS RETOUR NUMBER;
BEGIN SELECT SEQ_EQUIPEMENT_COMMUNAL.NEXTVAL INTO RETOUR FROM DUAL; RETURN RETOUR; END;
/
CREATE OR REPLACE FUNCTION GETSEQ_RESERVATION_EQUIPEMENT RETURN NUMBER IS RETOUR NUMBER;
BEGIN SELECT SEQ_RESERVATION_EQUIPEMENT.NEXTVAL INTO RETOUR FROM DUAL; RETURN RETOUR; END;
/

-- vue de consultation : libelles des cles etrangeres + nombre de reservations (classe EquipementLib)
CREATE OR REPLACE VIEW EQUIPEMENT_COMMUNAL_LIB AS
SELECT e.ID, e.NOM, e.TYPE_EQUIPEMENT, e.CAPACITE, e.TARIF_JOUR, e.ID_FOKONTANY, e.DATE_MISE_SERVICE, e.OBSERVATION,
       f.NOM AS NOM_FOKONTANY,
       c.NOM AS NOM_COMMUNE,
       (SELECT COUNT(*) FROM RESERVATION_EQUIPEMENT r WHERE r.ID_EQUIPEMENT = e.ID AND r.ETAT > 0) AS NB_RESERVATION
FROM EQUIPEMENT_COMMUNAL e
JOIN FOKONTANY f ON f.ID = e.ID_FOKONTANY
JOIN COMMUNE c ON c.ID = f.ID_COMMUNE;

-- vue de consultation des reservations (classe ReservationLib)
CREATE OR REPLACE VIEW RESERVATION_EQUIPEMENT_LIB AS
SELECT r.ID, r.ID_EQUIPEMENT, r.ID_PERSONNE, r.DATE_DEBUT, r.DATE_FIN, r.MONTANT, r.MOTIF, r.ETAT, r.IDUSER,
       e.NOM AS NOM_EQUIPEMENT,
       p.NOM || ' ' || p.PRENOM AS NOM_PERSONNE,
       r.DATE_FIN - r.DATE_DEBUT + 1 AS NB_JOURS,
       CASE r.ETAT WHEN 0 THEN 'Annulee' WHEN 1 THEN 'Non payee' WHEN 11 THEN 'Payee' ELSE 'Autre' END AS ETAT_LIB
FROM RESERVATION_EQUIPEMENT r
JOIN EQUIPEMENT_COMMUNAL e ON e.ID = r.ID_EQUIPEMENT
JOIN PERSONNE p ON p.ID = r.ID_PERSONNE;

-- menu : Equipements > Liste des equipements, Reservations (droits pour tous les utilisateurs : REFUSER = *)
INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
SELECT 'MENDYNEQUIP01', 'Equipements', 'stadium', NULL, 23, 1, NULL FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM MENUDYNAMIQUE WHERE ID = 'MENDYNEQUIP01');

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
SELECT 'MENDYNEQUIP02', 'Liste des equipements', 'list', 'module.jsp?but=equipement/equipement-liste.jsp', 1, 2, 'MENDYNEQUIP01' FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM MENUDYNAMIQUE WHERE ID = 'MENDYNEQUIP02');

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
SELECT 'MENDYNEQUIP03', 'Reservations', 'event', 'module.jsp?but=equipement/reservation-liste.jsp', 2, 2, 'MENDYNEQUIP01' FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM MENUDYNAMIQUE WHERE ID = 'MENDYNEQUIP03');

INSERT INTO USERMENU (ID, REFUSER, IDMENU, INTERDIT)
SELECT 'UMEQUIP01', '*', 'MENDYNEQUIP01', 0 FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM USERMENU WHERE ID = 'UMEQUIP01');

COMMIT;
```

Exécution (deux fois, la deuxième ne doit rien casser), depuis le dossier `Migrations` :

```bash
printf "@migration22122026001.sql\nexit\n" > zz_run.sql
timeout 120 sqlplus -s -L mazok/mazok@localhost:1521/ORCL @zz_run.sql < /dev/null
timeout 120 sqlplus -s -L mazok/mazok@localhost:1521/ORCL @zz_run.sql < /dev/null
rm zz_run.sql
```

Vérification :

```sql
SELECT object_name, object_type, status FROM user_objects WHERE object_name LIKE '%EQUIPEMENT%';
-- tout doit etre VALID : 2 tables, 2 sequences, 2 fonctions, 2 vues
```

---

## 2. Les classes métier (C#)

Un dossier par module : `CommuneApp/Metier/equipement/`. Le **namespace = le nom du dossier** (`equipement`) ; dans l'affichage, la classe s'appelle alors `'equipement.Equipement'`.

### Les règles du framework (à connaître par cœur)

1. Un champ `private` par colonne, **même nom** que la colonne (en minuscules) : `TARIF_JOUR` → `private double tarif_jour;`
2. Accesseurs `public virtual` : `get` + nom du champ avec la 1re lettre en majuscule : `getTarif_jour()`, `setTarif_jour(...)`.
3. Types : `string` (VARCHAR2), `int` / `double` (NUMBER, vaut 0 si vide), `Date` (DATE, de `JavaCompat`).
4. Constructeur sans paramètre avec `setNomTable("TABLE")`.
5. Obligatoire : `construirePK` (préfixe + fonction de séquence), `getTuppleID`, `getAttributIDName` ; `getValColLibelle` pour les listes déroulantes.
6. Les règles métier vont **ici**, jamais dans l'affichage : erreur = `throw new Exception("message clair")`, que la page affiche dans une alerte.

| Où mettre un contrôle | Méthode à redéfinir |
|---|---|
| création | `controler(Connection c)` (appelée avant l'insertion : on peut aussi y calculer un champ) |
| modification | `updateObject(string u, Connection c)` puis `base.updateObject(u, c)` |
| suppression | `controlerDelete(Connection c)` |
| validation / annulation (`ClassEtat`) | `validerObject`, `controleAnnuler` |

### `Metier/equipement/Equipement.cs` : table simple (`ClassMAPTable`)

```csharp
using System;
using System.Collections.Generic;
using CommuneApp.Web.Api;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using Fokotany = fokotany.Fokotany;

namespace equipement
{
    // Equipement de la commune (table EQUIPEMENT_COMMUNAL) : salle, terrain ou materiel, dans un fokontany.
    // Regle du framework : un champ par colonne, meme nom (TARIF_JOUR -> tarif_jour -> getTarif_jour()).
    public class Equipement : ClassMAPTable
    {
        public static readonly string[] TYPES = { "SALLE", "TERRAIN", "MATERIEL" };

        private string id;
        private string nom;
        private string type_equipement;
        private int capacite;
        private double tarif_jour;
        private string id_fokontany;
        private Date date_mise_service;
        private string observation;

        public Equipement() {
            this.setNomTable("EQUIPEMENT_COMMUNAL");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }

        public virtual string getNom() { return nom; }
        public virtual void setNom(string nom) { this.nom = nom; }

        public virtual string getType_equipement() { return type_equipement; }
        public virtual void setType_equipement(string type_equipement) { this.type_equipement = type_equipement; }

        public virtual int getCapacite() { return capacite; }
        public virtual void setCapacite(int capacite) { this.capacite = capacite; }

        public virtual double getTarif_jour() { return tarif_jour; }
        public virtual void setTarif_jour(double tarif_jour) { this.tarif_jour = tarif_jour; }

        public virtual string getId_fokontany() { return id_fokontany; }
        public virtual void setId_fokontany(string id_fokontany) { this.id_fokontany = id_fokontany; }

        public virtual Date getDate_mise_service() { return date_mise_service; }
        public virtual void setDate_mise_service(Date date_mise_service) { this.date_mise_service = date_mise_service; }

        public virtual string getObservation() { return observation; }
        public virtual void setObservation(string observation) { this.observation = observation; }

        // ---- controles (appeles par le framework) ----

        // creation : appele par createObject avant l'insertion
        public override void controler(Connection c) {
            controlerEquipement(c);
        }

        // modification : le framework n'appelle pas controler, on le fait ici
        public override int updateObject(string u, Connection c) {
            controlerEquipement(c);
            return base.updateObject(u, c);
        }

        public virtual void controlerEquipement(Connection c) {
            if (string.IsNullOrWhiteSpace(nom)) throw new Exception("Le nom de l'equipement est obligatoire");
            nom = nom.Trim();
            if (Array.IndexOf(TYPES, type_equipement) < 0) throw new Exception("Type d'equipement inconnu : " + type_equipement);
            if (capacite < 0) throw new Exception("La capacite ne peut pas etre negative");
            if (tarif_jour < 0) throw new Exception("Le tarif ne peut pas etre negatif");
            if (string.IsNullOrEmpty(id_fokontany)) throw new Exception("Le fokontany est obligatoire");
            Fokotany[] f = (Fokotany[]) CGenUtil.rechercher(new Fokotany(), null, null, c, " and id = '" + id_fokontany.Replace("'", "''") + "'");
            if (f.Length == 0) throw new Exception("Fokontany introuvable : " + id_fokontany);
        }

        // suppression refusee tant qu'il y a des reservations
        public override void controlerDelete(Connection c) {
            Reservation[] r = (Reservation[]) CGenUtil.rechercher(new Reservation(), null, null, c, " and id_equipement = '" + id + "'");
            if (r.Length > 0) throw new Exception("L'equipement a " + r.Length + " reservation(s) : il ne peut pas etre supprime");
        }

        // ---- methode appelee par l'affichage (apj.appeler('equipement.Equipement', 'occupation', { id })) ----

        // reservations payees d'un equipement : nombre, jours reserves, recette
        [ApiMethode]
        public static object occupation(Parametres p, string u, Connection c) {
            string id = p.obligatoire("id").Replace("'", "''");
            ReservationLib[] payees = (ReservationLib[]) CGenUtil.rechercher(new ReservationLib(), null, null, c,
                    " and id_equipement = '" + id + "' and etat = 11");
            int jours = 0;
            double recette = 0;
            foreach (ReservationLib r in payees) {
                jours += r.getNb_jours();
                recette += r.getMontant();
            }
            return new Dictionary<string, object> { { "reservations", payees.Length }, { "jours", jours }, { "recette", recette } };
        }

        // ---- cle et libelle (obligatoires pour le framework) ----

        public override void construirePK(Connection c) {
            this.preparePk("EQP", "getseq_equipement_communal");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }

        // libelle dans les listes deroulantes (liste('Equipement', 'equipement.Equipement', 'nom'))
        public override string getValColLibelle() { return nom; }
    }
}
```

### `Metier/equipement/EquipementLib.cs` : la vue de consultation

Elle **hérite** de la classe de la table et ajoute seulement les colonnes de la vue. On l'utilise pour lire (listes, fiches) ; on écrit avec `Equipement`.

```csharp
namespace equipement
{
    // Consultation d'un equipement (vue EQUIPEMENT_COMMUNAL_LIB) : fokontany, commune, nombre de reservations
    public class EquipementLib : Equipement
    {
        private string nom_fokontany;
        private string nom_commune;
        private int nb_reservation;

        public EquipementLib() {
            this.setNomTable("EQUIPEMENT_COMMUNAL_LIB");
        }

        public virtual string getNom_fokontany() { return nom_fokontany; }
        public virtual void setNom_fokontany(string nom_fokontany) { this.nom_fokontany = nom_fokontany; }

        public virtual string getNom_commune() { return nom_commune; }
        public virtual void setNom_commune(string nom_commune) { this.nom_commune = nom_commune; }

        public virtual int getNb_reservation() { return nb_reservation; }
        public virtual void setNb_reservation(int nb_reservation) { this.nb_reservation = nb_reservation; }
    }
}
```

### `Metier/equipement/Reservation.cs` : table avec état (`ClassEtat`)

`ClassEtat` gère la colonne `ETAT` : 1 = créée (non payée), 11 = validée (payée), 0 = annulée. Les champs `etat` et `iduser` sont hérités : **ne pas les redéclarer**. Le framework refuse déjà de modifier un objet validé.

```csharp
using System;
using JavaCompat;
using bean;
using utilitaire;
using CGenUtil = bean.CGenUtil;
using ConstanteEtat = constante.ConstanteEtat;
using Personne = personne.Personne;

namespace equipement
{
    // Reservation d'un equipement (table RESERVATION_EQUIPEMENT). ClassEtat : colonne ETAT geree par le framework
    // (1 creee = non payee, 11 validee = payee, 0 annulee) ; etat et iduser sont herites, ne pas les redeclarer.
    public class Reservation : ClassEtat
    {
        private string id;
        private string id_equipement;
        private string id_personne;
        private Date date_debut;
        private Date date_fin;
        private double montant;
        private string motif;

        public Reservation() {
            this.setNomTable("RESERVATION_EQUIPEMENT");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }

        public virtual string getId_equipement() { return id_equipement; }
        public virtual void setId_equipement(string id_equipement) { this.id_equipement = id_equipement; }

        public virtual string getId_personne() { return id_personne; }
        public virtual void setId_personne(string id_personne) { this.id_personne = id_personne; }

        public virtual Date getDate_debut() { return date_debut; }
        public virtual void setDate_debut(Date date_debut) { this.date_debut = date_debut; }

        public virtual Date getDate_fin() { return date_fin; }
        public virtual void setDate_fin(Date date_fin) { this.date_fin = date_fin; }

        public virtual double getMontant() { return montant; }
        public virtual void setMontant(double montant) { this.montant = montant; }

        public virtual string getMotif() { return motif; }
        public virtual void setMotif(string motif) { this.motif = motif; }

        // ---- regles metier ----

        public override void controler(Connection c) {
            controlerReservation(c);
        }

        public override int updateObject(string u, Connection c) {
            controlerReservation(c);
            return base.updateObject(u, c);   // ClassEtat refuse deja la modification d'une reservation payee
        }

        // dates coherentes, equipement libre sur la periode, personne vivante ; montant = nombre de jours x tarif
        public virtual void controlerReservation(Connection c) {
            if (string.IsNullOrEmpty(id_equipement)) throw new Exception("L'equipement est obligatoire");
            if (string.IsNullOrEmpty(id_personne)) throw new Exception("La personne est obligatoire");
            if (date_debut == null || date_fin == null) throw new Exception("Les dates de debut et de fin sont obligatoires");
            if (date_fin.getTime() < date_debut.getTime()) throw new Exception("La date de fin est avant la date de debut");

            Equipement[] e = (Equipement[]) CGenUtil.rechercher(new Equipement(), null, null, c, " and id = '" + id_equipement.Replace("'", "''") + "'");
            if (e.Length == 0) throw new Exception("Equipement introuvable : " + id_equipement);
            Personne[] p = (Personne[]) CGenUtil.rechercher(new Personne(), null, null, c, " and id = '" + id_personne.Replace("'", "''") + "'");
            if (p.Length == 0) throw new Exception("Personne introuvable : " + id_personne);
            if (p[0].getDate_deces() != null) throw new Exception("Cette personne est decedee");

            // une autre reservation non annulee du meme equipement sur la meme periode ?
            string debut = Utilitaire.datetostring(date_debut), fin = Utilitaire.datetostring(date_fin);
            Reservation[] autres = (Reservation[]) CGenUtil.rechercher(new Reservation(), null, null, c,
                    " and id_equipement = '" + id_equipement.Replace("'", "''") + "' and etat > 0"
                    + " and date_debut <= TO_DATE('" + fin + "','DD/MM/YYYY') and date_fin >= TO_DATE('" + debut + "','DD/MM/YYYY')"
                    + (string.IsNullOrEmpty(id) ? "" : " and id <> '" + id + "'"));
            if (autres.Length > 0) throw new Exception("L'equipement est deja reserve du " + Utilitaire.datetostring(autres[0].getDate_debut())
                    + " au " + Utilitaire.datetostring(autres[0].getDate_fin()));

            montant = nombreDeJours() * e[0].getTarif_jour();
        }

        public virtual int nombreDeJours() {
            return (int) Math.Round((date_fin.getTime() - date_debut.getTime()) / 86400000.0) + 1;
        }

        // une reservation payee ne s'annule pas et ne se supprime pas
        public override void controleAnnuler(Connection c) {
            if (getEtat() >= ConstanteEtat.getEtatValider()) throw new Exception("Une reservation payee ne peut pas etre annulee");
            if (getEtat() == ConstanteEtat.getEtatAnnuler()) throw new Exception("Reservation deja annulee");
        }

        public override void controleAnnule(Connection c) {
            controleAnnuler(c);
        }

        public override void controlerDelete(Connection c) {
            if (getEtat() >= ConstanteEtat.getEtatValider()) throw new Exception("Une reservation payee ne peut pas etre supprimee");
        }

        public override void construirePK(Connection c) {
            this.preparePk("RSV", "getseq_reservation_equipement");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }

        public override string getValColLibelle() { return id; }
    }
}
```

### `Metier/equipement/ReservationLib.cs`

```csharp
namespace equipement
{
    // Consultation d'une reservation (vue RESERVATION_EQUIPEMENT_LIB) : equipement, personne, nombre de jours, etat en clair
    public class ReservationLib : Reservation
    {
        private string nom_equipement;
        private string nom_personne;
        private int nb_jours;
        private string etat_lib;

        public ReservationLib() {
            this.setNomTable("RESERVATION_EQUIPEMENT_LIB");
        }

        public virtual string getNom_equipement() { return nom_equipement; }
        public virtual void setNom_equipement(string nom_equipement) { this.nom_equipement = nom_equipement; }

        public virtual string getNom_personne() { return nom_personne; }
        public virtual void setNom_personne(string nom_personne) { this.nom_personne = nom_personne; }

        public virtual int getNb_jours() { return nb_jours; }
        public virtual void setNb_jours(int nb_jours) { this.nb_jours = nb_jours; }

        public virtual string getEtat_lib() { return etat_lib; }
        public virtual void setEtat_lib(string etat_lib) { this.etat_lib = etat_lib; }
    }
}
```

### Lire la base dans une classe métier

```csharp
// tous les equipements d'un fokontany, tries par nom
Equipement[] liste = (Equipement[]) CGenUtil.rechercher(new Equipement(), null, null, c,
        " and id_fokontany = '" + idFokontany.Replace("'", "''") + "' order by nom");
```

Toujours doubler les apostrophes d'une valeur placée dans le SQL (`.Replace("'", "''")`).

---

## 3. L'API : rien à écrire

Dès que la classe existe, l'affichage peut l'utiliser :

| Besoin | Dans une page (`.ts`) | Côté serveur (framework) |
|---|---|---|
| liste paginée avec filtres | `pageListe({ classe: 'equipement.EquipementLib', ... })` ou `apj.rechercher(...)` | `/api/rechercher` → `UserEJB.getDataPage` |
| toutes les lignes | `await apj.tout('equipement.ReservationLib', { eq_id_equipement: id })` | `/api/rechercher?npp=-1` → `getData` |
| un objet | `await apj.objet('equipement.EquipementLib', id)` | `/api/objet` |
| liste déroulante | `liste('Équipement', 'equipement.Equipement', 'nom')` ou `apj.liste(...)` | `/api/liste` → `affichage.Liste` |
| créer, modifier | `pageSaisie({ classe: 'equipement.Equipement', ... })` ou `apj.crud('insert' / 'update', ...)` | `/api/crud` → `createObject` / `updateObject` (vos contrôles s'exécutent) |
| supprimer, valider, annuler | `suppression(...)` ou `apj.crud('delete' / 'valider' / 'annuler', classe, { id })` | `/api/crud` → `deleteObject` / `validerObject` / `annulerObject` |
| calcul propre au module | `await apj.appeler('equipement.Equipement', 'occupation', { id })` | `/api/methode` → votre méthode `[ApiMethode]` |

Filtres acceptés par `apj.rechercher` / `apj.tout` (`champ` = nom d'un champ de la classe) :

| Paramètre | Signification |
|---|---|
| `crit_nom: 'Sal'` | contient (LIKE du framework) pour un texte, égal sinon |
| `eq_id_equipement: 'EQP000001'` | égal |
| `ne_etat: 0` | différent |
| `null_date_fin: 1` / `null_date_fin: 0` | vide / renseigné |
| `min_date_debut: '01/01/2026'`, `max_date_debut: '31/12/2026'` | intervalle (dates JJ/MM/AAAA ou nombres) |
| `ordre: 'date_debut desc, nom'` | tri |
| `motscles: 'Rabe'` | texte cherché dans toutes les colonnes texte |
| `somme: 'montant'` | total d'une colonne (récapitulation) |

### Comment les deux applications communiquent (le webservice)

Il y a deux programmes : **l'affichage** (Angular, dans le navigateur) et **le back-end** (C#, sur le serveur). Ils se parlent par des requêtes HTTP qui renvoient du **JSON**. Voici le trajet complet quand une liste s'affiche :

```
Navigateur (Angular)                                             Serveur (C#)
────────────────────                                             ────────────
1. la page demande les lignes
   apj.rechercher('equipement.EquipementLib', { crit_nom: 'Sal' })
      │  CommuneWeb/src/app/apj/api.ts
      ▼
2. requête HTTP  GET /api/rechercher?classe=equipement.EquipementLib&crit_nom=Sal&page=1
   en-tête X-Requested-With: XMLHttpRequest  + cookie de session  ───────────►  3. Program.cs envoie /api/... aux servlets
                                                                                4. ApiServlet.executer : session ? en-tête ?
                                                                                5. RechercheServlet.lire (DonneesApi.cs) :
                                                                                   Criteres.lire -> UserEJB.getDataPage (framework)
                                                                                   -> SELECT ... FROM EQUIPEMENT_COMMUNAL_LIB
                                                                                      WHERE upper(nom) like upper('%Sal%')
                                                                                6. ApjJson.lignes : objets -> JSON
7. réponse JSON  ◄────────────────────────────────────────────────────────────
   { "cle": "id", "champs": [...], "lignes": [ { "id": "EQP000001", "nom": "Salle des fetes", ... } ],
     "total": 1, "page": 1, "npp": 100, "sommes": {} }
8. la page affiche le tableau avec ces lignes (apj/liste/liste.ts et liste.html)
```

Le code, des deux côtés :

**Côté affichage : `CommuneWeb/src/app/apj/api.ts`** (le seul fichier qui appelle le serveur ; les pages passent par lui) :

```ts
// toutes les requetes passent ici : en-tete exige par les servlets, erreur -> message
async function appeler<T>(url: string, init: RequestInit): Promise<T> {
  const r = await fetch(url, { ...init, headers: { ...init.headers, 'X-Requested-With': 'XMLHttpRequest' } });
  ...                                   // lecture du JSON ; si r.ok est faux : throw new ErreurApi(corps.erreur)
}

export const apj = {
  rechercher(classe, params) { return get('/api/rechercher', { classe, ...params }); },   // liste paginee
  tout(classe, params)       { ... get('/api/rechercher', { ..., npp: -1 }) ... },        // toutes les lignes
  objet(classe, id)          { return get('/api/objet', { classe, id }); },               // un objet
  champs(classe)             { return get('/api/champs', { classe }); },                  // champs d'un formulaire
  liste(classe, libelle)     { return get('/api/liste', { classe, libelle }); },          // liste deroulante
  crud(acte, classe, valeurs){ return post('/api/crud', { ...valeurs, acte, classe }); }, // insert, update, delete, valider, annuler
  appeler(classe, methode, params)  { return get('/api/methode', ...); },                 // methode [ApiMethode], lecture
  executer(classe, methode, params) { return post('/api/methode', ...); },                // methode [ApiMethode], enregistrement
};
```

**Côté serveur : `CommuneApp/Web/Api/`**. Chaque adresse `/api/...` est une **servlet du framework APJ** : une classe marquée `[WebServlet(urlPatterns = ...)]`, enregistrée au démarrage par `app.MapAnnotatedServlets(...)` dans `CommuneApp/Program.cs`.

```csharp
// DonneesApi.cs : GET /api/rechercher
[WebServlet(name = "ApiRechercher", urlPatterns = new[] { "/api/rechercher" })]
public class RechercheServlet : ApiServlet
{
    protected override object lire(HttpServletRequest req, UserEJB u)      // lire = GET, ecrire = POST
    {
        ClassMAPTable e = ApjJson.instancier(req.getParameter("classe"));  // "equipement.EquipementLib" -> new EquipementLib()
        ...
        Criteres cr = Criteres.lire(req, e, cols);                         // crit_, min_, max_, eq_... -> conditions SQL
        ResultatEtSomme rs = u.getDataPage(e, cr.colInt, cr.valInt, page, cr.apresWhere + cr.ordre, sommes, c, npp);
        r.put("lignes", ApjJson.lignes(res, cols));                        // objets du framework -> JSON
        return r;
    }
}
```

```csharp
// ApiServlet.cs : ce que toutes les servlets font avant et apres (une seule fois pour toutes)
private void executer(HttpServletRequest req, HttpServletResponse resp, bool post)
{
    if (!"XMLHttpRequest".Equals(req.getHeader("X-Requested-With"))) { 403 "Requete refusee" }   // protection
    UserEJB u = (UserEJB) req.getSession().getAttribute("u");                                    // utilisateur connecte
    if (u == null) { 401 "Veuillez vous connecter" }                                             // -> page de connexion
    try   { object r = post ? ecrire(req, u) : lire(req, u); sortie.write(r.toString()); }       // la reponse JSON
    catch (Exception e) { 400 {"erreur": message} }        // votre throw new Exception("...") -> alerte dans la page
}
```

À retenir :

- **L'affichage ne parle jamais à la base** : il appelle `/api/...`, la servlet appelle le framework et vos classes métier.
- **Une erreur métier** (`throw new Exception("La date de fin est avant la date de debut")` dans votre classe) revient en JSON `{"erreur": "..."}` et s'affiche dans une alerte, sans rien écrire de plus.
- Pour voir ce qui passe : dans le navigateur, **F12 → onglet Réseau (Network)**, filtrez sur `api` : chaque requête, ses paramètres et sa réponse JSON.

### Une méthode métier appelable depuis l'affichage : `[ApiMethode]`

Dans la classe métier (voir `Equipement.occupation` ci-dessus) :

```csharp
using CommuneApp.Web.Api;      // [ApiMethode] et Parametres

[ApiMethode]
public static object occupation(Parametres p, string u, Connection c) {
    string id = p.obligatoire("id");          // aussi : p.texte, p.entier, p.nombre, p.date (JJ/MM/AAAA)
    ...
    return new Dictionary<string, object> { { "reservations", 3 }, { "recette", 45000.0 } };
}
```

- Signature **obligatoire** : `public static object nom(Parametres p, string u, Connection c)` + `[ApiMethode]` ; sans l'attribut, la méthode est refusée.
- `u` = l'utilisateur connecté (pour `createObject(u, c)`), `c` = la connexion (une seule transaction).
- Ce qu'elle renvoie devient du JSON : un objet du framework (ses colonnes), un tableau ou une liste d'objets, un `Dictionary`, un texte, un nombre, une date (JJ/MM/AAAA). Un texte ou un nombre seul arrive dans `{ "valeur": ... }`.
- Dans l'affichage :
  - `apj.appeler(classe, methode, params)` : **lecture**, rien n'est enregistré (la transaction est annulée à la fin) ;
  - `apj.executer(classe, methode, params)` : **enregistrement**, la transaction est validée si la méthode réussit, annulée sinon (tout ou rien).

---

## 4. L'affichage (Angular) en détail

C'est la partie que vous écrirez le plus souvent. Elle est dans `CommuneWeb/src/app/pages/<module>/`. Il y a deux façons d'écrire une page :

- la **décrire** (liste, saisie, fiche classiques) : quelques lignes de TypeScript, aucun HTML, le moteur l'affiche (4.2 à 4.7) ;
- l'écrire en **Angular** quand elle est particulière : un fichier `.ts` (les données, les actions) et un fichier `.html` (ce qu'on voit) (4.8).

### 4.1 Comment une page s'affiche

1. L'utilisateur ouvre une adresse : `http://localhost:5080/app/equipement/equipement-fiche?id=EQP000001`.
2. Angular cherche la page `equipement/equipement-fiche` dans `src/app/routes.ts` (étape 5).
3. La page reçoit les **paramètres de l'adresse** (ce qui suit `?`) : ici `id` = `EQP000001`. C'est l'équivalent de `request.getParameter("id")` en JSP.
4. La page lit ses données par l'API et s'affiche :
   - si c'est une **description** (`pageListe`, `pageSaisie`, `pageFiche`), le moteur (`src/app/apj/`) fait tout ;
   - si c'est un **composant Angular**, c'est son fichier `.html` qui est affiché.
5. La page remplace la précédente dans le gabarit APJ (en-tête, menu, pied restent en place). Le bouton « Précédent » du navigateur fonctionne.

Chaque clic sur un lien, un bouton, un filtre, une page de résultats ou un onglet change l'adresse, et la page suit. Une adresse de liste filtrée (par exemple `?crit_nom=Sal&ordre=nom%20desc`) peut donc être copiée, mise en favori ou envoyée : elle rouvre la même liste.

Un fichier de pages commence toujours par importer ce qu'il utilise depuis le moteur :

```ts
import { bouton, choix, intervalle, liste, pageFiche, pageListe, pageSaisie } from '../../apj';
```

Le moteur (`src/app/apj/`) contient tout : les descriptions, les blocs du gabarit, l'accès à l'API (`apj`), les formats (`ariary`, `aujourdhui`...). L'éditeur (VS Code) complète les noms et signale les erreurs de frappe.

---

### 4.2 Lister : `pageListe`

`pageListe` est l'équivalent de `PageRecherche` du framework : un titre, des boutons, puis une liste avec filtre, tri, colonnes au choix, export et pagination.

```ts
export const EquipementListe = pageListe({
  titre: 'Équipements de la commune',            // grand titre (et nom du fichier exporté)
  texte: 'Salles, terrains et matériel loués à la journée.',   // paragraphe sous le titre (facultatif)
  classe: 'equipement.EquipementLib',            // classe lue : en général la vue _LIB (libellés joints)
  criteres: { ... },                             // champs du formulaire de filtre (4.3)
  colonnes: { ... },                             // colonnes du tableau (4.4)
  liens: { nom: 'equipement/equipement-fiche' }, // colonne cliquable -> fiche (4.4)
  ordre: 'nom',                                  // tri par défaut (4.3)
  somme: ['tarif_jour'],                         // colonnes totalisées dans la récapitulation (facultatif)
  boutons: [bouton('Nouvel équipement', 'equipement/equipement-saisie')],   // boutons sous le titre
  remarque: 'Texte sous les boutons (facultatif)',
});
```

| Propriété | Obligatoire | Rôle |
|---|---|---|
| `titre` | oui | titre de la page ; sert aussi de nom au fichier exporté |
| `classe` | oui | classe métier lue (`'module.Classe'`) ; une vue `XLib` pour avoir les libellés (nom du fokontany...) |
| `colonnes` | oui | colonnes affichées, dans l'ordre : `{ champ: 'Titre de la colonne' }` |
| `criteres` | non | formulaire de filtre ; sans critères, pas de bouton « Filtre » |
| `liens` | non | colonnes cliquables |
| `ordre` | non | tri au premier affichage |
| `somme` | non | totaux de colonnes numériques |
| `texte`, `remarque`, `boutons` | non | ce qui s'affiche au-dessus de la liste |

Ce que l'utilisateur obtient, sans rien écrire de plus :

| Élément | Ce qu'il fait | Dans l'adresse |
|---|---|---|
| bouton **Filtre** (avec le nombre de filtres actifs) | ouvre le formulaire des `criteres` | `crit_nom=Sal`, `min_capacite=10`... |
| bouton **Réorganiser** | choisir jusqu'à 7 colonnes parmi tous les champs de la classe + tri | `col=nom,tarif_jour`, `ordre=...` |
| bouton **Exporter** | csv, xml ou pdf, page actuelle ou toutes les données | — |
| **Recherche par mots-clés** | cherche le texte dans toutes les colonnes texte | `motscles=Sal` |
| **Récapitulation** | nombre de lignes et totaux (`somme`) | — |
| clic sur un **titre de colonne** | trie par cette colonne (croissant, puis décroissant) | `ordre=nom%20asc` |
| **pagination** en bas | page suivante / précédente, résultats par page | `page=2`, `npp=25` |

---

### 4.3 Filtrer : les critères

#### Les critères du formulaire de filtre (`criteres`)

`criteres` décrit les champs du formulaire « Filtre ». La **clé** est le nom d'un champ de la classe lue (`classe`) ; la **valeur** dit comment le saisir.

```ts
criteres: {
  nom: 'Nom',                                              // 1. texte
  date_mise_service: 'Mis en service le',                  // 2. date seule (champ de type date)
  capacite: intervalle('Capacité de', 'à'),                // 3. intervalle : deux champs
  type_equipement: choix('Type', ['', 'Tous'], ['SALLE', 'Salle'], ['TERRAIN', 'Terrain']),   // 4. liste de choix
  nom_fokontany: 'Fokontany',                              // 5. colonne de la vue (libellé joint)
},
```

| Forme | Ce qui s'affiche | Envoyé au serveur | Condition SQL produite par le framework |
|---|---|---|---|
| `nom: 'Nom'` (champ texte) | une zone de texte | `crit_nom=sal` | `upper(nom) like upper('%sal%')` : **contient**, majuscules ignorées |
| `date_mise_service: 'Le'` (champ date ou nombre) | un champ date (calendrier) ou texte | `crit_date_mise_service=01/12/2026` | `date_mise_service = TO_DATE('01/12/2026')` : **égal** |
| `capacite: intervalle('Capacité de', 'à')` | deux champs : du / au | `min_capacite=10&max_capacite=50` | `capacite >= 10 AND capacite <= 50` (bornes comprises ; une seule borne possible) |
| `type_equipement: choix('Type', ['', 'Tous'], ['SALLE', 'Salle'])` | une liste déroulante à choix écrits dans le code | `crit_type_equipement=SALLE` | comme un texte : **contient** |
| `id_fokontany: liste('Fokontany', 'fokotany.Fokotany', 'nom')` | une liste déroulante lue dans une table, « Tous » en tête | `eq_id_fokontany=FKT000019` | `id_fokontany = 'FKT000019'` : **égal** |

Bon à savoir :

- **Le libellé** (`'Nom'`, `'Capacité de'`) est ce que voit l'utilisateur ; la clé (`nom`, `capacite`) doit être **exactement** un champ de la classe, sinon le serveur répond « Champ inconnu ».
- **Le type du champ décide de la zone de saisie** : un champ `Date` en C# donne un calendrier ; vous n'avez rien à préciser.
- Dans `choix(...)`, mettez **`['', 'Tous']` en premier** : la valeur vide = pas de filtre. Le premier élément de chaque paire est la valeur envoyée, le second ce qu'on lit. Avec `liste(...)`, le choix « Tous » est ajouté automatiquement.
- `choix` filtre en « contient » : `['Marie', 'Marié(e)']` trouve aussi « Mariee ». Choisissez des valeurs qui ne se contiennent pas l'une l'autre.
- Pour filtrer sur un **libellé d'une autre table** (nom du fokontany, nom de la personne), il faut que la colonne existe dans la **vue `_LIB`** (étape 1), et lire cette vue (`classe: '...Lib'`).
- Une date se saisit au format `JJ/MM/AAAA` (le calendrier le fait pour vous).

#### Les filtres fixes (`filtres`)

Un filtre fixe s'applique toujours, sans formulaire : lignes d'un équipement dans sa fiche, onglets, listes déroulantes. Le nom du paramètre = un **préfixe** + le nom du champ :

| Préfixe | Exemple | Condition |
|---|---|---|
| `eq_` | `eq_id_equipement: 'EQP000001'` | égal |
| `ne_` | `ne_etat: 0` | différent |
| `null_` | `null_date_deces: 1` / `null_date_deces: 0` | vide / renseigné |
| `crit_` | `crit_nom: 'Sal'` | contient (texte) |
| `min_`, `max_` | `min_date_debut: '01/01/2026'` | à partir de / jusqu'à (bornes comprises) |

```ts
// dans une fiche : seulement les réservations de cet équipement, non annulées
filtres: (equipement) => ({ eq_id_equipement: equipement.id, ne_etat: 0 }),

// dans un onglet : (id) = identifiant de la fiche
filtres: (id) => ({ eq_id_personne: id }),

// liste déroulante : seulement les personnes vivantes
liste('Personne', 'personne.PersonneLib', 'nom_complet', { criteres: { null_date_deces: 1 } }),

// dans une page Angular (4.8)
const lignes = await apj.tout('equipement.ReservationLib', { eq_id_equipement: id, min_date_debut: '01/01/2026', ordre: 'date_debut' });
```

#### Le tri (`ordre`)

`ordre` est le tri au premier affichage, comme un `order by` : une ou plusieurs colonnes, séparées par des virgules, avec `asc` (croissant, par défaut) ou `desc`, et éventuellement `nulls first` / `nulls last`.

```ts
ordre: 'date_debut desc, nom',            // les plus récentes d'abord, puis par nom
ordre: 'date_fin nulls first, id',        // les lignes sans date de fin en premier
```

Seuls des noms de champs de la classe sont acceptés : le serveur refuse tout le reste (« Tri invalide »). L'utilisateur peut ensuite changer le tri en cliquant sur un titre de colonne.

#### Les totaux (`somme`)

`somme: ['montant']` ajoute « Somme de montant » dans la récapitulation, au-dessus du tableau. Le total porte sur **toutes** les lignes filtrées, pas seulement la page affichée. Seulement pour des champs numériques (`int`, `double`).

---

#### D'où viennent les choix d'une liste déroulante ? Valeurs écrites dans le code ou lues dans la base

Prenons `TYPES` dans `equipement.ts` :

```ts
/** Choix du type d'equipement (valeurs de la contrainte CK_EQP_TYPE). */
const TYPES: [string, string][] = [
  ['SALLE', 'Salle'],
  ['TERRAIN', 'Terrain'],
  ['MATERIEL', 'Matériel'],
];
```

**1. Qu'est-ce qui est stocké ?** Dans la base, la colonne `TYPE_EQUIPEMENT` de la table `EQUIPEMENT_COMMUNAL` contient le **code** : `'SALLE'`, `'TERRAIN'` ou `'MATERIEL'`. C'est tout : il n'y a **pas** de table des types. `TYPES` ne stocke rien, ce n'est qu'une liste de choix pour l'écran. Dans chaque paire :

| | `'SALLE'` (1er élément) | `'Salle'` (2e élément) |
|---|---|---|
| rôle | la **valeur** : enregistrée dans la colonne, envoyée dans le filtre | le **texte** que l'utilisateur lit dans la liste déroulante |
| où on la retrouve | base (`TYPE_EQUIPEMENT = 'SALLE'`), adresse (`crit_type_equipement=SALLE`) | seulement à l'écran |

**2. Qui décide des valeurs permises ?** Pas l'affichage (il peut être contourné). Les règles sont dans la base et dans la classe C# :

| Endroit | Code | Rôle |
|---|---|---|
| base (migration) | `CONSTRAINT CK_EQP_TYPE CHECK (TYPE_EQUIPEMENT IN ('SALLE', 'TERRAIN', 'MATERIEL'))` | refuse toute autre valeur |
| classe C# | `Equipement.TYPES` + `controlerEquipement` : « Type d'equipement inconnu » | message clair à l'utilisateur |
| affichage | `TYPES` dans `equipement.ts` | les choix proposés et leur texte |

Pour ajouter un type écrit dans le code, il faut donc modifier ces **trois** endroits (une nouvelle migration pour la contrainte).

**3. Quelle colonne est filtrée ?** Celle de la **clé** du critère : dans `criteres: { type_equipement: choix('Type', ['', 'Tous'], ...TYPES) }`, la clé `type_equipement` est la colonne. Ce qui se passe quand l'utilisateur choisit « Salle » puis clique sur Filtrer :

```
liste déroulante « Type » : Salle      (valeur SALLE)
  -> adresse :  /app/equipement/equipement-liste?crit_type_equipement=SALLE
  -> serveur :  /api/rechercher?classe=equipement.EquipementLib&crit_type_equipement=SALLE
  -> SQL :      select ... from EQUIPEMENT_COMMUNAL_LIB where upper(type_equipement) like upper('%SALLE%')
  -> tableau :  seulement les salles
```

Le critère doit porter sur une colonne de la classe lue (`classe: 'equipement.EquipementLib'`) : la vue reprend `TYPE_EQUIPEMENT`, donc le filtre fonctionne.

**4. Et dans le formulaire ?** `type_equipement: choix('Type', ...TYPES)` affiche la même liste ; la valeur choisie (`'SALLE'`) est enregistrée dans la colonne. Pas de `['', 'Tous']` ici : un équipement a toujours un type.

**5. Et dans le tableau ?** La colonne `type_equipement: 'Type'` affiche la valeur stockée, donc `SALLE`. Pour afficher « Salle », ajoutez une colonne calculée dans la vue (comme `ETAT_LIB` des réservations), puis affichez-la à la place :

```sql
CASE e.TYPE_EQUIPEMENT WHEN 'SALLE' THEN 'Salle' WHEN 'TERRAIN' THEN 'Terrain' ELSE 'Materiel' END AS TYPE_LIB
```

```ts
colonnes: { nom: 'Équipement', type_lib: 'Type', ... },        // + private string type_lib; dans EquipementLib.cs
```

##### Correspondance avec les critères de `PageRecherche` (JSP)

| Dans une page JSP (`affichage.PageRecherche`) | Dans `pageListe` | Filtre |
|---|---|---|
| critère simple (liste des critères, `listeCrt`) | `nom: 'Nom'` | contient (texte), égal (date, nombre) |
| critère en intervalle (`listeInt`) | `capacite: intervalle('Capacité de', 'à')` | entre les deux bornes |
| liste déroulante à valeurs fixes (`affichage.Liste` avec un tableau de valeurs) | `type_equipement: choix('Type', ['', 'Tous'], ['SALLE', 'Salle'])` | contient (`crit_`) |
| liste déroulante chargée depuis une table (`affichage.Liste` sur une classe) | `id_type_equipement: liste('Type', 'equipement.TypeEquipement', 'nom')` | **égal** sur l'identifiant (`eq_`) |

##### Valeurs dans le code ou table de référence : comment choisir

| | Valeurs écrites dans le code (`choix`) | Table de référence (`liste`) |
|---|---|---|
| exemples | types fixés par la loi ou le métier : sexe, état d'un acte, type d'équipement s'il ne change jamais | liste que l'utilisateur doit pouvoir compléter : communes, fokontany, types d'actes, catégories |
| ajouter une valeur | modifier le code (contrainte, C#, TypeScript), recompiler | une ligne de plus dans la table, depuis une page de saisie, sans toucher au code |
| stocké dans la colonne | le code (`'SALLE'`) | l'identifiant (`'TEQ000001'`) |
| libellé dans les listes | `TYPES` ou un `CASE` dans la vue | jointure dans la vue (`t.NOM AS NOM_TYPE`) |
| filtre | `choix(...)` : contient | `liste(...)` : égal |

##### Variante : les types dans une table de référence

Si les agents de la commune doivent pouvoir créer de nouveaux types, on stocke les types dans une table, sur le modèle de `COMMUNE` → `FOKONTANY`.

**Base** (dans la migration, à la place de la colonne `TYPE_EQUIPEMENT` et de sa contrainte) :

```sql
-- dans le bloc BEGIN ... END de ddl(...)
ddl('CREATE TABLE TYPE_EQUIPEMENT (
        ID  VARCHAR2(36) PRIMARY KEY,
        NOM VARCHAR2(100) NOT NULL
    )');
ddl('CREATE SEQUENCE SEQ_TYPE_EQUIPEMENT START WITH 1 INCREMENT BY 1');
-- dans EQUIPEMENT_COMMUNAL : ID_TYPE_EQUIPEMENT VARCHAR2(36) NOT NULL,
--                            CONSTRAINT FK_EQP_TYPE FOREIGN KEY (ID_TYPE_EQUIPEMENT) REFERENCES TYPE_EQUIPEMENT(ID)

-- apres le bloc :
CREATE OR REPLACE FUNCTION GETSEQ_TYPE_EQUIPEMENT RETURN NUMBER IS RETOUR NUMBER;
BEGIN SELECT SEQ_TYPE_EQUIPEMENT.NEXTVAL INTO RETOUR FROM DUAL; RETURN RETOUR; END;
/

-- donnees de reference (elles ont leur place dans une migration)
INSERT INTO TYPE_EQUIPEMENT (ID, NOM) SELECT 'TEQ000001', 'Salle' FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM TYPE_EQUIPEMENT WHERE ID = 'TEQ000001');

-- dans la vue EQUIPEMENT_COMMUNAL_LIB : le libelle du type
--   ..., t.NOM AS NOM_TYPE ... JOIN TYPE_EQUIPEMENT t ON t.ID = e.ID_TYPE_EQUIPEMENT
```

**Classe** `Metier/equipement/TypeEquipement.cs` (comme `Fokotany.cs`) :

```csharp
public class TypeEquipement : ClassMAPTable
{
    private string id;
    private string nom;

    public TypeEquipement() { this.setNomTable("TYPE_EQUIPEMENT"); }

    public virtual string getId() { return id; }
    public virtual void setId(string id) { this.id = id; }
    public virtual string getNom() { return nom; }
    public virtual void setNom(string nom) { this.nom = nom; }

    public override void controler(Connection c) {
        if (string.IsNullOrWhiteSpace(nom)) throw new Exception("Le nom du type est obligatoire");
    }

    public override void construirePK(Connection c) {
        this.preparePk("TEQ", "getseq_type_equipement");
        this.setId(makePK(c));
    }

    public override string getTuppleID() { return id; }
    public override string getAttributIDName() { return "id"; }
    public override string getValColLibelle() { return nom; }
}
```

Dans `Equipement.cs`, `type_equipement` devient `id_type_equipement` (avec ses accesseurs `getId_type_equipement` / `setId_type_equipement`) ; dans `EquipementLib.cs`, ajoutez `nom_type`.

**Affichage** :

```ts
// liste des équipements
criteres: {
  id_type_equipement: liste('Type', 'equipement.TypeEquipement', 'nom'),   // liste lue dans la table + « Tous » en tête
},
colonnes: { nom: 'Équipement', nom_type: 'Type', ... },                     // le libellé vient de la vue

// formulaire de l'équipement
champs: {
  id_type_equipement: liste('Type', 'equipement.TypeEquipement', 'nom'),   // la valeur enregistrée est l'identifiant
},

// pages pour gérer les types (les agents ajoutent un type sans toucher au code)
export const TypeEquipementListe = pageListe({
  titre: "Types d'équipements",
  classe: 'equipement.TypeEquipement',
  colonnes: { nom: 'Type' },
  liens: { nom: 'equipement/typeequipement-saisie' },
  boutons: [bouton('Nouveau type', 'equipement/typeequipement-saisie')],
});
```

Ce qui se passe pour le filtre :

```
liste déroulante « Type » : Tous, Salle, Terrain...   (lus par /api/liste?classe=equipement.TypeEquipement&libelle=nom)
  -> l'utilisateur choisit « Salle » (valeur TEQ000001)
  -> adresse :  ?eq_id_type_equipement=TEQ000001
  -> SQL :      where id_type_equipement = 'TEQ000001'          (égal, pas « contient »)
```

Le choix vide en tête s'appelle « Tous » ; pour un autre texte : `{ ...liste('Type', 'equipement.TypeEquipement', 'nom'), libelleVide: 'Tous les types' }`. Une liste filtrée : `liste('Personne', 'personne.PersonneLib', 'nom_complet', { criteres: { null_date_deces: 1 } })`.

On peut aussi filtrer par le **texte** du libellé, sans liste déroulante : `nom_type: 'Type'` (contient, sur la colonne de la vue).

---

### 4.4 Les colonnes et les liens

```ts
colonnes: {
  nom: 'Équipement',                 // champ: 'titre de la colonne', dans l'ordre d'affichage
  type_equipement: 'Type',
  tarif_jour: 'Tarif / jour (Ar)',
  nom_fokontany: 'Fokontany',
},
liens: {
  nom: 'equipement/equipement-fiche',                                         // 1. lien vers la fiche de la ligne
  nom_fokontany: { page: 'commune/fokontany-fiche', valeur: 'id_fokontany' }, // 2. lien vers une autre fiche
},
```

- **7 colonnes au plus**, sinon le tableau déborde de l'écran. Les autres champs restent accessibles par « Réorganiser ».
- **Format automatique** selon le type du champ C# : nombres `28 000`, dates `22/12/2026`, valeurs vides en blanc.
- **Lien simple** `nom: 'equipement/equipement-fiche'` : le texte de la colonne `nom` devient cliquable et ouvre `equipement-fiche?id=<id de la ligne>`.
- **Lien vers une autre fiche** `{ page, valeur }` : `valeur` = le champ dont la valeur est passée en `?id=`. Ici, cliquer sur le nom du fokontany ouvre `fokontany-fiche?id=<id_fokontany de la ligne>`. Pour un autre nom de paramètre : `{ page: 'acte/acte-saisie', valeur: 'id', param: 'id_titulaire' }` → `?id_titulaire=...`.
- Préférez un lien sur une colonne utile (le nom) plutôt qu'une colonne « Id ».

---

### 4.5 Créer et modifier : `pageSaisie`

`pageSaisie` est l'équivalent de `PageInsert` + `apresTarif.jsp` : un formulaire qui crée ou modifie un objet par le framework (vos contrôles `controler` / `updateObject` s'exécutent).

```ts
export const EquipementSaisie = pageSaisie({
  titre: 'Nouvel équipement',                         // titre en création
  titreModif: "Modification d'un équipement",         // titre en modification (?acte=update&id=...)
  texte: 'Paragraphe sous le titre (facultatif)',
  classe: 'equipement.Equipement',                    // classe de la TABLE (pas la vue _LIB)
  nomtable: 'EQUIPEMENT_COMMUNAL',                    // table enregistrée
  champs: {                                           // champs, dans l'ordre d'affichage
    nom: 'Nom',                                                   // texte
    type_equipement: choix('Type', ['SALLE', 'Salle'], ['TERRAIN', 'Terrain']),   // choix fixes
    capacite: 'Capacité (personnes)',                             // nombre (zone de texte)
    id_fokontany: liste('Fokontany', 'fokotany.Fokotany', 'nom'), // liste déroulante chargée depuis une classe
    date_mise_service: { libelle: 'Mise en service', defaut: aujourdhui },   // date (calendrier) + valeur proposée
    observation: { libelle: 'Observation', saisie: 'zone' },      // texte sur plusieurs lignes
  },
  caches: ['etat', 'iduser'],                         // champs de la classe à ne pas afficher
  retour: 'equipement/equipement-fiche',              // après l'enregistrement : la fiche de l'objet
});
```

Les différentes façons de décrire un champ :

| Écriture | Résultat |
|---|---|
| `nom: 'Nom'` | libellé ; la zone dépend du type du champ C# : `Date` → calendrier, sinon zone de texte |
| `choix('Type', ['SALLE', 'Salle'], ...)` | liste déroulante à choix fixes (valeur enregistrée, texte affiché) ; pas de `['', 'Tous']` ici |
| `liste('Fokontany', 'fokotany.Fokotany', 'nom')` | liste déroulante remplie depuis la base : valeur = identifiant, texte = colonne `nom`, triée par texte |
| `liste('Acte requis', 'acte.TypeActe', 'nom', { vide: true })` | idem, avec un premier choix vide (champ facultatif) |
| `liste('Personne', 'personne.PersonneLib', 'nom_complet', { criteres: { null_date_deces: 1 } })` | idem, filtrée (filtres fixes, 4.3) |
| `{ libelle: 'Classe', options: '/api/acte/classes' }` | liste déroulante remplie par une servlet |
| `{ libelle: 'Date', defaut: aujourdhui }` | valeur proposée à la création (texte, ou fonction appelée à l'ouverture) |
| `{ libelle: 'Observation', saisie: 'zone' }` | texte sur plusieurs lignes |

Des champs qui ne sont pas ceux d'une classe (un virement entre deux caisses...) s'envoient à une méthode `[ApiMethode]` avec `pageAction` :

```ts
export const VirementSaisie = pageAction({
  titre: 'Virement entre caisses',
  champs: { id_depart: caisses(), id_arrivee: caisses(), montant: 'Montant (Ar)', date_mouvement: { libelle: 'Date', saisie: 'date', defaut: aujourdhui } },
  libelle: 'Enregistrer le virement',                                          // texte du bouton
  action: (v) => apj.executer('caisse.MouvementCaisse', 'virer', v),           // v = les valeurs saisies
  apres: { page: 'tresorerie/journal' },                                       // page ouverte ensuite
});
```

Comportements importants :

- **Tous les champs de la classe sont affichés** : ceux de `champs` d'abord, dans l'ordre, puis les autres avec leur nom de colonne. Mettez dans `caches` ceux que l'utilisateur ne doit pas saisir (calculés, état, utilisateur). La clé (`id`) n'est jamais affichée.
- **Création** : `/app/equipement/equipement-saisie`. **Préremplir** un champ : un paramètre d'adresse du même nom, par exemple `equipement-saisie?id_fokontany=FKT000019` (le bouton « Ajouter un équipement » d'une fiche de fokontany s'écrit `bouton('Ajouter', 'equipement/equipement-saisie', (f) => ({ id_fokontany: f.id }))`).
- **Modification** : la même page avec `?acte=update&id=EQP000001` (le bouton « Modifier » d'une `pageFiche` le fait) : le formulaire est rempli avec l'objet, `titreModif` s'affiche.
- **Enregistrer** : le moteur envoie tous les champs à `/api/crud` ; le framework appelle `createObject` (→ votre `controler`) ou `updateObject`. Si votre classe lève une exception, son message s'affiche dans une alerte et le formulaire reste rempli.
- **Après** : `retour: 'module/x-fiche'` ouvre la fiche avec le nouvel identifiant ; ou `apres: 'module/x-liste'` ouvre une page sans identifiant.
- **Réinitialiser** remet les valeurs du début.
- Les dates sont envoyées au format `JJ/MM/AAAA` (celui du framework).

---

### 4.6 Afficher un objet : `pageFiche`

`pageFiche` est l'équivalent de `PageConsulte` : les détails d'un objet (`?id=`), ses boutons, et des listes liées.

```ts
export const EquipementFiche = pageFiche({
  titre: "Fiche d'un équipement",
  classe: 'equipement.EquipementLib',              // classe lue (la vue, pour avoir les libellés)
  retour: 'equipement/equipement-liste',           // flèche à côté du titre, et page ouverte après Supprimer
  libelles: { nom: 'Nom', tarif_jour: 'Tarif par jour (Ar)', nom_fokontany: 'Fokontany' },
  masques: ['id_fokontany'],                       // champs à ne pas afficher
  liens: { nom_fokontany: { page: 'commune/fokontany-fiche', valeur: 'id_fokontany' } },
  voir: [bouton('Voir le fokontany', 'commune/fokontany-fiche', (e) => ({ id: e.id_fokontany }))],
  message: (e) => e.nb_reservation === 0 && attention('Jamais réservé.'),
  resume: async (equipement, apj) => info('Recette : **45 000 Ar**'),
  modifier: 'equipement/equipement-saisie',        // bouton Modifier -> ?acte=update&id=...
  supprimer: { classe: 'equipement.Equipement', question: 'Supprimer cet équipement ?' },
  boutons: [bouton('Nouvelle réservation', 'equipement/reservation-saisie', (e) => ({ id_equipement: e.id }))],
  listes: [ { titre: 'Réservations', classe: 'equipement.ReservationLib', filtres: (e) => ({ eq_id_equipement: e.id }), ... } ],
});
```

| Propriété | Rôle |
|---|---|
| `libelles` | texte affiché devant chaque champ ; un champ sans libellé s'affiche avec son nom (`tarif_jour`) : donnez un libellé ou masquez-le |
| `masques` | champs cachés (identifiants techniques, champs internes) ; la clé `id` est toujours cachée |
| `liens` | rend un champ cliquable (même écriture que dans une liste, 4.4) |
| `voir` | liens sous les détails (« Voir le fokontany · Voir sur la carte ») |
| `message` | message encadré en tête de la fiche : `info(...)` bleu, `attention(...)` orange, `succes(...)` vert, `danger(...)` rouge ; `**texte**` = en gras ; `condition && attention(...)` = seulement si c'est vrai ; plusieurs messages : un tableau `[ ..., ... ]` |
| `resume` | message sous les détails, calculé à l'ouverture (souvent par une méthode `[ApiMethode]` : `await apj.appeler(...)`) |
| `modifier` | page de saisie : bouton **Modifier** |
| `supprimer` | bouton **Supprimer** (rouge, à gauche) : confirmation, puis `controlerDelete` de la classe ; `classe` = la classe de la **table** |
| `boutons` | autres boutons du pied, de gauche à droite |
| `listes` | tableaux liés sous la fiche : `titre`, `classe`, `filtres` (fonction de l'objet affiché), `ordre`, `colonnes`, `liens`, `boutons`, `vide` (texte s'il n'y a rien) |

---

### 4.7 Les boutons

Un bouton ouvre une page, ou lance une action.

```ts
bouton('Nouvel équipement', 'equipement/equipement-saisie')                          // page, sans paramètre
bouton('Créer un acte de naissance', 'acte/acte-saisie', { code: 'NAISSANCE' })      // paramètres fixes
bouton('Nouvelle réservation', 'equipement/reservation-saisie', (e) => ({ id_equipement: e.id }))  // calculés depuis l'objet affiché

{ ...bouton('Modifier', 'equipement/equipement-saisie', (e) => ({ acte: 'update', id: e.id })), style: 'secondary' }   // style
{ ...bouton('Voir sur la carte', 'commune/logement-carte', (p) => ({ id: p.id_logement })), si: (p) => !!p.id_logement }  // condition
{ libelle: 'Payer', action: () => payer() }                                           // action au lieu d'une page
suppression('equipement.Reservation', 'Supprimer cette réservation ?', 'equipement/reservation-liste')   // bouton Supprimer
```

| Propriété | Valeurs |
|---|---|
| `style` | `'primary'` (bleu, par défaut), `'secondary'` (blanc), `'default'`, `'danger'` (rouge, à gauche dans le pied) |
| `si` | fonction qui reçoit l'objet affiché : le bouton n'apparaît que si elle renvoie vrai |
| `action` | fonction appelée au clic (au lieu d'ouvrir une page) |

Le bouton est un vrai lien : Ctrl + clic l'ouvre dans un nouvel onglet.

---

### 4.8 Écrire une page Angular

Quand une description ne suffit pas (un message avec des liens, un tableau particulier, un formulaire en plusieurs parties), on écrit un **composant Angular** : deux fichiers du même nom, un `.ts` et un `.html`.

**`reservation-fiche.ts`** : les données et les actions.

```ts
@Component({ imports: [BLOCS], templateUrl: './reservation-fiche.html', host: { class: 'content-wrapper' } })
export class ReservationFiche {
  // 1. le paramètre de l'adresse qui porte le même nom : ?id=RSV000001
  readonly id = input<string>();

  // 2. les données (si l'appel échoue : message, puis page précédente, automatiquement)
  protected readonly fiche = charger(() => apj.objet('equipement.ReservationLib', this.id()));

  // 3. ce qui ne change pas : libellés, boutons
  protected readonly libelles = { nom_equipement: 'Équipement', nom_personne: 'Personne', montant: 'Montant (Ar)' };
  protected readonly boutons = [bouton('Équipement', 'equipement/equipement-fiche', (r) => ({ id: r.id_equipement }))];
}
```

**`reservation-fiche.html`** : ce qu'on voit, de haut en bas.

```html
@if (fiche(); as f) {
  <h1 apj-titre retour="equipement/reservation-liste">Réservation {{ f.objet.id }}</h1>
  <apj-boite>
    @if (f.objet.etat === 1) {
      <div class="alert alert-warning">Non payée : <b>{{ f.objet.montant | ariary }}</b></div>
    }
    <apj-details [fiche]="f" [libelles]="libelles" />
    <apj-pied [boutons]="boutons" [objet]="f.objet" />
  </apj-boite>
}
```

La ligne `@Component` est toujours la même :

| Partie | Rôle |
|---|---|
| `imports: [BLOCS]` | permet d'écrire dans le `.html` les blocs du gabarit, les liens, les champs de saisie et les formats |
| `templateUrl: './reservation-fiche.html'` | le fichier `.html` de la page |
| `host: { class: 'content-wrapper' }` | `content-wrapper` pour une page, `box-body` pour un onglet de fiche (4.9) |

Une valeur du `.ts` qui peut changer se lit **avec des parenthèses** : `fiche()`, `this.id()`. Une valeur fixe se lit sans : `libelles`, `boutons`. `protected` = utilisée seulement par le `.html` de la page.

**Lire des données** (dans `charger(() => ...)`, ou avec `await`) :

| Fonction | Renvoie |
|---|---|
| `apj.objet('module.ClasseLib', id)` | `{ objet, champs }` : un objet (`objet.nom`...) et la description de ses champs (pour `<apj-details>`) |
| `apj.tout('module.ClasseLib', { eq_x: ..., ordre: '...' })` | toutes les lignes filtrées : un tableau d'objets |
| `apj.rechercher('module.ClasseLib', { ..., page: 1, npp: 25 })` | une page : `{ lignes, total, sommes }` |
| `apj.liste('module.Classe', 'nom')` | options d'une liste déroulante : `[{ valeur, libelle }]` |
| `apj.appeler('module.Classe', 'methode', { ... })` | le résultat d'une méthode `[ApiMethode]` (lecture) |
| `apj.get('/api/...', { ... })` | une servlet particulière |

Plusieurs lectures, ou un calcul d'affichage (les règles métier restent en C#) :

```ts
protected readonly d = charger(async () => {
  const id = this.id();                                     // lire les paramètres avant le premier await
  const fiche = await apj.objet('equipement.EquipementLib', id);
  const reservations = await apj.tout('equipement.ReservationLib', { eq_id_equipement: id });
  return { fiche, reservations, total: somme(reservations, 'montant') };
});
```

**Écrire l'affichage** (fichier `.html`) :

| Écriture | Effet |
|---|---|
| `{{ r.nom_personne }}` | affiche une valeur |
| `{{ r.montant \| ariary }}`, `{{ r.nb_jours \| nombre }}` | formats : `45 000 Ar`, `45 000` |
| `@if (r.etat === 1) { ... } @else { ... }` | affiche selon une condition |
| `@for (l of d.reservations; track l.id) { <li>{{ l.nom_personne }}</li> } @empty { Aucune }` | répète pour chaque ligne (`track` = ce qui identifie la ligne) |
| `[objet]="r"` | donne une **valeur** (variable, calcul) à un bloc ou à un attribut |
| `retour="equipement/reservation-liste"` | donne un **texte** fixe |
| `(click)="payer()"` | lance une action du `.ts` |
| `<a routerLink="/commune/personne-fiche" [queryParams]="{ id: r.id_personne }">` | lien vers une page de l'application |

Le reste est du HTML ordinaire avec les classes CSS du gabarit APJ : reprenez celles des pages existantes (`box`, `alert alert-info`, `btn btn-primary`, `table table-striped table-bordered`...).

**Les blocs du gabarit** (déjà construits, à préférer au HTML quand ils existent) :

| Bloc | Ce qu'il affiche |
|---|---|
| `<h1 apj-titre retour="page/retour">Texte</h1>` | titre de la page avec la flèche de retour |
| `<apj-boite>` / `<apj-boite centree>` | la boîte blanche d'une fiche |
| `<apj-cadre>` | un cadre autour d'un tableau ou d'un formulaire de filtre |
| `<apj-messages [messages]="..." />` | des messages écrits avec `info(...)`, `attention(...)`... |
| `<apj-details [fiche] [libelles] [ordre] [masques] [liens] seulement />` | les champs de l'objet (`[ordre]` = champs en premier ; `seulement` = ceux-là uniquement) |
| `<table [apj-tableau]="{ colonnes, liens }" [lignes]="..." vide="Aucune ligne" condense></table>` | un tableau simple (sans filtre ni pagination) |
| `<apj-pied [boutons] [objet] />` / `<apj-boutons [boutons] [objet] />` | pied d'une fiche (Supprimer à gauche) / boutons côte à côte |
| `<apj-liste [description] [filtres] [url]="false" />` | une liste complète (filtre, tri, export) dans la page |
| `<apj-formulaire [description] [id] />` | un formulaire complet (description comme `pageSaisie`), enregistrement compris |
| `<apj-onglets [onglets] [id] />` | les onglets d'une fiche (4.9) |

**Agir** (bouton qui enregistre quelque chose) : une méthode de la classe.

```ts
protected async payer(id: string): Promise<void> {
  if (!confirm('Encaisser cette réservation ?')) return;      // confirmation
  await apj.crud('valider', 'equipement.Reservation', { id }); // le framework : validerObject
  recharger();                                                 // la page relit ses données
}
```

```html
<button type="button" class="btn btn-primary" (click)="payer(r.id)">Payer</button>
```

- Pas de `try / catch` : si votre classe C# refuse (`throw new Exception("...")`), son message s'affiche dans une alerte et la page reste en place.
- `apj.crud(acte, classe, valeurs)` : `'insert'`, `'update'`, `'delete'`, `'valider'`, `'annuler'` ; `classe` = la classe de la table.
- `apj.executer('module.Classe', 'methode', { ... })` : une méthode `[ApiMethode]` qui enregistre (tout ou rien).
- `naviguer('module/page', { id })` : ouvrir une autre page ; `recharger()` : relire les données de la page actuelle.
- Pour valider ou annuler l'objet affiché, un bouton tout prêt suffit souvent : `validation(...)`, `annulation(...)`, `suppression(...)`, `methode(...)` (4.10 et 4.11).

**Un champ de saisie** se relie à une variable avec `[(ngModel)]` (dans un `<form>`, donnez-lui aussi un `name`) :

```ts
protected readonly filtre = signal({ du: '01/01/2026', nom: '' });
```

```html
<form (ngSubmit)="chercher()">
  <input type="date" class="form-control" name="du" [(ngModel)]="filtre().du" />   <!-- date au format JJ/MM/AAAA -->
  <input type="text" class="form-control" name="nom" [(ngModel)]="filtre().nom" />
  <button type="submit" class="btn btn-primary">Chercher</button>
</form>
```

---

### 4.9 Les onglets d'une fiche

Les onglets regroupent des listes sous une fiche ; l'onglet choisi est dans l'adresse (`&tab=code`).

```ts
// onglet liste : une liste filtrée sur l'identifiant de la fiche
const Reservations = ongletListe({
  classe: 'equipement.ReservationLib',
  filtres: (id) => ({ eq_id_equipement: id }),          // id = identifiant de la fiche
  ordre: 'date_debut desc',
  criteres: { date_debut: intervalle('Du', 'au') },     // filtre dans l'onglet (facultatif)
  colonnes: { id: 'N°', nom_personne: 'Personne', date_debut: 'Du', date_fin: 'Au', etat_lib: 'État' },
  liens: { id: 'equipement/reservation-fiche' },
  vide: 'Aucune réservation',                           // texte quand la liste est vide
  aide: 'Réservations payées et non payées.',           // texte sous la liste (facultatif)
  outils: true,                                         // false = sans filtre / export / mots-clés
});
```

```ts
// onglet écrit en Angular (equipement-occupation.ts) : il reçoit l'identifiant de la fiche dans « id »
@Component({ imports: [BLOCS], templateUrl: './equipement-occupation.html', host: { class: 'box-body' } })
export class EquipementOccupation {
  readonly id = input.required<string>();
  protected readonly occupation = charger(() =>
    apj.appeler<{ reservations: number; jours: number }>('equipement.Equipement', 'occupation', { id: this.id() }),
  );
}
```

```html
<!-- equipement-occupation.html -->
@if (occupation(); as o) {
  <p>{{ o.reservations }} réservation(s) payée(s), {{ o.jours }} jour(s)</p>
}
```

```ts
// dans une pageFiche :
onglets: [onglet('reservations', 'Réservations', Reservations), onglet('occupation', 'Occupation', EquipementOccupation)],

// dans une page Angular : la même liste dans une propriété du .ts, et dans le .html
//   <apj-onglets [onglets]="onglets" [id]="equipement.id" />
```

Une liste d'onglet se filtre et se trie sans changer l'adresse ; le premier onglet s'affiche par défaut.

---

### 4.10 L'exemple complet, fichier par fichier

#### `CommuneWeb/src/app/pages/equipement/equipement.ts`

```ts
// Equipements de la commune : liste, saisie et fiche decrites (le moteur fait l'affichage).

import { ariary, aujourdhui, bouton, choix, info, intervalle, liste, pageFiche, pageListe, pageSaisie } from '../../apj';

/** Choix du type d'equipement (valeurs de la contrainte CK_EQP_TYPE). */
const TYPES: [string, string][] = [
  ['SALLE', 'Salle'],
  ['TERRAIN', 'Terrain'],
  ['MATERIEL', 'Matériel'],
];

/** equipement/equipement-liste : liste avec filtre, tri, export (vue EQUIPEMENT_COMMUNAL_LIB). */
export const EquipementListe = pageListe({
  titre: 'Équipements de la commune',
  texte: 'Salles, terrains et matériel loués à la journée.',
  classe: 'equipement.EquipementLib',
  criteres: {
    nom: 'Nom',
    type_equipement: choix('Type', ['', 'Tous'], ...TYPES),
    nom_fokontany: 'Fokontany',
    capacite: intervalle('Capacité de', 'à'),
  },
  colonnes: {
    nom: 'Équipement',
    type_equipement: 'Type',
    capacite: 'Capacité',
    tarif_jour: 'Tarif / jour (Ar)',
    nom_fokontany: 'Fokontany',
    nb_reservation: 'Réservations',
  },
  liens: { nom: 'equipement/equipement-fiche' },
  ordre: 'nom',
  boutons: [bouton('Nouvel équipement', 'equipement/equipement-saisie')],
});

/** equipement/equipement-saisie : creation, et modification avec &acte=update&id=... (classe equipement.Equipement). */
export const EquipementSaisie = pageSaisie({
  titre: 'Nouvel équipement',
  titreModif: "Modification d'un équipement",
  classe: 'equipement.Equipement',
  nomtable: 'EQUIPEMENT_COMMUNAL',
  champs: {
    nom: 'Nom',
    type_equipement: choix('Type', ...TYPES),
    capacite: 'Capacité (personnes)',
    tarif_jour: 'Tarif par jour (Ariary)',
    id_fokontany: liste('Fokontany', 'fokotany.Fokotany', 'nom'),
    date_mise_service: { libelle: 'Mise en service', defaut: aujourdhui },
    observation: { libelle: 'Observation', saisie: 'zone' },
  },
  retour: 'equipement/equipement-fiche',
});

/** equipement/equipement-fiche : fiche, occupation (methode metier), reservations. */
export const EquipementFiche = pageFiche({
  titre: "Fiche d'un équipement",
  classe: 'equipement.EquipementLib',
  retour: 'equipement/equipement-liste',
  libelles: {
    nom: 'Nom',
    type_equipement: 'Type',
    capacite: 'Capacité',
    tarif_jour: 'Tarif par jour (Ar)',
    date_mise_service: 'Mise en service',
    observation: 'Observation',
    nom_fokontany: 'Fokontany',
    nom_commune: 'Commune',
    nb_reservation: 'Réservations',
  },
  masques: ['id_fokontany'],
  liens: { nom_fokontany: { page: 'commune/fokontany-fiche', valeur: 'id_fokontany' } },
  // calcul fait par la classe metier : Equipement.occupation ([ApiMethode])
  resume: async (equipement, apj) => {
    const o = await apj.appeler<{ reservations: number; jours: number; recette: number }>('equipement.Equipement', 'occupation', {
      id: equipement.id,
    });
    return info(`${o.reservations} réservation(s) payée(s), ${o.jours} jour(s), recette : **${ariary(o.recette)}**`);
  },
  modifier: 'equipement/equipement-saisie',
  supprimer: { classe: 'equipement.Equipement', question: 'Supprimer cet équipement ?' },
  listes: [
    {
      titre: 'Réservations',
      classe: 'equipement.ReservationLib',
      filtres: (equipement) => ({ eq_id_equipement: equipement.id }),
      ordre: 'date_debut desc',
      colonnes: { id: 'N°', nom_personne: 'Personne', date_debut: 'Du', date_fin: 'Au', montant: 'Montant (Ar)', etat_lib: 'État' },
      liens: { id: 'equipement/reservation-fiche' },
      boutons: [bouton('Nouvelle réservation', 'equipement/reservation-saisie', (equipement) => ({ id_equipement: equipement.id }))],
      vide: 'Aucune réservation',
    },
  ],
});
```

À la lecture :

- `TYPES` est déclaré une fois et sert au filtre de la liste (`choix('Type', ['', 'Tous'], ...TYPES)`) et au formulaire (`choix('Type', ...TYPES)`) : `...TYPES` recopie les paires dans l'appel.
- `EquipementListe` lit la **vue** (`EquipementLib`) pour afficher le nom du fokontany et le nombre de réservations ; le filtre propose nom, type, fokontany et un intervalle de capacité.
- `EquipementSaisie` écrit dans la **table** (`Equipement`) ; le fokontany vient d'une liste déroulante chargée depuis `fokotany.Fokotany` (libellé `nom`).
- `EquipementFiche` : le `resume` appelle la méthode métier `Equipement.occupation` ; la liste « Réservations » a un bouton qui ouvre la saisie avec l'équipement prérempli (`id_equipement`).

#### `CommuneWeb/src/app/pages/equipement/reservation.ts`

```ts
// Reservations d'un equipement : liste et saisie decrites. Fiche : reservation-fiche.ts.

import { aujourdhui, bouton, choix, intervalle, liste, pageListe, pageSaisie } from '../../apj';

/** equipement/reservation-liste : toutes les reservations, total des montants (vue RESERVATION_EQUIPEMENT_LIB). */
export const ReservationListe = pageListe({
  titre: 'Réservations des équipements',
  classe: 'equipement.ReservationLib',
  criteres: {
    date_debut: intervalle('Début du', 'au'),
    nom_equipement: 'Équipement',
    nom_personne: 'Personne',
    etat_lib: choix('État', ['', 'Tous'], ['Non payee', 'Non payée'], ['Payee', 'Payée'], ['Annulee', 'Annulée']),
  },
  colonnes: {
    id: 'N°',
    nom_equipement: 'Équipement',
    nom_personne: 'Personne',
    date_debut: 'Du',
    date_fin: 'Au',
    montant: 'Montant (Ar)',
    etat_lib: 'État',
  },
  liens: { id: 'equipement/reservation-fiche' },
  ordre: 'date_debut desc',
  somme: ['montant'],
  boutons: [bouton('Nouvelle réservation', 'equipement/reservation-saisie')],
});

/** equipement/reservation-saisie : creation (?id_equipement= preremplit l'equipement) ; montant calcule par la classe metier. */
export const ReservationSaisie = pageSaisie({
  titre: 'Nouvelle réservation',
  titreModif: "Modification d'une réservation",
  texte: 'Le montant est calculé : nombre de jours × tarif de l’équipement.',
  classe: 'equipement.Reservation',
  nomtable: 'RESERVATION_EQUIPEMENT',
  champs: {
    id_equipement: liste('Équipement', 'equipement.Equipement', 'nom'),
    id_personne: liste('Personne', 'personne.PersonneLib', 'nom_complet', { criteres: { null_date_deces: 1 } }),
    date_debut: { libelle: 'Du', defaut: aujourdhui },
    date_fin: { libelle: 'Au', defaut: aujourdhui },
    motif: 'Motif',
  },
  caches: ['montant', 'etat', 'iduser'],
  retour: 'equipement/reservation-fiche',
});
```

#### `CommuneWeb/src/app/pages/equipement/reservation-fiche.ts`

```ts
// equipement/reservation-fiche : message selon l'etat, boutons Payer / Annuler / Supprimer.

import { Component, input } from '@angular/core';
import { BLOCS, Bouton, annulation, apj, bouton, charger, suppression, validation } from '../../apj';

@Component({ imports: [BLOCS], templateUrl: './reservation-fiche.html', host: { class: 'content-wrapper' } })
export class ReservationFiche {
  readonly id = input<string>();
  protected readonly fiche = charger(() => apj.objet('equipement.ReservationLib', this.id()));

  /** champs affiches, dans l'ordre */
  protected readonly libelles = {
    nom_equipement: 'Équipement',
    nom_personne: 'Personne',
    date_debut: 'Du',
    date_fin: 'Au',
    nb_jours: 'Nombre de jours',
    montant: 'Montant (Ar)',
    motif: 'Motif',
    etat_lib: 'État',
  };
  protected readonly ordre = Object.keys(this.libelles);

  // Payer = validerObject du framework (etat 11) ; Annuler = annulerObject (etat 0) : regles dans la classe Reservation.
  // Derniere valeur : condition d'affichage du bouton (reservation non payee).
  protected readonly boutons: Bouton[] = [
    { ...bouton('Équipement', 'equipement/equipement-fiche', (r) => ({ id: r.id_equipement })), style: 'secondary' },
    { ...bouton('Personne', 'commune/personne-fiche', (r) => ({ id: r.id_personne })), style: 'secondary' },
    annulation('Annuler', 'equipement.Reservation', 'Annuler cette réservation ?', (r) => r.etat === 1),
    validation('Payer (encaisser)', 'equipement.Reservation', 'Encaisser cette réservation ?', (r) => r.etat === 1),
    { ...suppression('equipement.Reservation', 'Supprimer cette réservation ?', 'equipement/reservation-liste'), si: (r) => r.etat === 1 },
  ];
}
```

#### `CommuneWeb/src/app/pages/equipement/reservation-fiche.html`

```html
@if (fiche(); as f) {
  @let r = f.objet;
  <h1 apj-titre retour="equipement/reservation-liste">Réservation {{ r.id }}</h1>
  <apj-boite>
    @if (r.etat === 1) {
      <div class="alert alert-warning">
        Réservation non payée : <b>{{ r.montant | ariary }}</b> à encaisser.
      </div>
    } @else {
      <div class="alert alert-info">
        Réservation : <b>{{ r.etat_lib }}</b>
      </div>
    }
    <apj-details [fiche]="f" [libelles]="libelles" [ordre]="ordre" seulement />
    <apj-pied [boutons]="boutons" [objet]="r" />
  </apj-boite>
}
```

À la lecture :

- `ReservationListe` : filtre par intervalle de dates, par équipement, par personne, et par état avec `choix` ; `somme: ['montant']` affiche le total des montants filtrés.
- `ReservationSaisie` : `montant`, `etat` et `iduser` sont dans `caches` : le montant est calculé par la classe C# (`controlerReservation`), pas saisi.
- `ReservationFiche` est un **composant Angular** : le message et les boutons changent selon l'état (`r.etat === 1`) ; Payer et Annuler sont les boutons tout prêts `validation(...)` et `annulation(...)`, et les refus (« Une réservation payée ne peut pas être annulée ») viennent de la classe C#.

---

### 4.11 Un document avec des lignes : `pageSaisieLignes`

Une facture ou un bon de commande, c'est **un en-tête et des lignes** : deux tables (la mère et ses filles), enregistrées ensemble. C'est `PageInsertMultiple` + `apresMultiple.jsp` d'APJ. Exemple réel du projet : la demande d'achat (`Metier/achat/`, `pages/achat/demande.ts`).

**La base** : la table fille a une colonne vers sa mère (`ACHAT_DEMANDE_LIGNE.ID_DEMANDE`).

**Le C#** : la mère hérite de `ClassMere`, la ligne de `ClassFille`. La mère dit quelle est sa classe fille et quelle colonne les relie :

```csharp
public class Demande : Document {          // Document : ClassMere (Metier/commerce/Document.cs)
    public override string getNomClasseFille() { return "achat.DemandeLigne"; }
    public override string getLiaisonFille() { return "id_demande"; }
}
public class DemandeLigne : LigneDocument {   // LigneDocument : ClassFille
    public override string getNomClasseMere() { return "achat.Demande"; }
    public override string getLiaisonMere() { return "id_demande"; }
}
```

**L'affichage** : `champs` décrit l'en-tête comme dans `pageSaisie`, `lignes` décrit les colonnes du tableau.

```ts
export const DemandeSaisie = pageSaisieLignes({
  titre: "Nouvelle demande d'achat",
  titreModif: "Modification d'une demande d'achat",
  classe: 'achat.Demande',                       // la mère
  champs: {                                      // l'en-tête ; un champ non décrit est caché
    id_commune: liste('Commune', 'commune.Commune', 'nom'),
    objet: 'Objet de la demande',
    date_demande: { libelle: 'Date de la demande', defaut: aujourdhui },
  },
  lignes: {
    titre: 'Articles demandés',
    classe: 'achat.DemandeLigne',                // la fille
    liaison: 'id_demande',                       // sa colonne vers la mère
    champs: {                                    // les colonnes saisies
      id_article: {
        ...liste('Article', 'article.ArticleLib', 'nom_complet'),
        recopier: { designation: 'libelle', prix_unitaire: 'prix_achat' },   // l'article choisi remplit ces colonnes
      },
      designation: 'Désignation',
      quantite: { libelle: 'Quantité', defaut: '1' },
      prix_unitaire: 'Prix estimé (Ar)',
    },
    calculs: { montant: ['Estimation', (ligne) => ariary(montantHt(ligne))] },            // colonne calculée en direct
    totaux: (lignes) => [['Total estimé', ariary(lignes.reduce((s, l) => s + montantHt(l), 0))]],   // sous le tableau
  },
  retour: 'achat/demande-fiche',
});
```

| Propriété de `lignes` | Rôle |
|---|---|
| `champs` | colonnes : `'Libellé'`, `liste(...)`, `{ libelle, defaut, largeur }`, `{ libelle, saisie: 'affiche' }` (lecture seule) |
| `recopier` | sur une liste : `{ champ de la ligne: 'colonne de l'objet choisi' }` |
| `calculs` | `{ nom: ['Titre', (ligne, entete) => texte] }`, recalculé à chaque frappe |
| `totaux` | `(lignes, entete) => [['Libellé', 'valeur'], ...]` |
| `fixes: true` | les lignes viennent d'un autre document (réception, livraison) : on change les quantités, on n'ajoute rien |
| `requis` | champ qui fait compter la ligne (`'quantite'` : une quantité 0 est ignorée) ; le premier champ par défaut |

Comportements : une ligne vide apparaît toute seule quand on choisit un article ; les lignes vides ne sont pas envoyées ; en modification, une ligne retirée est supprimée ; tout est enregistré ou rien (une seule transaction).

**Partir d'un autre document** : `depart` donne l'en-tête et les lignes du nouveau document d'après l'adresse. Ici, le bon de commande d'une demande (`?id_demande=...`) propose ce qui reste à commander :

```ts
depart: async (p) => {
  const lignes = await apj.tout('achat.DemandeLigneLib', { eq_id_demande: p['id_demande'] });
  return {
    entete: { id_demande: p['id_demande'] },
    lignes: lignes.filter((l) => l.reste_a_commander > 0)
      .map((l) => ({ id_article: l.id_article, id_demande_ligne: l.id, quantite: l.reste_a_commander, prix_unitaire: l.prix_unitaire })),
  };
},
```

**La fiche** d'un tel document utilise trois facilités de `pageFiche` : `champs` (seulement ces champs, dans l'ordre), `message` (calculé d'après l'état) et `onglets` ; et les boutons d'état :

```ts
modifiable: (d) => d.etat === 1,        // Modifier et Supprimer seulement tant que ce n'est pas validé
boutons: [
  annulation('Refuser', 'achat.Demande', 'Refuser cette demande ?', (d) => d.etat === 1),        // ClassEtat.annuler
  validation('Approuver', 'achat.Demande', 'Approuver cette demande ?', (d) => d.etat === 1),    // ClassEtat.validerObject
  methode('Vente comptant', 'vente.Facture', 'vendreComptant', 'Encaisser ?', (f) => f.etat === 1),   // une [ApiMethode]
],
```

---

## 5. Déclarer les pages et le menu

### Les pages : `CommuneWeb/src/app/routes.ts`

Ajoutez les imports en haut, puis les lignes `page(chemin, titre de l'onglet du navigateur, contenu)` à la fin de la liste `PAGES`. `contenu` = une page décrite ou un composant Angular :

```ts
import { EquipementFiche, EquipementListe, EquipementSaisie } from './pages/equipement/equipement';
import { ReservationListe, ReservationSaisie } from './pages/equipement/reservation';
import { ReservationFiche } from './pages/equipement/reservation-fiche';

  // equipements de la commune
  page('equipement/equipement-liste', 'Équipements', EquipementListe),
  page('equipement/equipement-saisie', 'Équipement', EquipementSaisie),
  page('equipement/equipement-fiche', 'Équipement', EquipementFiche),
  page('equipement/reservation-liste', 'Réservations', ReservationListe),
  page('equipement/reservation-saisie', 'Réservation', ReservationSaisie),
  page('equipement/reservation-fiche', 'Réservation', ReservationFiche),
```

L'adresse d'une page est `/app/<chemin>` : `http://localhost:5080/app/equipement/equipement-liste`.

### Le menu : dans la migration (déjà fait à l'étape 1)

- **Dans le menu** : les pages qui s'ouvrent sans paramètre (listes, saisie autonome) → `equipement-liste`, `reservation-liste`.
- **Pas dans le menu** : les pages qui ont besoin d'un `id` ou d'un contexte (fiches, saisies ouvertes par un bouton « Nouveau » ou « Modifier ») → elles sont atteintes par les liens et les boutons.
- `HREF` = `module.jsp?but=<chemin>.jsp` (ancien format JSP, converti automatiquement) ; un nouveau menu de premier niveau a besoin d'une ligne `USERMENU` (droits, `REFUSER = '*'` = tout le monde) ; un sous-menu hérite des droits de son parent.
- Le menu est en cache : **relancez l'application** après la migration.

---

## 6. Compiler et tester

```bash
# tout en un (front + back + démarrage sur http://localhost:5080/app/)
run.bat

# ou séparément
cd CommuneWeb && npm run build          # Angular (ng build) : vérifie les .ts et les .html, puis compile l'affichage
dotnet build CommuneApp/CommuneApp.csproj
```

Si `npm run build` affiche une erreur `TS...` ou `NG...`, elle indique le fichier (`.ts` ou `.html`) et la ligne : nom mal écrit, import oublié, balise non fermée...

À tester dans l'application :

1. menu **Équipements** → **Liste des équipements** → **Nouvel équipement** : enregistrer → la fiche s'ouvre ;
2. sur la fiche : **Modifier** ; **Nouvelle réservation** (l'équipement est prérempli) ;
3. réserver deux fois les mêmes dates → message « L'équipement est déjà réservé du ... au ... » ;
4. fiche de la réservation : **Payer (encaisser)** → état « Payée », le résumé de l'équipement compte la recette ;
5. **Supprimer** un équipement qui a des réservations → message de `controlerDelete` ;
6. **Réservations** : filtre par dates, total des montants (récapitulation), export.

---

## 7. Erreurs fréquentes

| Symptôme | Cause | Solution |
|---|---|---|
| un champ reste vide dans la liste ou la fiche | nom du champ C# différent de la colonne, ou accesseur mal nommé | `ID_FOKONTANY` → `id_fokontany` → `getId_fokontany()` |
| `ORA-00942 table or view does not exist` | migration non exécutée, ou `setNomTable` mal écrit | exécuter la migration ; vérifier le nom de la table / vue |
| `Classe non autorisee` | classe dans `user` ou `societe`, ou nom de classe mal écrit | `'namespace.Classe'` exact (`'equipement.EquipementLib'`) |
| `Methode non disponible` | méthode sans `[ApiMethode]`, pas `public static`, ou mauvaise signature | `public static object nom(Parametres p, string u, Connection c)` |
| erreur `CS0114` / `CS0108` à la compilation | méthode du framework redéfinie sans `override` | `public override void controler(Connection c)` |
| `etat` / `iduser` déclarés deux fois | ils viennent de `ClassEtat` | les supprimer de votre classe |
| `NG8001: 'apj-...' is not a known element` | `imports: [BLOCS]` oublié dans `@Component`, ou bloc mal écrit | ajouter `BLOCS` ; vérifier le nom du bloc (4.8) |
| une valeur ne s'affiche pas, ou le code d'une fonction s'affiche | parenthèses oubliées sur une valeur qui change | `{{ total() }}`, `@if (fiche(); as f)` |
| la page n'apparaît pas dans le menu | ligne `page(...)` absente de `routes.ts`, migration de menu non lancée, ou application pas relancée | vérifier les trois |
| `ORA-00933` dans une liste déroulante | `order by` mis dans les critères de `liste(...)` | ne pas trier : la liste est triée par libellé |
| une latitude, une capacité vide devient 0 | `int` / `double` valent 0 quand la colonne est vide | normal avec le framework |

---

## 8. Récapitulatif : ajouter un module en 6 étapes

1. **Migration** `Migrations/migrationJJMMAAAANNN.sql` : table(s), séquence, fonction `GETSEQ_`, vue `_LIB`, menu → exécuter deux fois.
2. **Classes** `CommuneApp/Metier/<module>/` : `X : ClassMAPTable` (ou `ClassEtat`), `XLib : X` ; contrôles dans `controler`, `updateObject`, `controlerDelete`.
3. **Calculs spéciaux** : méthode `[ApiMethode]` dans la classe (rien dans `Web/Api`).
4. **Pages** `CommuneWeb/src/app/pages/<module>/` : `pageListe`, `pageSaisie`, `pageFiche`, ou un composant Angular (`.ts` + `.html`).
5. **Routes** : lignes `page(...)` dans `CommuneWeb/src/app/routes.ts`.
6. **Compiler et tester** : `run.bat`.

Pour aller plus loin : `CommuneWeb/README.md` (moteur d'affichage) et les modules existants, qui suivent exactement ce modèle (`Metier/fokotany/Fokotany.cs` + `pages/commune/commune.ts` pour un module simple ; `Metier/acte/` + `pages/acte/` pour un module complet ; `Metier/achat/` + `pages/achat/` pour des documents à lignes).

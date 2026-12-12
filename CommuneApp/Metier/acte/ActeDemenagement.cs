using System;
using System.Collections.Generic;
using JavaCompat;
using bean;
using Personne = personne.Personne;
using LogementLib = logement.LogementLib;
using Mouvement = mouvement.Mouvement;

namespace acte
{
    // Detail d'un demenagement (table ACTE_DEMENAGEMENT), delivre par la commune de depart.
    //   DEMENAGEMENT_INTERNE : vers un autre logement de la meme commune (entre fokontany)
    //   DEMENAGEMENT_EXTERNE : vers une autre commune, enregistree (id_logement_arrivee) ou non (commune_destination)
    // Validation : le titulaire et les participants ACCOMPAGNANT (meme logement de depart) changent de logement,
    // un mouvement pour chacun.
    public class ActeDemenagement : ActeDetail
    {
        private string id_logement_depart;
        private string id_logement_arrivee;
        private string commune_destination;
        private string adresse_destination;
        private Date date_demenagement;

        public ActeDemenagement() {
            this.setNomTable("ACTE_DEMENAGEMENT");
        }

        public virtual string getId_logement_depart() { return id_logement_depart; }
        public virtual void setId_logement_depart(string id_logement_depart) { this.id_logement_depart = id_logement_depart; }

        public virtual string getId_logement_arrivee() { return id_logement_arrivee; }
        public virtual void setId_logement_arrivee(string id_logement_arrivee) { this.id_logement_arrivee = id_logement_arrivee; }

        public virtual string getCommune_destination() { return commune_destination; }
        public virtual void setCommune_destination(string commune_destination) { this.commune_destination = commune_destination; }

        public virtual string getAdresse_destination() { return adresse_destination; }
        public virtual void setAdresse_destination(string adresse_destination) { this.adresse_destination = adresse_destination; }

        public virtual Date getDate_demenagement() { return date_demenagement; }
        public virtual void setDate_demenagement(Date date_demenagement) { this.date_demenagement = date_demenagement; }

        public const string INTERNE = "DEMENAGEMENT_INTERNE";
        public const string EXTERNE = "DEMENAGEMENT_EXTERNE";

        public static bool estDemenagement(string codeType) { return INTERNE.Equals(codeType) || EXTERNE.Equals(codeType); }

        private static bool estInterne(ActeCivil acte, Connection c) {
            return INTERNE.Equals(acte.getTypeActe(c).getCode());
        }

        // detection automatique : logement d'arrivee dans la meme commune que le depart = interne (entre fokontany),
        // dans une autre commune ou hors registre (commune de destination saisie) = externe
        public override string codeTypeAdapte(ActeCivil acte, Connection c) {
            string depart = vide(id_logement_depart) && !vide(acte.getId_titulaire()) ? Personne.charger(acte.getId_titulaire(), c).getId_logement() : id_logement_depart;
            if (vide(depart)) return null;   // pas de logement : refuse par controlerDetail
            if (vide(id_logement_arrivee)) return EXTERNE;
            string communeDepart = LogementLib.charger(depart, c).getId_commune();
            return communeDepart.Equals(LogementLib.charger(id_logement_arrivee, c).getId_commune()) ? INTERNE : EXTERNE;
        }

        public override void preparer(ActeCivil acte, Connection c) {
            if (vide(id_logement_depart)) id_logement_depart = Personne.charger(acte.getId_titulaire(), c).getId_logement();
            if (date_demenagement == null) date_demenagement = acte.getDate_acte();
            if (vide(id_logement_arrivee)) id_logement_arrivee = null;
        }

        // l'acte est delivre par la commune de depart
        public override string communeDelivrance(ActeCivil acte, Connection c) {
            return vide(id_logement_depart) ? null : LogementLib.charger(id_logement_depart, c).getId_commune();
        }

        public override void controlerDetail(ActeCivil acte, Connection c) {
            Personne p = Personne.charger(acte.getId_titulaire(), c);
            if (vide(p.getId_logement())) throw new Exception(p.getNom() + " n a pas de logement enregistre : rien a quitter");
            if (!p.getId_logement().Equals(id_logement_depart)) throw new Exception("Le logement de depart doit etre le logement actuel de " + p.getNom());
            if (date_demenagement == null) throw new Exception("La date du demenagement est obligatoire");
            LogementLib depart = LogementLib.charger(id_logement_depart, c);
            if (!depart.getId_commune().Equals(acte.getId_commune())) throw new Exception("Un demenagement est delivre par la commune de depart (" + depart.getNom_commune() + ")");
            LogementLib arrivee = vide(id_logement_arrivee) ? null : LogementLib.charger(id_logement_arrivee, c);
            if (arrivee != null && arrivee.getId().Equals(depart.getId())) throw new Exception("Le logement d arrivee est le logement de depart");
            if (estInterne(acte, c)) {
                if (arrivee == null) throw new Exception("Demenagement interne : le logement d arrivee est obligatoire");
                if (!arrivee.getId_commune().Equals(depart.getId_commune())) {
                    throw new Exception("Le logement d arrivee est a " + arrivee.getNom_commune() + " : faites un demenagement externe");
                }
            } else {
                if (arrivee != null && arrivee.getId_commune().Equals(depart.getId_commune())) {
                    throw new Exception("Le logement d arrivee est dans la meme commune : faites un demenagement interne");
                }
                if (arrivee == null && vide(commune_destination)) {
                    throw new Exception("Choisissez le logement d arrivee, ou pour un depart hors registre saisissez la commune de destination");
                }
            }
            foreach (Personne a in accompagnants(acte, c)) {
                if (!id_logement_depart.Equals(a.getId_logement())) throw new Exception("L accompagnant " + a.getNom() + " n habite pas le logement de depart");
            }
        }

        private static List<Personne> accompagnants(ActeCivil acte, Connection c) {
            List<Personne> liste = new List<Personne>();
            if (vide(acte.getId())) return liste;
            foreach (ActePersonne ap in ActePersonne.duRole(acte.getId(), "ACCOMPAGNANT", c)) {
                if (!ap.getId_personne().Equals(acte.getId_titulaire())) liste.Add(Personne.charger(ap.getId_personne(), c));
            }
            return liste;
        }

        public override void appliquer(ActeCivil acte, string u, Connection c) {
            string code = acte.getTypeActe(c).getCode();
            string description = vide(id_logement_arrivee)
                    ? "Depart vers " + commune_destination + (vide(adresse_destination) ? "" : " (" + adresse_destination + ")")
                    : "Demenagement vers " + LogementLib.charger(id_logement_arrivee, c).getLibelle_complet();
            List<Personne> personnes = accompagnants(acte, c);
            personnes.Insert(0, Personne.charger(acte.getId_titulaire(), c));
            foreach (Personne p in personnes) {
                string ancien = p.getId_logement();
                p.setId_logement(id_logement_arrivee);
                p.updateObject(u, c);
                Mouvement.enregistrer(p.getId(), code, date_demenagement, ancien, id_logement_arrivee, acte.getId(), description, u, c);
            }
        }

        // certificat de changement de residence
        public override string[] redaction(ActeCivil acte, Connection c) {
            Personne p = Personne.charger(acte.getId_titulaire(), c);
            string destination = vide(id_logement_arrivee)
                    ? "\u00e0 " + commune_destination + (vide(adresse_destination) ? "" : ", " + adresse_destination)
                    : domicile(id_logement_arrivee, c);
            System.Collections.Generic.List<string> l = new System.Collections.Generic.List<string>();
            l.Add(nous(acte, c) + ", certifions que " + identite(p.getId(), false, c) + ", " + accord(p, "domicili\u00e9", "domicili\u00e9e")
                    + " jusqu\u2019ici " + domicile(id_logement_depart, c) + ", a d\u00e9clar\u00e9 quitter ce domicile le " + dateCourte(date_demenagement)
                    + " pour s\u2019installer " + destination + ".");
            List<Personne> acc = accompagnants(acte, c);
            if (acc.Count > 0) {
                string noms = "";
                foreach (Personne a in acc) noms += (noms.Length == 0 ? "" : ", ") + nomActe(a);
                l.Add(accord(p, "Il", "Elle") + " est " + accord(p, "accompagn\u00e9", "accompagn\u00e9e") + " de : " + noms + ".");
            }
            if (!vide(acte.getObservation())) l.Add(acte.getObservation() + ".");
            l.Add("En foi de quoi, le pr\u00e9sent certificat est d\u00e9livr\u00e9 pour servir et valoir ce que de droit.");
            return l.ToArray();
        }

        public override string logementConcerne(ActeCivil acte, Connection c) { return id_logement_depart; }

        public override string[][] getLignes(Connection c) {
            string arrivee = vide(id_logement_arrivee)
                    ? commune_destination + (vide(adresse_destination) ? "" : " - " + adresse_destination) + " (commune hors registre)"
                    : LogementLib.charger(id_logement_arrivee, c).getLibelle_complet();
            return new string[][] {
                new string[] { "Logement quitte", vide(id_logement_depart) ? "" : LogementLib.charger(id_logement_depart, c).getLibelle_complet() },
                new string[] { "Destination", arrivee },
                new string[] { "Date du demenagement", date(date_demenagement) },
            };
        }
    }
}

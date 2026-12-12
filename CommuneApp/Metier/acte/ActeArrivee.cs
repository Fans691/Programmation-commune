using System;
using JavaCompat;
using bean;
using Personne = personne.Personne;
using LogementLib = logement.LogementLib;
using Mouvement = mouvement.Mouvement;

namespace acte
{
    // Detail d'un acte d'arrivee (table ACTE_ARRIVEE) : une personne venue d'une commune HORS registre s'installe.
    // L'acte CREE la personne (identite saisie avec l'acte). Commune : celle du logement d'arrivee.
    // (Une personne deja enregistree qui change de commune : demenagement externe, pas d'arrivee.)
    // Validation : la personne entre dans le logement, mouvement ARRIVEE.
    public class ActeArrivee : ActeDetail
    {
        private string id_logement_arrivee;
        private string commune_provenance;
        private string adresse_provenance;
        private Date date_arrivee;

        public ActeArrivee() {
            this.setNomTable("ACTE_ARRIVEE");
        }

        public virtual string getId_logement_arrivee() { return id_logement_arrivee; }
        public virtual void setId_logement_arrivee(string id_logement_arrivee) { this.id_logement_arrivee = id_logement_arrivee; }

        public virtual string getCommune_provenance() { return commune_provenance; }
        public virtual void setCommune_provenance(string commune_provenance) { this.commune_provenance = commune_provenance; }

        public virtual string getAdresse_provenance() { return adresse_provenance; }
        public virtual void setAdresse_provenance(string adresse_provenance) { this.adresse_provenance = adresse_provenance; }

        public virtual Date getDate_arrivee() { return date_arrivee; }
        public virtual void setDate_arrivee(Date date_arrivee) { this.date_arrivee = date_arrivee; }

        public override string[] champsNouvellePersonne() {
            return new string[] { "nom", "prenom", "sexe", "date_naissance", "lieu_naissance", "numero_cin", "nationalite", "profession", "telephone" };
        }

        public override void preparerNouvellePersonne(Personne p, ActeCivil acte, Connection c) {
            if (vide(p.getNom())) throw new Exception("Le nom de la personne est obligatoire");
            if (vide(p.getSexe())) throw new Exception("Le sexe de la personne est obligatoire");
        }

        public override void preparer(ActeCivil acte, Connection c) {
            if (date_arrivee == null) date_arrivee = acte.getDate_acte();
        }

        public override string communeDelivrance(ActeCivil acte, Connection c) {
            if (vide(id_logement_arrivee)) throw new Exception("Le logement d arrivee est obligatoire");
            return LogementLib.charger(id_logement_arrivee, c).getId_commune();
        }

        public override void controlerDetail(ActeCivil acte, Connection c) {
            if (vide(id_logement_arrivee)) throw new Exception("Le logement d arrivee est obligatoire");
            if (vide(commune_provenance)) throw new Exception("La commune de provenance est obligatoire");
            if (date_arrivee == null) throw new Exception("La date d arrivee est obligatoire");
            controlerPasFutur(date_arrivee, "d arrivee");
            LogementLib.charger(id_logement_arrivee, c);
        }

        public override void appliquer(ActeCivil acte, string u, Connection c) {
            Personne p = Personne.charger(acte.getId_titulaire(), c);
            p.setId_logement(id_logement_arrivee);
            p.updateObject(u, c);
            Mouvement.enregistrer(p.getId(), "ARRIVEE", date_arrivee, null, id_logement_arrivee, acte.getId(),
                    "Arrivee depuis " + commune_provenance + (vide(adresse_provenance) ? "" : " (" + adresse_provenance + ")"), u, c);
        }

        // certificat d'installation dans la commune
        public override string[] redaction(ActeCivil acte, Connection c) {
            Personne p = Personne.charger(acte.getId_titulaire(), c);
            return new string[] {
                nous(acte, c) + ", certifions que " + identite(p.getId(), false, c) + ", venant de " + commune_provenance
                    + (vide(adresse_provenance) ? "" : " (" + adresse_provenance + ")") + ", s\u2019est " + accord(p, "install\u00e9", "install\u00e9e")
                    + " le " + dateCourte(date_arrivee) + " " + domicile(id_logement_arrivee, c) + ".",
                "En foi de quoi, le pr\u00e9sent certificat est d\u00e9livr\u00e9 pour servir et valoir ce que de droit.",
            };
        }

        public override string logementConcerne(ActeCivil acte, Connection c) { return id_logement_arrivee; }

        public override string[][] getLignes(Connection c) {
            return new string[][] {
                new string[] { "Provenance", commune_provenance + (vide(adresse_provenance) ? "" : " - " + adresse_provenance) },
                new string[] { "Logement d arrivee", vide(id_logement_arrivee) ? "" : LogementLib.charger(id_logement_arrivee, c).getLibelle_complet() },
                new string[] { "Date d arrivee", date(date_arrivee) },
            };
        }
    }
}

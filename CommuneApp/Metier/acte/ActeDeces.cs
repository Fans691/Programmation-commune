using System;
using JavaCompat;
using bean;
using Personne = personne.Personne;
using Mouvement = mouvement.Mouvement;

namespace acte
{
    // Detail d'un acte de deces (table ACTE_DECES). Titulaire = le defunt.
    // Validation : date de deces sur la personne, elle quitte son logement, mouvement DECES,
    // mention en marge de son acte de naissance et de son mariage en cours.
    public class ActeDeces : ActeDetail
    {
        private Date date_deces;
        private string heure_deces;
        private string lieu_deces;
        private string cause_deces;

        public ActeDeces() {
            this.setNomTable("ACTE_DECES");
        }

        public virtual Date getDate_deces() { return date_deces; }
        public virtual void setDate_deces(Date date_deces) { this.date_deces = date_deces; }

        public virtual string getHeure_deces() { return heure_deces; }
        public virtual void setHeure_deces(string heure_deces) { this.heure_deces = heure_deces; }

        public virtual string getLieu_deces() { return lieu_deces; }
        public virtual void setLieu_deces(string lieu_deces) { this.lieu_deces = lieu_deces; }

        public virtual string getCause_deces() { return cause_deces; }
        public virtual void setCause_deces(string cause_deces) { this.cause_deces = cause_deces; }

        public override void controlerDetail(ActeCivil acte, Connection c) {
            if (date_deces == null) throw new Exception("La date du deces est obligatoire");
            controlerPasFutur(date_deces, "du deces");
            if (date_deces.toLocalDate().isAfter(acte.getDate_acte().toLocalDate())) throw new Exception("Le deces est apres la date de l acte");
            controlerHeure(heure_deces, "du deces");
            Personne defunt = Personne.charger(acte.getId_titulaire(), c);
            if (defunt.getDate_naissance() != null && date_deces.toLocalDate().isBefore(defunt.getDate_naissance().toLocalDate())) {
                throw new Exception("La date du deces est avant la naissance de " + defunt.getNom());
            }
            if (acte.getId_demandeur() != null && acte.getId_demandeur().Equals(defunt.getId())) {
                throw new Exception("Le declarant du deces doit etre une autre personne que le defunt");
            }
            ActeCivil[] doublons = autresActes(acte, "DECES", defunt.getId(), c);
            if (doublons.Length > 0) throw new Exception(defunt.getNom() + " a deja un acte de deces (" + doublons[0].getId() + ")");
        }

        public override void appliquer(ActeCivil acte, string u, Connection c) {
            Personne defunt = Personne.charger(acte.getId_titulaire(), c);
            string logement = defunt.getId_logement();
            ActeCivil mariage = ActeMariage.mariageEnCours(defunt.getId(), c);
            defunt.setDate_deces(date_deces);
            defunt.setId_logement(null);
            defunt.updateObject(u, c);
            Mouvement.enregistrer(defunt.getId(), "DECES", date_deces, logement, null, acte.getId(),
                    "Deces" + (vide(lieu_deces) ? "" : " a " + lieu_deces), u, c);
            string texte = "Decede(e) le " + date(date_deces) + (vide(lieu_deces) ? "" : " a " + lieu_deces)
                    + ". Acte de deces n. " + acte.getNumeroRegistre();
            mentionSurNaissance(defunt.getId(), acte, texte, u, c);
            if (mariage != null) {
                MentionMarginale.ajouter(mariage.getId(), acte.getId(), acte.getDate_acte(),
                        "Mariage dissous par le deces de " + defunt.getNom() + " " + defunt.getPrenom() + " le " + date(date_deces), u, c);
            }
        }

        // « Le ..., a ..., est decede a ..., X, ne le ..., fils de ... » puis « Dresse le ..., sur la declaration de ... »
        public override string[] redaction(ActeCivil acte, Connection c) {
            Personne defunt = Personne.charger(acte.getId_titulaire(), c);
            string heure = heureEnLettres(heure_deces);
            string filiation_ = filiation(defunt.getId(), c);
            return new string[] {
                "Le " + dateEnLettres(date_deces) + (heure.Length == 0 ? "" : ", \u00e0 " + heure) + ", est " + accord(defunt, "d\u00e9c\u00e9d\u00e9", "d\u00e9c\u00e9d\u00e9e")
                    + (vide(lieu_deces) ? "" : " \u00e0 " + lieu_deces) + ", " + identite(defunt.getId(), c)
                    + (filiation_.Length == 0 ? "" : ", " + filiation_) + ".",
                clotureRegistre(acte, "sur la d\u00e9claration de " + identite(acte.getId_demandeur(), c) + ", qui", c),
            };
        }

        public override string[][] getLignes(Connection c) {
            return new string[][] {
                new string[] { "Date du deces", date(date_deces) + (vide(heure_deces) ? "" : " a " + heure_deces) },
                new string[] { "Lieu du deces", lieu_deces },
                new string[] { "Cause", cause_deces },
            };
        }
    }
}

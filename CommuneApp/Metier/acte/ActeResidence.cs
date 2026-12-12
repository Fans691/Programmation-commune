using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using Personne = personne.Personne;
using LogementLib = logement.LogementLib;
using Mouvement = mouvement.Mouvement;

namespace acte
{
    // Detail d'un certificat de residence (table ACTE_RESIDENCE) : le titulaire reside dans un logement de la commune.
    // Logement et date de debut repris de la personne et de son dernier mouvement d'arrivee. Aucun effet.
    public class ActeResidence : ActeDetail
    {
        private string id_logement;
        private Date date_debut;
        private string motif;

        public ActeResidence() {
            this.setNomTable("ACTE_RESIDENCE");
        }

        public virtual string getId_logement() { return id_logement; }
        public virtual void setId_logement(string id_logement) { this.id_logement = id_logement; }

        public virtual Date getDate_debut() { return date_debut; }
        public virtual void setDate_debut(Date date_debut) { this.date_debut = date_debut; }

        public virtual string getMotif() { return motif; }
        public virtual void setMotif(string motif) { this.motif = motif; }

        public override void preparer(ActeCivil acte, Connection c) {
            Personne p = Personne.charger(acte.getId_titulaire(), c);
            if (vide(id_logement)) id_logement = p.getId_logement();
            if (date_debut == null && !vide(id_logement)) {
                Mouvement[] arrivees = (Mouvement[]) CGenUtil.rechercher(new Mouvement(), null, null, c,
                        " and id_personne = '" + p.getId() + "' and id_logement_arrivee = '" + id_logement + "' order by date_mouvement desc");
                if (arrivees.Length > 0) date_debut = arrivees[0].getDate_mouvement();
            }
        }

        public override void controlerDetail(ActeCivil acte, Connection c) {
            Personne p = Personne.charger(acte.getId_titulaire(), c);
            if (vide(p.getId_logement())) throw new Exception(p.getNom() + " ne reside dans aucun logement enregistre");
            if (!p.getId_logement().Equals(id_logement)) throw new Exception("Le logement doit etre le logement actuel de " + p.getNom());
            LogementLib l = LogementLib.charger(id_logement, c);
            if (!l.getId_commune().Equals(acte.getId_commune())) {
                throw new Exception(p.getNom() + " reside a " + l.getNom_commune() + " : le certificat doit etre delivre par cette commune");
            }
            controlerPasFutur(date_debut, "de debut de residence");
        }

        // certificat : « Nous, ..., certifions que X ... reside a ... depuis le ... »
        public override string[] redaction(ActeCivil acte, Connection c) {
            Personne p = Personne.charger(acte.getId_titulaire(), c);
            return new string[] {
                nous(acte, c) + ", certifions que " + identite(p.getId(), false, c) + ", r\u00e9side " + domicile(id_logement, c)
                    + (date_debut == null ? "" : " depuis le " + dateCourte(date_debut)) + ".",
                "En foi de quoi, le pr\u00e9sent certificat est d\u00e9livr\u00e9 \u00e0 " + accord(p, "l\u2019int\u00e9ress\u00e9", "l\u2019int\u00e9ress\u00e9e")
                    + (vide(motif) ? "" : " pour " + motif) + ", pour servir et valoir ce que de droit.",
            };
        }

        public override string logementConcerne(ActeCivil acte, Connection c) { return id_logement; }

        public override string[][] getLignes(Connection c) {
            LogementLib l = vide(id_logement) ? null : LogementLib.charger(id_logement, c);
            return new string[][] {
                new string[] { "Domicile", l == null ? "" : l.getLibelle_complet() },
                new string[] { "Reside depuis le", date(date_debut) },
                new string[] { "Motif de la demande", motif },
            };
        }
    }
}

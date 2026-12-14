using JavaCompat;
using bean;

namespace mouvement
{
    // Mouvement d'une personne (table MOUVEMENT) : historique des evenements, cree par la validation des actes.
    //   type_mouvement : NAISSANCE, DECES, MARIAGE, DIVORCE, DEMENAGEMENT_INTERNE, DEMENAGEMENT_EXTERNE (liste ouverte)
    //   id_logement_depart / id_logement_arrivee : changement de residence (vides si sans objet)
    public class Mouvement : ClassMAPTable
    {
        private string id;
        private string id_personne;
        private string type_mouvement;
        private Date date_mouvement;
        private string id_logement_depart;
        private string id_logement_arrivee;
        private string id_acte;
        private string description;
        private string iduser;

        public Mouvement() {
            this.setNomTable("MOUVEMENT");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }

        public virtual string getId_personne() { return id_personne; }
        public virtual void setId_personne(string id_personne) { this.id_personne = id_personne; }

        public virtual string getType_mouvement() { return type_mouvement; }
        public virtual void setType_mouvement(string type_mouvement) { this.type_mouvement = type_mouvement; }

        public virtual Date getDate_mouvement() { return date_mouvement; }
        public virtual void setDate_mouvement(Date date_mouvement) { this.date_mouvement = date_mouvement; }

        public virtual string getId_logement_depart() { return id_logement_depart; }
        public virtual void setId_logement_depart(string id_logement_depart) { this.id_logement_depart = id_logement_depart; }

        public virtual string getId_logement_arrivee() { return id_logement_arrivee; }
        public virtual void setId_logement_arrivee(string id_logement_arrivee) { this.id_logement_arrivee = id_logement_arrivee; }

        public virtual string getId_acte() { return id_acte; }
        public virtual void setId_acte(string id_acte) { this.id_acte = id_acte; }

        public virtual string getDescription() { return description; }
        public virtual void setDescription(string description) { this.description = description; }

        public virtual string getIduser() { return iduser; }
        public virtual void setIduser(string iduser) { this.iduser = iduser; }

        public static Mouvement enregistrer(string idPersonne, string type, Date date, string depart, string arrivee,
                                            string idActe, string description, string u, Connection c) {
            Mouvement m = new Mouvement();
            m.setId_personne(idPersonne);
            m.setType_mouvement(type);
            m.setDate_mouvement(date ?? utilitaire.Utilitaire.dateDuJourSql());
            m.setId_logement_depart(depart == null || depart.isEmpty() ? null : depart);
            m.setId_logement_arrivee(arrivee == null || arrivee.isEmpty() ? null : arrivee);
            m.setId_acte(idActe);
            m.setDescription(description);
            m.setIduser(u);
            m.createObject(u, c);
            // changement de logement : periodes d'habitation (date de debut / fin) recalculees
            if (m.getId_logement_depart() != null || m.getId_logement_arrivee() != null) {
                personne.Habitation.reconstruire(idPersonne, u, c);
            }
            return m;
        }

        public override void construirePK(Connection c) {
            this.preparePk("MVT", "getseq_mouvement");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }
    }
}

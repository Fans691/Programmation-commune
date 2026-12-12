using JavaCompat;

namespace logement
{
    // Consultation d'un logement (vue LOGEMENT_LIB) : fokontany, commune, nombre d'habitants
    public class LogementLib : Logement
    {
        private string nom_fokontany;
        private string id_commune;
        private string nom_commune;
        private int nb_personne;
        private string libelle_complet;   // "adresse - fokontany (commune)" pour les listes deroulantes

        public virtual string getLibelle_complet() { return libelle_complet; }
        public virtual void setLibelle_complet(string libelle_complet) { this.libelle_complet = libelle_complet; }

        // logement (avec fokontany et commune) existant, sinon erreur
        public static LogementLib charger(string id, Connection c) {
            if (id == null || id.isEmpty()) throw new System.Exception("Logement non renseigne");
            LogementLib[] l = (LogementLib[]) bean.CGenUtil.rechercher(new LogementLib(), null, null, c, " and id = '" + id.Replace("'", "''") + "'");
            if (l.Length == 0) throw new System.Exception("Logement introuvable : " + id);
            return l[0];
        }

        public LogementLib() {
            this.setNomTable("LOGEMENT_LIB");
        }

        public virtual string getNom_fokontany() { return nom_fokontany; }
        public virtual void setNom_fokontany(string nom_fokontany) { this.nom_fokontany = nom_fokontany; }

        public virtual string getId_commune() { return id_commune; }
        public virtual void setId_commune(string id_commune) { this.id_commune = id_commune; }

        public virtual string getNom_commune() { return nom_commune; }
        public virtual void setNom_commune(string nom_commune) { this.nom_commune = nom_commune; }

        public virtual int getNb_personne() { return nb_personne; }
        public virtual void setNb_personne(int nb_personne) { this.nb_personne = nb_personne; }
    }
}

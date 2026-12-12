namespace mouvement
{
    // Consultation d'un mouvement (vue MOUVEMENT_LIB) : personne, logements et communes de depart / d'arrivee
    public class MouvementLib : Mouvement
    {
        private string nom_personne;
        private string adresse_depart;
        private string id_commune_depart;
        private string nom_commune_depart;
        private string adresse_arrivee;
        private string id_commune_arrivee;
        private string nom_commune_arrivee;

        public MouvementLib() {
            this.setNomTable("MOUVEMENT_LIB");
        }

        public virtual string getNom_personne() { return nom_personne; }
        public virtual void setNom_personne(string nom_personne) { this.nom_personne = nom_personne; }

        public virtual string getAdresse_depart() { return adresse_depart; }
        public virtual void setAdresse_depart(string adresse_depart) { this.adresse_depart = adresse_depart; }

        public virtual string getId_commune_depart() { return id_commune_depart; }
        public virtual void setId_commune_depart(string id_commune_depart) { this.id_commune_depart = id_commune_depart; }

        public virtual string getNom_commune_depart() { return nom_commune_depart; }
        public virtual void setNom_commune_depart(string nom_commune_depart) { this.nom_commune_depart = nom_commune_depart; }

        public virtual string getAdresse_arrivee() { return adresse_arrivee; }
        public virtual void setAdresse_arrivee(string adresse_arrivee) { this.adresse_arrivee = adresse_arrivee; }

        public virtual string getId_commune_arrivee() { return id_commune_arrivee; }
        public virtual void setId_commune_arrivee(string id_commune_arrivee) { this.id_commune_arrivee = id_commune_arrivee; }

        public virtual string getNom_commune_arrivee() { return nom_commune_arrivee; }
        public virtual void setNom_commune_arrivee(string nom_commune_arrivee) { this.nom_commune_arrivee = nom_commune_arrivee; }
    }
}

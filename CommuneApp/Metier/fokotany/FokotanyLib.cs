namespace fokotany
{
    // Consultation d'un fokontany (vue FOKONTANY_LIB) : nom de la commune, nombre de logements
    public class FokotanyLib : Fokotany
    {
        private string nom_commune;
        private int nb_logement;

        public FokotanyLib() {
            this.setNomTable("FOKONTANY_LIB");
        }

        public virtual string getNom_commune() { return nom_commune; }
        public virtual void setNom_commune(string nom_commune) { this.nom_commune = nom_commune; }

        public virtual int getNb_logement() { return nb_logement; }
        public virtual void setNb_logement(int nb_logement) { this.nb_logement = nb_logement; }
    }
}

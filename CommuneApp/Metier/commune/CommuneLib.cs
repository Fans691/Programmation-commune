namespace commune
{
    // Consultation d'une commune (vue COMMUNE_LIB) : nombre de fokontany
    public class CommuneLib : Commune
    {
        private int nb_fokontany;

        public CommuneLib() {
            this.setNomTable("COMMUNE_LIB");
        }

        public virtual int getNb_fokontany() { return nb_fokontany; }
        public virtual void setNb_fokontany(int nb_fokontany) { this.nb_fokontany = nb_fokontany; }
    }
}

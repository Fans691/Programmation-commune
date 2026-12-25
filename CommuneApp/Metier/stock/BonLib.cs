namespace stock
{
    // Consultation d'un bon de stock (vue STOCK_BON_LIB) : type en clair, client ou fournisseur, document d'origine.
    public class BonLib : Bon
    {
        private string type_lib;
        private string nom_tiers;
        private string numero_origine;
        private int nb_article;
        private string etat_lib;

        public BonLib() {
            this.setNomTable("STOCK_BON_LIB");
        }

        public virtual string getType_lib() { return type_lib; }
        public virtual void setType_lib(string type_lib) { this.type_lib = type_lib; }
        public virtual string getNom_tiers() { return nom_tiers; }
        public virtual void setNom_tiers(string nom_tiers) { this.nom_tiers = nom_tiers; }
        public virtual string getNumero_origine() { return numero_origine; }
        public virtual void setNumero_origine(string numero_origine) { this.numero_origine = numero_origine; }
        public virtual int getNb_article() { return nb_article; }
        public virtual void setNb_article(int nb_article) { this.nb_article = nb_article; }
        public virtual string getEtat_lib() { return etat_lib; }
        public virtual void setEtat_lib(string etat_lib) { this.etat_lib = etat_lib; }
    }
}

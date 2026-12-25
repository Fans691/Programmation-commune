namespace article
{
    // Consultation d'un article (vue ARTICLE_LIB) : categorie, libelles, quantite en stock toutes communes confondues.
    // nom_complet : « Livret de famille (LIV01) », pour les listes deroulantes.
    public class ArticleLib : Article
    {
        private string nom_categorie;
        private string nom_complet;
        private string nature_lib;
        private string usage_lib;
        private string actif_lib;
        private double quantite_stock;

        public ArticleLib() {
            this.setNomTable("ARTICLE_LIB");
        }

        public virtual string getNom_categorie() { return nom_categorie; }
        public virtual void setNom_categorie(string nom_categorie) { this.nom_categorie = nom_categorie; }
        public virtual string getNom_complet() { return nom_complet; }
        public virtual void setNom_complet(string nom_complet) { this.nom_complet = nom_complet; }
        public virtual string getNature_lib() { return nature_lib; }
        public virtual void setNature_lib(string nature_lib) { this.nature_lib = nature_lib; }
        public virtual string getUsage_lib() { return usage_lib; }
        public virtual void setUsage_lib(string usage_lib) { this.usage_lib = usage_lib; }
        public virtual string getActif_lib() { return actif_lib; }
        public virtual void setActif_lib(string actif_lib) { this.actif_lib = actif_lib; }
        public virtual double getQuantite_stock() { return quantite_stock; }
        public virtual void setQuantite_stock(double quantite_stock) { this.quantite_stock = quantite_stock; }
    }
}

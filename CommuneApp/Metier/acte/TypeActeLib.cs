namespace acte
{
    // Consultation d'un type d'acte (vue TYPE_ACTE_LIB)
    public class TypeActeLib : TypeActe
    {
        private string nom_type_requis;
        private string actif_lib;

        public TypeActeLib() {
            this.setNomTable("TYPE_ACTE_LIB");
        }

        public virtual string getNom_type_requis() { return nom_type_requis; }
        public virtual void setNom_type_requis(string nom_type_requis) { this.nom_type_requis = nom_type_requis; }

        public virtual string getActif_lib() { return actif_lib; }
        public virtual void setActif_lib(string actif_lib) { this.actif_lib = actif_lib; }
    }
}

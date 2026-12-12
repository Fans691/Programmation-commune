namespace acte
{
    // Consultation d'un acte (vue ACTE_CIVIL_LIB) : type, commune, titulaire, demandeur, etat
    public class ActeCivilLib : ActeCivil
    {
        private string numero_registre;
        private string code_type;
        private string nom_type;
        private string nom_commune;
        private string nom_fokontany;

        public virtual string getNom_fokontany() { return nom_fokontany; }
        public virtual void setNom_fokontany(string nom_fokontany) { this.nom_fokontany = nom_fokontany; }
        private string nom_titulaire;
        private string nom_demandeur;
        private string etat_lib;

        public ActeCivilLib() {
            this.setNomTable("ACTE_CIVIL_LIB");
        }

        public virtual string getNumero_registre() { return numero_registre; }
        public virtual void setNumero_registre(string numero_registre) { this.numero_registre = numero_registre; }

        public virtual string getCode_type() { return code_type; }
        public virtual void setCode_type(string code_type) { this.code_type = code_type; }

        public virtual string getNom_type() { return nom_type; }
        public virtual void setNom_type(string nom_type) { this.nom_type = nom_type; }

        public virtual string getNom_commune() { return nom_commune; }
        public virtual void setNom_commune(string nom_commune) { this.nom_commune = nom_commune; }

        public virtual string getNom_titulaire() { return nom_titulaire; }
        public virtual void setNom_titulaire(string nom_titulaire) { this.nom_titulaire = nom_titulaire; }

        public virtual string getNom_demandeur() { return nom_demandeur; }
        public virtual void setNom_demandeur(string nom_demandeur) { this.nom_demandeur = nom_demandeur; }

        public virtual string getEtat_lib() { return etat_lib; }
        public virtual void setEtat_lib(string etat_lib) { this.etat_lib = etat_lib; }
    }
}

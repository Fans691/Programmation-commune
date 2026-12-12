namespace acte
{
    // Actes d'une personne avec son role dans chacun (vue PERSONNE_ACTE_LIB) : fiche personne
    //   role : TITULAIRE, DEMANDEUR, CONJOINT, PERE, MERE ou role de participant (TEMOIN...)
    public class PersonneActeLib : ActeCivilLib
    {
        private string id_personne;
        private string role;
        private string role_lib;   // Beneficiaire, Demandeur, Beneficiaire et demandeur, Conjoint, Pere, Mere...

        public virtual string getRole_lib() { return role_lib; }
        public virtual void setRole_lib(string role_lib) { this.role_lib = role_lib; }

        public PersonneActeLib() {
            this.setNomTable("PERSONNE_ACTE_LIB");
        }

        public virtual string getId_personne() { return id_personne; }
        public virtual void setId_personne(string id_personne) { this.id_personne = id_personne; }

        public virtual string getRole() { return role; }
        public virtual void setRole(string role) { this.role = role; }
    }
}

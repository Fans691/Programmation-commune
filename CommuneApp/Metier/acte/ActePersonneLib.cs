namespace acte
{
    // Participant avec le nom de son role (vue ACTE_PERSONNE_LIB)
    public class ActePersonneLib : ActePersonne
    {
        private string nom_role;

        public ActePersonneLib() {
            this.setNomTable("ACTE_PERSONNE_LIB");
        }

        public virtual string getNom_role() { return nom_role; }
        public virtual void setNom_role(string nom_role) { this.nom_role = nom_role; }
    }
}

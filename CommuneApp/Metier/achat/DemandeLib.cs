namespace achat
{
    // Consultation d'une demande d'achat (vue ACHAT_DEMANDE_LIB) : montant estime, avancement de la commande.
    //   situation : A approuver, A commander, En partie, Commandee, Refusee
    public class DemandeLib : Demande
    {
        private double montant_ht;
        private double reste_a_commander;
        private string situation;

        public DemandeLib() {
            this.setNomTable("ACHAT_DEMANDE_LIB");
        }

        public virtual double getMontant_ht() { return montant_ht; }
        public virtual void setMontant_ht(double montant_ht) { this.montant_ht = montant_ht; }
        public virtual double getReste_a_commander() { return reste_a_commander; }
        public virtual void setReste_a_commander(double reste_a_commander) { this.reste_a_commander = reste_a_commander; }
        public virtual string getSituation() { return situation; }
        public virtual void setSituation(string situation) { this.situation = situation; }
    }
}

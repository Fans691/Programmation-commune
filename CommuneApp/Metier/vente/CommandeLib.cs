namespace vente
{
    // Consultation d'un devis ou d'une commande (vue VENTE_COMMANDE_LIB) : client, montants, avancement de la facturation.
    //   situation : Devis, A facturer, En partie, Facturee, Annulee
    public class CommandeLib : Commande
    {
        private string nom_client;
        private double montant_ht;
        private double montant_tva;
        private double montant_ttc;
        private double reste_a_facturer;
        private string situation;

        public CommandeLib() {
            this.setNomTable("VENTE_COMMANDE_LIB");
        }

        public virtual string getNom_client() { return nom_client; }
        public virtual void setNom_client(string nom_client) { this.nom_client = nom_client; }
        public virtual double getMontant_ht() { return montant_ht; }
        public virtual void setMontant_ht(double montant_ht) { this.montant_ht = montant_ht; }
        public virtual double getMontant_tva() { return montant_tva; }
        public virtual void setMontant_tva(double montant_tva) { this.montant_tva = montant_tva; }
        public virtual double getMontant_ttc() { return montant_ttc; }
        public virtual void setMontant_ttc(double montant_ttc) { this.montant_ttc = montant_ttc; }
        public virtual double getReste_a_facturer() { return reste_a_facturer; }
        public virtual void setReste_a_facturer(double reste_a_facturer) { this.reste_a_facturer = reste_a_facturer; }
        public virtual string getSituation() { return situation; }
        public virtual void setSituation(string situation) { this.situation = situation; }
    }
}

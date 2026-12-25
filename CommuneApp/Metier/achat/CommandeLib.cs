namespace achat
{
    // Consultation d'un bon de commande (vue ACHAT_COMMANDE_LIB) : montants, avancement de la reception et de la facturation.
    //   reception   : Brouillon, A recevoir, En partie, Recue, Annulee
    //   facturation : A facturer, En partie, Facturee
    public class CommandeLib : Commande
    {
        private string nom_fournisseur;
        private string numero_demande;
        private double montant_ht;
        private double montant_tva;
        private double montant_ttc;
        private double reste_a_recevoir;
        private double reste_a_facturer;
        private string reception;
        private string facturation;

        public CommandeLib() {
            this.setNomTable("ACHAT_COMMANDE_LIB");
        }

        public virtual string getNom_fournisseur() { return nom_fournisseur; }
        public virtual void setNom_fournisseur(string nom_fournisseur) { this.nom_fournisseur = nom_fournisseur; }
        public virtual string getNumero_demande() { return numero_demande; }
        public virtual void setNumero_demande(string numero_demande) { this.numero_demande = numero_demande; }
        public virtual double getMontant_ht() { return montant_ht; }
        public virtual void setMontant_ht(double montant_ht) { this.montant_ht = montant_ht; }
        public virtual double getMontant_tva() { return montant_tva; }
        public virtual void setMontant_tva(double montant_tva) { this.montant_tva = montant_tva; }
        public virtual double getMontant_ttc() { return montant_ttc; }
        public virtual void setMontant_ttc(double montant_ttc) { this.montant_ttc = montant_ttc; }
        public virtual double getReste_a_recevoir() { return reste_a_recevoir; }
        public virtual void setReste_a_recevoir(double reste_a_recevoir) { this.reste_a_recevoir = reste_a_recevoir; }
        public virtual double getReste_a_facturer() { return reste_a_facturer; }
        public virtual void setReste_a_facturer(double reste_a_facturer) { this.reste_a_facturer = reste_a_facturer; }
        public virtual string getReception() { return reception; }
        public virtual void setReception(string reception) { this.reception = reception; }
        public virtual string getFacturation() { return facturation; }
        public virtual void setFacturation(string facturation) { this.facturation = facturation; }
    }
}

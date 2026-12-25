namespace achat
{
    // Consultation d'un fournisseur (vue ACHAT_FOURNISSEUR_LIB) : ce que la commune lui a achete, paye et doit encore.
    //   trop_paye : a se faire rembourser, ou a utiliser pour payer une autre facture (Paiement.utiliserAvoir)
    public class FournisseurLib : Fournisseur
    {
        private string actif_lib;
        private int nb_facture;
        private double montant_facture;
        private double montant_paye;
        private double montant_du;
        private double trop_paye;

        public FournisseurLib() {
            this.setNomTable("ACHAT_FOURNISSEUR_LIB");
        }

        public virtual string getActif_lib() { return actif_lib; }
        public virtual void setActif_lib(string actif_lib) { this.actif_lib = actif_lib; }
        public virtual int getNb_facture() { return nb_facture; }
        public virtual void setNb_facture(int nb_facture) { this.nb_facture = nb_facture; }
        public virtual double getMontant_facture() { return montant_facture; }
        public virtual void setMontant_facture(double montant_facture) { this.montant_facture = montant_facture; }
        public virtual double getMontant_paye() { return montant_paye; }
        public virtual void setMontant_paye(double montant_paye) { this.montant_paye = montant_paye; }
        public virtual double getMontant_du() { return montant_du; }
        public virtual void setMontant_du(double montant_du) { this.montant_du = montant_du; }
        public virtual double getTrop_paye() { return trop_paye; }
        public virtual void setTrop_paye(double trop_paye) { this.trop_paye = trop_paye; }
    }
}

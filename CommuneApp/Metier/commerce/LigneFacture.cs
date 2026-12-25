using JavaCompat;

namespace commerce
{
    // Ligne d'une facture ou d'un avoir (vente.FactureLigne, achat.FactureLigne).
    //   id_commande_ligne : ligne de commande facturee (vide : article ajoute directement)
    //   id_ligne_origine  : avoir seulement, ligne de la facture corrigee
    public abstract class LigneFacture : LigneDocument
    {
        private string id_facture;
        private string id_commande_ligne;
        private string id_ligne_origine;
        // vues _FACTURE_LIGNE_LIB
        private string type_facture;
        private string numero;
        private Date date_facture;
        private string id_commune;
        private double quantite_nette;
        private double montant_net;
        private double quantite_avoir;
        private double reste_avoir;

        public virtual string getId_facture() { return id_facture; }
        public virtual void setId_facture(string id_facture) { this.id_facture = id_facture; }
        public virtual string getId_commande_ligne() { return id_commande_ligne; }
        public virtual void setId_commande_ligne(string id_commande_ligne) { this.id_commande_ligne = id_commande_ligne; }
        public virtual string getId_ligne_origine() { return id_ligne_origine; }
        public virtual void setId_ligne_origine(string id_ligne_origine) { this.id_ligne_origine = id_ligne_origine; }
        public virtual string getType_facture() { return type_facture; }
        public virtual void setType_facture(string type_facture) { this.type_facture = type_facture; }
        public virtual string getNumero() { return numero; }
        public virtual void setNumero(string numero) { this.numero = numero; }
        public virtual Date getDate_facture() { return date_facture; }
        public virtual void setDate_facture(Date date_facture) { this.date_facture = date_facture; }
        public virtual string getId_commune() { return id_commune; }
        public virtual void setId_commune(string id_commune) { this.id_commune = id_commune; }
        public virtual double getQuantite_nette() { return quantite_nette; }
        public virtual void setQuantite_nette(double quantite_nette) { this.quantite_nette = quantite_nette; }
        public virtual double getMontant_net() { return montant_net; }
        public virtual void setMontant_net(double montant_net) { this.montant_net = montant_net; }
        public virtual double getQuantite_avoir() { return quantite_avoir; }
        public virtual void setQuantite_avoir(double quantite_avoir) { this.quantite_avoir = quantite_avoir; }
        public virtual double getReste_avoir() { return reste_avoir; }
        public virtual void setReste_avoir(double reste_avoir) { this.reste_avoir = reste_avoir; }

        public override string getLiaisonMere() { return "id_facture"; }

        public override string origine() { return id_commande_ligne; }
    }
}

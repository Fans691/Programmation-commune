using JavaCompat;

namespace stock
{
    // Mouvements de stock (vue STOCK_BON_LIGNE_LIB) : ligne d'un bon avec son article et son bon.
    // Un bon annule reste affiche, avec une entree et une sortie a 0.
    public class BonLigneLib : BonLigne
    {
        private string numero;
        private string type_bon;
        private string type_lib;
        private Date date_bon;
        private string id_commune;
        private string nom_commune;
        private string nom_tiers;
        private string remarque;
        private string etat_lib;
        private string id_facture_client;
        private string id_commande_achat;

        public BonLigneLib() {
            this.setNomTable("STOCK_BON_LIGNE_LIB");
        }

        public virtual string getNumero() { return numero; }
        public virtual void setNumero(string numero) { this.numero = numero; }
        public virtual string getType_bon() { return type_bon; }
        public virtual void setType_bon(string type_bon) { this.type_bon = type_bon; }
        public virtual string getType_lib() { return type_lib; }
        public virtual void setType_lib(string type_lib) { this.type_lib = type_lib; }
        public virtual Date getDate_bon() { return date_bon; }
        public virtual void setDate_bon(Date date_bon) { this.date_bon = date_bon; }
        public virtual string getId_commune() { return id_commune; }
        public virtual void setId_commune(string id_commune) { this.id_commune = id_commune; }
        public virtual string getNom_commune() { return nom_commune; }
        public virtual void setNom_commune(string nom_commune) { this.nom_commune = nom_commune; }
        public virtual string getNom_tiers() { return nom_tiers; }
        public virtual void setNom_tiers(string nom_tiers) { this.nom_tiers = nom_tiers; }
        public virtual string getRemarque() { return remarque; }
        public virtual void setRemarque(string remarque) { this.remarque = remarque; }
        public virtual string getEtat_lib() { return etat_lib; }
        public virtual void setEtat_lib(string etat_lib) { this.etat_lib = etat_lib; }
        public virtual string getId_facture_client() { return id_facture_client; }
        public virtual void setId_facture_client(string id_facture_client) { this.id_facture_client = id_facture_client; }
        public virtual string getId_commande_achat() { return id_commande_achat; }
        public virtual void setId_commande_achat(string id_commande_achat) { this.id_commande_achat = id_commande_achat; }
    }
}

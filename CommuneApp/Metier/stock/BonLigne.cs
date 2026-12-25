using JavaCompat;
using commerce;

namespace stock
{
    // Ligne d'un bon de stock (table STOCK_BON_LIGNE) = mouvement de stock d'un article.
    //   quantite          : quantite saisie (quantite comptee pour un inventaire)
    //   entree / sortie   : effet sur le stock, calcule par le bon (0 pour un service)
    //   id_facture_ligne  : ligne de facture client livree ou rendue ; id_commande_ligne : ligne de commande recue
    public class BonLigne : LigneDocument
    {
        private string id_bon;
        private double entree;
        private double sortie;
        private string id_facture_ligne;
        private string id_commande_ligne;

        public BonLigne() {
            this.setNomTable("STOCK_BON_LIGNE");
        }

        public virtual string getId_bon() { return id_bon; }
        public virtual void setId_bon(string id_bon) { this.id_bon = id_bon; }
        public virtual double getEntree() { return entree; }
        public virtual void setEntree(double entree) { this.entree = entree; }
        public virtual double getSortie() { return sortie; }
        public virtual void setSortie(double sortie) { this.sortie = sortie; }
        public virtual string getId_facture_ligne() { return id_facture_ligne; }
        public virtual void setId_facture_ligne(string id_facture_ligne) { this.id_facture_ligne = id_facture_ligne; }
        public virtual string getId_commande_ligne() { return id_commande_ligne; }
        public virtual void setId_commande_ligne(string id_commande_ligne) { this.id_commande_ligne = id_commande_ligne; }

        public override string getNomClasseMere() { return "stock.Bon"; }
        public override string getLiaisonMere() { return "id_bon"; }

        public override void construirePK(Connection c) {
            this.preparePk("BSL", "getseq_stock_bon_ligne");
            this.setId(makePK(c));
        }
    }
}

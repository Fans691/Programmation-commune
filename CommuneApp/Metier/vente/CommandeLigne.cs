using JavaCompat;
using commerce;

namespace vente
{
    // Ligne d'un devis ou d'une commande client (table VENTE_COMMANDE_LIGNE).
    public class CommandeLigne : LigneDocument
    {
        private string id_commande;

        public CommandeLigne() {
            this.setNomTable("VENTE_COMMANDE_LIGNE");
        }

        public virtual string getId_commande() { return id_commande; }
        public virtual void setId_commande(string id_commande) { this.id_commande = id_commande; }

        public override string getNomClasseMere() { return "vente.Commande"; }
        public override string getLiaisonMere() { return "id_commande"; }

        public override void construirePK(Connection c) {
            this.preparePk("DVL", "getseq_vente_commande_ligne");
            this.setId(makePK(c));
        }
    }
}

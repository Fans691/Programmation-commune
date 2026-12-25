using JavaCompat;
using commerce;

namespace achat
{
    // Ligne d'un bon de commande (table ACHAT_COMMANDE_LIGNE).
    //   id_demande_ligne : ligne de la demande d'achat commandee (vide : article ajoute directement)
    public class CommandeLigne : LigneDocument
    {
        private string id_commande;
        private string id_demande_ligne;

        public CommandeLigne() {
            this.setNomTable("ACHAT_COMMANDE_LIGNE");
        }

        public virtual string getId_commande() { return id_commande; }
        public virtual void setId_commande(string id_commande) { this.id_commande = id_commande; }
        public virtual string getId_demande_ligne() { return id_demande_ligne; }
        public virtual void setId_demande_ligne(string id_demande_ligne) { this.id_demande_ligne = id_demande_ligne; }

        public override string origine() { return id_demande_ligne; }

        public override string getNomClasseMere() { return "achat.Commande"; }
        public override string getLiaisonMere() { return "id_commande"; }

        public override void construirePK(Connection c) {
            this.preparePk("BCL", "getseq_achat_commande_ligne");
            this.setId(makePK(c));
        }
    }
}

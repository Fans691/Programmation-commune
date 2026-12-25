using JavaCompat;
using commerce;

namespace achat
{
    // Ligne d'une demande d'achat (table ACHAT_DEMANDE_LIGNE) ; prix_unitaire et montant_ht : estimation.
    public class DemandeLigne : LigneDocument
    {
        private string id_demande;

        public DemandeLigne() {
            this.setNomTable("ACHAT_DEMANDE_LIGNE");
        }

        public virtual string getId_demande() { return id_demande; }
        public virtual void setId_demande(string id_demande) { this.id_demande = id_demande; }

        public override string getNomClasseMere() { return "achat.Demande"; }
        public override string getLiaisonMere() { return "id_demande"; }

        public override void construirePK(Connection c) {
            this.preparePk("DML", "getseq_achat_demande_ligne");
            this.setId(makePK(c));
        }
    }
}

using JavaCompat;
using commerce;

namespace achat
{
    // Ligne d'une facture ou d'un avoir fournisseur (table ACHAT_FACTURE_LIGNE).
    public class FactureLigne : LigneFacture
    {
        public FactureLigne() {
            this.setNomTable("ACHAT_FACTURE_LIGNE");
        }

        public override string getNomClasseMere() { return "achat.Facture"; }

        public override void construirePK(Connection c) {
            this.preparePk("FFL", "getseq_achat_facture_ligne");
            this.setId(makePK(c));
        }
    }
}

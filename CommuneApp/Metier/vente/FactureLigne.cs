using JavaCompat;
using commerce;

namespace vente
{
    // Ligne d'une facture ou d'un avoir client (table VENTE_FACTURE_LIGNE).
    public class FactureLigne : LigneFacture
    {
        public FactureLigne() {
            this.setNomTable("VENTE_FACTURE_LIGNE");
        }

        public override string getNomClasseMere() { return "vente.Facture"; }

        public override void construirePK(Connection c) {
            this.preparePk("FAL", "getseq_vente_facture_ligne");
            this.setId(makePK(c));
        }
    }
}

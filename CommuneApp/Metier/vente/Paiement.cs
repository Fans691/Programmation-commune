using JavaCompat;
using bean;
using CommuneApp.Web.Api;
using CGenUtil = bean.CGenUtil;
using static commerce.Outils;

namespace vente
{
    // Paiement d'une facture client (table CAISSE_MOUVEMENT, nature VENTE) : encaissement, ou remboursement d'un trop-percu.
    // Regles : caisse.PaiementFacture.
    public class Paiement : caisse.PaiementFacture
    {
        protected override string sensPaiement() { return "ENTREE"; }
        protected override string idFacture() { return getId_facture_client(); }
        protected override void fixerFacture(string idFacture) { setId_facture_client(idFacture); }

        protected override void fixerNature() {
            setNature("VENTE");
            setId_facture_achat(null);
        }

        protected override commerce.Facture chargerFacture(string idFacture, Connection c) { return FactureLib.charger(idFacture, c); }

        protected override commerce.Facture[] chercherFactures(string condition, Connection c) {
            return (FactureLib[]) CGenUtil.rechercher(new FactureLib(), null, null, c, condition);
        }

        // vente au guichet (Facture.vendreComptant)
        public static void encaisserReste(Facture f, string u, Connection c) { new Paiement().solder(f.getId(), u, c); }

        // page vente/reglement : un versement pour plusieurs factures d'un client (id_client)
        [ApiMethode]
        public static object regler(Parametres p, string u, Connection c) {
            return new Paiement().reglerFactures(" and id_client = '" + sql(p.obligatoire("id_client")) + "'", p, u, c);
        }

        // bouton « Utiliser l'avoir du client » d'une facture (id)
        [ApiMethode]
        public static object utiliserAvoir(Parametres p, string u, Connection c) {
            FactureLib f = FactureLib.charger(p.obligatoire("id"), c);
            return new Paiement().utiliserTropPaye(f.getId(), " and id_client = '" + sql(f.getId_client()) + "'", u, c);
        }
    }
}

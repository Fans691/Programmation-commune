using JavaCompat;
using bean;
using CommuneApp.Web.Api;
using CGenUtil = bean.CGenUtil;
using static commerce.Outils;

namespace achat
{
    // Paiement d'une facture fournisseur (table CAISSE_MOUVEMENT, nature ACHAT) : decaissement, ou remboursement recu apres
    // un avoir. Regles : caisse.PaiementFacture ; la caisse doit contenir la somme.
    public class Paiement : caisse.PaiementFacture
    {
        protected override string sensPaiement() { return "SORTIE"; }
        protected override string idFacture() { return getId_facture_achat(); }
        protected override void fixerFacture(string idFacture) { setId_facture_achat(idFacture); }

        protected override void fixerNature() {
            setNature("ACHAT");
            setId_facture_client(null);
        }

        protected override commerce.Facture chargerFacture(string idFacture, Connection c) { return FactureLib.charger(idFacture, c); }

        protected override commerce.Facture[] chercherFactures(string condition, Connection c) {
            return (FactureLib[]) CGenUtil.rechercher(new FactureLib(), null, null, c, condition);
        }

        // page achat/reglement : un versement pour plusieurs factures d'un fournisseur (id_fournisseur)
        [ApiMethode]
        public static object regler(Parametres p, string u, Connection c) {
            return new Paiement().reglerFactures(" and id_fournisseur = '" + sql(p.obligatoire("id_fournisseur")) + "'", p, u, c);
        }

        // bouton « Utiliser l'avoir du fournisseur » d'une facture (id)
        [ApiMethode]
        public static object utiliserAvoir(Parametres p, string u, Connection c) {
            FactureLib f = FactureLib.charger(p.obligatoire("id"), c);
            return new Paiement().utiliserTropPaye(f.getId(), " and id_fournisseur = '" + sql(f.getId_fournisseur()) + "'", u, c);
        }
    }
}

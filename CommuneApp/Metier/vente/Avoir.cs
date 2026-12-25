using System;
using System.Collections.Generic;
using JavaCompat;
using commerce;
using Article = article.Article;
using Bon = stock.Bon;
using BonLigne = stock.BonLigne;
using TypeBon = stock.TypeBon;
using static commerce.Outils;

namespace vente
{
    // Avoir d'un client (table VENTE_FACTURE, type AVOIR) : reprend tout ou partie d'une facture validee (id_facture_origine).
    // Il diminue ce que le client doit ; si la facture etait deja payee, le trop-percu se rembourse ou paie une autre facture
    // (Paiement). retour_stock = 1 : la marchandise livree revient en stock. Definitif des son enregistrement.
    public class Avoir : Facture
    {
        public override string libelleDocument() { return "Avoir"; }
        protected override string prefixeNumero() { return "AC"; }
        protected override bool effetImmediat() { return true; }

        protected override void completer(Connection c) {
            FactureLib origine = FactureLib.charger(getId_facture_origine(), c);
            reprendreFacture(origine);
            setId_client(origine.getId_client());
        }

        protected override void controlerDocument(Connection c) { }

        public override void controlerLigne(LigneDocument l, Article article, Connection c) {
            FactureLigne ligne = (FactureLigne) l;
            reprendreLigne(ligne, FactureLigneLib.charger(ligne.getId_ligne_origine(), c));
        }

        // Retour en stock : seulement ce qui a ete livre et n'est plus facture (le reste n'etait pas encore sorti du stock).
        protected override void apresValidation(string u, Connection c) {
            HashSet<string> vues = new HashSet<string>();
            List<BonLigne> rendus = new List<BonLigne>();
            foreach (LigneDocument l in lignes(c)) {
                FactureLigneLib origine = FactureLigneLib.charger(((FactureLigne) l).getId_ligne_origine(), c);
                if (!vues.Add(origine.getId())) throw new Exception(origine.getDesignation() + " figure deux fois dans l'avoir");
                double rendu = Math.Min(l.getQuantite(), origine.getQuantite_livree() - origine.getReste_avoir());
                if (getRetour_stock() != 1 || origine.getEst_stocke() != 1 || rendu <= 0) continue;
                BonLigne b = new BonLigne();
                b.setId_article(origine.getId_article());
                b.setDesignation(origine.getDesignation());
                b.setQuantite(rendu);
                b.setId_facture_ligne(origine.getId());
                rendus.Add(b);
            }
            if (rendus.Count == 0) return;
            Bon retour = new Bon();
            retour.setType_bon(TypeBon.RETOUR_CLIENT);
            retour.setId_commune(getId_commune());
            retour.setDate_bon(getDate_facture());
            retour.setId_facture_client(getId());
            retour.setRemarque(getRemarque());
            Bon.creer(retour, rendus, u, c);
        }
    }
}

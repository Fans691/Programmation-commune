using System;
using System.Collections.Generic;
using JavaCompat;
using commerce;
using Article = article.Article;
using Bon = stock.Bon;
using BonLigne = stock.BonLigne;
using TypeBon = stock.TypeBon;

namespace achat
{
    // Avoir d'un fournisseur (table ACHAT_FACTURE, type AVOIR) : reprend tout ou partie d'une facture validee.
    // Il diminue ce que la commune doit ; si la facture etait deja payee, le fournisseur rembourse, ou le trop-paye sert a
    // payer une autre de ses factures (Paiement). retour_stock = 1 : les articles lui sont rendus, ils sortent du stock.
    public class Avoir : Facture
    {
        public override string libelleDocument() { return "Avoir fournisseur"; }
        protected override string prefixeNumero() { return "AF"; }
        protected override bool effetImmediat() { return true; }

        protected override void completer(Connection c) {
            FactureLib origine = FactureLib.charger(getId_facture_origine(), c);
            reprendreFacture(origine);
            setId_fournisseur(origine.getId_fournisseur());
        }

        protected override void controlerDocument(Connection c) { }

        public override void controlerLigne(LigneDocument l, Article article, Connection c) {
            FactureLigne ligne = (FactureLigne) l;
            reprendreLigne(ligne, FactureLigneLib.charger(ligne.getId_ligne_origine(), c));
        }

        // articles rendus au fournisseur : tout ce qui est facture a ete recu, la quantite de l'avoir sort du stock
        protected override void apresValidation(string u, Connection c) {
            if (getRetour_stock() != 1) return;
            List<BonLigne> rendus = new List<BonLigne>();
            foreach (LigneDocument l in lignes(c)) {
                if (Article.charger(l.getId_article(), c).getEst_stocke() != 1) continue;
                BonLigne b = new BonLigne();
                b.setId_article(l.getId_article());
                b.setDesignation(l.getDesignation());
                b.setQuantite(l.getQuantite());
                rendus.Add(b);
            }
            if (rendus.Count == 0) return;
            Bon retour = new Bon();
            retour.setType_bon(TypeBon.RETOUR_FOURNISSEUR);
            retour.setId_commune(getId_commune());
            retour.setDate_bon(getDate_facture());
            retour.setId_facture_achat(getId());
            retour.setRemarque(getRemarque());
            Bon.creer(retour, rendus, u, c);
        }
    }
}

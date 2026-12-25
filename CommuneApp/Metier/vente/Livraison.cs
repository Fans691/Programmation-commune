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
    // Livraison d'une facture client = bon de stock de type LIVRAISON (table STOCK_BON) : les articles sortent du stock.
    // En une ou plusieurs fois, jamais plus que le reste a livrer de chaque ligne. Les services ne se livrent pas.
    public class Livraison : Bon
    {
        protected override string[] types() { return new[] { TypeBon.LIVRAISON }; }

        protected override void completer(Connection c) {
            FactureLib f = FactureLib.charger(getId_facture_client(), c);
            if (!f.estValide() || f.estAvoir()) throw new Exception(f.titre() + " : seule une facture validée se livre");
            setType_bon(TypeBon.LIVRAISON);
            setId_commune(f.getId_commune());
            setId_commande_achat(null);
            setId_facture_achat(null);
        }

        protected override void controlerDocument(Connection c) { }

        protected override void controlerLigneBon(BonLigne ligne, Article article, Connection c) {
            FactureLigneLib f = FactureLigneLib.charger(ligne.getId_facture_ligne(), c);
            if (!f.getId_facture().Equals(getId_facture_client()) || !f.getId_article().Equals(article.getId())) throw new Exception(article.getLibelle() + " : cette ligne ne vient pas de la facture livrée");
            if (article.getEst_stocke() != 1) throw new Exception(article.getLibelle() + " est un service : il ne se livre pas");
            if (ligne.getQuantite() > f.getReste_a_livrer()) {
                throw new Exception(article.getLibelle() + " : il reste " + nombre(f.getReste_a_livrer()) + " à livrer, la quantité " + nombre(ligne.getQuantite()) + " est trop élevée");
            }
            ligne.setId_commande_ligne(null);
        }

        // des articles deja rendus par un avoir ne peuvent plus etre retires de la livraison
        protected override void apresAnnulation(string u, Connection c) {
            base.apresAnnulation(u, c);
            foreach (LigneDocument l in lignes(c)) {
                FactureLigneLib f = FactureLigneLib.charger(((BonLigne) l).getId_facture_ligne(), c);
                if (f.getQuantite_livree() < 0) throw new Exception(titre() + " : " + f.getDesignation() + " a déjà été rendu par un avoir, la livraison ne s'annule plus");
            }
        }

        // livre tout ce qui reste d'une facture (vente au guichet) ; rien a faire s'il n'y a que des services
        public static void livrerReste(Facture f, string u, Connection c) {
            List<BonLigne> lignes = new List<BonLigne>();
            foreach (FactureLigneLib l in FactureLigneLib.deLaFacture(f.getId(), c)) {
                if (l.getReste_a_livrer() <= 0) continue;
                BonLigne b = new BonLigne();
                b.setId_article(l.getId_article());
                b.setDesignation(l.getDesignation());
                b.setQuantite(l.getReste_a_livrer());
                b.setId_facture_ligne(l.getId());
                lignes.Add(b);
            }
            if (lignes.Count == 0) return;
            Livraison livraison = new Livraison();
            livraison.setId_facture_client(f.getId());
            livraison.setDate_bon(f.getDate_facture());
            livraison.setFille(lignes.ToArray());
            livraison.createObject(u, c);
        }
    }
}

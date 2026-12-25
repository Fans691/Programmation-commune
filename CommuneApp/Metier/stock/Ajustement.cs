using System;
using JavaCompat;
using Article = article.Article;
using static commerce.Outils;

namespace stock
{
    // Entree diverse (don, stock de depart), sortie diverse (consommation d'un service, perte) ou inventaire (quantites comptees).
    // Le motif est obligatoire : il explique tout mouvement qui ne vient ni d'une vente ni d'un achat.
    public class Ajustement : Bon
    {
        protected override string[] types() { return new[] { TypeBon.ENTREE_DIVERSE, TypeBon.SORTIE_DIVERSE, TypeBon.INVENTAIRE }; }

        protected override void controlerDocument(Connection c) {
            if (Array.IndexOf(types(), getType_bon()) < 0) throw new Exception("Choisissez l'opération : entrée, sortie ou inventaire");
            if (vide(getRemarque())) throw new Exception("Indiquez le motif (don, consommation d'un service, perte, inventaire annuel...)");
            setId_facture_client(null);
            setId_commande_achat(null);
            setId_facture_achat(null);
        }

        protected override void controlerLigneBon(BonLigne ligne, Article article, Connection c) {
            if (article.getEst_stocke() != 1) throw new Exception(article.getLibelle() + " est un service : il n'a pas de stock");
            ligne.setId_facture_ligne(null);
            ligne.setId_commande_ligne(null);
        }

        // inventaire : 0 est une quantite comptee possible
        public override bool accepteQuantiteZero() { return TypeBon.INVENTAIRE.Equals(getType_bon()); }
    }
}

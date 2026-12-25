using System;
using JavaCompat;
using commerce;
using Article = article.Article;
using Bon = stock.Bon;
using BonLigne = stock.BonLigne;
using TypeBon = stock.TypeBon;
using static commerce.Outils;

namespace achat
{
    // Reception d'un bon de commande = bon de stock de type RECEPTION (table STOCK_BON) : les articles entrent en stock au
    // prix commande. Une ligne de service se recoit aussi (service fait), sans effet sur le stock.
    // En une ou plusieurs fois, jamais plus que le reste a recevoir. reference : numero du bon de livraison du fournisseur.
    public class Reception : Bon
    {
        protected override string[] types() { return new[] { TypeBon.RECEPTION }; }

        protected override void completer(Connection c) {
            Commande cde = vide(getId_commande_achat()) ? null : (Commande) new Commande().getById(getId_commande_achat(), null, c);
            if (cde == null) throw new Exception("Bon de commande non renseigné");
            if (!cde.estValide()) throw new Exception(cde.titre() + " : seul un bon de commande validé se reçoit");
            setType_bon(TypeBon.RECEPTION);
            setId_commune(cde.getId_commune());
            setId_facture_client(null);
            setId_facture_achat(null);
        }

        protected override void controlerDocument(Connection c) { }

        protected override void controlerLigneBon(BonLigne ligne, Article article, Connection c) {
            CommandeLigneLib l = CommandeLigneLib.charger(ligne.getId_commande_ligne(), c);
            if (!l.getId_commande().Equals(getId_commande_achat()) || !l.getId_article().Equals(article.getId())) throw new Exception(article.getLibelle() + " : cette ligne ne vient pas du bon de commande reçu");
            if (ligne.getQuantite() > l.getReste_a_recevoir()) {
                throw new Exception(article.getLibelle() + " : il reste " + nombre(l.getReste_a_recevoir()) + " à recevoir, la quantité " + nombre(ligne.getQuantite()) + " est trop élevée");
            }
            ligne.setPrix_unitaire(l.prixNet());
            ligne.setId_facture_ligne(null);
        }

        // une reception deja facturee ne s'annule plus
        protected override void apresAnnulation(string u, Connection c) {
            base.apresAnnulation(u, c);
            foreach (LigneDocument l in lignes(c)) CommandeLigneLib.verifierServiceFait(((BonLigne) l).getId_commande_ligne(), c);
        }
    }
}

using System;
using System.Collections.Generic;
using JavaCompat;
using commerce;
using Article = article.Article;
using static commerce.Outils;

namespace stock
{
    // Bon de stock (table STOCK_BON) : livraison, reception, retour, entree ou sortie diverse, inventaire (TypeBon).
    // Le bon EST le mouvement de stock : ses lignes portent l'entree ou la sortie, et l'etat du stock (vue STOCK_ETAT)
    // en est la somme. Il prend effet des son enregistrement ; l'annuler retire son effet.
    //
    // Cette classe sert telle quelle aux bons crees par un autre document (Bon.creer : retour d'un avoir, reception d'une
    // facture directe) ; les bons saisis passent par vente.Livraison, achat.Reception ou stock.Ajustement.
    public class Bon : Document
    {
        private string type_bon;
        private Date date_bon;
        private string id_facture_client;
        private string id_commande_achat;
        private string id_facture_achat;
        private string reference;
        // cree par un autre document (Bon.creer), jamais par une saisie
        private bool automatique;

        public Bon() {
            this.setNomTable("STOCK_BON");
        }

        public virtual string getType_bon() { return type_bon; }
        public virtual void setType_bon(string type_bon) { this.type_bon = type_bon; }
        public virtual Date getDate_bon() { return date_bon; }
        public virtual void setDate_bon(Date date_bon) { this.date_bon = date_bon; }
        public virtual string getId_facture_client() { return id_facture_client; }
        public virtual void setId_facture_client(string id_facture_client) { this.id_facture_client = id_facture_client; }
        public virtual string getId_commande_achat() { return id_commande_achat; }
        public virtual void setId_commande_achat(string id_commande_achat) { this.id_commande_achat = id_commande_achat; }
        public virtual string getId_facture_achat() { return id_facture_achat; }
        public virtual void setId_facture_achat(string id_facture_achat) { this.id_facture_achat = id_facture_achat; }
        public virtual string getReference() { return reference; }
        public virtual void setReference(string reference) { this.reference = reference; }

        public override string getNomClasseFille() { return "stock.BonLigne"; }
        public override string getLiaisonFille() { return "id_bon"; }

        public override string libelleDocument() { return TypeBon.libelle(type_bon); }
        protected override string prefixeNumero() { return TypeBon.prefixe(type_bon); }
        public override Date dateDocument() { return date_bon; }
        public override void fixerDate(Date date) { date_bon = date; }
        protected override bool effetImmediat() { return true; }

        // bon cree par un autre document : tous les champs sont deja remplis (dans la transaction du document)
        public static Bon creer(Bon bon, List<BonLigne> lignes, string u, Connection c) {
            bon.automatique = true;
            bon.setIduser(u);
            bon.setFille(lignes.ToArray());
            bon.createObject(u, c);
            return bon;
        }

        protected override void controlerDocument(Connection c) {
            if (GetType() == typeof(Bon) && !automatique) throw new Exception("Un bon se crée par une livraison, une réception ou un ajustement de stock");
        }

        // effet d'une ligne sur le stock : aucun pour un service ; inventaire : ecart entre la quantite comptee et le stock
        public override void controlerLigne(LigneDocument l, Article article, Connection c) {
            BonLigne ligne = (BonLigne) l;
            controlerLigneBon(ligne, article, c);
            double entree = 0, sortie = 0;
            if (article.getEst_stocke() == 1) {
                if (TypeBon.INVENTAIRE.Equals(type_bon)) {
                    double ecart = ligne.getQuantite() - EtatStock.enStock(getId_commune(), article.getId(), c);
                    if (ecart > 0) entree = ecart;
                    else sortie = -ecart;
                }
                else if (TypeBon.estEntree(type_bon)) entree = ligne.getQuantite();
                else sortie = ligne.getQuantite();
            }
            ligne.setEntree(entree);
            ligne.setSortie(sortie);
        }

        // types de bon geres par la classe (Livraison, Reception, Ajustement) : un bon s'annule avec les regles de son type
        protected virtual string[] types() { return new string[0]; }

        // regles propres au type de bon (reste a livrer, reste a recevoir...)
        protected virtual void controlerLigneBon(BonLigne ligne, Article article, Connection c) { }

        // vrai : la sortie ne peut pas prendre ce qui est deja vendu et pas encore livre (quantite reservee)
        protected virtual bool respecteReserve() { return TypeBon.RETOUR_FOURNISSEUR.Equals(type_bon) || TypeBon.SORTIE_DIVERSE.Equals(type_bon); }

        // le stock ne devient jamais negatif
        protected override void apresValidation(string u, Connection c) { controlerStock(respecteReserve(), c); }

        private void controlerStock(bool reserve, Connection c) {
            HashSet<string> vus = new HashSet<string>();
            foreach (LigneDocument l in lignes(c)) {
                if (vus.Add(l.getId_article())) EtatStock.verifier(getId_commune(), l.getId_article(), reserve, c);
            }
        }

        // un bon s'annule (erreur de saisie) s'il ne depend pas d'un avoir ou d'une facture, et si le stock le permet
        protected override void controlerAnnulationValide(Connection c) {
            if (TypeBon.RETOUR_CLIENT.Equals(type_bon) || TypeBon.RETOUR_FOURNISSEUR.Equals(type_bon)) throw new Exception(titre() + " : ce retour suit son avoir, il ne s'annule pas seul");
            if (!vide(id_facture_achat)) throw new Exception(titre() + " : cette réception suit sa facture, elle ne s'annule pas seule");
            if (Array.IndexOf(types(), type_bon) < 0) throw new Exception(titre() + " : ouvrez la fiche de ce bon pour l'annuler");
        }

        protected override void apresAnnulation(string u, Connection c) { controlerStock(true, c); }

        public override void controlerDelete(Connection c) {
            throw new Exception(titre() + " : un bon de stock ne se supprime pas, annulez-le");
        }

        public override void construirePK(Connection c) {
            this.preparePk("BST", "getseq_stock_bon");
            this.setId(makePK(c));
        }
    }
}

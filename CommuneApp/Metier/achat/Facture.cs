using System;
using System.Collections.Generic;
using JavaCompat;
using bean;
using commerce;
using CGenUtil = bean.CGenUtil;
using Article = article.Article;
using Bon = stock.Bon;
using BonLigne = stock.BonLigne;
using TypeBon = stock.TypeBon;
using static commerce.Outils;

namespace achat
{
    // Facture recue d'un fournisseur (table ACHAT_FACTURE, type FACTURE). Ses avoirs : achat.Avoir.
    //   reference : numero de la facture chez le fournisseur ; la meme ne s'enregistre pas deux fois (pas de double paiement)
    // Avec bon de commande (id_commande) : elle se valide seulement pour ce qui est recu (service fait).
    // Sans bon de commande (petite depense) : sa validation recoit elle-meme les articles en stock.
    public class Facture : commerce.Facture
    {
        private string id_fournisseur;
        private string reference;

        public Facture() {
            this.setNomTable("ACHAT_FACTURE");
        }

        public virtual string getId_fournisseur() { return id_fournisseur; }
        public virtual void setId_fournisseur(string id_fournisseur) { this.id_fournisseur = id_fournisseur; }
        public virtual string getReference() { return reference; }
        public virtual void setReference(string reference) { this.reference = reference; }

        public override string getNomClasseFille() { return "achat.FactureLigne"; }

        public override string idTiers() { return id_fournisseur; }

        public override string libelleDocument() { return "Facture fournisseur"; }
        protected override string prefixeNumero() { return "FF"; }

        protected override void controlerDocument(Connection c) {
            base.controlerDocument(c);
            Fournisseur fournisseur = Fournisseur.charger(id_fournisseur, c);
            if (vide(reference)) throw new Exception("Indiquez le numéro de la facture du fournisseur");
            reference = reference.Trim();
            Facture[] doublons = (Facture[]) CGenUtil.rechercher(new Facture(), null, null, c,
                    " and type_facture = 'FACTURE' and etat > 0 and id_fournisseur = '" + sql(id_fournisseur) + "' and upper(reference) = upper('" + sql(reference) + "')"
                    + (vide(getId()) ? "" : " and id <> '" + sql(getId()) + "'"));
            if (doublons.Length > 0) throw new Exception("La facture " + reference + " de " + fournisseur.getNom() + " est déjà enregistrée (" + doublons[0].getNumero() + ")");
            if (vide(getId_commande())) return;
            Commande cde = (Commande) new Commande().getById(getId_commande(), null, c);
            if (cde == null || !cde.estValide()) throw new Exception("Seul un bon de commande validé se facture");
            if (!cde.getId_fournisseur().Equals(id_fournisseur) || !cde.getId_commune().Equals(getId_commune())) throw new Exception("La facture garde le fournisseur et la commune de son bon de commande");
        }

        public override void controlerLigne(LigneDocument l, Article article, Connection c) {
            FactureLigne ligne = (FactureLigne) l;
            ligne.setId_ligne_origine(null);
            if (vide(ligne.getId_commande_ligne())) {
                article.controlerAchat();
                // frais ajoutes par le fournisseur (transport...) : acceptes ; article en stock : il doit etre commande et recu
                if (!vide(getId_commande()) && article.getEst_stocke() == 1) throw new Exception(article.getLibelle() + " n'est pas dans le bon de commande : enregistrez-le dans une facture directe, sans bon de commande");
                return;
            }
            CommandeLigneLib cde = CommandeLigneLib.charger(ligne.getId_commande_ligne(), c);
            if (!cde.getId_commande().Equals(getId_commande()) || !cde.getId_article().Equals(ligne.getId_article())) throw new Exception(article.getLibelle() + " : cette ligne ne vient pas du bon de commande facturé");
            controlerReste(ligne, article.getLibelle(), cde.getReste_a_facturer(), "facturer", c);
        }

        protected override void apresValidation(string u, Connection c) {
            List<BonLigne> recus = new List<BonLigne>();
            foreach (LigneDocument l in lignes(c)) {
                FactureLigne ligne = (FactureLigne) l;
                if (!vide(ligne.getId_commande_ligne())) CommandeLigneLib.verifierServiceFait(ligne.getId_commande_ligne(), c);
                Article article = Article.charger(ligne.getId_article(), c);
                // dernier prix paye, propose dans les prochaines commandes
                article.setPrix_achat(ligne.prixNet());
                article.updateToTableWithHisto(u, c);
                if (!vide(getId_commande()) || article.getEst_stocke() != 1) continue;
                BonLigne b = new BonLigne();
                b.setId_article(ligne.getId_article());
                b.setDesignation(ligne.getDesignation());
                b.setQuantite(ligne.getQuantite());
                b.setPrix_unitaire(ligne.prixNet());
                recus.Add(b);
            }
            if (recus.Count == 0) return;
            Bon reception = new Bon();
            reception.setType_bon(TypeBon.RECEPTION);
            reception.setId_commune(getId_commune());
            reception.setDate_bon(getDate_facture());
            reception.setId_facture_achat(getId());
            reception.setReference(reference);
            Bon.creer(reception, recus, u, c);
        }

        public override void construirePK(Connection c) {
            this.preparePk("FFR", "getseq_achat_facture");
            this.setId(makePK(c));
        }
    }
}

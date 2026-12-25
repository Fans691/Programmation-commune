using System;
using JavaCompat;
using bean;
using commerce;
using CGenUtil = bean.CGenUtil;
using Article = article.Article;
using Bon = stock.Bon;
using static commerce.Outils;

namespace achat
{
    // Bon de commande envoye a un fournisseur (table ACHAT_COMMANDE). Il peut reprendre une demande approuvee (id_demande).
    // Une fois valide, il se recoit (Reception) puis se facture (Facture.id_commande), en une ou plusieurs fois.
    public class Commande : Document
    {
        private string id_fournisseur;
        private string id_demande;
        private Date date_commande;
        private Date date_livraison;

        public Commande() {
            this.setNomTable("ACHAT_COMMANDE");
        }

        public virtual string getId_fournisseur() { return id_fournisseur; }
        public virtual void setId_fournisseur(string id_fournisseur) { this.id_fournisseur = id_fournisseur; }
        public virtual string getId_demande() { return id_demande; }
        public virtual void setId_demande(string id_demande) { this.id_demande = id_demande; }
        public virtual Date getDate_commande() { return date_commande; }
        public virtual void setDate_commande(Date date_commande) { this.date_commande = date_commande; }
        public virtual Date getDate_livraison() { return date_livraison; }
        public virtual void setDate_livraison(Date date_livraison) { this.date_livraison = date_livraison; }

        public override string getNomClasseFille() { return "achat.CommandeLigne"; }
        public override string getLiaisonFille() { return "id_commande"; }

        public override string libelleDocument() { return "Bon de commande"; }
        protected override string prefixeNumero() { return "BC"; }
        public override Date dateDocument() { return date_commande; }
        public override void fixerDate(Date date) { date_commande = date; }

        protected override void controlerDocument(Connection c) {
            Fournisseur.charger(id_fournisseur, c);
            if (date_livraison != null && date_livraison.getTime() < date_commande.getTime()) throw new Exception("La date de livraison ne peut pas être avant la date de la commande");
            if (vide(id_demande)) return;
            Demande d = (Demande) new Demande().getById(id_demande, null, c);
            if (d == null || !d.estValide()) throw new Exception("Seule une demande d'achat approuvée se commande");
            if (!d.getId_commune().Equals(getId_commune())) throw new Exception("La commande garde la commune de sa demande d'achat");
        }

        public override void controlerLigne(LigneDocument l, Article article, Connection c) {
            CommandeLigne ligne = (CommandeLigne) l;
            article.controlerAchat();
            if (vide(ligne.getId_demande_ligne())) return;
            DemandeLigneLib d = DemandeLigneLib.charger(ligne.getId_demande_ligne(), c);
            if (!d.getId_demande().Equals(id_demande) || !d.getId_article().Equals(ligne.getId_article())) throw new Exception(article.getLibelle() + " : cette ligne ne vient pas de la demande commandée");
            controlerReste(ligne, article.getLibelle(), d.getReste_a_commander(), "commander", c);
        }

        // un bon de commande valide s'annule tant que rien n'est recu ni facture (fournisseur defaillant...)
        protected override void controlerAnnulationValide(Connection c) {
            string id = sql(getId());
            if (CGenUtil.rechercher(new Bon(), null, null, c, " and id_commande_achat = '" + id + "' and etat > 0").Length > 0) throw new Exception(titre() + " : déjà reçu, il ne s'annule plus");
            if (CGenUtil.rechercher(new Facture(), null, null, c, " and id_commande = '" + id + "' and etat > 0").Length > 0) throw new Exception(titre() + " : déjà facturé, il ne s'annule plus");
        }

        public override void construirePK(Connection c) {
            this.preparePk("BCF", "getseq_achat_commande");
            this.setId(makePK(c));
        }
    }
}

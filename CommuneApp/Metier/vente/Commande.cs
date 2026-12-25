using System;
using JavaCompat;
using bean;
using commerce;
using CGenUtil = bean.CGenUtil;
using Article = article.Article;
using static commerce.Outils;

namespace vente
{
    // Devis d'un client (table VENTE_COMMANDE, etat 1), qui devient une commande une fois confirme (etat 11).
    // La commande se facture en une ou plusieurs fois (Facture.id_commande) ; ses prix sont repris dans les factures.
    // id_client : une personne du registre, comme pour une facture.
    public class Commande : Document
    {
        private string id_client;
        private Date date_commande;
        private Date date_validite;

        public Commande() {
            this.setNomTable("VENTE_COMMANDE");
        }

        public virtual string getId_client() { return id_client; }
        public virtual void setId_client(string id_client) { this.id_client = id_client; }
        public virtual Date getDate_commande() { return date_commande; }
        public virtual void setDate_commande(Date date_commande) { this.date_commande = date_commande; }
        public virtual Date getDate_validite() { return date_validite; }
        public virtual void setDate_validite(Date date_validite) { this.date_validite = date_validite; }

        public override string getNomClasseFille() { return "vente.CommandeLigne"; }
        public override string getLiaisonFille() { return "id_commande"; }

        public override string libelleDocument() { return estValide() ? "Commande" : "Devis"; }
        protected override string prefixeNumero() { return "DV"; }
        public override Date dateDocument() { return date_commande; }
        public override void fixerDate(Date date) { date_commande = date; }

        protected override void controlerDocument(Connection c) {
            Facture.controlerClient(id_client, c);
            if (date_validite != null && date_validite.getTime() < date_commande.getTime()) throw new Exception("La date de validité ne peut pas être avant la date du devis");
        }

        public override void controlerLigne(LigneDocument ligne, Article article, Connection c) { article.controlerVente(); }

        // une commande confirmee s'annule tant qu'elle n'est pas facturee
        protected override void controlerAnnulationValide(Connection c) {
            object[] factures = CGenUtil.rechercher(new Facture(), null, null, c, " and id_commande = '" + sql(getId()) + "' and etat > 0");
            if (factures.Length > 0) throw new Exception(titre() + " : déjà facturée (" + ((Facture) factures[0]).titre() + "), elle ne s'annule plus");
        }

        public override void construirePK(Connection c) {
            this.preparePk("DVC", "getseq_vente_commande");
            this.setId(makePK(c));
        }
    }
}

using System;
using JavaCompat;
using bean;
using commerce;
using CGenUtil = bean.CGenUtil;
using Article = article.Article;
using static commerce.Outils;

namespace achat
{
    // Demande d'achat d'un service de la commune (table ACHAT_DEMANDE) : ce dont il a besoin, avec un prix estime.
    //   etat : 1 = a approuver, 11 = approuvee (elle peut etre commandee), 0 = refusee
    // Une demande approuvee se commande en une ou plusieurs fois, chez un ou plusieurs fournisseurs (Commande.id_demande).
    public class Demande : Document
    {
        private string service_demandeur;
        private string objet;
        private Date date_demande;
        private Date date_besoin;

        public Demande() {
            this.setNomTable("ACHAT_DEMANDE");
        }

        public virtual string getService_demandeur() { return service_demandeur; }
        public virtual void setService_demandeur(string service_demandeur) { this.service_demandeur = service_demandeur; }
        public virtual string getObjet() { return objet; }
        public virtual void setObjet(string objet) { this.objet = objet; }
        public virtual Date getDate_demande() { return date_demande; }
        public virtual void setDate_demande(Date date_demande) { this.date_demande = date_demande; }
        public virtual Date getDate_besoin() { return date_besoin; }
        public virtual void setDate_besoin(Date date_besoin) { this.date_besoin = date_besoin; }

        public override string getNomClasseFille() { return "achat.DemandeLigne"; }
        public override string getLiaisonFille() { return "id_demande"; }

        public override string libelleDocument() { return "Demande d'achat"; }
        protected override string prefixeNumero() { return "DA"; }
        public override Date dateDocument() { return date_demande; }
        public override void fixerDate(Date date) { date_demande = date; }

        protected override void controlerDocument(Connection c) {
            if (vide(service_demandeur)) throw new Exception("Indiquez le service demandeur");
            if (vide(objet)) throw new Exception("Indiquez l'objet de la demande");
            if (date_besoin != null && date_besoin.getTime() < date_demande.getTime()) throw new Exception("La date du besoin ne peut pas être avant la date de la demande");
        }

        public override void controlerLigne(LigneDocument ligne, Article article, Connection c) { article.controlerAchat(); }

        // une demande approuvee se refuse encore tant que rien n'est commande
        protected override void controlerAnnulationValide(Connection c) {
            object[] commandes = CGenUtil.rechercher(new Commande(), null, null, c, " and id_demande = '" + sql(getId()) + "' and etat > 0");
            if (commandes.Length > 0) throw new Exception(titre() + " : déjà commandée (" + ((Commande) commandes[0]).titre() + "), elle ne s'annule plus");
        }

        public override void construirePK(Connection c) {
            this.preparePk("DMA", "getseq_achat_demande");
            this.setId(makePK(c));
        }
    }
}

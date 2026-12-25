using System;
using System.Collections.Generic;
using JavaCompat;
using bean;
using commerce;
using CommuneApp.Web.Api;
using CGenUtil = bean.CGenUtil;
using Article = article.Article;
using EtatStock = stock.EtatStock;
using Personne = personne.Personne;
using static commerce.Outils;

namespace vente
{
    // Facture d'un client (table VENTE_FACTURE, type FACTURE). Ses avoirs : vente.Avoir.
    // Le client est une personne du registre (id_client -> PERSONNE) qui habite une des communes.
    // La validation attribue le numero definitif et reserve le stock ; ensuite la facture se livre (Livraison), se paie
    // (Paiement) et se corrige par un avoir. Elle peut reprendre tout ou partie d'une commande confirmee (id_commande).
    public class Facture : commerce.Facture
    {
        private string id_client;

        public Facture() {
            this.setNomTable("VENTE_FACTURE");
        }

        public virtual string getId_client() { return id_client; }
        public virtual void setId_client(string id_client) { this.id_client = id_client; }

        public override string getNomClasseFille() { return "vente.FactureLigne"; }

        public override string idTiers() { return id_client; }

        public override string libelleDocument() { return "Facture"; }
        protected override string prefixeNumero() { return "FC"; }
        protected override bool numeroALaCreation() { return false; }

        protected override void controlerDocument(Connection c) {
            base.controlerDocument(c);
            if (vide(getId_commande())) {
                controlerClient(id_client, c);
                return;
            }
            Commande cde = (Commande) new Commande().getById(getId_commande(), null, c);
            if (cde == null || !cde.estValide()) throw new Exception("Seule une commande confirmée se facture");
            if (!cde.getId_client().Equals(id_client) || !cde.getId_commune().Equals(getId_commune())) throw new Exception("La facture garde le client et la commune de sa commande");
        }

        // client d'une vente ou d'un devis : une personne vivante, qui habite une des communes
        public static void controlerClient(string idClient, Connection c) {
            if (vide(idClient)) throw new Exception("Choisissez le client");
            Personne p = Personne.charger(idClient, c);
            if (p.estDecede()) throw new Exception(p.getValColLibelle() + " est décédé(e) : choisissez un autre client");
            if (vide(p.getId_logement())) throw new Exception(p.getValColLibelle() + " n'habite aucune des communes : le client doit être un habitant");
        }

        public override void controlerLigne(LigneDocument l, Article article, Connection c) {
            FactureLigne ligne = (FactureLigne) l;
            ligne.setId_ligne_origine(null);
            if (vide(ligne.getId_commande_ligne())) {
                article.controlerVente();
                return;
            }
            CommandeLigneLib cde = CommandeLigneLib.charger(ligne.getId_commande_ligne(), c);
            if (!cde.getId_commande().Equals(getId_commande()) || !cde.getId_article().Equals(ligne.getId_article())) throw new Exception(article.getLibelle() + " : cette ligne ne vient pas de la commande facturée");
            controlerReste(ligne, article.getLibelle(), cde.getReste_a_facturer(), "facturer", c);
        }

        // Les articles vendus deviennent reserves : ce qui reste disponible ne peut pas etre negatif.
        protected override void apresValidation(string u, Connection c) {
            HashSet<string> vus = new HashSet<string>();
            foreach (LigneDocument l in lignes(c)) {
                if (vus.Add(l.getId_article())) EtatStock.verifier(getId_commune(), l.getId_article(), true, c);
            }
        }

        // Vente au guichet : valide la facture, livre les articles et encaisse le total en especes dans la caisse de la commune.
        // Une seule transaction : si le stock manque, rien n'est enregistre. Page vente/facture-fiche, parametre id.
        [ApiMethode]
        public static object vendreComptant(Parametres p, string u, Connection c) {
            Facture modele = new Facture();
            modele.setId(p.obligatoire("id"));
            Facture f = (Facture) CGenUtil.getMereAvecFille(modele, c, null);
            f.validerObject(u, c);
            Livraison.livrerReste(f, u, c);
            Paiement.encaisserReste(f, u, c);
            return f.getId();
        }

        public override void construirePK(Connection c) {
            this.preparePk("FAC", "getseq_vente_facture");
            this.setId(makePK(c));
        }
    }
}

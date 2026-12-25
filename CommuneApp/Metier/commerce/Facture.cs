using System;
using JavaCompat;
using static commerce.Outils;

namespace commerce
{
    // Facture d'un client (vente.Facture) ou d'un fournisseur (achat.Facture), et ses avoirs.
    //   type_facture  : FACTURE, ou AVOIR = facture en sens inverse rattachee a la facture d'origine (id_facture_origine)
    //   retour_stock  : avoir seulement ; 1 = la marchandise est rendue (bon de retour cree avec l'avoir)
    //   montant_reste : TTC - avoirs - paiements, calcule par les vues _FACTURE_LIB ; negatif = trop paye, a rembourser
    public abstract class Facture : Document
    {
        private string type_facture;
        private Date date_facture;
        private Date date_echeance;
        private string id_commande;
        private string id_facture_origine;
        private int retour_stock;
        // vues _FACTURE_LIB
        private string numero_commande;
        private string numero_origine;
        private double montant_ht;
        private double montant_tva;
        private double montant_ttc;
        private double montant_avoir;
        private double montant_paye;
        private double montant_reste;
        private double reste_avoir;
        private string situation;
        private int jours_retard;

        public virtual string getType_facture() { return type_facture; }
        public virtual void setType_facture(string type_facture) { this.type_facture = type_facture; }
        public virtual Date getDate_facture() { return date_facture; }
        public virtual void setDate_facture(Date date_facture) { this.date_facture = date_facture; }
        public virtual Date getDate_echeance() { return date_echeance; }
        public virtual void setDate_echeance(Date date_echeance) { this.date_echeance = date_echeance; }
        public virtual string getId_commande() { return id_commande; }
        public virtual void setId_commande(string id_commande) { this.id_commande = id_commande; }
        public virtual string getId_facture_origine() { return id_facture_origine; }
        public virtual void setId_facture_origine(string id_facture_origine) { this.id_facture_origine = id_facture_origine; }
        public virtual int getRetour_stock() { return retour_stock; }
        public virtual void setRetour_stock(int retour_stock) { this.retour_stock = retour_stock; }
        public virtual string getNumero_commande() { return numero_commande; }
        public virtual void setNumero_commande(string numero_commande) { this.numero_commande = numero_commande; }
        public virtual string getNumero_origine() { return numero_origine; }
        public virtual void setNumero_origine(string numero_origine) { this.numero_origine = numero_origine; }
        public virtual double getMontant_ht() { return montant_ht; }
        public virtual void setMontant_ht(double montant_ht) { this.montant_ht = montant_ht; }
        public virtual double getMontant_tva() { return montant_tva; }
        public virtual void setMontant_tva(double montant_tva) { this.montant_tva = montant_tva; }
        public virtual double getMontant_ttc() { return montant_ttc; }
        public virtual void setMontant_ttc(double montant_ttc) { this.montant_ttc = montant_ttc; }
        public virtual double getMontant_avoir() { return montant_avoir; }
        public virtual void setMontant_avoir(double montant_avoir) { this.montant_avoir = montant_avoir; }
        public virtual double getMontant_paye() { return montant_paye; }
        public virtual void setMontant_paye(double montant_paye) { this.montant_paye = montant_paye; }
        public virtual double getMontant_reste() { return montant_reste; }
        public virtual void setMontant_reste(double montant_reste) { this.montant_reste = montant_reste; }
        public virtual double getReste_avoir() { return reste_avoir; }
        public virtual void setReste_avoir(double reste_avoir) { this.reste_avoir = reste_avoir; }
        public virtual string getSituation() { return situation; }
        public virtual void setSituation(string situation) { this.situation = situation; }
        public virtual int getJours_retard() { return jours_retard; }
        public virtual void setJours_retard(int jours_retard) { this.jours_retard = jours_retard; }

        public override string getLiaisonFille() { return "id_facture"; }

        public override Date dateDocument() { return date_facture; }
        public override void fixerDate(Date date) { date_facture = date; }

        public virtual bool estAvoir() { return TypeFacture.AVOIR.Equals(type_facture); }

        // client ou fournisseur de la facture ; nom : dans les vues _LIB seulement
        public abstract string idTiers();
        public virtual string nomTiers() { return ""; }

        // facture ordinaire : echeance le jour meme par defaut, jamais avant la facture
        protected override void controlerDocument(Connection c) {
            type_facture = TypeFacture.FACTURE;
            id_facture_origine = null;
            retour_stock = 0;
            if (date_echeance == null) date_echeance = date_facture;
            if (date_echeance.getTime() < date_facture.getTime()) throw new Exception("L'échéance ne peut pas être avant la date de la facture");
        }

        // une facture validee ne s'annule pas : un avoir la corrige et garde la trace de l'operation
        protected override void controlerAnnulationValide(Connection c) {
            throw new Exception(titre() + " : une facture validée ne s'annule pas, faites un avoir");
        }

        // ---- avoirs (vente.Avoir, achat.Avoir) ----

        // en-tete d'un avoir : la commune vient de la facture d'origine, le motif est obligatoire
        protected virtual void reprendreFacture(Facture origine) {
            if (!origine.estValide() || origine.estAvoir()) throw new Exception(origine.titre() + " : un avoir se fait sur une facture validée");
            if (vide(getRemarque())) throw new Exception("Indiquez le motif de l'avoir");
            type_facture = TypeFacture.AVOIR;
            setId_commune(origine.getId_commune());
            id_commande = null;
            date_echeance = null;
            if (retour_stock != 1) retour_stock = 0;
        }

        // ligne d'un avoir : article, prix et taux de la ligne facturee ; quantite limitee a ce qui est encore facture
        protected virtual void reprendreLigne(LigneFacture ligne, LigneFacture origine) {
            if (!id_facture_origine.Equals(origine.getId_facture())) throw new Exception("Ligne étrangère à la facture d'origine");
            if (ligne.getQuantite() > origine.getReste_avoir()) {
                throw new Exception(origine.getDesignation() + " : " + nombre(origine.getReste_avoir()) + " encore facturé(s), l'avoir de " + nombre(ligne.getQuantite()) + " est trop élevé");
            }
            ligne.setId_article(origine.getId_article());
            ligne.setDesignation(origine.getDesignation());
            ligne.setPrix_unitaire(origine.getPrix_unitaire());
            ligne.setRemise(origine.getRemise());
            ligne.setTva(origine.getTva());
            ligne.setId_commande_ligne(null);
        }
    }
}

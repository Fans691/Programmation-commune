using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using static commerce.Outils;

namespace achat
{
    // Ligne d'une facture fournisseur avec son suivi (vue ACHAT_FACTURE_LIGNE_LIB).
    //   prix_commande, ecart_prix : comparaison avec le bon de commande
    public class FactureLigneLib : FactureLigne
    {
        private string reference;
        private string id_fournisseur;
        private string nom_fournisseur;
        private double prix_commande;
        private double ecart_prix;

        public FactureLigneLib() {
            this.setNomTable("ACHAT_FACTURE_LIGNE_LIB");
        }

        public virtual string getReference() { return reference; }
        public virtual void setReference(string reference) { this.reference = reference; }
        public virtual string getId_fournisseur() { return id_fournisseur; }
        public virtual void setId_fournisseur(string id_fournisseur) { this.id_fournisseur = id_fournisseur; }
        public virtual string getNom_fournisseur() { return nom_fournisseur; }
        public virtual void setNom_fournisseur(string nom_fournisseur) { this.nom_fournisseur = nom_fournisseur; }
        public virtual double getPrix_commande() { return prix_commande; }
        public virtual void setPrix_commande(double prix_commande) { this.prix_commande = prix_commande; }
        public virtual double getEcart_prix() { return ecart_prix; }
        public virtual void setEcart_prix(double ecart_prix) { this.ecart_prix = ecart_prix; }

        public static FactureLigneLib charger(string id, Connection c) {
            FactureLigneLib[] r = (FactureLigneLib[]) CGenUtil.rechercher(new FactureLigneLib(), null, null, c, " and id = '" + sql(id) + "'");
            if (r.Length == 0) throw new Exception("Ligne de facture introuvable : " + id);
            return r[0];
        }
    }
}

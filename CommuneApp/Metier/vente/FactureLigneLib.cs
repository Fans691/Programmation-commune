using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using static commerce.Outils;

namespace vente
{
    // Ligne d'une facture client avec son suivi (vue VENTE_FACTURE_LIGNE_LIB) : livre, repris par des avoirs, reste a livrer.
    // quantite_nette et montant_net sont negatifs pour un avoir : leur somme donne les ventes reelles (page vente/analyse).
    public class FactureLigneLib : FactureLigne
    {
        private string id_client;
        private string nom_client;
        private double quantite_livree;
        private double reste_a_livrer;

        public FactureLigneLib() {
            this.setNomTable("VENTE_FACTURE_LIGNE_LIB");
        }

        public virtual string getId_client() { return id_client; }
        public virtual void setId_client(string id_client) { this.id_client = id_client; }
        public virtual string getNom_client() { return nom_client; }
        public virtual void setNom_client(string nom_client) { this.nom_client = nom_client; }
        public virtual double getQuantite_livree() { return quantite_livree; }
        public virtual void setQuantite_livree(double quantite_livree) { this.quantite_livree = quantite_livree; }
        public virtual double getReste_a_livrer() { return reste_a_livrer; }
        public virtual void setReste_a_livrer(double reste_a_livrer) { this.reste_a_livrer = reste_a_livrer; }

        public static FactureLigneLib charger(string id, Connection c) {
            FactureLigneLib[] r = (FactureLigneLib[]) CGenUtil.rechercher(new FactureLigneLib(), null, null, c, " and id = '" + sql(id) + "'");
            if (r.Length == 0) throw new Exception("Ligne de facture introuvable : " + id);
            return r[0];
        }

        public static FactureLigneLib[] deLaFacture(string idFacture, Connection c) {
            return (FactureLigneLib[]) CGenUtil.rechercher(new FactureLigneLib(), null, null, c, " and id_facture = '" + sql(idFacture) + "' order by id");
        }
    }
}

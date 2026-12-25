using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using static commerce.Outils;

namespace vente
{
    // Consultation d'une facture ou d'un avoir client (vue VENTE_FACTURE_LIB) : montants, paiement, livraison.
    //   situation : Brouillon, Impayee, Payee en partie, Soldee, A rembourser, Annulee, Avoir
    //   livraison : A livrer, En partie, Livree, Sans livraison (services seulement)
    public class FactureLib : Facture
    {
        private string nom_client;
        private string numero_lib;
        private double reste_a_livrer;
        private string livraison;

        public FactureLib() {
            this.setNomTable("VENTE_FACTURE_LIB");
        }

        public virtual string getNom_client() { return nom_client; }
        public virtual void setNom_client(string nom_client) { this.nom_client = nom_client; }
        public virtual string getNumero_lib() { return numero_lib; }
        public virtual void setNumero_lib(string numero_lib) { this.numero_lib = numero_lib; }
        public virtual double getReste_a_livrer() { return reste_a_livrer; }
        public virtual void setReste_a_livrer(double reste_a_livrer) { this.reste_a_livrer = reste_a_livrer; }
        public virtual string getLivraison() { return livraison; }
        public virtual void setLivraison(string livraison) { this.livraison = livraison; }

        public override string nomTiers() { return nom_client; }

        public static FactureLib charger(string id, Connection c) {
            if (vide(id)) throw new Exception("Facture non renseignée");
            FactureLib[] r = (FactureLib[]) CGenUtil.rechercher(new FactureLib(), null, null, c, " and id = '" + sql(id) + "'");
            if (r.Length == 0) throw new Exception("Facture introuvable : " + id);
            return r[0];
        }
    }
}

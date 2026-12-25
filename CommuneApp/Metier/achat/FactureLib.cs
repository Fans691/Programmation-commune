using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using static commerce.Outils;

namespace achat
{
    // Consultation d'une facture ou d'un avoir fournisseur (vue ACHAT_FACTURE_LIB) : montants et paiement.
    //   situation : Brouillon, Impayee, Payee en partie, Soldee, A rembourser (par le fournisseur), Annulee, Avoir
    public class FactureLib : Facture
    {
        private string nom_fournisseur;

        public FactureLib() {
            this.setNomTable("ACHAT_FACTURE_LIB");
        }

        public virtual string getNom_fournisseur() { return nom_fournisseur; }
        public virtual void setNom_fournisseur(string nom_fournisseur) { this.nom_fournisseur = nom_fournisseur; }

        public override string nomTiers() { return nom_fournisseur; }

        public static FactureLib charger(string id, Connection c) {
            if (vide(id)) throw new Exception("Facture non renseignée");
            FactureLib[] r = (FactureLib[]) CGenUtil.rechercher(new FactureLib(), null, null, c, " and id = '" + sql(id) + "'");
            if (r.Length == 0) throw new Exception("Facture introuvable : " + id);
            return r[0];
        }
    }
}

using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using static commerce.Outils;

namespace achat
{
    // Ligne d'un bon de commande avec son suivi (vue ACHAT_COMMANDE_LIGNE_LIB) : recu, facture, restes.
    public class CommandeLigneLib : CommandeLigne
    {
        private double quantite_recue;
        private double reste_a_recevoir;
        private double quantite_facturee;
        private double reste_a_facturer;

        public CommandeLigneLib() {
            this.setNomTable("ACHAT_COMMANDE_LIGNE_LIB");
        }

        public virtual double getQuantite_recue() { return quantite_recue; }
        public virtual void setQuantite_recue(double quantite_recue) { this.quantite_recue = quantite_recue; }
        public virtual double getReste_a_recevoir() { return reste_a_recevoir; }
        public virtual void setReste_a_recevoir(double reste_a_recevoir) { this.reste_a_recevoir = reste_a_recevoir; }
        public virtual double getQuantite_facturee() { return quantite_facturee; }
        public virtual void setQuantite_facturee(double quantite_facturee) { this.quantite_facturee = quantite_facturee; }
        public virtual double getReste_a_facturer() { return reste_a_facturer; }
        public virtual void setReste_a_facturer(double reste_a_facturer) { this.reste_a_facturer = reste_a_facturer; }

        public static CommandeLigneLib charger(string id, Connection c) {
            CommandeLigneLib[] r = (CommandeLigneLib[]) CGenUtil.rechercher(new CommandeLigneLib(), null, null, c, " and id = '" + sql(id) + "'");
            if (r.Length == 0) throw new Exception("Ligne de commande introuvable : " + id);
            return r[0];
        }

        // Service fait avant paiement : les factures validees d'une ligne ne depassent jamais la quantite recue.
        // Appele apres la validation d'une facture et apres l'annulation d'une reception.
        public static void verifierServiceFait(string idLigne, Connection c) {
            CommandeLigneLib l = charger(idLigne, c);
            FactureLigneLib[] validees = (FactureLigneLib[]) CGenUtil.rechercher(new FactureLigneLib(), null, null, c,
                    " and id_commande_ligne = '" + sql(idLigne) + "' and etat = 11 and type_facture = 'FACTURE'");
            double facture = 0;
            foreach (FactureLigneLib f in validees) facture += f.getQuantite();
            if (facture > l.quantite_recue) {
                throw new Exception(l.getDesignation() + " : " + nombre(l.quantite_recue) + " reçu(s) pour " + nombre(facture) + " facturé(s). Enregistrez d'abord la réception");
            }
        }
    }
}

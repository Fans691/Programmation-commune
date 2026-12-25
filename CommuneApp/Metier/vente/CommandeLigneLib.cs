using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using static commerce.Outils;

namespace vente
{
    // Ligne d'une commande client avec sa facturation (vue VENTE_COMMANDE_LIGNE_LIB).
    public class CommandeLigneLib : CommandeLigne
    {
        private double quantite_facturee;
        private double reste_a_facturer;

        public CommandeLigneLib() {
            this.setNomTable("VENTE_COMMANDE_LIGNE_LIB");
        }

        public virtual double getQuantite_facturee() { return quantite_facturee; }
        public virtual void setQuantite_facturee(double quantite_facturee) { this.quantite_facturee = quantite_facturee; }
        public virtual double getReste_a_facturer() { return reste_a_facturer; }
        public virtual void setReste_a_facturer(double reste_a_facturer) { this.reste_a_facturer = reste_a_facturer; }

        public static CommandeLigneLib charger(string id, Connection c) {
            CommandeLigneLib[] r = (CommandeLigneLib[]) CGenUtil.rechercher(new CommandeLigneLib(), null, null, c, " and id = '" + sql(id) + "'");
            if (r.Length == 0) throw new Exception("Ligne de commande introuvable : " + id);
            return r[0];
        }
    }
}

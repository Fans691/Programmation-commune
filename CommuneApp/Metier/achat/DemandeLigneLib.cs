using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using static commerce.Outils;

namespace achat
{
    // Ligne d'une demande d'achat avec ce qui est deja commande (vue ACHAT_DEMANDE_LIGNE_LIB).
    public class DemandeLigneLib : DemandeLigne
    {
        private double quantite_commandee;
        private double reste_a_commander;

        public DemandeLigneLib() {
            this.setNomTable("ACHAT_DEMANDE_LIGNE_LIB");
        }

        public virtual double getQuantite_commandee() { return quantite_commandee; }
        public virtual void setQuantite_commandee(double quantite_commandee) { this.quantite_commandee = quantite_commandee; }
        public virtual double getReste_a_commander() { return reste_a_commander; }
        public virtual void setReste_a_commander(double reste_a_commander) { this.reste_a_commander = reste_a_commander; }

        public static DemandeLigneLib charger(string id, Connection c) {
            DemandeLigneLib[] r = (DemandeLigneLib[]) CGenUtil.rechercher(new DemandeLigneLib(), null, null, c, " and id = '" + sql(id) + "'");
            if (r.Length == 0) throw new Exception("Ligne de demande introuvable : " + id);
            return r[0];
        }
    }
}

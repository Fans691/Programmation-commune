using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using static commerce.Outils;

namespace caisse
{
    // Consultation d'une caisse (vue CAISSE_COMMUNE_LIB) : entrees, sorties et solde actuel.
    // nom_solde, pour les listes deroulantes : « Caisse Commune Ambohidratrimo (solde 24 000 Ar) » ; une caisse dont le nom ne dit
    // pas la commune : « Ambohidratrimo - Caisse du marche (solde 0 Ar) ».
    public class CaisseLib : Caisse
    {
        private string nom_commune;
        private string type_lib;
        private string actif_lib;
        private double entrees;
        private double sorties;
        private double solde;
        private string nom_solde;

        public CaisseLib() {
            this.setNomTable("CAISSE_COMMUNE_LIB");
        }

        public virtual string getNom_commune() { return nom_commune; }
        public virtual void setNom_commune(string nom_commune) { this.nom_commune = nom_commune; }
        public virtual string getType_lib() { return type_lib; }
        public virtual void setType_lib(string type_lib) { this.type_lib = type_lib; }
        public virtual string getActif_lib() { return actif_lib; }
        public virtual void setActif_lib(string actif_lib) { this.actif_lib = actif_lib; }
        public virtual double getEntrees() { return entrees; }
        public virtual void setEntrees(double entrees) { this.entrees = entrees; }
        public virtual double getSorties() { return sorties; }
        public virtual void setSorties(double sorties) { this.sorties = sorties; }
        public virtual double getSolde() { return solde; }
        public virtual void setSolde(double solde) { this.solde = solde; }
        public virtual string getNom_solde() { return nom_solde; }
        public virtual void setNom_solde(string nom_solde) { this.nom_solde = nom_solde; }

        public static new CaisseLib charger(string id, Connection c) {
            CaisseLib[] r = (CaisseLib[]) CGenUtil.rechercher(new CaisseLib(), null, null, c, " and id = '" + sql(id) + "'");
            if (r.Length == 0) throw new Exception("Caisse introuvable : " + id);
            return r[0];
        }
    }
}

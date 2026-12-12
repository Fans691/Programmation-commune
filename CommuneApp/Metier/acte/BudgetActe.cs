using bean;

namespace acte
{
    // Recettes des actes valides (vue BUDGET_ACTE) : une ligne par commune, type d'acte, annee et mois.
    // Lecture seule (tableau de bord budget).
    public class BudgetActe : ClassMAPTable
    {
        private string id_commune;
        private string nom_commune;
        private string id_type_acte;
        private string code_type;
        private string nom_type;
        private int annee;
        private int mois;
        private int nb_acte;
        private double montant_total;

        public BudgetActe() {
            this.setNomTable("BUDGET_ACTE");
        }

        public virtual string getId_commune() { return id_commune; }
        public virtual void setId_commune(string id_commune) { this.id_commune = id_commune; }

        public virtual string getNom_commune() { return nom_commune; }
        public virtual void setNom_commune(string nom_commune) { this.nom_commune = nom_commune; }

        public virtual string getId_type_acte() { return id_type_acte; }
        public virtual void setId_type_acte(string id_type_acte) { this.id_type_acte = id_type_acte; }

        public virtual string getCode_type() { return code_type; }
        public virtual void setCode_type(string code_type) { this.code_type = code_type; }

        public virtual string getNom_type() { return nom_type; }
        public virtual void setNom_type(string nom_type) { this.nom_type = nom_type; }

        public virtual int getAnnee() { return annee; }
        public virtual void setAnnee(int annee) { this.annee = annee; }

        public virtual int getMois() { return mois; }
        public virtual void setMois(int mois) { this.mois = mois; }

        public virtual int getNb_acte() { return nb_acte; }
        public virtual void setNb_acte(int nb_acte) { this.nb_acte = nb_acte; }

        public virtual double getMontant_total() { return montant_total; }
        public virtual void setMontant_total(double montant_total) { this.montant_total = montant_total; }

        public override string getTuppleID() { return id_type_acte; }

        public override string getAttributIDName() { return "id_type_acte"; }
    }
}

using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;

namespace acte
{
    // Une entree d'argent de la commune = un acte PAYE (vue RECETTE_ACTE), au prix applique (ACTE_CIVIL.MONTANT,
    // fige a la creation). Source du tableau de bord du budget : pas de table de recettes separee. Lecture seule.
    public class RecetteActe : ClassMAPTable
    {
        private string id;
        private Date date_acte;
        private int annee;
        private int mois;
        private double montant;
        private string id_type_acte;
        private string code_type;
        private string nom_type;
        private string id_commune;
        private string nom_commune;
        private string id_fokontany;
        private string nom_fokontany;
        private string id_demandeur;
        private string nom_demandeur;
        private string id_titulaire;
        private string nom_titulaire;
        private string numero_registre;

        public RecetteActe() {
            this.setNomTable("RECETTE_ACTE");
        }

        // recettes filtrees (vides = pas de filtre) ; dates au format JJ/MM/AAAA, bornes incluses
        public static RecetteActe[] rechercher(string dateDebut, string dateFin, string idCommune, string idFokontany, string idTypeActe, Connection c) {
            return (RecetteActe[]) CGenUtil.rechercher(new RecetteActe(), null, null, c,
                    filtre(dateDebut, dateFin, idCommune, idFokontany, idTypeActe) + " order by date_acte desc, id desc");
        }

        // filtre SQL commun a RECETTE_ACTE et ACTE_CIVIL (memes colonnes) : actes non payes de la periode...
        public static string filtre(string dateDebut, string dateFin, string idCommune, string idFokontany, string idTypeActe) {
            string w = "";
            if (!vide(dateDebut)) w += " and date_acte >= TO_DATE('" + date(dateDebut) + "', 'DD/MM/YYYY')";
            if (!vide(dateFin)) w += " and date_acte <= TO_DATE('" + date(dateFin) + "', 'DD/MM/YYYY')";
            if (!vide(idCommune)) w += " and id_commune = '" + sql(idCommune) + "'";
            if (!vide(idFokontany)) w += idFokontany.Equals("HORS") ? " and id_fokontany is null" : " and id_fokontany = '" + sql(idFokontany) + "'";
            if (!vide(idTypeActe)) w += " and id_type_acte = '" + sql(idTypeActe) + "'";
            return w;
        }

        private static bool vide(string s) { return s == null || s.trim().Length == 0; }

        private static string sql(string s) { return s.Replace("'", "''"); }

        // date JJ/MM/AAAA controlee (evite toute injection dans le filtre)
        private static string date(string s) {
            DateTime d;
            if (!DateTime.TryParseExact(s.Trim(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out d)) {
                throw new Exception("Date invalide : " + s + " (format JJ/MM/AAAA)");
            }
            return d.ToString("dd/MM/yyyy");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }
        public virtual Date getDate_acte() { return date_acte; }
        public virtual void setDate_acte(Date date_acte) { this.date_acte = date_acte; }
        public virtual int getAnnee() { return annee; }
        public virtual void setAnnee(int annee) { this.annee = annee; }
        public virtual int getMois() { return mois; }
        public virtual void setMois(int mois) { this.mois = mois; }
        public virtual double getMontant() { return montant; }
        public virtual void setMontant(double montant) { this.montant = montant; }
        public virtual string getId_type_acte() { return id_type_acte; }
        public virtual void setId_type_acte(string id_type_acte) { this.id_type_acte = id_type_acte; }
        public virtual string getCode_type() { return code_type; }
        public virtual void setCode_type(string code_type) { this.code_type = code_type; }
        public virtual string getNom_type() { return nom_type; }
        public virtual void setNom_type(string nom_type) { this.nom_type = nom_type; }
        public virtual string getId_commune() { return id_commune; }
        public virtual void setId_commune(string id_commune) { this.id_commune = id_commune; }
        public virtual string getNom_commune() { return nom_commune; }
        public virtual void setNom_commune(string nom_commune) { this.nom_commune = nom_commune; }
        public virtual string getId_fokontany() { return id_fokontany; }
        public virtual void setId_fokontany(string id_fokontany) { this.id_fokontany = id_fokontany; }
        public virtual string getNom_fokontany() { return nom_fokontany; }
        public virtual void setNom_fokontany(string nom_fokontany) { this.nom_fokontany = nom_fokontany; }
        public virtual string getId_demandeur() { return id_demandeur; }
        public virtual void setId_demandeur(string id_demandeur) { this.id_demandeur = id_demandeur; }
        public virtual string getNom_demandeur() { return nom_demandeur; }
        public virtual void setNom_demandeur(string nom_demandeur) { this.nom_demandeur = nom_demandeur; }
        public virtual string getId_titulaire() { return id_titulaire; }
        public virtual void setId_titulaire(string id_titulaire) { this.id_titulaire = id_titulaire; }
        public virtual string getNom_titulaire() { return nom_titulaire; }
        public virtual void setNom_titulaire(string nom_titulaire) { this.nom_titulaire = nom_titulaire; }
        public virtual string getNumero_registre() { return numero_registre; }
        public virtual void setNumero_registre(string numero_registre) { this.numero_registre = numero_registre; }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }
    }
}

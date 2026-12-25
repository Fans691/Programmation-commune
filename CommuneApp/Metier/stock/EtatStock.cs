using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using static commerce.Outils;

namespace stock
{
    // Etat du stock d'un article dans une commune (vue STOCK_ETAT, calculee depuis les bons). Lecture seule.
    //   quantite   : entrees - sorties, ce qui est en rayon
    //   reserve    : vendu et facture, pas encore livre
    //   disponible : quantite - reserve, ce qu'on peut encore vendre
    public class EtatStock : ClassMAPTable
    {
        private string id;
        private string id_commune;
        private string nom_commune;
        private string id_article;
        private string code_article;
        private string nom_article;
        private string nom_categorie;
        private string unite;
        private double seuil_alerte;
        private double entrees;
        private double sorties;
        private double quantite;
        private double reserve;
        private double disponible;
        private double valeur;
        private string situation;

        public EtatStock() {
            this.setNomTable("STOCK_ETAT");
        }

        // etat d'un article ; null s'il n'a jamais eu de mouvement dans la commune
        public static EtatStock charger(string idCommune, string idArticle, Connection c) {
            EtatStock[] e = (EtatStock[]) CGenUtil.rechercher(new EtatStock(), null, null, c,
                    " and id_commune = '" + sql(idCommune) + "' and id_article = '" + sql(idArticle) + "'");
            return e.Length == 0 ? null : e[0];
        }

        // quantite en rayon
        public static double enStock(string idCommune, string idArticle, Connection c) {
            EtatStock e = charger(idCommune, idArticle, c);
            return e == null ? 0 : e.quantite;
        }

        // Verifie le stock APRES une operation (la vue tient deja compte de ce qui vient d'etre enregistre) : exception, donc
        // rien n'est garde, si la quantite est devenue negative, ou si reserve = vrai et que le disponible l'est.
        public static void verifier(string idCommune, string idArticle, bool reserve, Connection c) {
            EtatStock e = charger(idCommune, idArticle, c);
            if (e == null) return;
            if (e.quantite < 0) throw new Exception("Stock insuffisant pour " + e.nom_article + " : il en manque " + nombre(-e.quantite));
            if (reserve && e.disponible < 0) {
                throw new Exception("Stock insuffisant pour " + e.nom_article + " : il en manque " + nombre(-e.disponible)
                        + " (en stock : " + nombre(e.quantite) + ", vendu et à livrer : " + nombre(e.reserve) + ")");
            }
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }
        public virtual string getId_commune() { return id_commune; }
        public virtual void setId_commune(string id_commune) { this.id_commune = id_commune; }
        public virtual string getNom_commune() { return nom_commune; }
        public virtual void setNom_commune(string nom_commune) { this.nom_commune = nom_commune; }
        public virtual string getId_article() { return id_article; }
        public virtual void setId_article(string id_article) { this.id_article = id_article; }
        public virtual string getCode_article() { return code_article; }
        public virtual void setCode_article(string code_article) { this.code_article = code_article; }
        public virtual string getNom_article() { return nom_article; }
        public virtual void setNom_article(string nom_article) { this.nom_article = nom_article; }
        public virtual string getNom_categorie() { return nom_categorie; }
        public virtual void setNom_categorie(string nom_categorie) { this.nom_categorie = nom_categorie; }
        public virtual string getUnite() { return unite; }
        public virtual void setUnite(string unite) { this.unite = unite; }
        public virtual double getSeuil_alerte() { return seuil_alerte; }
        public virtual void setSeuil_alerte(double seuil_alerte) { this.seuil_alerte = seuil_alerte; }
        public virtual double getEntrees() { return entrees; }
        public virtual void setEntrees(double entrees) { this.entrees = entrees; }
        public virtual double getSorties() { return sorties; }
        public virtual void setSorties(double sorties) { this.sorties = sorties; }
        public virtual double getQuantite() { return quantite; }
        public virtual void setQuantite(double quantite) { this.quantite = quantite; }
        public virtual double getReserve() { return reserve; }
        public virtual void setReserve(double reserve) { this.reserve = reserve; }
        public virtual double getDisponible() { return disponible; }
        public virtual void setDisponible(double disponible) { this.disponible = disponible; }
        public virtual double getValeur() { return valeur; }
        public virtual void setValeur(double valeur) { this.valeur = valeur; }
        public virtual string getSituation() { return situation; }
        public virtual void setSituation(string situation) { this.situation = situation; }

        public override string getTuppleID() { return id; }
        public override string getAttributIDName() { return "id"; }
    }
}

using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using static commerce.Outils;

namespace article
{
    // Article ou service vendu et / ou achete par la commune (table ARTICLE).
    //   est_stocke    : 1 = suivi en stock (livret, ramette de papier), 0 = service (location de salle, entretien)
    //   usage_article : VENTE, ACHAT ou LES_DEUX : listes ou l'article est propose
    //   prix_vente    : prix propose a la vente ; prix_achat : dernier prix paye (mis a jour par les factures des fournisseurs)
    // Chaque ligne de document garde son propre prix : modifier l'article ne change pas les documents existants.
    public class Article : ClassMAPTable
    {
        private string id;
        private string code;
        private string libelle;
        private string id_categorie;
        private string unite;
        private int est_stocke = 1;
        private string usage_article;
        private double prix_achat;
        private double prix_vente;
        private double tva;
        private double seuil_alerte;
        private int actif = 1;
        private string description;

        public Article() {
            this.setNomTable("ARTICLE");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }
        public virtual string getCode() { return code; }
        public virtual void setCode(string code) { this.code = code; }
        public virtual string getLibelle() { return libelle; }
        public virtual void setLibelle(string libelle) { this.libelle = libelle; }
        public virtual string getId_categorie() { return id_categorie; }
        public virtual void setId_categorie(string id_categorie) { this.id_categorie = id_categorie; }
        public virtual string getUnite() { return unite; }
        public virtual void setUnite(string unite) { this.unite = unite; }
        public virtual int getEst_stocke() { return est_stocke; }
        public virtual void setEst_stocke(int est_stocke) { this.est_stocke = est_stocke; }
        public virtual string getUsage_article() { return usage_article; }
        public virtual void setUsage_article(string usage_article) { this.usage_article = usage_article; }
        public virtual double getPrix_achat() { return prix_achat; }
        public virtual void setPrix_achat(double prix_achat) { this.prix_achat = prix_achat; }
        public virtual double getPrix_vente() { return prix_vente; }
        public virtual void setPrix_vente(double prix_vente) { this.prix_vente = prix_vente; }
        public virtual double getTva() { return tva; }
        public virtual void setTva(double tva) { this.tva = tva; }
        public virtual double getSeuil_alerte() { return seuil_alerte; }
        public virtual void setSeuil_alerte(double seuil_alerte) { this.seuil_alerte = seuil_alerte; }
        public virtual int getActif() { return actif; }
        public virtual void setActif(int actif) { this.actif = actif; }
        public virtual string getDescription() { return description; }
        public virtual void setDescription(string description) { this.description = description; }

        public static Article charger(string id, Connection c) {
            if (vide(id)) throw new Exception("Choisissez un article");
            Article[] a = (Article[]) CGenUtil.rechercher(new Article(), null, null, c, " and id = '" + sql(id) + "'");
            if (a.Length == 0) throw new Exception("Article introuvable : " + id);
            return a[0];
        }

        // l'article peut-il figurer dans un nouveau document de vente / d'achat ?
        public virtual void controlerVente() { controlerUsage("ACHAT", "n'est pas vendu par la commune"); }

        public virtual void controlerAchat() { controlerUsage("VENTE", "n'est pas acheté par la commune"); }

        private void controlerUsage(string autreUsage, string refus) {
            if (actif != 1) throw new Exception(libelle + " : article retiré, il n'est plus utilisable");
            if (autreUsage.Equals(usage_article)) throw new Exception(libelle + " " + refus);
        }

        public override void controler(Connection c) { controlerArticle(c); }

        public override int updateObject(string u, Connection c) {
            // le stock d'un article deja utilise deviendrait faux
            if (charger(id, c).est_stocke != est_stocke && estUtilise(c)) {
                throw new Exception(libelle + " figure déjà dans des documents : il ne peut plus passer d'article en stock à service, ou l'inverse");
            }
            controlerArticle(c);
            return base.updateObject(u, c);
        }

        private void controlerArticle(Connection c) {
            if (vide(libelle)) throw new Exception("Le libellé de l'article est obligatoire");
            if (vide(id_categorie)) throw new Exception("Choisissez la catégorie de l'article");
            if (vide(unite)) throw new Exception("L'unité de l'article est obligatoire (pièce, kg, jour...)");
            if (!"VENTE".Equals(usage_article) && !"ACHAT".Equals(usage_article) && !"LES_DEUX".Equals(usage_article)) throw new Exception("Indiquez si l'article est vendu, acheté ou les deux");
            if (prix_achat < 0 || prix_vente < 0) throw new Exception("Un prix ne peut pas être négatif");
            if (tva < 0 || tva > 100) throw new Exception("La TVA est un pourcentage, de 0 à 100");
            if (seuil_alerte < 0) throw new Exception("Le seuil d'alerte ne peut pas être négatif");
            libelle = libelle.Trim();
            unite = unite.Trim();
            if (est_stocke != 1) { est_stocke = 0; seuil_alerte = 0; }
            if (actif != 1) actif = 0;
            // code vide : l'identifiant de l'article (ART000001)
            if (vide(code)) {
                if (vide(id)) construirePK(c);
                code = id;
            }
            code = code.Trim().ToUpper();
            Article[] doublons = (Article[]) CGenUtil.rechercher(new Article(), null, null, c,
                    " and upper(code) = '" + sql(code) + "'" + (vide(id) ? "" : " and id <> '" + sql(id) + "'"));
            if (doublons.Length > 0) throw new Exception("Le code " + code + " est déjà celui de l'article " + doublons[0].getLibelle());
        }

        // lignes de documents qui peuvent contenir un article
        private bool estUtilise(Connection c) {
            ClassMAPTable[] lignes = { new vente.FactureLigne(), new vente.CommandeLigne(), new achat.DemandeLigne(), new achat.CommandeLigne(), new achat.FactureLigne(), new stock.BonLigne() };
            foreach (ClassMAPTable l in lignes) {
                if (CGenUtil.rechercher(l, null, null, c, " and id_article = '" + sql(id) + "' and rownum = 1").Length > 0) return true;
            }
            return false;
        }

        public override void controlerDelete(Connection c) {
            if (estUtilise(c)) throw new Exception(libelle + " figure dans des documents : retirez-le (statut Retiré) au lieu de le supprimer");
        }

        public override void construirePK(Connection c) {
            this.preparePk("ART", "getseq_article");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }
        public override string getAttributIDName() { return "id"; }
        public override string getValColLibelle() { return libelle; }
    }
}

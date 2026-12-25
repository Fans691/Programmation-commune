using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using ClassFille = bean.ClassFille;
using ClassMAPTable = bean.ClassMAPTable;
using Article = article.Article;
using static commerce.Outils;

namespace commerce
{
    // Ligne d'un document (ClassFille du framework) : un article, une quantite, un prix, une remise et une TVA en %.
    // Montants en ariary entiers, calcules ici et enregistres avec la ligne : un document valide ne change plus de montant.
    // Les tables qui n'ont pas toutes ces colonnes (demande d'achat, bon de stock) ignorent les champs en trop.
    public abstract class LigneDocument : ClassFille
    {
        private string id;
        private string id_article;
        private string designation;
        private double quantite;
        private double prix_unitaire;
        private double remise;
        private double tva;
        private double montant_ht;
        private double montant_tva;
        private double montant_ttc;
        // lus seulement dans les vues _LIGNE_LIB
        private string code_article;
        private string nom_article;
        private string unite;
        private int est_stocke;
        private string nom_categorie;

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }
        public virtual string getId_article() { return id_article; }
        public virtual void setId_article(string id_article) { this.id_article = id_article; }
        public virtual string getDesignation() { return designation; }
        public virtual void setDesignation(string designation) { this.designation = designation; }
        public virtual double getQuantite() { return quantite; }
        public virtual void setQuantite(double quantite) { this.quantite = quantite; }
        public virtual double getPrix_unitaire() { return prix_unitaire; }
        public virtual void setPrix_unitaire(double prix_unitaire) { this.prix_unitaire = prix_unitaire; }
        public virtual double getRemise() { return remise; }
        public virtual void setRemise(double remise) { this.remise = remise; }
        public virtual double getTva() { return tva; }
        public virtual void setTva(double tva) { this.tva = tva; }
        public virtual double getMontant_ht() { return montant_ht; }
        public virtual void setMontant_ht(double montant_ht) { this.montant_ht = montant_ht; }
        public virtual double getMontant_tva() { return montant_tva; }
        public virtual void setMontant_tva(double montant_tva) { this.montant_tva = montant_tva; }
        public virtual double getMontant_ttc() { return montant_ttc; }
        public virtual void setMontant_ttc(double montant_ttc) { this.montant_ttc = montant_ttc; }
        public virtual string getCode_article() { return code_article; }
        public virtual void setCode_article(string code_article) { this.code_article = code_article; }
        public virtual string getNom_article() { return nom_article; }
        public virtual void setNom_article(string nom_article) { this.nom_article = nom_article; }
        public virtual string getUnite() { return unite; }
        public virtual void setUnite(string unite) { this.unite = unite; }
        public virtual int getEst_stocke() { return est_stocke; }
        public virtual void setEst_stocke(int est_stocke) { this.est_stocke = est_stocke; }
        public virtual string getNom_categorie() { return nom_categorie; }
        public virtual void setNom_categorie(string nom_categorie) { this.nom_categorie = nom_categorie; }

        public override string getTuppleID() { return id; }
        public override string getAttributIDName() { return "id"; }

        // document de la ligne : deja lie par le framework, sinon relu
        public virtual Document document(Connection c) {
            if (getMere() == null) findMere(null, c);
            return (Document) getMere();
        }

        // ligne d'un autre document reprise par celle-ci (ligne de commande facturee...) ; vide = saisie directement
        public virtual string origine() { return null; }

        // la ligne telle qu'elle est en base ; null si elle n'est pas encore enregistree
        public virtual LigneDocument relire(Connection c) {
            if (vide(id)) return null;
            object[] r = CGenUtil.rechercher((ClassMAPTable) Activator.CreateInstance(GetType()), null, null, c, " and id = '" + sql(id) + "'");
            return r.Length == 0 ? null : (LigneDocument) r[0];
        }

        // prix d'une unite, remise deduite
        public virtual double prixNet() { return (double) ((decimal) prix_unitaire * (100 - (decimal) remise) / 100); }

        // creation (createObject -> controler)
        public override void controler(Connection c) { controlerLigne(c); }

        // modification
        public override int updateObject(string u, Connection c) {
            controlerLigne(c);
            return updateToTableWithHisto(u, c);
        }

        // la suppression d'une ligne est controlee par son document
        public override void controlerDelete(Connection c) { }

        public virtual void controlerLigne(Connection c) {
            Document doc = document(c);
            Article a = Article.charger(id_article, c);
            if (vide(designation)) designation = a.getLibelle();
            // memes decimales que les colonnes : les montants sont calcules sur les valeurs enregistrees
            quantite = Math.Round(quantite, 3);
            prix_unitaire = Math.Round(prix_unitaire, 2);
            remise = Math.Round(remise, 2);
            tva = Math.Round(tva, 2);
            if (quantite < 0 || (quantite == 0 && !doc.accepteQuantiteZero())) throw new Exception(a.getLibelle() + " : la quantité doit être supérieure à 0");
            if (prix_unitaire < 0) throw new Exception(a.getLibelle() + " : le prix ne peut pas être négatif");
            if (remise < 0 || remise > 100) throw new Exception(a.getLibelle() + " : la remise est un pourcentage, de 0 à 100");
            if (tva < 0 || tva > 100) throw new Exception(a.getLibelle() + " : la TVA est un pourcentage, de 0 à 100");
            doc.controlerLigne(this, a, c);
            calculer();
        }

        // montants de la ligne : HT remise deduite, TVA, TTC
        public virtual void calculer() {
            montant_ht = arrondir((decimal) quantite * (decimal) prix_unitaire * (100 - (decimal) remise) / 100);
            montant_tva = arrondir((decimal) montant_ht * (decimal) tva / 100);
            montant_ttc = montant_ht + montant_tva;
        }
    }
}

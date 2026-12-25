using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using static commerce.Outils;

namespace article
{
    // Categorie d'articles (table ARTICLE_CATEGORIE) : regroupe les articles dans les listes et les analyses.
    public class CategorieArticle : ClassMAPTable
    {
        private string id;
        private string nom;
        private string description;

        public CategorieArticle() {
            this.setNomTable("ARTICLE_CATEGORIE");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }
        public virtual string getNom() { return nom; }
        public virtual void setNom(string nom) { this.nom = nom; }
        public virtual string getDescription() { return description; }
        public virtual void setDescription(string description) { this.description = description; }

        public override void controler(Connection c) { controlerCategorie(c); }

        public override int updateObject(string u, Connection c) {
            controlerCategorie(c);
            return base.updateObject(u, c);
        }

        private void controlerCategorie(Connection c) {
            if (vide(nom)) throw new Exception("Le nom de la catégorie est obligatoire");
            nom = nom.Trim();
            object[] doublons = CGenUtil.rechercher(new CategorieArticle(), null, null, c,
                    " and upper(nom) = upper('" + sql(nom) + "')" + (vide(id) ? "" : " and id <> '" + sql(id) + "'"));
            if (doublons.Length > 0) throw new Exception("La catégorie " + nom + " existe déjà");
        }

        public override void controlerDelete(Connection c) {
            object[] articles = CGenUtil.rechercher(new Article(), null, null, c, " and id_categorie = '" + sql(id) + "'");
            if (articles.Length > 0) throw new Exception("Cette catégorie a " + articles.Length + " article(s) : changez-les de catégorie avant de la supprimer");
        }

        public override void construirePK(Connection c) {
            this.preparePk("CAR", "getseq_article_categorie");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }
        public override string getAttributIDName() { return "id"; }
        public override string getValColLibelle() { return nom; }
    }
}

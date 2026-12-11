using bean;
using JavaCompat;

namespace affichage
{
    public class PageRechercheUpdate : PageRecherche
    {
        internal Formulaire formuLigne;
        internal string id;

        public virtual string getId()
        {
            return this.id;
        }

        public virtual void setId(string id)
        {
            this.id = id;
        }

        public virtual Formulaire getFormuLigne()
        {
            return this.formuLigne;
        }

        public virtual void setFormuLigne(Formulaire formuLigne)
        {
            this.formuLigne = formuLigne;
        }

        public virtual void creerFormuLigne(string[] tabAffiche)
        {
            this.formuLigne = new Formulaire();
            this.formuLigne.setObjet(getBase());
            this.formuLigne.makeChampFormuLigne(tabAffiche);
        }

        public PageRechercheUpdate(ClassMAPTable o, HttpServletRequest req, string[] vrt, string[] listInterval, int nbRange, string[] tabAff, string ids)
            : base(o, req, vrt, listInterval, nbRange, tabAff)
        {
            creerFormuLigne(tabAff);
            setId(ids);
        }

        public override void creerObjetPage(string[] libEnteteDefaut, string[] colSom)
        {
            base.creerObjetPage(libEnteteDefaut, colSom);
            getTableau().setIds(getId());
            getTableau().setFormu(getFormuLigne());
        }
    }
}

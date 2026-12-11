using System.Text;
using bean;
using JavaCompat;
using utilitaire;

namespace affichage
{
    public class DashCard : PageRecherche
    {
        private string icon = "broken_image";
        private string progress;
        private string recap;
        private string[] colSommeAffiche;
        private string aWhere;
        private ClassMAPTable[] data;
        private string lienPage;
        private bool avecDate;
        private int colSpan = 4;
        private bool sansRecap;

        public virtual bool isSansRecap()
        {
            return this.sansRecap;
        }

        public virtual void setSansRecap(bool sansRecap)
        {
            this.sansRecap = sansRecap;
        }

        public virtual int getColSpan()
        {
            return this.colSpan;
        }

        public virtual void setColSpan(int colSpan)
        {
            this.colSpan = colSpan;
        }

        public virtual bool isAvecDate()
        {
            return this.avecDate;
        }

        public virtual void setAvecDate(bool avecDate)
        {
            this.avecDate = avecDate;
        }

        public virtual string getLienPage()
        {
            return this.lienPage;
        }

        public virtual void setLienPage(string lienPage)
        {
            this.lienPage = lienPage;
        }

        public virtual ClassMAPTable[] getData()
        {
            return this.data;
        }

        public virtual void setData(ClassMAPTable[] data)
        {
            this.data = data;
        }

        public virtual string getaWhere()
        {
            return this.aWhere;
        }

        public virtual void setaWhere(string aWhere)
        {
            this.aWhere = aWhere;
        }

        public virtual string[] getColSommeAffiche()
        {
            return this.colSommeAffiche;
        }

        public virtual void setColSommeAffiche(string[] colSommeAffiche)
        {
            this.colSommeAffiche = colSommeAffiche;
        }

        public virtual string getRecap()
        {
            return this.recap;
        }

        public virtual void setRecap(string recap)
        {
            this.recap = recap;
        }

        public virtual string getIcon()
        {
            return this.icon;
        }

        public virtual void setIcon(string icon)
        {
            this.icon = icon;
        }

        public virtual string getProgress()
        {
            return this.progress;
        }

        public virtual void setProgress(string progress)
        {
            this.progress = progress;
        }

        public override string getHtml()
        {
            makeDashCard();
            return base.getHtml();
        }

        public virtual string makeUnitCardFooter(string libelle, string somme)
        {
            return "<div class=\"dashboard-card-row\"><span class=\"Label12pxRegular dashboard-card-label\">" + libelle + "</span><span class=\"Body12pxRegular dashboard-card-value\">" + somme + "</span></div>";
        }

        public virtual string makeDashCardFooter()
        {
            StringBuilder html = new StringBuilder("<div class=\"dashboard-card-footer\">");
            TableauRecherche recap = getTableauRecap();
            for (int i = 0; i < (getColSomme()).Length; i++)
            {
                html.append(makeUnitCardFooter(getColSommeAffiche()[i], recap.getDataDirecte()[0][i + 2]));
            }
            html.append("</div>");
            return html.toString();
        }

        public virtual string makeDashCardTitle()
        {
            if (!isSansRecap())
            {
                return "<div class=\"dashboard-card-info\"><div class=\"h520pxSemibold dashboard-card-title\">" +
                    getRecap() + "</div><div class=\"Body14pxSemiBold dashboard-card-subtitle\">" +
                    getTitre() + "</div></div>";
            }
            return "<div class=\"dashboard-card-info\"><div class=\"Body14pxSemiBold dashboard-card-subtitle-second\">" +
                getTitre() + "</div></div>";
        }

        public virtual void makeDashCard()
        {
            string html = "<div class=\"col-md-" + getColSpan() + " col-sm-6\"><div class=\"dashboard-card-wrapper\"><a href=\"" + getLienPage() + "\" class=\"dashboard-card-link\"><div class=\"box dashboard-card clickable\"><div class=\"box-body\"><div class=\"dashboard-card-header\"><div class=\"dashboard-card-content\"><div class=\"dashboard-card-avatar\"><span class=\"material-symbols-rounded\" style=\"font-size: 24px; color: var(--Text-primary);\">" + getIcon() + "</span></div>" + makeDashCardTitle() + "</div></div>" + makeDashCardFooter() + "</div></div></a></div></div>";
            setHtml(html);
        }

        public virtual void creerObjetDashCard()
        {
            creerObjetPage(getColSomme(), getColSomme());
            setLienPage(getLien() + "?but=" + getLienPage());
            setRecap(getTableauRecap().getDataDirecte()[0][1]);
            setData(getListe());
        }

        public virtual void configFormulaire()
        {
            getFormu().getChamp("daty1").setLibelle("Date Min");
            getFormu().getChamp("daty1").setDefaut(Utilitaire.dateDuJour());
            getFormu().getChamp("daty2").setLibelle("Date Max");
            getFormu().getChamp("daty2").setDefaut(Utilitaire.dateDuJour());
        }

        public DashCard() { }

        public DashCard(ClassMAPTable @base, HttpServletRequest req, string[] colSomme, string[] colSommeAffiche, bool avecDate)
            : this(@base, req, avecDate ? new string[1] : new string[0], colSomme, colSommeAffiche)
        {
            setAvecDate(avecDate);
        }

        public DashCard(ClassMAPTable @base, HttpServletRequest req, string[] critere, string[] colSomme, string[] colSommeAffiche)
            : base(@base, req, critere, critere, 4, critere, critere.Length)
        {
            if (critere.Length != 0)
            {
                configFormulaire();
            }
            setLienPage("#");
            setColSomme(colSomme);
            this.colSommeAffiche = colSommeAffiche;
        }
    }
}

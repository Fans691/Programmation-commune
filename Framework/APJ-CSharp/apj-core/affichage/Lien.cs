using JavaCompat;

namespace affichage
{
    public class Lien
    {
        private string page;
        private string nomArgument;
        private string valeurArg;
        private string html;
        private string apresLien;

        public Lien() { }

        public Lien(string p, string nomArg, string valA)
        {
            setPage(p);
            setNomArgument(nomArg);
            setValeurArg(valA);
        }

        public virtual string getHtml(string valeurAffiche)
        {
            string retour = "";
            if (valeurAffiche == null || valeurAffiche.compareToIgnoreCase("") == 0)
                valeurAffiche = getValeurArg();
            retour = "<a href=" + JString.valueOf(getPage()) + "&" + JString.valueOf(getNomArgument()) + "=" + JString.valueOf(getValeurArg()) + JString.valueOf(getApresLien()) + ">";
            retour = retour + JString.valueOf(valeurAffiche);
            retour = retour + "</a>";
            return retour;
        }

        public virtual string getPage()
        {
            return this.page;
        }

        public virtual void setPage(string page)
        {
            this.page = page;
        }

        public virtual void setNomArgument(string nomArgument)
        {
            this.nomArgument = nomArgument;
        }

        public virtual string getNomArgument()
        {
            return this.nomArgument;
        }

        public virtual void setValeurArg(string valeurArg)
        {
            this.valeurArg = valeurArg;
        }

        public virtual string getValeurArg()
        {
            return this.valeurArg;
        }

        public virtual void setHtml(string html)
        {
            this.html = html;
        }

        public virtual string getHtml()
        {
            return this.html;
        }

        public virtual void setApresLien(string apresLien)
        {
            this.apresLien = apresLien;
        }

        public virtual string getApresLien()
        {
            return this.apresLien;
        }
    }
}

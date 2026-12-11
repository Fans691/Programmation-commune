namespace affichage
{
    public class OngletOP
    {
        private string lien;
        private string rajoutLien;
        private string nom;
        private string but;
        private string classe;
        private bool _isOnePage = false;
        private string html;

        public OngletOP(string lien, string rajoutLien, string nom, string classe, string but)
        {
            this.lien = lien;
            this.rajoutLien = rajoutLien;
            this.nom = nom;
            this.classe = classe;
            this.but = but;
        }

        public OngletOP(string html)
        {
            this.html = html;
        }

        public virtual string getLien()
        {
            return this.lien;
        }

        public virtual void setLien(string lien)
        {
            this.lien = lien;
        }

        public virtual string getRajoutLien()
        {
            return this.rajoutLien;
        }

        public virtual void setRajoutLien(string rajoutLien)
        {
            this.rajoutLien = rajoutLien;
        }

        public virtual string getNom()
        {
            return this.nom;
        }

        public virtual void setNom(string nom)
        {
            this.nom = nom;
        }

        public virtual void setBut(string but)
        {
            this.but = but;
        }

        public virtual string getClasse()
        {
            return this.classe;
        }

        public virtual void setClasse(string classe)
        {
            this.classe = classe;
        }

        public virtual bool isOnePage()
        {
            return this._isOnePage;
        }

        public virtual void setOnePage(bool isOnePage)
        {
            this._isOnePage = isOnePage;
        }

        public virtual void setHtml(string html)
        {
            this.html = html;
        }

        internal virtual string getPageTarget()
        {
            return "['butjsp']";
        }

        internal virtual string getBut()
        {
            return "&but=" + this.but;
        }

        public virtual void makeHtml()
        {
            this.html = "<li class=\"" + this.classe + "\"><a class=\"btn btn-link\" onclick=\"loadPage('" + this.lien + getBut() + this.rajoutLien + "&isOnePage=" + (this._isOnePage ? 1 : 0) + "', " + getPageTarget() + ")\">" + this.nom + "</a></li>";
        }

        public virtual string getHtml()
        {
            if (this.html == null || this.html.Length == 0)
            {
                makeHtml();
            }
            return this.html;
        }
    }
}

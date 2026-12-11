namespace affichage
{
    public class Button
    {
        private string lien;
        private string rajoutLien;
        private string nom;
        private string but;
        private string butOnePage;
        private string classe;
        private bool _isOnePage = false;
        private string html;

        public Button(string lien, string rajoutLien, string nom, string classe, string but, string butOnePage)
        {
            this.lien = lien;
            this.rajoutLien = rajoutLien;
            this.nom = nom;
            this.classe = classe;
            this.but = but;
            this.butOnePage = butOnePage;
        }

        public Button(string html)
        {
            this.html = html;
        }

        public virtual void setRajoutLien(string rajoutLien)
        {
            this.rajoutLien = rajoutLien;
        }

        public virtual string getRajoutLien()
        {
            return this.rajoutLien;
        }

        public virtual void setLien(string lien)
        {
            this.lien = lien;
        }

        public virtual string getLien()
        {
            return this.lien;
        }

        public virtual void setOnePage(bool isOnePage)
        {
            this._isOnePage = isOnePage;
        }

        public virtual bool isOnePage()
        {
            return this._isOnePage;
        }

        public virtual void setNom(string nom)
        {
            this.nom = nom;
        }

        public virtual string getNom()
        {
            return this.nom;
        }

        public virtual void setHtml(string html)
        {
            this.html = html;
        }

        internal virtual string getTarifTarget()
        {
            return "['butjsp']";
        }

        internal virtual string getBut()
        {
            if (this._isOnePage && this.butOnePage != null && this.butOnePage.Length != 0)
                return "&bute=" + this.butOnePage;
            if (this.but != null && this.but.Length != 0)
            {
                return "&bute=" + this.but;
            }
            return "";
        }

        public virtual void makeHtml()
        {
            if (this._isOnePage == true)
            {
                this.html = "<a href=\"#\"><button class=\"" + this.classe + "\" style=\"margin-right: 10px\" onclick=\"loadTarifGet(event, '" + this.rajoutLien + getBut() + "', " + getTarifTarget() + ", '&isOnePage=" + (this._isOnePage ? 1 : 0) + "')\">" + this.nom + "</button></a>";
            }
            else
            {
                this.html = "<a href=\"" + this.lien + this.rajoutLien + getBut() + "\" style=\"margin-right: 10px\"><button class=\"" + this.classe + "\">" + this.nom + "</button></a>";
            }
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

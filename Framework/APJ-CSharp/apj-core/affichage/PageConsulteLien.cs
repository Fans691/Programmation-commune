namespace affichage
{
    public class PageConsulteLien
    {
        private string lien;
        private string queryString;

        public PageConsulteLien() { }

        public PageConsulteLien(string lien, string queryString)
        {
            setLien(lien);
            setQueryString(queryString);
        }

        public virtual string getLien()
        {
            return this.lien;
        }

        public virtual void setLien(string lien)
        {
            this.lien = lien;
        }

        public virtual string getQueryString()
        {
            return this.queryString;
        }

        public virtual void setQueryString(string queryString)
        {
            this.queryString = queryString;
        }
    }
}

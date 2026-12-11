using bean;
using JavaCompat;
using user;

namespace affichage
{
    public class PageInsertPopup : PageInsert
    {
        protected internal new string champReturn;
        protected internal new string champUrl;

        public override string getChampReturn()
        {
            return this.champReturn;
        }

        public override void setChampReturn(string champReturn)
        {
            this.champReturn = champReturn;
        }

        public override string getChampUrl()
        {
            return this.champUrl;
        }

        public override void setChampUrl(string champUrl)
        {
            this.champUrl = champUrl;
        }

        public PageInsertPopup(ClassMAPTable o, HttpServletRequest req, UserEJB u) : base(o, req, u)
        {
        }

        public override void makeFormulaire()
        {
            base.makeFormulaire();
            setChampReturn(getReq().getParameter("champReturn"));
            setChampUrl(getReq().getParameter("champUrl"));
        }

        public override string getHtmlAddOnPopup()
        {
            string rep = "";
            rep = rep + "<input type=\"hidden\" name=\"champReturn\" value=\"" + this.champReturn + "\" />";
            rep = rep + "<input type=\"hidden\" name=\"champUrl\" value=\"" + this.champUrl + "\" />";
            rep = rep + "<input type=\"hidden\" name=\"rajoutLien\" value=\"champReturn-champUrl" + getRajoutLienAPartirChampUrl() + "\" />";
            return rep;
        }

        private string getRajoutLienAPartirChampUrl()
        {
            string[] champs = this.champUrl.split(";");
            if (champs[0].compareToIgnoreCase(champs[1]) != 0)
            {
                return "-" + champs[1];
            }
            return "";
        }
    }
}

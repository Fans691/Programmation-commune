using bean;
using JavaCompat;

namespace affichage
{
    public class ListeMultiple : Liste
    {
        private string javascript;

        public ListeMultiple(string nom, ClassMAPTable type, string colAff, string colVal)
        {
            setNom(nom);
            setSingleton(type);
            setColAffiche(colAff);
            setColValeur(colVal);
        }

        public ListeMultiple(string nom, string ajax, ClassMAPTable type, string colAff, string colVal)
        {
            setNom(nom);
            setSingleton(type);
            setColAffiche(colAff);
            setColValeur(colVal);
            setJavascript(ajax);
        }

        public virtual string getJavascript()
        {
            return this.javascript;
        }

        public virtual void setJavascript(string javascript)
        {
            this.javascript = javascript;
        }

        public override void makeHtml()
        {
            string temp = "";
            temp = "<select name=" + getNom() + " class=" + getCss() + " id=" + getNom() + " " + JString.valueOf(getJavascript()) + " " + getAutre() + "multiple=\"multiple\">";
            if (getBase() == null || (getBase()).Length == 0)
            {
                if (getValeurBrute() != null && (getValeurBrute()).Length > 0)
                {
                    temp = makeHtmlValeur(temp);
                }
            }
            else
            {
                for (int i = 0; i < (getBase()).Length; i++)
                {
                    string champValeur = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColValeur()));
                    string champAffiche = JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase()[i], getColAffiche()));
                    string selected = "";
                    if ((getValeur() == null || getValeur().compareToIgnoreCase("") == 0) && getDefaultSelected() != null)
                    {
                        if (champValeur.compareToIgnoreCase(getDefaultSelected()) == 0) selected = "selected";
                    }
                    else if (champValeur.compareToIgnoreCase(getValeur()) == 0)
                    {
                        selected = "selected";
                    }
                    temp = temp + "<option value='" + champValeur + "' " + selected + ">" + champAffiche + "</option>";
                }
            }
            temp = temp + "</select>";
            setHtml(temp);
        }
    }
}

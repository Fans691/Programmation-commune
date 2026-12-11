using JavaCompat;
using utilitaire;

namespace affichage
{
    public class ChampDate : Champ
    {
        private readonly string MODEUPDATE = "UPDATE";
        private string mode = "";

        public ChampDate() { }

        public ChampDate(string nom) : base(nom)
        {
        }

        public ChampDate(string nom, string mode) : base(nom)
        {
            this.mode = mode;
        }

        public override void makeHtml()
        {
            string temp = "";
            string val = getValeur();
            if (this.mode.compareToIgnoreCase("UPDATE") == 0)
            {
                val = Utilitaire.convertDatyFormtoRealDatyFormat(getValeur());
            }
            else if (getValeur() == null || getValeur().compareToIgnoreCase("") == 0)
            {
                val = Utilitaire.dateDuJour();
            }
            if (!getVisible())
            {
                temp = "<input data-type='date' name=" + getNom() + " type='hidden' class=" + getCss() + "  id=" + getNom() + " value='" + val + "' onmouseover=\"datepicker('" + getNom() + "')\" " + getAutre() + ">";
            }
            else if (getIsDateHeure())
            {
                temp = "<input data-type='date' name=" + getNom() + " type='datetime-local' class='" + getCss() + "'  id=" + getNom() + " value='" + val + "'  " + getAutre() + ">";
            }
            else
            {
                temp = "<input data-type='date' name=" + getNom() + " type=" + getType() + " class='" + getCss() + " datepicker'  id=" + getNom() + " value='" + val + "'  " + getAutre() + ">";
            }
            setHtml(temp);
        }
    }
}

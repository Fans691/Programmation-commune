using JavaCompat;
using utilitaire;

namespace affichage
{
    public class ChampCalcul : Champ
    {
        public ChampCalcul() { }

        public ChampCalcul(string nom) : base(nom)
        {
        }

        public override void makeHtml()
        {
            string temp = "";
            if (!getVisible())
            {
                temp = "<input data-type='nombre' name=" + getNom() + " type='hidden' class=" + getCss() + "  id=" + getNom() + " value='" + Utilitaire.doubleWithoutExponential(Utilitaire.stringToDouble(getValeur()), getFormulaire().getObjet().getNombreApresVirgule()) + "' onblur=\"calculer('" + getNom() + "')\" " + getAutre() + ">";
            }
            else
            {
                string nb = "";
                Pattern pattern = Pattern.compile(".*_(\\d+)$");
                Matcher matcher = pattern.matcher(getNom());
                if (matcher.matches())
                {
                    string number = matcher.group(1);
                    nb = number;
                }
                temp = "<input data-type='nombre' name=" + getNom() + " type=" + getType() + " class=" + getCss() + "  id=" + getNom() + " value='" + Utilitaire.doubleWithoutExponential(Utilitaire.stringToDouble(getValeur()), getFormulaire().getObjet().getNombreApresVirgule()) + "' onblur=\"calculer('" + getNom() + "')\" oninput=\"if(this.value !== '') { synchro(this,checkbox" + nb + ".id) }\"" + getAutre() + ">";
            }
            setHtml(temp);
        }
    }
}

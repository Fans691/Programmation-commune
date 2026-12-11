using JavaCompat;

namespace affichage
{
    public class ChampAutocomplete : Champ
    {
        private string idsuggestion;
        private string idliste;
        private string colonne;
        private string nomclasse;
        private string javascript;

        public ChampAutocomplete(string nom, string colonne, string nomclasse)
        {
            setNom(nom);
            setIdSuggestion("sugg" + nom);
            setIdListe("liste" + nom);
            setColonne(colonne);
            setNomClasse(nomclasse);
            string javascript = "onkeyup=\"showSuggestion(";
            javascript = javascript + "'" + nom + "', ";
            javascript = javascript + "'" + colonne + "',";
            javascript = javascript + "'" + nomclasse + "'";
            javascript = javascript + ")\"";
            javascript = javascript + " onkeypress=\"moveToList(event, 'liste" + nom + "')\"";
            setJavascript(javascript);
        }

        public ChampAutocomplete(string nom, string javascript, string idsuggestion, string idliste, string colonne, string nomclasse)
        {
            setNom(nom);
            setJavascript(javascript);
            setIdSuggestion(idsuggestion);
            setIdListe(idliste);
            setColonne(colonne);
            setNomClasse(nomclasse);
        }

        public virtual string getIdSuggestion()
        {
            return this.idsuggestion;
        }

        public virtual string getIdListe()
        {
            return this.idliste;
        }

        public virtual string getColonne()
        {
            return this.colonne;
        }

        public virtual string getNomClasse()
        {
            return this.nomclasse;
        }

        public virtual string getJavascript()
        {
            return this.javascript;
        }

        public virtual void setIdSuggestion(string idsuggestion)
        {
            this.idsuggestion = idsuggestion;
        }

        public virtual void setIdListe(string idliste)
        {
            this.idliste = idliste;
        }

        public virtual void setColonne(string colonne)
        {
            this.colonne = colonne;
        }

        public virtual void setNomClasse(string nomclasse)
        {
            this.nomclasse = nomclasse;
        }

        public virtual void setJavascript(string javascript)
        {
            this.javascript = javascript;
        }

        public override void makeHtml()
        {
            string temp = "";
            if (getType().compareTo(constante.ConstanteAffichage.textarea) == 0)
            {
                temp = "<textarea data-type='String name=" + getNom() + " class=" + getCss() + "id=" + getNom() + "maxlength=" + getTaille() + " " + getJavascript() + " " + getAutre() + ">" + getValeur() + "</textarea>";
            }
            else
            {
                temp = "<input data-type='String name=" + getNom() + " type=" + getType() + " class=" + getCss() + "  id=" + getNom() + " value=\"" + getValeur() + "\" " + getJavascript() + " " + getAutre() + ">";
            }
            temp = temp + "<div id=\"" + getIdSuggestion() + "\"></div>";
            setHtml(temp);
        }

        public static string makeSelectionEvent(string idchamp)
        {
            string javascript = "onclick=\"selection(";
            javascript = javascript + "'" + idchamp + "'";
            javascript = javascript + ")\"";
            javascript = javascript + "onkeydown=\"selectionEnter(event, '" + idchamp + "')\"";
            return javascript;
        }
    }
}

using System.Collections.Generic;
using JavaCompat;

namespace affichage
{
    public class Onglet
    {
        private string defaut;
        private IDictionary<string, string> listeNumero = new Dictionary<string, string>();
        private IDictionary<string, string> listePage = new Dictionary<string, string>();
        private string dossier = "inc";

        public virtual string getCurrentPage(string param)
        {
            string tab = "";
            if (this.listePage.get(param) != null)
            {
                tab = param;
            }
            else if (this.listeNumero.get(param) != null)
            {
                tab = this.listeNumero.get(param);
            }
            else
            {
                tab = getDefaut();
            }
            this.listePage.put(tab, "active");
            return getDossier() + "/" + tab + ".jsp";
        }

        public Onglet(string defaut)
        {
            setDefaut(defaut);
        }

        public virtual string getDefaut()
        {
            return this.defaut;
        }

        public virtual void setDefaut(string defaut)
        {
            this.defaut = defaut;
        }

        public virtual IDictionary<string, string> getListeNumero()
        {
            return this.listeNumero;
        }

        public virtual void setListeNumero(IDictionary<string, string> listeNumero)
        {
            this.listeNumero = listeNumero;
        }

        public virtual IDictionary<string, string> getListePage()
        {
            return this.listePage;
        }

        public virtual void setListePage(IDictionary<string, string> listePage)
        {
            this.listePage = listePage;
        }

        public virtual string getDossier()
        {
            return this.dossier;
        }

        public virtual void setDossier(string dossier)
        {
            this.dossier = dossier;
        }
    }
}

using JavaCompat;

namespace affichage
{
    public class ListeAffichage
    {
        internal HttpServletRequest request;
        private string[] listeFiltre;
        private string[] valeurFiltre;
        private int nbFiltre;

        public ListeAffichage(HttpServletRequest req, string[] listeF)
        {
            this.request = req;
            setListeFiltre(listeF);
        }

        public virtual string[] getListeFiltre()
        {
            return this.listeFiltre;
        }

        public virtual void setListeFiltre(string[] listeFiltre)
        {
            this.listeFiltre = listeFiltre;
        }

        public virtual void setValeurFiltre(string[] valeurFiltre)
        {
            this.valeurFiltre = valeurFiltre;
        }

        public virtual string[] getValeurFiltre()
        {
            return this.valeurFiltre;
        }

        public virtual void setNbFiltre(int nbFiltre)
        {
            this.nbFiltre = nbFiltre;
        }

        public virtual int getNbFiltre()
        {
            return this.nbFiltre;
        }

        public virtual void getValeur()
        {
            for (int i = 0; i < this.listeFiltre.Length; i++)
            {
                string temp = this.request.getParameter(this.listeFiltre[i]);
                if (temp != null && temp.compareToIgnoreCase("") != 0)
                    this.valeurFiltre[i] = temp;
            }
        }
    }
}

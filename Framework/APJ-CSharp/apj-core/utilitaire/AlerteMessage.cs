using JavaCompat;

namespace utilitaire
{
    public class AlerteMessage
    {
        private string id;
        private Date daty;
        private string message;
        private string objet;
        private string lieu;
        private string remarque;
        private int etat;

        public string getId()
        {
            return this.id;
        }

        public void setId(string id)
        {
            this.id = id;
        }

        public Date getDaty()
        {
            return this.daty;
        }

        public void setDaty(Date daty)
        {
            this.daty = daty;
        }

        public string getMessage()
        {
            return this.message;
        }

        public void setMessage(string message)
        {
            this.message = message;
        }

        public string getObjet()
        {
            return this.objet;
        }

        public void setObjet(string objet)
        {
            this.objet = objet;
        }

        public string getLieu()
        {
            return this.lieu;
        }

        public void setLieu(string lieu)
        {
            this.lieu = lieu;
        }

        public string getRemarque()
        {
            return this.remarque;
        }

        public void setRemarque(string remarque)
        {
            this.remarque = remarque;
        }

        public int getEtat()
        {
            return this.etat;
        }

        public void setEtat(int etat)
        {
            this.etat = etat;
        }
    }
}

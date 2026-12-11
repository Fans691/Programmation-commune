namespace bean
{
    public class ValeurCroises
    {
        internal double valeur;
        internal string lien;
        internal double[] listeVal;

        public virtual double[] getListeVal()
        {
            return this.listeVal;
        }

        public virtual void setListeVal(double[] listeVal)
        {
            this.listeVal = listeVal;
        }

        public virtual double getValeur()
        {
            return this.valeur;
        }

        public virtual void setValeur(double valeur)
        {
            this.valeur = valeur;
        }

        public virtual string getLien()
        {
            return this.lien;
        }

        public virtual void setLien(string lien)
        {
            this.lien = lien;
        }

        public ValeurCroises(double val, string lie)
        {
            setValeur(val);
            setLien(lie);
        }

        public ValeurCroises(double[] val, string lie)
        {
            setListeVal(val);
            if (val.Length >= 1) setValeur(val[0]);
            setLien(lie);
        }
    }
}

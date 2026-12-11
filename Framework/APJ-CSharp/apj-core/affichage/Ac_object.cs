namespace affichage
{
    public class Ac_object
    {
        private object valeur;
        private object affiche;

        public virtual object getValeur()
        {
            return this.valeur;
        }

        public virtual void setValeur(object valeur)
        {
            this.valeur = valeur;
        }

        public virtual object getAffiche()
        {
            return this.affiche;
        }

        public virtual void setAffiche(object affiche)
        {
            this.affiche = affiche;
        }

        public Ac_object(object valeur, object affiche)
        {
            setValeur(valeur);
            setAffiche(affiche);
        }

        public Ac_object() { }
    }
}

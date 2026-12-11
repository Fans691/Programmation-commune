namespace bean
{
    public abstract class FicheAnnee : ClassUser
    {
        internal int annee;

        public virtual int getAnnee()
        {
            return this.annee;
        }

        public virtual void setAnnee(int annee)
        {
            this.annee = annee;
        }
    }
}

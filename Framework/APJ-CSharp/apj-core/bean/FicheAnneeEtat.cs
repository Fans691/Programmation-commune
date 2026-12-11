using utilitaire;

namespace bean
{
    public abstract class FicheAnneeEtat : ClassUser
    {
        internal int etat = 1;
        internal int annee;

        public virtual int getAnnee()
        {
            return this.annee;
        }

        public virtual void setAnnee(int annee)
        {
            this.annee = annee;
        }

        public virtual int getEtat()
        {
            return this.etat;
        }

        public virtual void setEtat(int etat)
        {
            this.etat = etat;
        }

        public virtual string getEtatText(int value)
        {
            return chaineEtat(value);
        }

        public virtual string chaineEtat(int value)
        {
            if (value == ConstanteEtat.getEtatCreer())
            {
                return "<b style='color:lightskyblue'>CR&Eacute;&Eacute;(E)</b>";
            }
            if (value == ConstanteEtat.getEtatValider())
            {
                return "<b style='color:green'>VIS&Eacute;(E)</b>";
            }
            if (value == ConstanteEtat.getEtatAnnuler())
            {
                return "<b style='color:orange'>ANNUL&Eacute;(E)</b>";
            }
            if (value == ConstanteEtat.getEtatCloture())
            {
                return "<b style='color:orange'>CLOTUR&Eacute;(E)</b>";
            }
            if (value == ConstanteEtat.getConstanteEtatFinaliser())
            {
                return "<b style='color:orange'>CR&Eacute;&Eacute;(E)</b>";
            }
            return null;
        }
    }
}

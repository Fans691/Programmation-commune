using System.Collections.Generic;
using JavaCompat;

namespace bean
{
    public class LigneCroises
    {
        internal List<ValeurCroises> ligne = new List<ValeurCroises>();

        public virtual List<ValeurCroises> getLigne()
        {
            return this.ligne;
        }

        public virtual void setLigne(List<ValeurCroises> ligne)
        {
            this.ligne = ligne;
        }

        public virtual void ajouter(ValeurCroises v)
        {
            getLigne().add(v);
        }

        public LigneCroises(double c, string lien)
        {
            this.ligne.add(new ValeurCroises(c, lien));
        }
    }
}

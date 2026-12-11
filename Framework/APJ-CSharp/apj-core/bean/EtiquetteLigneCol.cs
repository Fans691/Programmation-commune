using System.Collections.Generic;
using JavaCompat;

namespace bean
{
    public class EtiquetteLigneCol
    {
        internal List<ValeurEtiquette> ligne = new List<ValeurEtiquette>();

        public virtual List<ValeurEtiquette> getLigne()
        {
            return this.ligne;
        }

        public virtual void setLigne(List<ValeurEtiquette> ligne)
        {
            this.ligne = ligne;
        }

        public EtiquetteLigneCol() { }

        public EtiquetteLigneCol(ValeurEtiquette v)
        {
            getLigne().add(v);
        }

        public virtual void ajouter(ClassMAPTable c) { }

        public virtual bool comparer(EtiquetteLigneCol autre)
        {
            int i = 0;
            foreach (ValeurEtiquette valLigne in this.ligne)
            {
                ValeurEtiquette valAutre = autre.getLigne().get(i);
                if (valAutre.getValeur().compareToIgnoreCase(valLigne.getValeur()) != 0) return false;
                i++;
            }
            return true;
        }
    }
}

using System.Reflection;

namespace bean
{
    public class ResultatEtSomme
    {
        internal object[] resultat;
        private double[] sommeEtNombre;

        public ResultatEtSomme() { }

        public ResultatEtSomme(object[] r, double[] rn)
        {
            setResultat(r);
            setSommeEtNombre(rn);
        }

        public ResultatEtSomme(object[] r)
        {
            setResultat(r);
        }

        public virtual object[] getResultat()
        {
            return this.resultat;
        }

        public virtual double[] getSommeEtNombre()
        {
            return this.sommeEtNombre;
        }

        public virtual void setResultat(object[] resultat)
        {
            this.resultat = resultat;
        }

        public virtual void setSommeEtNombre(double[] sommeEtNombre)
        {
            this.sommeEtNombre = sommeEtNombre;
        }

        public virtual void initialise(string[] colSomme)
        {
            this.resultat = (object[])new ClassMAPTable[0];
            if (colSomme == null)
            {
                this.sommeEtNombre = new double[1];
                this.sommeEtNombre[0] = 0.0D;
            }
            else
            {
                this.sommeEtNombre = new double[colSomme.Length + 1];
                for (int i = 0; i < colSomme.Length; i++)
                {
                    this.sommeEtNombre[i] = 0.0D;
                }
                this.sommeEtNombre[colSomme.Length] = 0.0D;
            }
        }

        public virtual void cacher(string nomChamp)
        {
            if (this.resultat.Length == 0)
                return;
            ClassMAPTable[] eq = (ClassMAPTable[])this.resultat;
            FieldInfo attr = eq[0].getFieldByName(nomChamp);
            if (attr == null)
                return;
            for (int i = 0; i < eq.Length; i++)
            {
                CGenUtil.setValChamp(eq[i], attr, (object)0);
            }
            for (int j = 0; j < this.sommeEtNombre.Length; j++)
            {
                this.sommeEtNombre[j] = 0.0D;
            }
        }

        public virtual void cacherMontant()
        {
            cacher("montant");
        }
    }
}

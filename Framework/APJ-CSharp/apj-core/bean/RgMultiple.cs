using JavaCompat;

namespace bean
{
    public class RgMultiple : ClassMAPTable
    {
        private string[] colonneGroupe;
        private double[] sommeGroupe;
        private int nombre;

        public RgMultiple() { }

        public RgMultiple(string[] col, double[] s, int nb)
        {
            setColonneGroupe(col);
            setSommeGroupe(s);
            setNombre(nb);
        }

        public override string getAttributIDName()
        {
            throw new UnsupportedOperationException("Method getAttributIDName() not yet implemented.");
        }

        public override string getTuppleID()
        {
            throw new UnsupportedOperationException("Method getTuppleID() not yet implemented.");
        }

        public virtual void setColonneGroupe(string[] colonneGroupe)
        {
            this.colonneGroupe = colonneGroupe;
        }

        public virtual string[] getColonneGroupe()
        {
            return this.colonneGroupe;
        }

        public virtual void setSommeGroupe(double[] sommeGroupe)
        {
            this.sommeGroupe = sommeGroupe;
        }

        public virtual double[] getSommeGroupe()
        {
            return this.sommeGroupe;
        }

        public virtual void setNombre(int nombre)
        {
            this.nombre = nombre;
        }

        public virtual int getNombre()
        {
            return this.nombre;
        }
    }
}

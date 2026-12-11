using JavaCompat;

namespace bean
{
    public class ResultatGroupe : ClassMAPTable
    {
        private string nomColonne;
        private double somme;
        private double nombre;

        public ResultatGroupe() { }

        public ResultatGroupe(string nomCol, double som, double nb)
        {
            setNomColonne(nomCol);
            setSomme(som);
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

        public virtual void setNomColonne(string nomColonne)
        {
            this.nomColonne = nomColonne;
        }

        public virtual string getNomColonne()
        {
            return this.nomColonne;
        }

        public virtual void setSomme(double somme)
        {
            this.somme = somme;
        }

        public virtual double getSomme()
        {
            return this.somme;
        }

        public virtual void setNombre(double nombre)
        {
            this.nombre = nombre;
        }

        public virtual double getNombre()
        {
            return this.nombre;
        }
    }
}

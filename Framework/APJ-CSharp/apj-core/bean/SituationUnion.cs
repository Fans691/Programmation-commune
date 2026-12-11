namespace bean
{
    public class SituationUnion : ClassMAPTable
    {
        private string id;
        private double montant;
        private double montantMap;
        private int nombreMap;

        public override string getAttributIDName()
        {
            return "id";
        }

        public override string getTuppleID()
        {
            return this.id;
        }

        public virtual void setId(string id)
        {
            this.id = id;
        }

        public virtual string getId()
        {
            return this.id;
        }

        public virtual void setMontant(double montant)
        {
            this.montant = montant;
        }

        public virtual double getMontant()
        {
            return this.montant;
        }

        public virtual void setMontantMap(double montantMap)
        {
            this.montantMap = montantMap;
        }

        public virtual double getMontantMap()
        {
            return this.montantMap;
        }

        public virtual void setNombreMap(int nombreMap)
        {
            this.nombreMap = nombreMap;
        }

        public virtual int getNombreMap()
        {
            return this.nombreMap;
        }
    }
}

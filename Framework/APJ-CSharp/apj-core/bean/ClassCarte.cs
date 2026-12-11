namespace bean
{
    public abstract class ClassCarte : ClassMAPTable
    {
        internal double lattitude;
        internal double longitude;

        public virtual double getLattitude()
        {
            return this.lattitude;
        }

        public virtual void setLattitude(double lattitude)
        {
            this.lattitude = lattitude;
        }

        public virtual double getLongitude()
        {
            return this.longitude;
        }

        public virtual void setLongitude(double longitude)
        {
            this.longitude = longitude;
        }
    }
}

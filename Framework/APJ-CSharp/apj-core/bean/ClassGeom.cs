using JavaCompat;

namespace bean
{
    public abstract class ClassGeom : ClassEtat
    {
        private PGgeometry geom;

        public virtual PGgeometry getGeom()
        {
            return this.geom;
        }

        public virtual void setGeom(PGgeometry geom)
        {
            this.geom = geom;
        }
    }
}

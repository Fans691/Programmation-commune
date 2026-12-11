using JavaCompat;

namespace bean
{
    public abstract class ClassUser : ClassMAPTable
    {
        private string iduser;
        private string idverif;
        private string idrempli;
        private Date dateverif;
        private Date daterempli;
        private Date datesaisie;
        private string direction;
        internal string service;

        public virtual string getDirection()
        {
            return this.direction;
        }

        public virtual Date getDatesaisie()
        {
            return this.datesaisie;
        }

        public virtual void setDatesaisie(Date datesaisie)
        {
            this.datesaisie = datesaisie;
        }

        public virtual void setDirection(string direction)
        {
            this.direction = direction;
        }

        public virtual string getService()
        {
            return this.service;
        }

        public virtual void setService(string service)
        {
            this.service = service;
        }

        public virtual string getIduser()
        {
            return this.iduser;
        }

        public virtual void setIduser(string iduser)
        {
            this.iduser = iduser;
        }

        public virtual string getIdverif()
        {
            return this.idverif;
        }

        public virtual void setIdverif(string idverif)
        {
            this.idverif = idverif;
        }

        public virtual string getIdrempli()
        {
            return this.idrempli;
        }

        public virtual void setIdrempli(string idrempli)
        {
            this.idrempli = idrempli;
        }

        public virtual Date getDateverif()
        {
            return this.dateverif;
        }

        public virtual void setDateverif(Date dateverification)
        {
            this.dateverif = dateverification;
        }

        public virtual Date getDaterempli()
        {
            return this.daterempli;
        }

        public virtual void setDaterempli(Date dateremplissage)
        {
            this.daterempli = dateremplissage;
        }
    }
}

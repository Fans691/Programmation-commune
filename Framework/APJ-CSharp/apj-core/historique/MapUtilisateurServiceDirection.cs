using System;
using JavaCompat;

namespace historique
{
    public class MapUtilisateurServiceDirection : MapUtilisateur
    {
        internal string service;
        internal string direction;

        public MapUtilisateurServiceDirection(int refus, string loginus, string pwdus, string nomus, string adrus, string telus, string idrol, string service, string direction)
            : base(refus, loginus, pwdus, nomus, adrus, telus, idrol)
        {
            setService(service);
            setDirection(direction);
        }

        public MapUtilisateurServiceDirection()
        {
            setNomTable("utilisateurrole");
        }

        public virtual string getService()
        {
            return this.service;
        }

        public virtual void setService(string service)
        {
            this.service = service;
        }

        public virtual string getDirection()
        {
            return this.direction;
        }

        public virtual void setDirection(string direction)
        {
            this.direction = direction;
        }

        public override string getTuppleID()
        {
            return JString.valueOf(getRefuser());
        }
    }
}

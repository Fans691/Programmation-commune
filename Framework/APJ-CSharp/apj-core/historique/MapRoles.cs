using System;
using bean;

namespace historique
{
    [Serializable]
    public class MapRoles : ClassMAPTable
    {
        public string idrole;
        public string descrole;
        public int rang;

        public MapRoles()
        {
            setNomTable("roles");
        }

        public MapRoles(string descRole, string idRole)
        {
            this.descrole = descRole;
            this.idrole = idRole;
            setNomTable("roles");
        }

        public MapRoles(string descRole, string idRole, int rang)
        {
            this.descrole = descRole;
            this.idrole = idRole;
            setRang(rang);
            setNomTable("roles");
        }

        public override string getAttributIDName()
        {
            return "idrole";
        }

        public override string getTuppleID()
        {
            return this.idrole;
        }

        public virtual int getRang()
        {
            return this.rang;
        }

        public virtual void setRang(int rang)
        {
            this.rang = rang;
        }

        public virtual string getDescrole()
        {
            return this.descrole;
        }

        public virtual void setDescrole(string descrole)
        {
            this.descrole = descrole;
        }

        public virtual void setIdrole(string idrole)
        {
            this.idrole = idrole;
        }

        public virtual string getIdrole()
        {
            return this.idrole;
        }
    }
}

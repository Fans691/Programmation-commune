using System;
using bean;
using JavaCompat;
using utilisateur;
using utilitaire;

namespace historique
{
    [Serializable]
    public class MapUtilisateur : ClassMAPTable
    {
        private string loginuser;
        private string pwduser;
        private string idrole;
        private string nomuser;
        private string adruser;
        private string teluser;
        private int refuser;
        private int rang;
        internal MapRoles role;

        public virtual void setRole(MapRoles role)
        {
            this.role = role;
        }

        public virtual int getRang()
        {
            return this.rang;
        }

        public virtual void setRang(int rang)
        {
            this.rang = rang;
        }

        public MapUtilisateur()
        {
            setNomTable("utilisateur");
        }

        public MapUtilisateur(int refus, string loginus, string pwdus, string nomus, string adrus, string telus, string idrol)
        {
            setRefuser(refus);
            setLoginuser(loginus);
            setPwduser(pwdus);
            setNomuser(nomus);
            setAdruser(adrus);
            setTeluser(telus);
            setIdrole(idrol);
            setNomTable("utilisateur");
        }

        public MapUtilisateur(string refus, string loginus, string pwdus, string nomus, string adrus, string telus, string idrol)
        {
            setRefuser(Integer.valueOf(refus));
            setLoginuser(loginus);
            setPwduser(pwdus);
            setNomuser(nomus);
            setAdruser(adrus);
            setTeluser(telus);
            setIdrole(idrol);
            setNomTable("utilisateur");
        }

        public MapUtilisateur(string loginus, string pwdus, string nomus, string adrus, string telus, string idrol)
        {
            setNomTable("utilisateur");
            setRefuser(Utilitaire.getMaxSeq("getsequtilisateur"));
            setLoginuser(loginus);
            setPwduser(pwdus);
            setNomuser(nomus);
            setAdruser(adrus);
            setTeluser(telus);
            setIdrole(idrol);
            setNomTable("utilisateur");
        }

        public override string getAttributIDName()
        {
            return "refuser";
        }

        public override string getTuppleID()
        {
            return JString.valueOf(this.refuser);
        }

        public MapUtilisateur(string loginuser, string pwduser)
        {
            this.loginuser = loginuser;
            this.pwduser = pwduser;
            setNomTable("utilisateur");
            setNombreChamp(7);
        }

        public virtual MapRoles getRole()
        {
            return this.role;
        }

        public virtual ActionRole[] getActionRoles(Connection c)
        {
            string aWhere = " and utilisateur = '" + getTuppleID() + "' or (direction='" + getAdruser() + "' and utilisateur is null )";
            aWhere = aWhere + " or (roleminimum<='" + getRang() + "' and utilisateur is null and direction is null)";
            return (ActionRole[])CGenUtil.rechercher((ClassMAPTable)new ActionRole(), null, null, c, aWhere);
        }

        public virtual string getEtat()
        {
            AnnulationUtilisateurUtil au = new AnnulationUtilisateurUtil();
            if ((au.rechercher(2, getTuppleID())).Length > 0)
            {
                return "activer";
            }
            return "desactiver";
        }

        public virtual bool isSuperUser()
        {
            if (getIdrole().compareToIgnoreCase("dg") == 0 || getIdrole().compareToIgnoreCase("controle") == 0)
            {
                return true;
            }
            return false;
        }

        public virtual string getLoginuser()
        {
            return this.loginuser;
        }

        public virtual void setLoginuser(string loginuser)
        {
            this.loginuser = loginuser;
        }

        public virtual string getPwduser()
        {
            return this.pwduser;
        }

        public virtual void setPwduser(string pwduser)
        {
            if (getMode().equals("modif") && (pwduser == null || pwduser.compareToIgnoreCase("") == 0))
            {
                throw new Exception("Mots de passe invalide");
            }
            this.pwduser = pwduser;
        }

        public virtual string getIdrole()
        {
            return this.idrole;
        }

        public virtual void setIdrole(string idrole)
        {
            this.idrole = idrole;
        }

        public virtual string getNomuser()
        {
            return this.nomuser;
        }

        public virtual void setNomuser(string nomuser)
        {
            this.nomuser = nomuser;
        }

        public virtual string getAdruser()
        {
            return this.adruser;
        }

        public virtual void setAdruser(string adruser)
        {
            this.adruser = adruser;
        }

        public virtual string getTeluser()
        {
            return this.teluser;
        }

        public virtual void setTeluser(string teluser)
        {
            this.teluser = teluser;
        }

        public virtual int getRefuser()
        {
            return this.refuser;
        }

        public virtual void setRefuser(int refuser)
        {
            this.refuser = refuser;
        }

        public virtual void setRefuser(string refuser)
        {
            this.refuser = Integer.valueOf(refuser);
        }

        public override string[] getMotCles()
        {
            string[] motCles = { "refuser", "loginuser" };
            return motCles;
        }
    }
}

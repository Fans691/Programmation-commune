using System;
using bean;
using historique;
using JavaCompat;
using utilitaire;

namespace user
{
    /// <summary>user.UpdateObject (projet-standard, arbiochem-ejb/src/java/user/UpdateObject.java).</summary>
    public class UpdateObject
    {
        public static object updateObject(ClassMAPTable o, Connection c, MapUtilisateur u, UserEJBBean user)
        {
            string objetNotif = "";
            string messageNotif = "";
            string idobjetNotif = "";
            string lienNotif = "";
            if (o is bean.ClassEtat)
            {
                o.setValChamp("iduser", u.getTuppleID());
            }

            if (o is bean.ClassUser)
            {
                o.setValChamp("iduser", u.getTuppleID());
            }
            if (o is historique.MapUtilisateur)
            {
                MapUtilisateur util = (MapUtilisateur)o;
                ParamCrypt crt = new ParamCrypt();
                crt.setIdUtilisateur(JString.valueOf(util.getRefuser()));
                ParamCrypt[] pc = (ParamCrypt[])CGenUtil.rechercher(crt, null, null, c, "");
                if (pc.Length == 0)
                {
                    throw new Exception("Pas de cryptage associe");
                }
                string passCrypt = Utilitaire.cryptWord(util.getPwduser(), pc[0].getNiveau(), pc[0].getCroissante());
                util.setPwduser(passCrypt);
                o = util;
            }
            o.updateObject(u.getTuppleID(), c);

            return o;
        }
    }
}

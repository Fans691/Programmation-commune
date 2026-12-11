using System;
using bean;
using historique;
using JavaCompat;
using mg.cnaps.configuration;
using utilitaire;

namespace user
{
    /// <summary>user.CreateObject (projet-standard, arbiochem-ejb/src/java/user/CreateObject.java).</summary>
    public class CreateObject
    {
        public static object createObject(ClassMAPTable o, Connection c, MapUtilisateur u, UserEJBBean user, Configuration[] listeConfig, TypeObjet[] listeSource)
        {
            try
            {
                string refusers = u.getTuppleID();
                if (refusers != null && refusers.contains("/"))
                {
                    string[] g = Utilitaire.split(refusers, "/");
                    refusers = g[0];
                }
                if (o is bean.ClassEtat)
                {
                    o.setValChamp("etat", Integer.valueOf(1));
                    o.setValChamp("iduser", refusers);
                }
                if (o is bean.ClassUser)
                {
                    o.setValChamp("iduser", refusers);
                }
                return o.createObject(u.getTuppleID(), c);
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw;
            }
        }

        public static object createObject(ClassMAPTable o, Connection c, MapUtilisateur u, UserEJBBean user, Configuration[] listeConfig, TypeObjet[] listeSource, string action)
        {
            try
            {
                string objetNotif = "";
                string messageNotif = "";
                string idobjetNotif = "";
                string lienNotif = "";
                string refusers = u.getTuppleID();
                if (refusers != null && refusers.contains("/"))
                {
                    string[] g = Utilitaire.split(refusers, "/");
                    refusers = g[0];
                }
                if (o is bean.ClassEtat)
                {
                    o.setValChamp("etat", Integer.valueOf(1));
                    o.setValChamp("iduser", refusers);
                }
                o.controler(c);
                o.construirePK(c);
                o.insertToTableWithHisto(u.getTuppleID(), c);

                if (c != null) c.commit();
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw;
            }
            return o;
        }
    }
}

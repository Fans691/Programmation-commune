using System;
using bean;
using constante;
using historique;
using JavaCompat;
using mg.cnaps.configuration;
using utilisateur;

namespace user
{
    /// <summary>user.ValiderObject (projet-standard, arbiochem-ejb/src/java/user/ValiderObject.java).</summary>
    public class ValiderObject
    {
        public static object validerObject(Connection c, ClassMAPTable o, UserEJBBean user, MapUtilisateur u, Configuration[] listeConfig)
        {
            o.setMode("modif");
            ClassEtat[] lo = null;
            if (ActionRole.estAutorise("valider", o))
            {
                if (o is ClassEtat)
                {
                    ClassEtat filtre = (ClassEtat)JClass.newInstance(o.GetType());
                    filtre.setNomTable(o.getNomTable());
                    if (o is ClassMere)
                    {
                        filtre.setTuppleId(o.getTuppleID());
                        bean.ClassMere mer = CGenUtil.getMereAvecFille((ClassMere)filtre, c, null);
                        if (mer != null)
                        {
                            lo = new ClassEtat[] { mer };
                        }
                    }
                    else lo = (ClassEtat[])CGenUtil.rechercher(filtre, null, null, c, " and " + o.getAttributIDName() + "='" + o.getTuppleID() + "'");
                    if (lo.Length == 0) throw new Exception("objet non existante dans " + filtre.getNomTable());
                    if (lo[0].getEtat() >= ConstanteEtat.getEtatValider()) throw new Exception("objet deja vise");
                    o = lo[0];
                    ((ClassEtat)o).viser(user, c);
                }
                else
                {
                    o.setMode("modif");
                    o.controler(c);
                    user.updateEtat(o, ConstanteEtat.getEtatValider(), o.getValInsert(o.getAttributIDName()), c);
                }
                return o;
            }
            else
            {
                throw new Exception("Vous n’êtes pas autorisé à valider ");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using bean;
using JavaCompat;

namespace historique
{
    [Serializable]
    public class RoleUtil : GenUtil, ICloneable
    {
        public RoleUtil() : base("roles")
        {
        }

        public virtual object Clone()
        {
            return MemberwiseClone();
        }

        public virtual MapRoles rechercheById(int id)
        {
            MapRoles retour = ((MapRoles[])rechercher(1, JString.valueOf(id)))[0];
            return retour;
        }

        public virtual MapRoles rechercheByDesc(string desc)
        {
            MapRoles retour = ((MapRoles[])rechercher(2, desc))[0];
            return retour;
        }

        public override object[] resultatGen(ResultSet rs)
        {
            try
            {
                int i = 0, k = 0;
                MapRoles temp = null;
                List<MapRoles> vect = new List<MapRoles>();
                while (rs.next())
                {
                    temp = new MapRoles(rs.getString(1), rs.getString(2));
                    vect.add(i, temp);
                    i++;
                }
                MapRoles[] retour = new MapRoles[i];
                while (k < i)
                {
                    retour[k] = vect.elementAt(k);
                    k++;
                }
                return (object[])retour;
            }
            catch (Exception s)
            {
                Console.WriteLine("Resultat " + s.getMessage());
                return null;
            }
            finally
            {
                try
                {
                    if (rs != null) rs.close();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL HistoriqueOrdUtil " + e.getMessage());
                }
            }
        }

        public override object[] resultatLimit(int numBloc, ResultSet rs)
        {
            return null;
        }
    }
}

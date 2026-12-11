using System;
using System.Collections.Generic;
using bean;
using JavaCompat;

namespace historique
{
    public class ParamCryptUtil : GenUtil
    {
        public ParamCryptUtil() : base("ParamCrypt")
        {
        }

        public ParamCryptUtil(Connection c) : base("ParamCrypt", c)
        {
        }

        public override object[] resultatGen(ResultSet rs)
        {
            try
            {
                int i = 0, k = 0;
                ParamCrypt temp = null;
                List<ParamCrypt> vect = new List<ParamCrypt>();
                while (rs.next())
                {
                    temp = new ParamCrypt(rs.getString(1), rs.getInt(2), rs.getInt(3), rs.getString(4));
                    vect.add(i, temp);
                    i++;
                }
                ParamCrypt[] retour = new ParamCrypt[i];
                while (k < i)
                {
                    retour[k] = vect.elementAt(k);
                    k++;
                }
                return (object[])retour;
            }
            catch (Exception s)
            {
                Console.WriteLine("Recherche ParamCrypt " + s.getMessage());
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
                    Console.WriteLine("Erreur Fermeture SQL ParamCrypt " + e.getMessage());
                }
            }
        }

        public override object[] resultatLimit(int numBloc, ResultSet rs)
        {
            throw new UnsupportedOperationException("Method resultatLimit() not yet implemented.");
        }
    }
}

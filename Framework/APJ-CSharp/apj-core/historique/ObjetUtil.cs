using System;
using System.Collections.Generic;
using bean;
using JavaCompat;

namespace historique
{
    public class ObjetUtil : GenUtil
    {
        public ObjetUtil() : base("objet")
        {
        }

        public override object[] resultatLimit(int numBloc, ResultSet rs)
        {
            throw new UnsupportedOperationException("Method resultatLimit() not yet implemented.");
        }

        public override object[] resultatGen(ResultSet rs)
        {
            try
            {
                int i = 0, k = 0;
                Objet temp = null;
                List<Objet> vect = new List<Objet>();
                while (rs.next())
                {
                    temp = new Objet(rs.getString(1), rs.getString(2));
                    vect.add(i, temp);
                    i++;
                }
                Objet[] retour = new Objet[i];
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
                    Console.WriteLine("Erreur Fermeture SQL Operation Util " + e.getMessage());
                }
            }
        }
    }
}

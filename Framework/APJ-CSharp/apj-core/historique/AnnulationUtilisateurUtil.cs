using System;
using System.Collections.Generic;
using bean;
using JavaCompat;

namespace historique
{
    public class AnnulationUtilisateurUtil : GenUtil
    {
        public AnnulationUtilisateurUtil() : base("AnnulationUtilisateur")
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
                AnnulationUtilisateur temp = null;
                List<AnnulationUtilisateur> vect = new List<AnnulationUtilisateur>();
                while (rs.next())
                {
                    temp = new AnnulationUtilisateur(rs.getString(1), rs.getString(2), rs.getDate(3));
                    vect.add(i, temp);
                    i++;
                }
                AnnulationUtilisateur[] retour = new AnnulationUtilisateur[i];
                while (k < i)
                {
                    retour[k] = vect.elementAt(k);
                    k++;
                }
                return (object[])retour;
            }
            catch (Exception s)
            {
                Console.WriteLine("AnnulationUtilisateur " + s.getMessage());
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
                    Console.WriteLine("Erreur Fermeture SQL AnnulationUtilisateur " + e.getMessage());
                }
            }
        }
    }
}

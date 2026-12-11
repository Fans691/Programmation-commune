using System;
using System.Collections.Generic;
using JavaCompat;

namespace bean
{
    public class TypeObjetSupprimeUtil : GenUtil
    {
        private const long serialVersionUID = 4805940850425269963L;

        public override object[] resultatLimit(int numBloc, ResultSet rs)
        {
            throw new UnsupportedOperationException("Method resultatLimit() not yet implemented.");
        }

        public override object[] resultatGen(ResultSet rs)
        {
            try
            {
                int i = 0, k = 0;
                TypeObjetSupprime temp = null;
                List<TypeObjetSupprime> vect = new List<TypeObjetSupprime>();
                while (rs.next())
                {
                    temp = new TypeObjetSupprime(rs.getString(1), rs.getString(2), rs.getString(3), rs.getDate(4), rs.getString(5), "");
                    vect.add(i, temp);
                    i++;
                }
                TypeObjetSupprime[] retour = new TypeObjetSupprime[i];
                while (k < i)
                {
                    retour[k] = vect.elementAt(k);
                    k++;
                }
                return (object[])retour;
            }
            catch (Exception s)
            {
                Console.WriteLine("Resultat TypeObjetSupprime:" + s.getMessage());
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
                    Console.WriteLine("Erreur Fermeture SQL Type Objet Supprime" + e.getMessage());
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using JavaCompat;

namespace bean
{
    public class TypeObjetUtil : GenUtil
    {
        public virtual TypeObjet[] findTypeObjet(string nomTable, string id, string typ)
        {
            try
            {
                TypeObjetUtil to = new TypeObjetUtil();
                to.setNomTable(nomTable);
                int[] a = { 1, 2 };
                string[] val = new string[a.Length];
                val[0] = id;
                val[1] = typ;
                TypeObjet[] atypeobjet = (TypeObjet[])to.rechercher(a, (object[])val);
                return atypeobjet;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
        }

        public override object[] resultatLimit(int numBloc, ResultSet rs)
        {
            throw new UnsupportedOperationException("Method resultatLimit() not yet implemented.");
        }

        public override object[] resultatGen(ResultSet rs)
        {
            try
            {
                int i = 0;
                int k = 0;
                TypeObjet temp = null;
                List<TypeObjet> vect = new List<TypeObjet>();
                while (rs.next())
                {
                    temp = new TypeObjet(rs.getString(1), rs.getString(2), rs.getString(3));
                    vect.add(i, temp);
                    i++;
                }
                TypeObjet[] retour = new TypeObjet[i];
                for (; k < i; k++)
                {
                    retour[k] = vect.elementAt(k);
                }
                TypeObjet[] atypeobjet = retour;
                return (object[])atypeobjet;
            }
            catch (Exception s)
            {
                Console.WriteLine("Resultat ".concat(JString.valueOf(JString.valueOf(s.getMessage()))));
                return null;
            }
            finally
            {
                try
                {
                    if (rs != null)
                    {
                        rs.close();
                    }
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL Type Objet ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                }
            }
        }
    }
}

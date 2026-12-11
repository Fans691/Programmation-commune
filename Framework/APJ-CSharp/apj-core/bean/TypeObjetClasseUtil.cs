using System;
using System.Collections.Generic;
using JavaCompat;

namespace bean
{
    public class TypeObjetClasseUtil : GenUtil
    {
        private const long serialVersionUID = -3722295495031696148L;

        public virtual TypeObjetClasse[] findTypeObjetClasse(string nomTable, string id, string val, string desc, string idParent)
        {
            try
            {
                TypeObjetClasseUtil to = new TypeObjetClasseUtil();
                to.setNomTable(nomTable);
                int[] a = { 1, 2, 3, 4 };
                string[] valeurs = new string[a.Length];
                valeurs[0] = id;
                valeurs[1] = val;
                valeurs[2] = desc;
                valeurs[3] = idParent;
                TypeObjetClasse[] retour = (TypeObjetClasse[])to.rechercher(a, (object[])valeurs, "ORDER BY VAL ASC");
                return retour;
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
                int i = 0, k = 0;
                TypeObjetClasse temp = null;
                List<TypeObjetClasse> vect = new List<TypeObjetClasse>();
                while (rs.next())
                {
                    temp = new TypeObjetClasse(rs.getString(1), rs.getString(2), rs.getString(3), rs.getString(4));
                    vect.add(i, temp);
                    i++;
                }
                TypeObjetClasse[] retour = new TypeObjetClasse[i];
                while (k < i)
                {
                    retour[k] = vect.elementAt(k);
                    k++;
                }
                return (object[])retour;
            }
            catch (Exception s)
            {
                Console.WriteLine("Resultat TypeObjetClasse" + s.getMessage());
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
                    Console.WriteLine("Erreur Fermeture SQL Type TypeObjetClasse " + e.getMessage());
                }
            }
        }
    }
}

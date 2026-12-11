using System;
using System.Collections.Generic;
using JavaCompat;

namespace bean
{
    public class UnionIntraTableUtil : GenUtil
    {
        public override object[] resultatLimit(int numBloc, ResultSet rs)
        {
            throw new UnsupportedOperationException("Method resultatLimit() not yet implemented.");
        }

        public virtual UnionIntraTable[] findUnionIntraTable(string nomTable, string id, string id1, string id2, string rem, string mont1, string mont2, string eta, string apresW)
        {
            try
            {
                setNomTable(nomTable);
                int[] a = { 1, 2, 3, 4, 6 };
                string[] val = { id, id1, id2, rem, eta };
                int[] b = { 5 };
                string[] valInt = { mont1, mont2 };
                utiliserChampBase();
                UnionIntraTable[] atypeobjet = (UnionIntraTable[])rechercher(a, (object[])val, apresW, b, valInt);
                for (int i = 0; i < atypeobjet.Length; i++)
                    atypeobjet[i].setNomTable(nomTable);
                return atypeobjet;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur dans UnionIntraTableUtil " + ex.getMessage());
            }
        }

        public override object[] resultatGen(ResultSet rs)
        {
            try
            {
                int i = 0;
                int k = 0;
                UnionIntraTable temp = null;
                List<UnionIntraTable> vect = new List<UnionIntraTable>();
                while (rs.next())
                {
                    temp = new UnionIntraTable(rs.getString(1), rs.getString(2), rs.getString(3), rs.getString(4), rs.getDouble(5), rs.getInt(6));
                    vect.add(i, temp);
                    i++;
                }
                UnionIntraTable[] retour = new UnionIntraTable[i];
                vect.copyInto(retour);
                return (object[])retour;
            }
            catch (Exception s)
            {
                s.printStackTrace();
                Console.WriteLine("Erreur dans " + GetType().getName() + " " + s.getMessage());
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
                    Console.WriteLine("Erreur Fermeture SQL Type Objet " + GetType().getName() + " " + e.getMessage());
                }
            }
        }
    }
}

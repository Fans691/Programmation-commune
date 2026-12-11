using System;
using JavaCompat;

namespace bean
{
    public class AssociationTableUtil : GenUtil
    {
        public AssociationTableUtil() : base("AssociationTable", "bean.AssociationTable")
        {
        }

        public override object[] resultatLimit(int numBloc, ResultSet rs)
        {
            throw new UnsupportedOperationException("Method resultatLimit() not yet implemented.");
        }

        public virtual AssociationTable[] findAssociationTable(string id, string t1, string t2, string vueLettre, string vueComplet, string tUnion)
        {
            try
            {
                int[] a = { 1, 2, 3, 4, 5, 6 };
                string[] val = { id, t1, t2, tUnion, vueLettre, vueComplet };
                AssociationTable[] at = (AssociationTable[])rechercher(a, (object[])val);
                return at;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur dans AssociationTableUtil " + ex.getMessage());
            }
        }
    }
}

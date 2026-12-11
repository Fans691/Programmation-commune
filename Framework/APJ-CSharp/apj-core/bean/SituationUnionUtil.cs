using JavaCompat;

namespace bean
{
    public class SituationUnionUtil : GenUtil
    {
        public SituationUnionUtil() : base("situationDedBc", "bean.SituationUnion")
        {
        }

        public virtual SituationUnion[] findSituationUnion(string nomTable, string id)
        {
            setNomTable(nomTable);
            return (SituationUnion[])rechercher(1, id);
        }

        public override object[] resultatLimit(int numBloc, ResultSet rs)
        {
            throw new UnsupportedOperationException("Method resultatLimit() not yet implemented.");
        }
    }
}

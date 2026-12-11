using JavaCompat;

namespace bean
{
    public class CaractTableUtil : GenUtil
    {
        public CaractTableUtil() : base("caractTable", "bean.CaractTable")
        {
        }

        public override object[] resultatLimit(int numBloc, ResultSet rs)
        {
            throw new UnsupportedOperationException("Method resultatLimit() not yet implemented.");
        }
    }
}

using historique;

namespace bean
{
    public class ClassEjb
    {
        public virtual int create(ClassMAPTable a, MapUtilisateur b)
        {
            MapHistorique h = new MapHistorique(a.getClassName(), "insert", b.getTuppleID(), a.getTuppleID());
            return a.insertToTable((ClassMAPTable)h);
        }

        public virtual int update(ClassMAPTable a, MapUtilisateur b)
        {
            MapHistorique h = new MapHistorique(a.getClassName(), "update", b.getTuppleID(), a.getTuppleID());
            return a.updateToTableWithHisto((ClassMAPTable)h);
        }

        public virtual int delete(ClassMAPTable a, MapUtilisateur b)
        {
            MapHistorique h = new MapHistorique(a.getClassName(), "delete", b.getTuppleID(), a.getTuppleID());
            return a.deleteToTable((ClassMAPTable)h);
        }
    }
}

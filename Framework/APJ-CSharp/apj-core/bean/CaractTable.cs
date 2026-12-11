namespace bean
{
    public class CaractTable : ClassMAPTable
    {
        private string id;
        // masque le champ nomTable de ClassMAPTable (comme en Java)
        private new string nomTable;
        private string nomSeq;
        private string nomProc;
        private string nomFille;

        public CaractTable() { }

        public override string getAttributIDName()
        {
            return "id";
        }

        public CaractTable(string i, string nomT, string nomS, string nomProc) { }

        public override string getTuppleID()
        {
            return this.id;
        }

        public virtual void setId(string id)
        {
            this.id = id;
        }

        public virtual string getId()
        {
            return this.id;
        }

        public override void setNomTable(string nomTable)
        {
            this.nomTable = nomTable;
        }

        public override string getNomTable()
        {
            return this.nomTable;
        }

        public virtual void setNomSeq(string nomSeq)
        {
            this.nomSeq = nomSeq;
        }

        public virtual string getNomSeq()
        {
            return this.nomSeq;
        }

        public virtual void setNomProc(string nomProc)
        {
            this.nomProc = nomProc;
        }

        public virtual string getNomProc()
        {
            return this.nomProc;
        }

        public virtual void setNomFille(string nomFille)
        {
            this.nomFille = nomFille;
        }

        public virtual string getNomFille()
        {
            return this.nomFille;
        }
    }
}

namespace bean
{
    public class AssociationTable : ClassMAPTable
    {
        public string id;
        public string t1;
        public string t2;
        private string tUnion;
        public string vueSituation2;
        public string vueSituation1;

        public AssociationTable() { }

        public AssociationTable(string id, string t1, string t2, string tUnion, string v1, string v2)
        {
            setNomTable("AssociationTable");
            setId(id);
            setT1(t1);
            setT2(t2);
            setVueSituation1(v1);
            setVueSituation2(v2);
            setTUnion(tUnion);
        }

        public override string getAttributIDName()
        {
            return "id";
        }

        public override string getTuppleID()
        {
            return getId();
        }

        public virtual string getId()
        {
            return this.id;
        }

        public virtual string getT1()
        {
            return this.t1;
        }

        public virtual string getT2()
        {
            return this.t2;
        }

        public virtual string getVueSituation1()
        {
            return this.vueSituation1;
        }

        public virtual string getVueSituation2()
        {
            return this.vueSituation2;
        }

        public virtual void setId(string id)
        {
            this.id = id;
        }

        public virtual void setT1(string t1)
        {
            this.t1 = t1;
        }

        public virtual void setT2(string t2)
        {
            this.t2 = t2;
        }

        public virtual void setVueSituation1(string vueSituation1)
        {
            this.vueSituation1 = vueSituation1;
        }

        public virtual void setVueSituation2(string vueSituation2)
        {
            this.vueSituation2 = vueSituation2;
        }

        public virtual void setTUnion(string tUnion)
        {
            this.tUnion = tUnion;
        }

        public virtual string getTUnion()
        {
            return this.tUnion;
        }
    }
}

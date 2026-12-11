using JavaCompat;

namespace bean
{
    public class TypeObjetClasse : ClassMAPTable
    {
        public string val;
        public string desce;
        public string id;
        public string idParent;

        public TypeObjetClasse(string nomTable, string nomProcedure, string suff, string vale, string desc, string idParent)
        {
            setNomTable(nomTable);
            setNomProcedureSequence(nomProcedure);
            setIdParent(idParent);
            setIndicePk(suff);
            this.id = makePK();
            this.val = vale;
            setDesce(desc);
        }

        public TypeObjetClasse(string nomTable, string ide, string vale, string desc, string idParent)
        {
            setNomTable(nomTable);
            setId(ide);
            setVal(vale);
            setDesce(desc);
            setIdParent(idParent);
        }

        public TypeObjetClasse(string ide, string vale, string desc, string idParent)
        {
            this.id = ide;
            this.val = vale;
            setDesce(desc);
            setIdParent(idParent);
        }

        public TypeObjetClasse() { }

        public virtual string getIdParent()
        {
            return this.idParent;
        }

        public virtual void setIdParent(string idParent)
        {
            this.idParent = idParent;
        }

        public override string getAttributIDName()
        {
            return "id";
        }

        public override string getTuppleID()
        {
            return this.id;
        }

        public virtual void setVal(string val)
        {
            this.val = val;
        }

        public virtual string getVal()
        {
            return this.val;
        }

        public virtual void setDesce(string desc)
        {
            if (desc == null || desc.compareTo("") == 0)
            {
                this.desce = "-";
            }
            else
            {
                this.desce = desc;
            }
        }

        public virtual string getDesce()
        {
            return this.desce;
        }

        public virtual void setId(string id)
        {
            this.id = id;
        }

        public virtual string getId()
        {
            return this.id;
        }
    }
}

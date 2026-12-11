using JavaCompat;

namespace bean
{
    public class UploadPj : ClassMAPTable
    {
        private string id;
        private string libelle;
        private string chemin;
        private string mere;

        public UploadPj(string nomTable, string nomProcedure, string suff, string libelle, string chemin, string mere)
        {
            setNomTable(nomTable);
            setNomProcedureSequence(nomProcedure);
            setIndicePk(suff);
            setLibelle(libelle);
            setChemin(chemin);
            setMere(mere);
        }

        public override void construirePK(Connection c)
        {
            preparePk(getINDICE_PK(), getNomProcedureSequence());
            setId(makePK(c));
        }

        public UploadPj(string nt)
        {
            setNomTable(nt);
        }

        public UploadPj() { }

        public override string getAttributIDName()
        {
            return "id";
        }

        public override string getTuppleID()
        {
            return this.id;
        }

        public virtual string getChemin()
        {
            return this.chemin;
        }

        public virtual void setChemin(string chemin)
        {
            this.chemin = chemin;
        }

        public virtual string getMere()
        {
            return this.mere;
        }

        public virtual void setMere(string mere)
        {
            this.mere = mere;
        }

        public virtual void setLibelle(string libelle)
        {
            if (libelle == null)
            {
                this.libelle = "-";
            }
            else
            {
                this.libelle = libelle;
            }
        }

        public virtual string getLibelle()
        {
            return this.libelle;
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

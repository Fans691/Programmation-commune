using JavaCompat;

namespace bean
{
    public class RejetTable : ClassMAPTable
    {
        private string id;
        private Date daty;
        private string remarque;
        private string mere;
        private string motif;
        private string categorierejet;

        public RejetTable(string id, Date daty, string remarque, string mere, string motif, string categorierejet)
        {
            this.id = id;
            this.daty = daty;
            this.remarque = remarque;
            this.mere = mere;
            this.motif = motif;
            this.categorierejet = categorierejet;
        }

        public RejetTable() { }

        public RejetTable(Date daty, string remarque, string mere, string motif, string categorierejet)
        {
            this.daty = daty;
            this.remarque = remarque;
            this.mere = mere;
            this.motif = motif;
            this.categorierejet = categorierejet;
        }

        public override void construirePK(Connection c)
        {
            preparePk("REJ", "getSeqRejet");
            setId(makePK(c));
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

        public virtual void setId(string id)
        {
            this.id = id;
        }

        public virtual Date getDaty()
        {
            return this.daty;
        }

        public virtual void setDaty(Date daty)
        {
            this.daty = daty;
        }

        public virtual string getRemarque()
        {
            return this.remarque;
        }

        public virtual void setRemarque(string remarque)
        {
            this.remarque = remarque;
        }

        public virtual string getMere()
        {
            return this.mere;
        }

        public virtual void setMere(string mere)
        {
            this.mere = mere;
        }

        public virtual string getMotif()
        {
            return this.motif;
        }

        public virtual void setMotif(string motif)
        {
            this.motif = motif;
        }

        public virtual string getCategorierejet()
        {
            return this.categorierejet;
        }

        public virtual void setCategorierejet(string categorierejet)
        {
            this.categorierejet = categorierejet;
        }
    }
}

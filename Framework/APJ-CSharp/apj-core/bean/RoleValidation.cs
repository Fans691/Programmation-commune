namespace bean
{
    public class RoleValidation : ClassMAPTable
    {
        private string id;
        private string role;
        private string personne;
        private string mapping;
        private string refObject;
        private int niveau;
        private int valeurEtat;

        public virtual string getId()
        {
            return this.id;
        }

        public virtual void setId(string id)
        {
            this.id = id;
        }

        public virtual string getRole()
        {
            return this.role;
        }

        public virtual void setRole(string role)
        {
            this.role = role;
        }

        public virtual string getPersonne()
        {
            return this.personne;
        }

        public virtual void setPersonne(string personne)
        {
            this.personne = personne;
        }

        public virtual string getMapping()
        {
            return this.mapping;
        }

        public virtual void setMapping(string mapping)
        {
            this.mapping = mapping;
        }

        public virtual string getRefObject()
        {
            return this.refObject;
        }

        public virtual void setRefObject(string refObject)
        {
            this.refObject = refObject;
        }

        public virtual int getNiveau()
        {
            return this.niveau;
        }

        public virtual void setNiveau(int niveau)
        {
            this.niveau = niveau;
        }

        public virtual int getValeurEtat()
        {
            return this.valeurEtat;
        }

        public virtual void setValeurEtat(int valeurEtat)
        {
            this.valeurEtat = valeurEtat;
        }

        public override string getTuppleID()
        {
            return getId();
        }

        public override string getAttributIDName()
        {
            return "id";
        }

        public RoleValidation()
        {
            setNomTable("VALIDATION_ROLE");
        }
    }
}

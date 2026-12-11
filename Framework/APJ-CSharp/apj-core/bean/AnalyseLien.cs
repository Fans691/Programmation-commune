using System;
using JavaCompat;
using user;

namespace bean
{
    public class AnalyseLien : ClassMAPTable
    {
        private string id;
        private string page;
        private int idUtilisateur;
        private string titre;
        private string lien;

        public AnalyseLien()
        {
            setNomTable("analyselien");
        }

        public virtual string getId()
        {
            return this.id;
        }

        public virtual void setId(string id)
        {
            this.id = id;
        }

        public virtual string getPage()
        {
            return this.page;
        }

        public virtual void setPage(string page)
        {
            this.page = page;
        }

        public virtual int getIdUtilisateur()
        {
            return this.idUtilisateur;
        }

        public virtual void setIdUtilisateur(int idUtilisateur)
        {
            this.idUtilisateur = idUtilisateur;
        }

        public virtual string getTitre()
        {
            return this.titre;
        }

        public virtual void setTitre(string titre)
        {
            if (getMode().compareTo("modif") == 0 && (
              titre.isEmpty() || titre == null))
            {
                throw new Exception("Titre ne peut etre null");
            }
            this.titre = titre;
        }

        public virtual void controler(UserEJB user)
        {
            if (getIdUtilisateur() != user.getUser().getRefuser())
            {
                throw new Exception("Utilisateur non valide");
            }
        }

        public virtual string getLien()
        {
            return this.lien;
        }

        public virtual void setLien(string lien)
        {
            this.lien = lien;
        }

        public override string getTuppleID()
        {
            return getId();
        }

        public override string getAttributIDName()
        {
            return "id";
        }

        public override void construirePK(Connection c)
        {
            preparePk("AL", "getseqanalyselien");
            setId(makePK(c));
        }
    }
}

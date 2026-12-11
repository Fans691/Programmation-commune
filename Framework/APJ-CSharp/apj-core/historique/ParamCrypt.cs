using System;
using bean;
using JavaCompat;

namespace historique
{
    public class ParamCrypt : ClassMAPTable
    {
        public string id;
        public int niveau;
        public int croissante;
        public string idUtilisateur;

        public ParamCrypt()
        {
            setNomTable("ParamCrypt");
        }

        public ParamCrypt(string id, int niveau, int croissante, string idUtilisateur)
        {
            this.id = id;
            this.niveau = niveau;
            this.croissante = croissante;
            this.idUtilisateur = idUtilisateur;
            setNomTable("ParamCrypt");
        }

        public ParamCrypt(int niveau, int croissante, string idUtilisateur)
        {
            this.niveau = niveau;
            this.croissante = croissante;
            this.idUtilisateur = idUtilisateur;
            setNomTable("ParamCrypt");
            setIndicePk("CRY");
            setNomProcedureSequence("getseqParamCrypt");
            setId(makePK());
        }

        public override string getAttributIDName()
        {
            return "id";
        }

        public override string getTuppleID()
        {
            return JString.valueOf(this.id);
        }

        public virtual int getCroissante()
        {
            return this.croissante;
        }

        public virtual void setCroissante(int croissante)
        {
            this.croissante = croissante;
        }

        public virtual string getId()
        {
            return this.id;
        }

        public virtual void setId(string id)
        {
            this.id = id;
        }

        public virtual string getIdUtilisateur()
        {
            return this.idUtilisateur;
        }

        public virtual void setIdUtilisateur(string idUtilisateur)
        {
            this.idUtilisateur = idUtilisateur;
        }

        public virtual int getNiveau()
        {
            return this.niveau;
        }

        public virtual void setNiveau(int niveau)
        {
            this.niveau = niveau;
        }
    }
}

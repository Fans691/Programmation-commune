using System;
using bean;
using JavaCompat;
using utilitaire;

namespace historique
{
    public class AnnulationUtilisateur : ClassMAPTable
    {
        public string idAnnulationUser;
        public int refUser;
        public Date daty;

        public AnnulationUtilisateur(string id, string @ref, Date dat)
        {
            setIdAnnulationUser(id);
            setRefUser(@ref);
            setDaty(dat);
            setNomTable("AnnulationUtilisateur");
        }

        public AnnulationUtilisateur(string @ref, Date dat)
        {
            setIndicePk("ANU");
            setNomProcedureSequence("GET_SEQ_ANNULATIONUTILISATEUR");
            setIdAnnulationUser(makePK());
            setRefUser(@ref);
            setDaty(dat);
            setNomTable("AnnulationUtilisateur");
        }

        public AnnulationUtilisateur(string @ref, string dat)
        {
            setIndicePk("ANU");
            setNomProcedureSequence("GET_SEQ_ANNULATIONUTILISATEUR");
            setIdAnnulationUser(makePK());
            setRefUser(@ref);
            if (@ref.compareTo("") == 0 || @ref == null) { }
            if (JString.valueOf((object)dat).compareTo("") == 0 || dat == null)
            {
                setDaty(Utilitaire.dateDuJourSql());
            }
            else
            {
                setDaty(Utilitaire.string_date("dd/MM/yyyy", dat));
            }
            setNomTable("AnnulationUtilisateur");
        }

        public AnnulationUtilisateur(string @ref)
        {
            setIndicePk("ANU");
            setNomProcedureSequence("GET_SEQ_ANNULATIONUTILISATEUR");
            setIdAnnulationUser(makePK());
            setRefUser(@ref);
            setDaty(Utilitaire.dateDuJourSql());
            setNomTable("AnnulationUtilisateur");
        }

        public override string getAttributIDName()
        {
            return "idAnnulationUser";
        }

        public override string getTuppleID()
        {
            return getIdAnnulationUser();
        }

        public virtual void setIdAnnulationUser(string idAnnulationUser)
        {
            this.idAnnulationUser = idAnnulationUser;
        }

        public virtual string getIdAnnulationUser()
        {
            return this.idAnnulationUser;
        }

        public virtual void setRefUser(string refUser)
        {
            setRefUser(Integer.parseInt(refUser));
        }

        public virtual int getRefUser()
        {
            return this.refUser;
        }

        public virtual void setRefUser(int refUser)
        {
            this.refUser = refUser;
        }

        public virtual void setDaty(Date daty)
        {
            if (JString.valueOf(daty).compareTo("") == 0 || daty == null)
            {
                this.daty = Utilitaire.dateDuJourSql();
            }
            else
            {
                this.daty = daty;
            }
        }

        public virtual Date getDaty()
        {
            return this.daty;
        }
    }
}

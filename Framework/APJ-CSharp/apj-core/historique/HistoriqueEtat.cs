using System;
using bean;
using JavaCompat;
using utilitaire;

namespace historique
{
    public class HistoriqueEtat : ClassMAPTable
    {
        public string id;
        public string idMere;
        public string idUser;
        public string idEtat;
        public Date dateModification;

        public HistoriqueEtat(string i, string mere, string user, string idEta, Date dateModif)
        {
            setNomTable("historiqueetat");
            setId(i);
            setIdMere(mere);
            setIdUser(user);
            setIdEtat(idEta);
            setDateModification(dateModif);
        }

        public HistoriqueEtat(string mere, string user, string idEta, Date dateModif)
        {
            setNomTable("historiqueetat");
            setIndicePk("HE");
            setNomProcedureSequence("getSeqHistoriqueEtat");
            setId(makePK());
            setIdMere(mere);
            setIdUser(user);
            setIdEtat(idEta);
            setDateModification(dateModif);
        }

        public HistoriqueEtat(string mere, string user, string idEta, string dateModif)
        {
            setNomTable("historiqueetat");
            setIndicePk("HE");
            setNomProcedureSequence("getSeqHistoriqueEtat");
            setId(makePK());
            if (mere.compareTo("") == 0 || mere == null)
            {
                setIdMere("-");
            }
            else
            {
                setIdMere(mere);
            }
            if (user.compareTo("") == 0 || user == null)
            {
                setIdUser("-");
            }
            else
            {
                setIdUser(user);
            }
            if (idEta.compareTo("") == 0 || idEta == null)
            {
                setIdEtat("-");
            }
            else
            {
                setIdEtat(idEta);
            }
            if (JString.valueOf((object)dateModif).compareTo("") == 0 || dateModif == null)
            {
                setDateModification(Utilitaire.dateDuJourSql());
            }
            else
            {
                setDateModification(Utilitaire.string_date("dd/MM/yyyy", dateModif));
            }
        }

        public override string getAttributIDName()
        {
            return "id";
        }

        public override string getTuppleID()
        {
            return JString.valueOf(this.id);
        }

        public virtual void setId(string id)
        {
            this.id = id;
        }

        public virtual string getId()
        {
            return this.id;
        }

        public virtual void setIdMere(string idMere)
        {
            this.idMere = idMere;
        }

        public virtual string getIdMere()
        {
            return this.idMere;
        }

        public virtual void setIdUser(string idUser)
        {
            this.idUser = idUser;
        }

        public virtual string getIdUser()
        {
            return this.idUser;
        }

        public virtual void setIdEtat(string idEtat)
        {
            this.idEtat = idEtat;
        }

        public virtual string getIdEtat()
        {
            return this.idEtat;
        }

        public virtual void setDateModification(Date dateModification)
        {
            this.dateModification = dateModification;
        }

        public virtual Date getDateModification()
        {
            return this.dateModification;
        }
    }
}

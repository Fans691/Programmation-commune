using JavaCompat;
using utilitaire;

namespace bean
{
    public class TypeObjetSupprime : ClassMAPTable
    {
        private const long serialVersionUID = -253144357449988256L;
        public string ID;
        public string HEURE;
        public string RMQ;
        public string IDOBJET;
        public Date DATY;
        public string IDUTILISATEUR;

        public TypeObjetSupprime(string nomtable, string nomProcedure, string suff, string idobjet, string iduser, Date daty, string heure, string rmq)
        {
            setNomTable(nomtable);
            setNomProcedureSequence(nomProcedure);
            setIndicePk(suff);
            this.ID = makePK();
            setIDOBJET(idobjet);
            setIDUTILISATEUR(iduser);
            setDATY(daty);
            setHEURE(heure);
            setRMQ(rmq);
        }

        public TypeObjetSupprime(string nomtable, string id, string idobjet, string iduser, Date daty, string heure, string rmq)
        {
            setID(id);
            setNomTable(nomtable);
            setIDOBJET(idobjet);
            setIDUTILISATEUR(iduser);
            setDATY(daty);
            setHEURE(heure);
            setRMQ(rmq);
        }

        public TypeObjetSupprime(string id, string idobjet, string iduser, Date daty, string rmq, string utilBDD)
        {
            setID(id);
            setIDOBJET(idobjet);
            setIDUTILISATEUR(iduser);
            setDATY(daty);
            setRMQ(rmq);
        }

        public override string getAttributIDName()
        {
            return "ID";
        }

        public override string getTuppleID()
        {
            return this.ID;
        }

        public virtual void setDATY(Date DATY)
        {
            if (JString.valueOf(DATY).compareTo("") == 0 || DATY == null)
            {
                this.DATY = Utilitaire.dateDuJourSql();
            }
            else
            {
                this.DATY = DATY;
            }
        }

        public virtual void setID(string ID)
        {
            this.ID = ID;
        }

        public virtual void setIDOBJET(string IDOBJET)
        {
            this.IDOBJET = IDOBJET;
        }

        public virtual void setIDUTILISATEUR(string IDUTILISATEUR)
        {
            this.IDUTILISATEUR = IDUTILISATEUR;
        }

        public virtual void setRMQ(string RMQ)
        {
            if (RMQ == null || JString.valueOf(RMQ).compareTo("") == 0)
            {
                this.RMQ = "-";
            }
            else
            {
                this.RMQ = RMQ;
            }
        }

        public virtual string getRMQ()
        {
            return this.RMQ;
        }

        public virtual string getIDUTILISATEUR()
        {
            return this.IDUTILISATEUR;
        }

        public virtual string getIDOBJET()
        {
            return this.IDOBJET;
        }

        public virtual string getID()
        {
            return this.ID;
        }

        public virtual string getHEURE()
        {
            return this.HEURE;
        }

        public virtual Date getDATY()
        {
            return this.DATY;
        }

        public virtual void setHEURE(string HEURE)
        {
            if (JString.valueOf(HEURE).compareTo("") == 0 || this.DATY == null)
            {
                this.HEURE = Utilitaire.heureCourante();
            }
            else
            {
                this.HEURE = HEURE;
            }
        }
    }
}

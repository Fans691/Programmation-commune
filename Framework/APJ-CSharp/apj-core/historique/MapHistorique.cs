using System;
using bean;
using JavaCompat;
using utilitaire;

namespace historique
{
    [Serializable]
    public class MapHistorique : ClassMAPTable
    {
        private string idHistorique;
        private Date dateHistorique;
        private string heure;
        private string objet;
        private string action;
        private string idUtilisateur;
        private string refObjet;

        public override bool isSynchro()
        {
            return false;
        }

        public override bool getEstIndexable()
        {
            return false;
        }

        public MapHistorique()
        {
            setNomTable("historique");
        }

        public MapHistorique(string refe, Date date, string lera, string refOrd, string action, string user, string refObje)
        {
            setNomTable("historique");
            setIdHistorique(refe);
            setDateHistorique(date);
            setHeure(lera);
            setObjet(refOrd);
            setAction(action);
            setIdUtilisateur(user);
            setRefObjet(refObje);
        }

        public MapHistorique(string obje, string action, string user, string refObje)
        {
            setNomTable("historique");
            setNomProcedureSequence("getSeqHistorique");
            setLonguerClePrimaire(10);
            setDateHistorique(Utilitaire.dateDuJourSql());
            setHeure(Utilitaire.heureCourante());
            setAction(action);
            setIdUtilisateur(user);
            setRefObjet(refObje);
            setObjet(this.objet);
        }

        public MapHistorique(string obje, string action, string user, string refObje, Connection c)
        {
            setNomTable("historique");
            setNomProcedureSequence("getSeqHistorique");
            setLonguerClePrimaire(10);
            setIdHistorique(makePK(c));
            setDateHistorique(Utilitaire.dateDuJourSql());
            setHeure(Utilitaire.heureCourante());
            setAction(action);
            setIdUtilisateur(user);
            setRefObjet(refObje);
            setObjet(this.objet);
        }

        public override string getTuppleID()
        {
            return JString.valueOf(getIdHistorique());
        }

        public override string getAttributIDName()
        {
            return "idHistorique";
        }

        public override void construirePK(Connection c)
        {
            setNomTable("HISTORIQUE");
            preparePk("EX", "getSeqHistorique");
            setLonguerClePrimaire(8);
            setIdHistorique(makePK(c));
        }

        public virtual MapUtilisateur getUtilisateurs()
        {
            return (MapUtilisateur)(new UtilisateurUtil()).rechercher(1, getIdUtilisateur())[0];
        }

        public virtual void setDateHistorique(Date dateHistorique)
        {
            if (JString.valueOf(dateHistorique).compareTo("") == 0 || dateHistorique == null)
            {
                this.dateHistorique = Utilitaire.dateDuJourSql();
            }
            else
            {
                this.dateHistorique = dateHistorique;
            }
        }

        public virtual string getObjet()
        {
            return this.objet;
        }

        public virtual MapUtilisateur getUtilisateur()
        {
            return (MapUtilisateur)(new UtilisateurUtil()).rechercher(1, getIdUtilisateur())[0];
        }

        public virtual string getIdHistorique()
        {
            return this.idHistorique;
        }

        public virtual void setIdHistorique(string idHistorique)
        {
            this.idHistorique = idHistorique;
        }

        public virtual string getHeure()
        {
            return this.heure;
        }

        public virtual void setHeure(string heure)
        {
            this.heure = heure;
        }

        public virtual string getAction()
        {
            return this.action;
        }

        public virtual void setAction(string action)
        {
            this.action = action;
        }

        public virtual string getIdUtilisateur()
        {
            return this.idUtilisateur;
        }

        public virtual void setIdUtilisateur(string idUtilisateur)
        {
            this.idUtilisateur = idUtilisateur;
        }

        public virtual string getRefObjet()
        {
            return this.refObjet;
        }

        public virtual void setRefObjet(string refObjet)
        {
            this.refObjet = refObjet;
        }

        public virtual void setObjet(string objet)
        {
            this.objet = objet;
        }

        public virtual Date getDateHistorique()
        {
            return this.dateHistorique;
        }
    }
}

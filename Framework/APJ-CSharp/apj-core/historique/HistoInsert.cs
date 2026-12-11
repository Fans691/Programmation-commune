using System;
using JavaCompat;
using utilitaire;

namespace historique
{
    public class HistoInsert : MapHistorique
    {
        internal string remarque;
        internal string fiche;

        public HistoInsert()
        {
            setNomTable("HISTOINSERT");
        }

        public override void construirePK(Connection c)
        {
            setNomTable("HISTORIQUE");
            preparePk("EX", "getSeqHistorique");
            setIdHistorique(makePK(c));
        }

        public static int ajoutRemarque(string idObjet, string ajoutRemarque, Connection c)
        {
            string req = "update histoinsert set remarque=remarque||' " + ajoutRemarque + "' where refobjet='" + idObjet + "'";
            Statement st = c.createStatement();
            return st.executeUpdate(req);
        }

        public static void ajoutRemarqueBatch(string idObjet, string ajoutRemarque, Statement st)
        {
            string req = "update histoinsert set remarque=remarque||' " + ajoutRemarque + "' where refobjet='" + idObjet + "'";
            st.addBatch(req);
        }

        public override string getTuppleID()
        {
            return JString.valueOf(getIdHistorique());
        }

        public override string getAttributIDName()
        {
            return "idHistorique";
        }

        public HistoInsert(string objet, string action, string refUser, string refObje)
        {
            setNomTable("HISTOINSERT");
            setNomProcedureSequence("GETSEQ_HistoInsert");
            setLonguerClePrimaire(10);
            setIdHistorique(makePK());
            setDateHistorique(Utilitaire.dateDuJourSql());
            setHeure(Utilitaire.heureCourante());
            setAction(action);
            setIdUtilisateur(refUser);
            setRefObjet(refObje);
            setObjet(objet);
        }

        public HistoInsert(string objet, string action, string refUser, string refObje, Connection c)
        {
            setNomTable("HISTOINSERT");
            setNomProcedureSequence("GETSEQ_HistoInsert");
            setLonguerClePrimaire(10);
            setIdHistorique(makePK(c));
            setDateHistorique(Utilitaire.dateDuJourSql());
            setHeure(Utilitaire.heureCourante());
            setAction(action);
            setIdUtilisateur(refUser);
            setRefObjet(refObje);
            setObjet(objet);
        }

        public virtual string getRemarque()
        {
            if (this.remarque != null) this.remarque = this.remarque.replace("null", "");
            return this.remarque;
        }

        public virtual void setRemarque(string remarque)
        {
            this.remarque = remarque;
        }

        public override bool isSynchro()
        {
            return true;
        }

        public virtual string getFiche()
        {
            return this.fiche;
        }

        public virtual void setFiche(string fiche)
        {
            this.fiche = fiche;
        }
    }
}

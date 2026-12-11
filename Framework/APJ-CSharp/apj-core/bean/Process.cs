using System;
using JavaCompat;
using utilitaire;

namespace bean
{
    public class Process : ClassMAPTable
    {
        internal string acteur;
        private string idHistorique;
        private Date dateHistorique;
        private string heure;
        private string objet;
        private string action;
        internal double dureeTravux = 0.0D;
        internal double dureeBlocage = 0.0D;
        internal double ecart;
        private string idUtilisateur;
        private string refObjet;
        internal string remarque;

        public virtual double getEcart()
        {
            return this.ecart;
        }

        public virtual void setEcart(double ecart)
        {
            this.ecart = ecart;
        }

        public virtual double getDureeTravux()
        {
            return this.dureeTravux;
        }

        public virtual void setDureeTravux(double dureeTravux)
        {
            this.dureeTravux = dureeTravux;
        }

        public virtual double getDureeBlocage()
        {
            return this.dureeBlocage;
        }

        public virtual void setDureeBlocage(double dureeBlocage)
        {
            this.dureeBlocage = dureeBlocage;
        }

        public virtual string getIdHistorique()
        {
            return this.idHistorique;
        }

        public virtual void setIdHistorique(string idHistorique)
        {
            this.idHistorique = idHistorique;
        }

        public virtual Date getDateHistorique()
        {
            return this.dateHistorique;
        }

        public virtual void setDateHistorique(Date dateHistorique)
        {
            this.dateHistorique = dateHistorique;
        }

        public virtual string getHeure()
        {
            return this.heure;
        }

        public virtual void setHeure(string heure)
        {
            this.heure = heure;
        }

        public virtual string getObjet()
        {
            return this.objet;
        }

        public virtual void setObjet(string objet)
        {
            this.objet = objet;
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

        public virtual string getRemarque()
        {
            return this.remarque;
        }

        public virtual void setRemarque(string remarque)
        {
            this.remarque = remarque;
        }

        public virtual string getActeur()
        {
            return this.acteur;
        }

        public virtual void setActeur(string acteur)
        {
            this.acteur = acteur;
        }

        public Process()
        {
            setNomTable("Process");
            setNomProcedureSequence("getSeqProcess");
            setINDICE_PK("PRO");
        }

        public override string getTuppleID()
        {
            return this.idHistorique;
        }

        public override string getAttributIDName()
        {
            return "idHistorique";
        }

        public override ClassMAPTable createObject(string u, Connection c)
        {
            bool isOuvert = false;
            ClassMAPTable cmt = null;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    isOuvert = true;
                }
                ClassMAPTable crt = (ClassMAPTable)JClass.forName(getObjet()).newInstance();
                ClassMAPTable objet = crt.getById(getRefObjet(), null, c);
                if (objet != null)
                {
                    CGenUtil.getMethodDynamiqueAvecConn(objet, u, getAction() + "Object", c);
                }
                if (getAction().equalsIgnoreCase("bloquer") || getAction().equalsIgnoreCase("terminer"))
                {
                    Process p = new Process();
                    p.setRefObjet(getRefObjet());
                    Process[] proc = (Process[])CGenUtil.rechercher(p, null, null, c, " order by DATEHISTORIQUE desc, heure desc, IDHISTORIQUE desc");
                    if (proc != null && proc.Length > 0)
                    {
                        double ecart = Utilitaire.differenceEnMinutes(proc[0].getDateHistorique(), proc[0].getHeure(), getDateHistorique(), getHeure()) * 60.0D;
                        setEcart(ecart);
                    }
                }
                cmt = base.createObject(u, c);
            }
            catch (Exception e)
            {
                e.printStackTrace();
                c.rollback();
                throw new Exception("Erreur lors de la creation du process");
            }
            finally
            {
                if (isOuvert)
                {
                    c.close();
                }
            }
            return cmt;
        }

        public virtual double getHeureTravaux()
        {
            double heure = 0.0D;
            Process p = new Process();
            p.setRefObjet(getRefObjet());
            Process[] proc = (Process[])CGenUtil.rechercher(p, (string[])null, (string[])null, "");
            double ecart = 0.0D;
            for (int i = 0; i < proc.Length; i++)
            {
                ecart += proc[i].getEcart();
            }
            ecart /= 3600.0D;
            return ecart;
        }
    }
}

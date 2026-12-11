using System;
using bean;
using JavaCompat;
using mg.cnaps.utilisateur;
using utilitaire;

namespace historique
{
    [Stateless(name = "HistoriqueBean")]
    [Remote(typeof(Historique))]
    public class HistoriqueBean : HistoriqueRemote, HistoriqueLocal, SessionBean
    {
        internal SessionContext sessionContext;

        public virtual void ejbCreate() { }

        public virtual void ejbRemove() { }

        public virtual void ejbActivate() { }

        public virtual void ejbPassivate() { }

        public virtual void setSessionContext(SessionContext sessionContext)
        {
            this.sessionContext = sessionContext;
        }

        public virtual MapHistorique[] findHistorique(string refuser, string refObjet, string objet, string action, string daty1, string daty2)
        {
            try
            {
                HistoriqueUtil hu = new HistoriqueUtil();
                int[] a = { 4, 5, 6, 7 };
                string[] val = new string[a.Length];
                val[3] = new string(refObjet.toCharArray());
                val[0] = new string(objet.toCharArray());
                val[1] = new string(action.toCharArray());
                val[2] = new string(refuser.toCharArray());
                if ((daty1.compareTo("") == 0) & (daty2.compareTo("") == 0))
                {
                    return (MapHistorique[])hu.rechercher(a, (object[])val, " order by idHistorique desc");
                }
                if ((daty1.compareTo("") > 0) & (daty2.compareTo("") == 0))
                {
                    return (MapHistorique[])hu.rechercher(a, (object[])val, " and datehistorique>='" + daty1 + "' order by idHistorique desc");
                }
                if ((daty1.compareTo("") == 0) & (daty2.compareTo("") > 0))
                {
                    return (MapHistorique[])hu.rechercher(a, (object[])val, " and datehistorique<='" + daty2 + "' order by idHistorique desc");
                }
                if ((daty1.compareTo("") != 0) & (daty2.compareTo("") != 0))
                {
                    return (MapHistorique[])hu.rechercher(a, (object[])val, " and datehistorique>='" + daty1 + "' and datehistorique<='" + daty2 + "'  order by idHistorique desc");
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
        }

        public virtual MapHistorique[] findHistoriquePage(string refuser, string refObjet, string objet, string action, string daty1, string daty2, int numPage)
        {
            try
            {
                HistoriqueUtil hu = new HistoriqueUtil();
                int[] a = { 4, 5, 6, 7 };
                string[] val = new string[a.Length];
                val[3] = new string(refObjet.toCharArray());
                val[0] = new string(objet.toCharArray());
                val[1] = new string(action.toCharArray());
                val[2] = new string(refuser.toCharArray());
                if ((daty1.compareTo("") == 0) & (daty2.compareTo("") == 0))
                {
                    return (MapHistorique[])hu.rechercher(a, (object[])val, " order by idHistorique desc", numPage);
                }
                if ((daty1.compareTo("") > 0) & (daty2.compareTo("") == 0))
                {
                    return (MapHistorique[])hu.rechercher(a, (object[])val, " and datehistorique>='" + daty1 + "' order by idHistorique desc", numPage);
                }
                if ((daty1.compareTo("") == 0) & (daty2.compareTo("") > 0))
                {
                    return (MapHistorique[])hu.rechercher(a, (object[])val, " and datehistorique<='" + daty2 + "' order by idHistorique desc", numPage);
                }
                if ((daty1.compareTo("") != 0) & (daty2.compareTo("") != 0))
                {
                    return (MapHistorique[])hu.rechercher(a, (object[])val, " and datehistorique>='" + daty1 + "' and datehistorique<='" + daty2 + "'  order by idHistorique desc", numPage);
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
        }

        public virtual int calculHistoriquePage(string refuser, string refObjet, string objet, string action, string daty1, string daty2)
        {
            try
            {
                HistoriqueUtil hu = new HistoriqueUtil();
                int[] a = { 4, 5, 6, 7 };
                string[] val = new string[a.Length];
                val[3] = new string(refObjet.toCharArray());
                val[0] = new string(objet.toCharArray());
                val[1] = new string(action.toCharArray());
                val[2] = new string(refuser.toCharArray());
                if ((daty1.compareTo("") == 0) & (daty2.compareTo("") == 0))
                {
                    return hu.calculNombreLigne(a, (object[])val, " order by idHistorique desc");
                }
                if ((daty1.compareTo("") > 0) & (daty2.compareTo("") == 0))
                {
                    return hu.calculNombreLigne(a, (object[])val, " and datehistorique>='" + daty1 + "' order by idHistorique desc");
                }
                if ((daty1.compareTo("") == 0) & (daty2.compareTo("") > 0))
                {
                    return hu.calculNombreLigne(a, (object[])val, " and datehistorique<='" + daty2 + "' order by idHistorique desc");
                }
                if ((daty1.compareTo("") != 0) & (daty2.compareTo("") != 0))
                {
                    return hu.calculNombreLigne(a, (object[])val, " and datehistorique>='" + daty1 + "' and datehistorique<='" + daty2 + "'  order by idHistorique desc");
                }
                return 0;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
        }

        public virtual Objet[] findObjet(string obj, string des)
        {
            try
            {
                ObjetUtil ou = new ObjetUtil();
                int[] a = { 1, 2 };
                string[] val = new string[a.Length];
                val[0] = obj;
                val[1] = des;
                return (Objet[])ou.rechercher(a, (object[])val);
            }
            catch (CreateException ex)
            {
                throw new Exception(ex.getMessage());
            }
        }

        public virtual MapRoles[] findRole(string rol)
        {
            return (MapRoles[])(new RoleUtil()).rechercher(1, rol);
        }

        public virtual string createUtilisateurs(string loginuser, string pwduser, string nomuser, string adruser, string teluser, string idrole, string refUser)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                c.setAutoCommit(false);
                MapUtilisateur[] uT = findUtilisateurs("%", loginuser, "%", "%", "%", "%", "%");
                if (uT.Length > 0)
                {
                    throw new Exception("Login déjà utilisé!");
                }
                string passCrypt = null;
                int niveau = (int)JMath.round(JMath.random() * 10.0D);
                int sens = (int)JMath.round(JMath.random());
                if (niveau == 0)
                {
                    niveau = -5;
                }
                if (sens == 0)
                {
                    passCrypt = Utilitaire.cryptWord(pwduser.toLowerCase(), niveau, true);
                }
                else
                {
                    passCrypt = Utilitaire.cryptWord(pwduser.toLowerCase(), niveau, false);
                }
                MapUtilisateur u = new MapUtilisateur(loginuser, passCrypt, nomuser, adruser, teluser, idrole);
                u.insertToTableWithHisto(refUser, c);
                CNAPSUser cnapsUser = new CNAPSUser(idrole, "1", "1", "1", loginuser, "1", u.getTuppleID());
                cnapsUser.insertToTableWithHisto(refUser, c);
                ParamCrypt pc = new ParamCrypt(niveau, sens, u.getTuppleID());
                pc.insertToTable(c);
                c.commit();
                return u.getTuppleID();
            }
            catch (CreateException ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw new Exception(ex.getMessage());
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual string updateUtilisateurs(string iduser, string loginuser, string pwduser, string nomuser, string adruser, string teluser, string idrole, string refUser)
        {
            try
            {
                ParamCrypt[] pc = (ParamCrypt[])(new ParamCryptUtil()).rechercher(4, iduser);
                if (pc.Length == 0)
                {
                    throw new Exception("Pas de cryptage associe");
                }
                string passCrypt = Utilitaire.cryptWord(pwduser, pc[0].getNiveau(), pc[0].getCroissante());
                MapUtilisateur u = new MapUtilisateur(iduser, loginuser, passCrypt, nomuser, adruser, teluser, idrole);
                MapHistorique h = new MapHistorique("Utilisateurs", "update", refUser, u.getTuppleID());
                u.updateToTableWithHisto(h);
                return u.getTuppleID();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
        }

        public virtual int deleteUtilisateurs(string iduser, string refUser)
        {
            return 0;
        }

        public virtual MapUtilisateur[] findUtilisateurs(string refuser, string loginuser, string pwduser, string nomuser, string adruser, string teluser, string idrole)
        {
            try
            {
                int[] a = { 1, 2, 3, 4, 5, 6, 7 };
                string[] val = new string[a.Length];
                val[0] = refuser;
                val[1] = loginuser;
                val[2] = pwduser;
                val[3] = nomuser;
                val[4] = adruser;
                val[5] = teluser;
                val[6] = idrole;
                UtilisateurUtil cu = new UtilisateurUtil();
                return (MapUtilisateur[])cu.rechercher(a, (object[])val);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
        }

        public virtual string createHistorique(string dateHistorique, string heure, string objet, string action, string refuser, string refObjet)
        {
            return null;
        }

        public virtual string updateHistorique(string idHistorique, string dateHistorique, string heure, string objet, string action, string refuser, string refObjet)
        {
            return null;
        }

        public virtual int deleteHistorique(string idHistorique, string refUser)
        {
            return 0;
        }

        public virtual string createHistoriqueEtat(string idMere, string idUser, string idEtat, string dateModification)
        {
            return null;
        }

        public virtual string updateHistoriqueEtat(string idHistoriqueEtat, string idMere, string idUser, string idEtat, string dateModification)
        {
            return null;
        }

        public virtual int deleteHistoriqueEtat(string idHistoriqueEtat, string refUser)
        {
            return 0;
        }

        public virtual HistoriqueEtat[] findHistoriqueEtat(string idHistoriqueEtat, string idMere, string idUser, string idEtat, string dateModification)
        {
            return null;
        }

        public virtual int desactiveUtilisateur(string @ref, string refUser)
        {
            try
            {
                AnnulationUtilisateur au = new AnnulationUtilisateur(@ref);
                MapHistorique h = new MapHistorique("Utilisateurs", "annule", refUser, @ref);
                au.insertToTable(h);
                return 1;
            }
            catch (ErreurDAO ex)
            {
                throw new ErreurDAO(ex.getMessage());
            }
        }

        public virtual int activeUtilisateur(string @ref, string refUser)
        {
            try
            {
                AnnulationUtilisateur[] au = (AnnulationUtilisateur[])(new AnnulationUtilisateurUtil()).rechercher(2, @ref);
                MapHistorique h = new MapHistorique("Utilisateurs", "active", refUser, @ref);
                for (int i = 0; i < au.Length; i++)
                {
                    au[i].deleteToTable(h);
                }
                return 1;
            }
            catch (ErreurDAO ex)
            {
                throw new ErreurDAO(ex.getMessage());
            }
        }

        public virtual MapUtilisateur testeValide(string user, string pass)
        {
            try
            {
                UtilisateurUtil uI = new UtilisateurUtil();
                return uI.testeValide(user, pass);
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception(ex.getMessage());
            }
        }

        public virtual int annulerSortie(string idSortie)
        {
            return 0;
        }

        public virtual int testException()
        {
            HistoriqueUtil hl = new HistoriqueUtil();
            try
            {
                hl.testException();
                return 0;
            }
            catch (Exception ex)
            {
                throw new ErreurDAO(ex.getMessage());
            }
        }

        public virtual int create(ClassMAPTable value1, MapUtilisateur value2)
        {
            return 0;
        }

        public virtual int update(ClassMAPTable value1, MapUtilisateur value2)
        {
            return 0;
        }

        public virtual int delete(ClassMAPTable value1, MapUtilisateur value2)
        {
            return 0;
        }

        public virtual MapUtilisateur testeValide(string user, string pass, string interim, string service)
        {
            throw new UnsupportedOperationException("Unimplemented method 'testeValide'");
        }
    }
}

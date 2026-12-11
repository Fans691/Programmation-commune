using System;
using System.Collections.Generic;
using bean;
using bean.exceptions;
using constante;
using historique;
using JavaCompat;
using lc;
using mg.cnaps.configuration;
using mg.cnaps.notification;
using mg.cnaps.utilisateur;
using utilisateur;
using utilitaire;
using ConstanteEtat = constante.ConstanteEtat;
using Constante = bean.Constante;

namespace user
{
    /// <summary>
    /// user.UserEJBBean : portage de projet-standard (arbiochem-ejb/src/java/user/UserEJBBean.java).
    /// Ce fichier contient les methodes dont le code n'utilise que des classes du framework, avec la meme logique
    /// que le Java. Les membres qui utilisent des classes de l'application (Magasin, Societe, Caisse, LogPersonnel,
    /// Point) et le testLogin complet sont dans la classe de l'application qui derive de celle-ci.
    /// </summary>
    [Serializable]
    public class UserEJBBean : UserEJB
    {
        protected TypeObjet caisse = null;
        protected TypeObjet[] listeSource = null;
        protected MapUtilisateurServiceDirection u;
        protected MapUtilisateur uVue;
        protected Configuration[] listeConfig;
        protected TypeObjet[] listeDirection = null;
        protected string type;
        protected CNAPSUser cnapsUser;
        protected string home_page = "accueil.jsp";
        protected string idDirection;
        private string addrIp;
        private IDictionary<string, string> mapAutoComplete = new Dictionary<string, string>();
        public ValidationException validation;
        protected string homePageUrl;
        protected ActionRole[] actionRole;

        protected string langue;
        protected IDictionary<string, string> mapTraduction;

        public virtual ActionRole[] getActionRole()
        {
            return actionRole;
        }

        public virtual void setActionRole(ActionRole[] actionRole)
        {
            this.actionRole = actionRole;
        }

        public virtual string getLangue()
        {
            return langue;
        }

        public virtual void setLangue(string langue)
        {
            this.langue = langue;
        }

        public virtual IDictionary<string, string> getMapTraduction()
        {
            return mapTraduction;
        }

        public virtual void setMapTraduction(IDictionary<string, string> mapTraduction)
        {
            this.mapTraduction = mapTraduction;
        }

        public virtual string getTraduction(string mot)
        {
            string result = mot;
            if (this.getLangue() != null && this.getLangue().equalsIgnoreCase("fr") == false)
            {
                string valeur = this.getMapTraduction().get(mot);
                if (valeur != null)
                {
                    result = valeur;
                }
            }
            return result;
        }

        public virtual string getHomePageUrl()
        {
            return homePageUrl;
        }

        public virtual void setHomePageUrl(string homePageUrl)
        {
            this.homePageUrl = homePageUrl;
        }

        public virtual TypeObjet[] getListeDirection()
        {
            return listeDirection;
        }

        public virtual void setListeDirection(TypeObjet[] listeDirection)
        {
            this.listeDirection = listeDirection;
        }

        public virtual TypeObjet getCaisse()
        {
            return caisse;
        }

        public virtual void setCaisse(TypeObjet caisse)
        {
            this.caisse = caisse;
        }

        public virtual MapUtilisateurServiceDirection getU()
        {
            return u;
        }

        public virtual void setU(MapUtilisateurServiceDirection u)
        {
            this.u = u;
        }

        public virtual MapUtilisateur getuVue()
        {
            return uVue;
        }

        public virtual void setuVue(MapUtilisateur uVue)
        {
            this.uVue = uVue;
        }

        public virtual Configuration[] getListeConfig()
        {
            return listeConfig;
        }

        public virtual void setListeConfig(Configuration[] listeConfig)
        {
            this.listeConfig = listeConfig;
        }

        public virtual string getType()
        {
            return type;
        }

        public virtual void setType(string type)
        {
            this.type = type;
        }

        public virtual CNAPSUser getCnapsUser()
        {
            return cnapsUser;
        }

        public virtual void setCnapsUser(CNAPSUser cnapsUser)
        {
            this.cnapsUser = cnapsUser;
        }

        public virtual string getHome_page()
        {
            return home_page;
        }

        public virtual void setHome_page(string home_page)
        {
            this.home_page = home_page;
        }

        public virtual TypeObjet[] getListeSource()
        {
            return listeSource;
        }

        public virtual void setListeSource(TypeObjet[] listeSource)
        {
            this.listeSource = listeSource;
        }

        public virtual string insertMereLierFilles(ClassMere mere, ClassFille fille, string[] filles, string colonneFille, string colonneMere)
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                string insertMere = insertMereLierFilles(mere, fille, filles, colonneFille, colonneMere, c);

                c.commit();
                return insertMere;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual string insertMereLierFilles(ClassMere mere, ClassFille fille, string[] filles, string colonneFille, string colonneMere, Connection c)
        {
            try
            {
                ClassFille[] listeClassFilles = (ClassFille[])(CGenUtil.rechercher(fille, null, null, c, " AND ID IN (" + Utilitaire.tabToString(filles, "'", ",") + ")"));
                mere.setFille(listeClassFilles);
                mere.createObject(u.getTuppleID(), c);
                string valeurMere = CGenUtil.getValeurInsert(mere, colonneMere);
                for (int i = 0; i < listeClassFilles.Length; i++)
                {
                    CGenUtil.setValChamp(listeClassFilles[i], CGenUtil.getField(listeClassFilles[i], colonneFille), valeurMere);
                }
                mere.updateToTableWithHisto(u.getTuppleID(), c);
                return mere.getTuppleID();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
        }

        /// <summary>
        /// Verifie le nom d'utilisateur et le mot de passe (historique.UtilisateurUtil.testeValide :
        /// mot de passe chiffre avec le parametrage PARAMCRYPT de l'utilisateur).
        /// </summary>
        public virtual MapUtilisateurServiceDirection testeValide(string user, string pass, string interim, string service, Connection c)
        {
            try
            {
                historique.UtilisateurUtil uI = new UtilisateurUtil(c);
                return (MapUtilisateurServiceDirection)uI.testeValide(user, pass, c);
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception(ex.getMessage());
            }
        }

        public virtual ResultatEtSomme getDataPageMax(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c)
        {
            return getDataPageMax(e, colInt, valInt, numPage, apresWhere, nomColSomme, c, 0);
        }

        public virtual ResultatEtSomme getDataPageMax(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c, int npp)
        {
            e.setMode("select");
            if (ListeColonneTable.getChamp(e, "iduser", c) != null)
            {
                ClassUser temp = (ClassUser)e;
            }
            if (e.getNomTableSelect().compareToIgnoreCase("SIG_TRAVAILLEUR_INFO_COMPLET") == 0)
            {
                return CGenUtil.rechercherPageMaxSansRecap(e, colInt, valInt, numPage, apresWhere, nomColSomme, c, npp);
            }
            return CGenUtil.rechercherPageMax(e, colInt, valInt, numPage, apresWhere, nomColSomme, c, npp);
        }

        public virtual void deleteObjetFille(ClassMAPTable o, Connection conn)
        {
            try
            {
                o.deleteToTableWithHisto(u.getTuppleID(), conn);
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
            }
        }

        public virtual void deleteObjetFille(ClassMAPTable o)
        {
            Connection conn = null;
            try
            {
                conn = new UtilDB().GetConn();
                conn.setAutoCommit(false);
                deleteObjetFille(o, conn);
                conn.commit();
            }
            catch (Exception ex)
            {
                if (conn != null)
                {
                    conn.rollback();
                }
                ex.printStackTrace();
                throw;
            }
            finally
            {
                if (conn != null)
                {
                    conn.close();
                }
            }
        }

        public virtual ResultatEtSomme getDataPageMaxSansRecap(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c, int npp)
        {
            e.setMode("select");
            if (ListeColonneTable.getChamp(e, "iduser", c) != null)
            {
                ClassUser temp = (ClassUser)e;
            }

            return CGenUtil.rechercherPageMaxSansRecap(e, colInt, valInt, numPage, apresWhere, nomColSomme, c, npp);
        }

        public virtual void updateEtat(ClassMAPTable e, int valeurEtat, string id)
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                c.commit();
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual MapUtilisateur getUser()
        {
            return u;
        }

        public virtual object finaliser(ClassMAPTable o, Connection c)
        {
            try
            {
                o.setMode("modif");
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw;
            }
            return null;
        }

        public virtual object finaliser(ClassMAPTable map)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                object ret = finaliser(map, c);
                return ret;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual string createUtilisateurs(string loginuser, string pwduser, string nomuser, string adruser, string teluser, string idrole)
        {
            HistoriqueLocal rl = null;
            try
            {
                if (u.getIdrole().compareTo("dg") == 0)
                {
                    rl = HistoriqueEJBClient.lookupHistoriqueEJBBeanLocal();
                    string s = rl.createUtilisateurs(loginuser, pwduser, nomuser, adruser, teluser, idrole, u.getTuppleID());
                    return s;
                }
                else
                {
                    throw new Exception("ERREUR DE DROIT");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
        }

        public virtual Direction[] findDirection(string idDir, string libelledir, string descdir, string abbrevDir, string idDirecteur, Connection c)
        {
            try
            {
                int[] numChamp = { 1, 2, 3, 5 };
                string[] val = { idDir, libelledir, descdir, abbrevDir };
                DirectionUtil du = new DirectionUtil();
                du.utiliserChampBase();
                return (Direction[])(du.rechercher(numChamp, val, "", c));
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
        }

        public virtual Direction[] findDirection(string idDir, string libelledir, string descdir, string abbrevDir, string idDirecteur)
        {
            try
            {
                int[] numChamp = { 1, 2, 3, 5 };
                string[] val = { idDir, libelledir, descdir, abbrevDir };
                DirectionUtil du = new DirectionUtil();
                du.utiliserChampBase();
                return (Direction[])(du.rechercher(numChamp, val, ""));
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
        }

        public virtual Configuration[] findConfiguration()
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                Configuration[] liste = (Configuration[])(CGenUtil.rechercher(new Configuration(), null, null, c, " order by typeconfig desc"));
                return liste;
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        /// <summary>
        /// Teste les identifiants et initialise l'utilisateur (partie du testLogin Java qui n'utilise que des
        /// classes du framework). L'application redefinit cette methode avec le testLogin complet
        /// (magasin, personnel, societe, caisses).
        /// </summary>
        public virtual void testLogin(string user, string pass, string interim, string service)
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);

                u = testeValide(user, pass, interim, service, c);
                UtilisateurUtil crt = new UtilisateurUtil(c);
                uVue = crt.testeValide("utilisateurVue", user, pass, c);
                type = u.getIdrole();
                if (type.compareToIgnoreCase(bean.Constante.getIdRoleDirecteur()) == 0)
                {
                    Direction[] d = findDirection("", "", "", "", JString.valueOf(u.getRefuser()), c);
                    if (d.Length > 0)
                    {
                        this.setIdDirection(d[0].getIdDir());
                    }
                    else
                    {
                        type = u.getIdrole();
                    }
                }
                CNAPSUser[] cnp = (CNAPSUser[])(CGenUtil.rechercher(new CNAPSUser(), null, null, c, " and id_utilisateur = '" + u.getRefuser() + "'"));
                this.setListeConfig((Configuration[])(CGenUtil.rechercher(new Configuration(), null, null, c, " order by typeconfig desc")));
                TypeObjet crd = new TypeObjet();
                crd.setNomTable("LOG_DIRECTION");
                crd.setId(this.getUser().getAdruser());
                listeDirection = (TypeObjet[])(CGenUtil.rechercher(crd, null, null, c, ""));
                this.cnapsUser = (cnp != null) ? cnp[0] : null;
                this.setHomePageUrl(this.findHomePageServices(u.getIdrole(), c));
                u.setPwduser(getAddrIp());
                MapHistorique histo = new MapHistorique("login", "login", JString.valueOf(u.getRefuser()), JString.valueOf(u.getRefuser()), c);
                histo.setObjet("mg.cnaps.utilisateur.CNAPSUser");
                histo.setAction(histo.getAction() + "-" + getAddrIp());
                histo.insertToTable(c);

                ActionRole[] actionRoles = uVue.getActionRoles(c);
                this.setActionRole(actionRoles);
            }
            catch (Exception ex)
            {
                if (c != null)
                {
                    c.rollback();
                }
                ex.printStackTrace();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual string findHomePageServices(string codeService)
        {
            Connection connection = null;
            try
            {
                connection = (new UtilDB()).GetConn();
                return findHomePageServices(codeService, connection);
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception(ex.getMessage());
            }
            finally
            {
                if (connection != null)
                {
                    connection.close();
                }
            }
        }

        public virtual string findHomePageServices(string codeService, Connection connection)
        {
            try
            {
                HomePageURL[] hommePageList = (HomePageURL[])(CGenUtil.rechercher(new HomePageURL(), null, null, connection, " and idrole = '" + codeService + "'"));
                if (hommePageList != null && hommePageList.Length > 0)
                {
                    this.home_page = hommePageList[0].getUrlpage();
                }
                return this.home_page;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception(ex.getMessage());
            }
        }

        public virtual ResultatEtSomme getDataPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c)
        {
            return getDataPage(e, colInt, valInt, numPage, apresWhere, nomColSomme, c, 0);
        }

        public virtual string testRangUser(ClassMAPTable e, Connection c)
        {
            string retour = "";
            if (e is bean.ClassEtat || e is bean.ClassUser)
            {
                if (e is mg.cnaps.notification.NotificationLibelle)
                {
                    return NotificationService.conditionLectureNotification(u);
                }
                else
                {
                    UtilisateurRole[] utilEnCours = (UtilisateurRole[])(CGenUtil.rechercher(new UtilisateurRole(), null, null, c, " and refuser=" + u.getTuppleID()));
                    if (utilEnCours.Length > 0)
                    {
                        if (utilEnCours[0].getRang() < Constante.getRangMahitaNyHafa())
                        {
                            retour += " and iduser='" + utilEnCours[0].getRefuser() + "' ";
                        }
                    }
                }
            }
            return retour;
        }

        public virtual ResultatEtSomme getDataPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c, int npp)
        {
            e.setMode("select");
            e.setUserEJBBean(this);
            if (ListeColonneTable.getChamp(e, "iduser", c) != null)
            {
                apresWhere = testRangUser(e, c) + apresWhere;
            }
            return e.rechercherPage(colInt, valInt, numPage, apresWhere, nomColSomme, c, npp);
        }

        public virtual ResultatEtSomme getDataPageGroupe(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c)
        {
            e.setMode("select");
            if (ListeColonneTable.getChamp(e, "iduser", c) != null)
            {
                apresWhere = testRangUser(e, c) + apresWhere;
            }
            return CGenUtil.rechercherPageGroupe(e, groupe, sommeGroupe, colInt, valInt, numPage, apresWhere, nomColSomme, ordre, c);
        }

        public virtual ResultatEtSomme getDataPageGroupe(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c, int npp)
        {
            e.setMode("select");
            if (ListeColonneTable.getChamp(e, "iduser", c) != null)
            {
                apresWhere = testRangUser(e, c) + apresWhere;
            }
            return CGenUtil.rechercherPageGroupe(e, groupe, sommeGroupe, colInt, valInt, numPage, apresWhere, nomColSomme, ordre, c, npp);
        }

        public virtual object[] getData(ClassMAPTable e, string req, Connection c)
        {
            e.setMode("select");
            return CGenUtil.rechercher(e, req, c);
        }

        public virtual object[] getData(ClassMAPTable e, string[] colInt, string[] valInt, Connection c, string apresWhere)
        {
            e.setMode("select");
            if (ListeColonneTable.getChamp(e, "iduser", c) != null)
            {
                apresWhere = testRangUser(e, c) + apresWhere;
            }
            if (c == null)
            {
                return CGenUtil.rechercher(e, colInt, valInt, apresWhere);
            }
            return CGenUtil.rechercher(e, colInt, valInt, c, apresWhere);
        }

        public virtual object createObject(ClassMAPTable o)
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                object ob = createObject(o, c);
                c.commit();
                return ob;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual object createObject(ClassMAPTable[] o)
        {
            return null;
        }

        public virtual object createObject(ClassMAPTable o, Connection c)
        {
            bool estAutorise = ActionRole.estAutorise(this.getActionRole(), this.getuVue(), "insert", o);
            if (estAutorise == false) throw new Exception("Action de creation non autorise de " + this.getuVue().getLoginuser() + " sur l objet " + o.getNomTable());
            if (u.getRang() < 1)
            {
                throw new Exception("ERREUR DE DROIT");
            }
            try
            {
                o.setUserEJBBean(this);
                if (o.getMode() != null && o.getMode().compareToIgnoreCase("annul") == 0)
                {
                    o.setMode("annul");
                    CreateObject.createObject(o, c, u, this, listeConfig, getListeSource());
                    return ValiderObject.validerObject(c, o, this, uVue, listeConfig);
                }
                else
                {
                    o.setMode("modif");
                    return CreateObject.createObject(o, c, u, this, listeConfig, getListeSource());
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw;
            }
        }

        public virtual object updateObject(ClassMAPTable o)
        {
            Connection c = null;

            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                updateObject(o, c);
                c.commit();
                return o;
            }
            catch (Exception ex)
            {
                c.rollback();
                ex.printStackTrace();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual object updateObjectSimple(ClassMAPTable o, Connection c)
        {
            try
            {
                return UpdateObject.updateObject(o, c, u, this);
            }
            catch (Exception ex)
            {
                c.rollback();
                ex.printStackTrace();
                throw;
            }
        }

        public virtual object updateObjectSimple(ClassMAPTable o)
        {
            Connection c = null;
            bool estAutorise = ActionRole.estAutorise(this.getActionRole(), this.getuVue(), "update", o);
            if (estAutorise == false) throw new Exception("Action de modification non autorise de " + this.getuVue().getLoginuser() + " sur l objet " + o.getNomTable());
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                updateObjectSimple(o, c);
                c.commit();
                return o;
            }
            catch (Exception ex)
            {
                c.rollback();
                ex.printStackTrace();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual object validerObject(ClassMAPTable o)
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                object ob = validerObject(o, c);
                c.commit();
                return ob;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual object validerObject(ClassMAPTable o, Connection c)
        {
            bool estAutorise = ActionRole.estAutorise(this.getActionRole(), this.getuVue(), "validate", o);
            if (estAutorise == false) throw new Exception("Action de validation non autorise de " + this.getuVue().getLoginuser() + " sur l objet " + o.getNomTable());
            try
            {
                o.setUserEJBBean(this);
                return ValiderObject.validerObject(c, o, this, u, listeConfig);
            }
            catch (Exception ex)
            {
                c.rollback();
                ex.printStackTrace();
                throw;
            }
        }

        // ---- Operations multiples (mere / filles, listes d'objets) : UserEJBBean.java ----

        public virtual void setEtat(ClassEtat o, int paramT)
        {
            string nomChamp = "etat";
            o.setValChamp(nomChamp, paramT);
        }

        public virtual object updateObjectMultiple(ClassMAPTable mere, string colonneMere, ClassMAPTable[] fille, Connection c)
        {
            bool inn = false;
            object ret = null;
            try
            {
                bool estAutorise = ActionRole.estAutorise(this.getActionRole(), this.getuVue(), "update", mere);
                if (estAutorise == false) throw new Exception("Action de modification non autorise de " + this.getuVue().getLoginuser() + " sur l objet " + mere.getNomTable());
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    c.setAutoCommit(false);
                    inn = true;
                }
                object idmere = updateObject(mere, c);
                ret = updateObjectMultiple(fille, colonneMere, ((ClassMAPTable)idmere).getTuppleID(), c);
                ret = idmere;
                if (inn)
                {
                    c.commit();
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                if (inn && c != null)
                {
                    c.rollback();
                }
                throw;
            }
            finally
            {
                if (inn && c != null)
                {
                    c.close();
                }
            }
            return ret;
        }

        public virtual object updateObjectMultiple(ClassMAPTable mere, string colonneMere, ClassMAPTable[] fille)
        {
            return updateObjectMultiple(mere, colonneMere, fille, null);
        }

        public virtual object deleteObjectMultiple(ClassMAPTable mere, ClassMAPTable[] fille, Connection c)
        {
            bool inn = false;
            object ret = null;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    c.setAutoCommit(false);
                    inn = true;
                }
                ((ClassMere)mere).deleteFille(fille, this.getUser().getTuppleID(), c);
                ret = mere;
                if (inn)
                {
                    c.commit();
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                if (inn && c != null)
                {
                    c.rollback();
                }
                throw;
            }
            finally
            {
                if (inn && c != null)
                {
                    c.close();
                }
            }
            return ret;
        }

        public virtual object deleteObjectMultiple(ClassMAPTable mere, ClassMAPTable[] fille)
        {
            return deleteObjectMultiple(mere, fille, null);
        }

        /// <summary>Modifie ou insere chaque objet selon l'existence de son identifiant, en le liant a la mere.</summary>
        public virtual object[] updateObjectMultiple(ClassMAPTable[] o, string colonneMere, string idmere, Connection c)
        {
            try
            {
                object[] ret = new object[o.Length];
                for (int i = 0; i < o.Length; i++)
                {
                    o[i].setValChamp(colonneMere, idmere);
                    if (!o[i].getTuppleID().Equals(""))
                    {
                        ret[i] = updateObject(o[i], c);
                    }
                    else
                    {
                        ret[i] = createObject(o[i], c);
                    }
                }
                return ret;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
        }

        public virtual int validerObjectMultiple(ClassEtat[] o, Connection c)
        {
            try
            {
                bool estAutorise = ActionRole.estAutorise(this.getActionRole(), this.getuVue(), "validate", o[0]);
                if (estAutorise == false) throw new Exception("Action de validation non autorise de " + this.getuVue().getLoginuser() + " sur l objet " + o[0].getNomTable());
                for (int i = 0; i < o.Length; i++)
                {
                    ClassEtat map = ((ClassEtat[])CGenUtil.rechercher(o[i], null, null, c, ""))[0];
                    map.setMode("modif");
                    setEtat(map, ConstanteEtat.getEtatValider());
                    map.validerObject(u.getTuppleID(), c);
                }
                return 1;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception(ex.getMessage());
            }
        }

        public virtual int validerObjectMultiple(ClassEtat[] o)
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                int r = validerObjectMultiple(o, c);
                c.commit();
                return r;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual void deleteObjectMultiple(ClassMAPTable[] o)
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                for (int i = 0; i < o.Length; i++)
                {
                    deleteObject(o[i], c);
                }
                c.commit();
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual object createObjectMultiple(ClassMAPTable[] o)
        {
            Connection c = null;
            object[] ret = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                ret = createObjectMultiple(o, c);
                c.commit();
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
            return ret;
        }

        public virtual object updateObjectMultiple(ClassMAPTable[] o)
        {
            Connection c = null;
            object[] ret = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                ret = updateObjectMultiple(o, c);
                c.commit();
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
            return ret;
        }

        public virtual object[] updateObjectMultiple(ClassMAPTable[] o, Connection c)
        {
            try
            {
                object[] ret = new object[o.Length];
                for (int i = 0; i < o.Length; i++)
                {
                    ret[i] = updateObject(o[i], c);
                }
                return ret;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
        }

        public virtual object createObjectMultiple(ClassMAPTable mere, string colonneMere, ClassMAPTable[] fille)
        {
            Connection c = null;
            object ret = null;
            bool estMereFille = false;
            bool estAutorise = ActionRole.estAutorise(this.getActionRole(), this.getuVue(), "insert", mere);
            if (estAutorise == false) throw new Exception("Action de creation non autorise de " + this.getuVue().getLoginuser() + " sur l objet " + mere.getNomTable());
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                if (mere is ClassMere && fille.Length > 0 && fille[0] is ClassFille)
                {
                    if (mere is ClassEtat)
                    {
                        mere.setValChamp("etat", ConstanteEtat.getEtatCreer());
                        mere.setValChamp("iduser", u.getTuppleID());
                    }
                    ((ClassMere)mere).setFille(Array.ConvertAll(fille, f => (ClassFille)f));   // Java : (ClassFille[]) fille
                    estMereFille = true;
                }
                object idmere = createObject(mere, c);
                string id = null;
                if (idmere != null)
                {
                    id = ((ClassMAPTable)idmere).getTuppleID();
                }
                if (estMereFille == false || (estMereFille == true && (((ClassMere)mere).getLiaisonFille() == null || ((ClassMere)mere).getLiaisonFille().compareToIgnoreCase("") == 0))) ret = createObjectMultiple(fille, colonneMere, id, c);
                ret = idmere;
                c.commit();
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
            return ret;
        }

        /// <summary>Enregistre une liste d'objets filles en les liant a l'id de la mere.</summary>
        public virtual object[] createObjectMultiple(ClassMAPTable[] o, string colonneMere, string idmere, Connection c)
        {
            try
            {
                object[] ret = new object[o.Length];
                for (int i = 0; i < o.Length; i++)
                {
                    o[i].setValChamp(colonneMere, idmere);
                    ret[i] = createObject(o[i], c);
                }
                return ret;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
        }

        public virtual void createObjectFilleMultiple(string idMere, string colonneMere, ClassMAPTable[] fille)
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                createObjectMultiple(fille, colonneMere, idMere, c);
                c.commit();
            }
            catch (Exception e)
            {
                e.printStackTrace();
                c.rollback();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual object[] createObjectMultiple(ClassMAPTable[] o, Connection c)
        {
            try
            {
                object[] ret = new object[o.Length];
                for (int i = 0; i < o.Length; i++)
                {
                    ret[i] = createObject(o[i], c);
                }
                return ret;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
        }

        /// <summary>Cree plusieurs objets de categorie (<see cref="TypeObjet"/>).</summary>
        public virtual void createTypeObjetMultiple(string nomTable, string proc, string pref, string[] typ, string[] desc)
        {
            Connection c = null;
            int verif = 0;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    c.setAutoCommit(false);
                    verif = 1;
                }
                for (int i = 0; i < typ.Length; i++)
                {
                    this.createTypeObjet(nomTable, proc, pref, typ[i], desc[i], c);
                }
            }
            catch (Exception)
            {
                if (c != null && verif == 1)
                {
                    c.rollback();
                }
                throw;
            }
            finally
            {
                if (c != null && verif == 1)
                {
                    c.close();
                }
            }
        }

        /// <summary>Cree un objet de categorie (<see cref="TypeObjet"/>).</summary>
        public virtual string createTypeObjet(string nomTable, string proc, string pref, string typ, string desc, Connection c)
        {
            if (u.getRang() >= 4)
            {
                if (typ.compareTo("") == 0)
                {
                    throw new Exception("Le champs Libelle est obligatoire");
                }
                TypeObjet to = new TypeObjet(nomTable, proc, pref, typ, desc);
                string refuser = u.getTuppleID();
                if (refuser != null && refuser.contains("/"))
                {
                    string[] g = Utilitaire.split(u.getTuppleID(), "/");
                    refuser = g[0];
                }
                MapHistorique histo = new MapHistorique(nomTable, "Insertion par " + u.getTuppleID(), refuser, to.getId());
                histo.setObjet("bean.TypeObjet");
                to.insertToTable(histo, c);
                string s = to.getId();
                return s;
            }
            else
            {
                throw new Exception("ERREUR DE DROIT");
            }
        }

        public virtual void validerObjectTous(ClassEtat etat, Connection c)
        {
            try
            {
                string[] colInt = { "etat" };
                string[] valInt = { "1", "1" };
                ClassEtat[] liste = (ClassEtat[])CGenUtil.rechercher(etat, colInt, valInt, c, "");
                for (int i = 0; i < liste.Length; i++)
                {
                    liste[i].validerObject(this.getUser().getTuppleID(), c);
                }
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw;
            }
        }

        public virtual void validerObjectTous(ClassEtat etat)
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                validerObjectTous(etat, c);
                c.commit();
            }
            catch (Exception)
            {
                if (c != null)
                {
                    c.rollback();
                }
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual void testClotureEtat(ClassMAPTable o, Connection c)
        {
            try
            {
                string id = o.getValInsert("id");
                ClassMAPTable cl = (ClassMAPTable)JClass.forName(o.getClassName()).newInstance();
                cl.setNomTable(o.getNomTable());
                ClassMAPTable[] liste = (ClassMAPTable[])(CGenUtil.rechercher(cl, null, null, c, " and id = '" + id + "'"));
                if (liste.Length == 0)
                {
                    throw new Exception("Objet inexistante");
                }
                if (o.GetType().getSuperclass().getSimpleName().compareToIgnoreCase("ClassEtat") == 0)
                {
                    if (Utilitaire.stringToInt(liste[0].getValInsert("etat")) == ConstanteEtat.getEtatAnnuler())
                    {
                        throw new Exception("Impossible de cloturer. Objet annulé");
                    }
                    if (Utilitaire.stringToInt(liste[0].getValInsert("etat")) >= ConstanteEtat.getEtatCloture())
                    {
                        throw new Exception("Impossible de cloturer. Objet déjà visé ou rejeté ou cloturé");
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.getMessage());
            }
        }

        public virtual void ContollerPaiement(ClassMAPTable o, Connection c)
        {
            try
            {
                string id = o.getValInsert("id");
                ClassMAPTable cl = (ClassMAPTable)JClass.forName(o.getClassName()).newInstance();
                cl.setNomTable(o.getNomTable());
                ClassMAPTable[] liste = (ClassMAPTable[])(CGenUtil.rechercher(cl, null, null, c, " and " + o.getAttributIDName() + "='" + o.getTuppleID() + "'"));
                if (liste.Length == 0 || liste == null)
                {
                    throw new Exception("Objet non existant dans " + cl.getNomTable());
                }
                if (o.GetType().getSuperclass().getSimpleName().compareToIgnoreCase("ClassEtat") == 0)
                {
                    if (Utilitaire.stringToInt(liste[0].getValInsert("etat")) == ConstanteEtat.getEtatAnnuler())
                    {
                        throw new Exception("Impossible de payer. Objet annule");
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.getMessage());
            }
        }

        public virtual object cloturerObject(ClassMAPTable o, Connection c)
        {
            if (u.getRang() < 6)
            {
                throw new Exception("ERREUR DE DROIT");
            }
            testClotureEtat(o, c);
            try
            {
                o.setMode("modif");
                if (o is ClassEtat)
                {
                    ClassEtat cet = (ClassEtat)o;
                    cet.cloturerObject(this.getUser().getTuppleID(), c);
                }
                c.commit();
                return o;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw;
            }
        }

        public virtual object payerObject(ClassMAPTable o, Connection c)
        {
            if (u.getRang() < 6)
            {
                throw new Exception("ERREUR DE DROIT");
            }
            ContollerPaiement(o, c);
            ClassEtat[] lo = null;
            object value = o;
            try
            {
                o.setMode("modif");
                if (o is ClassEtat)
                {
                    ClassEtat cet = (ClassEtat)o;
                    lo = (ClassEtat[])(CGenUtil.rechercher(cet, null, null, c, " and " + o.getAttributIDName() + "='" + o.getTuppleID() + "'"));
                    if (lo != null || lo.Length > 0)
                    {
                        cet = lo[0];
                        value = cet.payerObject(this.getUser().getTuppleID(), c);
                    }
                }
                c.commit();
                return value;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw;
            }
        }

        public virtual object payerObject(ClassMAPTable o)
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                object ob = payerObject(o, c);
                c.commit();
                return ob;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual object cloturerObject(ClassMAPTable o)
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                object ob = cloturerObject(o, c);
                c.commit();
                return ob;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual void deleteObject(ClassMAPTable o)
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                deleteObject(o, c);
                c.commit();
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual bool isSuperUser()
        {
            return u.isSuperUser();
        }

        public virtual void setIdDirection(string idDirection)
        {
            this.idDirection = idDirection;
        }

        public virtual string getIdDirection()
        {
            return idDirection;
        }

        public virtual void deleteUploadedPj(string nomtable, string id)
        {
            Connection con = null;
            try
            {
                con = new UtilDB().GetConn();
                con.setAutoCommit(false);
                UploadPj up = new UploadPj(nomtable);
                UploadPj[] fichiers = (UploadPj[])(CGenUtil.rechercher(up, null, null, con, " AND ID = '" + id + "'"));
                MapHistorique h = new MapHistorique(nomtable, "delete", u.getTuppleID(), id);
                h.setObjet("bean.UploadPj");
                fichiers[0].deleteToTable(con);
                con.commit();
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                con.rollback();
                throw;
            }
            finally
            {
                if (con != null)
                {
                    con.close();
                }
            }
        }

        public virtual object updateObject(ClassMAPTable o, Connection c)
        {
            try
            {
                bool estAutorise = ActionRole.estAutorise(this.getActionRole(), this.getuVue(), "update", o);
                if (estAutorise == false) throw new Exception("Action de mise e jour non autorise de " + this.getuVue().getLoginuser() + " sur l objet " + o.getNomTable());
                return UpdateObject.updateObject(o, c, u, this);
            }
            catch (Exception ex)
            {
                c.rollback();
                ex.printStackTrace();
                throw;
            }
        }

        public virtual string getAddrIp()
        {
            return addrIp;
        }

        public virtual void setAddrIp(string addrIp)
        {
            this.addrIp = addrIp;
        }

        public virtual void testDelete(ClassMAPTable o, Connection c)
        {
            try
            {
                if (o.GetType().getSuperclass().getSimpleName().compareToIgnoreCase("ClassEtat") == 0)
                {
                    string id = o.getValInsert("id");
                    ClassMAPTable[] liste = (ClassMAPTable[])(CGenUtil.rechercher(o, null, null, c, ""));
                    if (liste.Length == 0)
                    {
                        throw new Exception("Objet inexistant");
                    }
                    if (Utilitaire.stringToInt(liste[0].getValInsert("etat")) >= ConstanteEtat.getEtatValider())
                    {
                        throw new Exception("IMPOSSIBLE DE SUPPRIMER. OBJET DEJA VISER");
                    }
                }
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw;
            }
        }

        public virtual void deleteObject(ClassMAPTable o, Connection c)
        {
            try
            {
                testDelete(o, c);
                ClassMAPTable[] liste = (ClassMAPTable[])(CGenUtil.rechercher(o, null, null, c, ""));
                if (liste.Length > 0)
                {
                    liste[0].deleteToTableWithHisto(u.getTuppleID(), c);
                }
                else
                {
                    throw new Exception("Erreur durant la suppression, Objet introuvable");
                }
            }
            catch (Exception ex)
            {
                if (c != null)
                {
                    c.rollback();
                }
                ex.printStackTrace();
                throw;
            }
        }

        public virtual ResultatEtSomme getDataPageGroupeMultiple(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c)
        {
            return CGenUtil.rechercherPageGroupeM(e, groupe, sommeGroupe, colInt, valInt, numPage, apresWhere, nomColSomme, ordre, c);
        }

        public virtual ResultatEtSomme getDataPageGroupeMultiple(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c, int npp)
        {
            return CGenUtil.rechercherPageGroupeM(e, groupe, sommeGroupe, colInt, valInt, numPage, apresWhere, nomColSomme, ordre, c, npp);
        }

        public virtual ResultatEtSomme getDataPageGroupeMultiple(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c, int npp, string count)
        {
            return CGenUtil.rechercherPageGroupeM(e, groupe, sommeGroupe, colInt, valInt, numPage, apresWhere, nomColSomme, ordre, c, npp, count);
        }

        public virtual object annulerObject(ClassMAPTable o)
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                o = o.getById(o.getTuppleID(), null, c);
                if (o is ClassEtat)
                {
                    ((ClassEtat)o).annuler(this.getUser().getTuppleID(), c);
                }
                c.commit();
                return o;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual void testValidationEtat(ClassMAPTable o, Connection c)
        {
            try
            {
                string id = o.getValInsert("id");
                ClassMAPTable cl = (ClassMAPTable)JClass.forName(o.getClassName()).newInstance();
                cl.setNomTable(o.getNomTable());
                ClassMAPTable[] liste = (ClassMAPTable[])(CGenUtil.rechercher(cl, null, null, c, " and id = '" + id + "'"));

                if (liste.Length == 0)
                {
                    throw new Exception("Objet inexistant");
                }
                if (o.GetType().getSuperclass().getSimpleName().compareToIgnoreCase("ClassEtat") == 0)
                {
                    int ret = Utilitaire.stringToInt(liste[0].getValInsert("etat")) % 10;
                    if (Utilitaire.stringToInt(liste[0].getValInsert("etat")) == ConstanteEtat.getEtatAnnuler())
                    {
                        throw new Exception("IMPOSSIBLE DE VISER. OBJET ANNULE");
                    }
                    if (ret == 0 && Utilitaire.stringToInt(liste[0].getValInsert("etat")) > 0)
                    {
                        throw new Exception("IMPOSSIBLE DE VISER. OBJET REJETE");
                    }
                    if (Utilitaire.stringToInt(liste[0].getValInsert("etat")) >= ConstanteEtat.getEtatValider())
                    {
                        throw new Exception("IMPOSSIBLE DE VISER. OBJET DEJA VISE");
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.getMessage());
            }
        }

        public virtual object annulerObject(ClassMAPTable o, Connection c)
        {
            if (testRestriction(u.getIdrole(), "ACT000005", o.getNomTable(), c) == 1)
            {
                throw new Exception("ERREUR DE DROIT");
            }
            testValidationEtat(o, c);
            try
            {
                o.setMode("modif");
                if (o is ClassEtat)
                {
                    ((ClassEtat)o).annuler(this.getUser().getTuppleID(), c);
                }
                return o;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
        }

        public virtual void updateEtat(ClassMAPTable e, int valeurEtat, string id, Connection c)
        {
            e.setValChamp("etat", valeurEtat);
            e.updateToTableWithHisto(this.getUser().getTuppleID(), c);
        }

        public virtual void annulerVisa(ClassMAPTable o)
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                this.annulerVisa(o, c);
                c.commit();
            }
            catch (Exception)
            {
                c.rollback();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual void annulerVisa(ClassMAPTable o, Connection c)
        {
            string id = o.getValInsert("id");
            o.setValChamp("id", id);

            if (o is ClassEtat)
            {
                ClassEtat[] liste = (ClassEtat[])(CGenUtil.rechercher(o, null, null, c, ""));

                if (liste.Length == 0)
                {
                    throw new Exception("Objet inexistante");
                }

                liste[0].annulerValidation("" + u.getRefuser(), c);
            }
        }

        public virtual void ajouterMenuUtilisateur(string utilisateur, string menus, string role, string acces)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();

                string[] user = utilisateur.split(";");
                string[] menu = menus.split(";");

                string req = Utilitaire.tabToString(menu, "'", ",");
                string req2 = Utilitaire.tabToString(user, "'", ",");
                global::utilisateur.UserMenu[] listE = (global::utilisateur.UserMenu[])(CGenUtil.rechercher(new global::utilisateur.UserMenu(), null, null, c, " and IDMENU in (" + req + ") and REFUSER in (" + req2 + ")"));
                if (user != null && user.Length > 0)
                {
                    for (int i = 0; i < user.Length; i++)
                    {
                        if (menu != null && menu.Length > 0)
                        {
                            for (int j = 0; j < menu.Length; j++)
                            {
                                string idmenu = isExistMenu(listE, menu[j], user[i]);
                                if (idmenu == null)
                                {
                                    global::utilisateur.UserMenu um = new global::utilisateur.UserMenu(role, menu[j], "", "", Integer.parseInt(acces), user[i]);
                                    um.setNomTable("usermenu");
                                    um.construirePK(c);
                                    um.insertToTableWithHisto(u.getTuppleID(), c);
                                }
                                else
                                {
                                    global::utilisateur.UserMenu um = new global::utilisateur.UserMenu(role, menu[j], "", "", Integer.parseInt(acces), user[i]);
                                    um.setNomTable("usermenu");
                                    um.setId(idmenu);
                                    um.updateToTableWithHisto(u.getTuppleID(), c);
                                }
                            }
                        }
                        else
                        {
                            throw new Exception("Veuillez choisir au moin un menu");
                        }
                    }
                }
                else
                {
                    throw new Exception("Veuillez choisir au moin un utilisateur");
                }

                c.commit();
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        /// <summary>Java compare les refuser avec == (references) : meme comportement avec ReferenceEquals.</summary>
        public virtual string isExistMenu(global::utilisateur.UserMenu[] listE, string menu, string refuser)
        {
            for (int i = 0; i < listE.Length; i++)
            {
                if (listE[i].getIdmenu().compareToIgnoreCase(menu) == 0 && ReferenceEquals(listE[i].getRefuser(), refuser))
                {
                    return listE[i].getId();
                }
            }
            return null;
        }

        public virtual object dupliquerObject(ClassMAPTable o, string mapFille, string nomColonneMere)
        {
            Connection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.setAutoCommit(false);
                object ob = dupliquerObject(o, mapFille, nomColonneMere, c);
                c.commit();
                return ob;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual object dupliquerObject(ClassMAPTable o, string mapFille, string nomColonneMere, Connection c)
        {
            try
            {
                o.setMode("modif");
                string id = o.getValInsert("id");
                if (o is bean.ClassMere)
                {
                    ClassMere mere = (ClassMere)(JClass.forName(o.getClassName()).newInstance());
                    mere.setValChamp("id", id);
                    mere.setNomTable(o.getNomTable());

                    ClassMere[] liste = (ClassMere[])(CGenUtil.rechercher(mere, null, null, c, ""));

                    if (liste.Length == 0)
                    {
                        throw new Exception("Objet inexistant");
                    }

                    o = liste[0].dupliquer(u.getTuppleID(), c);

                    return o.getValInsert("id");
                }
                if (o.GetType().getSuperclass().getSimpleName().compareToIgnoreCase("ClassEtat") == 0)
                {
                    ClassEtat te = (ClassEtat)(JClass.forName(o.getClassName()).newInstance());
                    te.setValChamp("id", id);
                    te.setNomTable(o.getNomTable());
                    ClassEtat[] liste = (ClassEtat[])(CGenUtil.rechercher(te, null, null, c, ""));
                    liste[0].setEtat(1);
                    liste[0].construirePK(c);
                    liste[0].insertToTableWithHisto(u.getTuppleID(), c);

                    if (liste.Length == 0)
                    {
                        throw new Exception("Objet inexistant");
                    }
                    if (mapFille.compareToIgnoreCase("") != 0)
                    {
                        ClassMAPTable mf = (ClassMAPTable)(JClass.forName(mapFille).newInstance());
                        ClassMAPTable[] liste_mf = (ClassMAPTable[])(CGenUtil.rechercher(mf, null, null, c, " and " + nomColonneMere + " = '" + te.getValInsert("id") + "'"));
                        for (int i = 0; i < liste_mf.Length; i++)
                        {
                            liste_mf[i].setValChamp(nomColonneMere, liste[0].getValInsert("id"));
                            liste_mf[i].construirePK(c);
                            liste_mf[i].insertToTableWithHisto(u.getTuppleID(), c);
                        }
                    }
                    return liste[0].getValInsert("id");
                }
                else
                {
                    ClassMAPTable t = (ClassMAPTable)(JClass.forName(o.getClassName()).newInstance());
                    t.setValChamp("id", id);
                    ClassMAPTable[] liste = (ClassMAPTable[])(CGenUtil.rechercher(t, null, null, c, ""));
                    liste[0].construirePK(c);
                    liste[0].insertToTableWithHisto(u.getTuppleID(), c);

                    if (liste.Length == 0)
                    {
                        throw new Exception("Objet inexistant");
                    }
                    if (mapFille.compareToIgnoreCase("") != 0)
                    {
                        ClassMAPTable mf = (ClassMAPTable)(JClass.forName(mapFille).newInstance());
                        ClassMAPTable[] liste_mf = (ClassMAPTable[])(CGenUtil.rechercher(mf, null, null, c, " and " + nomColonneMere + " = '" + t.getValInsert("id") + "'"));
                        for (int i = 0; i < liste_mf.Length; i++)
                        {
                            liste_mf[i].setValChamp(nomColonneMere, liste[0].getValInsert("id"));
                            liste_mf[i].construirePK(c);
                            liste_mf[i].insertToTableWithHisto(u.getTuppleID(), c);
                        }
                    }
                    return liste[0].getValInsert("id");
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
        }

        public virtual int testRestriction(string user, string permission, string table, Connection con)
        {
            throw new UnsupportedOperationException("Not supported yet.");
        }

        public virtual object createObject(ClassMAPTable o, string action)
        {
            throw new UnsupportedOperationException("Not supported yet.");
        }

        public virtual ValidationException getValidation()
        {
            return validation;
        }

        public virtual void setValidation(ValidationException validation)
        {
            this.validation = validation;
        }

        public virtual void ejbRemove()
        {
        }

        public virtual IDictionary<string, string> getMapAutoComplete()
        {
            return mapAutoComplete;
        }

        public virtual void setMapAutoComplete(IDictionary<string, string> mapAutoComplete)
        {
            this.mapAutoComplete = mapAutoComplete;
        }

        public virtual void changeState(ClassMAPTable o, string acte)
        {
            if (o is ClassEtat)
            {
                Connection con = null;
                try
                {
                    con = new UtilDB().GetConn();
                    con.setAutoCommit(false);
                    o = o.getById(o.getTuppleID(), null, con);
                    ((ClassEtat)o).changeState(acte, u.getTuppleID(), con);
                    con.commit();
                }
                catch (AlertException)
                {
                    throw;
                }
                catch (Exception e)
                {
                    if (con != null)
                    {
                        con.rollback();
                    }
                    e.printStackTrace();
                    throw;
                }
                finally
                {
                    if (con != null)
                    {
                        con.close();
                    }
                }
            }
            else throw new Exception("L'entité à changer d'état n'est pas un ClassEtat");
        }

        public virtual ClassMAPTable[] getDataPage(ClassMAPTable e, string requete, Connection c)
        {
            return (ClassMAPTable[])(CGenUtil.rechercher(e, requete, c));
        }
    }
}

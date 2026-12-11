using System;
using System.Collections.Generic;
using System.Reflection;
using bean;
using JavaCompat;
using user;
using utilitaire;
using Champ = affichage.Champ;
using BeanChamp = bean.Champ;

namespace affichage
{
    public class PageInsert : Page
    {
        protected internal string champReturn;
        protected internal string champUrl;
        private ClassMAPTable critere;

        public virtual ClassMAPTable getCritere()
        {
            return this.critere;
        }

        public virtual void setCritere(ClassMAPTable critere)
        {
            this.critere = critere;
        }

        public virtual string getChampReturn()
        {
            return this.champReturn;
        }

        public virtual void setChampReturn(string champReturn)
        {
            this.champReturn = champReturn;
        }

        public virtual string getChampUrl()
        {
            return this.champUrl;
        }

        public virtual void setChampUrl(string champUrl)
        {
            this.champUrl = champUrl;
        }

        public PageInsert() { }

        public PageInsert(ClassMAPTable o, HttpServletRequest req, UserEJB u)
        {
            setUtilisateur(u);
            setReq(req);
            if (req.getParameter("acte") != null && req.getParameter("acte").equalsIgnoreCase("update"))
            {
                setCritere(o);
                makeCritere();
                getData();
                makeFormulaireUpt();
                if (getFormu().getChamp("id") != null)
                {
                    getFormu().getChamp("id").setAutre("readonly");
                }
            }
            else if (req.getParameter("acte") != null && req.getParameter("acte").equalsIgnoreCase("dupliquer"))
            {
                setCritere(o);
                makeCritere();
                getData();
                getBase().setTuppleId(null);
                makeFormulaireUpt();
                if (getFormu().getChamp(getBase().getAttributIDName()) != null)
                {
                    getFormu().getChamp(getBase().getAttributIDName()).setDefaut(null);
                    getFormu().getChamp(getBase().getAttributIDName()).setValeur(null);
                }
            }
            else
            {
                setBase(o);
                makeFormulaire();
            }
        }

        public PageInsert(ClassMAPTable o, HttpServletRequest req)
        {
            setBase(o);
            setReq(req);
            makeFormulaire();
        }

        public virtual void makeFormulaireFF() { }

        public virtual void makeFormulaire()
        {
            setChampReturn(getReq().getParameter("champReturn"));
            setChampUrl(getReq().getParameter("champUrl"));
            this.formu = new Formulaire();
            Champ[] t = null;
            BeanChamp[] f = ListeColonneTable.getFromListe(getBase(), null);
            t = new Champ[f.Length - 1];
            int nbElement = 0;
            for (int i = 0; i < t.Length + 1; i++)
            {
                if (f[i].getNomColonne().compareToIgnoreCase(getBase().getAttributIDName()) != 0)
                {
                    if (f[i].getTypeJava().compareToIgnoreCase("double") == 0 || f[i].getTypeJava().compareToIgnoreCase("int") == 0 || f[i].getTypeJava().compareToIgnoreCase("float") == 0)
                    {
                        t[nbElement] = new ChampCalcul(f[i].getNomColonne());
                    }
                    else if (f[i].getTypeJava().compareToIgnoreCase("java.sql.Date") == 0)
                    {
                        t[nbElement] = new ChampDate(f[i].getNomColonne());
                    }
                    else
                    {
                        t[nbElement] = new Champ(f[i].getNomColonne());
                        t[nbElement].setLibelle(f[i].getNomColonne());
                        t[nbElement].setValeur("");
                    }
                    t[nbElement].setUserEJB(getUtilisateur());
                    t[nbElement].setAttribut(f[i].getNomClasse());
                    nbElement++;
                }
            }
            this.formu.setListeChamp(t);
            this.formu.setObjet(getBase());
        }

        public virtual void makeFormulaireUpt()
        {
            this.formu = new Formulaire();
            Champ[] t = null;
            BeanChamp[] f = ListeColonneTable.getFromListe(getBase(), null);
            t = new Champ[f.Length];
            for (int i = 0; i < t.Length; i++)
            {
                t[i] = new Champ(f[i].getNomColonne());
                t[i].setLibelle(f[i].getNomColonne());
                t[i].setUserEJB(getUtilisateur());
                if (f[i].getNomColonne().compareToIgnoreCase(getBase().getAttributIDName()) == 0)
                {
                    t[i].setAutre("readonly");
                }
                if (f[i].getTypeJava().compareToIgnoreCase("java.sql.Date") == 0)
                {
                    object ret = CGenUtil.getValeurFieldByMethod(getBase(), f[i].getNomColonne());
                    string valDate = null; if (ret != null) valDate = JString.valueOf(ret);
                    t[i] = new ChampDate(f[i].getNomColonne(), "UPDATE");
                    t[i].setLibelle(f[i].getNomColonne());
                    t[i].setValeur(valDate);
                }
                if (f[i].getTypeJava().compareToIgnoreCase("double") == 0)
                {
                    double val = (double)CGenUtil.getValeurFieldByMethod(getBase(), f[i].getNomColonne());
                    t[i].setValeur(Utilitaire.doubleWithoutExponential(val));
                }
                else
                {
                    t[i].setValeur(JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase(), f[i].getNomColonne())));
                }
                t[i].setAttribut(f[i].getNomClasse());
            }
            this.formu.setListeChamp(t);
            this.formu.setObjet(this.critere);
        }

        public virtual void preparerDataFormu()
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                this.formu.getAllData(c);
            }
            catch (Exception)
            {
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

        public override void makeHtml() { }

        public virtual void setFichierUpload()
        {
            getBase().setFichierUploadInsert(getParamSansNull("fichierUploadInsert"));
            getBase().setFichierUploadInsertData(getParamSansNull("fichierUploadInsertData"));
            getBase().setFichierUploadInsertName(getParamSansNull("fichierUploadInsertName"));
        }

        public override ClassMAPTable getObjectAvecValeur()
        {
            try
            {
                FieldInfo[] tempChamp = ListeColonneTable.getFieldListeHeritage(getBase());
                setFichierUpload();
                for (int i = 0; i < tempChamp.Length; i++)
                {
                    FieldInfo f = tempChamp[i];
                    string valeur = getParamSansNull(f.getName());
                    getBase().setMode("modif");
                    if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0)
                    {
                        if (valeur == null || (valeur != null && valeur.compareTo("") == 0))
                        {
                            valeur = getParamSansNull(f.getName() + "libelle");
                        }
                        CGenUtil.setValChamp(getBase(), f, valeur);
                    }
                    if (f.getType().getName().compareToIgnoreCase("java.sql.Date") == 0)
                    {
                        CGenUtil.setValChamp(getBase(), f, Utilitaire.string_date("dd/MM/yyyy", valeur));
                    }
                    if (f.getType().getName().compareToIgnoreCase("double") == 0)
                    {
                        CGenUtil.setValChamp(getBase(), f, (object)Utilitaire.stringToDouble(valeur));
                    }
                    if (f.getType().getName().compareToIgnoreCase("int") == 0)
                    {
                        if (valeur == null || valeur.compareToIgnoreCase("") == 0 || valeur.startsWith("0."))
                        {
                            CGenUtil.setValChamp(getBase(), f, (object)0);
                        }
                        else if (valeur.contains("."))
                        {
                            string[] split = valeur.split(".");
                            int valeurSplit = 0;
                            if (split.Length >= 1) valeurSplit = Utilitaire.stringToInt(split[0]);
                            CGenUtil.setValChamp(getBase(), f, (object)valeurSplit);
                        }
                        else if (valeur.contains(","))
                        {
                            string[] split = valeur.split(",");
                            int valeurSplit = 0;
                            if (split.Length >= 1) valeurSplit = Utilitaire.stringToInt(split[0]);
                            CGenUtil.setValChamp(getBase(), f, (object)valeurSplit);
                        }
                        else
                        {
                            CGenUtil.setValChamp(getBase(), f, (object)Integer.parseInt(valeur));
                        }
                    }
                    if (f.getType().getName().compareToIgnoreCase("float") == 0)
                    {
                        CGenUtil.setValChamp(getBase(), f, (object)Utilitaire.stringToFloat(valeur));
                    }
                }
                return getBase();
            }
            catch (NumberFormatException n)
            {
                n.printStackTrace();
                throw new Exception("format de nombre invalide");
            }
            catch (Exception)
            {
                throw;
            }
        }

        public virtual string getHtmlAddOnPopup()
        {
            string rep = "";
            if (this.champUrl != null && this.champReturn != null)
            {
                rep = rep + "<input type=\"hidden\" name=\"champReturn\" value=\"" + this.champReturn + "\" />";
                rep = rep + "<input type=\"hidden\" name=\"champUrl\" value=\"" + this.champUrl + "\" />";
                rep = rep + "<input type=\"hidden\" name=\"rajoutLien\" value=\"champReturn-champUrl" + getRajoutLienAPartirChampUrl() + "\" />";
            }
            return rep;
        }

        private string getRajoutLienAPartirChampUrl()
        {
            string[] champs = this.champUrl.split(";");
            if (champs[0].compareToIgnoreCase(champs[1]) != 0)
            {
                return "-" + champs[1];
            }
            return "";
        }

        public override ClassMAPTable getObjectAvecValeur(Dictionary<string, string> listeValeur)
        {
            try
            {
                FieldInfo[] tempChamp = ListeColonneTable.getFieldListeHeritage(getBase());
                for (int i = 0; i < tempChamp.Length; i++)
                {
                    FieldInfo f = tempChamp[i];
                    string valeur = getParamSansNull(f.getName(), listeValeur);
                    getBase().setMode("modif");
                    if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0)
                    {
                        CGenUtil.setValChamp(getBase(), f, valeur);
                    }
                    if (f.getType().getName().compareToIgnoreCase("java.sql.Date") == 0)
                    {
                        CGenUtil.setValChamp(getBase(), f, Utilitaire.string_date("dd/MM/yyyy", valeur));
                    }
                    if (f.getType().getName().compareToIgnoreCase("double") == 0)
                    {
                        CGenUtil.setValChamp(getBase(), f, (object)Utilitaire.stringToDouble(valeur));
                    }
                    if (f.getType().getName().compareToIgnoreCase("int") == 0)
                    {
                        if (valeur == null || valeur.compareToIgnoreCase("") == 0)
                        {
                            CGenUtil.setValChamp(getBase(), f, (object)0);
                        }
                        else
                        {
                            CGenUtil.setValChamp(getBase(), f, (object)Integer.parseInt(valeur));
                        }
                    }
                    if (f.getType().getName().compareToIgnoreCase("float") == 0)
                    {
                        CGenUtil.setValChamp(getBase(), f, (object)Utilitaire.stringToFloat(valeur));
                    }
                }
                return getBase();
            }
            catch (NumberFormatException)
            {
                throw new Exception("format de nombre invalide");
            }
            catch (Exception)
            {
                throw;
            }
        }

        public virtual void getData()
        {
            ClassMAPTable[] result = (ClassMAPTable[])getUtilisateur().getData(getCritere(), null, null, null, "");
            if (result == null || result.Length == 0)
            {
                throw new Exception("Pas de resultat pour votre consultation");
            }
            setBase(result[0]);
        }

        public virtual void makeCritere()
        {
            string valeur = getReq().getParameter(getCritere().getAttributIDName());
            FieldInfo f = CGenUtil.getField(getCritere(), getCritere().getAttributIDName());
            CGenUtil.setValChamp(getCritere(), f, valeur);
        }
    }
}

using System;
using System.Reflection;
using bean;
using JavaCompat;
using user;
using utilitaire;
using Champ = affichage.Champ;
using BeanChamp = bean.Champ;

namespace affichage
{
    public class PageInsertTableau : PageInsert
    {
        private int nombreLigne = 0;

        public override int getNombreLigne()
        {
            return this.nombreLigne;
        }

        public override void setNombreLigne(int nombreLigne)
        {
            if (nombreLigne <= 0)
            {
                this.nombreLigne = 10;
            }
            this.nombreLigne = nombreLigne;
        }

        public PageInsertTableau(ClassMAPTable o, HttpServletRequest req, UserEJB u, int nbLigne)
        {
            setBase(o);
            setReq(req);
            setUtilisateur(u);
            setNombreLigne(nbLigne);
            makeFormulaire();
        }

        public PageInsertTableau(ClassMAPTable o, HttpServletRequest req, int nombreLigne)
        {
            setBase(o);
            setReq(req);
            setNombreLigne(nombreLigne);
        }

        public override void makeFormulaire()
        {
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
                    t[nbElement].setAttribut(f[i].getNomClasse());
                    nbElement++;
                }
            }
            this.formu.setListeChamp(t);
            this.formu.setObjet(getBase());
            this.formu.setNbLigne(getNombreLigne());
        }

        public override ClassMAPTable[] getObjectAvecValeurTableau()
        {
            int nombreLigne = getNombreLigne();
            ClassMAPTable[] liste = new ClassMAPTable[nombreLigne];
            try
            {
                FieldInfo[] tempChamp = ListeColonneTable.getFieldListeHeritage(getBase());
                int x = 0;
                for (int iLigne = 0; iLigne < nombreLigne; iLigne++)
                {
                    ClassMAPTable ex = (ClassMAPTable)JClass.forName(getBase().getClassName()).newInstance();
                    for (int i = 0; i < tempChamp.Length; i++)
                    {
                        FieldInfo f = tempChamp[i];
                        string nomChamp = f.getName() + "_" + iLigne;
                        string valeur = getParamSansNull(nomChamp);
                        if (i == 1 && (valeur == null || valeur.compareTo("") == 0))
                            break;
                        if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0)
                        {
                            CGenUtil.setValChamp(ex, f, valeur);
                        }
                        if (f.getType().getName().compareToIgnoreCase("java.sql.Date") == 0)
                        {
                            CGenUtil.setValChamp(ex, f, Utilitaire.string_date("dd/MM/yyyy", valeur));
                        }
                        if (f.getType().getName().compareToIgnoreCase("double") == 0)
                        {
                            CGenUtil.setValChamp(ex, f, (object)Utilitaire.stringToDouble(valeur));
                        }
                        if (f.getType().getName().compareToIgnoreCase("int") == 0)
                        {
                            if (valeur == null || valeur.compareToIgnoreCase("") == 0)
                            {
                                CGenUtil.setValChamp(ex, f, (object)0);
                            }
                            else
                            {
                                CGenUtil.setValChamp(ex, f, (object)Integer.parseInt(valeur));
                            }
                        }
                        if (f.getType().getName().compareToIgnoreCase("float") == 0)
                        {
                            CGenUtil.setValChamp(ex, f, (object)Utilitaire.stringToFloat(valeur));
                        }
                        if (i == 1) x++;
                    }
                    liste[iLigne] = ex;
                }
                ClassMAPTable[] ret = new ClassMAPTable[x];
                for (int j = 0; j < x; j++)
                {
                    ret[j] = liste[j];
                }
                return ret;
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
    }
}

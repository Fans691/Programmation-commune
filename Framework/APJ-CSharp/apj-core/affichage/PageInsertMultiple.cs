using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using bean;
using constante;
using JavaCompat;
using user;
using utilitaire;
using BeanChamp = bean.Champ;

namespace affichage
{
    public class PageInsertMultiple : Page
    {
  Formulaire formufle;
  private int nombreLigne = 0;
  private ClassMAPTable fille;
  private string[] tabIndice;
  private ClassMAPTable critere;
  private int tailleFille = 0;
  public PageInsertMultiple(ClassMAPTable bse, ClassMAPTable fle, HttpServletRequest req, int nbLine, UserEJB u) {
    if (req.getParameter("acte") != null && req.getParameter("acte").equalsIgnoreCase("update")) {
      setCritere(bse);
      setReq(req);
      setUtilisateur(u);
      makeCritere();
      getData();
      setFille(fle);
      makeCritereFle();
      getDataFle();
      setTailleFille((getDataFille()).Length);
      setNombreLigne(getTailleFille() + 10);
      makeFormulaireUpt();
      this.formufle.setDataFille(getDataFille());
      this.formufle.setEstFille(true);
    }
    else if (req.getParameter("acte") != null && req.getParameter("acte").equalsIgnoreCase("dupliquer")) {
      setCritere(bse);
      setReq(req);
      setUtilisateur(u);
      makeCritere();
      getData();
      getBase().setTuppleId(null);
      setFille(fle);
      makeCritereFle();
      getDataFle();
      foreach (ClassMAPTable c in getDataFille()) {
        c.setTuppleId(null);
        if (c is ClassFille) {
          c.setValChamp(((ClassFille)c).getLiaisonMere(), null);
        }
      }
      setTailleFille((getDataFille()).Length);
      setNombreLigne(getTailleFille() + 10);
      makeFormulaireUpt();
      if (getFormu().getChamp(getBase().getAttributIDName()) != null) {
        getFormu().getChamp(getBase().getAttributIDName()).setDefaut(null);
        getFormu().getChamp(getBase().getAttributIDName()).setValeur(null);
      }
      this.formufle.setDataFille(getDataFille());
      this.formufle.setCheckAuto(true, getTailleFille());
      this.formufle.setEstFille(true);
    } else {
      setBase(bse);
      setFille(fle);
      setReq(req);
      setUtilisateur(u);
      setNombreLigne(nbLine);
      makeFormulaire();
      this.formufle.setEstFille(true);
    }
  }
  public PageInsertMultiple(ClassMAPTable bse, ClassMAPTable fle, HttpServletRequest req, int nbLine) {
    setBase(bse);
    setFille(fle);
    setReq(req);
    setNombreLigne(nbLine);
  }
  public PageInsertMultiple(ClassMAPTable bse, ClassMAPTable fle, HttpServletRequest req, int nbLine, string[] tabIndice) {
    setBase(bse);
    setFille(fle);
    setReq(req);
    setNombreLigne(nbLine);
    setTabIndice(tabIndice);
    makeFormulaire();
  }
  public virtual void preparerDataFormu() {
    Connection c = null;
    try {
      c = (new UtilDB()).GetConn();
      this.formu.getAllData(c);
      this.formufle.getAllDataFille(c);
    } catch (Exception ex) {
      ex.printStackTrace();
      throw ex;
    } finally {
      if (c != null) {
        c.close();
      }
    }
  }
  public virtual void makeFormulaire() {
    this.formu = new Formulaire();
    this.formufle = new Formulaire();
    Champ[] tbse = null;
    Champ[] tfle = null;
    BeanChamp[] champbse = ListeColonneTable.getFromListe(getBase(), null);
    BeanChamp[] champfle = ListeColonneTable.getFromListe(getFille(), null);
    tbse = new Champ[champbse.Length - 1];
    tfle = new Champ[champfle.Length * getNombreLigne()];
    int nbElement = 0;
    for (int i = 0; i < tbse.Length + 1; i++) {
      if (champbse[i].getNomColonne().compareToIgnoreCase(getBase().getAttributIDName()) != 0) {
        if (champbse[i].getTypeJava().compareToIgnoreCase("double") == 0 || champbse[i].getTypeJava().compareToIgnoreCase("int") == 0 || champbse[i].getTypeJava().compareToIgnoreCase("float") == 0) {
          tbse[nbElement] = new ChampCalcul(champbse[i].getNomColonne());
        } else if (champbse[i].getTypeJava().compareToIgnoreCase("java.sql.Date") == 0) {
          tbse[nbElement] = new ChampDate(champbse[i].getNomColonne());
        } else {
          tbse[nbElement] = new Champ(champbse[i].getNomColonne());
          tbse[nbElement].setLibelle(champbse[i].getNomColonne());
          tbse[nbElement].setValeur("");
        }
        tbse[nbElement].setAttribut(champbse[i].getNomClasse());
        nbElement++;
      }
    }
    this.formu.setListeChamp(tbse);
    this.formu.setObjet(getBase());
    int nbElementfle = 0;
    for (int ligne = 0; ligne < getNombreLigne(); ligne++) {
      for (int j = 0; j < champfle.Length; j++) {
        if (champfle[j].getTypeJava().compareToIgnoreCase("double") == 0 || champfle[j].getTypeJava().compareToIgnoreCase("int") == 0 || champfle[j].getTypeJava().compareToIgnoreCase("float") == 0) {
          tfle[nbElementfle] = new ChampCalcul(champfle[j].getNomColonne() + "_" + ligne);
        } else if (champfle[j].getTypeJava().compareToIgnoreCase("java.sql.Date") == 0) {
          tfle[nbElementfle] = new ChampDate(champfle[j].getNomColonne() + "_" + ligne);
          tfle[nbElementfle].setTypeData(constante.ConstanteAffichage.typeDaty);
        } else {
          tfle[nbElementfle] = new Champ(champfle[j].getNomColonne() + "_" + ligne);
          tfle[nbElementfle].setLibelle(champfle[j].getNomColonne() + "_" + ligne);
          tfle[nbElementfle].setValeur("");
        }
        tfle[nbElementfle].setAttribut(champfle[j].getNomClasse());
        nbElementfle++;
      }
    }
    this.formufle.setListeChamp(tfle);
    this.formufle.setObjet(getFille());
    this.formufle.setNbLigne(getNombreLigne());
  }
  public virtual void makeFormulaireUpt() {
    this.formu = new Formulaire();
    this.formufle = new Formulaire();
    Champ[] tbse = null;
    Champ[] tfle = null;
    BeanChamp[] champbse = ListeColonneTable.getFromListe(getBase(), null);
    BeanChamp[] champfle = ListeColonneTable.getFromListe(getFille(), null);
    tbse = new Champ[champbse.Length - 1];
    tfle = new Champ[champfle.Length * getNombreLigne()];
    int nbElement = 0;
    for (int i = 0; i < tbse.Length + 1; i++) {
      tbse[nbElement] = new Champ(champbse[i].getNomColonne());
      tbse[nbElement].setLibelle(champbse[i].getNomColonne());
      if (champbse[i].getNomColonne().compareToIgnoreCase(getBase().getAttributIDName()) != 0) {
        if (champbse[i].getTypeJava().compareToIgnoreCase("double") == 0) {
          double val = ((double)CGenUtil.getValeurFieldByMethod(getBase(), champbse[i].getNomColonne()));
          tbse[nbElement].setValeur(Utilitaire.doubleWithoutExponential(val));
        } else if (champbse[i].getTypeJava().compareToIgnoreCase("java.sql.Date") == 0) {
          object ret = CGenUtil.getValeurFieldByMethod(getBase(), champbse[i].getNomColonne());
          string valDate = null;
          if (ret != null) {
            valDate = ret.toString();
          }
          tbse[nbElement] = new ChampDate(champbse[i].getNomColonne(), "UPDATE");
          tbse[nbElement].setLibelle(champbse[i].getNomColonne());
          tbse[nbElement].setValeur(valDate);
        } else {
          tbse[nbElement].setValeur(JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase(), champbse[i].getNomColonne())));
        }
        tbse[nbElement].setAttribut(champbse[i].getNomClasse());
        nbElement++;
      }
    }
    Champ ctemp = new Champ(getBase().getAttributIDName());
    ctemp.setVisible(false);
    if (getReq() != null && getReq().getParameter("acte") != null && getReq().getParameter("acte").equalsIgnoreCase("dupliquer")) {
      ctemp.setDefaut(null);
      ctemp.setValeur(null);
    } else {
      ctemp.setDefaut(getReq().getParameter(getBase().getAttributIDName()));
    }
    List<Champ> temp = new List<Champ>(JArrays.asList(tbse));
    temp.add(ctemp);
    this.formu.setListeChamp(temp.toArray(new Champ[temp.size()]));
    this.formu.setObjet(this.critere);
    int nbElementfle = 0;
    for (int ligne = 0; ligne < getNombreLigne(); ligne++) {
      for (int j = 0; j < champfle.Length; j++) {
        tfle[nbElementfle] = new Champ(champfle[j].getNomColonne() + "_" + ligne);
        tfle[nbElementfle].setLibelle(champfle[j].getNomColonne() + "_" + ligne);
        if (champfle[j].getTypeJava().compareToIgnoreCase("double") == 0) {
          if (ligne < getTailleFille()) {
            double val = ((double)CGenUtil.getValeurFieldByMethod(getBaseTableau()[ligne], champfle[j].getNomColonne()));
            tfle[nbElementfle].setValeur(Utilitaire.doubleWithoutExponential(val, getBase().getNombreApresVirgule()));
          } else {
            tfle[nbElementfle] = new ChampCalcul(champfle[j].getNomColonne() + "_" + ligne);
          }
        } else if (champfle[j].getTypeJava().compareToIgnoreCase("java.sql.Date") == 0) {
          if (ligne < getTailleFille()) {
            object ret = CGenUtil.getValeurFieldByMethod(getBaseTableau()[ligne], champfle[j].getNomColonne());
            string valDate = null;
            if (ret != null) {
              valDate = ret.toString();
            }
            tfle[nbElementfle] = new ChampDate(champfle[j].getNomColonne() + "_" + ligne, "UPDATE");
            tfle[nbElementfle].setLibelle(champfle[j].getNomColonne());
            tfle[nbElementfle].setValeur(valDate);
          } else {
            tfle[nbElementfle] = new ChampDate(champfle[j].getNomColonne() + "_" + ligne);
          }
        } else if (ligne < getTailleFille()) {
          tfle[nbElementfle].setValeur(JString.valueOf(CGenUtil.getValeurFieldByMethod(getBaseTableau()[ligne], champfle[j].getNomColonne())));
        }
        tfle[nbElementfle].setAttribut(champfle[j].getNomClasse());
        nbElementfle++;
      }
    }
    this.formufle.setListeChamp(tfle);
    this.formufle.setObjet(getFille());
    this.formufle.setNbLigne(getNombreLigne());
  }
  public override ClassMAPTable getObjectAvecValeur() {
    try {
      FieldInfo[] tempChamp = ListeColonneTable.getFieldListeHeritage(getBase());
      for (int i = 0; i < tempChamp.Length; i++) {
        FieldInfo f = tempChamp[i];
        string valeur = getParamSansNull(f.getName());
        getBase().setMode("modif");
        if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0 && f.getName().compareToIgnoreCase("liaisonMere") != 0 && f.getName().compareToIgnoreCase("liaisonFille") != 0)
        {
          CGenUtil.setValChamp(getBase(), f, valeur);
        }
        if (f.getType().getName().compareToIgnoreCase("java.sql.Date") == 0) {
          CGenUtil.setValChamp(getBase(), f, Utilitaire.string_date("dd/MM/yyyy", valeur));
        }
        if (f.getType().getName().compareToIgnoreCase("double") == 0) {
          CGenUtil.setValChamp(getBase(), f, JDouble.valueOf(Utilitaire.stringToDouble(valeur)));
        }
        if (f.getType().getName().compareToIgnoreCase("int") == 0) {
          if (valeur == null || valeur.compareToIgnoreCase("") == 0) {
            CGenUtil.setValChamp(getBase(), f, Integer.valueOf(0));
          } else {
            CGenUtil.setValChamp(getBase(), f, Integer.valueOf(Utilitaire.stringToInt(valeur)));
          }
        }
        if (f.getType().getName().compareToIgnoreCase("float") == 0) {
          CGenUtil.setValChamp(getBase(), f, JFloat.valueOf(Utilitaire.stringToFloat(valeur)));
        }
      }
      return getBase();
    } catch (NumberFormatException n) {
      n.printStackTrace();
      throw new Exception("format de nombre invalide");
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
  }
  public virtual ClassMAPTable[] getObjectFilleAvecValeurSansControle() {
    int nombreLigne = getNombreLigne();
    string[] tIndice = getTabIndice();
    if (tIndice == null) return new ClassMAPTable[0];
    ClassMAPTable[] liste = new ClassMAPTable[tIndice.Length];
    try {
      FieldInfo[] tempChamp = ListeColonneTable.getFieldListeHeritage(getFille());
      int x = 0;
      ClassMAPTable ex = null;
      for (int iLigne = 0; iLigne < nombreLigne; iLigne++) {
        ex = (ClassMAPTable)JClass.forName(getFille().getClassName()).newInstance();
        for (int indice = 0; indice < tIndice.Length; indice++) {
          string ligne = "" + iLigne;
          if (ligne.Equals(tIndice[indice])) {
            for (int k = 0; k < tempChamp.Length; k++) {
              FieldInfo f = tempChamp[k];
              string nomChamp = f.getName() + "_" + iLigne;
              string valeur = getParamSansNull(nomChamp);
              if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0 && f.getName().compareToIgnoreCase("liaisonMere") != 0 && f.getName().compareToIgnoreCase("liaisonFille") != 0) {
                CGenUtil.setValChamp(ex, f, valeur);
              }
              if (f.getType().getName().compareToIgnoreCase("java.sql.Date") == 0)
              {
                CGenUtil.setValChamp(ex, f, Utilitaire.string_date("dd/MM/yyyy", valeur));
              }
              if (f.getType().getName().compareToIgnoreCase("double") == 0) {
                CGenUtil.setValChamp(ex, f, JDouble.valueOf(Utilitaire.stringToDouble(valeur)));
              }
              if (f.getType().getName().compareToIgnoreCase("int") == 0) {
                if (valeur == null || valeur.compareToIgnoreCase("") == 0) {
                  CGenUtil.setValChamp(ex, f, Integer.valueOf(0));
                } else {
                  CGenUtil.setValChamp(ex, f, Integer.valueOf(Utilitaire.stringToInt(valeur)));
                }
              }
              if (f.getType().getName().compareToIgnoreCase("float") == 0) {
                CGenUtil.setValChamp(ex, f, JFloat.valueOf(Utilitaire.stringToFloat(valeur)));
              }
              if (k == 0) x++;
            }
            liste[indice] = ex;
          }
        }
      }
      Type targetClass = (ex != null) ? ex.GetType() : getFille().GetType();
      int countOk = 0;
      for (int j = 0; j < tIndice.Length; j++) {
        if (liste[j] != null) {
          countOk++;
        }
      }
      ClassMAPTable[] ret = (ClassMAPTable[])JClass.newArray(targetClass, countOk);
      int idx = 0;
      for (int i = 0; i < tIndice.Length; i++) {
        if (liste[i] != null) {
          ret[idx++] = liste[i];
        }
      }
      return ret;
    } catch (NumberFormatException n) {
      n.printStackTrace();
      throw new Exception("format de nombre invalide");
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
  }
  public virtual ClassMAPTable[] getObjectFilleAvecValeur() {
    int nombreLigne = getNombreLigne();
    string[] tIndice = getTabIndice();
    if (tIndice != null) {
      foreach (string sInd in tIndice) {
        int valInd = Utilitaire.stringToInt(sInd);
        if (valInd >= nombreLigne) {
          nombreLigne = valInd + 1;
        }
      }
    }
    if (tIndice == null)
      throw new Exception("Vous devez cocher");
    ClassMAPTable[] liste = new ClassMAPTable[tIndice.Length];
    try {
      FieldInfo[] tempChamp = ListeColonneTable.getFieldListeHeritage(getFille());
      int x = 0;
      ClassMAPTable ex = null;
      for (int iLigne = 0; iLigne < nombreLigne; iLigne++) {
        ex = (ClassMAPTable)JClass.forName(getFille().getClassName()).newInstance();
        for (int indice = 0; indice < tIndice.Length; indice++) {
          string ligne = "" + iLigne;
          if (ligne.Equals(tIndice[indice])) {
            for (int k = 0; k < tempChamp.Length; k++) {
              FieldInfo f = tempChamp[k];
              string nomChamp = f.getName() + "_" + iLigne;
              string valeur = getParamSansNull(nomChamp);
              if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0 && f.getName().compareToIgnoreCase("liaisonMere") != 0 && f.getName().compareToIgnoreCase("liaisonFille") != 0) {
                CGenUtil.setValChamp(ex, f, valeur);
              }
              if (f.getType().getName().compareToIgnoreCase("java.sql.Date") == 0)
              {
                CGenUtil.setValChamp(ex, f, Utilitaire.string_date("dd/MM/yyyy", valeur));
              }
              if (f.getType().getName().compareToIgnoreCase("double") == 0) {
                CGenUtil.setValChamp(ex, f, JDouble.valueOf(Utilitaire.stringToDouble(valeur)));
              }
              if (f.getType().getName().compareToIgnoreCase("int") == 0) {
                if (valeur == null || valeur.compareToIgnoreCase("") == 0) {
                  CGenUtil.setValChamp(ex, f, Integer.valueOf(0));
                }
                else {
                  CGenUtil.setValChamp(ex, f, Integer.valueOf(Utilitaire.stringToInt(valeur)));
                }
              }
              if (f.getType().getName().compareToIgnoreCase("float") == 0) {
                CGenUtil.setValChamp(ex, f, JFloat.valueOf(Utilitaire.stringToFloat(valeur)));
              }
              if (k == 0) x++;
            }
            liste[indice] = ex;
          }
        }
      }
      Type targetClass = (ex != null) ? ex.GetType() : getFille().GetType();
      int countOk = 0;
      for (int j = 0; j < tIndice.Length; j++) {
        if (liste[j] != null) {
          countOk++;
        }
      }
      ClassMAPTable[] ret = (ClassMAPTable[])JClass.newArray(targetClass, countOk);
      int idx = 0;
      for (int i = 0; i < tIndice.Length; i++) {
        if (liste[i] != null) {
          ret[idx++] = liste[i];
        }
      }
      return ret;
    }
    catch (NumberFormatException n) {
      n.printStackTrace();
      throw new Exception("format de nombre invalide");
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
  }
  public override ClassMAPTable getObjectAvecValeur(Dictionary<string, string> listeValeur) {
    try {
      FieldInfo[] tempChamp = ListeColonneTable.getFieldListeHeritage(getBase());
      for (int i = 0; i < tempChamp.Length; i++) {
        FieldInfo f = tempChamp[i];
        string valeur = getParamSansNull(f.getName(), listeValeur);
        getBase().setMode("insert");
        if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0) {
          CGenUtil.setValChamp(getBase(), f, valeur);
        }
        if (f.getType().getName().compareToIgnoreCase("java.sql.Date") == 0) {
          CGenUtil.setValChamp(getBase(), f, Utilitaire.string_date("dd/MM/yyyy", valeur));
        }
        if (f.getType().getName().compareToIgnoreCase("double") == 0) {
          CGenUtil.setValChamp(getBase(), f, JDouble.valueOf(Utilitaire.stringToDouble(valeur)));
        }
        if (f.getType().getName().compareToIgnoreCase("int") == 0) {
          if (valeur == null || valeur.compareToIgnoreCase("") == 0) {
            CGenUtil.setValChamp(getBase(), f, Integer.valueOf(0));
          } else {
            CGenUtil.setValChamp(getBase(), f, Integer.valueOf(Utilitaire.stringToInt(valeur)));
          }
        }
        if (f.getType().getName().compareToIgnoreCase("float") == 0) {
          CGenUtil.setValChamp(getBase(), f, JFloat.valueOf(Utilitaire.stringToFloat(valeur)));
        }
      }
      return getBase();
    } catch (NumberFormatException n) {
      n.printStackTrace();
      throw new Exception("format de nombre invalide");
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
  }
  public virtual ClassMAPTable getObjectFilleAvecValeur(Dictionary<string, string> listeValeur) {
    try {
      FieldInfo[] tempChamp = ListeColonneTable.getFieldListeHeritage(getFille());
      ClassMAPTable ex = null;
      for (int i = 0; i < tempChamp.Length; i++) {
        FieldInfo f = tempChamp[i];
        string valeur = getParamSansNull(f.getName(), listeValeur);
        getFille().setMode("modif");
        ex = (ClassMAPTable)JClass.forName(getFille().getClassName()).newInstance();
        if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0 && f.getName().compareToIgnoreCase("liaisonMere") != 0 && f.getName().compareToIgnoreCase("liaisonFille") != 0) {
          CGenUtil.setValChamp(ex, f, valeur);
        }
        if (f.getType().getName().compareToIgnoreCase("java.sql.Date") == 0) {
          CGenUtil.setValChamp(ex, f, Utilitaire.string_date("dd/MM/yyyy", valeur));
        }
        if (f.getType().getName().compareToIgnoreCase("double") == 0) {
          CGenUtil.setValChamp(ex, f, JDouble.valueOf(Utilitaire.stringToDouble(valeur)));
        }
        if (f.getType().getName().compareToIgnoreCase("int") == 0) {
          if (valeur == null || valeur.compareToIgnoreCase("") == 0) {
            CGenUtil.setValChamp(ex, f, Integer.valueOf(0));
          } else {
            CGenUtil.setValChamp(ex, f, Integer.valueOf(Utilitaire.stringToInt(valeur)));
          }
        }
        if (f.getType().getName().compareToIgnoreCase("float") == 0) {
          CGenUtil.setValChamp(ex, f, JFloat.valueOf(Utilitaire.stringToFloat(valeur)));
        }
      }
      return getFille();
    } catch (NumberFormatException n) {
      n.printStackTrace();
      throw new Exception("format de nombre invalide");
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
  }
  public override void makeHtml() {}
  public override int getNombreLigne() {
    return this.nombreLigne;
  }
  public override void setNombreLigne(int nombreLigne) {
    this.nombreLigne = nombreLigne;
  }
  public virtual ClassMAPTable getFille() {
    return this.fille;
  }
  public virtual void setFille(ClassMAPTable fille) {
    this.fille = fille;
  }
  public virtual Formulaire getFormufle() {
    return this.formufle;
  }
  public virtual void setDefautFille(ClassMAPTable[] fille) {
    setNombreLigne(fille.Length + 3);
    if (fille.Length == 0)
      return;
    if (fille.Length < 10)
    { setNombreLigne(fille.Length + 10); }
    else if (getNombreLigne() < fille.Length) { setNombreLigne(fille.Length + 3); }
     int nombreLigneExistante = getFormufle().getNbLigne();
    if (nombreLigneExistante < getNombreLigne()) {
      getFormufle().ajouterLignes(getNombreLigne() - nombreLigneExistante);
    }
    BeanChamp[] listeChamp = ListeColonneTable.getFromListe(getFille(), (Connection)null);
    getFormufle().setCheckAuto(true, fille.Length);
    for (int ligne = 0; ligne < fille.Length; ligne++) {
      if (fille[ligne] != null) {
        foreach (BeanChamp c in listeChamp) {
          try {
            if (c.getNomClasse().getName().compareToIgnoreCase(fille[ligne].getAttributIDName()) != 0) {
              if (c.getTypeJava().compareToIgnoreCase("java.sql.Date") == 0) {
                string formattedDate = Utilitaire.formatterDaty(CGenUtil.getValeurInsert(fille[ligne], c.getNomClasse().getName()));
                getFormufle().getChamp(c.getNomClasse().getName() + "_" + ligne).setDefaut(formattedDate);
              }
              if (c.getTypeJava().compareToIgnoreCase("double") == 0) {
                string formattedAr = Utilitaire.formaterAr(CGenUtil.getValeurInsert(fille[ligne], c.getNomClasse().getName()));
                getFormufle().getChamp(c.getNomClasse().getName() + "_" + ligne).setDefaut(formattedAr);
              } else {
                getFormufle().getChamp(c.getNomClasse().getName() + "_" + ligne).setDefaut(CGenUtil.getValeurInsert(fille[ligne], c.getNomClasse().getName()));
              }
            }
          } catch (Exception e) {
            e.printStackTrace();
          }
        }
      }
    }
  }
  public virtual void setFormufle(Formulaire formufle) {
    this.formufle = formufle;
  }
  public virtual string[] getTabIndice() {
    return this.tabIndice;
  }
  public virtual void setTabIndice(string[] tabIndice) {
    this.tabIndice = tabIndice;
  }
  public PageInsertMultiple(ClassMAPTable fle, HttpServletRequest req, int nbLine, UserEJB u) {
    setFille(fle);
    setReq(req);
    setUtilisateur(u);
    setNombreLigne(nbLine);
    makeFormulaireFille();
  }
  public virtual void makeFormulaireFille() {
    this.formu = new Formulaire();
    this.formufle = new Formulaire();
    Champ[] tfle = null;
    BeanChamp[] champfle = ListeColonneTable.getFromListe(getFille(), null);
    tfle = new Champ[champfle.Length - 1];
    int nbElementfle = 0;
    for (int i = 0; i < tfle.Length + 1; i++) {
      if (champfle[i].getNomColonne().compareToIgnoreCase(getFille().getAttributIDName()) != 0) {
        if (champfle[i].getTypeJava().compareToIgnoreCase("double") == 0 || champfle[i].getTypeJava().compareToIgnoreCase("int") == 0 || champfle[i].getTypeJava().compareToIgnoreCase("float") == 0) {
          tfle[nbElementfle] = new ChampCalcul(champfle[i].getNomColonne());
        } else if (champfle[i].getTypeJava().compareToIgnoreCase("java.sql.Date") == 0) {
          tfle[nbElementfle] = new ChampDate(champfle[i].getNomColonne());
        } else {
          tfle[nbElementfle] = new Champ(champfle[i].getNomColonne());
          tfle[nbElementfle].setLibelle(champfle[i].getNomColonne());
          tfle[nbElementfle].setValeur("");
        }
        nbElementfle++;
      }
    }
    this.formufle.setListeChamp(tfle);
    this.formufle.setNbLigne(getNombreLigne());
  }
  public virtual void preparerDataFormuFille() {
    Connection c = null;
    try {
      c = (new UtilDB()).GetConn();
      this.formufle.getAllData(c);
    } catch (Exception ex) {
      ex.printStackTrace();
      throw ex;
    } finally {
      if (c != null) {
        c.close();
      }
    }
  }
  public PageInsertMultiple(ClassMAPTable fle, HttpServletRequest req, int nbLine, string[] tabIndice) {
    setFille(fle);
    setReq(req);
    setNombreLigne(nbLine);
    setTabIndice(tabIndice);
  }
  public virtual ClassMAPTable getCritere() {
    return this.critere;
  }
  public virtual void setCritere(ClassMAPTable critere) {
    this.critere = critere;
  }
  public virtual int getTailleFille() {
    return this.tailleFille;
  }
  public virtual void setTailleFille(int tailleFille) {
    this.tailleFille = tailleFille;
  }
  public virtual void makeCritere() {
    string valeur = getReq().getParameter(getCritere().getAttributIDName());
    FieldInfo f = CGenUtil.getField(getCritere(), getCritere().getAttributIDName());
    CGenUtil.setValChamp(getCritere(), f, valeur);
  }
  public virtual void getData() {
    ClassMAPTable[] result = (ClassMAPTable[])getUtilisateur().getData(getCritere(), null, null, null, "");
    if (result == null || result.Length == 0) {
      throw new Exception("Pas de resultat pour votre consultation");
    }
    setBase(result[0]);
  }
  public virtual void getDataFle() {
    ClassMAPTable[] result = (ClassMAPTable[])getUtilisateur().getData(getFille(), null, null, null, "");
    if (result == null || result.Length == 0) {
      result = new ClassMAPTable[0];
    }
    setDataFille(result);
  }
  public virtual void setDataFille(ClassMAPTable[] fille) {
    setBaseTableau(fille);
  }
  public virtual ClassMAPTable[] getDataFille() {
    return getBaseTableau();
  }
  public virtual void makeCritereFle() {
    string valeur = getReq().getParameter(getCritere().getAttributIDName());
    if (getFille() is ClassFille) {
      FieldInfo f = CGenUtil.getField(getFille(), ((ClassFille)getFille()).getLiaisonMere());
      CGenUtil.setValChamp(getFille(), f, valeur);
    }
  }
    }
}

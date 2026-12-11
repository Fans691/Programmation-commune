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
    public class PageUpdateMultiple : PageInsert
    {
  private ClassMAPTable critere;
  Formulaire formufle;
  private ClassMAPTable fille;
  private int nombreLigne = 0;
  private int tailleFille = 0;
  private string[] tabIndice;
  public PageUpdateMultiple(ClassMAPTable bse, ClassMAPTable fle, HttpServletRequest req, int nbLine, string[] tabIndice) {
    setBase(bse);
    setFille(fle);
    setReq(req);
    setNombreLigne(nbLine);
    setTabIndice(tabIndice);
  }
  public PageUpdateMultiple(ClassMAPTable o, ClassMAPTable fle, ClassMAPTable[] fille, HttpServletRequest req, UserEJB u, int nombreLigne) {
    if (req.getParameter("acte") != null && req.getParameter("acte").equalsIgnoreCase("dupliquer")) {
      setCritere(o);
      setBase(o);
      setReq(req);
      setUtilisateur(u);
      makeCritere();
      getData();
      getBase().setTuppleId(null);
      setFille(fle);
      setDataFille(fille);
      foreach (ClassMAPTable c in getDataFille()) {
        c.setTuppleId(null);
        if (c is ClassFille) {
          c.setValChamp(((ClassFille)c).getLiaisonMere(), null);
        }
      }
      setTailleFille(fille.Length);
      setNombreLigne(getTailleFille() + nombreLigne);
      makeFormulaire();
      if (getFormu().getChamp(getBase().getAttributIDName()) != null) {
        getFormu().getChamp(getBase().getAttributIDName()).setDefaut(null);
        getFormu().getChamp(getBase().getAttributIDName()).setValeur(null);
      }
      this.formufle.setDataFille(fille);
      this.formufle.setEstFille(true);
    } else {
      setCritere(o);
      setBase(o);
      setReq(req);
      setUtilisateur(u);
      makeCritere();
      getData();
      setFille(fle);
      setDataFille(fille);
      setTailleFille(fille.Length);
      setNombreLigne(getTailleFille() + nombreLigne);
      makeFormulaire();
      if (getFormu().getChamp("id") != null) {
        getFormu().getChamp("id").setAutre("readonly");
      }
      this.formufle.setDataFille(fille);
      this.formufle.setEstFille(true);
    }
  }
  public override void getData() {
    ClassMAPTable[] result = (ClassMAPTable[])getUtilisateur().getData(getCritere(), null, null, null, "");
    if (result == null || result.Length == 0) {
      throw new Exception("Pas de resultat pour votre consultation");
    }
    setBase(result[0]);
  }
  public virtual void setDataFille(ClassMAPTable[] fille) {
    setBaseTableau(fille);
  }
  public virtual ClassMAPTable[] getDataFille() {
    return getBaseTableau();
  }
  public override void makeHtml() {}
  public override void makeCritere() {
    string valeur = getReq().getParameter(getCritere().getAttributIDName());
    FieldInfo f = CGenUtil.getField(getCritere(), getCritere().getAttributIDName());
    CGenUtil.setValChamp(getCritere(), f, valeur);
  }
  public override void makeFormulaire() {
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
        nbElement++;
      }
    }
    this.formu.setListeChamp(tbse);
    this.formu.setObjet(this.critere);
    int nbElementfle = 0;
    for (int ligne = 0; ligne < getNombreLigne(); ligne++) {
      for (int j = 0; j < champfle.Length; j++) {
        tfle[nbElementfle] = new Champ(champfle[j].getNomColonne() + "_" + ligne);
        tfle[nbElementfle].setLibelle(champfle[j].getNomColonne() + "_" + ligne);
        if (champfle[j].getTypeJava().compareToIgnoreCase("double") == 0) {
          if (ligne < getTailleFille()) {
            double val = ((double)CGenUtil.getValeurFieldByMethod(getBaseTableau()[ligne], champfle[j].getNomColonne()));
            tfle[nbElementfle].setValeur(Utilitaire.doubleWithoutExponential(val));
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
        nbElementfle++;
      }
    }
    this.formufle.setListeChamp(tfle);
    this.formufle.setObjet(getFille());
    this.formufle.setNbLigne(getNombreLigne());
  }
  public override ClassMAPTable getCritere() {
    return this.critere;
  }
  public override void setCritere(ClassMAPTable critere) {
    this.critere = critere;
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
  public virtual void setFormufle(Formulaire formufle) {
    this.formufle = formufle;
  }
  public virtual void setDefautFille(ClassMAPTable[] fille) {
    if (fille.Length == 0)
      return;  if (fille.Length < 10)
    { setNombreLigne(fille.Length + 10); }
    else if (getNombreLigne() < fille.Length) { setNombreLigne(fille.Length + 3); }
    BeanChamp[] listeChamp = ListeColonneTable.getFromListe(getFille(), (Connection)null);
    for (int ligne = 0; ligne < fille.Length; ligne++) {
      foreach (BeanChamp c in listeChamp) {
        try {
          getFormufle().getChamp(c.getNomClasse().getName() + "_" + ligne).setDefaut(CGenUtil.getValeurInsert(fille[ligne], c.getNomClasse().getName()));
        }
        catch (Exception e) {
          e.printStackTrace();
        }
      }
    }
  }
  public override void preparerDataFormu() {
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
  public override int getNombreLigne() {
    return this.nombreLigne;
  }
  public override void setNombreLigne(int nombreLigne) {
    this.nombreLigne = nombreLigne;
  }
  public virtual int getTailleFille() {
    return this.tailleFille;
  }
  public virtual void setTailleFille(int tailleFille) {
    this.tailleFille = tailleFille;
  }
  public virtual string[] getTabIndice() {
    return this.tabIndice;
  }
  public virtual void setTabIndice(string[] tabIndice) {
    this.tabIndice = tabIndice;
  }
  public virtual ClassMAPTable[] getObjectFilleAvecValeur() {
    string[] tIndice = getReq().getParameterValues("ids");
    if (tIndice == null || tIndice.Length < 1) {
      throw new Exception("Vous devez cocher");
    }
    FieldInfo[] tempChamp = ListeColonneTable.getFieldListeHeritage(getFille());
    Type targetClass = JClass.forName(getFille().getClassName());
    ClassMAPTable[] liste = (ClassMAPTable[])JClass.newArray(targetClass, tIndice.Length);
    try {
      for (int k = 0; k < tIndice.Length; k++) {
        int iLigne = Integer.parseInt(tIndice[k]);
        ClassMAPTable ex = (ClassMAPTable) (ClassMAPTable)JClass.forName(getFille().getClassName()).newInstance();
        for (int i = 0; i < tempChamp.Length; i++) {
          FieldInfo f = tempChamp[i];
          string nomChamp = f.getName() + "_" + iLigne;
          string valeur = getParamSansNull(nomChamp);
          if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0) {
            CGenUtil.setValChamp(ex, f, valeur);
          }
          if (f.getType().getName().compareToIgnoreCase("java.sql.Date") == 0) {
            CGenUtil.setValChamp(ex, f, Utilitaire.string_date("dd/MM/yyyy", valeur));
          }
          if (f.getType().getName().compareToIgnoreCase("double") == 0) {
            CGenUtil.setValChamp(ex, f, JDouble.valueOf(Utilitaire.stringToDouble(valeur)));
          }
          if (f.getType().getName().compareToIgnoreCase("int") == 0) {
            if (valeur == null || valeur.compareToIgnoreCase("") == 0 || valeur.startsWith("0.")) {
              CGenUtil.setValChamp(ex, f, Integer.valueOf(0));
            }
            else if (valeur.contains(".")) {
              string[] split = valeur.split(".");
              int valeurSplit = 0;
              if (split.Length >= 1) valeurSplit = Utilitaire.stringToInt(split[0]);
              CGenUtil.setValChamp(ex, f, Integer.valueOf(valeurSplit));
            }
            else if (valeur.contains(",")) {
              string[] split = valeur.split(",");
              int valeurSplit = 0;
              if (split.Length >= 1) valeurSplit = Utilitaire.stringToInt(split[0]);
              CGenUtil.setValChamp(ex, f, Integer.valueOf(valeurSplit));
            } else {
              CGenUtil.setValChamp(ex, f, Integer.valueOf(valeur));
            }
          }
          if (f.getType().getName().compareToIgnoreCase("float") == 0) {
            CGenUtil.setValChamp(ex, f, JFloat.valueOf(Utilitaire.stringToFloat(valeur)));
          }
        }
        liste[k] = ex;
      }
      return liste;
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
    string[] tIndice = getReq().getParameterValues("ids");
    ClassMAPTable[] liste = new ClassMAPTable[tIndice.Length];
    try {
      FieldInfo[] tempChamp = ListeColonneTable.getFieldListeHeritage(getFille());
      int x = 0;
      for (int iLigne = 0; iLigne < nombreLigne; iLigne++) {
        ClassMAPTable ex = (ClassMAPTable) (ClassMAPTable)JClass.forName(getFille().getClassName()).newInstance();
        for (int indice = 0; indice < tIndice.Length; indice++) {
          string ligne = "" + iLigne;
          if (ligne.Equals(tIndice[indice])) {
            for (int i = 0; i < tempChamp.Length; i++) {
              FieldInfo f = tempChamp[i];
              string nomChamp = f.getName() + "_" + iLigne;
              string valeur = getParamSansNull(nomChamp);
              if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0) {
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
                if (valeur == null || valeur.compareToIgnoreCase("") == 0 || valeur.startsWith("0.")) {
                  CGenUtil.setValChamp(ex, f, Integer.valueOf(0));
                }
                else if (valeur.contains(".")) {
                  string[] split = valeur.split(".");
                  int valeurSplit = 0;
                  if (split.Length >= 1) valeurSplit = Utilitaire.stringToInt(split[0]);
                  CGenUtil.setValChamp(ex, f, Integer.valueOf(valeurSplit));
                }
                else if (valeur.contains(",")) {
                  string[] split = valeur.split(",");
                  int valeurSplit = 0;
                  if (split.Length >= 1) valeurSplit = Utilitaire.stringToInt(split[0]);
                  CGenUtil.setValChamp(ex, f, Integer.valueOf(valeurSplit));
                } else {
                  CGenUtil.setValChamp(ex, f, Integer.valueOf(valeur));
                }
              }
              if (f.getType().getName().compareToIgnoreCase("float") == 0) {
                CGenUtil.setValChamp(ex, f, JFloat.valueOf(Utilitaire.stringToFloat(valeur)));
              }
              if (i == 0) x++;
            }
            liste[indice] = ex;
          }
        }
      }
      ClassMAPTable[] ret = new ClassMAPTable[x];
      int countOk = 0;
      for (int j = 0; j < tIndice.Length; j++) {
        if (liste[j] != null) {
          ret[countOk] = liste[j];
          countOk++;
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
    }
}

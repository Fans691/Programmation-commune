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
    public class GraphJS
    {
  private Dictionary<string, IDictionary<string, double>> datagraphe;
  private string[] dataOrdonnee;
  private string[] dataOrdonneeDessiner;
  private string dataAbscisse;
  private string[] abscisseValue;
  private Dictionary<string, string> libelleOrdonnee;
  private Dictionary<string, string> couleurOrdonnee;
  private string apresForm;
  public virtual string[] getDataOrdonneeDessiner() {
    return this.dataOrdonneeDessiner;
  }
  public virtual void setDataOrdonneeDessiner(string[] dataOrdonneeDessiner) {
    this.dataOrdonneeDessiner = dataOrdonneeDessiner;
  }
  public virtual string getApresForm() {
    return this.apresForm;
  }
  public virtual void setApresForm(string apresForm) {
    this.apresForm = apresForm;
  }
  public virtual Dictionary<string, string> getCouleurOrdonnee() {
    return this.couleurOrdonnee;
  }
  public virtual void setCouleurOrdonnee(Dictionary<string, string> couleurOrdonnee) {
    this.couleurOrdonnee = couleurOrdonnee;
  }
  public virtual Dictionary<string, string> getLibelleOrdonnee() {
    return this.libelleOrdonnee;
  }
  public virtual void setLibelleOrdonnee(Dictionary<string, string> libelleOrdonnee) {
    this.libelleOrdonnee = libelleOrdonnee;
  }
  public virtual string[] getAbscisseValue() {
    return this.abscisseValue;
  }
  public virtual void setAbscisseValue(string[] abscisseValue) {
    this.abscisseValue = abscisseValue;
  }
  public virtual string[] getDataOrdonnee() {
    return this.dataOrdonnee;
  }
  public virtual void setDataOrdonnee(string[] dataOrdonnee) {
    this.dataOrdonnee = dataOrdonnee;
  }
  public virtual string getDataAbscisse() {
    return this.dataAbscisse;
  }
  public virtual void setDataAbscisse(string dataAbscisse) {
    this.dataAbscisse = dataAbscisse;
  }
  public virtual Dictionary<string, IDictionary<string, double>> getDatagraphe() {
    return this.datagraphe;
  }
  public virtual void setDatagraphe(Dictionary<string, IDictionary<string, double>> datagraphe) {
    this.datagraphe = datagraphe;
  }
  public GraphJS() {}
  public virtual void setLibelleChamp(string nomCollone, string libelle) {
    try {
      if (getLibelleOrdonnee() == null) {
        setLibelleOrdonnee(new Dictionary<string, string>());
      }
      if (isInside(nomCollone, getDataOrdonnee())) {
        getLibelleOrdonnee().put(nomCollone, libelle);
      } else {
        throw new Exception("Erreur nom de collone incorrect ou pas dans la liste");
      }
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
  }
  public virtual void setCouleurp(string nomCollone, string couleur) {
    try {
      if (getCouleurOrdonnee() == null) {
        setCouleurOrdonnee(new Dictionary<string, string>());
      }
      if (isInside(nomCollone, getDataOrdonnee())) {
        getCouleurOrdonnee().put(nomCollone, couleur);
      } else {
        throw new Exception("Erreur nom de collone incorrect ou pas dans la liste");
      }
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
  }
  public static bool isInside(string key, string[] tab) {
    bool retour = false;
    try {
      for (int i = 0; i < tab.Length; i++) {
        if (tab[i].Equals(key)) {
          retour = true;
          break;
        }
      }
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
    return retour;
  }
  public GraphJS(string dataAbscisse, string[] dataOrdonnee, string collonefiltre, string ciolloneValue, string nomVue, string nomClasse, string apwhere) {
    try {
      ClassMAPTable[] tab = findDatafonrJS(dataAbscisse, dataOrdonnee, collonefiltre, ciolloneValue, nomVue, nomClasse, apwhere);
      Dictionary<string, IDictionary<string, double>> data = new Dictionary<string, IDictionary<string, double>>();
      Dictionary<string, double> dataTemp = new Dictionary<string, double>();
      setDataAbscisse(dataAbscisse);
      setDataOrdonnee(dataOrdonnee);
      setDataOrdonneeDessiner(dataOrdonnee);
      for (int j = 0; j < dataOrdonnee.Length; j++) {
        for (int k = 0; k < tab.Length; k++) {
          object valeurk = CGenUtil.getValeurFieldByMethod(tab[k], dataOrdonnee[j]);
          double temp_value = JDouble.valueOf(valeurk.toString());
          dataTemp.put(JString.valueOf(CGenUtil.getValeurFieldByMethod(tab[k], dataAbscisse)), temp_value);
        }
        IDictionary<string, double> treeMap = new SortedDictionary<string, double>(dataTemp);
        data.put(dataOrdonnee[j], treeMap);
        dataTemp = new Dictionary<string, double>();
      }
      setDatagraphe(data);
      setKeyAbscisse();
      for (int i = 0; i < (getDataOrdonnee()).Length; i++) {
        setLibelleChamp(getDataOrdonnee()[i], getDataOrdonnee()[i]);
        setCouleurp(getDataOrdonnee()[i], "#3c8dbc");
      }
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
  }
  public virtual ClassMAPTable[] findDatafonrJS(string dataAbscisse, string[] dataOrdonnee, string collonefiltre, string ciolloneValue, string nomVue, string nomClasse, string apwhere) {
    Connection c = null;
    try {
      string where = " and " + collonefiltre + " = '" + ciolloneValue + "' " + apwhere + " order by " + dataAbscisse + " asc ";
      c = (new UtilDB()).GetConn();
      ClassMAPTable t = (ClassMAPTable) (ClassMAPTable)JClass.forName(nomClasse).newInstance();
      t.setNomTable(nomVue);
      ClassMAPTable[] tab = (ClassMAPTable[])CGenUtil.rechercher(t, null, null, c, where);
      return tab;
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    } finally {
      if (c != null) {
        c.close();
      }
    }
  }
  public virtual void setKeyAbscisse() {
    string[] retour = null;
    try {
      List<string> list_temp = new List<string>();
      if (getDatagraphe() != null && (getDataOrdonnee()).Length > 0)
      {
        foreach (string key in getDatagraphe().get(getDataOrdonnee()[0]).keySet()) {
          list_temp.add(key);
        }
      }
      if (list_temp.size() > 0) {
        retour = new string[list_temp.size()];
        for (int i = 0; i < list_temp.size(); i++) {
          retour[i] = list_temp.get(i);
        }
      }
      setAbscisseValue(retour);
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
  }
  public static string convertTabStringToLabelJS(string[] tab) {
    string retour = "[";
    try {
      for (int i = 0; i < tab.Length; i++) {
        if (i == tab.Length - 1) {
          retour = retour + "\"" + tab[i] + "\"";
        } else {
          retour = retour + "\"" + tab[i] + "\" ,";
        }
      }
      retour = retour + "]";
      Console.WriteLine("retour = " + retour);
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
    return retour;
  }
  public virtual string construireDatasets() {
    string retour = "[";
    try {
      if ((getDataOrdonneeDessiner()).Length > 0) {
        for (int i = 0; i < getDatagraphe().size(); i++) {
          string ordonnee_temp = getDataOrdonnee()[i];
          bool testMandalo = false;
          if (isInside(ordonnee_temp, getDataOrdonneeDessiner())) {
            testMandalo = true;
          }
          if (testMandalo) {
            if (i == getDatagraphe().size() - 1) {
              retour = retour + " { label : \"" + (string)getLibelleOrdonnee().get(ordonnee_temp) + "\" , ";
              retour = retour + " data: [";
              for (int k = 0; k < (getAbscisseValue()).Length; k++) {
                double temp = (double)getDatagraphe().get(ordonnee_temp).get(getAbscisseValue()[k]);
                if (k == (getAbscisseValue()).Length - 1) {
                  retour = retour + temp;
                } else {
                  retour = retour + temp + ",";
                }
              }
              retour = retour + " ],";
              retour = retour + "borderColor: ['" + (string)getCouleurOrdonnee().get(ordonnee_temp) + "'],";
              retour = retour + "borderWidth: 2 } ";
            } else {
              retour = retour + " { label : \"" + (string)getLibelleOrdonnee().get(ordonnee_temp) + "\" , ";
              retour = retour + " data: [";
              for (int k = 0; k < (getAbscisseValue()).Length; k++) {
                double temp = (double)getDatagraphe().get(ordonnee_temp).get(getAbscisseValue()[k]);
                if (k == (getAbscisseValue()).Length - 1) {
                  retour = retour + temp;
                } else {
                  retour = retour + temp + ",";
                }
              }
              retour = retour + " ],";
              retour = retour + "borderColor: ['" + (string)getCouleurOrdonnee().get(ordonnee_temp) + "'],";
              retour = retour + "borderWidth: 2 } ,";
            }
          }
        }
        retour = retour + "]";
      }
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
    return retour;
  }
  public virtual string getHtmlJs(string idDuCanvas) {
    string retour = "";
    try {
      if (getDatagraphe() != null)
      {
        retour = retour + "var ctxL = document.getElementById(\"" + idDuCanvas + "\").getContext('2d');    var myLineChart = new Chart(ctxL, {        type: 'line',        data: {            labels: " + convertTabStringToLabelJS(getAbscisseValue()) + ",            datasets: " + construireDatasets() + "        },        options: {            responsive: true        }    });";
      }
    }
    catch (Exception e) {
      e.printStackTrace();
      throw;
    }
    return retour;
  }
  public static string converTableauStrongTovirg(string[] tab) {
    string retour = "";
    try {
      if (tab != null &&
        tab.Length > 0) {
        for (int i = 0; i < tab.Length; i++) {
          if (i == tab.Length - 1) {
            retour = retour + tab[i];
          } else {
            retour = retour + tab[i] + ",";
          }
        }
      }
    } catch (Exception e) {
      e.printStackTrace();
    }
    return retour;
  }
  public virtual string construireFiltreGraphe() {
    string retour = "<form action=\"" + getApresForm() + "\" method=\"post\">";
    try {
      for (int i = 0; i < (getDataOrdonnee()).Length; i++)
      {
        retour = retour + "<div class=\"custom-control custom-checkbox\">\n                          <label class=\"custom-control-label\" for=\"customCheck1\">" + (string)getLibelleOrdonnee().get(getDataOrdonnee()[i]) + "</label>\n                          <input type=\"checkbox\" class=\"custom-control-input\" name=\"" + getDataOrdonnee()[i] + "\" " + printchecked(getDataOrdonnee()[i], getDataOrdonneeDessiner()) + ">\n                         </div>";
      }
      retour = retour + "<button class=\"btn btn-success\">Dessiner</button>";
      retour = retour + "</form>";
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
    return retour;
  }
  public static string[] convertListTotab(List<string> liste) {
    string[] retour = null;
    try {
      if (liste.size() > 0) {
        retour = new string[liste.size()];
        for (int i = 0; i < liste.size(); i++) {
          retour[i] = liste.get(i);
        }
      }
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
    return retour;
  }
  public static string printchecked(string text, string[] tab) {
    string retour = "";
    try {
      if (isInside(text, tab)) retour = "checked";
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
    return retour;
  }
    }
}

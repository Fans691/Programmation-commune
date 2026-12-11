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
    public class ChartOption
    {
  private TableauRecherche tableau;
  private int x;
  private int y;
  private Charts chart;
  private string[] couleur;
  private string parametrePdf;
  private int tailleSomme;
  private string donneScript;
  private List<ObjectChart> liste = new List<ObjectChart>();
  private string colOnClick;
  private string parentName;
  public ChartOption(TableauRecherche tableau, Charts chart, string[] couleur, int x, int y, int colsome) {
    setTableau(tableau);
    setTailleSomme(colsome);
    setChart(chart);
    setCouleur(couleur);
    setX(x);
    setY(y);
  }
  public virtual void setData() {
    if (Charts.isCercle(getChart().getType())) {
      setDataCercle();
    } else {
      setDataAutre();
    }
    setparametrePdf();
  }
  private void setDataCercle() {
    string donnerTemp = "";
    string dataTemp = "";
    string labelTemp = "";
    string colorTemp = "";
    int taille = (getTableau().getData()).Length;
    int indice = 0;
    string[][] donne = getTableau().getDataDirecte();
    for (int i = 0; i < taille; i++, indice++) {
      this.liste = ObjectChart.getListe(donne, getX(), getY());
      if (indice == (getCouleur()).Length) {
        indice = 0;
      }
      if (i != 0) {
        donnerTemp = donnerTemp + ",";
        dataTemp = dataTemp + ",";
        labelTemp = labelTemp + ",";
        colorTemp = colorTemp + ",";
      }
      NumberFormat nf = NumberFormat.getInstance(Locale.FRENCH);
      dataTemp = dataTemp + nf.parse(donne[i][this.y]);
      labelTemp = labelTemp + "'" + donne[indice][this.x] + "'";
      colorTemp = colorTemp + "'" + this.couleur[indice] + "'";
    }
    this.donneScript = "{\ndatasets:[{data: [" + dataTemp + "],backgroundColor:[" + colorTemp + "]}],\nlabels:[" + labelTemp + "]}\n;";
  }
  private void setparametrePdf() {
    this.parametrePdf = "";
    for (int i = 0; i < this.liste.size(); i++)
      this.parametrePdf += ((ObjectChart)this.liste.get(i)).getDataToString();
  }
  private void setDataAutre() {
    int taille = (getTableau().getData()).Length;
    Console.WriteLine("------TAILLE " + taille);
    string[][] donne = getTableau().getDataDirecte();
    string[] entete = getTableau().getLibeEntete();
    string valeurChamp = null;
    string libelle = "";
    int tailleEntete = entete.Length;
    string[] ordonne = new string[getTailleSomme()];
    string donneX = "";
    string couleurTemp = "#00a65a";
    for (int i = 0; i < taille; i++) {
      valeurChamp = donne[i][this.x];
      if (i != 0) {
        libelle = libelle + ",";
      }
      libelle = libelle + "'" + valeurChamp + "'";
      for (int j = tailleEntete - getTailleSomme(), index = 0; j < tailleEntete; j++, index++) {
        this.liste.add(new ObjectChart(getTableau().getLibeEntete()[j], getTableau().getDataDirecte()[i][j], getTableau().getDataDirecte()[i][getX()]));
        valeurChamp = donne[i][j];
        if (ordonne[index] == null) {
          ordonne[index] = "";
        }
        if (i != 0) {
          ordonne[index] = ordonne[index] + ",";
        }
        NumberFormat nf = NumberFormat.getInstance(Locale.FRENCH);
        ordonne[index] = ordonne[index] + nf.parse(valeurChamp);
        if (i == taille - 1) {
          if (index != 0) {
            donneX = donneX + ",";
          }
          if (this.couleur[index] != null) {
            couleurTemp = this.couleur[index];
          }
          donneX = donneX + "        {\n          label: \"" + this.tableau.getLibelleAffiche()[j] + "\",\n          backgroundColor:  \"" + couleurTemp + "\",\n          borderColor: \"" + couleurTemp + "\",\n          pointColor: \"" + couleurTemp + "\",\n          pointStrokeColor: \"" + couleurTemp + "\",\n          pointHighlightFill: \"#fff\",\n          pointHighlightStroke: \"" + couleurTemp + "\",\n          data: [" + ordonne[index] + "]\n        }";
        }
      }
    }
    this.donneScript = "{\n      labels: [" + libelle + "],\n      datasets: [\n" + donneX + "        ]    }; \n";
  }
  public virtual string getScript() {
    string script = "<script>\n  $(function () {\nvar rectangleSet = false;" + getFunctionOnClick() + "    let data = " + this.donneScript + "    let chartCanvas = $(\"#" + this.parentName + "\").get(0).getContext(\"2d\");\n" + this.chart.getChartOption() + "  });\n</script>";
    return script;
  }
  public ChartOption() {}
  public virtual TableauRecherche getTableau() {
    return this.tableau;
  }
  public virtual string getParametrePdf() {
    return this.parametrePdf;
  }
  private void setParametrePdf(string parametrePdf) {
    this.parametrePdf = parametrePdf;
  }
  public virtual int getTailleSomme() {
    return this.tailleSomme;
  }
  public virtual void setTailleSomme(int tailleSomme) {
    this.tailleSomme = tailleSomme;
  }
  public virtual void setTableau(TableauRecherche tableau) {
    this.tableau = tableau;
  }
  public virtual int getX() {
    return this.x;
  }
  public virtual void setX(int x) {
    if (x < 0 || (this.tableau != null && x > (getTableau().getLibeEntete()).Length)) {
      x = 0;
    } else {
      this.x = x;
    }
  }
  public virtual int getY() {
    return this.y;
  }
  public virtual void setY(int y) {
    if (y < 0 || y < (this.tableau.getLibeEntete()).Length - this.tailleSomme) {
      this.y = (this.tableau.getLibeEntete()).Length - this.tailleSomme;
    } else {
      this.y = y;
    }
  }
  public virtual Charts getChart() {
    return this.chart;
  }
  public virtual void setChart(Charts chart) {
    this.chart = chart;
  }
  public virtual string[] getCouleur() {
    return this.couleur;
  }
  public virtual void setCouleur(string[] couleurs) {
    int taille = 0;
    this.couleur = couleurs;
    if (getTableau() != null) {
      if (Charts.isCercle(this.chart.getType())) {
        taille = (this.tableau.getData()).Length;
      } else {
        taille = (this.tableau.getLibeEntete()).Length;
      }
      if (couleurs == null || couleurs.Length == 0) {
        Couleur color = new Couleur(0, 255, 0);
        Couleur[] colors = color.genererCouleur(100, taille);
        this.couleur = new string[taille];
        for (int i = 0; i < taille; i++) {
          this.couleur[i] = colors[i].getCouleur();
        }
      } else {
        this.couleur = new string[taille];
        Couleur color = new Couleur(50, 60, 50);
        Couleur[] colors = color.genererCouleur(50, taille);
        int j = 0;
        int i = 0;
        for (i = i; i < couleurs.Length && i < taille; i++) {
          if (couleurs[i] != null) {
            this.couleur[i] = couleurs[i];
          } else {
            this.couleur[i] = colors[j].getCouleur();
            j++;
          }
        }
        for (j = j; i < taille; j++, i++) {
          this.couleur[i] = colors[j].getCouleur();
        }
      }
    }
  }
  public virtual string getColOnClick() {
    return this.colOnClick;
  }
  public virtual void setColOnClick(string colOnClick) {
    this.colOnClick = colOnClick;
  }
  public virtual string getFunctionOnClick() {
    try {
      if (this.colOnClick != null) {
        string nomVariable = this.colOnClick;
        string toReturn = "let " + nomVariable + " = [";
        ClassMAPTable[] data = getTableau().getData();
        string[] values = new string[data.Length];
        for (int i = 0; i < data.Length; i++) {
          values[i] = CGenUtil.getValeurInsert(data[i], this.colOnClick);
        }
        toReturn = toReturn + Utilitaire.tabToString(values, "'", ",");
        toReturn = toReturn + "];";
        this.chart.setNomVariable(nomVariable);
        return toReturn;
      }
    } catch (Exception e) {
      e.printStackTrace();
    }
    return "";
  }
  public virtual string getParentName() {
    return this.parentName;
  }
  public virtual void setParentName(string parentName) {
    this.parentName = parentName;
  }
    }
}

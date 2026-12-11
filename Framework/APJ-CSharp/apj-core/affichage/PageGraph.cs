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
    public class PageGraph : PageRechercheGroupe
    {
  private string jsonx = "";
  private string jsony = "";
  private int height = 230;
  private ChartOption chartOption;
  private string[] couleur;
  private int x = -1;
  private int y = -1;
  private Charts chart = new Charts();
  private string nomBoutonImprimer = "Imprimer";
  private string entete = "Graphique";
  private string chartName = "barChart";
  public PageGraph(ClassMAPTable o, HttpServletRequest req, string[] vrt, string[] listInterval, int nbRange, string[] colGr, string[] sommGr, int nbCol, int somGr) : base(o, req, vrt, listInterval, nbRange, colGr, sommGr, nbCol, somGr) {
    this.couleur = new string[getNbColGroupe() + getNbSommeGrp()];
  }
  public virtual string getJsonx() {
    return this.jsonx;
  }
  public virtual void setJsonx(string jsonx) {
    this.jsonx = jsonx;
  }
  public virtual string getJsony() {
    return this.jsony;
  }
  public virtual void setJsony(string jsony) {
    this.jsony = jsony;
  }
  public virtual int getHeight() {
    return this.height;
  }
  public virtual void setHeight(int height) {
    this.height = height;
  }
  public virtual Charts getChart() {
    return this.chart;
  }
  public virtual void setChart(Charts chart) {
    this.chart = chart;
  }
  public override void creerObjetPage() {
    Console.WriteLine("order =============" + getOrdre());
    getValeurFormulaire();
    preparerData();
    makeTableauRecap();
    string[] enteteAuto = Utilitaire.ajouterTableauString(getColGroupe(), getSommeGroupe());
    string critereLienTab = "<a href=" + getLien() + "?but=" + getApres() + "&numPag=1" + getApresLienPage() + this.formu.getListeCritereString();
    ClassMAPTable crt = getCritere();
    FieldInfo[] listF = crt.GetType().getDeclaredFields();
    setTableau(new TableauRecherche(getListe(), enteteAuto, critereLienTab, listF));
    verifierXY();
    this.chartOption = new ChartOption(getTableau(), getChart(), this.couleur, this.x, this.y, getNbSommeGrp());
    this.chartOption.setParentName(this.chartName);
    this.chartOption.setData();
  }
  public override void makeHtml() {
    string text = " <!--BAR CHART--> \n          <div class=\"box box-success\">\n            <div class=\"box-header with-border\">\n              <h3 class=\"box-title\">" + getTitre() + "</h3>\n\n            </div>\n            <div class=\"box-body\">\n              <div class=\"chart\">\n                <canvas id=\"" + this.chartName + "\" style=\"height:" + getHeight() + "px\"></canvas>\n              </div>\n            </div>\n             <!--/.box-body--> \n          </div>" + this.chartOption.getScript() + "\n";
    setHtml(text);
    Console.WriteLine("-------------------------------------------------------------------------");
    Console.WriteLine(text);
    Console.WriteLine("-------------------------------------------------------------------------");
  }
  public virtual ChartOption getChartOption() {
    return this.chartOption;
  }
  public virtual void setChartOption(ChartOption chartOption) {
    this.chartOption = chartOption;
  }
  public virtual int getIndiceColone(string colonneString) {
    int colonne = -1;
    string[] entete = Utilitaire.concatener(getColGroupe(), getColSomme());
    int taille = entete.Length;
    for (int i = 0; i < taille; i++) {
      if (entete[i].equalsIgnoreCase(colonneString)) {
        colonne = i;
        break;
      }
    }
    return colonne;
  }
  public virtual void setCouleur(string colonne, string color) {
    int indice = getIndiceColone(colonne);
    if (indice < 0) {
      throw new Exception("Colonne introuvable");
    }
    this.couleur[indice] = color;
  }
  private void verifierXY() {
    int difference = (getTableau().getLibeEntete()).Length - getNbSommeGrp();
    if (getTableau() != null &&
      this.x > difference) {
      this.x = 0;
      this.y -= difference;
    }
  }
  public virtual int getX() {
    return this.x;
  }
  public virtual void setX(string colonne) {
    this.x = getIndiceColone(colonne);
  }
  public virtual void setY(int Y) {
    if (Y >= getNbSommeGrp() + getNbColGroupe()) {
      this.y = getNbColGroupe();
    } else {
      this.y = Y;
    }
  }
  public virtual int getY() {
    return this.y;
  }
  public virtual void setX(int x) {
    if (x > getNbColGroupe()) {
      this.x = 0;
    } else {
      this.x = x;
    }
  }
  public virtual void setY(string colonne) {
    this.y = getIndiceColone(colonne);
  }
  public virtual void setCouleur(string[] couleurs) {
    this.couleur = couleurs;
  }
  public override string getBasPage() {
    string temp = "<form action=\"../ChartServlet\" methode=\"post\">\n  <input type=\"hidden\" name=\"data\" value=\"" + this.chartOption.getParametrePdf() + "\">\n  <input type=\"hidden\" name=\"chart\" value=\"" + getChart().getType() + "\">\n  <input type=\"hidden\" name=\"titre\" value=\"" + getTitre() + "\">\n  <input type=\"hidden\" name=\"entete\" value=\"" + getEntete() + "\">\n  <input class=\"btn btn-default\" type=\"submit\" value=\"" + getNomBoutonImprimer() + "\">\n</form>";
    return temp;
  }
  public virtual string getNomBoutonImprimer() {
    return this.nomBoutonImprimer;
  }
  public virtual void setNomBoutonImprimer(string nomBoutonImprimer) {
    this.nomBoutonImprimer = nomBoutonImprimer;
  }
  public virtual string getEntete() {
    return this.entete;
  }
  public virtual void setEntete(string entete) {
    this.entete = entete;
  }
  public virtual string getChartName() {
    return this.chartName;
  }
  public virtual void setChartName(string chartName) {
    this.chartName = chartName;
  }
  public override void makeCritere() {
    string ordreTempo = getOrdre();
    base.makeCritere();
    if (ordreTempo != null && ordreTempo.compareTo("") != 0) {
      setOrdre(ordreTempo);
    }
    if (getOrdre() == null)
      setOrdre(" order by " + Utilitaire.tabToString(getColGroupe(), "", ",") + " asc");
  }
    }
}

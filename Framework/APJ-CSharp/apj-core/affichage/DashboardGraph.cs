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
    public class DashboardGraph
    {
  private string icon;
  private string[] couleurs;
  private string backgroundColor;
  private PageRecherche pageRecherche;
  private PageRechercheGroupe pageRechercheGroupe;
  private DashboardGraphType type;
  private string html;
  private bool avecDate;
  private string lienPage;
  private string canvasId;
  private int colSpan;
  private string[] colValeur;
  private string[] colAffiche;
  private string[] colCroisee;
  private bool sansRecap;
  private string recap;
  private string dateColonne;
  private string titre;
  public virtual Dictionary<string, string> getCouleursMapping() {
    return this.couleursMapping;
  }
  private string lien; private string[] legendes; private bool afficherLegende; private string positionLegende; private string orientation; private string ordre; private int limite; private string[] unite; private string[] typesDataset; private bool multiAxes; private Dictionary<string, string[]> dataChart; private int dynamicChartHeight; private int dynamicChartWidth; private int barHeightPx; private int chartPaddingPx; private int etat; private Dictionary<string, string> couleursMapping; ClassMAPTable[] dataDirecteLigne; private DashboardPeriod periodeParDefaut;
  public virtual void setCouleursMapping(Dictionary<string, string> couleursMapping) {
    this.couleursMapping = couleursMapping;
  }
  public virtual DashboardPeriod getPeriodeParDefaut() {
    return this.periodeParDefaut;
  }
  public virtual void setPeriodeParDefaut(DashboardPeriod periodeParDefaut) {
    this.periodeParDefaut = periodeParDefaut;
  }
  public virtual ClassMAPTable[] getDataDirecteLigne() {
    if (this.dataDirecteLigne == null) {
      return getPageRecherche().getListe();
    }
    return this.dataDirecteLigne;
  }
  public virtual void setDataDirecteLigne(ClassMAPTable[] dataDirecteLigne) {
    this.dataDirecteLigne = dataDirecteLigne;
  }
  public DashboardGraph() {
    setBackgroundColor(ConstanteDashboard.DEFAULT_GRAPH_BACKGROUND_COLOR);
    setType(DashboardGraphType.UNDEFINED);
    setCouleurs(ConstanteDashboard.DEFAULT_COLORS);
    setColSpan(4);
    setSansRecap(true);
    setAvecDate(true);
    setIcon("");
    setLienPage("#");
    setDateColonne("daty");
    setDynamicChartWidth(0);
    setDynamicChartHeight(300);
    setOrdre("");
    setOrientation("vertical");
    setPositionLegende("bottom");
    setAfficherLegende(true);
    setLimite(0);
    setMultiAxes(false);
    setBarHeightPx(28);
    setChartPaddingPx(80);
    setColCroisee(new string[0]);
    setPeriodeParDefaut(DashboardPeriod.MOIS);
  }
  public DashboardGraph(PageRecherche pageRecherche, string[] colValeur, string[] colAffiche, string[] legendes, DashboardGraphType type) : this() {
    setColValeur(colValeur);
    setColAffiche(colAffiche);
    setPageRecherche(pageRecherche);
    setType(type);
    setLegendes(legendes);
  }
  public DashboardGraph(PageRechercheGroupe pageRecherche, string[] legendes, DashboardGraphType type) : this() {
    setPageRechercheGroupe(pageRecherche);
    setType(type);
    setColAffiche(pageRecherche.getColGroupe());
    setLegendes(legendes);
    setColValeur(pageRecherche.getColSomme());
  }
  public DashboardGraph(ClassMAPTable @base, HttpServletRequest request, string[] colValeur, string[] colAffiche, string[] legendes, int npp, string[] pourcentage, string dateColonne, DashboardGraphType type) : this() {
    string[] critere = new string[0];
    if (dateColonne != null && !dateColonne.isEmpty()) {
      critere = new string[] { dateColonne };
      setDateColonne(dateColonne);
      setAvecDate(true);
    }
    PageRechercheGroupe pageRechercheGroupe = new PageRechercheGroupe(@base, request, critere, critere, 4, colAffiche, colValeur, pourcentage, colAffiche.Length, colValeur.Length);
    pageRechercheGroupe.setNpp(npp);
    setPageRechercheGroupe(pageRechercheGroupe);
    setColValeur(colValeur);
    setLegendes(legendes);
    setColAffiche(colAffiche);
    setType(type);
  }
  public DashboardGraph(ClassMAPTable @base, HttpServletRequest req, string[] colValeur, string[] colAffiche, string[] legendes, string dateColonne, DashboardGraphType type) : this() {
    string[] critere = new string[0];
    if (dateColonne != null && !dateColonne.isEmpty()) {
      critere = new string[] { dateColonne };
      setDateColonne(dateColonne);
      setAvecDate(true);
    }
    PageRecherche pageRecherche = new PageRecherche(@base, req, critere, critere, 4, critere, critere.Length);
    setColValeur(colValeur);
    setColAffiche(colAffiche);
    setPageRecherche(pageRecherche);
    setType(type);
    setLegendes(legendes);
  }
  public DashboardGraph(DashboardGraph sourceGraphe, DashboardGraphType type) : this() {
    setPageRecherche(sourceGraphe.getPageRecherche());
    setPageRechercheGroupe(sourceGraphe.getPageRechercheGroupe());
    setDataChart(sourceGraphe.getDataChart());
    setType(type);
    setColValeur(sourceGraphe.getColValeur());
    setColSpan(sourceGraphe.getColSpan());
    setLegendes(sourceGraphe.getLegendes());
    setCouleurs(sourceGraphe.getCouleurs());
    setBackgroundColor(ConstanteDashboard.DEFAULT_GRAPH_BACKGROUND_COLOR);
    setTitre(sourceGraphe.getTitre());
    setUnite((sourceGraphe.getUnite() != null) ? (string[])sourceGraphe.getUnite().clone() : null);
    setTypesDataset((sourceGraphe.getTypesDataset() != null) ? (string[])sourceGraphe.getTypesDataset().clone() : null);
    setMultiAxes(sourceGraphe.isMultiAxes());
  }
  public virtual DashboardGraph transformer(DashboardGraphType type) {
    return new DashboardGraph(this, type);
  }
  public virtual void setPageRechercheGroupe(PageRechercheGroupe pageRechercheGroupe) {
    this.pageRechercheGroupe = pageRechercheGroupe;
  }
  public virtual PageRechercheGroupe getPageRechercheGroupe() {
    return this.pageRechercheGroupe;
  }
  public virtual string getIcon() {
    return this.icon;
  }
  public virtual void setIcon(string icon) {
    this.icon = icon;
  }
  public virtual string[] getCouleurs() {
    return this.couleurs;
  }
  public virtual void setCouleurs(string[] couleurs) {
    this.couleurs = couleurs;
  }
  public virtual string getBackgroundColor() {
    return this.backgroundColor;
  }
  public virtual void setBackgroundColor(string backgroundColor) {
    this.backgroundColor = backgroundColor;
  }
  public virtual PageRecherche getPageRecherche() {
    return this.pageRecherche;
  }
  public virtual void setPageRecherche(PageRecherche pageRecherche) {
    this.pageRecherche = pageRecherche;
  }
  public virtual DashboardGraphType getType() {
    return this.type;
  }
  public virtual void setType(DashboardGraphType type) {
    this.type = type;
  }
  public virtual void makeHtml() {
    string html = "";
    switch (this.type) {
      case var t__ when t__ == DashboardGraphType.CARD:
        html = makeCardHtml();
        break;
      case var t__ when t__ == DashboardGraphType.PIE:
        html = makePieHtml();
        html = html + getPieJavaScript();
        break;
      case var t__ when t__ == DashboardGraphType.DOUGHNUT:
        html = makePieHtml();
        html = html + getDoughnutJavaScript();
        break;
      case var t__ when t__ == DashboardGraphType.BAR:
        html = makeBarHtml();
        html = html + getBarJavaScript(false);
        break;
      case var t__ when t__ == DashboardGraphType.STACKED_BAR:
        html = makeStackedBarHtml();
        html = html + getBarJavaScript(true);
        break;
      case var t__ when t__ == DashboardGraphType.LINE:
        html = makeLineHtml();
        html = html + getLineJavaScript();
        break;
      default:
        if (this.pageRecherche != null) {
          html = this.pageRecherche.getTableau().getHtml();
        }
        if (this.pageRechercheGroupe != null) {
          html = this.pageRechercheGroupe.getTableau().getHtml();
        }
        break;
    }
    setHtml(html);
  }
  public virtual void creerObjetGraph() {
    if (getPageRechercheGroupe() != null) {
      preparerDataGroupe();
    }
    if (!isSansRecap() && getPageRecherche() != null) {
      setRecap(getPageRecherche().getTableauRecap().getDataDirecte()[0][1]);
    }
    if (getTitre() == null || getTitre().isEmpty()) {
      if (getPageRecherche() != null) {
        setTitre(getPageRecherche().getTitre());
      } else if (getPageRechercheGroupe() != null) {
        setTitre(getPageRechercheGroupe().getTitre());
      }
    }
    setLienPage(getLien() + "?but=" + getLienPage());
    setEtat(ConstanteDashboard.ETAT_GRAPH_CREE);
  }
  public virtual bool isAvecDate() {
    return this.avecDate;
  }
  public virtual void setAvecDate(bool avecDate) {
    this.avecDate = avecDate;
  }
  public virtual string getLienPage() {
    return this.lienPage;
  }
  public virtual void setLienPage(string lienPage) {
    this.lienPage = lienPage;
  }
  public virtual void setCanvasId(string canvasId) {
    this.canvasId = canvasId;
  }
  public virtual string getCanvasId() {
    if (this.canvasId == null) {
      return "canvas_" + getType().getVal() + "_" + JSystem.currentTimeMillis();
    }
    return this.canvasId;
  }
  public virtual void setTitre(string titre) {
    this.titre = titre;
  }
  public virtual void setColSpan(int colSpan) {
    this.colSpan = colSpan;
  }
  public virtual int getColSpan() {
    return this.colSpan;
  }
  public virtual void setColValeur(string[] colValeur) {
    this.colValeur = colValeur;
  }
  public virtual string[] getColValeur() {
    return this.colValeur;
  }
  public virtual void setSansRecap(bool sansRecap) {
    this.sansRecap = sansRecap;
  }
  public virtual bool isSansRecap() {
    return this.sansRecap;
  }
  public virtual string getRecap() {
    return this.recap;
  }
  public virtual void setRecap(string recap) {
    this.recap = recap;
  }
  public virtual Formulaire getFormu() {
    if (this.pageRecherche != null) {
      return getPageRecherche().getFormu();
    }
    if (this.pageRechercheGroupe != null) {
      return getPageRechercheGroupe().getFormu();
    }
    return null;
  }
  public virtual void setFormu(Formulaire formu) {
    if (this.pageRecherche != null) {
      this.pageRecherche.setFormu(formu);
    }
    if (this.pageRechercheGroupe != null) {
      this.pageRechercheGroupe.setFormu(formu);
    }
  }
  public virtual string getDateColonne() {
    return this.dateColonne;
  }
  public virtual void setDateColonne(string dateColonne) {
    this.dateColonne = dateColonne;
  }
  public virtual string getTitre() {
    return this.titre;
  }
  public virtual void setHtml(string html) {
    this.html = html;
  }
  public virtual string getHtml() {
    return this.html;
  }
  public virtual string getLien() {
    return this.lien;
  }
  public virtual void setLien(string lien) {
    this.lien = lien;
  }
  public virtual void setUtilisateur(UserEJB utilisateur) {
    if (this.pageRecherche != null) {
      this.pageRecherche.setUtilisateur(utilisateur);
    }
    if (this.pageRechercheGroupe != null) {
      this.pageRechercheGroupe.setUtilisateur(utilisateur);
    }
  }
  public virtual int getDynamicChartHeight() {
    return this.dynamicChartHeight;
  }
  public virtual void setDynamicChartHeight(int height) {
    this.dynamicChartHeight = height;
  }
  public virtual int getDynamicChartWidth() {
    return this.dynamicChartWidth;
  }
  public virtual void setDynamicChartWidth(int width) {
    this.dynamicChartWidth = width;
  }
  public virtual int getBarHeightPx() {
    return this.barHeightPx;
  }
  public virtual void setBarHeightPx(int barHeightPx) {
    this.barHeightPx = barHeightPx;
  }
  public virtual int getChartPaddingPx() {
    return this.chartPaddingPx;
  }
  public virtual void setChartPaddingPx(int chartPaddingPx) {
    this.chartPaddingPx = chartPaddingPx;
  }
  public virtual void creerObjetPage(string[] libEnteteDefaut, string[] colSom) {
    if (this.pageRecherche != null) {
      this.pageRecherche.creerObjetPage(libEnteteDefaut, colSom);
      setEtat(ConstanteDashboard.ETAT_PAGE_CREE);
    }
  }
  public virtual void creerObjetPage() {
    creerObjetPageCroise(getColCroisee(), getLienPage());
    creerObjetPage(getColValeur(), getColValeur());
  }
  public virtual void creerObjetPage(string[] libEnteteDefaut, string[] colSom, Connection con) {
    if (this.pageRecherche != null) {
      this.pageRecherche.creerObjetPage(libEnteteDefaut, colSom, con);
      setEtat(ConstanteDashboard.ETAT_PAGE_CREE);
    }
  }
  public virtual void creerObjetPage(Connection con) {
    creerObjetPageCroise(getColCroisee(), getLienPage(), con);
    creerObjetPage(getColValeur(), getColValeur(), con);
  }
  public virtual void creerObjetPageCroise(string[] colon, string lien) {
    if (this.pageRechercheGroupe != null) {
      this.pageRechercheGroupe.creerObjetPageCroise(colon, lien);
      setEtat(ConstanteDashboard.ETAT_PAGE_CREE);
    }
  }
  public virtual void creerObjetPageCroise(string[] colon, string lien, Connection c) {
    if (this.pageRechercheGroupe != null) {
      this.pageRechercheGroupe.creerObjetPageCroise(colon, lien, c);
      setEtat(ConstanteDashboard.ETAT_PAGE_CREE);
    }
  }
  public virtual string makeUnitCardFooter(string libelle, string somme, int index) {
    return "<div class=\"dashboard-card-row\"><span class=\"Label12pxRegular dashboard-card-label\">" + libelle + "</span><span class=\"Body12pxRegular dashboard-card-value\">" + somme + getUniteAt(index) + "</span></div>";
  }
  public virtual string makeCardFooter(string key, string[] values) {
    StringBuilder html = new StringBuilder("<div class=\"dashboard-card-footer\">");
    if (key == null && values == null && this.pageRecherche != null && this.colValeur.Length > 1) {
      TableauRecherche recap = this.pageRecherche.getTableauRecap();
      for (int i = 0; i < (this.pageRecherche.getColSomme()).Length; i++) {
        html.append(makeUnitCardFooter(getLegendes()[i], recap.getDataDirecte()[0][i + 2], i));
      }
    }
    else if (key != null && values != null) {
      for (int i = 0; i < values.Length; i++) {
        html.append(makeUnitCardFooter(this.legendes[i], values[i], i));
      }
    } else {
      return "";
    }
    html.append("</div>");
    return html.toString();
  }
  public virtual string makeCardTitle(string libelle, string somme) {
    StringBuilder html = new StringBuilder();
    html.append("<div class=\"dashboard-card-info\">");
    if (!isSansRecap()) {
      html.append("<div class=\"h520pxSemibold dashboard-card-title\">").append(getRecap()).append("</div>");
    }
    html.append("<div class=\"Body14pxSemiBold dashboard-card-subtitle-second\">").append(libelle).append("</div>");
    if (somme != null && !somme.isEmpty()) {
      html.append("<div class=\"dashboard-card-row Body14pxSemiBold\"><span class=\"dashboard-card-value\">").append(somme).append(getUniteAt(0)).append("</span></div>");
    }
    html.append("</div>");
    return html.toString();
  }
  public virtual string makeCardHtml() {
    if (this.pageRecherche != null) {
      return makeCardHtml(null, null);
    }
    StringBuilder html = new StringBuilder();
    foreach (KeyValuePair<string, string[]> entry in this.dataChart.entrySet()) {
      html.append(makeCardHtml(entry.getKey(), entry.getValue()));
    }
    return html.toString();
  }
  public virtual string makeCardHtml(string key, string[] values) {
    string html = "<div id='" + getCanvasId() + "' class=\"col-md-" + getColSpan() + " col-sm-6\"><div class=\"dashboard-card-wrapper\"><a href=\"" + getLienPage() + "\" class=\"dashboard-card-link\"><div class=\"box dashboard-card clickable\" style=\"background-color: " + getBackgroundColor() + ";\"><div class=\"box-body\"><div class=\" dashboard-card-header\"><div class=\"dashboard-card-content\">";
    if (getIcon() != null && !getIcon().trim().isEmpty()) {
      html = html + "<div class=\"dashboard-card-avatar\"><span class=\"material-symbols-rounded\" style=\"font-size: 24px; color: var(--Text-primary);\">" + getIcon() + "</span></div>";
    }
    string somme = null;
    string libelle = getTitre();
    if (key == null && values == null && this.pageRecherche != null && this.colValeur.Length == 1) {
      TableauRecherche recap = this.pageRecherche.getTableauRecap();
      somme = recap.getDataDirecte()[0][2];
    } else {
      libelle = key;
      if (values != null && values.Length == 1) {
        somme = values[0];
      }
    }
    if (libelle == null) {
      libelle = getTitre();
    }
    html = html + makeCardTitle(libelle, somme) + "</div></div></div>";
    html = html + makeCardFooter(key, values) + "</div></a></div></div>";
    return html;
  }
  public virtual string makePieHtml() {
    StringBuilder h = new StringBuilder();
    h.append("<div class=\"col-md-").append(this.colSpan).append(" col-sm-12\">");
    h.append("<div class=\"dashboard-card-wrapper\">");
    h.append("<div class=\"box dashboard-card dashboard-chart-box\" style=\"background-color: ").append(getBackgroundColor()).append(";\">");
    h.append("<div class=\"box-body\">");
    h.append("<div class=\"dashboard-card-header\">");
    h.append("<div class=\"dashboard-card-content\">");
    h.append("<div class=\"dashboard-card-avatar\">");
    h.append("<span class=\"material-symbols-rounded\" style=\"font-size: 24px; color: var(--Text-primary);\">").append(getIcon()).append("</span>");
    h.append("</div>");
    h.append("<div class=\"dashboard-card-info\">");
    h.append("<div class=\"Body14pxSemiBold dashboard-card-subtitle-second\">").append(getTitre()).append("</div>");
    h.append("</div>");
    h.append("</div>");
    h.append("</div>");
    string chartContainerId = "chartContainer_" + getCanvasId();
    h.append("<div id=\"").append(chartContainerId).append("\" class=\"chart-container\" style=\"position: relative; width: ").append((this.dynamicChartWidth > 0) ? (this.dynamicChartWidth + "px") : "100%").append("; height: ").append((this.dynamicChartHeight > 0) ? (this.dynamicChartHeight + "px") : "auto").append(";\">");
    h.append("<canvas id=\"").append(getCanvasId()).append("\"></canvas>");
    h.append("</div>");
    h.append("</div>");
    h.append("</div>");
    h.append("</div>");
    h.append("</div>");
    return h.toString();
  }
  public virtual string getPieJavaScript() {
    if ((getColValeur()).Length < 1) {
      throw new Exception("Pour un pie chart, il faut 1 colonne");
    }
    if (this.pageRechercheGroupe != null && this.dataChart != null && !this.dataChart.isEmpty()) {
      return getPieJavaScriptGroupe();
    }
    if (this.pageRecherche != null) {
      return getPieJavaScriptSimple();
    }
    return "<!-- Aucune source de donn\u00E9es disponible pour le pie chart -->";
  }
  private string getPieJavaScriptGroupe() {
    return getCircularChartJavaScriptGroupe("pie");
  }
  private string getPieJavaScriptSimple() {
    return getCircularChartJavaScriptSimple("pie");
  }
  public virtual string getDoughnutJavaScript() {
    if ((getColValeur()).Length < 1) {
      throw new Exception("Pour un doughnut chart, il faut 1 colonne");
    }
    if (this.pageRechercheGroupe != null && this.dataChart != null && !this.dataChart.isEmpty()) {
      return getCircularChartJavaScriptGroupe("doughnut");
    }
    if (this.pageRecherche != null) {
      return getCircularChartJavaScriptSimple("doughnut");
    }
    return "<!-- Aucune source de donn\u00E9es disponible pour le doughnut chart -->";
  }
  private string getCircularChartJavaScriptGroupe(string chartType) {
    string id = getCanvasId();
    StringBuilder labels = new StringBuilder("[");
    StringBuilder values = new StringBuilder("[");
    StringBuilder colors = new StringBuilder("[");
    int idx = 0;
    foreach (KeyValuePair<string, string[]> entry in this.dataChart.entrySet()) {
      string key = entry.getKey();
      if (key == null || key.trim().isEmpty())
        continue;  string[] vals = entry.getValue();
      if (idx > 0) {
        labels.append(", ");
        values.append(", ");
        colors.append(", ");
      }
      labels.append("\"").append(escapeJson(key)).append("\"");
      double num = 0.0D;
      try {
        if (vals != null && vals.Length > 0) {
          bool isCrossed = false;
          if (getColCroisee() != null && (getColCroisee()).Length > 0) {
            isCrossed = true;
          }
          if (isCrossed) {
            foreach (string valStr in vals) {
              if (valStr != null && !valStr.trim().isEmpty()) {
                num += Utilitaire.parseNombreFrancais(valStr);
              }
            }
          } else if (vals[0] != null && !vals[0].trim().isEmpty()) {
            num = Utilitaire.parseNombreFrancais(vals[0]);
          }
        }
      } catch (Exception exception) {}
      values.append(num);
      if (this.couleursMapping != null && this.couleursMapping.containsKey(key)) {
        colors.append("\"").append(this.couleursMapping.get(key)).append("\"");
      } else {
        colors.append("\"").append(this.couleurs[idx % this.couleurs.Length]).append("\"");
      }
      idx++;
    }
    labels.append("]");
    values.append("]");
    colors.append("]");
    StringBuilder js = new StringBuilder();
    js.append("<script>\n");
    js.append("(function() {\n");
    js.append("    var ctx").append(id).append(" = document.getElementById(\"").append(id).append("\").getContext('2d');\n");
    js.append("    // Calcul dynamique de la hauteur pour graphiques circulaires\n");
    js.append("    var chartContainerId = \"chartContainer_").append(id).append("\";\n");
    js.append("    var chartContainer = document.getElementById(chartContainerId);\n");
    js.append("    if (chartContainer) {\n");
    js.append("        var numLabels = ").append(this.dataChart.size()).append(";\n");
    js.append("        if (numLabels > 10) {\n");
    js.append("            var dynamicHeight = Math.min(600, 200 + numLabels * 20);\n");
    js.append("            chartContainer.style.height = dynamicHeight + 'px';\n");
    js.append("        }\n");
    js.append("    }\n");
    js.append("\n");
    js.append("    new Chart(ctx").append(id).append(", {\n");
    js.append("        type: \"").append(chartType).append("\",\n");
    js.append("        data: {\n");
    js.append("            labels: ").append(labels).append(",\n");
    js.append("            datasets: [{\n");
    js.append("                data: ").append(values).append(",\n");
    js.append("                backgroundColor: ").append(colors).append(",\n");
    js.append("                borderWidth: 1\n");
    js.append("            }]\n");
    js.append("        },\n");
    appendPieOptions(js);
    js.append("    });\n");
    js.append("})();\n");
    js.append("</script>\n");
    return js.toString();
  }
  private string getCircularChartJavaScriptSimple(string chartType) {
    ClassMAPTable[] data = this.pageRecherche.getTableau().getData();
    if (data == null || data.Length == 0) {
      return "<!-- Aucune donn\u00E9e disponible pour le pie chart -->";
    }
    StringBuilder labels = new StringBuilder("[");
    StringBuilder values = new StringBuilder("[");
    StringBuilder colors = new StringBuilder("[");
    for (int i = 0; i < data.Length; i++) {
      if (i > 0) {
        labels.append(", ");
        values.append(", ");
        colors.append(", ");
      }
      object lbl = data[i].getValeur(getColAffiche()[0]);
      object val = data[i].getValeur(getColValeur()[0]);
      labels.append("\"").append(escapeJson((lbl != null) ? lbl.toString() : "")).append("\"");
      values.append((val != null) ? val : Integer.valueOf(0));
      string keySimple = (lbl != null) ? lbl.toString() : "";
      if (this.couleursMapping != null && this.couleursMapping.containsKey(keySimple)) {
        colors.append("\"").append(this.couleursMapping.get(keySimple)).append("\"");
      } else {
        colors.append("\"").append(this.couleurs[i % this.couleurs.Length]).append("\"");
      }
    }
    labels.append("]");
    values.append("]");
    colors.append("]");
    string id = getCanvasId();
    StringBuilder js = new StringBuilder();
    js.append("<script>\n");
    js.append("(function() {\n");
    js.append("    var ctx").append(id).append(" = document.getElementById(\"").append(id).append("\").getContext('2d');\n");
    js.append("    // Calcul dynamique de la hauteur pour graphiques circulaires\n");
    js.append("    var chartContainerId = \"chartContainer_").append(id).append("\";\n");
    js.append("    var chartContainer = document.getElementById(chartContainerId);\n");
    js.append("    if (chartContainer) {\n");
    js.append("        var numLabels = ").append(data.Length).append(";\n");
    js.append("        if (numLabels > 10) {\n");
    js.append("            var dynamicHeight = Math.min(600, 200 + numLabels * 20);\n");
    js.append("            chartContainer.style.height = dynamicHeight + 'px';\n");
    js.append("        }\n");
    js.append("    }\n");
    js.append("\n");
    js.append("    new Chart(ctx").append(id).append(", {\n");
    js.append("        type: \"").append(chartType).append("\",\n");
    js.append("        data: {\n");
    js.append("            labels: ").append(labels).append(",\n");
    js.append("            datasets: [{\n");
    js.append("                data: ").append(values).append(",\n");
    js.append("                backgroundColor: ").append(colors).append(",\n");
    js.append("                borderWidth: 1\n");
    js.append("            }]\n");
    js.append("        },\n");
    appendPieOptions(js);
    js.append("    });\n");
    js.append("})();\n");
    js.append("</script>\n");
    return js.toString();
  }
  private void appendPieOptions(StringBuilder js) {
    js.append("        options: {\n");
    js.append("            responsive: true,\n");
    js.append("            maintainAspectRatio: false,\n");
    js.append("            legend: {\n");
    js.append("                display: ").append(this.afficherLegende).append(",\n");
    js.append("                position: \"").append(this.positionLegende).append("\",\n");
    js.append("                labels: { boxWidth: 12, padding: 10 }\n");
    js.append("            },\n");
    js.append("            tooltips: {\n");
    js.append("                callbacks: {\n");
    js.append("                    label: function(tooltipItem, d) {\n");
    js.append("                        var label = d.labels[tooltipItem.index] || '';\n");
    js.append("                        var value = d.datasets[0].data[tooltipItem.index];\n");
    js.append("                        return label + ': ' + value.toLocaleString('fr-FR') + \"").append(escapeJson(getUniteAt(0))).append("\";\n");
    js.append("                    }\n");
    js.append("                }\n");
    js.append("            }\n");
    js.append("        }\n");
  }
  protected internal virtual string escapeJson(string str) {
    if (str == null) return "";
    return str.replace("\\", "\\\\")
      .replace("\"", "\\\"")
      .replace("\n", "\\n")
      .replace("\r", "\\r")
      .replace("\t", "\\t");
  }
  public virtual void preparerDataGroupe() {
    if (this.pageRechercheGroupe == null)
      return;  ValeurEtiquette[][] tabEtiquette = this.pageRechercheGroupe.getTableau().getValeurEtiquette();
    if (this.dataChart == null && getColCroisee() != null && (getColCroisee()).Length > 0) {
      setDataChart(Utilitaire.transformerEtiquetteToMapLigne(tabEtiquette));
      setLegendes(Utilitaire.transformerEtiquetteToTab(tabEtiquette));
    } else if (this.dataChart == null) {
      this.dataChart = Utilitaire.transformerEtiquetteToMapTotal(tabEtiquette);
    }
    applyOrderAndLimit();
  }
  private void applyOrderAndLimit() {
    if (this.dataChart == null || this.dataChart.isEmpty()) {
      return;
    }
    List<KeyValuePair<string, string[]>> entries = new List<KeyValuePair<string, string[]>>(this.dataChart.entrySet());
    if ("asc".Equals(this.ordre)) {
      entries.sort((a, b) => {
            double valA = parseFirstValue((string[])a.getValue());
            double valB = parseFirstValue((string[])b.getValue());
            return JDouble.compare(valA, valB);
          });
    } else if ("desc".Equals(this.ordre)) {
      entries.sort((a, b) => {
            double valA = parseFirstValue((string[])a.getValue());
            double valB = parseFirstValue((string[])b.getValue());
            return JDouble.compare(valB, valA);
          });
    } else if ("none".Equals(this.ordre)) {
      entries.sort((a, b) => {
            string keyA = (a.getKey() != null) ? (string)a.getKey() : "";
            string keyB = (b.getKey() != null) ? (string)b.getKey() : "";
            return compareDateLabels(keyA, keyB);
          });
    }
    if (this.limite > 0 && entries.size() > this.limite) {
      entries = entries.subList(0, this.limite);
    }
    Dictionary<string, string[]> sortedData = new Dictionary<string, string[]>();
    foreach (KeyValuePair<string, string[]> entry in entries) {
      sortedData.put(entry.getKey(), entry.getValue());
    }
    this.dataChart = (Dictionary<string, string[]>)sortedData;
  }
  private double parseFirstValue(string[] values) {
    if (values == null || values.Length == 0) return 0.0D;
    try {
      if (values[0] != null && !values[0].trim().isEmpty()) {
        return Utilitaire.parseNombreFrancais(values[0]);
      }
    } catch (Exception e) {
      return 0.0D;
    }
    return 0.0D;
  }
  private int compareDateLabels(string a, string b) {
    long keyA = parseDateLabelToSortKey(a);
    long keyB = parseDateLabelToSortKey(b);
    if (keyA != Long.MAX_VALUE && keyB != Long.MAX_VALUE) {
      return Long.compare(keyA, keyB);
    }
    return a.compareTo(b);
  }
  private long parseDateLabelToSortKey(string label) {
    if (label == null || label.trim().isEmpty()) return Long.MAX_VALUE;
    label = label.trim();
    try {
      string[] parts = label.split("/");
      if (parts.Length == 3) {
        int day = Integer.parseInt(parts[0].trim());
        int month = Integer.parseInt(parts[1].trim());
        int year = Integer.parseInt(parts[2].trim());
        return year * 10000L + month * 100L + day;
      }
      if (parts.Length == 2) {
        int month = Integer.parseInt(parts[0].trim());
        int year = Integer.parseInt(parts[1].trim());
        return year * 10000L + month * 100L;
      }
      if (label.contains("-S")) {
        string[] weekParts = label.split("-S");
        int year = Integer.parseInt(weekParts[0].trim());
        int week = Integer.parseInt(weekParts[1].trim());
        return year * 10000L + week;
      }
      if (label.matches("\\d{4}")) {
        return Long.parseLong(label) * 10000L;
      }
    } catch (Exception exception) {}
    return Long.MAX_VALUE;
  }
  public virtual string makeBarHtml() {
    return makeChartHtml("bar");
  }
  public virtual string makeStackedBarHtml() {
    return makeChartHtml("bar");
  }
  public virtual string getBarJavaScript(bool stacked) {
    if (this.pageRechercheGroupe != null && this.dataChart != null && !this.dataChart.isEmpty()) {
      return getChartJavaScriptGroupe("bar", stacked);
    }
    if (this.pageRecherche != null) {
      return getChartJavaScriptSimple("bar", stacked);
    }
    return "<!-- Aucune source de donn\u00E9es disponible pour le stacked bar chart -->";
  }
  public virtual string getStackedBarJavaScript() {
    return getBarJavaScript(true);
  }
  private void appendChartOptions(StringBuilder js, string chartType) {
    appendChartOptions(js, chartType, false);
  }
  private void appendChartOptions(StringBuilder js, string chartType, bool isStacked) {
    js.append("        options: {\n");
    js.append("            responsive: true,\n");
    js.append("            maintainAspectRatio: false,\n");
    if (isStacked && "bar".Equals(chartType)) {
      js.append("            scales: {\n");
      js.append("                xAxes: [{ stacked: true }],\n");
      js.append("                yAxes: [{ stacked: true }]\n");
      js.append("            },\n");
    } else {
      js.append("            scales: {\n");
      if ("horizontal".equalsIgnoreCase(this.orientation)) {
        js.append("                xAxes: [{\n");
        js.append("                    ticks: {\n");
        js.append("                        beginAtZero: true,\n");
        js.append("                        callback: function(value) {\n");
        js.append("                            return value.toLocaleString('fr-FR');\n");
        js.append("                        }\n");
        js.append("                    }\n");
        js.append("                }]\n");
      } else if (this.multiAxes && this.colValeur != null && this.colValeur.Length > 1) {
        appendMultiAxesScales(js);
      } else {
        js.append("                yAxes: [{\n");
        js.append("                    ticks: {\n");
        js.append("                        beginAtZero: true,\n");
        js.append("                        callback: function(value) {\n");
        js.append("                            return value.toLocaleString('fr-FR');\n");
        js.append("                        }\n");
        js.append("                    }\n");
        js.append("                }]\n");
      }
      js.append("            },\n");
    }
    js.append("            legend: {\n");
    js.append("                display: ").append(this.afficherLegende).append(",\n");
    js.append("                position: \"").append(this.positionLegende).append("\"\n");
    js.append("            },\n");
    js.append("            tooltips: {\n");
    js.append("                mode: 'index',\n");
    js.append("                intersect: false,\n");
    js.append("                callbacks: {\n");
    js.append("                    label: function(tooltipItem, data) {\n");
    js.append("                        var dsLabel = data.datasets[tooltipItem.datasetIndex].label || '';\n");
    js.append("                        var unites = [");
    if (this.unite != null) {
      for (int i = 0; i < this.unite.Length; i++) {
        if (i > 0) js.append(", ");
        js.append("\"").append(escapeJson((this.unite[i] != null) ? this.unite[i] : "")).append("\"");
      }
    }
    js.append("];\n");
    js.append("                        var u = tooltipItem.datasetIndex < unites.length ? unites[tooltipItem.datasetIndex] : '';\n");
    js.append("if(unites.length === 1) { u = unites[0]; }\n");
    js.append("                        var value = (tooltipItem.xLabel !== undefined && tooltipItem.xLabel !== null && !isNaN(Number(tooltipItem.xLabel))) ? tooltipItem.xLabel : tooltipItem.yLabel;\n");
    js.append("                        return dsLabel + ': ' + Number(value).toLocaleString('fr-FR') + u;\n");
    js.append("                    }\n");
    js.append("                }\n");
    js.append("            }\n");
    js.append("        }\n");
  }
  private void appendMultiAxesScales(StringBuilder js) {
    int nbAxes = this.colValeur.Length;
    string[] legendesLabels = getLegendes();
    js.append("                xAxes: [{\n");
    js.append("                    ticks: {\n");
    js.append("                        autoSkip: false,\n");
    js.append("                        maxRotation: 60,\n");
    js.append("                        minRotation: 45,\n");
    js.append("                        fontSize: 10\n");
    js.append("                    },\n");
    js.append("                    gridLines: { color: 'rgba(255,255,255,0.04)' }\n");
    js.append("                }],\n");
    js.append("                yAxes: [\n");
    for (int i = 0; i < nbAxes; i++) {
      string axisId = "y-axis-" + i;
      string position = (i == 0) ? "left" : "right";
      string labelString = (legendesLabels != null && i < legendesLabels.Length) ? legendesLabels[i] : ("S\u00E9rie " + (i + 1));
      string color = this.couleurs[i % this.couleurs.Length];
      string uniteStr = getUniteAt(i);
      if (i > 0) js.append(",\n");
      js.append("                    {\n");
      js.append("                        id: \"").append(axisId).append("\",\n");
      js.append("                        position: \"").append(position).append("\",\n");
      js.append("                        scaleLabel: {\n");
      js.append("                            display: true,\n");
      js.append("                            labelString: \"").append(escapeJson(labelString)).append("\",\n");
      js.append("                            fontColor: \"").append(color).append("\",\n");
      js.append("                            fontSize: 11\n");
      js.append("                        },\n");
      js.append("                        ticks: {\n");
      js.append("                            beginAtZero: true,\n");
      js.append("                            fontColor: \"").append(color).append("\",\n");
      js.append("                            callback: function(value) {\n");
      js.append("                                return value.toLocaleString('fr-FR')").append(uniteStr.isEmpty() ? "" : (" + \"" + escapeJson(uniteStr) + "\"")).append(";\n");
      js.append("                            }\n");
      js.append("                        },\n");
      if (i == 0) {
        js.append("                        gridLines: { color: 'rgba(").append(hexToRgb(color)).append(",0.08)' }\n");
      } else {
        js.append("                        gridLines: { drawOnChartArea: false }\n");
      }
      js.append("                    }");
    }
    js.append("\n                ]\n");
  }
  private string hexToRgb(string hex) {
    if (hex == null || hex.isEmpty()) return "0,0,0";
    hex = hex.replace("#", "");
    try {
      int r = Integer.parseInt(hex.substring(0, 2), 16);
      int g = Integer.parseInt(hex.substring(2, 4), 16);
      int b = Integer.parseInt(hex.substring(4, 6), 16);
      return r + "," + g + "," + b;
    } catch (Exception e) {
      return "0,0,0";
    }
  }
  public virtual string makeLineHtml() {
    return makeChartHtml("line");
  }
  private string makeChartHtml(string chartType) {
    StringBuilder h = new StringBuilder();
    h.append("<div class=\"col-md-").append(this.colSpan).append(" col-sm-12\">");
    h.append("<div class=\"dashboard-card-wrapper\">");
    h.append("<div class=\"box dashboard-card dashboard-chart-box\" style=\"background-color: ").append(getBackgroundColor()).append(";\">");
    h.append("<div class=\"box-body\">");
    h.append("<div class=\"dashboard-card-header\">");
    h.append("<div class=\"dashboard-card-content\">");
    h.append("<div class=\"dashboard-card-avatar\">");
    h.append("<span class=\"material-symbols-rounded\" style=\"font-size: 24px; color: var(--Text-primary);\">").append(getIcon()).append("</span>");
    h.append("</div>");
    h.append("<div class=\"dashboard-card-info\">");
    h.append("<div class=\"Body14pxSemiBold dashboard-card-subtitle-second\">").append(getTitre()).append("</div>");
    h.append("</div>");
    h.append("</div>");
    foreach (string col in getColAffiche()) {
      if (col.equalsIgnoreCase(getDateColonne()) && (this.type == DashboardGraphType.BAR || this.type == DashboardGraphType.LINE)) {
        h.append(makePeriodSelector());
        break;
      }
    }
    h.append("</div>");
    string chartContainerId = "chartContainer_" + getCanvasId();
    h.append("<div id=\"").append(chartContainerId).append("\" class=\"chart-container\" style=\"position: relative; width: ").append((this.dynamicChartWidth > 0) ? (this.dynamicChartWidth + "px") : "100%").append(";\" height: ").append(";\">");
    h.append("<canvas id=\"").append(getCanvasId()).append("\"></canvas>");
    h.append("</div>");
    h.append("</div>");
    h.append("</div>");
    h.append("</div>");
    h.append("</div>");
    return h.toString();
  }
  private string makePeriodSelector() {
    string selectId = "period_" + getCanvasId();
    string def = (this.periodeParDefaut != null) ? this.periodeParDefaut.getValue() : "mois";
    StringBuilder html = new StringBuilder();
    html.append("<div class=\"dashboard-period-selector\" style=\"margin-left: auto;\">");
    html.append("<select id=\"").append(selectId).append("\" class=\"form-control form-control-sm\" style=\"width: auto; display: inline-block;\">");
    html.append("<option value=\"jour\"").append("jour".Equals(def) ? " selected" : "").append(">Par jour</option>");
    html.append("<option value=\"semaine\"").append("semaine".Equals(def) ? " selected" : "").append(">Par semaine</option>");
    html.append("<option value=\"mois\"").append("mois".Equals(def) ? " selected" : "").append(">Par mois</option>");
    html.append("<option value=\"annee\"").append("annee".Equals(def) ? " selected" : "").append(">Par ann&eacute;e</option>");
    html.append("</select>");
    html.append("</div>");
    return html.toString();
  }
  public virtual string getLineJavaScript() {
    if (this.pageRechercheGroupe != null && this.dataChart != null && !this.dataChart.isEmpty()) {
      return getChartJavaScriptGroupe("line");
    }
    if (this.pageRecherche != null) {
      return getChartJavaScriptSimple("line");
    }
    return "<!-- Aucune source de donn\u00E9es disponible pour le line chart -->";
  }
  private string getChartJavaScriptGroupe(string chartType) {
    return getChartJavaScriptGroupe(chartType, false);
  }
  private string getChartJavaScriptGroupe(string chartType, bool isStacked) {
    string id = getCanvasId();
    string selectId = "period_" + id;
    StringBuilder js = new StringBuilder();
    js.append("<script>\n");
    js.append("(function() {\n");
    js.append("    var rawData_").append(id).append(" = {\n");
    js.append("        labels: [],\n");
    js.append("        datasets: []\n");
    js.append("    };\n\n");
    int nbDatasets = 0;
    foreach (KeyValuePair<string, string[]> entry in this.dataChart.entrySet()) {
      if (entry.getValue() != null && ((string[])entry.getValue()).Length > 0) {
        nbDatasets = ((string[])entry.getValue()).Length;
        break;
      }
    }
    for (int i = 0; i < nbDatasets; i++) {
      js.append("    rawData_").append(id).append(".datasets[").append(i).append("] = [];\n");
    }
    js.append("\n");
    foreach (KeyValuePair<string, string[]> entry in this.dataChart.entrySet()) {
      string key = entry.getKey();
      if (key == null || key.trim().isEmpty())
        continue;  string[] values = entry.getValue();
      js.append("    rawData_").append(id).append(".labels.push(\"").append(escapeJson(key)).append("\");\n");
      if (values != null) {
        for (int k = 0; k < values.Length && k < nbDatasets; k++) {
          double value = 0.0D;
          try {
            if (values[k] != null && !values[k].trim().isEmpty()) {
              value = Utilitaire.parseNombreFrancais(values[k]);
            }
          } catch (Exception e) {
            value = 0.0D;
          }
          js.append("    rawData_").append(id).append(".datasets[").append(k).append("].push(").append(value).append(");\n");
        }
      }
    }
    js.append("\n    // Fonction pour regrouper les donn\u00E9es par p\u00E9riode\n");
    js.append("    function groupByPeriod_").append(id).append("(period) {\n");
    js.append("        var grouped = {};\n");
    js.append("        var labels = rawData_").append(id).append(".labels;\n");
    js.append("        \n");
    js.append("        for (var i = 0; i < labels.length; i++) {\n");
    js.append("            var date = labels[i];\n");
    js.append("            var key = formatDateByPeriod(date, period);\n");
    js.append("            \n");
    js.append("            if (!grouped[key]) {\n");
    js.append("                grouped[key] = [];\n");
    js.append("                for (var d = 0; d < rawData_").append(id).append(".datasets.length; d++) {\n");
    js.append("                    grouped[key].push(0);\n");
    js.append("                }\n");
    js.append("            }\n");
    js.append("            \n");
    js.append("            for (var d = 0; d < rawData_").append(id).append(".datasets.length; d++) {\n");
    js.append("                grouped[key][d] += rawData_").append(id).append(".datasets[d][i];\n");
    js.append("            }\n");
    js.append("        }\n");
    js.append("        \n");
    js.append("        // Construire un tableau de paires [label, valeurs] pour pouvoir trier\n");
    js.append("        var keys = Object.keys(grouped);\n");
    js.append("        var pairs = [];\n");
    js.append("        for (var i = 0; i < keys.length; i++) {\n");
    js.append("            pairs.push({ label: keys[i], values: grouped[keys[i]] });\n");
    js.append("        }\n");
    js.append("        \n");
    js.append("        // Tri des donn\u00E9es selon l'ordre sp\u00E9cifi\u00E9\n");
    js.append("        var sortOrder = \"").append(this.ordre).append("\";\n");
    js.append("        if (sortOrder === 'asc') {\n");
    js.append("            pairs.sort(function(a, b) { return a.values[0] - b.values[0]; });\n");
    js.append("        } else if (sortOrder === 'desc') {\n");
    js.append("            pairs.sort(function(a, b) { return b.values[0] - a.values[0]; });\n");
    js.append("        } else {\n");
    js.append("            // Par d\u00E9faut, trier par le label (date/cl\u00E9) en ordre chronologique\n");
    js.append("            pairs.sort(function(a, b) { return compareDateLabels(a.label, b.label); });\n");
    js.append("        }\n");
    js.append("        \n");
    js.append("        // Limiter les donn\u00E9es si n\u00E9cessaire (top N)\n");
    js.append("        var limit = ").append(this.limite).append(";\n");
    js.append("        if (limit > 0 && pairs.length > limit) {\n");
    js.append("            pairs = pairs.slice(0, limit);\n");
    js.append("        }\n");
    js.append("        \n");
    js.append("        // Construire le r\u00E9sultat final\n");
    js.append("        var result = { labels: [], datasets: [] };\n");
    js.append("        for (var d = 0; d < rawData_").append(id).append(".datasets.length; d++) {\n");
    js.append("            result.datasets.push([]);\n");
    js.append("        }\n");
    js.append("        \n");
    js.append("        for (var i = 0; i < pairs.length; i++) {\n");
    js.append("            result.labels.push(pairs[i].label);\n");
    js.append("            for (var d = 0; d < pairs[i].values.length; d++) {\n");
    js.append("                result.datasets[d].push(pairs[i].values[d]);\n");
    js.append("            }\n");
    js.append("        }\n");
    js.append("        \n");
    js.append("        return result;\n");
    js.append("    }\n\n");
    js.append("    function formatDateByPeriod(dateStr, period) {\n");
    js.append("        try {\n");
    js.append("            var parts = dateStr.split('/');\n");
    js.append("            if (parts.length !== 3) return dateStr;\n");
    js.append("            \n");
    js.append("            var day = parseInt(parts[0]);\n");
    js.append("            var month = parseInt(parts[1]);\n");
    js.append("            var year = parseInt(parts[2]);\n");
    js.append("            var date = new Date(year, month - 1, day);\n");
    js.append("            \n");
    js.append("            if (period === 'jour') {\n");
    js.append("                return dateStr;\n");
    js.append("            } else if (period === 'semaine') {\n");
    js.append("                var week = getWeekNumber(date);\n");
    js.append("                return year + '-S' + (week < 10 ? '0' + week : week);\n");
    js.append("            } else if (period === 'mois') {\n");
    js.append("                return (month < 10 ? '0' + month : month) + '/' + year;\n");
    js.append("            } else if (period === 'annee') {\n");
    js.append("                return year.toString();\n");
    js.append("            } else {\n");
    js.append("                return dateStr;\n");
    js.append("            }\n");
    js.append("        } catch(e) {\n");
    js.append("            return dateStr;\n");
    js.append("        }\n");
    js.append("    }\n\n");
    js.append("    function getWeekNumber(date) {\n");
    js.append("        var d = new Date(Date.UTC(date.getFullYear(), date.getMonth(), date.getDate()));\n");
    js.append("        var dayNum = d.getUTCDay() || 7;\n");
    js.append("        d.setUTCDate(d.getUTCDate() + 4 - dayNum);\n");
    js.append("        var yearStart = new Date(Date.UTC(d.getUTCFullYear(),0,1));\n");
    js.append("        return Math.ceil((((d - yearStart) / 86400000) + 1)/7);\n");
    js.append("    }\n\n");
    js.append("    function parseDateLabelToSortKey(label) {\n");
    js.append("        if (!label || !label.trim()) return Number.MAX_SAFE_INTEGER;\n");
    js.append("        label = label.trim();\n");
    js.append("        try {\n");
    js.append("            var parts = label.split('/');\n");
    js.append("            if (parts.length === 3) {\n");
    js.append("                var day = parseInt(parts[0], 10);\n");
    js.append("                var month = parseInt(parts[1], 10);\n");
    js.append("                var year = parseInt(parts[2], 10);\n");
    js.append("                return year * 10000 + month * 100 + day;\n");
    js.append("            }\n");
    js.append("            if (parts.length === 2) {\n");
    js.append("                var m = parseInt(parts[0], 10);\n");
    js.append("                var y = parseInt(parts[1], 10);\n");
    js.append("                return y * 10000 + m * 100;\n");
    js.append("            }\n");
    js.append("            if (label.indexOf('-S') !== -1) {\n");
    js.append("                var wp = label.split('-S');\n");
    js.append("                return parseInt(wp[0], 10) * 10000 + parseInt(wp[1], 10);\n");
    js.append("            }\n");
    js.append("            if (/^\\d{4}$/.test(label)) {\n");
    js.append("                return parseInt(label, 10) * 10000;\n");
    js.append("            }\n");
    js.append("        } catch(e) {}\n");
    js.append("        return Number.MAX_SAFE_INTEGER;\n");
    js.append("    }\n\n");
    js.append("    function compareDateLabels(a, b) {\n");
    js.append("        var keyA = parseDateLabelToSortKey(a);\n");
    js.append("        var keyB = parseDateLabelToSortKey(b);\n");
    js.append("        if (keyA !== Number.MAX_SAFE_INTEGER && keyB !== Number.MAX_SAFE_INTEGER) return keyA - keyB;\n");
    js.append("        return a < b ? -1 : a > b ? 1 : 0;\n");
    js.append("    }\n\n");
    js.append("    var ctx").append(id).append(" = document.getElementById(\"").append(id).append("\").getContext('2d');\n");
    string def = (this.periodeParDefaut != null) ? this.periodeParDefaut.getValue() : "mois";
    js.append("    var chartData = groupByPeriod_").append(id).append("('").append(def).append("');\n");
    js.append("    var datasets = [];\n");
    js.append("\n    // Calcul dynamique de la hauteur pour les graphiques horizontaux\n");
    js.append("    var chartContainerId = \"chartContainer_").append(id).append("\";\n");
    js.append("    var chartContainer = document.getElementById(chartContainerId);\n");
    js.append("    if (chartContainer && chartData.labels.length > 0) {\n");
    js.append("        var barHeight = ").append(this.barHeightPx).append("; // hauteur par barre en pixels\n");
    js.append("        var padding = ").append(this.chartPaddingPx).append("; // padding pour axes et l\u00E9gende\n");
    js.append("        var minHeight = 300; // hauteur minimale en pixels\n");
    js.append("        var numLabels = chartData.labels.length;\n");
    js.append("        var orientation = \"").append(this.orientation).append("\";\n");
    js.append("        // Appliquer la hauteur dynamique uniquement pour les graphiques horizontaux\n");
    js.append("        if (orientation === 'horizontal') {\n");
    js.append("            var dynamicHeight = Math.max(minHeight, (numLabels * barHeight) + padding);\n");
    js.append("            chartContainer.style.height = dynamicHeight + 'px';\n");
    js.append("        } else {\n");
    js.append("            // Pour graphiques verticaux, pas de hauteur sp\u00E9cifique (utilise le responsive)\n");
    js.append("            chartContainer.style.height = '").append((this.dynamicChartHeight > 0) ? (this.dynamicChartHeight + "px") : "auto").append("';\n");
    js.append("        }\n");
    js.append("    }\n");
    string[] legendesLabels = getLegendes();
    for (int j = 0; j < nbDatasets; j++) {
      string label = (legendesLabels != null && j < legendesLabels.Length) ? legendesLabels[j] : ("S\u00E9rie " + (j + 1));
      string color = this.couleurs[j % this.couleurs.Length];
      string datasetType = getTypeDatasetAt(j);
      bool isLine = "line".Equals(datasetType);
      js.append("    datasets.push({\n");
      js.append("        label: \"").append(escapeJson(label)).append("\",\n");
      js.append("        data: chartData.datasets[").append(j).append("],\n");
      if (this.multiAxes || (this.typesDataset != null && this.typesDataset.Length > 0)) {
        js.append("        type: \"").append(datasetType).append("\",\n");
      }
      if (this.multiAxes && this.colValeur != null && this.colValeur.Length > 1) {
        js.append("        yAxisID: 'y-axis-").append(j).append("\",\n");
      }
      if (isLine) {
        js.append("        backgroundColor: 'rgba(0,0,0,0)',\n");
        js.append("        borderColor: \"").append(color).append("\",\n");
        js.append("        borderWidth: 2,\n");
        js.append("        pointRadius: 3,\n");
        js.append("        pointBackgroundColor: \"").append(color).append("\",\n");
        js.append("        fill: false,\n");
        js.append("        tension: 0.3\n");
      } else {
        js.append("        backgroundColor: \"").append(color).append("\",\n");
        js.append("        borderColor: \"").append(color).append("\",\n");
        js.append("        borderWidth: 1\n");
      }
      js.append("    });\n");
    }
    string effectiveChartType = chartType;
    if ("bar".Equals(chartType) && "horizontal".equalsIgnoreCase(this.orientation)) {
      effectiveChartType = "horizontalBar";
    }
    js.append("\n    var chart_").append(id).append(" = new Chart(ctx").append(id).append(", {\n");
    js.append("        type: \"").append(effectiveChartType).append("\",\n");
    js.append("        data: {\n");
    js.append("            labels: chartData.labels,\n");
    js.append("            datasets: datasets\n");
    js.append("        },\n");
    appendChartOptions(js, chartType, isStacked);
    js.append("    });\n\n");
    js.append("    var selector = document.getElementById(\"").append(selectId).append("\");\n");
    js.append("    if (selector) {\n");
    js.append("        selector.addEventListener('change', function() {\n");
    js.append("            var newData = groupByPeriod_").append(id).append("(this.value);\n");
    js.append("            chart_").append(id).append(".data.labels = newData.labels;\n");
    js.append("            for (var i = 0; i < newData.datasets.length; i++) {\n");
    js.append("                chart_").append(id).append(".data.datasets[i].data = newData.datasets[i];\n");
    js.append("            }\n");
    js.append("            chart_").append(id).append(".update();\n");
    js.append("        });\n");
    js.append("    }\n");
    js.append("})();\n");
    js.append("</script>\n");
    return js.toString();
  }
  private string getChartJavaScriptSimple(string chartType) {
    return getChartJavaScriptSimple(chartType, false);
  }
  private string getChartJavaScriptSimple(string chartType, bool isStacked) {
    ClassMAPTable[] data = this.pageRecherche.getTableau().getData();
    string[] sommeAffiche = getColValeur();
    if (data == null || data.Length == 0 || sommeAffiche == null || sommeAffiche.Length == 0) {
      return "<!-- Aucune donn\u00E9e disponible pour le " + chartType + " chart -->";
    }
    string id = getCanvasId();
    StringBuilder js = new StringBuilder();
    js.append("<script>\n");
    js.append("(function() {\n");
    js.append("    var pairs = [];\n");
    for (int r = 0; r < data.Length; r++) {
      object lbl = data[r].getValeur(getColAffiche()[0]);
      js.append("    pairs.push({ label: \"").append(escapeJson((lbl != null) ? lbl.toString() : "")).append("\", values: [");
      for (int j = 0; j < sommeAffiche.Length; j++) {
        if (j > 0) js.append(", ");
        object val = data[r].getValeur(sommeAffiche[j]);
        double num = 0.0D;
        try {
          if (val != null && !val.toString().trim().isEmpty()) {
            num = JDouble.parseDouble(val.toString().trim().replace(",", ".").replaceAll("[^\\d.]", ""));
          }
        } catch (Exception exception) {}
        js.append(num);
      }
      js.append("] });\n");
    }
    js.append("\n    // Tri des donn\u00E9es\n");
    js.append("    function parseDateLabelToSortKey(label) {\n");
    js.append("        if (!label || !label.trim()) return Number.MAX_SAFE_INTEGER;\n");
    js.append("        label = label.trim();\n");
    js.append("        try {\n");
    js.append("            var parts = label.split('/');\n");
    js.append("            if (parts.length === 3) {\n");
    js.append("                return parseInt(parts[2],10)*10000 + parseInt(parts[1],10)*100 + parseInt(parts[0],10);\n");
    js.append("            }\n");
    js.append("            if (parts.length === 2) {\n");
    js.append("                return parseInt(parts[1],10)*10000 + parseInt(parts[0],10)*100;\n");
    js.append("            }\n");
    js.append("            if (label.indexOf('-S') !== -1) {\n");
    js.append("                var wp = label.split('-S');\n");
    js.append("                return parseInt(wp[0],10)*10000 + parseInt(wp[1],10);\n");
    js.append("            }\n");
    js.append("            if (/^\\d{4}$/.test(label)) return parseInt(label,10)*10000;\n");
    js.append("        } catch(e) {}\n");
    js.append("        return Number.MAX_SAFE_INTEGER;\n");
    js.append("    }\n");
    js.append("    function compareDateLabels(a, b) {\n");
    js.append("        var kA = parseDateLabelToSortKey(a), kB = parseDateLabelToSortKey(b);\n");
    js.append("        if (kA !== Number.MAX_SAFE_INTEGER && kB !== Number.MAX_SAFE_INTEGER) return kA - kB;\n");
    js.append("        return a < b ? -1 : a > b ? 1 : 0;\n");
    js.append("    }\n");
    if ("asc".Equals(this.ordre)) {
      js.append("    pairs.sort(function(a, b) { return a.values[0] - b.values[0]; });\n");
    } else if ("desc".Equals(this.ordre)) {
      js.append("    pairs.sort(function(a, b) { return b.values[0] - a.values[0]; });\n");
    } else {
      js.append("    pairs.sort(function(a, b) { return compareDateLabels(a.label, b.label); });\n");
    }
    if (this.limite > 0) {
      js.append("    // Limiter au top ").append(this.limite).append("\n");
      js.append("    if (pairs.length > ").append(this.limite).append(") {\n");
      js.append("        pairs = pairs.slice(0, ").append(this.limite).append(");\n");
      js.append("    }\n");
    }
    js.append("\n    var labels = [];\n"); int c;
    for (c = 0; c < sommeAffiche.Length; c++) {
      js.append("    var data").append(c).append(" = [];\n");
    }
    js.append("    for (var i = 0; i < pairs.length; i++) {\n");
    js.append("        labels.push(pairs[i].label);\n");
    for (c = 0; c < sommeAffiche.Length; c++) {
      js.append("        data").append(c).append(".push(pairs[i].values[").append(c).append("]);\n");
    }
    js.append("    }\n");
    js.append("\n");
    js.append("    var ctx").append(id).append(" = document.getElementById(\"").append(id).append("\").getContext('2d');\n");
    js.append("    // Calcul dynamique de la hauteur pour les graphiques horizontaux\n");
    js.append("    var chartContainerId = \"chartContainer_").append(id).append("\";\n");
    js.append("    var chartContainer = document.getElementById(chartContainerId);\n");
    js.append("    if (chartContainer && labels.length > 0) {\n");
    js.append("        var barHeight = ").append(this.barHeightPx).append("; // hauteur par barre en pixels\n");
    js.append("        var padding = ").append(this.chartPaddingPx).append("; // padding pour axes et l\u00E9gende\n");
    js.append("        var minHeight = 300; // hauteur minimale en pixels\n");
    js.append("        var numLabels = labels.length;\n");
    js.append("        var orientation = \"").append(this.orientation).append("\";\n");
    js.append("        // Appliquer la hauteur dynamique uniquement pour les graphiques horizontaux\n");
    js.append("        if (orientation === 'horizontal') {\n");
    js.append("            var dynamicHeight = Math.max(minHeight, (numLabels * barHeight) + padding);\n");
    js.append("            chartContainer.style.height = dynamicHeight + 'px';\n");
    js.append("        } else {\n");
    js.append("            // Pour graphiques verticaux, pas de hauteur sp\u00E9cifique (utilise le responsive)\n");
    js.append("            chartContainer.style.height = 'auto';\n");
    js.append("        }\n");
    js.append("    }\n");
    js.append("\n");
    js.append("    new Chart(ctx").append(id).append(", {\n");
    string effectiveChartType = chartType;
    if ("bar".Equals(chartType) && "horizontal".equalsIgnoreCase(this.orientation)) {
      effectiveChartType = "horizontalBar";
    }
    js.append("        type: \"").append(effectiveChartType).append("\",\n");
    js.append("        data: {\n");
    js.append("            labels: labels,\n");
    js.append("            datasets: [\n");
    string[] legendesLabels = getLegendes();
    for (int i = 0; i < sommeAffiche.Length; i++) {
      string dsLabel = (legendesLabels != null && i < legendesLabels.Length) ? legendesLabels[i] : sommeAffiche[i];
      string color = this.couleurs[i % this.couleurs.Length];
      string datasetType = getTypeDatasetAt(i);
      bool isLine = "line".Equals(datasetType);
      js.append("                {\n");
      js.append("                    label: \"").append(escapeJson(dsLabel)).append("\",\n");
      js.append("                    data: data").append(i).append(",\n");
      if (this.multiAxes || (this.typesDataset != null && this.typesDataset.Length > 0)) {
        js.append("                    type: \"").append(datasetType).append("\",\n");
      }
      if (this.multiAxes && sommeAffiche.Length > 1) {
        js.append("                    yAxisID: 'y-axis-").append(i).append("\",\n");
      }
      if (isLine) {
        js.append("                    backgroundColor: 'rgba(0,0,0,0)',\n");
        js.append("                    borderColor: \"").append(color).append("\",\n");
        js.append("                    borderWidth: 2,\n");
        js.append("                    pointRadius: 3,\n");
        js.append("                    pointBackgroundColor: \"").append(color).append("\",\n");
        js.append("                    fill: false,\n");
        js.append("                    tension: 0.3\n");
      } else {
        js.append("                    backgroundColor: \"").append(color).append("\",\n");
        js.append("                    borderColor: \"").append(color).append("\",\n");
        js.append("                    borderWidth: 1\n");
      }
      js.append("                }");
      if (i < sommeAffiche.Length - 1) js.append(",");
      js.append("\n");
    }
    js.append("            ]\n");
    js.append("        },\n");
    appendChartOptions(js, chartType, isStacked);
    js.append("    });\n");
    js.append("})();\n");
    js.append("</script>\n");
    return js.toString();
  }
  public virtual string getOrientation() {
    return this.orientation;
  }
  public virtual void setOrientation(string orientation) {
    this.orientation = orientation;
  }
  public virtual Dictionary<string, string[]> getDataChart() {
    return this.dataChart;
  }
  public virtual void setDataChart(Dictionary<string, string[]> dataChart) {
    this.dataChart = dataChart;
  }
  public virtual string[] getLegendes() {
    return this.legendes;
  }
  public virtual void setLegendes(string[] legendes) {
    this.legendes = legendes;
  }
  public virtual bool isAfficherLegende() {
    return this.afficherLegende;
  }
  public virtual void setAfficherLegende(bool afficherLegende) {
    this.afficherLegende = afficherLegende;
  }
  public virtual string getPositionLegende() {
    return this.positionLegende;
  }
  public virtual void setPositionLegende(string positionLegende) {
    this.positionLegende = positionLegende;
  }
  public virtual string[] getColAffiche() {
    return this.colAffiche;
  }
  public virtual void setColAffiche(string[] colAffiche) {
    this.colAffiche = colAffiche;
  }
  public virtual string[] getColCroisee() {
    return this.colCroisee;
  }
  public virtual void setColCroisee(string[] colCroisee) {
    this.colCroisee = colCroisee;
  }
  public virtual string getOrdre() {
    return this.ordre;
  }
  public virtual void setOrdre(string ordre) {
    this.ordre = ordre;
  }
  public virtual int getLimite() {
    return this.limite;
  }
  public virtual void setLimite(int limite) {
    this.limite = limite;
  }
  public virtual string[] getUnite() {
    return this.unite;
  }
  public virtual string getUniteAt(int index) {
    if (this.unite == null || index < 0 || this.unite.Length == 0) {
      return "";
    }
    if (index >= this.unite.Length) {
      index %= this.unite.Length;
    }
    if (this.unite[index] == null) {
      return "";
    }
    return this.unite[index];
  }
  public virtual void setUnite(string[] unite) {
    this.unite = unite;
  }
  public virtual void setUnite(string unite) {
    if (unite != null) {
      this.unite = new string[] { unite };
    } else {
      this.unite = null;
    }
  }
  public virtual void setAWhere(string where) {
    if (getPageRecherche() != null) {
      getPageRecherche().setAWhere(where);
    }
    if (getPageRechercheGroupe() != null) {
      getPageRechercheGroupe().setAWhere(where);
    }
  }
  public virtual string[] getTypesDataset() {
    return this.typesDataset;
  }
  public virtual void setTypesDataset(string[] typesDataset) {
    this.typesDataset = typesDataset;
  }
  public virtual string getTypeDatasetAt(int index) {
    if (this.typesDataset == null || index < 0 || index >= this.typesDataset.Length || this.typesDataset[index] == null) {
      return getType().getVal();
    }
    return this.typesDataset[index];
  }
  public virtual bool isMultiAxes() {
    return this.multiAxes;
  }
  public virtual void setMultiAxes(bool multiAxes) {
    this.multiAxes = multiAxes;
  }
  public virtual int getEtat() {
    return this.etat;
  }
  public virtual void setEtat(int etat) {
    this.etat = etat;
  }
    }
}

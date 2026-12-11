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
    public class Kanban
    {
  public static int KANBAN_DARK = 1;
  public static int KANBAN_LIGHT = 0;
  public static string KANBAN_DEFAULT_BG = "#e7f3fe";
  public static string BADGE_DEFAULT_BG = "#007bff";
  private string titre;
  private ClassMAPTable entite;
  private ClassMAPTable entete;
  private string colonneEntete;
  private string tablePrincipal;
  private string classe;
  private string aWhere;
  private string colonneGrouper;
  private string colonneGrouperLib;
  private bool showCount;
  private string colonneTitre;
  private string colonneDescription;
  private string colonneDescriptionLib;
  private string hauteurSection;
  private string largeurSection;
  private string linkClick;
  private string contentHtml;
  private string contentHtmlGraph;
  private Connection connection;
  private int theme;
  private bool showKanbanCardContent = true;
  private bool avtiveDifferentColor = true;
  private bool activeBtnDuplicate;
  private bool activeBtnRemove;
  private string duplicateClasse;
  private string colonnePk;
  private string bgKanbanCard;
  private string bgKanbanBadge;
  private object[] data;
  private bool showDateFilter;
  private string debut;
  private string fin;
  private static string[] KANBAN_COLORS = new string[] { "#27C475", "#3498DB", "#9B59B6", "#F39C12", "#1ABC9C", "#E67E22", "#E84393", "#2ECC71", "#34495E", "#16A085" };
  public Kanban(ClassMAPTable entite, string titre, string tablePrincipal, string aWhere, string colonneGrouper, string colonneGrouperLib, string colonneTitre, string colonneDescription, string colonneDescriptionLib, string hauteurSection, bool showCount) {
    setEntite(entite);
    setTitre(titre);
    setTablePrincipal(tablePrincipal);
    setaWhere(aWhere);
    setColonneGrouper(colonneGrouper);
    setColonneGrouperLib(colonneGrouperLib);
    setColonneTitre(colonneTitre);
    setColonneDescription(colonneDescription);
    setColonneDescriptionLib(colonneDescriptionLib);
    setHauteurSection(hauteurSection);
    setShowCount(showCount);
    setColonnePk(entite.getAttributIDName());
    this.classe = entite.GetType().getName();
  }
  private static FieldInfo getFieldRecursive(Type clazz, string fieldName) {
    while (clazz != null) {
      try {
        FieldInfo field = clazz.getDeclaredField(fieldName);
        field.setAccessible(true);
        return field;
      } catch (NoSuchFieldException e) {
        clazz = clazz.getSuperclass();
      }
    }
    return null;
  }
  private static Dictionary<string, int> extractGroupedItemCounts(List<object> items, string groupField) {
    Dictionary<string, int> groupCounts = new Dictionary<string, int>();
    foreach (object item in items) {
      FieldInfo groupF = getFieldRecursive(item.GetType(), groupField);
      if (groupF == null)
        continue;  groupF.setAccessible(true);
      string groupValue = JString.valueOf(groupF.get(item));
      groupCounts.put(groupValue, Integer.valueOf(((int)groupCounts.getOrDefault(groupValue, Integer.valueOf(0))) + 1));
    }
    return groupCounts;
  }
  private static Dictionary<string, List<object>> extractGroupedItems(List<object> items, Dictionary<string, List<object>> groupedItems, string groupField, string groupFieldLib) {
    foreach (object item in items) {
      FieldInfo groupF = getFieldRecursive(item.GetType(), groupField);
      FieldInfo groupFL = getFieldRecursive(item.GetType(), groupFieldLib);
      if (groupF == null)
        continue;  groupF.setAccessible(true);
      groupFL.setAccessible(true);
      string groupValue = JString.valueOf(groupF.get(item));
      string groupValueLib = JString.valueOf(groupFL.get(item));
      string realKey = groupValue + "__" + groupValueLib;
      ((List<object>)groupedItems.computeIfAbsent(realKey, k => new List<object>())).add(item);
    }
    return groupedItems;
  }
  private static string getMessageFiltre(string debut, string fin) {
    StringBuilder html = new StringBuilder("R\u00E9sultats filtr\u00E9s ");
    if (debut != null && !debut.isEmpty() && fin != null && !fin.isEmpty()) {
      html.append("entre le <strong>").append(debut).append("</strong> et le <strong>").append(fin).append("</strong>.");
    } else if (debut != null && !debut.isEmpty()) {
      html.append("\u00E0 partir du <strong>").append(debut).append("</strong>.");
    } else if (fin != null && !fin.isEmpty()) {
      html.append("jusqu'au <strong>").append(fin).append("</strong>.");
    }
    return html.toString();
  }
  public static string generateKanbanHTML(List<object> items, Dictionary<string, List<object>> groupedItemsGen, string tablePrincipal, string classePrincipal, string classe, string titre, string groupField, string groupFieldLib, string titleField, string descriptionField, string descriptionFieldLib, string linkClick, string colonnePk, string bgColor, string bgColorBadge, string hauteur, string largeur, bool showCount, bool showKanbanCardContent, bool showDateFilter, bool activeDifferentColor, bool activeBtnDuplicate, bool activeBtnRemove, string debut, string fin, Connection c) {
    if (items == null || items.isEmpty()) return "<div class='kanban-container'></div>";
    Dictionary<string, List<object>> groupedItems = extractGroupedItems(items, groupedItemsGen, groupField, groupFieldLib);
    StringBuilder html = new StringBuilder();
    html.append("<div class=\"kanban-wrapper\" onmouseover=\"showScrollButtons(this)\" onmouseout=\"hideScrollButtons(this)\">\n");
    titre = (titre != null && !titre.trim().isEmpty()) ? titre : "Tableau Kanban";
    html.append("  <div class=\"kanban-big-title-card\">\n");
    html.append("    <div class=\"kanban-title-card\">\n");
    html.append("      <h1 class=\"kanban-big-title\">")
      .append(titre)
      .append("</h1>\n");
    if (showDateFilter) {
      html.append("      <form method=\"get\" id=\"date-filter-form\" class=\"date-filter-form d-flex\" style=\"gap: 5px;\">\n");
      html.append("        <input type=\"date\" id=\"dateDebut\" name=\"dateDebut\" class=\"form-control form-control-sm\" value=\"")
        .append((debut != null) ? debut : "").append("\" />\n");
      html.append("        <input type=\"date\" id=\"dateFin\" name=\"dateFin\" class=\"form-control form-control-sm\" value=\"")
        .append((fin != null) ? fin : "").append("\" />\n");
      html.append("        <button type=\"submit\" class=\"btn btn-sm btn-primary\">Filtrer</button>\n");
      html.append("      </form>\n");
    }
    html.append("    </div>\n");
    if ((debut != null && !debut.isEmpty()) || (fin != null && !fin.isEmpty())) {
      html.append("    <div style=\"margin-top:10px;\">\n");
      html.append("      <div class=\"alert alert-secondary mb-0\" style=\"background-color: #c7c8c9; font-size: 0.9rem;\">\n");
      html.append("        <p style=\"font-size:large;\">\n");
      html.append(getMessageFiltre(debut, fin));
      html.append("        </p>\n");
      html.append("      </div>\n");
      html.append("    </div>\n");
    }
    html.append("  </div>\n");
    html.append("<button class=\"scroll-btn left\" onclick=\"scrollKanban(this, -1)\">&#9664;</button>\n");
    html.append("<button class=\"scroll-btn right\" onclick=\"scrollKanban(this, 1)\">&#9654;</button>\n");
    html.append("<div id=\"kanban-container\" class=\"kanban-container\" data-mapping=\"").append(classePrincipal).append("\" data-colonne=\"").append(groupField).append("\" data-classe=\"").append(classe).append("\" data-table=\"").append(tablePrincipal).append("\">\n");
    int colorIndex = 0;
    foreach (KeyValuePair<string, List<object>> group in groupedItems.entrySet()) {
      string bgColorTitle, realKey = group.getKey();
      string idGroupe = realKey.split("__")[0];
      string groupeLib = realKey.split("__")[1];
      string sectionId = "kanban_" + ((string)group.getKey()).replaceAll("[^a-zA-Z0-9]", "_");
      string data = idGroupe;
      string largeurCss = "";
      if (largeur != null && !largeur.trim().isEmpty()) {
        largeurCss = "style=\"width:" + largeur + " !important;\"";
      }
      html.append("<div class=\"kanban-section\" " + largeurCss + " data-id=\"").append(data).append("\" id=\"").append(sectionId).append("\">\n");
      html.append("<div style=\"display: flex; align-items: center; justify-content: space-between; margin-bottom: 10px;\">\n");
      if (activeDifferentColor) {
        bgColorTitle = KANBAN_COLORS[colorIndex % KANBAN_COLORS.Length];
        colorIndex++;
      } else {
        bgColorTitle = "#27C475";
      }
      html.append("  <div class=\"cardTitle\" style=\"background:linear-gradient(0deg, rgba(255,255,255,0.30), rgba(255,255,255,0.30)), ")
        .append(bgColorTitle)
        .append("; display: flex; align-items: center; justify-content: space-between; padding: 10px; border-radius: 10px;\">\n");
      html.append("    <h2 class=\"title\">").append(groupeLib).append("</h2>\n");
      html.append("  </div>\n");
      html.append("  <button class=\"toggle-section-btn\" onclick=\"toggleSection('")
        .append(sectionId)
        .append("')\">&#9660;</button>\n");
      html.append("  <div style=\"display: flex; align-items: center; gap: 8px; margin-left: 12px;\">\n");
      if (showCount) {
        string badgeStyle = "background-color:" + bgColorBadge + ";";
        html.append("    <span id=\"count_").append(idGroupe).append("\" style=\"").append(badgeStyle).append(" padding: 6px 12px; border-radius: 999px; font-size: 13px; font-weight: bold; color: white;\">")
          .append((JCollections.raw(group.getValue())).size())
          .append("</span>\n");
      }
      html.append("    <div class=\"menu-wrapper\" style=\"position: relative;\">\n");
      html.append("      <button onclick=\"toggleMenu(this)\" style=\"background: none; border: none; font-size: 18px; cursor: pointer;\">&#8942;</button>\n");
      html.append("      <div class=\"export-menu\" style=\"position: absolute; top: 24px; right: 0; background: white; border: 1px solid #ddd; border-radius: 4px; box-shadow: 0 2px 6px rgba(0,0,0,0.1); display: none; z-index: 100; min-width: 120px;\">\n");
      html.append("        <div onclick=\"exportSectionToPDF('" + sectionId + "')\" style=\"padding: 8px 12px; cursor: pointer; font-size: 14px; color: #333;\">Exporter</div>\n");
      html.append("      </div>\n");
      html.append("    </div>\n");
      html.append("  </div>\n");
      html.append("</div>\n");
      html.append("<hr style=\"border-top: 4px solid #eee !important;\">\n");
      html.append("<div class=\"kanban-data-container\"");
      if (hauteur != null && !hauteur.trim().isEmpty()) {
        html.append(" style=\"height:").append(hauteur).append("; overflow-y:auto;\"");
      }
      html.append(">\n");
      foreach (object task in group.getValue()) {
        FieldInfo titleF = getFieldRecursive(task.GetType(), titleField);
        FieldInfo descF = getFieldRecursive(task.GetType(), descriptionField);
        titleF.setAccessible(true);
        descF.setAccessible(true);
        string title = JString.valueOf(titleF.get(task));
        string desc = JString.valueOf(descF.get(task));
        FieldInfo pkF = getFieldRecursive(task.GetType(), colonnePk);
        pkF.setAccessible(true);
        object pkValue = pkF.get(task);
        string descriptionValue = (descriptionFieldLib != null && !descriptionFieldLib.trim().isEmpty()) ? descriptionFieldLib : descriptionField;
        if (linkClick != null && !linkClick.trim().isEmpty() && pkValue != null) {
          string fullLink = linkClick.contains("?") ? (linkClick + "&" + colonnePk + "=" + pkValue) : (linkClick + "?" + colonnePk + "=" + pkValue);
          title = "<a href=\"#\" onclick=\"window.open('" + fullLink + "', '_blank').focus(); return false;\">" + title + "</a>";
        }
        string kanbanCardStyle = "style=\"background-color:" + bgColor + " !important;\"";
        html.append("<div class=\"kanban-card\" ")
          .append(kanbanCardStyle)
          .append(" data-group=\"").append(group.getKey()).append("\" ")
          .append(" data-id=\"").append(pkValue).append("\">\n");
        html.append("  <div style=\"display:flex; align-items:center; position:relative;\">\n");
        html.append("    <h3 class=\"kanban-card-title\" style=\"margin:0; flex-grow:1;\">")
          .append(title)
          .append("</h3>\n");
        html.append("    <div style=\"display:flex; gap:5px;\">\n");
        if (activeBtnDuplicate) {
          html.append("      <button class=\"duplicate-btn\" onclick=\"dupliquerCard('")
            .append(pkValue)
            .append("')\">+</button>\n");
        }
        if (activeBtnRemove) {
          html.append("      <button class=\"remove-btn\" onclick=\"removeCard('")
            .append(pkValue)
            .append("')\">-</button>\n");
        }
        html.append("    </div>\n");
        html.append("  </div>\n");
        if (showKanbanCardContent) {
          html.append("<div class=\"kanban-card-content\">\n");
          html.append("<div class=\"kanban-card-data\">\n");
          if (task is IKanban) {
            string customContent = ((IKanban)task).getKanbanCardDataContent(c);
            if (customContent != null && !customContent.trim().isEmpty()) {
              html.append(customContent).append("\n");
            } else {
              html.append("<h4>").append(descriptionValue).append("</h4>\n");
              html.append("<p>").append(desc).append("</p>\n");
            }
          } else {
            html.append("<h4>").append(descriptionValue).append("</h4>\n");
            html.append("<p>").append(desc).append("</p>\n");
          }
          html.append("</div></div>\n");
        }
        html.append("</div>\n");
      }
      html.append("</div>\n");
      html.append("</div>\n");
    }
    html.append("</div>\n");
    html.append("</div>\n");
    return html.toString();
  }
  public virtual void setClasse(string classe) {
    this.classe = classe;
  }
  public virtual string getContentHtml() {
    if (this.contentHtml == null) {
      makeContentHtml();
    }
    return this.contentHtml;
  }
  private void makeContentHtml() {
    Connection c = this.connection;
    bool open = false;
    if (c == null) {
      c = (new UtilDB()).GetConn();
      c.setAutoCommit(false);
      open = true;
    }
    Dictionary<string, List<object>> groupedItems = new Dictionary<string, List<object>>();
    if (this.entete != null) {
      object[] dataEntete = CGenUtil.rechercher(this.entete, null, null, c, "");
      foreach (object data in dataEntete) {
        string key = CGenUtil.getValeurFieldByMethod((ClassMAPTable)data, this.entete.getAttributIDName()) + "__" + CGenUtil.getValeurFieldByMethod((ClassMAPTable)data, getColonneEntete());
        groupedItems.put(key, new List<object>());
      }
    }
    string condition = (this.aWhere != null) ? this.aWhere : "";
    if (condition.isEmpty() && (getDebut() != null || getFin() != null) &&
      this.entite is IKanban) {
      condition = ((IKanban)this.entite).getConditionDateFilter(getDebut(), getFin());
    }
    try {
      if (this.data == null) {
        this.data = CGenUtil.rechercher(this.entite, null, null, c, condition);
      }
      string html = generateKanbanHTML(JArrays.asList(this.data), groupedItems, getTablePrincipal(), getDuplicateClasse(), getClasse(), getTitre(), getColonneGrouper(), getColonneGrouperLib(), getColonneTitre(), getColonneDescription(), getColonneDescriptionLib(), getLinkClick(), getColonnePk(), getBgKanbanCard(), getBgKanbanBadge(), getHauteurSection(), getLargeurSection(), isShowCount(), isShowKanbanCardContent(), isShowDateFilter(), isAvtiveDifferentColor(), isActiveBtnDuplicate(), isActiveBtnRemove(), getDebut(), getFin(), getConnection());
      setContentHtml(html);
    } catch (Exception ex) {
      if (open) {
        try {
          c.rollback();
        } catch (Exception rollbackEx) {
          rollbackEx.printStackTrace();
        }
      }
      throw ex;
    } finally {
      if (open) {
        try {
          c.close();
        } catch (Exception e) {
          e.printStackTrace();
        }
      }
    }
  }
  public virtual string getDuplicateClasse() {
    return this.duplicateClasse;
  }
  public virtual void setDuplicateClasse(string duplicateClasse) {
    this.duplicateClasse = duplicateClasse;
  }
  public virtual ClassMAPTable getEntite() {
    return this.entite;
  }
  public virtual void setEntite(ClassMAPTable entite) {
    this.entite = entite;
  }
  public virtual string getaWhere() {
    return this.aWhere;
  }
  public virtual void setaWhere(string aWhere) {
    this.aWhere = aWhere;
  }
  public virtual string getColonneGrouper() {
    return this.colonneGrouper;
  }
  public virtual void setColonneGrouper(string colonneGrouper) {
    this.colonneGrouper = colonneGrouper;
  }
  public virtual string getClasse() {
    return this.classe;
  }
  public virtual string getColonneGrouperLib() {
    return this.colonneGrouperLib;
  }
  public virtual void setColonneGrouperLib(string colonneGrouperLib) {
    this.colonneGrouperLib = colonneGrouperLib;
  }
  public virtual string getTablePrincipal() {
    return this.tablePrincipal;
  }
  public virtual void setTablePrincipal(string tablePrincipal) {
    this.tablePrincipal = tablePrincipal;
  }
  public virtual bool isAvtiveDifferentColor() {
    return this.avtiveDifferentColor;
  }
  public virtual void setAvtiveDifferentColor(bool avtiveDifferentColor) {
    this.avtiveDifferentColor = avtiveDifferentColor;
  }
  public virtual bool isShowCount() {
    return this.showCount;
  }
  public virtual void setShowCount(bool showCount) {
    this.showCount = showCount;
  }
  public virtual string getColonneTitre() {
    return this.colonneTitre;
  }
  public virtual void setColonneTitre(string colonneTitre) {
    this.colonneTitre = colonneTitre;
  }
  public virtual string getColonneDescription() {
    return this.colonneDescription;
  }
  public virtual void setColonneDescription(string colonneDescription) {
    this.colonneDescription = colonneDescription;
  }
  public virtual string getColonneDescriptionLib() {
    return this.colonneDescriptionLib;
  }
  public virtual void setColonneDescriptionLib(string colonneDescriptionLib) {
    this.colonneDescriptionLib = colonneDescriptionLib;
  }
  public virtual string getHauteurSection() {
    return this.hauteurSection;
  }
  public virtual void setHauteurSection(string hauteurSection) {
    this.hauteurSection = hauteurSection;
  }
  private void setContentHtml(string contentHtml) {
    this.contentHtml = contentHtml;
  }
  public virtual Connection getConnection() {
    return this.connection;
  }
  public virtual void setConnection(Connection connection) {
    this.connection = connection;
  }
  public virtual int getTheme() {
    return this.theme;
  }
  public virtual void setTheme(int theme) {
    if (theme != 0 && theme != 1) {
      throw new Exception("Valeur theme non valide (choisi 1 si dark ou 0 si light)");
    }
    this.theme = theme;
  }
  public virtual bool isShowKanbanCardContent() {
    return this.showKanbanCardContent;
  }
  public virtual void setShowKanbanCardContent(bool showKanbanCardContent) {
    this.showKanbanCardContent = showKanbanCardContent;
  }
  public virtual string getLinkClick() {
    return this.linkClick;
  }
  public virtual void setLinkClick(string linkClick) {
    this.linkClick = linkClick;
  }
  public virtual string getColonnePk() {
    return this.colonnePk;
  }
  public virtual void setColonnePk(string colonnePk) {
    this.colonnePk = colonnePk;
  }
  public virtual string getBgKanbanCard() {
    if (this.bgKanbanCard == null || this.bgKanbanCard.trim().isEmpty()) {
      setBgKanbanCard("#e7f3fe");
    }
    return this.bgKanbanCard;
  }
  public virtual void setBgKanbanCard(string bgKanbanCard) {
    this.bgKanbanCard = bgKanbanCard;
  }
  public virtual string getBgKanbanBadge() {
    if (this.bgKanbanBadge == null || this.bgKanbanBadge.trim().isEmpty()) {
      setBgKanbanBadge("#007bff");
    }
    return this.bgKanbanBadge;
  }
  public virtual void setBgKanbanBadge(string bgKanbanBadge) {
    this.bgKanbanBadge = bgKanbanBadge;
  }
  public virtual string getTitre() {
    return this.titre;
  }
  public virtual void setTitre(string titre) {
    this.titre = titre;
  }
  public virtual string getContentHtmlGraph() {
    if (this.contentHtmlGraph == null) {
      makeContentHtmlGraph();
    }
    return this.contentHtmlGraph;
  }
  private void setContentHtmlGraph(string contentHtmlGraph) {
    this.contentHtmlGraph = contentHtmlGraph;
  }
  private void makeContentHtmlGraph() {
    Connection c = this.connection;
    bool open = false;
    if (c == null) {
      c = (new UtilDB()).GetConn();
      c.setAutoCommit(false);
      open = true;
    }
    string condition = (this.aWhere != null) ? this.aWhere : "";
    try {
      if (this.data == null) {
        this.data = CGenUtil.rechercher(this.entite, null, null, c, condition);
      }
      string html = generateGraphHTML(JArrays.asList(this.data), getTitre(), getColonneGrouper());
      setContentHtmlGraph(html);
    } catch (Exception ex) {
      if (open) {
        try {
          c.rollback();
        } catch (Exception rollbackEx) {
          rollbackEx.printStackTrace();
        }
      }
      throw ex;
    } finally {
      if (open) {
        try {
          c.close();
        } catch (Exception e) {
          e.printStackTrace();
        }
      }
    }
  }
  public virtual string generateGraphHTML(List<object> items, string titre, string colonneGrouper) {
    Dictionary<string, int> groupedItems = extractGroupedItemCounts(items, colonneGrouper);
    Gson gson = new Gson();
    string json = gson.toJson(groupedItems);
    return "<div id=\"chart\"></div>\n<script>\n    const kanbanData = " + json + ";\n\n    const categories = Object.keys(kanbanData);\n    const values = Object.values(kanbanData);\n\n    const options = {\n        chart: {\n            type: 'bar',\n            height: 350,\n            width: '100%',\n        },\n        series: [{\n            name: 'Nombre',\n            data: values\n        }],\n        xaxis: {\n            categories: categories\n        },\n        title: {\n            text: '" + titre + "',\n            align: 'center'\n        },\n        responsive: [{\n            breakpoint: 700,\n            options: {\n                chart: {\n                    height: 300\n                }\n            }\n        }]\n    };\n\n    const chart = new ApexCharts(document.querySelector(\"#chart\"), options);\n    chart.render();\n</script>\n";
  }
  public virtual string getDebut() {
    return this.debut;
  }
  public virtual void setDebut(string debut) {
    this.debut = debut;
  }
  public virtual string getFin() {
    return this.fin;
  }
  public virtual void setFin(string fin) {
    this.fin = fin;
  }
  public virtual bool isShowDateFilter() {
    return this.showDateFilter;
  }
  public virtual void setShowDateFilter(bool showDateFilter) {
    this.showDateFilter = showDateFilter;
  }
  public virtual ClassMAPTable getEntete() {
    return this.entete;
  }
  public virtual void setEntete(ClassMAPTable entete) {
    this.entete = entete;
  }
  public virtual string getColonneEntete() {
    return this.colonneEntete;
  }
  public virtual void setColonneEntete(string colonneEntete) {
    this.colonneEntete = colonneEntete;
  }
  public virtual bool isActiveBtnDuplicate() {
    return this.activeBtnDuplicate;
  }
  public virtual void setActiveBtnDuplicate(bool activeBtnDuplicate) {
    this.activeBtnDuplicate = activeBtnDuplicate;
  }
  public virtual string getLargeurSection() {
    return this.largeurSection;
  }
  public virtual void setLargeurSection(string largeurSection) {
    this.largeurSection = largeurSection;
  }
  public virtual bool isActiveBtnRemove() {
    return this.activeBtnRemove;
  }
  public virtual void setActiveBtnRemove(bool activeBtnRemove) {
    this.activeBtnRemove = activeBtnRemove;
  }
    }
}

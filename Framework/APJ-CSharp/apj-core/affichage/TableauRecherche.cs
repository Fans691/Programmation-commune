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
using ConstanteEtat = constante.ConstanteEtat;

namespace affichage
{
    public class TableauRecherche
    {
  private string[] libeEntete;
  private ClassMAPTable[] data;
  private string cssEntete = "head";
  private string cssTableau = "table table-striped table-hover";
  private string html;
  private string titre = "LISTE"; private string htmlRecap;
  private int[] propEntet;
  private string tailleTableau = "100%";
  private string[] libelleAffiche;
  private string[][] dataDirecte;
  private string[] lien;
  private string[] colonneLien;
  private string modelePage;
  private string[] attLien = null;
  private string[] valeurLien;
  private string expxml = "";
  private string expcsv;
  private string exppdf;
  private double[][] pourc;
  private string[] pourcentage;
  private string critereLienString = "";
  private bool afficheBouttondevalider = false;
  private string ids;
  private string[] apresLienTab = null;
  FieldInfo[] listeField = null;
  private string[] urlLien;
  private string[] urlLienAffiche;
  private string nameBoutton = "Valider";
  private string nameActe = "attacher";
  private string nameBoutton2 = "";
  private string nameActe2 = "";
  private Dictionary<object, object> libelleEnteteAAffiche = new Dictionary<object, object>();
  private bool libelleEnteteAAfficheAnnotationFait = false;
  private ClassMAPTable[] dataM1;
  private List<string> colGroupe = null;
  private string colMoisMoins1;
  private string nomTable = "";
  private string objectClass = "";
  private string buteApres = "";
  private string pageModif = "";
  private string sessionLien = "";
  private bool groupe = false;
  private string lienFormulaire = "";
  private string[] colonneCacher = null;
  private string[] colonneModal = null;
  string lienFille = null;
  bool _isModalOnClick = false;
  private bool apjSplitEnabled = false;
  private UserEJB userEJB;
  string tailleImage = "50";
  bool valdierMultiple = true;
  private string[] boutons;
  private string[] boutonsActe;
  private string[] boutonsClass;
  public virtual string[] getBoutons() {
    return this.boutons;
  }
  public virtual void setBoutons(string[] boutons) {
    this.boutons = boutons;
  }
  public virtual string[] getBoutonsActe() {
    return this.boutonsActe;
  }
  public virtual void setBoutonsActe(string[] boutonsActe) {
    this.boutonsActe = boutonsActe;
  }
  public virtual string[] getBoutonsClass() {
    return this.boutonsClass;
  }
  public virtual void setBoutonsClass(string[] boutonsClass) {
    this.boutonsClass = boutonsClass;
  }
  public virtual bool isValdierMultiple() {
    return this.valdierMultiple;
  }
  public virtual void setValdierMultiple(bool valdierMultiple) {
    this.valdierMultiple = valdierMultiple;
  }
  public virtual string getTailleImage() {
    return this.tailleImage;
  }
  public virtual void setTailleImage(string tailleImage) {
    this.tailleImage = tailleImage;
  }
  public virtual UserEJB getUserEJB() {
    return this.userEJB;
  }
  public virtual void setUserEJB(UserEJB userEJB) {
    this.userEJB = userEJB;
  }
  public virtual bool isModalOnClick() {
    return this._isModalOnClick;
  }
  public virtual string getLienFille() {
    return this.lienFille;
  }
  public virtual void setLienFille(string lienFille) {
    this.lienFille = lienFille;
  }
  public virtual void setModalOnClick(bool modalOnClick) {
    this._isModalOnClick = modalOnClick;
  }
  public virtual void setModalOnClick(bool modalOnClick, string[] colonneModal) {
    this._isModalOnClick = modalOnClick;
    this.colonneModal = colonneModal;
  }
  public virtual bool isApjSplitEnabled() {
    return this.apjSplitEnabled;
  }
  public virtual void setApjSplitEnabled(bool apjSplitEnabled) {
    this.apjSplitEnabled = apjSplitEnabled;
  }
  private string appendApjSplitActivation(string tableHtml) {
    if (tableHtml == null || !this.apjSplitEnabled) {
      return tableHtml;
    }
    return tableHtml + ApjSplitView.getActivationScript();
  }
  public virtual string[] getColonneModal() {
    return this.colonneModal;
  }
  public virtual void setColonneModal(string[] colonneModal) {
    this.colonneModal = colonneModal;
  }
  private Dictionary<string, string> libelle_champ = new Dictionary<string, string>();
  public virtual Dictionary<string, string> getLienClicDroite() {
    return this.lienClicDroite;
  }
  public virtual void setLienClicDroite(Dictionary<string, string> lienClicDroite) {
    this.lienClicDroite = lienClicDroite;
  }
  private bool isActionAllowed(ClassMAPTable obj, string key, string value) {
    if (obj == null) return true;
    int etat = -1;
    if (obj is ClassEtat) {
      etat = ((ClassEtat)obj).getEtat();
    } else {
      try {
        MethodInfo m = obj.GetType().getMethod("getEtat", new Type[0]);
        object res = m.invoke(obj, new object[0]);
        if (JNumbers.isNumber(res)) {
          etat = JNumbers.intValue(res);
        }
      } catch (NoSuchMethodException noSuchMethodException) {
      } catch (Exception ex) {
        Console.Error.WriteLine("[TableauRecherche] Erreur lors de la r\u00E9cup\u00E9ration de l'\u00E9tat via r\u00E9flexion sur " + obj.GetType().getName() + " : " + ex.getMessage());
        ex.printStackTrace();
      }
    }
    if (etat >= ConstanteEtat.getEtatValider()) {
      string k = (key != null) ? key.toLowerCase() : "";
      string v = (value != null) ? value.toLowerCase() : "";
      if (k.contains("modifier") || k.contains("modif") || v.contains("-modif.jsp")) {
        return false;
      }
    }
    return true;
  }
  public virtual string getColonneLienId(string cle) {
    string[] valSplit = cle.split("-");
    if (valSplit.Length == 1) return "id";
    return valSplit[1];
  }
  public virtual string getCleLien(string cle) {
    string[] valSplit = cle.split("-");
    return valSplit[0];
  }
  Dictionary<string, string> lienClicDroite = new Dictionary<string, string>();
  ValeurEtiquette[][] valeurEtiquette;
  string pagination;
  string nbObject;
  bool isTab = false;
  bool isRecap = false;
  private bool dataTableApjEnabled = true;
  private Formulaire formu;
  public virtual bool isDataTableApjEnabled() {
    return this.dataTableApjEnabled;
  }
  public virtual void setDataTableApjEnabled(bool dataTableApjEnabled) {
    this.dataTableApjEnabled = dataTableApjEnabled;
  }
  public virtual bool getIsRecap() {
    return this.isRecap;
  }
  public virtual void setIsRecap(bool isRecap) {
    this.isRecap = isRecap;
  }
  public virtual bool getIsTab() {
    return this.isTab;
  }
  public virtual void setIsTab(bool isTab) {
    this.isTab = isTab;
  }
  public virtual string getPagination() {
    return (this.pagination == null) ? "" : this.pagination;
  }
  public virtual void setPagination(string pagination) {
    this.pagination = pagination;
  }
  public virtual string getNbObject() {
    return (this.nbObject == null) ? "" : this.nbObject;
  }
  public virtual void setNbObject(string nbObject) {
    this.nbObject = nbObject;
  }
  public virtual string getSessionLien() {
    return this.sessionLien;
  }
  public virtual void setSessionLien(string sessionLien) {
    this.sessionLien = sessionLien;
  }
  public virtual string getNomTable() {
    return this.nomTable;
  }
  public virtual void setNomTable(string nomTable) {
    this.nomTable = nomTable;
  }
  public virtual string getObjectClass() {
    return this.objectClass;
  }
  public virtual void setObjectClass(string objectClass) {
    this.objectClass = objectClass;
  }
  public virtual string getButeApres() {
    return this.buteApres;
  }
  public virtual void setButeApres(string buteApres) {
    this.buteApres = buteApres;
  }
  public virtual string getPageModif() {
    return this.pageModif;
  }
  public virtual void setPageModif(string pageModif) {
    this.pageModif = pageModif;
  }
  public virtual Formulaire getFormu() {
    return this.formu;
  }
  public virtual void setFormu(Formulaire formu) {
    this.formu = formu;
  }
  public virtual void construire_libelle(string[] champ, string[] libelle) {
    for (int i = 0; i < champ.Length; i++) {
      this.libelle_champ.put(champ[i], libelle[i]);
    }
  }
  public virtual Dictionary<string, string> getLibelle_champ() {
    return this.libelle_champ;
  }
  public virtual void setLibelle_champ(Dictionary<string, string> libelle_champ) {
    this.libelle_champ = libelle_champ;
  }
  public virtual string[] getColonneCacher() {
    return this.colonneCacher;
  }
  public virtual void setColonneCacher(string[] colonneCacher) {
    this.colonneCacher = colonneCacher;
  }
  public virtual bool isColumnToHide(string colName) {
    if (getColonneCacher() != null && (getColonneCacher()).Length > 0)
    {
      for (int i = 0; i < (getColonneCacher()).Length; i++) {
        string col = "Somme de " + getColonneCacher()[i];
        if (getColonneCacher()[i].compareToIgnoreCase(colName) == 0 || col.compareToIgnoreCase(colName) == 0) {
          return true;
        }
      }
    }
    return false;
  }
  public virtual string getLienFormulaire() {
    return this.lienFormulaire;
  }
  public virtual void setLienFormulaire(string lienFormulaire) {
    this.lienFormulaire = lienFormulaire;
  }
  public virtual bool isGroupe() {
    return this.groupe;
  }
  public virtual void setGroupe(bool groupe) {
    this.groupe = groupe;
  }
  public virtual List<string> getColGroupe() {
    return this.colGroupe;
  }
  public virtual void setColGroupe(List<string> colGroupe) {
    this.colGroupe = colGroupe;
  }
  public virtual string getColMoisMoins1() {
    return this.colMoisMoins1;
  }
  public virtual void setColMoisMoins1(string colMoisMoins1) {
    this.colMoisMoins1 = colMoisMoins1;
  }
  public virtual ClassMAPTable[] getDataM1() {
    return this.dataM1;
  }
  public virtual void setDataM1(ClassMAPTable[] dataM1) {
    this.dataM1 = dataM1;
  }
  public virtual string getNameBoutton2() {
    return this.nameBoutton2;
  }
  public virtual void setNameBoutton2(string nameBoutton2) {
    this.nameBoutton2 = nameBoutton2;
  }
  public virtual string getNameActe2() {
    return this.nameActe2;
  }
  public virtual void setNameActe2(string nameActe2) {
    this.nameActe2 = nameActe2;
  }
  public virtual void setNameBoutton(string nameBoutton) {
    this.nameBoutton = nameBoutton;
  }
  public virtual void setNameActe(string nameActe) {
    this.nameActe = nameActe;
  }
  public virtual string[] getUrlLienAffiche() {
    return this.urlLienAffiche;
  }
  public virtual void setUrlLienAffiche(string[] urlLienAffiche) {
    this.urlLienAffiche = urlLienAffiche;
  }
  public virtual FieldInfo[] getListeField() {
    return this.listeField;
  }
  public virtual void setListeField(FieldInfo[] listeField) {
    this.listeField = listeField;
  }
  public virtual string[] getApresLienTab() {
    return this.apresLienTab;
  }
  public virtual void setApresLienTab(string[] apresLienTab) {
    this.apresLienTab = apresLienTab;
  }
  public virtual bool isAfficheBouttondevalider() {
    return this.afficheBouttondevalider;
  }
  public virtual void setAfficheBouttondevalider(bool afficheBouttondevalider) {
    this.afficheBouttondevalider = afficheBouttondevalider;
  }
  public virtual string getHtmlRecap() {
    if (this.htmlRecap == null || this.htmlRecap.compareToIgnoreCase("") == 0) {
      makeHtmlRecap();
    }
    return this.htmlRecap;
  }
  public virtual void setHtmlRecap(string htmlRecap) {
    this.htmlRecap = htmlRecap;
  }
  public virtual string getCritereLienString() {
    return this.critereLienString;
  }
  public virtual void setCritereLienString(string critereLienString) {
    this.critereLienString = critereLienString;
  }
  public TableauRecherche(ClassMAPTable[] donne, string[] lib, int[] prop) {
    setData(donne);
    setLibeEntete(lib);
    setPropEntet(prop);
    transformerDataString();
  }
  public TableauRecherche(ClassMAPTable[] donne, string[] libEnte) {
    setData(donne);
    setLibeEntete(libEnte);
    transformerDataString();
  }
  public TableauRecherche(string[][] donne, string[] libEnte) {
    setLibeEntete(libEnte);
    setDataDirecte(donne);
  }
  public TableauRecherche(ClassMAPTable[] donne, string[] libEnte, string critereLienTab, FieldInfo[] listFields) {
    setData(donne);
    setListeField(listFields);
    setCritereLienString(critereLienTab);
    setLibeEntete(libEnte);
    transformerDataString();
  }
  public TableauRecherche(ClassMAPTable[] donne, string[] libEnte, string critereLienTab) {
    setData(donne);
    setCritereLienString(critereLienTab);
    setLibeEntete(libEnte);
    transformerDataString();
  }
  public TableauRecherche(ClassMAPTable[] donne, string[] libEnte, string critereLienTab, string ids) {
    setData(donne);
    setCritereLienString(critereLienTab);
    setLibeEntete(libEnte);
    setIds(ids);
    transformerDataString();
  }
  public TableauRecherche(ClassMAPTable[] donne, string[] libEnte, string[] pourcentage, double[][] pourc, string critereLienTab) {
    setData(donne);
    setPourc(pourc);
    setLibeEntete(libEnte);
    setCritereLienString(critereLienTab);
    transformerDataString();
  }
  public TableauRecherche(ClassMAPTable[] donne, string[] libEnte, string[] pourcentage, double[][] pourc, string critereLienTab, FieldInfo[] listFields) {
    setData(donne);
    setPourc(pourc);
    setListeField(listFields);
    setLibeEntete(libEnte);
    setCritereLienString(critereLienTab);
    transformerDataString();
  }
  public virtual string getHtmlTemplate() {
    if (this.html == null || this.html.compareToIgnoreCase("") == 0) {
      makeHtmlTemplate();
    }
    return appendApjSplitActivation(this.html);
  }
  public virtual string getHtmlDataTableApj() {
    return "<p class=\"apj-table-column-filter-empty\" data-apj-filter-empty hidden>Aucune ligne ne correspond \u00E0 tous les filtres actifs.</p>";
  }
  public virtual string getJsDataTableApj() {
    StringBuilder js = new StringBuilder();
    js.append("<script>\n");
    js.append("(function (window, document) {\n");
    js.append("      \"use strict\";\n");
    js.append("\n");
    js.append("      // Le module et ses styles ne sont install\u00E9s qu'une fois, m\u00EAme avec plusieurs tableaux.\n");
    js.append("      if (window.ApjDataTableFilter) {\n");
    js.append("        window.ApjDataTableFilter.initAll(document);\n");
    js.append("        return;\n");
    js.append("      }\n");
    js.append("\n");
    js.append("      const STYLE_ID = \"apj-data-table-filter-styles\";\n");
    js.append("      if (!document.getElementById(STYLE_ID)) {\n");
    js.append("        const style = document.createElement(\"style\");\n");
    js.append("        style.id = STYLE_ID;\n");
    js.append("        style.textContent =\n");
    js.append("          \"[data-apj-filter-root] { isolation: isolate; }\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter,\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter * { box-sizing: border-box; }\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter { display: block; width: 100%; min-width: 0; }\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter-summary {\\n\" +\n");
    js.append("          \"  display: flex; min-width: 0; min-height: 30px; align-items: center; gap: 6px;\\n\" +\n");
    js.append("          \"}\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter-label {\\n\" +\n");
    js.append("          \"  display: block; min-width: 0; flex: 1; overflow: hidden; text-overflow: ellipsis; white-space: nowrap;align-items:center\\n\" +\n");
    js.append("          \"}\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter-label > a {\\n\" +\n");
    js.append("          \"  min-width: 0; overflow: hidden; text-overflow: ellipsis; color: var(--Text-primary);display:flex;\\n\" +\n");
    js.append("          \"}\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter-toggle {\\n\" +\n");
    js.append("          \"  position: relative; display: inline-grid; width: 28px; height: 28px; flex: 0 0 auto;\\n\" +\n");
    js.append("          \"  place-items: center; padding: 0; border: 0; border-radius: 7px; background: transparent;\\n\" +\n");
    js.append("          \"  color: var(--Text-secondary, #94a3b8); cursor: pointer;\\n\" +\n");
    js.append("          \"}\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter-toggle:hover,\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter-toggle:focus-visible {\\n\" +\n");
    js.append("          \"  background: var(--Background-tertiaire, #eef2f7); color: var(--Text-primary, #1e293b); outline: 0;\\n\" +\n");
    js.append("          \"}\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter.is-active .apj-table-column-filter-toggle {\\n\" +\n");
    js.append("          \"  background: var(--Primaire-blue-main-color, white); color: var(--White, black);\\n\" +\n");
    js.append("          \"  box-shadow: inset 0 0 0 1px rgba(79, 70, 229, .2);\\n\" +\n");
    js.append("          \"}\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter.is-active .apj-table-column-filter-toggle::after {\\n\" +\n");
    js.append("          \"  position: absolute; top: 4px; right: 4px; width: 5px; height: 5px;\\n\" +\n");
    js.append("          \"  border: 1px solid #fff; border-radius: 50%; background: var(--White, blue); content: \\\"\\\";\\n\" +\n");
    js.append("          \"}\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter-toggle .icon {\\n\" +\n");
    js.append("          \"  width: 15px; height: 15px; flex: 0 0 auto; fill: none; stroke: currentColor;\\n\" +\n");
    js.append("          \"  stroke-linecap: round; stroke-linejoin: round; stroke-width: 1.8;\\n\" +\n");
    js.append("          \"}\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter-editor {\\n\" +\n");
    js.append("          \"  position: relative; display: none; width: 100%; align-items: center;\\n\" +\n");
    js.append("          \"}\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter.is-editing .apj-table-column-filter-summary { display: none; }\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter.is-editing .apj-table-column-filter-editor { display: flex; }\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter-input {\\n\" +\n");
    js.append("          \"  width: 100%; min-width: 76px; height: 30px; padding: 0 30px 0 9px;\\n\" +\n");
    js.append("          \"  border: 1px solid var(--Border, #cbd5e1); border-radius: 7px;\\n\" +\n");
    js.append("          \"  background: var(--Background-primaire, #fff); color: var(--Text-primary, #1e293b);\\n\" +\n");
    js.append("          \"  font: inherit; font-size: 12.5px; font-weight: 500; outline: 0;\\n\" +\n");
    js.append("          \"}\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter-input::placeholder {\\n\" +\n");
    js.append("          \"  color: var(--Text-secondary, #94a3b8);\\n\" +\n");
    js.append("          \"}\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter-input:focus {\\n\" +\n");
    js.append("          \"  border-color: var(--Primaire-blue-main-color, #818cf8); box-shadow: 0 0 0 3px rgba(129, 140, 248, .2);\\n\" +\n");
    js.append("          \"}\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter-cancel {\\n\" +\n");
    js.append("          \"  position: absolute; right: 3px; display: inline-grid; width: 25px; height: 25px;\\n\" +\n");
    js.append("          \"  place-items: center; padding: 0; border: 0; border-radius: 50%; background: transparent;\\n\" +\n");
    js.append("          \"  color: var(--Text-secondary, #64748b); cursor: pointer; font-size: 17px; line-height: 1;\\n\" +\n");
    js.append("          \"}\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter-cancel:hover,\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter-cancel:focus-visible {\\n\" +\n");
    js.append("          \"  background: var(--Background-tertiaire, #eef2f7); color: var(--Text-primary, #1e293b); outline: 0;\\n\" +\n");
    js.append("          \"}\\n\" +\n");
    js.append("          \"[data-apj-filter-root] tbody tr.apj-table-filter-row-hidden { display: none !important; }\\n\" +\n");
    js.append("          \"[data-apj-filter-root] .apj-table-column-filter-empty {\\n\" +\n");
    js.append("          \"  margin: 10px 12px; color: var(--Text-secondary, #64748b); font-size: 13px;\\n\" +\n");
    js.append("          \"}\\n\" +\n");
    js.append("          \"[data-apj-filter-root] [data-apj-filter-empty][hidden] { display: none !important; }\";\n");
    js.append("        document.head.appendChild(style);\n");
    js.append("      }\n");
    js.append("\n");
    js.append("      const SEARCH_ICON = '<svg viewBox=\"0 0 24 24\" class=\"icon\" aria-hidden=\"true\"><circle cx=\"11\" cy=\"11\" r=\"6.5\"/><line x1=\"16\" y1=\"16\" x2=\"21\" y2=\"21\"/></svg>';\n");
    js.append("      let instanceSequence = 0;\n");
    js.append("\n");
    js.append("      class CumulativeTableFilter {\n");
    js.append("        constructor(root, table) {\n");
    js.append("          this.root = root;\n");
    js.append("          this.table = table;\n");
    js.append("          this.instanceId = ++instanceSequence;\n");
    js.append("          this.filters = new Map();\n");
    js.append("          this.openColumnKey = null;\n");
    js.append("          this.cellValueCache = new WeakMap();\n");
    js.append("          this.refreshScheduled = false;\n");
    js.append("          this.emptyState = root.querySelector(\"[data-apj-filter-empty]\");\n");
    js.append("          this.checkAll = table.querySelector(\"[data-check-all]\");\n");
    js.append("\n");
    js.append("          // Seuls les en-t\u00EAtes m\u00E9tier marqu\u00E9s par APJ deviennent filtrables.\n");
    js.append("          this.columns = Array.from(table.tHead.rows[0].cells)\n");
    js.append("            .map((header, cellIndex) => {\n");
    js.append("              if (!header.hasAttribute(\"data-apj-filter-column\")) return null;\n");
    js.append("              return {\n");
    js.append("                key: \"column-\" + cellIndex,\n");
    js.append("                label: header.textContent.replace(/\\s+/g, \" \").trim(),\n");
    js.append("                cellIndex: cellIndex,\n");
    js.append("                header: header\n");
    js.append("              };\n");
    js.append("            })\n");
    js.append("            .filter(Boolean);\n");
    js.append("\n");
    js.append("          this.installHeaderFilters();\n");
    js.append("          this.bindEvents();\n");
    js.append("          this.observeTable();\n");
    js.append("          this.applyFilters();\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        installHeaderFilters() {\n");
    js.append("          this.columns.forEach((column, index) => {\n");
    js.append("            const header = column.header;\n");
    js.append("            const originalContent = Array.from(header.childNodes);\n");
    js.append("            const control = document.createElement(\"div\");\n");
    js.append("            const summary = document.createElement(\"div\");\n");
    js.append("            const label = document.createElement(\"span\");\n");
    js.append("            const toggle = document.createElement(\"button\");\n");
    js.append("            const editor = document.createElement(\"div\");\n");
    js.append("            const input = document.createElement(\"input\");\n");
    js.append("            const cancel = document.createElement(\"button\");\n");
    js.append("            const inputId = \"apj-table-column-filter-\" + this.instanceId + \"-\" + index;\n");
    js.append("\n");
    js.append("            control.className = \"apj-table-column-filter\";\n");
    js.append("            control.dataset.apjColumnFilter = column.key;\n");
    js.append("\n");
    js.append("            summary.className = \"apj-table-column-filter-summary\";\n");
    js.append("            label.className = \"apj-table-column-filter-label\";\n");
    js.append("            originalContent.forEach((node) => label.appendChild(node));\n");
    js.append("\n");
    js.append("            toggle.type = \"button\";\n");
    js.append("            toggle.className = \"apj-table-column-filter-toggle\";\n");
    js.append("            toggle.dataset.apjColumnFilterToggle = column.key;\n");
    js.append("            toggle.setAttribute(\"aria-label\", \"Filtrer \" + column.label);\n");
    js.append("            toggle.setAttribute(\"aria-controls\", inputId);\n");
    js.append("            toggle.setAttribute(\"aria-expanded\", \"false\");\n");
    js.append("            toggle.setAttribute(\"aria-pressed\", \"false\");\n");
    js.append("            toggle.insertAdjacentHTML(\"beforeend\", SEARCH_ICON);\n");
    js.append("            summary.append(label, toggle);\n");
    js.append("\n");
    js.append("            editor.className = \"apj-table-column-filter-editor\";\n");
    js.append("            editor.hidden = true;\n");
    js.append("\n");
    js.append("            input.id = inputId;\n");
    js.append("            input.type = \"text\";\n");
    js.append("            input.className = \"apj-table-column-filter-input\";\n");
    js.append("            input.dataset.apjColumnFilterInput = column.key;\n");
    js.append("            input.placeholder = column.label;\n");
    js.append("            input.autocomplete = \"off\";\n");
    js.append("            input.spellcheck = false;\n");
    js.append("            input.setAttribute(\"aria-label\", \"Filtrer \" + column.label);\n");
    js.append("\n");
    js.append("            cancel.type = \"button\";\n");
    js.append("            cancel.className = \"apj-table-column-filter-cancel\";\n");
    js.append("            cancel.dataset.apjColumnFilterCancel = column.key;\n");
    js.append("            cancel.setAttribute(\"aria-label\", \"Fermer le filtre \" + column.label);\n");
    js.append("            cancel.textContent = \"\\u00d7\";\n");
    js.append("\n");
    js.append("            editor.append(input, cancel);\n");
    js.append("            control.append(summary, editor);\n");
    js.append("            header.replaceChildren(control);\n");
    js.append("\n");
    js.append("            column.control = control;\n");
    js.append("            column.toggle = toggle;\n");
    js.append("            column.editor = editor;\n");
    js.append("            column.input = input;\n");
    js.append("            column.cancel = cancel;\n");
    js.append("          });\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        bindEvents() {\n");
    js.append("          this.columns.forEach((column) => {\n");
    js.append("            column.toggle.addEventListener(\"click\", (event) => {\n");
    js.append("              event.preventDefault();\n");
    js.append("              event.stopPropagation();\n");
    js.append("              if (this.openColumnKey === column.key) {\n");
    js.append("                this.closeEditor(column.key, false);\n");
    js.append("              } else {\n");
    js.append("                this.openEditor(column.key);\n");
    js.append("              }\n");
    js.append("            });\n");
    js.append("\n");
    js.append("            // L'\u00E9v\u00E9nement input applique le filtre \u00E0 chaque caract\u00E8re saisi.\n");
    js.append("            column.input.addEventListener(\"input\", () => {\n");
    js.append("              this.updateFilter(column);\n");
    js.append("            });\n");
    js.append("\n");
    js.append("            column.input.addEventListener(\"keydown\", (event) => {\n");
    js.append("              if (event.key !== \"Escape\") return;\n");
    js.append("              event.preventDefault();\n");
    js.append("              this.closeEditor(column.key, true);\n");
    js.append("            });\n");
    js.append("\n");
    js.append("            column.cancel.addEventListener(\"click\", (event) => {\n");
    js.append("              event.preventDefault();\n");
    js.append("              event.stopPropagation();\n");
    js.append("              if (this.normalize(column.input.value) === \"\") {\n");
    js.append("                this.closeEditor(column.key, true);\n");
    js.append("                return;\n");
    js.append("              }\n");
    js.append("              column.input.value = \"\";\n");
    js.append("              this.updateFilter(column);\n");
    js.append("              column.input.focus();\n");
    js.append("            });\n");
    js.append("          });\n");
    js.append("\n");
    js.append("          this.handleDocumentClick = (event) => {\n");
    js.append("            const column = this.getColumn(this.openColumnKey);\n");
    js.append("            if (column && !column.control.contains(event.target)) {\n");
    js.append("              this.closeEditor(column.key, false);\n");
    js.append("            }\n");
    js.append("          };\n");
    js.append("\n");
    js.append("          this.handleDocumentKeydown = (event) => {\n");
    js.append("            if (event.key === \"Escape\" && this.openColumnKey) {\n");
    js.append("              this.closeEditor(this.openColumnKey, true);\n");
    js.append("            }\n");
    js.append("          };\n");
    js.append("\n");
    js.append("          document.addEventListener(\"click\", this.handleDocumentClick);\n");
    js.append("          document.addEventListener(\"keydown\", this.handleDocumentKeydown);\n");
    js.append("\n");
    js.append("          if (this.checkAll) {\n");
    js.append("            this.checkAll.addEventListener(\"change\", () => {\n");
    js.append("              this.getVisibleRows().forEach((row) => {\n");
    js.append("                const checkbox = row.querySelector('input[type=\"checkbox\"]');\n");
    js.append("                if (checkbox) checkbox.checked = this.checkAll.checked;\n");
    js.append("              });\n");
    js.append("              this.syncCheckAll();\n");
    js.append("            });\n");
    js.append("\n");
    js.append("            this.table.addEventListener(\"change\", (event) => {\n");
    js.append("              if (event.target.matches('input[type=\"checkbox\"]')) this.syncCheckAll();\n");
    js.append("            });\n");
    js.append("          }\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        openEditor(columnKey) {\n");
    js.append("          const column = this.getColumn(columnKey);\n");
    js.append("          if (!column) return;\n");
    js.append("\n");
    js.append("          if (this.openColumnKey && this.openColumnKey !== columnKey) {\n");
    js.append("            this.closeEditor(this.openColumnKey, false);\n");
    js.append("          }\n");
    js.append("\n");
    js.append("          this.openColumnKey = columnKey;\n");
    js.append("          column.editor.hidden = false;\n");
    js.append("          column.control.classList.add(\"is-editing\");\n");
    js.append("          column.toggle.setAttribute(\"aria-expanded\", \"true\");\n");
    js.append("          column.input.focus();\n");
    js.append("          column.input.select();\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        closeEditor(columnKey, restoreFocus) {\n");
    js.append("          const column = this.getColumn(columnKey);\n");
    js.append("          if (!column) return;\n");
    js.append("\n");
    js.append("          column.editor.hidden = true;\n");
    js.append("          column.control.classList.remove(\"is-editing\");\n");
    js.append("          column.toggle.setAttribute(\"aria-expanded\", \"false\");\n");
    js.append("          if (this.openColumnKey === columnKey) this.openColumnKey = null;\n");
    js.append("          if (restoreFocus) column.toggle.focus();\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        updateFilter(column) {\n");
    js.append("          const value = column.input.value;\n");
    js.append("          const active = this.normalize(value) !== \"\";\n");
    js.append("\n");
    js.append("          if (active) this.filters.set(column.key, { value: value });\n");
    js.append("          else this.filters.delete(column.key);\n");
    js.append("\n");
    js.append("          column.control.classList.toggle(\"is-active\", active);\n");
    js.append("          column.header.classList.toggle(\"is-filter-active\", active);\n");
    js.append("          column.toggle.setAttribute(\"aria-pressed\", String(active));\n");
    js.append("          column.cancel.setAttribute(\"aria-label\", (active ? \"Effacer\" : \"Fermer\") + \" le filtre \" + column.label);\n");
    js.append("          this.applyFilters();\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        observeTable() {\n");
    js.append("          // Les lignes ajout\u00E9es apr\u00E8s une r\u00E9ponse AJAX h\u00E9ritent des filtres actifs.\n");
    js.append("          this.observer = new MutationObserver(() => {\n");
    js.append("            this.cellValueCache = new WeakMap();\n");
    js.append("            if (this.refreshScheduled) return;\n");
    js.append("            this.refreshScheduled = true;\n");
    js.append("            requestAnimationFrame(() => {\n");
    js.append("              this.refreshScheduled = false;\n");
    js.append("              this.applyFilters();\n");
    js.append("            });\n");
    js.append("          });\n");
    js.append("\n");
    js.append("          this.observer.observe(this.table, {\n");
    js.append("            attributes: true,\n");
    js.append("            attributeFilter: [\"data-filter-value\", \"data-filter-ignore\"],\n");
    js.append("            childList: true,\n");
    js.append("            characterData: true,\n");
    js.append("            subtree: true\n");
    js.append("          });\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        applyFilters() {\n");
    js.append("          // Chaque ligne doit satisfaire tous les filtres actifs (AND).\n");
    js.append("          const activeFilters = Array.from(this.filters.entries())\n");
    js.append("            .map(([columnKey, filter]) => ({\n");
    js.append("              column: this.getColumn(columnKey),\n");
    js.append("              normalizedValue: this.normalize(filter.value)\n");
    js.append("            }))\n");
    js.append("            .filter((filter) => filter.column && filter.normalizedValue);\n");
    js.append("\n");
    js.append("          let visibleCount = 0;\n");
    js.append("          this.getDataRows().forEach((row) => {\n");
    js.append("            const matches = activeFilters.every((filter) => {\n");
    js.append("              return this.normalize(this.getCellValue(row, filter.column)).includes(filter.normalizedValue);\n");
    js.append("            });\n");
    js.append("            this.setRowVisibility(row, matches);\n");
    js.append("            if (matches) visibleCount += 1;\n");
    js.append("          });\n");
    js.append("\n");
    js.append("          if (this.emptyState) this.emptyState.hidden = visibleCount !== 0;\n");
    js.append("          this.syncCheckAll();\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        setRowVisibility(row, visible) {\n");
    js.append("          row.classList.toggle(\"apj-table-filter-row-hidden\", !visible);\n");
    js.append("          // Une fille suit sa m\u00E8re et conserve exactement la m\u00EAme visibilit\u00E9 de filtre.\n");
    js.append("          let detailRow = row.nextElementSibling;\n");
    js.append("          while (this.isDetailRow(detailRow)) {\n");
    js.append("            detailRow.classList.toggle(\"apj-table-filter-row-hidden\", !visible);\n");
    js.append("            detailRow = detailRow.nextElementSibling;\n");
    js.append("          }\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        isDetailRow(row) {\n");
    js.append("          if (!row) return false;\n");
    js.append("          if (row.hasAttribute(\"data-apj-filter-detail-row\") || row.classList.contains(\"collapse\")) return true;\n");
    js.append("          const firstCell = row.cells[0];\n");
    js.append("          return row.cells.length === 1 && firstCell && firstCell.classList.contains(\"collapse-container\");\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        getDataRows() {\n");
    js.append("          const rows = [];\n");
    js.append("          Array.from(this.table.tBodies).forEach((tbody) => {\n");
    js.append("            Array.from(tbody.rows).forEach((row) => {\n");
    js.append("              if (!this.isDetailRow(row)) rows.push(row);\n");
    js.append("            });\n");
    js.append("          });\n");
    js.append("          return rows;\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        getCellValue(row, column) {\n");
    js.append("          let rowCache = this.cellValueCache.get(row);\n");
    js.append("          if (!rowCache) {\n");
    js.append("            rowCache = new Map();\n");
    js.append("            this.cellValueCache.set(row, rowCache);\n");
    js.append("          }\n");
    js.append("          if (rowCache.has(column.key)) return rowCache.get(column.key);\n");
    js.append("\n");
    js.append("          const cell = row.cells[column.cellIndex];\n");
    js.append("          const value = cell ? this.extractBusinessText(cell) : \"\";\n");
    js.append("          rowCache.set(column.key, value);\n");
    js.append("          return value;\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        extractBusinessText(cell) {\n");
    js.append("          // Une valeur explicite prime; sinon on retient le dernier texte m\u00E9tier non vide.\n");
    js.append("          const explicitElement = cell.hasAttribute(\"data-filter-value\")\n");
    js.append("            ? cell\n");
    js.append("            : cell.querySelector(\"[data-filter-value]\");\n");
    js.append("\n");
    js.append("          if (explicitElement) {\n");
    js.append("            const explicitValue = explicitElement.getAttribute(\"data-filter-value\");\n");
    js.append("            if (explicitValue && explicitValue.trim()) return explicitValue.trim();\n");
    js.append("            return explicitElement.textContent.replace(/\\s+/g, \" \").trim();\n");
    js.append("          }\n");
    js.append("\n");
    js.append("          const clone = cell.cloneNode(true);\n");
    js.append("          clone\n");
    js.append("            .querySelectorAll(\"[data-filter-ignore], script, style, svg, button, input, select, textarea\")\n");
    js.append("            .forEach((element) => element.remove());\n");
    js.append("\n");
    js.append("          const walker = document.createTreeWalker(clone, NodeFilter.SHOW_TEXT);\n");
    js.append("          let deepestText = \"\";\n");
    js.append("          let currentNode = walker.nextNode();\n");
    js.append("          while (currentNode) {\n");
    js.append("            const candidate = currentNode.nodeValue.replace(/\\s+/g, \" \").trim();\n");
    js.append("            if (candidate) deepestText = candidate;\n");
    js.append("            currentNode = walker.nextNode();\n");
    js.append("          }\n");
    js.append("          return deepestText;\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        normalize(value) {\n");
    js.append("          return String(value || \"\")\n");
    js.append("            .normalize(\"NFD\")\n");
    js.append("            .replace(/[\\u0300-\\u036f]/g, \"\")\n");
    js.append("            .toLocaleLowerCase(\"fr\")\n");
    js.append("            .replace(/\\s+/g, \" \")\n");
    js.append("            .trim();\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        getColumn(columnKey) {\n");
    js.append("          return this.columns.find((column) => column.key === columnKey);\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        getVisibleRows() {\n");
    js.append("          return this.getDataRows()\n");
    js.append("            .filter((row) => !row.classList.contains(\"apj-table-filter-row-hidden\"));\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        syncCheckAll() {\n");
    js.append("          if (!this.checkAll) return;\n");
    js.append("          const visibleCheckboxes = this.getVisibleRows()\n");
    js.append("            .map((row) => row.querySelector('input[type=\"checkbox\"]'))\n");
    js.append("            .filter(Boolean);\n");
    js.append("          const checkedCount = visibleCheckboxes.filter((checkbox) => checkbox.checked).length;\n");
    js.append("          this.checkAll.checked = visibleCheckboxes.length > 0 && checkedCount === visibleCheckboxes.length;\n");
    js.append("          this.checkAll.indeterminate = checkedCount > 0 && checkedCount < visibleCheckboxes.length;\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        getFilters() {\n");
    js.append("          return Array.from(this.filters.entries()).map(([columnKey, filter]) => ({\n");
    js.append("            column: columnKey,\n");
    js.append("            value: filter.value\n");
    js.append("          }));\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        refresh() {\n");
    js.append("          this.cellValueCache = new WeakMap();\n");
    js.append("          this.applyFilters();\n");
    js.append("        }\n");
    js.append("\n");
    js.append("        destroy() {\n");
    js.append("          this.observer.disconnect();\n");
    js.append("          document.removeEventListener(\"click\", this.handleDocumentClick);\n");
    js.append("          document.removeEventListener(\"keydown\", this.handleDocumentKeydown);\n");
    js.append("          if (this.openColumnKey) this.closeEditor(this.openColumnKey, false);\n");
    js.append("          this.getDataRows().forEach((row) => {\n");
    js.append("            row.classList.remove(\"apj-table-filter-row-hidden\");\n");
    js.append("          });\n");
    js.append("        }\n");
    js.append("      }\n");
    js.append("\n");
    js.append("      const instances = new WeakMap();\n");
    js.append("      const api = {\n");
    js.append("        initAll: function (scope) {\n");
    js.append("          const roots = [];\n");
    js.append("          if (scope.matches && scope.matches(\"[data-apj-filter-root]\")) roots.push(scope);\n");
    js.append("          if (scope.querySelectorAll) roots.push(...scope.querySelectorAll(\"[data-apj-filter-root]\"));\n");
    js.append("          roots.forEach((root) => {\n");
    js.append("            if (instances.has(root)) return;\n");
    js.append("            const table = root.querySelector(\"table[data-apj-filter-table]\");\n");
    js.append("            if (!table || !table.tHead || !table.tHead.rows.length || !table.tBodies.length) return;\n");
    js.append("            instances.set(root, new CumulativeTableFilter(root, table));\n");
    js.append("          });\n");
    js.append("        },\n");
    js.append("        getInstance: function (root) {\n");
    js.append("          return instances.get(root) || null;\n");
    js.append("        }\n");
    js.append("      };\n");
    js.append("\n");
    js.append("      window.ApjDataTableFilter = api;\n");
    js.append("      api.initAll(document);\n");
    js.append("\n");
    js.append("      const documentObserver = new MutationObserver((mutations) => {\n");
    js.append("        if (mutations.some((mutation) => mutation.addedNodes.length > 0)) api.initAll(document);\n");
    js.append("      });\n");
    js.append("      documentObserver.observe(document.documentElement, { childList: true, subtree: true });\n");
    js.append("    })(window, document);\n");
    js.append("</script>\n");
    return js.toString();
  }
  public virtual void makeHtmlTemplate() {
    string recapClass = "";
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      setExpxml("<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau></tableau>\r\n");
      return;
    }
    bool dataTableApjActive = (isDataTableApjEnabled() && !getIsRecap());
    string temp = "";
    string tempcsv = "";
    string tempxml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau>";
    temp = temp + "<div class=\"col-md-12 nopadding \"" + (dataTableApjActive ? " data-apj-filter-root" : "") + ">";
    string boxClass = "box table-box";
    if (this.isRecap) {
      boxClass = "box-solid table-container recap-table";
    }
    temp = temp + "<div class=\" " + boxClass + " \">";
    if (getIsRecap() == true) {
      temp = temp + "<div>";
      temp = temp + "<h3 class=\"box-title cardtitle h520pxSemibold\" align=\"left\"><span multi-lang>" + getTitre() + "</span><span style=\"color: #686868;font-size: 18px;font-weight: 400;font-family: 'Inter', sans-serif;\">" + getNbObject() + "</span></h3>";
      temp = temp + "</div>";
    }
    temp = temp + "<div class=\"box-body table-responsive no-padding\">";
    temp = temp + "<div id=\"selectnonee\" " + (!getIsRecap() ? " class='scroll-table-container' " : "") + " >";
    temp = temp + "<table style='margin-bottom:0;' width=\"" + getTailleTableau() + "\" border=\"0\" align=\"center\" cellpadding=\"3\" cellspacing=\"3\" class='table table-hover table-striped' " + (!getIsRecap() ? "id='table-apj'" : "") + (dataTableApjActive ? " data-apj-filter-table" : "") + " >";
    temp = temp + "<thead>";
    temp = temp + "<tr class=\"" + getCssEntete() + "\">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    FieldInfo[] listeFields = getListeField();
    nombreColonne = (getDataDirecte()[0]).Length;
    string filterColumnAttribute = dataTableApjActive ? " data-apj-filter-column" : "";
    for (int i = 0; i < nombreColonne; i++) {
      string alignement = "center";
      string libelle = getLibelleAffiche()[i];
      if (getCritereLienString().compareToIgnoreCase("") != 0) {
        if (getColGroupe() != null && getColGroupe().contains(getLibeEntete()[i])) {
          temp = temp + "<th" + filterColumnAttribute + " width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\" class='contenuetable' style=\"" + ((getLibeEntete()[i].compareToIgnoreCase("etatlib") == 0) ? ";text-align:center" : "") + "\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " style=''><span multi-lang>" + libelle + "</span> m-1<i class='material-symbols-rounded' style='font-size: 16px;color: var(--Text-primary);font-weight: 400;margin-left:var(--Bases-4-space-1,4px)' >expand_all</i></a></th>";
        }
        temp = temp + "<th" + filterColumnAttribute + " width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\" class='contenuetable' style=\"" + ((getLibeEntete()[i].compareToIgnoreCase("etatlib") == 0) ? ";text-align:center" : "") + "\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " style=''><span multi-lang>" + libelle + "</span><i class='material-symbols-rounded' style='font-size: 16px;color: var(--Text-primary);font-weight: 400;margin-left:var(--Bases-4-space-1,4px)' >expand_all</i></a></th>";
      } else {
        if (getColGroupe() != null && getColGroupe().contains(getLibeEntete()[i])) {
          temp = temp + "<th" + filterColumnAttribute + " width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\" class='contenuetable' style=\"background-color:#ffffff\" multi-lang>" + libelle + " m-1</th>";
        }
        temp = temp + "<th" + filterColumnAttribute + " width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\" class='contenuetable' style=\"background-color:#ffffff\" multi-lang>" + libelle + "</th>";
      }
      tempcsv = tempcsv + Utilitaire.cleanCsv(getLibelleAffiche()[i]);
      if (i != nombreColonne - 1) {
        tempcsv = tempcsv + ";";
      }
    }
    tempcsv = tempcsv + "\r\n";
    if (!getPageModif().equalsIgnoreCase("") || (!getButeApres().equalsIgnoreCase("") && !getObjectClass().equalsIgnoreCase("") && !getNomTable().equalsIgnoreCase("")))
    {
      temp = temp + "<th align=\"center\" valign=\"top\" style=\"background-color:#ffffff\"></th>";
    }
    if (getLienClicDroite() != null && getLienClicDroite().size() > 0 && !this.isRecap)
      temp = temp + "<th class='contenuetable'></th>";
    temp = temp + "</tr>";
    temp = temp + "</thead>";
    temp = temp + makeHtmlTemplateSansEntete();
    tempxml = tempxml + "</tableau>\r\n";
    temp = temp + "</table>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    if (dataTableApjActive) {
      temp = temp + getHtmlDataTableApj();
    }
    temp = temp + "</div>";
    if (dataTableApjActive) {
      temp = temp + getJsDataTableApj();
    }
    setHtml(temp);
    setExpcsv(tempcsv + Utilitaire.champNull(getExpcsv()));
    string contenuXml = Utilitaire.champNull(getExpxml());
    if (contenuXml.contains("<row>")) {
      if (!contenuXml.contains("<?xml")) {
        setExpxml("<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau>\r\n" + contenuXml + "</tableau>\r\n");
      } else {
        if (!contenuXml.contains("</tableau>")) {
          contenuXml = contenuXml + "</tableau>\r\n";
        }
        setExpxml(contenuXml);
      }
    } else {
      setExpxml(tempxml);
    }
  }
  public virtual string makeHtmlTemplateSansEntete() {
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return "";
    }
    string temp = "";
    string tempcsv = "";
    string tempxml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau>";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    FieldInfo[] listeFields = getListeField();
    nombreColonne = (getDataDirecte()[0]).Length;
    temp = temp + "<tbody>";
    string objectId = "";
    for (int i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr style=\"height:45px;\" onmouseover=\"this.style.backgroundColor='#EAEAEA'\" onmouseout=\"this.style.backgroundColor=''\">";
      tempxml = tempxml + "<row>";
      int nombreLien = 0, j = 0, l = 0;
      string actionLinksHtml = "";
      if (getLienClicDroite() != null && getLienClicDroite().size() > 0) {
        foreach (KeyValuePair<string, string> lienClic in getLienClicDroite().entrySet()) {
          if (isActionAllowed(this.data[i], lienClic.getKey(), lienClic.getValue())) {
            actionLinksHtml = actionLinksHtml + "        <p><a href=" + (string)lienClic.getValue() + "&" + getColonneLienId(lienClic.getKey()) + "=" + this.data[i].getTuppleID() + "><i class=\"fa fa-pencil-square-o\"></i> " + getCleLien(lienClic.getKey()) + " </a></p>\n";
          }
        }
      }
      for (j = 0; j < nombreColonne; j++) {
        string alignement = "left";
        if (listeFields != null) {
          for (int k = 0; k < listeFields.Length; k++) {
            if (listeFields[k].getName().compareToIgnoreCase(getLibeEntete()[j]) == 0) {
              if (listeFields[k].getType().getSimpleName().compareToIgnoreCase("String") == 0) {
                alignement = "left"; break;
              }
              if (listeFields[k].getType().getSimpleName().compareToIgnoreCase("Double") == 0) {
                alignement = "right";
                break;
              }
              alignement = "center";
              break;
            }
          }
        }
        string lien = "";
        if (getLienFille() != null && j == 0)
        {
          lien = "<button type='button' class='toggle-button line-661' onclick='toggleRow(this)' id='" + getLienFille() + "' >+</button>";
        }
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          string rajoutLien = "";
          if (getUrlLien() != null) {
            rajoutLien = getRajoutLienMultiple(getData()[i], getUrlLien()[l], getUrlLienAffiche()[l]);
          }
          l++;
          string lienAutre = "";
          if (isGroupe()) {
            for (int g = 0; g < (getLibeEntete()).Length - 1; g++) {
              lienAutre = lienAutre + getLibeEntete()[g] + "=" + getDataDirecte()[i][g] + "&";
            }
            lienAutre = lienAutre + getLibeEntete()[(getLibeEntete()).Length - 1] + "=" + getDataDirecte()[i][(getLibeEntete()).Length - 1] + "&" + getLienFormulaire();
          } else {
            lienAutre = colLien + "=" + valL;
            objectId = valL;
          }
          if (!this._isModalOnClick) { lien = lien + "<a href='" + getLien()[numeroColonne] + "&" + lienAutre + rajoutLien + "'>"; }
          else
          { string lienLeger = getLien()[numeroColonne].replace("module.jsp", "moduleLeger.jsp");
            string lienModal = lienLeger + "&" + lienAutre + rajoutLien;
            lien = lien + "<a href='#'  onclick=ouvrirModal(event,'" + lienModal + "&ismodal=true','modalContent')>"; }
          if (this._isModalOnClick && getColonneModal() != null && (getColonneModal()).Length > 0) {
            bool estModal = false;
            for (int k = 0; k < (getColonneModal()).Length; k++) {
              if (getColonneModal()[k].equalsIgnoreCase(getLibeEntete()[j])) {
                estModal = true;
                break;
              }
            }
            if (estModal) {
              string lienLeger = getLien()[numeroColonne].replace("module.jsp", "moduleLeger.jsp");
              string lienModal = lienLeger + "&" + lienAutre + rajoutLien;
              lien = lien + "<a href='#' onclick=\"ouvrirModal(event,'" + lienModal + "&ismodal=true','modalContent')\">";
            } else {
              lien = lien + "<a href='" + getLien()[numeroColonne] + "&" + lienAutre + rajoutLien + "'>";
            }
          }
          apresLien = "</a>";
        }
        bool test = false;
        if (getDataDirecte()[i][j].GetType().getName().compareToIgnoreCase("java.lang.String") == 0) {
          alignement = "left";
        }
        if (getColGroupe() == null || getColGroupe().contains(getLibeEntete()[j]));
        if (getPourcentage() != null) {
          for (int element = 0; element < (getPourcentage()).Length; element++) {
            if (this.libeEntete[j].Equals(getPourcentage()[element])) {
              test = true;
              temp = temp + "<td style=\"vertical-align: middle;\" width=\"" + getPropEntet()[j] + "%\" align=\"" + alignement + "\">" + lien + Utilitaire.champNull(getDataDirecte()[i][j]) + " (" + Utilitaire.formaterAr(getPourc()[element][i]) + " %)" + apresLien + " </td>";
              break;
            }
          }
        }
        if (!test) {
          if (getLibeEntete()[j].compareToIgnoreCase("etatLib") == 0) {
            if (isColumnToHide(getLibeEntete()[j])) {
              temp = temp + "<td class='contenuetable' style=\"text-align: center;\" width=\"" + getPropEntet()[j] + "%\" align='center' >" + lien + "- " + apresLien + " </td>";
            } else {
              temp = temp + "<td class='contenuetable' style=\"text-align: center;\" width=\"" + getPropEntet()[j] + "%\" align=\"center\" >" + getDataDirecte()[i][j] + "</td>";
            }
          } else if (getLibeEntete()[j].compareToIgnoreCase("image") == 0) {
            if (isColumnToHide(getLibeEntete()[j])) {
              temp = temp + "<td class='contenuetable' width=\"" + getPropEntet()[j] + "%\" align='center' >" + lien + "- " + apresLien + " </td>";
            } else {
              temp = temp + "<td class='contenuetable' width=\"" + getPropEntet()[j] + "%\" align=\"" + alignement + "\" ><img src=\"/dossier/async/" + Utilitaire.champNull(getDataDirecte()[i][j]) + "\" style=\"width:" + getTailleImage() + "%;\"> </td>";
            }
          }
          else if (isColumnToHide(getLibeEntete()[j])) {
            temp = temp + "<td class='contenuetable' width=\"" + getPropEntet()[j] + "%\" align='center' >" + lien + "- " + apresLien + " </td>";
          } else {
            temp = temp + "<td class='contenuetable' width=\"" + getPropEntet()[j] + "%\" align=\"" + alignement + "\" " + ((getLienFille() != null && j == 0) ? "style=\"display:flex;align-items:baseline;gap:4px;\"" : "") + ">" + lien + Utilitaire.champNull(getDataDirecte()[i][j]) + " " + apresLien + " </td>";
          }
        }
        tempcsv = tempcsv + Utilitaire.cleanCsv(getDataDirecte()[i][j]);
        tempxml = tempxml + "<" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">" + Utilitaire.cleanXmlValue(getDataDirecte()[i][j]) + "</" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">\r\n";
        if (j != nombreColonne - 1) {
          tempcsv = tempcsv + ";";
        }
      }
      if (getLienClicDroite() != null && getLienClicDroite().size() > 0) {
        if (!actionLinksHtml.isEmpty()) {
          temp = temp + "<td style=\"padding: 4px 15px;position: relative;\">\n    <button type=\"button\" class=\"more_info\" id=\"ellipsis1\" style=\"border: none; background: none;\">\n       <i class=\"material-symbols-rounded\" >more_vert</i>\n    </button>    <div id=\"more_action1\" class=\"mode_action\" style=\"display: none;margin-left:unset\">\n" + actionLinksHtml + "    </div>\n</td>";
        }
        else {
          temp = temp + "<td style=\"padding: 4px 15px;position: relative;\"></td>";
        }
      }
      temp = temp + "</tr>";
      if (getLienFille() != null)
      {
        temp = temp + "<tr class='collapse' data-apj-filter-detail-row><td class='collapse-container' colspan=12><div id=" + getDataDirecte()[i][0] + "></td>\n            </tr>";
      }
      tempcsv = tempcsv + "\r\n";
      tempxml = tempxml + "</row>\r\n";
    }
    temp = temp + "</tbody>";
    tempxml = tempxml + "</tableau>\r\n";
    setExpcsv(Utilitaire.champNull(getExpcsv()) + tempcsv);
    setExpxml(tempxml);
    return temp;
  }
  public virtual void makeHtml() {
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      setExpxml("<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau></tableau>\r\n");
      return;
    }
    string temp = "";
    string tempcsv = "";
    string tempxml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau>";
    temp = temp + "<div class=\"row\">";
    temp = temp + "<div class=\"row col-md-12\">";
    temp = temp + "<div class=\"box box-solid\">";
    temp = temp + "<div class=\"box-body table-responsive no-padding\">";
    temp = temp + "<div id=\"selectnonee\">";
    temp = temp + "<table width=\"" + getTailleTableau() + "\" border=\"0\" align=\"center\" cellpadding=\"3\" cellspacing=\"3\" class=\"table table-hover table-bordered\">";
    temp = temp + "<thead>";
    temp = temp + "<tr class=\"" + getCssEntete() + "\">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    FieldInfo[] listeFields = getListeField();
    nombreColonne = (getDataDirecte()[0]).Length;
    for (int i = 0; i < nombreColonne; i++) {
      string alignement = "center";
      string libelle = getLibelleAffiche()[i];
      if (getCritereLienString().compareToIgnoreCase("") != 0) {
        if (getColGroupe() != null && getColGroupe().contains(getLibeEntete()[i])) {
          temp = temp + "<th width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\" style=\"background-color:#103a8e\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " style=''>" + libelle + " m-1</a></th>";
        }
        temp = temp + "<th width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\" style=\"background-color:#103a8e\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " style=''>" + libelle + "</a></th>";
      } else {
        if (getColGroupe() != null && getColGroupe().contains(getLibeEntete()[i])) {
          temp = temp + "<th width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\" style=\"background-color:#ffffff\">" + libelle + " m-1</th>";
        }
        temp = temp + "<th width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\" style=\"background-color:#ffffff\">" + libelle + "</th>";
      }
      tempcsv = tempcsv + Utilitaire.cleanCsv(getLibelleAffiche()[i]);
      if (i != nombreColonne - 1) {
        tempcsv = tempcsv + ";";
      }
    }
    tempcsv = tempcsv + "\r\n";
    if (!getPageModif().equalsIgnoreCase("") || (!getButeApres().equalsIgnoreCase("") && !getObjectClass().equalsIgnoreCase("") && !getNomTable().equalsIgnoreCase("")))
    {
      temp = temp + "<th align=\"center\" valign=\"top\" style=\"background-color:#ffffff\"></th>";
    }
    temp = temp + "</tr>";
    temp = temp + "</thead>";
    temp = temp + "<tbody>";
    string objectId = "";
    for (int j = 0; j < nombreLigne; j++) {
      temp = temp + "<tr onmouseover=\"this.style.backgroundColor='#EAEAEA'\" onmouseout=\"this.style.backgroundColor=''\">";
      tempxml = tempxml + "<row>";
      int nombreLien = 0, k = 0, l = 0;
      for (k = 0; k < nombreColonne; k++) {
        string alignement = "left";
        if (listeFields != null) {
          for (int m = 0; m < listeFields.Length; m++) {
            if (listeFields[m].getName().compareToIgnoreCase(getLibeEntete()[k]) == 0) {
              if (listeFields[m].getType().getSimpleName().compareToIgnoreCase("String") == 0) {
                alignement = "left"; break;
              }
              if (listeFields[m].getType().getSimpleName().compareToIgnoreCase("Double") == 0) {
                alignement = "right";
                break;
              }
              alignement = "center";
              break;
            }
          }
        }
        string lien = "";
        if (getLienFille() != null && k == 0)
        {
          lien = "<button class='toggle-button' type='button' onclick='toggleRow(this)' id='" + getLienFille() + "' >+</button>";
        }
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[k], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[k];
          string valL = getDataDirecte()[j][k];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[j], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          string rajoutLien = "";
          if (getUrlLien() != null) {
            rajoutLien = getRajoutLienMultiple(getData()[j], getUrlLien()[l], getUrlLienAffiche()[l]);
          }
          l++;
          string lienAutre = "";
          if (isGroupe()) {
            for (int g = 0; g < (getLibeEntete()).Length - 1; g++) {
              lienAutre = lienAutre + getLibeEntete()[g] + "=" + getDataDirecte()[j][g] + "&";
            }
            lienAutre = lienAutre + getLibeEntete()[(getLibeEntete()).Length - 1] + "=" + getDataDirecte()[j][(getLibeEntete()).Length - 1] + "&" + getLienFormulaire();
          } else {
            lienAutre = colLien + "=" + valL;
            objectId = valL;
          }
          if (!this._isModalOnClick) { lien = lien + "<a href='" + getLien()[numeroColonne] + "&" + lienAutre + rajoutLien + "'>"; }
          else
          { string lienLeger = getLien()[numeroColonne].replace("module.jsp", "moduleLeger.jsp");
            string lienModal = lienLeger + "&" + lienAutre + rajoutLien;
            lien = lien + "<a href='#'  onclick=ouvrirModal(event,'" + lienModal + "&ismodal=true','modalContent')>"; }
          if (this._isModalOnClick && getColonneModal() != null && (getColonneModal()).Length > 0) {
            for (int m = 0; m < (getColonneModal()).Length; m++) {
              if (!getColonneModal()[m].equalsIgnoreCase(getLibeEntete()[k])) {
                lien = lien + "<a href='" + getLien()[numeroColonne] + "&" + lienAutre + rajoutLien + "'>";
              }
              else {
                string rep = "";
                if (!isGroupe()) rep = lienAutre.split("=")[0];
                string lienLeger = getLien()[numeroColonne].replace("module.jsp", "moduleLeger.jsp");
                string lienModal = lienLeger + "&" + lienAutre + rajoutLien;
                lien = lien + "<a href='#'  onclick=ouvrirModal(event,'" + lienModal + "&ismodal=true','modalContent')>";
              }
            }
          }
          apresLien = "</a>";
        }
        bool test = false;
        if (getDataDirecte()[j][k].GetType().getName().compareToIgnoreCase("java.lang.String") == 0) {
          alignement = "left";
        }
        string testsplit = Utilitaire.enleverEspaceDoubleBase(getDataDirecte()[j][k]);
        if (testsplit.contains(",")) {
          string[] testsplits = testsplit.split(",");
          if (Utilitaire.isStringNumeric(testsplits[0]) && Utilitaire.isStringNumeric(testsplits[1])) {
            alignement = "right";
          }
        }
        if (getColGroupe() == null || getColGroupe().contains(getLibeEntete()[k]));
        if (getPourcentage() != null) {
          for (int element = 0; element < (getPourcentage()).Length; element++) {
            if (this.libeEntete[k].Equals(getPourcentage()[element])) {
              test = true;
              temp = temp + "<td width=\"" + getPropEntet()[k] + "%\" align=\"" + alignement + "\">" + lien + Utilitaire.champNull(getDataDirecte()[j][k]) + " (" + Utilitaire.formaterAr(getPourc()[element][j]) + " %)" + apresLien + " </td>";
              break;
            }
          }
        }
        if (!test)
        {
          if (isColumnToHide(getLibeEntete()[k])) {
            temp = temp + "<td width=\"" + getPropEntet()[k] + "%\" align='center' >" + lien + "- " + apresLien + " </td>";
          } else {
            temp = temp + "<td width=\"" + getPropEntet()[k] + "%\" align=\"" + alignement + "\" >" + lien + Utilitaire.champNull(getDataDirecte()[j][k]) + " " + apresLien + " </td>";
          }
        }
        tempcsv = tempcsv + Utilitaire.cleanCsv(getDataDirecte()[j][k]);
        tempxml = tempxml + "<" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), k) + ">" + Utilitaire.cleanXmlValue(getDataDirecte()[j][k]) + "</" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), k) + ">\r\n";
        if (k != nombreColonne - 1) {
          tempcsv = tempcsv + ";";
        }
      }
      if (getLienClicDroite() != null && getLienClicDroite().size() > 0) {
        string actionLinksHtml = "";
        foreach (KeyValuePair<string, string> lienClic in getLienClicDroite().entrySet()) {
          if (isActionAllowed(this.data[j], lienClic.getKey(), lienClic.getValue())) {
            actionLinksHtml = actionLinksHtml + "        <p><a href=" + (string)lienClic.getValue() + "&" + getColonneLienId(lienClic.getKey()) + "=" + this.data[j].getTuppleID() + "><i class=\"fa fa-pencil-square-o\"></i> " + getCleLien(lienClic.getKey()) + " </a></p>\n";
          }
        }
        if (!actionLinksHtml.isEmpty()) {
          temp = temp + "<td style=\"padding: 4px 15px;position: relative;\">\n    <button type=\"button\" class=\"more_info\" style=\"border: none; background: none;\">\n       <i class=\"material-symbols-rounded\">more_vert</i>\n    </button>    <div class=\"mode_action\" style=\"display: none;\">\n" + actionLinksHtml + "    </div>\n</td>";
        }
        else {
          temp = temp + "<td style=\"padding: 4px 15px;position: relative;\"></td>";
        }
      }
      temp = temp + "</tr>";
      if (getLienFille() != null)
      {
        temp = temp + "<tr class='collapse' data-apj-filter-detail-row><td class='collapse-container' colspan=12><div id=" + getDataDirecte()[j][0] + "></td>\n            </tr>";
      }
      tempcsv = tempcsv + "\r\n";
      tempxml = tempxml + "</row>\r\n";
    }
    temp = temp + "</tbody>";
    tempxml = tempxml + "</tableau>\r\n";
    temp = temp + "</table>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    setHtml(temp);
    setExpcsv(tempcsv);
    setExpxml(tempxml);
  }
  public virtual void makeHtmlAvecOrdre() {
    string temp = "";
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return;
    }
    string tempcsv = "";
    string tempxml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau>";
    temp = temp + "<div class=\"table-result\">";
    temp = temp + "<table width=\"" + getTailleTableau() + "\" border=\"0\" align=\"center\" cellpadding=\"3\" cellspacing=\"3\" class=\"table table-sortable \">";
    temp = temp + "<thead>";
    temp = temp + "<tr class=\"table-header\">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    FieldInfo[] listeFields = getListeField();
    nombreColonne = (getDataDirecte()[0]).Length; int i;
    for (i = 0; i < nombreColonne; i++) {
      string ordre = "";
      string colonneOrdre = "";
      string[] @params = getCritereLienString().split("&");
      if (@params.Length > 0) {
        for (int j = 0; j < @params.Length; j++) {
          if (@params[j].contains("ordre"))
            ordre = ((@params[j].split("=")).Length > 1) ? @params[j].split("=")[1] : "";
          if (@params[j].contains("colonne")) {
            colonneOrdre = ((@params[j].split("=")).Length > 1) ? @params[j].split("=")[1] : "";
          }
        }
      }
      string alignement = "center";
      string libelle = getLibelleAffiche()[i];
      if (getCritereLienString().compareToIgnoreCase("") != 0) {
        if (getColGroupe() != null && getColGroupe().contains(getLibeEntete()[i])) {
          string str = "";
          if (ordre.compareToIgnoreCase("asc") == 0 && colonneOrdre.compareToIgnoreCase(getLibeEntete()[i]) == 0) {
            str = "<th width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "&darr;<span class=\"fleche-asc-desc\">&uarr;</span> m-1</a></th>";
          }
          else if (ordre.compareToIgnoreCase("desc") == 0 && colonneOrdre.compareToIgnoreCase(getLibeEntete()[i]) == 0) {
            str = "<th width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "<span class=\"fleche-asc-desc\">&darr;</span>&uarr; m-1</a></th>";
          } else {
            str = "<th width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "&darr;&uarr; m-1</a></th>";
          }
          temp = temp + str;
        }
        string entete = "";
        if (ordre.compareToIgnoreCase("asc") == 0 && colonneOrdre.compareToIgnoreCase(getLibeEntete()[i]) == 0) {
          entete = "<th width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "&darr;<span class=\"fleche-asc-desc\">&uarr;</span></a></th>";
        }
        else if (ordre.compareToIgnoreCase("desc") == 0 && colonneOrdre.compareToIgnoreCase(getLibeEntete()[i]) == 0) {
          entete = "<th width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "<span class=\"fleche-asc-desc\">&darr;</span>&uarr;</a></th>";
        } else {
          entete = "<th width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "&darr;&uarr;</a></th>";
        }
        temp = temp + entete;
      } else {
        if (getColGroupe() != null && getColGroupe().contains(getLibeEntete()[i])) {
          temp = temp + "<th width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\">" + libelle + " m-1</th>";
        }
        temp = temp + "<th width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\">" + libelle + "</th>";
      }
      tempcsv = tempcsv + Utilitaire.cleanCsv(getLibelleAffiche()[i]);
      if (i != nombreColonne - 1) {
        tempcsv = tempcsv + ";";
      }
    }
    tempcsv = tempcsv + "\r\n";
    temp = temp + "</tr>";
    temp = temp + "</thead>";
    temp = temp + "<tbody>\n";
    for (i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr onmouseover=\"this.style.backgroundColor='#EAEAEA'\" onmouseout=\"this.style.backgroundColor=''\">";
      tempxml = tempxml + "<row>";
      int nombreLien = 0, j = 0, l = 0;
      for (j = 0; j < nombreColonne; j++) {
        string alignement = "left";
        if (listeFields != null) {
          for (int k = 0; k < listeFields.Length; k++) {
            if (listeFields[k].getName().compareToIgnoreCase(getLibeEntete()[j]) == 0) {
              if (listeFields[k].getType().getSimpleName().compareToIgnoreCase("String") == 0) {
                alignement = "left"; break;
              }
              if (listeFields[k].getType().getSimpleName().compareToIgnoreCase("Double") == 0) {
                alignement = "right";
                break;
              }
              alignement = "center";
              break;
            }
          }
        }
        string lien = "";
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          string rajoutLien = "";
          if (getUrlLien() != null) {
            rajoutLien = getRajoutLienMultiple(getData()[i], getUrlLien()[l], getUrlLienAffiche()[l]);
          }
          l++;
          string lienAutre = "";
          if (isGroupe()) {
            for (int g = 0; g < (getLibeEntete()).Length - 1; g++) {
              lienAutre = lienAutre + getLibeEntete()[g] + "=" + getDataDirecte()[i][g] + "&";
            }
            lienAutre = lienAutre + getLibeEntete()[(getLibeEntete()).Length - 1] + "=" + getDataDirecte()[i][(getLibeEntete()).Length - 1] + "&" + getLienFormulaire();
          } else {
            lienAutre = colLien + "=" + valL;
          }
          lien = "<a href='" + getLien()[numeroColonne] + "&" + lienAutre + rajoutLien + "'>";
          apresLien = "</a>";
        }
        bool test = false;
        if (getDataDirecte()[i][j].GetType().getName().compareToIgnoreCase("java.lang.String") == 0) {
          alignement = "left";
        }
        string testsplit = Utilitaire.enleverEspaceDoubleBase(getDataDirecte()[i][j]);
        if (testsplit.contains(",")) {
          string[] testsplits = testsplit.split(",");
          if (Utilitaire.isStringNumeric(testsplits[0]) && Utilitaire.isStringNumeric(testsplits[1])) {
            alignement = "right";
          }
        }
        if (getPourcentage() != null) {
          for (int element = 0; element < (getPourcentage()).Length; element++) {
            if (this.libeEntete[j].Equals(getPourcentage()[element])) {
              test = true;
              temp = temp + "<td width=\"" + getPropEntet()[j] + "%\" align=\"" + alignement + "\">" + lien + Utilitaire.champNull(getDataDirecte()[i][j]) + " (" + Utilitaire.formaterAr(getPourc()[element][i]) + " %)" + apresLien + " </td>";
              break;
            }
          }
        }
        if (!test) {
          if (isColumnToHide(getLibeEntete()[j])) {
            temp = temp + "<td width=\"" + getPropEntet()[j] + "%\" align='center' >" + lien + "- " + apresLien + " </td>";
          } else {
            temp = temp + "<td width=\"" + getPropEntet()[j] + "%\" align=\"" + alignement + "\" >" + lien + Utilitaire.champNull(getDataDirecte()[i][j]) + " " + apresLien + " </td>";
          }
        }
        tempcsv = tempcsv + Utilitaire.cleanCsv(getDataDirecte()[i][j]);
        tempxml = tempxml + "<" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">" + Utilitaire.cleanXmlValue(getDataDirecte()[i][j]) + "</" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">\r\n";
        if (j != nombreColonne - 1) {
          tempcsv = tempcsv + ";";
        }
      }
      temp = temp + "</tr>";
      tempcsv = tempcsv + "\r\n";
      tempxml = tempxml + "</row>\r\n";
    }
    temp = temp + "</tbody>\n</table>\n</div>";
    setHtml(temp);
    setExpcsv(tempcsv);
    setExpxml(tempxml);
  }
  public virtual void makeHtmlRecap() {
    string temp = "";
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return;
    }
    temp = temp + "<div class=\"recap-container d-flex\">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    nombreColonne = (getDataDirecte()[0]).Length;
    for (int p = 0; p < nombreLigne; p++) {
      for (int j = 0; j < nombreColonne; j++) {
        int nbrColMd = 12 / (nombreColonne - 1);
        if (nbrColMd <= 1) nbrColMd = 1;
        if (nbrColMd >= 12) nbrColMd = 10;
        string classe = "'col-md-" + nbrColMd + " recap p-3'";
        if (getLibeEntete()[j].compareToIgnoreCase("") != 0 && getDataDirecte()[p][j].compareToIgnoreCase("Total") != 0) {
          temp = temp + "<div class=" + classe + ">";
          temp = temp + "<div class=\"recap-header\">" + getLibelleAffiche()[j] + "</div>";
          temp = temp + "<div class='recap-data'>" + Utilitaire.champNull(getDataDirecte()[p][j]) + "</div>";
          temp = temp + "</div>";
        }
      }
    }
    temp = temp + "</div>";
    setHtmlRecap(temp);
  }
  public virtual void makeHtml(bool recap, string recap1, string recap2) {
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return;
    }
    string temp = "";
    string tempcsv = "";
    string tempxml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau>";
    temp = temp + "<div class=\"row\">";
    temp = temp + "<div class=\"row col-md-12\">";
    temp = temp + "<div class=\"box\">";
    temp = temp + "<div class=\"box-header\">";
    temp = temp + "<h3 class=\"box-title\" align=\"center\">" + getTitre() + "</h3>";
    temp = temp + "</div>";
    temp = temp + "<div class=\"box-body table-responsive no-padding\">";
    temp = temp + "<div id=\"selectnonee\">";
    temp = temp + "<table width=\"" + getTailleTableau() + "\" border=\"1\" align=\"center\" cellpadding=\"3\" cellspacing=\"3\" class=\"table table-hover table-bordered\">";
    temp = temp + "<thead>";
    if (recap) {
      temp = temp + "<tr class=\"" + getCssEntete() + "\">";
      temp = temp + "<th></th>";
      temp = temp + "<th></th>";
      temp = temp + "<th></th>";
      temp = temp + "<th></th>";
      temp = temp + "<th></th>";
      temp = temp + "<th>Somme montant</th>";
      temp = temp + "<th>" + recap2 + "</th>";
      temp = temp + "<th>Somme credit</th>";
      temp = temp + "<th>" + recap2 + "</th>";
      temp = temp + "</tr>";
    }
    temp = temp + "<tr class=\"" + getCssEntete() + "\">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    FieldInfo[] listeFields = getListeField();
    nombreColonne = (getDataDirecte()[0]).Length; int i;
    for (i = 0; i < nombreColonne; i++) {
      string alignement = "center";
      string libelle = getLibelleAffiche()[i];
      if (getCritereLienString().compareToIgnoreCase("") != 0) {
        temp = temp + "<th width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\" style=\"background-color:#103a8e\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " style=''>" + libelle + "</a></th>";
      } else {
        temp = temp + "<th width=\"" + getPropEntet()[i] + "%\" align=\"" + alignement + "\" valign=\"top\" style=\"background-color:#103a8e\">" + libelle + "</th>";
      }
      tempcsv = tempcsv + Utilitaire.cleanCsv(getLibelleAffiche()[i]);
      if (i != nombreColonne - 1) {
        tempcsv = tempcsv + ";";
      }
    }
    tempcsv = tempcsv + "\r\n";
    temp = temp + "</tr>";
    temp = temp + "</thead>";
    temp = temp + "<tbody>";
    for (i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr onmouseover=\"this.style.backgroundColor='#EAEAEA'\" onmouseout=\"this.style.backgroundColor=''\">";
      tempxml = tempxml + "<row>";
      int nombreLien = 0, j = 0, l = 0;
      for (j = 0; j < nombreColonne; j++) {
        string alignement = "left";
        if (listeFields != null) {
          for (int k = 0; k < listeFields.Length; k++) {
            if (listeFields[k].getName().compareToIgnoreCase(getLibeEntete()[j]) == 0) {
              if (listeFields[k].getType().getSimpleName().compareToIgnoreCase("String") == 0) {
                alignement = "left"; break;
              }
              if (listeFields[k].getType().getSimpleName().compareToIgnoreCase("Double") == 0) {
                alignement = "right";
                break;
              }
              alignement = "center";
              break;
            }
          }
        }
        string lien = "";
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          string rajoutLien = "";
          if (getUrlLien() != null) {
            rajoutLien = getRajoutLienMultiple(getData()[i], getUrlLien()[l], getUrlLienAffiche()[l]);
          }
          l++;
          lien = "<a href='" + getLien()[numeroColonne] + "&" + colLien + "=" + valL + rajoutLien + "'>";
          apresLien = "</a>";
        }
        bool test = false;
        if (getDataDirecte()[i][j].GetType().getName().compareToIgnoreCase("java.lang.String") == 0) {
          alignement = "left";
        }
        string testsplit = Utilitaire.enleverEspaceDoubleBase(getDataDirecte()[i][j]);
        if (testsplit.contains(",")) {
          string[] testsplits = testsplit.split(",");
          if (Utilitaire.isStringNumeric(testsplits[0]) && Utilitaire.isStringNumeric(testsplits[1])) {
            alignement = "right";
          }
        }
        if (getPourcentage() != null) {
          for (int element = 0; element < (getPourcentage()).Length; element++) {
            if (this.libeEntete[j].Equals(getPourcentage()[element])) {
              test = true;
              temp = temp + "<td width=\"" + getPropEntet()[j] + "%\" align=\"" + alignement + "\">" + lien + Utilitaire.champNull(getDataDirecte()[i][j]) + " (" + Utilitaire.formaterAr(getPourc()[element][i]) + " %)" + apresLien + " </td>";
              break;
            }
          }
        }
        if (!test)
        {
          if (isColumnToHide(getLibeEntete()[j])) {
            temp = temp + "<td width=\"" + getPropEntet()[j] + "%\" align='center' >" + lien + "-" + apresLien + " </td>";
          } else {
            temp = temp + "<td width=\"" + getPropEntet()[j] + "%\" align=\"" + alignement + "\" >" + lien + Utilitaire.champNull(getDataDirecte()[i][j]) + apresLien + " </td>";
          }
        }
        tempcsv = tempcsv + Utilitaire.cleanCsv(getDataDirecte()[i][j]);
        tempxml = tempxml + "<" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">" + Utilitaire.cleanXmlValue(getDataDirecte()[i][j]) + "</" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">\r\n";
        if (j != nombreColonne - 1) {
          tempcsv = tempcsv + ";";
        }
      }
      temp = temp + "</tr>";
      tempcsv = tempcsv + "\r\n";
      tempxml = tempxml + "</row>\r\n";
    }
    temp = temp + "</tbody>";
    tempxml = tempxml + "</tableau>\r\n";
    temp = temp + "</table>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    setHtml(temp);
    setExpcsv(tempcsv);
    setExpxml(tempxml);
  }
  public virtual void makeHtmlPDF() {
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return;
    }
    string temp = "";
    temp = temp + "<table align='center' border='1'>";
    temp = temp + "<thead>";
    temp = temp + "<tr>";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    nombreColonne = (getDataDirecte()[0]).Length; int i;
    for (i = 0; i < nombreColonne; i++) {
      temp = temp + "<th style=\"font-size:9px\">" + getLibelleAffiche()[i] + "</th>";
    }
    temp = temp + "</tr>";
    temp = temp + "</thead>";
    temp = temp + "<tbody>";
    for (i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr>";
      int nombreLien = 0, j = 0;
      for (j = 0; j < nombreColonne; j++) {
        string lien = "";
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          lien = "";
          apresLien = "";
        }
        bool test = false;
        if (getPourcentage() != null) {
          for (int element = 0; element < (getPourcentage()).Length; element++) {
            if (this.libeEntete[j].Equals(getPourcentage()[element])) {
              test = true;
              temp = temp + "<td align='center' style=\"font-size:9px\">" + lien + getDataDirecte()[i][j] + " (" + Utilitaire.formaterAr(getPourc()[element][i]) + " %)" + apresLien + " </td>";
              break;
            }
          }
        }
        if (!test)
        {
          temp = temp + "<td align='center' style=\"font-size:9px\">" + lien + getDataDirecte()[i][j] + apresLien + " </td>";
        }
      }
      temp = temp + "</tr>";
    }
    temp = temp + "</tbody>";
    temp = temp + "</table>";
    setHtml(temp);
  }
  public virtual void makeHtmlPDF(bool recap, string v1, string v2) {
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return;
    }
    string temp = "";
    temp = temp + "<table align='center' border='1'>";
    temp = temp + "<thead>";
    if (recap) {
      Console.WriteLine("******** MISY RECAP");
      temp = temp + "<tr>";
      temp = temp + "<th></th>";
      temp = temp + "<th></th>";
      temp = temp + "<th></th>";
      temp = temp + "<th></th>";
      temp = temp + "<th></th>";
      temp = temp + "<th>Somme montant</th>";
      temp = temp + "<th>" + v1 + "</th>";
      temp = temp + "<th>Somme credit</th>";
      temp = temp + "<th>" + v2 + "</th>";
      temp = temp + "</tr>";
    }
    temp = temp + "<tr>";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    nombreColonne = (getDataDirecte()[0]).Length; int i;
    for (i = 0; i < nombreColonne; i++) {
      temp = temp + "<th style=\"font-size:9px\">" + getLibelleAffiche()[i] + "</th>";
    }
    temp = temp + "</tr>";
    temp = temp + "</thead>";
    temp = temp + "<tbody>";
    for (i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr>";
      int nombreLien = 0, j = 0;
      for (j = 0; j < nombreColonne; j++) {
        string lien = "";
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          lien = "";
          apresLien = "";
        }
        bool test = false;
        if (getPourcentage() != null) {
          for (int element = 0; element < (getPourcentage()).Length; element++) {
            if (this.libeEntete[j].Equals(getPourcentage()[element])) {
              test = true;
              temp = temp + "<td align='center' style=\"font-size:9px\">" + lien + getDataDirecte()[i][j] + " (" + Utilitaire.formaterAr(getPourc()[element][i]) + " %)" + apresLien + " </td>";
              break;
            }
          }
        }
        if (!test)
        {
          temp = temp + "<td align='center' style=\"font-size:9px\">" + lien + getDataDirecte()[i][j] + apresLien + " </td>";
        }
      }
      temp = temp + "</tr>";
    }
    temp = temp + "</tbody>";
    temp = temp + "</table>";
    setHtml(temp);
  }
  public virtual string getRajoutLienMultiple(ClassMAPTable e, string lien, string lienAffiche) {
    string retour = "";
    if (lien != null || lien.compareTo("") != 0) {
      string[] g = Utilitaire.split(lien, "-");
      string[] affiche = Utilitaire.split(lienAffiche, "-");
      FieldInfo[] lf = getListeField();
      for (int i = 0; i < g.Length; i++) {
        string valeur = e.getValInsert(g[i]);
        for (int k = 0; k < lf.Length; k++) {
          if (lf[k].getName().compareTo(g[i]) == 0) {
            if (lf[k].getType().getSimpleName().compareToIgnoreCase("Date") == 0) {
              valeur = Utilitaire.convertDatyFormtoRealDatyFormat(valeur);
            }
            break;
          }
        }
        if (lienAffiche != null) {
          retour = retour + "&" + affiche[i] + "=" + valeur;
        } else {
          retour = retour + "&" + g[i] + "=" + valeur;
        }
      }
    }
    return retour;
  }
  public virtual void transformerDataString() {
    object valeurC = null;
    this.dataDirecte = JArrays.newMatrix<string>((getData()).Length, (getLibeEntete()).Length);
    for (int i = 0; i < (getData()).Length; i++) {
      int j = 0;
      for (j = 0; j < (getLibeEntete()).Length; j++) {
        BeanChamp c = ListeColonneTable.getChamp(this.data[i], getLibeEntete()[j]);
        valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getLibeEntete()[j]);
        if (valeurC == null && c == null) {
          this.dataDirecte[i][j] = "";
        }
        else if (valeurC != null && c == null) {
          this.dataDirecte[i][j] = JString.valueOf(valeurC);
          if (JNumbers.isNumber(valeurC)) this.dataDirecte[i][j] = Utilitaire.formaterAr(JString.valueOf(valeurC));
        } else if (c.getTypeJava().compareToIgnoreCase("double") == 0) {
          this.dataDirecte[i][j] = Utilitaire.formaterAr(JString.valueOf(valeurC));
        } else if (c.getTypeJava().compareToIgnoreCase("java.sql.Date") == 0) {
          this.dataDirecte[i][j] = Utilitaire.formatterDaty((Date)valeurC);
        } else {
          this.dataDirecte[i][j] = JString.valueOf(valeurC);
        }
      }
    }
  }
  public virtual string[] getLibeEntete() {
    return this.libeEntete;
  }
  public virtual string getXmlTag(int j) {
    return Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j);
  }
  public static string getXmlTag(string[] libeEntete, string[] libelleAffiche, int j) {
    return Utilitaire.getXmlTag(libeEntete, libelleAffiche, j);
  }
  public static string cleanXmlValue(string s) {
    return Utilitaire.cleanXmlValue(s);
  }
  public virtual void setLibeEntete(string[] libeEntete) {
    this.libeEntete = libeEntete;
  }
  public virtual void setData(ClassMAPTable[] data) {
    this.data = data;
  }
  public virtual ClassMAPTable[] getData() {
    return this.data;
  }
  public virtual void setCssEntete(string cssEntete) {
    this.cssEntete = cssEntete;
  }
  public virtual string getCssEntete() {
    return this.cssEntete;
  }
  public virtual void setCssTableau(string cssTableau) {
    this.cssTableau = cssTableau;
  }
  public virtual string getCssTableau() {
    return this.cssTableau;
  }
  public virtual void setHtml(string html) {
    this.html = html;
  }
  public virtual string getHtml() {
    return (getHtmlTemplate() == null) ? "<h2 class='no-data-msg' style='margin-left:0' >Aucune donn&eacute;e disponible</h2>" : getHtmlTemplate();
  }
  public virtual string getHtmlAvecOrdre() {
    if (this.html == null || this.html.compareToIgnoreCase("") == 0) {
      makeHtmlAvecOrdre();
    }
    return this.html;
  }
  public virtual string getHtmlPDF() {
    makeHtmlPDF();
    return this.html;
  }
  public virtual string getHtmlPDF(bool recap, string v1, string v2) {
    makeHtml(recap, v1, v2);
    return this.html;
  }
  public virtual void setTitre(string titre) {
    this.titre = titre;
  }
  public virtual string getTitre() {
    return this.titre;
  }
  public virtual void setPropEntet(int[] propEntet) {
    this.propEntet = propEntet;
  }
  public virtual int[] getPropEntet() {
    if (this.propEntet == null) {
      int[] ret = new int[(getLibeEntete()).Length];
      for (int i = 0; i < ret.Length; i++) {
        ret[i] = 100 / ret.Length;
      }
      return ret;
    }
    return this.propEntet;
  }
  public virtual void setTailleTableau(string tailleTableau) {
    this.tailleTableau = tailleTableau;
  }
  public virtual string getTailleTableau() {
    return this.tailleTableau;
  }
  public virtual void setLibelleAffiche(string[] libelleAffiche) {
    this.libelleAffiche = libelleAffiche;
  }
  public virtual string[] getLibelleAffiche() {
    if (getLibeEntete() == null) {
      return (this.libelleAffiche == null) ? new string[0] : this.libelleAffiche;
    }
    int len = (getLibeEntete()).Length;
    string[] result = new string[len];
    Dictionary<object, object> enteteAnnotation = getLibelleEnteteAAffiche();
    for (int i = 0; i < len; i++) {
      string col = getLibeEntete()[i];
      string lib = null;
      if (this.libelleAffiche != null && i < this.libelleAffiche.Length && this.libelleAffiche[i] != null && !this.libelleAffiche[i].trim().isEmpty()) {
        lib = this.libelleAffiche[i];
      }
      else if (getLibelle_champ() != null && col != null && getValFromMapIgnoreCase(getLibelle_champ(), col) != null) {
        lib = getValFromMapIgnoreCase(getLibelle_champ(), col);
      }
      else if (enteteAnnotation != null && col != null && getValFromMapIgnoreCase(enteteAnnotation, col) != null) {
        lib = getValFromMapIgnoreCase(enteteAnnotation, col);
      }
      else {
        lib = col;
      }
      if (lib != null && getUserEJB() != null) {
        result[i] = getUserEJB().getTraduction(lib);
      } else {
        result[i] = lib;
      }
    }
    return result;
  }
  private string getValFromMapIgnoreCase<K, V>(IDictionary<K, V> map, string key) {
    if (map == null || key == null) return null;
    object val = map.get(key);
    if (val != null) {
      string s = JString.valueOf(val);
      if (!s.trim().isEmpty()) return s;
    }
    foreach (object k in map.keySet()) {
      if (k != null && key.equalsIgnoreCase(JString.valueOf(k))) {
        object v = map.get(k);
        if (v != null) {
          string s = JString.valueOf(v);
          if (!s.trim().isEmpty()) return s;
        }
      }
    }
    return null;
  }
  public virtual void setDataDirecte(string[][] dataDirecte) {
    this.dataDirecte = dataDirecte;
  }
  public virtual string[][] getDataDirecte() {
    return this.dataDirecte;
  }
  public virtual void setLien(string[] lien) {
    this.lien = lien;
  }
  public virtual string[] getLien() {
    return this.lien;
  }
  public virtual string[] getUrlLien() {
    return this.urlLien;
  }
  public virtual void setUrlLien(string[] listeLien) {
    this.urlLien = listeLien;
  }
  public virtual void setColonneLien(string[] colonneLien) {
    this.colonneLien = colonneLien;
  }
  public virtual string[] getColonneLien() {
    return this.colonneLien;
  }
  public virtual void setModelePage(string modelePage) {
    this.modelePage = modelePage;
  }
  public virtual string getModelePage() {
    return this.modelePage;
  }
  public virtual void setAttLien(string[] attLien) {
    this.attLien = attLien;
  }
  public virtual string[] getAttLien() {
    return this.attLien;
  }
  public virtual void setValeurLien(string[] valeurLien) {
    this.valeurLien = valeurLien;
  }
  public virtual string[] getValeurLien() {
    return this.valeurLien;
  }
  public virtual string getExpxml() {
    if (this.expxml == null) {
      return "";
    }
    if (this.expxml.startsWith("null")) {
      return this.expxml.substring(4).trim();
    }
    return this.expxml;
  }
  public virtual void setExpxml(string s) {
    this.expxml = s;
  }
  public virtual string getExpcsv() {
    return this.expcsv;
  }
  public virtual void setExpcsv(string s) {
    this.expcsv = s;
  }
  public static string cleanCsv(string s) {
    return Utilitaire.cleanCsv(s);
  }
  public virtual string getExppdf() {
    return this.exppdf;
  }
  public virtual void setExppdf(string s) {
    this.exppdf = s;
  }
  public virtual void makeHtmlWithRadioButton() {
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return;
    }
    string temp = "";
    temp = temp + "<div class=\"col-md-12 nopadding \"><div class=\" box table-box mb-5 \" style=\"border-bottom-left-radius: 8px !important;border-bottom-right-radius: 8px !important;\"><div class=\"box-body table-responsive no-padding\">";
    temp = temp + "<div id=\"divchck\">";
    temp = temp + "<table width=" + getTailleTableau() + " border=0 align=center cellpadding=3 cellspacing=3 class=" + getCssTableau() + ">";
    temp = temp + "<thead>";
    temp = temp + "<tr class=" + getCssEntete() + ">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    nombreColonne = (getDataDirecte()[0]).Length;
    temp = temp + "<th class='contenuetable' align=center valign=top></th>"; int i;
    for (i = 0; i < nombreColonne; i++) {
      temp = temp + "<th class='contenuetable' width=" + getPropEntet()[i] + "% align=center valign=top>" + getLibelleAffiche()[i] + "</th>";
    }
    temp = temp + "</tr>";
    temp = temp + "</thead>";
    temp = temp + "<tbody>";
    for (i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr onmouseover=this.style.backgroundColor='#EAEAEA' onmouseout=\"this.style.backgroundColor=''\">";
      temp = temp + "<td align=center>";
      if (this.data[i].getValColLibelle() != null && this.data[i].getValColLibelle().compareToIgnoreCase("") != 0) {
        string temps = this.data[i].getValColLibelle();
        if (temps != null && temps.contains("'")) {
          temps = temps.replaceAll("'", "&apos;");
        }
        if (temps != null && temps.contains("\"")) {
          temps = temps.replaceAll("\"", " ");
        }
        temp = temp + "<input type='radio' value='" + getDataDirecte()[i][0] + ";" + temps + "' name='choix' onMouseDown='getChoix()' id='choix' class='radio'/>";
      } else {
        temp = temp + "<input type='radio' value='" + getDataDirecte()[i][0] + ";" + getDataDirecte()[i][0] + "' name='choix' onMouseDown='getChoix()' id='choix' class='radio'/>";
      }
      temp = temp + "</td>";
      int nombreLien = 0;
      for (int j = 0; j < nombreColonne; j++) {
        string lien = "";
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          lien = "<a href='" + getLien()[numeroColonne] + "&" + colLien + "=" + valL + "'>";
          apresLien = "</a>";
        }
        string alignement = "left";
        if (getDataDirecte()[i][j].GetType().getName().compareToIgnoreCase("java.lang.String") == 0) {
          alignement = "left";
        }
        string testsplit = Utilitaire.enleverEspaceDoubleBase(getDataDirecte()[i][j]);
        if (testsplit.contains(",")) {
          string[] testsplits = testsplit.split(",");
          if (Utilitaire.isStringNumeric(testsplits[0]) && Utilitaire.isStringNumeric(testsplits[1])) {
            alignement = "right";
          }
        }
        if (j == 1) {
          temp = temp + "<td width=" + getPropEntet()[j] + "% align=" + alignement + ">" + getDataDirecte()[i][j] + "</td>";
        } else {
          temp = temp + "<td width=" + getPropEntet()[j] + "% align=" + alignement + ">" + lien + getDataDirecte()[i][j] + apresLien + "</td>";
        }
      }
      temp = temp + "</tr>";
    }
    temp = temp + "</tbody>";
    temp = temp + "</table>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    setHtml(temp);
  }
  public virtual void makeHtmlWithRadioButtonTemplate() {
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return;
    }
    string temp = "";
    temp = temp + "<div class=\"\">";
    temp = temp + "<div class=\"row col-md-12\">";
    temp = temp + "<div class=\"box box-solid\" style=\";\">";
    temp = temp + "<div>";
    temp = temp + "<div class=\"row\">";
    temp = temp + "<div class=\"col-md-6\">";
    temp = temp + "<h3 class=\"box-title cardtitle fontinter\" align=\"left\">" + getTitre() + " <span style=\"color: #686868;font-size: 18px;font-weight: 400;font-family: 'Inter', sans-serif;\"></span></h3>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "<div id=\"divchck\">";
    temp = temp + "<table width=" + getTailleTableau() + " border=0 align=center cellpadding=3 cellspacing=3 class=\"table table-hover table-striped\">";
    temp = temp + "<tr class=\"" + getCssEntete() + "\">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    nombreColonne = (getDataDirecte()[0]).Length;
    temp = temp + "<td valign=top class='contenuetable' style=\"background-color:" + constante.ConstanteAffichage.couleurPrimaireTemplate + "\"></td>"; int i;
    for (i = 0; i < nombreColonne; i++) {
      temp = temp + "<td width=" + getPropEntet()[i] + "% valign=top class='contenuetable' style=\"background-color:" + constante.ConstanteAffichage.couleurPrimaireTemplate + ((getLibeEntete()[i].compareToIgnoreCase("etatlib") == 0) ? ";text-align:center" : "") + "\">" + getLibelleAffiche()[i] + "</td>";
    }
    temp = temp + "</tr>";
    for (i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr style=\"height:45px;background-color:#ffffff\" onmouseover=this.style.backgroundColor='#EAEAEA' onmouseout=\"this.style.backgroundColor=''\">";
      temp = temp + "<td style=\"vertical-align: middle;\" align=center>";
      if (this.data[i].getValColLibelle() != null && this.data[i].getValColLibelle().compareToIgnoreCase("") != 0) {
        string temps = this.data[i].getValColLibelle();
        if (temps != null && temps.contains("'")) {
          temps = temps.replaceAll("'", "&apos;");
        }
        if (temps != null && temps.contains("\"")) {
          temps = temps.replaceAll("\"", " ");
        }
        temp = temp + "<input type='radio' value='" + getDataDirecte()[i][0] + ";" + temps + "' name='choix' onMouseDown='getChoix()' id='choix' class='radio'/>";
      } else {
        temp = temp + "<input type='radio' value='" + getDataDirecte()[i][0] + ";" + getDataDirecte()[i][0] + "' name='choix' onMouseDown='getChoix()' id='choix' class='radio'/>";
      }
      temp = temp + "</td>";
      int nombreLien = 0;
      for (int j = 0; j < nombreColonne; j++) {
        string lien = "";
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          lien = "<a href='" + getLien()[numeroColonne] + "&" + colLien + "=" + valL + "'>";
          apresLien = "</a>";
        }
        string alignement = "left";
        if (getDataDirecte()[i][j].GetType().getName().compareToIgnoreCase("java.lang.String") == 0) {
          alignement = "left";
        }
        string testsplit = Utilitaire.enleverEspaceDoubleBase(getDataDirecte()[i][j]);
        if (testsplit.contains(",")) {
          string[] testsplits = testsplit.split(",");
          if (Utilitaire.isStringNumeric(testsplits[0]) && Utilitaire.isStringNumeric(testsplits[1])) {
            alignement = "right";
          }
        }
        if (j == 1) {
          temp = temp + "<td class='contenuetable' style=\"vertical-align: middle;\" width=" + getPropEntet()[j] + "% align=" + alignement + ">" + getDataDirecte()[i][j] + "</td>";
        } else {
          temp = temp + "<td class='contenuetable' style=\"vertical-align: middle;\" width=" + getPropEntet()[j] + "% align=" + alignement + ">" + lien + getDataDirecte()[i][j] + apresLien + "</td>";
        }
      }
      temp = temp + "</tr>";
    }
    temp = temp + "</table>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    setHtml(temp);
  }
  public virtual void makeHtmlWithRadioButtonNew() {
    string temp = "";
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return;
    }
    temp = temp + "<div class=\"result p-3 mt-3 \">";
    string tempcsv = "";
    string tempxml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau>";
    temp = temp + "<div class=\"export-container mb-1\"><div class=\"btn btn-export \" onclick=\"exprt()\">\n                    <i class=\"fas fa-file-export\"></i> Exporter\n                </div>";
    temp = temp + "<div id='destinationDiv'></div></div>";
    temp = temp + "<div class=\"table-result\">";
    temp = temp + "<table width=\"" + getTailleTableau() + "\" border=\"0\" align=\"center\" cellpadding=\"3\" cellspacing=\"3\" class=\"table table-sortable \">";
    temp = temp + "<thead>";
    temp = temp + "<tr class=\"table-header\">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    temp = temp + "<th align=center></td>";
    FieldInfo[] listeFields = getListeField();
    nombreColonne = (getDataDirecte()[0]).Length; int i;
    for (i = 0; i < nombreColonne; i++) {
      string ordre = "";
      string colonneOrdre = "";
      string[] @params = getCritereLienString().split("&");
      if (@params.Length > 0) {
        for (int j = 0; j < @params.Length; j++) {
          if (@params[j].contains("ordre"))
            ordre = ((@params[j].split("=")).Length > 1) ? @params[j].split("=")[1] : "";
          if (@params[j].contains("colonne")) {
            colonneOrdre = ((@params[j].split("=")).Length > 1) ? @params[j].split("=")[1] : "";
          }
        }
      }
      string alignement = "";
      string libelle = getLibelleAffiche()[i];
      if (getCritereLienString().compareToIgnoreCase("") != 0) {
        if (getColGroupe() != null && getColGroupe().contains(getLibeEntete()[i])) {
          string str = "";
          if (ordre.compareToIgnoreCase("asc") == 0 && colonneOrdre.compareToIgnoreCase(getLibeEntete()[i]) == 0) {
            str = "<th  align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "&darr;<span class=\"fleche-asc-desc\">&uarr;</span> m-1</a></th>";
          }
          else if (ordre.compareToIgnoreCase("desc") == 0 && colonneOrdre.compareToIgnoreCase(getLibeEntete()[i]) == 0) {
            str = "<th  align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "<span class=\"fleche-asc-desc\">&darr;</span>&uarr; m-1</a></th>";
          } else {
            str = "<th  align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "&darr;&uarr; m-1</a></th>";
          }
          temp = temp + str;
        }
        string entete = "";
        if (ordre.compareToIgnoreCase("asc") == 0 && colonneOrdre.compareToIgnoreCase(getLibeEntete()[i]) == 0) {
          entete = "<th  align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "&darr;<span class=\"fleche-asc-desc\">&uarr;</span></a></th>";
        }
        else if (ordre.compareToIgnoreCase("desc") == 0 && colonneOrdre.compareToIgnoreCase(getLibeEntete()[i]) == 0) {
          entete = "<th  align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "<span class=\"fleche-asc-desc\">&darr;</span>&uarr;</a></th>";
        } else {
          entete = "<th  align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "&darr;&uarr;</a></th>";
        }
        temp = temp + entete;
      } else {
        if (getColGroupe() != null && getColGroupe().contains(getLibeEntete()[i])) {
          temp = temp + "<th align=\"" + alignement + "\" valign=\"top\">" + libelle + " m-1</th>";
        }
        temp = temp + "<th  align=\"" + alignement + "\" valign=\"top\">" + libelle + "</th>";
      }
      tempcsv = tempcsv + Utilitaire.cleanCsv(getLibelleAffiche()[i]);
      if (i != nombreColonne - 1) {
        tempcsv = tempcsv + ";";
      }
    }
    tempcsv = tempcsv + "\r\n";
    temp = temp + "</tr>";
    temp = temp + "</thead>";
    temp = temp + "<tbody>\n";
    for (i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr onmouseover=\"this.style.backgroundColor='#EAEAEA'\" onmouseout=\"this.style.backgroundColor=''\">";
      temp = temp + "<td align=center>";
      if (this.data[i].getValColLibelle() != null && this.data[i].getValColLibelle().compareToIgnoreCase("") != 0) {
        string temps = this.data[i].getValColLibelle();
        if (temps != null && temps.contains("'")) {
          temps = temps.replaceAll("'", "&apos;");
        }
        if (temps != null && temps.contains("\"")) {
          temps = temps.replaceAll("\"", " ");
        }
        temp = temp + "<input type='radio' value='" + getDataDirecte()[i][0] + ";" + temps + "' name='choix' onMouseDown='getChoix()' id='choix' class='radio'/>";
      } else {
        temp = temp + "<input type='radio' value='" + getDataDirecte()[i][0] + ";" + getDataDirecte()[i][0] + "' name='choix' onMouseDown='getChoix()' id='choix' class='radio'/>";
      }
      temp = temp + "</td>";
      tempxml = tempxml + "<row>";
      int nombreLien = 0, j = 0, l = 0;
      for (j = 0; j < nombreColonne; j++) {
        string alignement = "left";
        if (listeFields != null) {
          for (int k = 0; k < listeFields.Length; k++) {
            if (listeFields[k].getName().compareToIgnoreCase(getLibeEntete()[j]) == 0) {
              if (listeFields[k].getType().getSimpleName().compareToIgnoreCase("String") == 0) {
                alignement = "left"; break;
              }
              if (listeFields[k].getType().getSimpleName().compareToIgnoreCase("Double") == 0) {
                alignement = "right";
                break;
              }
              alignement = "center";
              break;
            }
          }
        }
        string lien = "";
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          string rajoutLien = "";
          if (getUrlLien() != null) {
            rajoutLien = getRajoutLienMultiple(getData()[i], getUrlLien()[l], getUrlLienAffiche()[l]);
          }
          l++;
          string lienAutre = "";
          if (isGroupe()) {
            for (int g = 0; g < (getLibeEntete()).Length - 1; g++) {
              lienAutre = lienAutre + getLibeEntete()[g] + "=" + getDataDirecte()[i][g] + "&";
            }
            lienAutre = lienAutre + getLibeEntete()[(getLibeEntete()).Length - 1] + "=" + getDataDirecte()[i][(getLibeEntete()).Length - 1] + "&" + getLienFormulaire();
          } else {
            lienAutre = colLien + "=" + valL;
          }
          lien = "<a href='" + getLien()[numeroColonne] + "&" + lienAutre + rajoutLien + "'>";
          apresLien = "</a>";
        }
        bool test = false;
        if (getDataDirecte()[i][j].GetType().getName().compareToIgnoreCase("java.lang.String") == 0) {
          alignement = "left";
        }
        string testsplit = Utilitaire.enleverEspaceDoubleBase(getDataDirecte()[i][j]);
        if (testsplit.contains(",")) {
          string[] testsplits = testsplit.split(",");
          if (Utilitaire.isStringNumeric(testsplits[0]) && Utilitaire.isStringNumeric(testsplits[1])) {
            alignement = "right";
          }
        }
        if (getPourcentage() != null) {
          for (int element = 0; element < (getPourcentage()).Length; element++) {
            if (this.libeEntete[j].Equals(getPourcentage()[element])) {
              test = true;
              temp = temp + "<td width=\"" + getPropEntet()[j] + "%\" align=\"" + alignement + "\">" + lien + Utilitaire.champNull(getDataDirecte()[i][j]) + " (" + Utilitaire.formaterAr(getPourc()[element][i]) + " %)" + apresLien + " </td>";
              break;
            }
          }
        }
        if (!test) {
          if (isColumnToHide(getLibeEntete()[j])) {
            temp = temp + "<td width=\"" + getPropEntet()[j] + "%\" align='center' >" + lien + "- " + apresLien + " </td>";
          } else {
            temp = temp + "<td width=\"" + getPropEntet()[j] + "%\" align=\"" + alignement + "\" >" + lien + Utilitaire.champNull(getDataDirecte()[i][j]) + " " + apresLien + " </td>";
          }
        }
        tempcsv = tempcsv + Utilitaire.cleanCsv(getDataDirecte()[i][j]);
        tempxml = tempxml + "<" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">" + Utilitaire.cleanXmlValue(getDataDirecte()[i][j]) + "</" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">\r\n";
        if (j != nombreColonne - 1) {
          tempcsv = tempcsv + ";";
        }
      }
      temp = temp + "</tr>";
      tempcsv = tempcsv + "\r\n";
      tempxml = tempxml + "</row>\r\n";
    }
    temp = temp + "</tbody>\n</table>\n</div></div>";
    setHtml(temp);
    setExpcsv(tempcsv);
    setExpxml(tempxml);
  }
  public virtual void makeHtmlWithMultipleCheckbox() {
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return;
    }
    string temp = "";
    temp = temp + "<p align=center><strong><u>" + getTitre() + "</u></strong></p>";
    temp = temp + "<div id=\"divchck\" class='table-responsive'>";
    temp = temp + "<table width=" + getTailleTableau() + " border=0 align=center cellpadding=3 cellspacing=3 class=" + getCssTableau() + ">";
    temp = temp + "<tr class=" + getCssEntete() + ">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    nombreColonne = (getDataDirecte()[0]).Length;
    temp = temp + "<td align=center valign=top></td>"; int i;
    for (i = 0; i < nombreColonne; i++) {
      temp = temp + "<td align=center valign=top>" + getLibelleAffiche()[i] + "</td>";
    }
    temp = temp + "</tr>";
    for (i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr onmouseover=this.style.backgroundColor='#EAEAEA' onmouseout=\"this.style.backgroundColor=''\">";
      temp = temp + "<td align=center>";
      if (this.data[i].getValColLibelle() != null && this.data[i].getValColLibelle().compareToIgnoreCase("") != 0) {
        temp = temp + "<input type='checkbox' value='" + getDataDirecte()[i][0] + ";" + this.data[i].getValColLibelle() + "' name='choix' id='choix' class='checkbox'/>";
      } else {
        temp = temp + "<input type='checkbox' value='" + getDataDirecte()[i][0] + ";" + getDataDirecte()[i][0] + "' name='choix' id='choix' class='checkbox'/>";
      }
      temp = temp + "</td>";
      int nombreLien = 0;
      for (int j = 0; j < nombreColonne; j++) {
        string lien = "";
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          lien = "<a href='" + getLien()[numeroColonne] + "&" + colLien + "=" + valL + "'>";
          apresLien = "</a>";
        }
        string alignement = "left";
        if (getDataDirecte()[i][j].GetType().getName().compareToIgnoreCase("java.lang.String") == 0) {
          alignement = "left";
        }
        string testsplit = Utilitaire.enleverEspaceDoubleBase(getDataDirecte()[i][j]);
        if (testsplit.contains(",")) {
          string[] testsplits = testsplit.split(",");
          if (Utilitaire.isStringNumeric(testsplits[0]) && Utilitaire.isStringNumeric(testsplits[1])) {
            alignement = "right";
          }
        }
        if (j == 1) {
          temp = temp + "<td align=" + alignement + ">" + getDataDirecte()[i][j] + "</td>";
        } else {
          temp = temp + "<td align=" + alignement + ">" + lien + getDataDirecte()[i][j] + apresLien + "</td>";
        }
      }
      temp = temp + "</tr>";
    }
    temp = temp + "</table>";
    temp = temp + "</div>";
    temp = temp + "<input class=\"btn btn-success\" type=\"submit\" value=\"Valider\" />";
    setHtml(temp);
  }
  public virtual void makeHtmlWithMultipleCheckboxTous() {
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return;
    }
    string temp = "";
    temp = temp + "<p align=center><strong><u>" + getTitre() + "</u></strong></p>";
    temp = temp + "<div id=\"divchck\">";
    temp = temp + "<table width=" + getTailleTableau() + " border=0 align=center cellpadding=3 cellspacing=3 class=" + getCssTableau() + ">";
    temp = temp + "<tr class=" + getCssEntete() + ">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    nombreColonne = (getDataDirecte()[0]).Length;
    temp = temp + "<td align=center valign=top></td>"; int i;
    for (i = 0; i < nombreColonne; i++) {
      temp = temp + "<td width=" + getPropEntet()[i] + "% align=center valign=top>" + getLibelleAffiche()[i] + "</td>";
    }
    temp = temp + "</tr>";
    temp = temp + "<th align=center valign=top class='contenuetable'><input onclick=\"CocheToutCheckbox(this, 'choix')\" type=\"checkbox\"></th>";
    for (i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr onmouseover=this.style.backgroundColor='#EAEAEA' onmouseout=\"this.style.backgroundColor=''\">";
      temp = temp + "<td align=center>";
      if (this.data[i].getValColLibelle() != null && this.data[i].getValColLibelle().compareToIgnoreCase("") != 0) {
        temp = temp + "<input type='checkbox' value='" + getDataDirecte()[i][0] + ";" + this.data[i].getValColLibelle() + "' name='choix' id='choix' class='checkbox'/>";
      } else {
        temp = temp + "<input type='checkbox' value='" + getDataDirecte()[i][0] + ";" + getDataDirecte()[i][0] + "' name='choix' id='choix' class='checkbox'/>";
      }
      temp = temp + "</td>";
      int nombreLien = 0;
      for (int j = 0; j < nombreColonne; j++) {
        string lien = "";
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          lien = "<a href='" + getLien()[numeroColonne] + "&" + colLien + "=" + valL + "'>";
          apresLien = "</a>";
        }
        string alignement = "left";
        if (getDataDirecte()[i][j].GetType().getName().compareToIgnoreCase("java.lang.String") == 0) {
          alignement = "left";
        }
        string testsplit = Utilitaire.enleverEspaceDoubleBase(getDataDirecte()[i][j]);
        if (testsplit.contains(",")) {
          string[] testsplits = testsplit.split(",");
          if (Utilitaire.isStringNumeric(testsplits[0]) && Utilitaire.isStringNumeric(testsplits[1])) {
            alignement = "right";
          }
        }
        if (j == 1) {
          temp = temp + "<td width=" + getPropEntet()[j] + "% align=" + alignement + "><input type='text' readonly=true style='border:none;text-align:center;' name='idEmp" + i + "' value='" + getDataDirecte()[i][j] + "'></td>";
        } else {
          temp = temp + "<td width=" + getPropEntet()[j] + "% align=" + alignement + ">" + lien + getDataDirecte()[i][j] + apresLien + "</td>";
        }
      }
      temp = temp + "</tr>";
    }
    temp = temp + "</table>";
    temp = temp + "<input class=\"btn btn-success\" type=\"submit\" value=\"Valider\" />";
    temp = temp + "</div>";
    setHtml(temp);
  }
  public virtual void makeHtmlWithMultipleCheckboxRetientChoix(string[] choix) {
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return;
    }
    string temp = "";
    temp = temp + "<p align=center><strong><u>" + getTitre() + "</u></strong></p>";
    temp = temp + "<div id=\"divchck\">";
    temp = temp + "<table width=" + getTailleTableau() + " border=0 align=center cellpadding=3 cellspacing=3 class=" + getCssTableau() + ">";
    temp = temp + "<tr class=" + getCssEntete() + ">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    nombreColonne = (getDataDirecte()[0]).Length;
    temp = temp + "<td align=center valign=top></td>"; int i;
    for (i = 0; i < nombreColonne; i++) {
      temp = temp + "<td width=" + getPropEntet()[i] + "% align=center valign=top>" + getLibelleAffiche()[i] + "</td>";
    }
    temp = temp + "</tr>";
    for (i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr onmouseover=this.style.backgroundColor='#EAEAEA' onmouseout=\"this.style.backgroundColor=''\">";
      temp = temp + "<td align=center>";
      int dansChoix = Utilitaire.estIlDedans(getDataDirecte()[i][0], choix);
      if (this.data[i].getValColLibelle() != null && this.data[i].getValColLibelle().compareToIgnoreCase("") != 0) {
        if (dansChoix != -1) {
          temp = temp + "<input type='checkbox' value='" + getDataDirecte()[i][0] + ";" + this.data[i].getValColLibelle() + "' name='choix' id='choix' class='checkbox' checked/>";
        } else {
          temp = temp + "<input type='checkbox' value='" + getDataDirecte()[i][0] + ";" + this.data[i].getValColLibelle() + "' name='choix' id='choix' class='checkbox'/>";
        }
      } else if (dansChoix != -1) {
        temp = temp + "<input type='checkbox' value='" + getDataDirecte()[i][0] + ";" + getDataDirecte()[i][0] + "' name='choix' id='choix' class='checkbox' checked/>";
      } else {
        temp = temp + "<input type='checkbox' value='" + getDataDirecte()[i][0] + ";" + getDataDirecte()[i][0] + "' name='choix' id='choix' class='checkbox'/>";
      }
      temp = temp + "</td>";
      int nombreLien = 0;
      for (int j = 0; j < nombreColonne; j++) {
        string lien = "";
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          lien = "<a href='" + getLien()[numeroColonne] + "&" + colLien + "=" + valL + "'>";
          apresLien = "</a>";
        }
        string alignement = "left";
        if (getDataDirecte()[i][j].GetType().getName().compareToIgnoreCase("java.lang.String") == 0) {
          alignement = "left";
        }
        string testsplit = Utilitaire.enleverEspaceDoubleBase(getDataDirecte()[i][j]);
        if (testsplit.contains(",")) {
          string[] testsplits = testsplit.split(",");
          if (Utilitaire.isStringNumeric(testsplits[0]) && Utilitaire.isStringNumeric(testsplits[1])) {
            alignement = "right";
          }
        }
        if (j == 1) {
          temp = temp + "<td width=" + getPropEntet()[j] + "% align=" + alignement + "><input type='text' readonly=true style='border:none;text-align:center;' name='idEmp" + i + "' value='" + getDataDirecte()[i][j] + "'></td>";
        } else {
          temp = temp + "<td width=" + getPropEntet()[j] + "% align=" + alignement + ">" + lien + getDataDirecte()[i][j] + apresLien + "</td>";
        }
      }
      temp = temp + "</tr>";
    }
    temp = temp + "</table>";
    temp = temp + "<input class=\"btn btn-success\" type=\"submit\" value=\"Valider\" />";
    temp = temp + "</div>";
    setHtml(temp);
  }
  public virtual void makeHtmlWithMultipleCheckboxRetientChoixTous(string[] choix) {
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return;
    }
    string temp = "";
    temp = temp + "<p align=center><strong><u>" + getTitre() + "</u></strong></p>";
    temp = temp + "<div id=\"divchck\">";
    temp = temp + "<table width=" + getTailleTableau() + " border=0 align=center cellpadding=3 cellspacing=3 class=" + getCssTableau() + ">";
    temp = temp + "<tr class=" + getCssEntete() + ">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    nombreColonne = (getDataDirecte()[0]).Length;
    temp = temp + "<td align=center valign=top></td>"; int i;
    for (i = 0; i < nombreColonne; i++) {
      temp = temp + "<td width=" + getPropEntet()[i] + "% align=center valign=top>" + getLibelleAffiche()[i] + "</td>";
    }
    temp = temp + "</tr>";
    temp = temp + "<th align=center valign=top class='contenuetable'><input onclick=\"CocheToutCheckbox(this, 'id')\" type=\"checkbox\"></th>";
    for (i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr onmouseover=this.style.backgroundColor='#EAEAEA' onmouseout=\"this.style.backgroundColor=''\">";
      temp = temp + "<td align=center>";
      int dansChoix = Utilitaire.estIlDedans(getDataDirecte()[i][0], choix);
      if (this.data[i].getValColLibelle() != null && this.data[i].getValColLibelle().compareToIgnoreCase("") != 0) {
        if (dansChoix != -1) {
          temp = temp + "<input type='checkbox' value='" + getDataDirecte()[i][0] + ";" + this.data[i].getValColLibelle() + "' name='choix' id='choix' class='checkbox' checked/>";
        } else {
          temp = temp + "<input type='checkbox' value='" + getDataDirecte()[i][0] + ";" + this.data[i].getValColLibelle() + "' name='choix' id='choix' class='checkbox'/>";
        }
      } else if (dansChoix != -1) {
        temp = temp + "<input type='checkbox' value='" + getDataDirecte()[i][0] + ";" + getDataDirecte()[i][0] + "' name='choix' id='choix' class='checkbox' checked/>";
      } else {
        temp = temp + "<input type='checkbox' value='" + getDataDirecte()[i][0] + ";" + getDataDirecte()[i][0] + "' name='choix' id='choix' class='checkbox'/>";
      }
      temp = temp + "</td>";
      int nombreLien = 0;
      for (int j = 0; j < nombreColonne; j++) {
        string lien = "";
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          lien = "<a href='" + getLien()[numeroColonne] + "&" + colLien + "=" + valL + "'>";
          apresLien = "</a>";
        }
        string alignement = "left";
        if (getDataDirecte()[i][j].GetType().getName().compareToIgnoreCase("java.lang.String") == 0) {
          alignement = "left";
        }
        string testsplit = Utilitaire.enleverEspaceDoubleBase(getDataDirecte()[i][j]);
        if (testsplit.contains(",")) {
          string[] testsplits = testsplit.split(",");
          if (Utilitaire.isStringNumeric(testsplits[0]) && Utilitaire.isStringNumeric(testsplits[1])) {
            alignement = "right";
          }
        }
        if (j == 1) {
          temp = temp + "<td width=" + getPropEntet()[j] + "% align=" + alignement + "><input type='text' readonly=true style='border:none;text-align:center;' name='idEmp" + i + "' value='" + getDataDirecte()[i][j] + "'></td>";
        } else {
          temp = temp + "<td width=" + getPropEntet()[j] + "% align=" + alignement + ">" + lien + getDataDirecte()[i][j] + apresLien + "</td>";
        }
      }
      temp = temp + "</tr>";
    }
    temp = temp + "</table>";
    temp = temp + "<input class=\"btn btn-success\" type=\"submit\" value=\"Valider\" />";
    temp = temp + "</div>";
    setHtml(temp);
  }
  public virtual string getHtmlWithRadioButton() {
    makeHtmlWithRadioButton();
    return this.html;
  }
  public virtual string getHtmlWithRadioButtonTemplate() {
    makeHtmlWithRadioButtonTemplate();
    return this.html;
  }
  public virtual string getHtmlWithRadioButtonNew() {
    makeHtmlWithRadioButtonNew();
    return this.html;
  }
  public virtual string getHtmlWithMultipleCheckbox() {
    makeHtmlWithMultipleCheckbox();
    return this.html;
  }
  public virtual string getHtmlWithMultipleCheckboxRetientChoix(string choix) {
    if (choix != null && choix.compareTo("") != 0) {
      string[] listeChoix = choix.split(";");
      makeHtmlWithMultipleCheckboxRetientChoix(listeChoix);
    } else {
      makeHtmlWithMultipleCheckbox();
    }
    return this.html;
  }
  public virtual string getHtmlWithMultipleCheckboxRetientChoixTous(string choix) {
    if (choix != null && choix.compareTo("") != 0) {
      string[] listeChoix = choix.split(";");
      makeHtmlWithMultipleCheckboxRetientChoixTous(listeChoix);
    } else {
      makeHtmlWithMultipleCheckboxTous();
    }
    return this.html;
  }
  public virtual void setPourc(double[][] pourc) {
    this.pourc = pourc;
  }
  public virtual double[][] getPourc() {
    return this.pourc;
  }
  public virtual void setPourcentage(string[] pourcentage) {
    this.pourcentage = pourcentage;
  }
  public virtual string[] getPourcentage() {
    return this.pourcentage;
  }
  public virtual void makeHtmlWithCheckbox() {
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      setExpxml("<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau></tableau>\r\n");
      return;
    }
    string temp = "";
    string tempcsv = "";
    string tempxml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau>";
    bool dataTableApjActive = (isDataTableApjEnabled() && !getIsRecap());
    temp = temp + "<div class='col-md-12 nopadding'" + (dataTableApjActive ? " data-apj-filter-root" : "") + ">";
    temp = temp + "<div class='box table-box' >";
    temp = temp + "<div class='box-body table-responsive no-padding'>";
    temp = temp + "<div class='scroll-table-container' id=\"selectnonee\">";
    temp = temp + "<table width=" + getTailleTableau() + " border=0 align=center cellpadding=3 cellspacing=3 class='table table-hover table-striped' style='font-size: 14px;'" + (!getIsRecap() ? "id='table-apj'" : "") + (dataTableApjActive ? " data-apj-filter-table" : "") + ">";
    temp = temp + "<thead>";
    temp = temp + "<tr class=" + getCssEntete() + ">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    nombreColonne = (getDataDirecte()[0]).Length;
    temp = temp + "<th align=center valign=top class='contenuetable'><input onclick=\"CocheToutCheckbox(this, 'ids')\" type=\"checkbox\"></th>";
    string filterColumnAttribute = dataTableApjActive ? " data-apj-filter-column" : "";
    for (int i = 0; i < nombreColonne; i++) {
      if (getCritereLienString().compareToIgnoreCase("") != 0) {
        temp = temp + "<th" + filterColumnAttribute + " width=" + getPropEntet()[i] + "% align=center valign=top class='contenuetable'>" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + ">" + getLibelleAffiche()[i] + "</a></th>";
      } else {
        temp = temp + "<th" + filterColumnAttribute + " width=" + getPropEntet()[i] + "% align=center valign=top class='contenuetable'>" + getLibelleAffiche()[i] + "</th>";
      }
      tempcsv = tempcsv + Utilitaire.cleanCsv(getLibelleAffiche()[i]);
      if (i != nombreColonne - 1) {
        tempcsv = tempcsv + ";";
      }
    }
    temp = temp + "</tr>";
    tempcsv = tempcsv + "\r\n";
    tempxml = tempxml + "\r\n";
    temp = temp + "</thead>";
    temp = temp + makeHtmlWithCheckboxSansEntete();
    tempxml = tempxml + "</tableau>\r\n";
    temp = temp + "</table>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "<div class='box-footer'>";
    if (isAfficheBouttondevalider()) {
      temp = temp + "<input id='acte' type='hidden' name='acte' value='update'/> ";
      temp = temp + "<button type='button' name='Submit2' class='btn btn-apj-secondary pull-left' style='margin-left: 25px;' onClick=\"document.getElementById('acte').value='detacher'; document.getElementById('formmultiple').submit();\">D&eacute;tacher</button> ";
      temp = temp + "<button type='button' name='Submit2' class='btn btn-apj-secondary pull-left' style='margin-left: 25px;' onClick=\"document.getElementById('acte').value='valider'; document.getElementById('formmultiple').submit();\">Viser</button> ";
    } else {
      if (getNameBoutton2().compareTo("") != 0) {
        temp = temp + "<button type='submit' name='Submit2' class='btn btn-primary pull-right' style='margin-right: 8px;' onClick=\"acte.value='" + getNameActe2() + "'\">" + getNameBoutton2() + "</button> ";
      }
      if (isValdierMultiple() && getNameActe().equalsIgnoreCase("attacher")) temp = temp + "<button type='submit' name='Submit2' class='btn btn-secondary pull-right' style='margin-right: 8px;' onClick=\"acte.value='validerMultiple'\">" + getNameBoutton() + "</button> ";
      if (isValdierMultiple() && !getNameActe().equalsIgnoreCase("attacher")) temp = temp + "<button type='submit' name='Submit2' class='btn btn-secondary pull-right' style='margin-right: 8px;' onClick=\"acte.value='" + getNameActe() + "'\">" + getNameBoutton() + "</button> ";
    }
    if (getBoutons() != null) {
      string[] boutons = getBoutons();
      string[] boutonsActe = getBoutonsActe();
      string[] boutonsClass = getBoutonsClass();
      for (int j = 0; j < boutons.Length; j++) {
        string name = (boutons[j] != null) ? boutons[j] : "";
        string acte = "";
        string classBtn = "btn btn-secondary pull-right";
        if (boutonsActe != null && j < boutonsActe.Length && boutonsActe[j] != null) {
          acte = boutonsActe[j];
        }
        if (boutonsClass != null && j < boutonsClass.Length && boutonsClass[j] != null) {
          classBtn = boutonsClass[j];
        }
        temp = temp + "<button type='submit' name='Submit2' class='" + classBtn + "' style='margin-right: 8px;' onClick=\"acte.value='" + acte + "'\">" + name + "</button> ";
      }
    }
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    if (dataTableApjActive) {
      temp = temp + getHtmlDataTableApj();
      temp = temp + getJsDataTableApj();
    }
    temp = temp + "<div class='col-xs-12'>";
    temp = temp + "</div>";
    setHtml(temp);
    setExpcsv(tempcsv);
    string contenuXml = Utilitaire.champNull(getExpxml());
    if (contenuXml.contains("<row>")) {
      if (!contenuXml.contains("<?xml")) {
        setExpxml("<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau>\r\n" + contenuXml + "</tableau>\r\n");
      } else {
        if (!contenuXml.contains("</tableau>")) {
          contenuXml = contenuXml + "</tableau>\r\n";
        }
        setExpxml(contenuXml);
      }
    } else {
      setExpxml(tempxml);
    }
  }
  public virtual string makeHtmlWithCheckboxSansEntete() {
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return "";
    }
    string temp = "";
    string tempcsv = "";
    string tempxml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau>";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    FieldInfo[] listeFields = getListeField();
    nombreColonne = (getDataDirecte()[0]).Length;
    temp = temp + "<tbody>";
    string objectId = "";
    for (int i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr onmouseover=this.style.backgroundColor='#EAEAEA' onmouseout=\"this.style.backgroundColor=''\">";
      tempxml = tempxml + "<row>\r\n";
      int nombreLien = 0, j = 0, l = 0;
      temp = temp + "<td align=center><input type='checkbox' value='" + getDataDirecte()[i][0] + "' name='ids' id='checkbox" + i + "'/></td>";
      for (j = 0; j < nombreColonne; j++) {
        string lien = "";
        if (getLienFille() != null && j == 0)
        {
          lien = "<button type='button' class='toggle-button line-661' onclick='toggleRow(this)' id='" + getLienFille() + "' >+</button>";
        }
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          string rajoutLien = "";
          if (getUrlLien() != null) {
            rajoutLien = getRajoutLienMultiple(getData()[i], getUrlLien()[l], getUrlLienAffiche()[l]);
          }
          l++;
          string lienAutre = "";
          if (isGroupe()) {
            for (int g = 0; g < (getLibeEntete()).Length - 1; g++) {
              lienAutre = lienAutre + getLibeEntete()[g] + "=" + getDataDirecte()[i][g] + "&";
            }
            lienAutre = lienAutre + getLibeEntete()[(getLibeEntete()).Length - 1] + "=" + getDataDirecte()[i][(getLibeEntete()).Length - 1] + "&" + getLienFormulaire();
          } else {
            lienAutre = colLien + "=" + valL;
            objectId = valL;
          }
          if (!this._isModalOnClick) { lien = lien + "<a href='" + getLien()[numeroColonne] + "&" + lienAutre + rajoutLien + "'>"; }
          else
          { string lienLeger = getLien()[numeroColonne].replace("module.jsp", "moduleLeger.jsp");
            string lienModal = lienLeger + "&" + lienAutre + rajoutLien;
            lien = lien + "<a href='#'  onclick=ouvrirModal(event,'" + lienModal + "&ismodal=true','modalContent')>"; }
          if (this._isModalOnClick && getColonneModal() != null && (getColonneModal()).Length > 0) {
            for (int k = 0; k < (getColonneModal()).Length; k++) {
              if (!getColonneModal()[k].equalsIgnoreCase(getLibeEntete()[j])) {
                lien = lien + "<a href='" + getLien()[numeroColonne] + "&" + lienAutre + rajoutLien + "'>";
              }
              else {
                string rep = "";
                if (!isGroupe()) rep = lienAutre.split("=")[0];
                string lienLeger = getLien()[numeroColonne].replace("module.jsp", "moduleLeger.jsp");
                string lienModal = lienLeger + "&" + lienAutre + rajoutLien;
                lien = lien + "<a href='#'  onclick=ouvrirModal(event,'" + lienModal + "&ismodal=true','modalContent')>";
              }
            }
          }
          apresLien = "</a>";
        }
        string alignement = "left";
        if (getDataDirecte()[i][j].GetType().getName().compareToIgnoreCase("java.lang.String") == 0) {
          alignement = "left";
        }
        string testsplit = Utilitaire.enleverEspaceDoubleBase(getDataDirecte()[i][j]);
        if (testsplit.contains(",")) {
          string[] testsplits = testsplit.split(",");
          if (Utilitaire.isStringNumeric(testsplits[0]) && Utilitaire.isStringNumeric(testsplits[1])) {
            alignement = "right";
          }
        }
        if (getLibeEntete()[j].compareToIgnoreCase("image") == 0) {
          temp = temp + "<td class='contenuetable' width=\"" + getPropEntet()[j] + "%\" align=\"" + alignement + "\" ><img src=\"/dossier/async/" + Utilitaire.champNull(getDataDirecte()[i][j]) + "\" style=\"width:" + getTailleImage() + "%;\"> </td>";
        } else {
          temp = temp + "<td width=" + getPropEntet()[j] + "% align=" + alignement + " " + ((getLienFille() != null && j == 0) ? "style=\"display:flex;align-items:baseline;gap:4px;\"" : "") + ">" + lien + Utilitaire.champNull(getDataDirecte()[i][j]) + apresLien + " </td>";
        }
        tempcsv = tempcsv + Utilitaire.cleanCsv(getDataDirecte()[i][j]);
        tempxml = tempxml + "<" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">" + Utilitaire.cleanXmlValue(getDataDirecte()[i][j]) + "</" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">\r\n";
        if (j != nombreColonne - 1) {
          tempcsv = tempcsv + ";";
        }
      }
      if (getLienClicDroite() != null && getLienClicDroite().size() > 0) {
        string actionLinksHtml = "";
        ClassMAPTable objCurrent = (getData() != null && i < (getData()).Length) ? getData()[i] : null;
        foreach (KeyValuePair<string, string> lienClic in getLienClicDroite().entrySet()) {
          if (isActionAllowed(objCurrent, lienClic.getKey(), lienClic.getValue())) {
            actionLinksHtml = actionLinksHtml + "        <p><a href=" + (string)lienClic.getValue() + "&" + getColonneLienId(lienClic.getKey()) + "=" + objectId + "><i class=\"fa fa-pencil-square-o\"></i> " + getCleLien(lienClic.getKey()) + " </a></p>\n";
          }
        }
        if (!actionLinksHtml.isEmpty()) {
          temp = temp + "<td style=\"padding: 4px 15px;position: relative;\">\n    <button type=\"button\" class=\"more_info\" id=\"ellipsis1\" style=\"border: none; background: none;\">\n       <i class=\"material-symbols-rounded\" >more_vert</i>\n    </button>    <div id=\"more_action1\" class=\"mode_action\" style=\"display: none;\">\n" + actionLinksHtml + "    </div>\n</td>";
        }
        else {
          temp = temp + "<td style=\"padding: 4px 15px;position: relative;\"></td>";
        }
      }
      temp = temp + "</tr>";
      if (getLienFille() != null)
      {
        temp = temp + "<tr class='collapse' data-apj-filter-detail-row><td class='collapse-container' colspan=12><div id=" + getDataDirecte()[i][0] + "></td>\n            </tr>";
      }
      tempcsv = tempcsv + "\r\n";
      tempxml = tempxml + "</row>\r\n";
    }
    temp = temp + "<input type=\"hidden\" name=\"id\" value=\"" + getIds() + "\">";
    temp = temp + "</tbody>";
    tempxml = tempxml + "</tableau>\r\n";
    setExpcsv(getExpcsv() + tempcsv);
    setExpxml(tempxml);
    return temp;
  }
  public virtual void makeHtmlWithCheckboxNew() {
    string temp = "";
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return;
    }
    temp = temp + "<div class=\"result p-3 mt-3 \">";
    string tempcsv = "";
    string tempxml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau>";
    temp = temp + "<div class=\"export-container mb-1\"><div class=\"btn btn-export \" onclick=\"exprt()\">\n                    <i class=\"fas fa-file-export\"></i> Exporter\n                </div>";
    temp = temp + "<div id='destinationDiv'></div></div>";
    temp = temp + "<div class=\"table-result\">";
    temp = temp + "<table width=\"" + getTailleTableau() + "\" border=\"0\" align=\"center\" cellpadding=\"3\" cellspacing=\"3\" class=\"table table-sortable \">";
    temp = temp + "<thead>";
    temp = temp + "<tr class=\"table-header\">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    temp = temp + "<th align=center valign=top><input onclick=\"CocheToutCheckbox(this, 'id')\" type=\"checkbox\"></th>";
    FieldInfo[] listeFields = getListeField();
    nombreColonne = (getDataDirecte()[0]).Length; int i;
    for (i = 0; i < nombreColonne; i++) {
      string ordre = "";
      string colonneOrdre = "";
      string[] @params = getCritereLienString().split("&");
      if (@params.Length > 0) {
        for (int j = 0; j < @params.Length; j++) {
          if (@params[j].contains("ordre"))
            ordre = ((@params[j].split("=")).Length > 1) ? @params[j].split("=")[1] : "";
          if (@params[j].contains("colonne")) {
            colonneOrdre = ((@params[j].split("=")).Length > 1) ? @params[j].split("=")[1] : "";
          }
        }
      }
      string alignement = "";
      string libelle = getLibelleAffiche()[i];
      if (getCritereLienString().compareToIgnoreCase("") != 0) {
        if (getColGroupe() != null && getColGroupe().contains(getLibeEntete()[i])) {
          string str = "";
          if (ordre.compareToIgnoreCase("asc") == 0 && colonneOrdre.compareToIgnoreCase(getLibeEntete()[i]) == 0) {
            str = "<th  align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "&darr;<span class=\"fleche-asc-desc\">&uarr;</span> m-1</a></th>";
          }
          else if (ordre.compareToIgnoreCase("desc") == 0 && colonneOrdre.compareToIgnoreCase(getLibeEntete()[i]) == 0) {
            str = "<th  align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "<span class=\"fleche-asc-desc\">&darr;</span>&uarr; m-1</a></th>";
          } else {
            str = "<th  align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "&darr;&uarr; m-1</a></th>";
          }
          temp = temp + str;
        }
        string entete = "";
        if (ordre.compareToIgnoreCase("asc") == 0 && colonneOrdre.compareToIgnoreCase(getLibeEntete()[i]) == 0) {
          entete = "<th  align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "&darr;<span class=\"fleche-asc-desc\">&uarr;</span></a></th>";
        }
        else if (ordre.compareToIgnoreCase("desc") == 0 && colonneOrdre.compareToIgnoreCase(getLibeEntete()[i]) == 0) {
          entete = "<th  align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "<span class=\"fleche-asc-desc\">&darr;</span>&uarr;</a></th>";
        } else {
          entete = "<th  align=\"" + alignement + "\" valign=\"top\">" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + " >" + libelle + "&darr;&uarr;</a></th>";
        }
        temp = temp + entete;
      } else {
        if (getColGroupe() != null && getColGroupe().contains(getLibeEntete()[i])) {
          temp = temp + "<th align=\"" + alignement + "\" valign=\"top\">" + libelle + " m-1</th>";
        }
        temp = temp + "<th  align=\"" + alignement + "\" valign=\"top\">" + libelle + "</th>";
      }
      tempcsv = tempcsv + Utilitaire.cleanCsv(getLibelleAffiche()[i]);
      if (i != nombreColonne - 1) {
        tempcsv = tempcsv + ";";
      }
    }
    tempcsv = tempcsv + "\r\n";
    temp = temp + "</tr>";
    temp = temp + "</thead>";
    temp = temp + "<tbody>\n";
    for (i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr onmouseover=\"this.style.backgroundColor='#EAEAEA'\" onmouseout=\"this.style.backgroundColor=''\">";
      temp = temp + "<td align=center><input type='checkbox' value='" + getDataDirecte()[i][0] + "' name='id' id='checkbox" + i + "'/></td>";
      tempxml = tempxml + "<row>";
      int nombreLien = 0, j = 0, l = 0;
      for (j = 0; j < nombreColonne; j++) {
        string alignement = "left";
        if (listeFields != null) {
          for (int k = 0; k < listeFields.Length; k++) {
            if (listeFields[k].getName().compareToIgnoreCase(getLibeEntete()[j]) == 0) {
              if (listeFields[k].getType().getSimpleName().compareToIgnoreCase("String") == 0) {
                alignement = "left"; break;
              }
              if (listeFields[k].getType().getSimpleName().compareToIgnoreCase("Double") == 0) {
                alignement = "right";
                break;
              }
              alignement = "center";
              break;
            }
          }
        }
        string lien = "";
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          string rajoutLien = "";
          if (getUrlLien() != null) {
            rajoutLien = getRajoutLienMultiple(getData()[i], getUrlLien()[l], getUrlLienAffiche()[l]);
          }
          l++;
          string lienAutre = "";
          if (isGroupe()) {
            for (int g = 0; g < (getLibeEntete()).Length - 1; g++) {
              lienAutre = lienAutre + getLibeEntete()[g] + "=" + getDataDirecte()[i][g] + "&";
            }
            lienAutre = lienAutre + getLibeEntete()[(getLibeEntete()).Length - 1] + "=" + getDataDirecte()[i][(getLibeEntete()).Length - 1] + "&" + getLienFormulaire();
          } else {
            lienAutre = colLien + "=" + valL;
          }
          lien = "<a href='" + getLien()[numeroColonne] + "&" + lienAutre + rajoutLien + "'>";
          apresLien = "</a>";
        }
        bool test = false;
        if (getDataDirecte()[i][j].GetType().getName().compareToIgnoreCase("java.lang.String") == 0) {
          alignement = "left";
        }
        string testsplit = Utilitaire.enleverEspaceDoubleBase(getDataDirecte()[i][j]);
        if (testsplit.contains(",")) {
          string[] testsplits = testsplit.split(",");
          if (Utilitaire.isStringNumeric(testsplits[0]) && Utilitaire.isStringNumeric(testsplits[1])) {
            alignement = "right";
          }
        }
        if (getPourcentage() != null) {
          for (int element = 0; element < (getPourcentage()).Length; element++) {
            if (this.libeEntete[j].Equals(getPourcentage()[element])) {
              test = true;
              temp = temp + "<td width=\"" + getPropEntet()[j] + "%\" align=\"" + alignement + "\">" + lien + Utilitaire.champNull(getDataDirecte()[i][j]) + " (" + Utilitaire.formaterAr(getPourc()[element][i]) + " %)" + apresLien + " </td>";
              break;
            }
          }
        }
        if (!test) {
          if (isColumnToHide(getLibeEntete()[j])) {
            temp = temp + "<td width=\"" + getPropEntet()[j] + "%\" align='center' >" + lien + "- " + apresLien + " </td>";
          } else {
            temp = temp + "<td width=\"" + getPropEntet()[j] + "%\" align=\"" + alignement + "\" >" + lien + Utilitaire.champNull(getDataDirecte()[i][j]) + " " + apresLien + " </td>";
          }
        }
        tempcsv = tempcsv + Utilitaire.cleanCsv(getDataDirecte()[i][j]);
        tempxml = tempxml + "<" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">" + Utilitaire.cleanXmlValue(getDataDirecte()[i][j]) + "</" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">\r\n";
        if (j != nombreColonne - 1) {
          tempcsv = tempcsv + ";";
        }
      }
      temp = temp + "</tr>";
      tempcsv = tempcsv + "\r\n";
      tempxml = tempxml + "</row>\r\n";
    }
    temp = temp + "</tbody>\n</table>\n";
    if (isAfficheBouttondevalider()) {
      temp = temp + "<input id='acte' type='hidden' name='acte' value='update'/> ";
      temp = temp + "<button type='button' name='Submit2' class='btn btn-success pull-left' style='margin-left: 25px;' onClick=\"document.getElementById('acte').value='detacher'; document.getElementById('formmultiple').submit();\">D&eacute;tacher</button> ";
      temp = temp + "<button type='button' name='Submit2' class='btn btn-success pull-left' style='margin-left: 25px;' onClick=\"document.getElementById('acte').value='valider'; document.getElementById('formmultiple').submit();\">Viser</button> ";
    } else {
      if (getNameBoutton2().compareTo("") != 0) {
        temp = temp + "<button type='submit' name='Submit2' class='btn btn-danger pull-right' style='margin-right: 25px;' onClick=\"acte.value='" + getNameActe2() + "'\">" + getNameBoutton2() + "</button> ";
      }
      temp = temp + "<button type='submit' name='Submit2' class='btn btn-success pull-right' style='margin-right: 25px;' onClick=\"acte.value='" + getNameActe() + "'\">" + getNameBoutton() + "</button> ";
    }
    temp = temp + "</div></div>";
    setHtml(temp);
    setExpcsv(tempcsv);
    setExpxml(tempxml);
  }
  public virtual void makeHtmlCorrection() {
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return;
    }
    string temp = "";
    string tempcsv = "";
    string tempxml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau>";
    temp = temp + "<div class='row'>";
    temp = temp + "<div class='row col-md-12'>";
    temp = temp + "<div class='box box-warning'>";
    temp = temp + "<div class='box-header'>";
    temp = temp + "<h3 class='box-title' align=center>" + getTitre() + "</h3>";
    temp = temp + "</div>";
    temp = temp + "<div class='box-body table-responsive no-padding'>";
    temp = temp + "<div id=\"selectnonee\">";
    temp = temp + "<table width=" + getTailleTableau() + " border=0 align=center cellpadding=3 cellspacing=3 class='table table-hover table-striped'>";
    temp = temp + "<thead>";
    temp = temp + "<tr class=" + getCssEntete() + ">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    nombreColonne = (getDataDirecte()[0]).Length;
    temp = temp + "<th align=center valign=top class='contenuetable'></th>"; int i;
    for (i = 0; i < nombreColonne; i++) {
      if (getCritereLienString().compareToIgnoreCase("") != 0) {
        temp = temp + "<th width=" + getPropEntet()[i] + "% align=center valign=top class='contenuetable'>" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + ">" + getLibelleAffiche()[i] + "</a></th>";
      } else {
        temp = temp + "<th width=" + getPropEntet()[i] + "% align=center valign=top class='contenuetable'>" + getLibelleAffiche()[i] + "</th>";
      }
      tempcsv = tempcsv + Utilitaire.cleanCsv(getLibelleAffiche()[i]);
      if (i != nombreColonne - 1) {
        tempcsv = tempcsv + ";";
      }
    }
    temp = temp + "</tr>";
    tempcsv = tempcsv + "\r\n";
    tempxml = tempxml + "\r\n";
    temp = temp + "</thead>";
    temp = temp + "<tbody>";
    for (i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr onmouseover=this.style.backgroundColor='#EAEAEA' onmouseout=\"this.style.backgroundColor=''\">";
      tempxml = tempxml + "<row>\r\n";
      int nombreLien = 0, j = 0;
      temp = temp + "<td align=center><input type='checkbox' value='" + getDataDirecte()[i][0] + "' name='id' id='checkbox" + i + "'/></td>";
      for (j = 0; j < nombreColonne; j++) {
        string lien = "";
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          lien = "<a href='" + getLien()[numeroColonne] + "&" + colLien + "=" + valL + "'>";
          apresLien = "</a>";
        }
        string alignement = "left";
        if (getDataDirecte()[i][j].GetType().getName().compareToIgnoreCase("java.lang.String") == 0) {
          alignement = "left";
        }
        string testsplit = Utilitaire.enleverEspaceDoubleBase(getDataDirecte()[i][j]);
        if (testsplit.contains(",")) {
          string[] testsplits = testsplit.split(",");
          if (Utilitaire.isStringNumeric(testsplits[0]) && Utilitaire.isStringNumeric(testsplits[1])) {
            alignement = "right";
          }
        }
        temp = temp + "<td width=" + getPropEntet()[j] + "% align=" + alignement + " >" + lien + getDataDirecte()[i][j] + apresLien + " </td>";
        tempcsv = tempcsv + Utilitaire.cleanCsv(getDataDirecte()[i][j]);
        tempxml = tempxml + "<" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">" + Utilitaire.cleanXmlValue(getDataDirecte()[i][j]) + "</" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">\r\n";
        if (j != nombreColonne - 1) {
          tempcsv = tempcsv + ";";
        }
      }
      temp = temp + "</tr>";
      tempcsv = tempcsv + "\r\n";
      tempxml = tempxml + "</row>\r\n";
    }
    temp = temp + "<input type=\"hidden\" name=\"id\" value=\"" + getIds() + "\">";
    temp = temp + "</tbody>";
    tempxml = tempxml + "</tableau>\r\n";
    temp = temp + "</table>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "<div class='box-footer'>";
    temp = temp + "<input type='hidden' name='acte' value='update'/> ";
    temp = temp + "<button type='submit' name='Submit2' class='btn btn-success pull-right' style='margin-left: 25px;' onClick=\"acte.value='corriger'\">Corriger</button> ";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "<div class='col-xs-12'>";
    temp = temp + "</div>";
    setHtml(temp);
    setExpcsv(tempcsv);
    setExpxml(tempxml);
  }
  public virtual string getHtmlWithCheckbox() {
    if (this.html == null || this.html.compareToIgnoreCase("") == 0) {
      makeHtmlWithCheckbox();
    }
    return appendApjSplitActivation(this.html);
  }
  public virtual string getHtmlWithCheckboxNew() {
    if (this.html == null || this.html.compareToIgnoreCase("") == 0) {
      makeHtmlWithCheckboxNew();
    }
    return this.html;
  }
  public virtual string getHtmlCorrection() {
    if (this.html == null || this.html.compareToIgnoreCase("") == 0) {
      makeHtmlCorrection();
    }
    return this.html;
  }
  public virtual string getHtmlWithCheckboxSelected() {
    setAfficheBouttondevalider(true);
    if (this.html == null || this.html.compareToIgnoreCase("") == 0) {
      makeHtmlWithCheckbox();
    }
    return this.html;
  }
  public virtual void setIds(string ids) {
    this.ids = ids;
  }
  public virtual string getIds() {
    return this.ids;
  }
  private string getNameBoutton() {
    return this.nameBoutton;
  }
  private string getNameActe() {
    return this.nameActe;
  }
  public virtual Dictionary<object, object> getLibelleEnteteAAffiche() {
    construireLibelleEnteteAnnotation();
    return this.libelleEnteteAAffiche;
  }
  public virtual void setLibelleEnteteAAffiche(Dictionary<object, object> libelleEnteteAAffiche) {
    this.libelleEnteteAAffiche = libelleEnteteAAffiche;
    this.libelleEnteteAAfficheAnnotationFait = false;
  }
  private void construireLibelleEnteteAnnotation() {
    if (this.libelleEnteteAAfficheAnnotationFait) {
      return;
    }
    this.libelleEnteteAAfficheAnnotationFait = true;
    try {
      if (getLibeEntete() == null) {
        return;
      }
      if (this.libelleEnteteAAffiche == null) {
        this.libelleEnteteAAffiche = new Dictionary<object, object>();
      }
      ClassMAPTable modele = (getData() != null && (getData()).Length > 0) ? getData()[0] : null;
      FieldInfo[] listF = getListeField();
      if (modele == null && listF != null && listF.Length > 0) {
        try {
          modele = (ClassMAPTable)listF[0].getDeclaringClass().newInstance();
        } catch (Exception e) {
          modele = null;
        }
      }
      if (modele == null && getData() != null && getData().GetType().getComponentType() != null && typeof(ClassMAPTable).isAssignableFrom(getData().GetType().getComponentType())) {
        try {
          Type compClass = getData().GetType().getComponentType();
          if (!compClass.IsAbstract) {
            modele = (ClassMAPTable)compClass.newInstance();
          }
        } catch (Exception e) {
          modele = null;
        }
      }
      if (modele == null && (listF == null || listF.Length == 0) && (getData() == null || getData().GetType().getComponentType() == null)) {
        return;
      }
      for (int i = 0; i < (getLibeEntete()).Length; i++) {
        string col = getLibeEntete()[i];
        if (col != null && getValFromMapIgnoreCase(this.libelleEnteteAAffiche, col) == null) {
          FieldInfo f = null;
          if (modele != null) {
            try {
              f = CGenUtil.getField(modele, col);
            } catch (Exception e) {
              f = null;
            }
          }
          if (f == null && listF != null) {
            for (int j = 0; j < listF.Length; j++) {
              if (listF[j] != null && listF[j].getName().equalsIgnoreCase(col)) {
                f = listF[j];
                break;
              }
            }
          }
          if (f == null && getData() != null && getData().GetType().getComponentType() != null) {
            try {
              Type c = getData().GetType().getComponentType();
              while (c != null && c != typeof(object)) {
                foreach (FieldInfo field in c.getDeclaredFields()) {
                  if (field.getName().equalsIgnoreCase(col)) {
                    f = field;
                    break;
                  }
                }
                if (f != null)
                  break;  c = c.getSuperclass();
              }
            } catch (Exception exception) {}
          }
          if (f != null) {
            LibelleAffichage la = f.getAnnotation<LibelleAffichage>();
            if (la != null && la.value() != null && !la.value().trim().isEmpty())
              this.libelleEnteteAAffiche.put(col, la.value());
          }
        }
      }
    } catch (Exception exception) {}
  }
  public virtual string getHtmlWithCheckboxUpdateMultiple() {
    if (this.html == null || this.html.compareToIgnoreCase("") == 0) {
      makeHtmlWithCheckboxUpdateMultiple();
    }
    return this.html;
  }
  public virtual void makeHtmlWithCheckboxUpdateMultiple() {
    if (getDataDirecte() == null || (getDataDirecte()).Length == 0) {
      return;
    }
    string temp = "";
    string tempcsv = "";
    string tempxml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau>";
    temp = temp + "<div class='row m-0'>";
    temp = temp + "<div class='col-md-12 nopadding '>";
    temp = temp + "<div class='box'>";
    temp = temp + "<div class='box-body table-responsive no-padding'>";
    temp = temp + "<div id=\"selectnonee\">";
    temp = temp + "<table width=" + getTailleTableau() + " border=0 align=center cellpadding=3 cellspacing=3 class='table table-hover table-striped'>";
    temp = temp + "<thead>";
    temp = temp + "<tr class=" + getCssEntete() + ">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getDataDirecte()).Length;
    nombreColonne = (getDataDirecte()[0]).Length;
    temp = temp + "<th align=center valign=top class='contenuetable'><input onclick=\"CocheToutCheckbox(this, 'id')\" type=\"checkbox\"></th>"; int i;
    for (i = 0; i < nombreColonne; i++) {
      if (getCritereLienString().compareToIgnoreCase("") != 0) {
        temp = temp + "<th width=" + getPropEntet()[i] + "% align=center valign=top class='contenuetable'>" + getCritereLienString() + "&triCol=yes&newcol=" + getLibeEntete()[i] + ">" + getLibelleAffiche()[i] + "</a></th>";
      } else {
        temp = temp + "<th width=" + getPropEntet()[i] + "% align=center valign=top class='contenuetable'>" + getLibelleAffiche()[i] + "</th>";
      }
      tempcsv = tempcsv + Utilitaire.cleanCsv(getLibelleAffiche()[i]);
      if (i != nombreColonne - 1) {
        tempcsv = tempcsv + ";";
      }
    }
    temp = temp + "</tr>";
    tempcsv = tempcsv + "\r\n";
    tempxml = tempxml + "\r\n";
    temp = temp + "</thead>";
    temp = temp + "<tbody>";
    for (i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr onmouseover=this.style.backgroundColor='#EAEAEA' onmouseout=\"this.style.backgroundColor=''\">";
      tempxml = tempxml + "<row>\r\n";
      int nombreLien = 0, j = 0, l = 0;
      temp = temp + "<td align=center><input type='checkbox' value='" + i + "' name='ids' id='checkbox" + i + "'/></td>";
      for (j = 0; j < nombreColonne; j++) {
        string lien = "";
        string apresLien = "";
        int numeroColonne = Utilitaire.estIlDedans(getLibeEntete()[j], getColonneLien());
        if (numeroColonne != -1) {
          string colLien = getLibeEntete()[j];
          string valL = getDataDirecte()[i][j];
          if (getAttLien() != null) {
            colLien = getAttLien()[nombreLien];
          }
          if (getValeurLien() != null) {
            object valeurC = CGenUtil.getValeurFieldByMethod(this.data[i], getValeurLien()[nombreLien]);
            valL = JString.valueOf(valeurC);
          }
          nombreLien++;
          string rajoutLien = "";
          if (getUrlLien() != null) {
            rajoutLien = getRajoutLienMultiple(getData()[i], getUrlLien()[l], getUrlLienAffiche()[l]);
          }
          l++;
          lien = "<a href='" + getLien()[numeroColonne] + "&" + colLien + "=" + valL + rajoutLien + "'>";
          apresLien = "</a>";
        }
        string alignement = "left";
        if (getDataDirecte()[i][j].GetType().getName().compareToIgnoreCase("java.lang.String") == 0) alignement = "left";
        string testsplit = Utilitaire.enleverEspaceDoubleBase(getDataDirecte()[i][j]);
        if (testsplit.contains(",")) {
          string[] testsplits = testsplit.split(",");
          if (Utilitaire.isStringNumeric(testsplits[0]) && Utilitaire.isStringNumeric(testsplits[1])) alignement = "right";
        }
        string val = lien + getDataDirecte()[i][j] + apresLien;
        if (!getIds().Equals(getLibeEntete()[j])) {
          temp = temp + getFormu().makeHtmlUpdateTableau(getLibeEntete()[j], val, i);
        } else {
          temp = temp + "<td width=" + getPropEntet()[j] + "% align=" + alignement + " ><input type='hidden' id='" + getLibeEntete()[j] + "_" + i + "' name='" + getLibeEntete()[j] + "_" + i + "' value='" + lien + getDataDirecte()[i][j] + apresLien + "'>" + lien + getDataDirecte()[i][j] + apresLien + "</td>";
        }
        tempcsv = tempcsv + Utilitaire.cleanCsv(getDataDirecte()[i][j]);
        tempxml = tempxml + "<" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">" + Utilitaire.cleanXmlValue(getDataDirecte()[i][j]) + "</" + Utilitaire.getXmlTag(getLibeEntete(), getLibelleAffiche(), j) + ">\r\n";
        if (j != nombreColonne - 1) {
          tempcsv = tempcsv + ";";
        }
      }
      temp = temp + "</tr>";
      tempcsv = tempcsv + "\r\n";
      tempxml = tempxml + "</row>\r\n";
    }
    temp = temp + "<input type=\"hidden\" name=\"id\" value=\"" + getIds() + "\">";
    temp = temp + "</tbody>";
    tempxml = tempxml + "</tableau>\r\n";
    temp = temp + "</table>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "<div class='box-footer' style='padding:12px'>";
    temp = temp + "<button type='submit' name='Submit2' class='btn btn-primary pull-right' style='margin-right: 25px;'>Enregistrer</button> ";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    setHtml(temp);
    setExpcsv(tempcsv);
    setExpxml(tempxml);
  }
  public virtual ValeurEtiquette[][] getValeurEtiquette() {
    return this.valeurEtiquette;
  }
  public virtual void setValeurEtiquette(ValeurEtiquette[][] valeurEtiquette) {
    this.valeurEtiquette = valeurEtiquette;
  }
  public TableauRecherche() {}
    }
}

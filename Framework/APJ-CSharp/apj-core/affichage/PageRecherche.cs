using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using bean;
using JavaCompat;
using utilitaire;
using BeanChamp = bean.Champ;

namespace affichage
{
    public class PageRecherche : Page
    {
  public static string NPP_PARAMETRE = "npp";
  private static int[] NPP_CHOIX = new int[] { 25, 50, 100, 200 };
  private TableauRecherche listeTabDet;
  private string libelleMarker;
  private string[] libelleMarkerListe;
  private ClassMAPTable[] liste;
  private ClassMAPTable critere;
  private string[] colInt;
  private string[] valInt;
  private ResultatEtSomme rs;
  private int numPage = 1;
  private string[] colSomme;
  private string apres;
  private string aWhere = "";
  private string ordre = "";
  private string apresLienPage = "";
  private int npp = 0;
  private int nppParDefautJsp = 0;
  private string[] tableauAffiche;
  private int nbTableauAffiche;
  private bool premier = false;
  private string[] tableauAfficheDefaut;
  private string critereHttp = "";
  private string multipleAwhere = "";
  string nbObject;
  private bool tableauRecapDirecte = false;
  private Carte carte;
  public static int pageSuivante = 2;
  int pageEnRequest = 0;
  private static string PLACEHOLDER_DEBUT_MOBILE = "{";
  private static string PLACEHOLDER_FIN_MOBILE = "}";
  private string formatTitre;
  private string cssBoxExtraMobile;
  private string htmlMobile;
  private string imageDefaut;
  private bool visibleColMobile = true;
  private bool apjSplitEnabled = true;
  public virtual bool isApjSplitEnabled() {
    return this.apjSplitEnabled;
  }
  public virtual void setApjSplitEnabled(bool apjSplitEnabled) {
    this.apjSplitEnabled = apjSplitEnabled;
    if (getTableau() != null) {
      getTableau().setApjSplitEnabled(apjSplitEnabled);
    }
  }
  public virtual string getApjSplitAttributes() {
    return this.apjSplitEnabled ? " data-apj-split-enabled=\"true\"" : "";
  }
  public virtual string getApjSplitHtml() {
    return this.apjSplitEnabled ? ApjSplitView.render() : "";
  }
  public virtual bool isVisibleColMobile() {
    return this.visibleColMobile;
  }
  public virtual void setVisibleColMobile(bool visibleColMobile) {
    this.visibleColMobile = visibleColMobile;
  }
  public virtual string getImageDefaut() {
    return this.imageDefaut;
  }
  public virtual void setImageDefaut(string imageDefaut) {
    this.imageDefaut = imageDefaut;
  }
  public virtual Carte getCarte() {
    return this.carte;
  }
  public virtual void setCarte(Carte carte) {
    this.carte = carte;
  }
  public virtual string getLibelleMarker() {
    return this.libelleMarker;
  }
  public virtual void setLibelleMarker(string libelleMarker) {
    this.libelleMarker = libelleMarker;
  }
  public virtual string[] getLibelleMarkerListe() {
    return this.libelleMarkerListe;
  }
  public virtual void setLibelleMarkerListe(string[] libelleMarkerListe) {
    this.libelleMarkerListe = libelleMarkerListe;
  }
  public virtual string getNbObject() {
    return (this.nbObject == null) ? "" : this.nbObject;
  }
  public virtual void setNbObject(string nbObject) {
    this.nbObject = nbObject;
  }
  public virtual void rajoutLienBasPage(string var, string valeur) {
    setApresLienPage(getApresLienPage() + "&" + var + "=" + valeur);
  }
  public virtual int getPageEnRequest() {
    return this.pageEnRequest;
  }
  public virtual void setPageEnRequest(int pageEnRequest) {
    this.pageEnRequest = pageEnRequest;
  }
  public virtual void setPageEnRequest(string pageEnRequest) {
    this.pageEnRequest = Utilitaire.stringToInt(pageEnRequest);
  }
  public virtual void makePagination() {
    if (getTableau() != null) {
      getTableau().setApjSplitEnabled(this.apjSplitEnabled);
    }
    string lang = JString.valueOf(getReq().getSession().getAttribute("lang"));
    ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(lang));
    int pageCutLow = getNumPage() - 1;
    int pageCutHigh = getNumPage() + 1;
    string retour = "";
    retour = retour + "<nav aria-label=\"Page navigation\" >\r\n<ul class=\"pagination\">\r\n";
    retour = retour + "<li><span class='page-link btn btn-secondary btn-small' ><span class='apj-page-state-label'>Page: </span>" + getNumPage() + "<span class='apj-page-state-separator'> sur </span>" + getNombrePage() + " </span></li>\r\n";
    retour = retour + "<li class=\"page-item" + ((getNumPage() <= 1) ? " disabled" : "") + "\"><a class=\"page-link btn btn-secondary btn-small\" href=" + ((getNumPage() > 1) ? (getLien() + "?but=" + getApres() + "&recap=" + getFormu().getRecapcheck() + "&premier=" + JString.valueOf(getPremier()) + "&numPag=" + JString.valueOf(getNumPage() - 1) + getNppLien() + getApresLienPage() + this.formu.getListeCritereStringCheckbox(this)) : "#") + "><i  class=\"material-symbols-rounded\">chevron_left</i></a></li>\r\n";
    retour = retour + "<li class=\"page-item" + ((getNumPage() >= getNombrePage()) ? " disabled" : "") + "\"><a class=\"page-link btn btn-secondary btn-small\" href=" + ((getNumPage() < getNombrePage()) ? (getLien() + "?but=" + getApres() + "&recap=" + getFormu().getRecapcheck() + "&premier=" + JString.valueOf(getPremier()) + "&numPag=" + JString.valueOf(getNumPage() + 1) + getNppLien() + getApresLienPage() + this.formu.getListeCritereStringCheckbox(this)) : "#") + "><i  class=\"material-symbols-rounded\">chevron_right</i></a></li>\r\n";
    retour = retour + "<li class=\"apj-expand-page-item\"><button type='button' class=\"page-link btn btn-secondary btn-small\" href=\"#\" onclick='expandTable()' ><i class=\" expand-icon material-symbols-rounded\">unfold_more</i></button></li>\r\n";
    retour = retour + "</ul>\r\n</nav>";
    retour = retour + "<script>";
    retour = retour + "function expandTable() {\n    // Toggle la classe .expand sur l'\u00E9l\u00E9ment .box.table-box\n    const tableBox = document.querySelector('.box.table-box');\n    if (tableBox) {\n        tableBox.classList.toggle('expand');\n    }\n\n    // Toggle entre unfold_more et unfold_less sur l'ic\u00F4ne Material Symbols\n    const expandIcon = document.querySelector('.expand-icon');\n    if (expandIcon) {\n        if (expandIcon.textContent.trim() === 'unfold_more') {\n            expandIcon.textContent = 'unfold_less';\n        } else {\n            expandIcon.textContent = 'unfold_more';\n        }\n    }\n}\n";
    retour = retour + "</script>";
    getTableau().setPagination(retour);
    setNbObject((getListe()).Length + " r&eacute;sultats sur " + Utilitaire.formaterSansVirgule(this.rs.getSommeEtNombre()[getNombreColonneSomme()]));
  }
  public virtual string genererScrollInfinie() {
    string retour = "";
    if (getPageEnRequest() >= 2) {
      getTableau().setHtml(getTableau().makeHtmlTemplateSansEntete());
      retour = retour + getTableau().getHtml();
    }
    return retour;
  }
  public virtual string genererScrollInfinieWithCheckBox() {
    string retour = "";
    if (getPageEnRequest() >= 2) {
      getTableau().setHtml(getTableau().makeHtmlWithCheckboxSansEntete());
      retour = retour + getTableau().getHtml();
    }
    return retour;
  }
  public virtual string getScrollinfinieJS() {
    return "<script>\n    let offset = 2;\n    const limit = 50;\n    const nombrePage=" +
      getNombrePage() + ";\n    let isThrottled = false;\n    let hasMoreData = true;\n\n    function loadData() {\n        if (isThrottled || !hasMoreData) return;\n\n        isThrottled = true;\n\n        var lienAleha=\"" +
      getApres() + "\";\n        var filtre=\"" +
      getFormu().getListeCritereStringCheckbox(this) + "\";\n        fetch(\"" +
      getReq().getContextPath() + "/pages/\" + lienAleha + '?numPag=' + offset + '&limit=' + limit + '&npp=" + getValeurNppParametre() + "' + filtre)\n            .then(response => response.text())\n            .then(html => {\n                if (html.trim() === \"\"||nombrePage==1||nombrePage==(offset - 1)) {\n                    hasMoreData = false;\n                } else {\n                    let tableContainer = document.querySelector('#table-apj tbody');\n                    tableContainer.insertAdjacentHTML('beforeend', html);\n                    offset = offset+1;\n                    isThrottled = false;\n                }\n            })\n            .catch(error => console.error('Erreur:', error));\n    }\n\n    document.addEventListener('DOMContentLoaded', function() {\nexpandTable();        const monDiv = document.querySelector('.scroll-table-container#selectnonee');\n        monDiv.addEventListener('scroll', function() {\n            loadData();\n        });\n    });\n\n    window.onscroll = function() {\n        if ((window.innerHeight + window.pageYOffset) >= document.body.offsetHeight - 100) {\n            loadData();\n        }\n    };\n\n</script>";
  }
  public virtual void makeTableauAffiche() {
    string[] temp = new string[getNbTableauAffiche()];
    for (int i = 0; i < temp.Length; i++) {
      temp[i] = getReq().getParameter("colAffiche" + (i + 1));
    }
    setTableauAffiche(Utilitaire.formerTableauGroupe(temp));
  }
  public virtual void preparerDataList(Connection c) {
    this.critere.setNomTable(getBase().getNomTable());
    this.critere.setParamsMultiple(getBase().getParamsMultiple());
    makeCritere();
    if (this.premier == true) {
      this.rs = new ResultatEtSomme();
      this.rs.initialise(getColSomme());
    } else {
      string recap = getReq().getParameter("recap");
      recap = "checked";
      getFormu().setRecapcheck(recap);
      string req = getMultipleAwhere() + getAWhere();
      string motsClesss = getReq().getParameter("motsclesss");
      if (ListeColonneTable.getChamp(getBase(), "motsClesss") != null && motsClesss != null && motsClesss.compareToIgnoreCase("") != 0 && motsClesss.compareToIgnoreCase("null") != 0) {
        req = " and upper(motsclesss) like upper('%" + motsClesss + "%')" + req;
      }
      else {
        req = construireClauseMotsCles(getBase(), getTableauAfficheDefaut(), motsClesss) + req;
      }
      if (getColSomme() == null && getNpp() == 0) {
        object[] donnes = getUtilisateur().getData(this.critere, getColInt(), getValInt(), c, req);
        this.rs = new ResultatEtSomme();
        this.rs.setResultat(donnes);
        double[] nbDonnes = { donnes.Length };
        this.rs.setSommeEtNombre(nbDonnes);
      } else {
        this.rs = getUtilisateur().getDataPage(this.critere, getColInt(), getValInt(), getNumPage(), req, getColSomme(), c, this.npp);
      }
    }  setListe((ClassMAPTable[])this.rs.getResultat());
    for (int i = 0; i < (getListe()).Length; i++) {
      getListe()[i].setNomTable(this.critere.getNomTable());
    }
  }
  public static string construireClauseMotsCles(ClassMAPTable @base, string[] libentete, string motsClesss) {
    if (motsClesss == null || motsClesss.trim().isEmpty() || motsClesss.equalsIgnoreCase("null")) {
      return "";
    }
    string[] colonnesCibles = libentete;
    if ((colonnesCibles == null || colonnesCibles.Length == 0) &&
      @base != null) {
      colonnesCibles = @base.getMotCles();
    }
    List<string> colsValides = new List<string>();
    if (colonnesCibles != null && @base != null) {
      foreach (string col in colonnesCibles) {
        if (col != null && !col.trim().isEmpty()) {
          BeanChamp ch = ListeColonneTable.getChamp(@base, col.trim());
          if (ch != null) {
            colsValides.add(col.trim());
          }
        }
      }
    }
    if (colsValides.isEmpty()) {
      return "";
    }
    StringBuilder sql = new StringBuilder(" and (");
    bool premierTerme = true;
    foreach (string colsValide in colsValides) {
      if (!premierTerme) {
        sql.append(" or ");
      }
      sql.append("upper(").append(colsValide).append(") like upper('%").append(motsClesss).append("%')");
      premierTerme = false;
    }
    sql.append(")");
    return sql.toString();
  }
  public virtual string getOrdre() {
    return this.ordre;
  }
  public virtual void setOrdre(string ordre) {
    this.ordre = ordre;
  }
  public virtual void preparerDataFormu() {
    Connection c = null;
    try {
      c = (new UtilDB()).GetConn();
      this.formu.getAllData(c);
    } catch (Exception ex) {
      throw ex;
    } finally {
      if (c != null) {
        c.close();
      }
    }
  }
  public virtual void setPremier(bool premier) {
    this.premier = premier;
  }
  public virtual bool getPremier() {
    return this.premier;
  }
  public virtual bool isPremier() {
    return this.premier;
  }
  public virtual void preparerData() {
    preparerData((Connection)null);
  }
  public virtual void preparerData(Connection con) {
    Connection c = null;
    bool estOuvert = false;
    if (con != null) {
      c = con;
      estOuvert = true;
    }
    try {
      if (!estOuvert) c = (new UtilDB()).GetConn();
      appliquerNppDepuisRequete();
      setPageEnRequest(getReq().getParameter("numPag"));
      preparerDataList(c);
      if (!getIsGraphe()) this.formu.getAllData(c);
      getReq().getSession().setAttribute("critere", getCritere());
    } catch (Exception ex) {
      throw ex;
    } finally {
      if (c != null && !estOuvert) {
        c.close();
      }
    }
  }
  public virtual void makeCritere() {
    List<string> colIntv = new List<string>();
    List<string> valIntv = new List<string>();
    Champ[] tempChamp = this.formu.getCrtFormu();
    getCritere().setMode("select");
    string temp = "";
    for (int i = 0; i < tempChamp.Length; i++) {
      FieldInfo f = CGenUtil.getField(getBase(), tempChamp[i].getNom());
      Champ champConfigure = this.formu.getChamp(tempChamp[i].getNom());
      bool recherchePrecis = (champConfigure != null && champConfigure.isRecherchePrecis());
      bool isMultiple = tempChamp[i].getEstMultiple();
      if (isMultiple) {
        string[] valeurs = getReq().getParameterValues(tempChamp[i].getNom());
        if (valeurs != null && valeurs.Length > 0 && !valeurs[0].isEmpty())
        {
          bool containsAllWildcard = false;
          foreach (string val in valeurs) {
            if (val != null && val.trim().Equals("%")) {
              containsAllWildcard = true;
              break;
            }
          }
          if (containsAllWildcard) {
            this.multipleAwhere += " AND " + tempChamp[i].getNom() + " LIKE '%'";
          }
          else if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0) {
            this.multipleAwhere += " AND " + tempChamp[i].getNom() + " IN (" + Utilitaire.tabToString(valeurs, "'", ",") + ")";
          } else {
            this.multipleAwhere += " AND " + tempChamp[i].getNom() + " IN (" + Utilitaire.tabToString(valeurs, "", ",") + ")";
          }
        }
      }
      else if (tempChamp[i].getEstIntervalle() == 1) {
        colIntv.add(tempChamp[i].getNom());
        if ((getParamSansNull(tempChamp[i].getNom() + "1") == null || getParamSansNull(tempChamp[i].getNom() + "1").compareToIgnoreCase("") == 0) && getFormu().getChamp(tempChamp[i].getNom() + "1") != null && getFormu().getChamp(tempChamp[i].getNom() + "1").getDefaut() != null && getFormu().getChamp(tempChamp[i].getNom() + "1").getDefaut().compareToIgnoreCase("") != 0) {
          valIntv.add(getFormu().getChamp(tempChamp[i].getNom() + "1").getDefaut());
        } else {
          valIntv.add(getParamSansNull(tempChamp[i].getNom() + "1"));
        }  if ((getParamSansNull(tempChamp[i].getNom() + "2") == null || getParamSansNull(tempChamp[i].getNom() + "2").compareToIgnoreCase("") == 0) && getFormu().getChamp(tempChamp[i].getNom() + "2") != null && getFormu().getChamp(tempChamp[i].getNom() + "2").getDefaut() != null && getFormu().getChamp(tempChamp[i].getNom() + "2").getDefaut().compareToIgnoreCase("") != 0)
        { valIntv.add(getFormu().getChamp(tempChamp[i].getNom() + "2").getDefaut()); }
        else
        { valIntv.add(getParamSansNull(tempChamp[i].getNom() + "2")); }
      } else if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0) {
        if ((getParamSansNull(tempChamp[i].getNom()) == null || getParamSansNull(tempChamp[i].getNom()).compareToIgnoreCase("") == 0) && getFormu().getChamp(tempChamp[i].getNom()) != null && getFormu().getChamp(tempChamp[i].getNom()).getDefaut() != null && getFormu().getChamp(tempChamp[i].getNom()).getDefaut().compareToIgnoreCase("") != 0) {
          CGenUtil.setValChamp(getCritere(), f, getFormu().getChamp(tempChamp[i].getNom()).getValeur());
          if (recherchePrecis) {
            getCritere().addAttributRecherchePrecis(f.getName());
          }
        }
        else {
          string valeurChamp = getReq().getParameter(Utilitaire.remplacerUnderscore(tempChamp[i].getNom()));
          if (valeurChamp != null && valeurChamp.compareTo("") != 0) {
            CGenUtil.setValChamp(getCritere(), f, getParamSansNull(tempChamp[i].getNom()));
            if (recherchePrecis) {
              getCritere().addAttributRecherchePrecis(f.getName());
            }
          }
        }
      } else if (!f.getType().getName().contains("Date") || (getParamSansNull(tempChamp[i].getNom()) != null && getParamSansNull(tempChamp[i].getNom()).compareToIgnoreCase("") != 0)) {
        string operateur = " like ";
        if (recherchePrecis) {
          operateur = " = ";
        }
        if ((getParamSansNull(tempChamp[i].getNom()) == null || getParamSansNull(tempChamp[i].getNom()).compareToIgnoreCase("") == 0) && getFormu().getChamp(tempChamp[i].getNom()) != null && getFormu().getChamp(tempChamp[i].getNom()).getDefaut() != null && getFormu().getChamp(tempChamp[i].getNom()).getDefaut().compareToIgnoreCase("") != 0) {
          this.aWhere += " and " + f.getName() + operateur + "'" + Utilitaire.getValeurNonNull(getFormu().getChamp(tempChamp[i].getNom()).getValeur()) + "'";
        } else {
          this.aWhere += " and " + f.getName() + operateur + "'" + Utilitaire.getValeurNonNull(getParamSansNull(tempChamp[i].getNom())) + "'";
        }
      }
      if (getParamSansNull(tempChamp[i].getNom()) != null && getParamSansNull(tempChamp[i].getNom()).compareToIgnoreCase("") != 0)
      {
        this.critereHttp += "&" + f.getName() + "=" + getParamSansNull(tempChamp[i].getNom());
      }
    }
    this.colInt = new string[colIntv.size()];
    colIntv.copyInto((object[])this.colInt);
    this.valInt = new string[valIntv.size()];
    valIntv.copyInto((object[])this.valInt);
    if (getReq().getParameter("triCol") != null) {
      this.formu.getChamp("colonne").setValeur(getReq().getParameter("newcol"));
      if (getReq().getParameter("ordre").compareToIgnoreCase("") == 0) {
        this.formu.getChamp("ordre").setValeur("asc");
        setOrdre(" order by " + getReq().getParameter("newcol") + " asc ");
      } else if (getReq().getParameter("ordre").compareToIgnoreCase("desc") == 0) {
        this.formu.getChamp("ordre").setValeur("asc");
        setOrdre(" order by " + getReq().getParameter("newcol") + " asc ");
      } else {
        this.formu.getChamp("ordre").setValeur("desc");
        setOrdre(" order by " + getReq().getParameter("newcol") + " desc ");
      }
    }
    if (this.formu.getChamp("colonne").getValeur() != null && this.formu.getChamp("ordre").getValeur().compareToIgnoreCase("-") != 0 && this.formu.getChamp("colonne").getValeur().compareToIgnoreCase("") != 0) {
      setOrdre(" order by " + this.formu.getChamp("colonne").getValeur() + " " + this.formu.getChamp("ordre").getValeur());
    }
    this.aWhere += getOrdre();
    if (getReq().getParameter("etat_table") != null) {
      this.formu.setCurrentEtat(getReq().getParameter("etat_table"));
    }
  }
  public virtual void creerObjetPage(string[] libEntete) {
    getValeurFormulaire();
    preparerData();
    makeTableauRecap();
    string critereLienTab = "<a href=" + getLien() + "?but=" + getApres() + "&numPag=1" + getNppLien() + getApresLienPage() + this.formu.getListeCritereString() + "";
    ClassMAPTable crt = getCritere();
    FieldInfo[] listF = crt.GetType().getDeclaredFields();
    setTableau(new TableauRecherche(getListe(), libEntete, critereLienTab, listF));
    makePagination();
  }
  public virtual void creerObjetPage(ClassMAPTable[] liste, string[] libEntete) {
    setListe(liste);
    creerObjetPage(libEntete);
  }
  public virtual void creerObjetPage(string[] libEnteteDefaut, string[] colSom) {
    setColSomme(colSom);
    getValeurFormulaire();
    preparerData();
    makeTableauRecap();
    string critereLienTab = "<a href=" + getLien() + "?but=" + getApres() + "&numPag=1" + getNppLien() + getApresLienPage() + this.formu.getListeCritereString();
    ClassMAPTable crt = getCritere();
    FieldInfo[] listF = crt.GetType().getDeclaredFields();
    string[] enteteAuto = getTableauAffiche();
    if (getTableauAffiche() == null) {
      setTableau(new TableauRecherche(getListe(), libEnteteDefaut, critereLienTab, listF));
    } else {
      setTableau(new TableauRecherche(getListe(), enteteAuto, critereLienTab, listF));
    }
    getTableau().setUserEJB(getUtilisateur());
    makePagination();
    Carte cr = Carte.newInstance(
        getListe(),
        getLibelleMarker(),
        getLibelleMarkerListe());
    setCarte(cr);
  }
  public virtual void creerObjetPage(string[] libEnteteDefaut, string[] colSom, Connection c) {
    setColSomme(colSom);
    getValeurFormulaire();
    preparerData(c);
    makeTableauRecap();
    string critereLienTab = "<a href=" + getLien() + "?but=" + getApres() + "&numPag=1" + getNppLien() + getApresLienPage() + this.formu.getListeCritereString();
    ClassMAPTable crt = getCritere();
    FieldInfo[] listF = crt.GetType().getDeclaredFields();
    string[] enteteAuto = getTableauAffiche();
    if (getTableauAffiche() == null) {
      setTableau(new TableauRecherche(getListe(), libEnteteDefaut, critereLienTab, listF));
    } else {
      setTableau(new TableauRecherche(getListe(), libEnteteDefaut, critereLienTab, listF));
    }
    getTableau().setUserEJB(getUtilisateur());
    makePagination();
    Carte cr = Carte.newInstance(
        getListe(),
        getLibelleMarker(),
        getLibelleMarkerListe());
    setCarte(cr);
  }
  public PageRecherche(ClassMAPTable o, HttpServletRequest req, string[] vrt, string[] listInterval, int nbRange, string[] tabAff, int nbAff, bool premier) {
    this.premier = premier;
    setBase(o);
    setCritere((ClassMAPTable)JClass.forName(o.getClassName()).newInstance());
    setReq(req);
    if (getReq().getParameter("premier") != null && getReq().getParameter("premier").compareToIgnoreCase("") != 0) {
      setPremier(JBoolean.valueOf(getReq().getParameter("premier")));
    }
    this.formu = new Formulaire();
    this.formu.setObjet(getBase());
    this.formu.makeChampFormu(vrt, listInterval, nbRange);
    setNbTableauAffiche(nbAff);
    setTableauAfficheDefaut(tabAff);
    makeTableauAffiche();
    this.formu.makeChampTableauAffiche(getNbTableauAffiche(), tabAff);
    if (req != null &&
      req.getSession().getAttribute("lang") != null) {
      this.formu.lang = JString.valueOf(req.getSession().getAttribute("lang"));
    }
  }
  public PageRecherche(ClassMAPTable o, HttpServletRequest req, string[] vrt, string[] listInterval, int nbRange, string[] tabAff, int nbAff) {
    setBase(o);
    setCritere((ClassMAPTable)JClass.forName(o.getClassName()).newInstance());
    setReq(req);
    if (getReq().getParameter("premier") != null && getReq().getParameter("premier").compareToIgnoreCase("") != 0) {
      setPremier(JBoolean.valueOf(getReq().getParameter("premier")));
    }
    this.formu = new Formulaire();
    if (req != null && req.getParameter("motsclesss") != null && req.getParameter("motsclesss").compareToIgnoreCase("") != 0) {
      this.formu.setReqqq(req);
    }
    this.formu.setObjet(getBase());
    this.formu.makeChampFormu(vrt, listInterval, 4);
    setNbTableauAffiche(nbAff);
    setTableauAfficheDefaut(tabAff);
    makeTableauAffiche();
    this.formu.makeChampTableauAffiche(getNbTableauAffiche(), tabAff);
    if (req != null &&
      req.getSession().getAttribute("lang") != null) {
      this.formu.lang = JString.valueOf(req.getSession().getAttribute("lang"));
    }
  }
  public PageRecherche() {}
  public PageRecherche(ClassMAPTable o, HttpServletRequest req, string[] vrt, string[] listInterval, int nbRange) {
    setBase(o);
    setCritere((ClassMAPTable)JClass.forName(o.getClassName()).newInstance());
    setReq(req);
    if (getReq().getParameter("premier") != null && getReq().getParameter("premier").compareToIgnoreCase("") != 0) {
      setPremier(JBoolean.valueOf(getReq().getParameter("premier")));
    }
    this.formu = new Formulaire();
    this.formu.setObjet(getBase());
    this.formu.makeChampFormu(vrt, listInterval, nbRange);
  }
  public virtual ClassMAPTable[] getListe() {
    return this.liste;
  }
  public virtual void setListe(ClassMAPTable[] liste) {
    this.liste = liste;
  }
  public virtual void setListeTabDet(TableauRecherche listeTabDet) {
    this.listeTabDet = listeTabDet;
  }
  public virtual TableauRecherche getListeTabDet() {
    return this.listeTabDet;
  }
  public virtual void setCritere(ClassMAPTable critere) {
    this.critere = critere;
  }
  public virtual ClassMAPTable getCritere() {
    return this.critere;
  }
  public virtual void setColInt(string[] colInt) {
    this.colInt = colInt;
  }
  public virtual string[] getColInt() {
    return this.colInt;
  }
  public virtual void setValInt(string[] valInt) {
    this.valInt = valInt;
  }
  public virtual string[] getValInt() {
    return this.valInt;
  }
  public override void makeHtml() {}
  public virtual void setRs(ResultatEtSomme rs) {
    this.rs = rs;
  }
  public virtual ResultatEtSomme getRs() {
    return this.rs;
  }
  public virtual void setNumPage(int numPage) {
    this.numPage = numPage;
  }
  public virtual int getNumPage() {
    int temp = 1;
    string tempS = getParamSansNull("numPag");
    if (tempS == null || tempS.compareToIgnoreCase("") == 0) {
      return this.numPage;
    }
    temp = Utilitaire.stringToInt(tempS);
    if (temp > 0) {
      return temp;
    }
    return this.numPage;
  }
  public virtual void setColSomme(string[] colSomme) {
    this.colSomme = colSomme;
  }
  public virtual string[] getColSomme() {
    return this.colSomme;
  }
  public virtual void setDataDirecte(string[] entete, double[] data) {
    string lang = JString.valueOf(getReq().getSession().getAttribute("lang"));
    ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(lang));
    string[][] d = JArrays.newMatrix<string>(1, data.Length);
    for (int i = 0; i < data.Length; i++) {
      d[0][i] = Utilitaire.formaterAr(data[i]);
    }
    TableauRecherche t = new TableauRecherche(d, entete);
    t.setTitre(RB.getString("recapitulation"));
    t.setIsRecap(true);
    setTableauRecap(t);
    this.tableauRecapDirecte = true;
  }
  public virtual void makeTableauRecap() {
    if (this.tableauRecapDirecte && getTableauRecap() != null) {
      return;
    }
    string lang = JString.valueOf(getReq().getSession().getAttribute("lang"));
    ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(lang));
    string[][] data = (string[][])null;
    string[] entete = null;
    int nbColSomme = 0;
    if (getColSomme() != null) {
      nbColSomme = (getColSomme()).Length;
    }
    entete = new string[nbColSomme + 2];
    data = JArrays.newMatrix<string>(1, entete.Length);
    entete[0] = "";
    data[0][0] = RB.getString("total");
    entete[1] = RB.getString("nombre");
    data[0][1] = Utilitaire.formaterSansVirgule(this.rs.getSommeEtNombre()[nbColSomme]);
    for (int i = 0; i < nbColSomme; i++) {
      data[0][i + 2] = Utilitaire.formaterAr(JString.valueOf(this.rs.getSommeEtNombre()[i]));
      entete[i + 2] = RB.getString("sommede") + " " + JString.valueOf(getColSomme()[i]);
    }
    TableauRecherche t = new TableauRecherche(data, entete);
    t.setTitre(RB.getString("recapitulation"));
    t.setIsRecap(true);
    setTableauRecap(t);
  }
  public virtual int getNombrePage() {
    return Utilitaire.calculNbPage(this.rs.getSommeEtNombre()[getNombreColonneSomme()], getNpp());
  }
  public virtual int getNombreColonneSomme() {
    int nbColSomme = 0;
    if (getColSomme() != null) {
      nbColSomme = (getColSomme()).Length;
    }
    return nbColSomme;
  }
  public virtual string getBasPage() {
    return getBasPageTemplate();
  }
  public virtual string getDownloadFormTemplate() {
    string lang = JString.valueOf(getReq().getSession().getAttribute("lang"));
    ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(lang));
    string contextPath = getReq().getContextPath();
    string tab = "";
    string tab1 = "";
    try {
      tab = getTableau().getHtml();
      tab1 = getTableau().getHtmlPDF();
    } catch (Exception e) {
      e.printStackTrace();
    }
    string awhere = " AND " + CGenUtil.makeWhere(getBase()) + CGenUtil.makeWhereIntervalle(this.colInt, this.valInt) + getAWhere().replace('"', '\'');
    string temp = "";
    temp = temp + "<div class='row'>";
    temp = temp + "<div class='col-md-12 d-flex gap-2 toggle-button-export-container' style='margin-bottom: 25px;'>";
    temp = temp + "<label class=\"toggle-button-export export-card col-md-4\">\n         <input type=\"radio\" name=\"ext\" value=\"xls\">\n            <div class=\"checkbox\">\n                <span class=\"checkmark\"><i class=\"material-symbols-rounded\">check</i></span>\n             </div>\n             <div class=\"d-flex\">\n                 <img  src='" + contextPath + "/assets/img/excel file.png' alt='CSV'>                 <h5 class='Body14pxSemiBold'>Format .xls</h5>                 <p class='Body12pxRegular'>Compatible avec Microsoft Excel et autres tableurs.</p>             </div>\n      </label>";
    temp = temp + "<label class=\"toggle-button-export export-card col-md-4\">\n         <input type=\"radio\" name=\"ext\" value=\"csv\">\n            <div class=\"checkbox\">\n                <span class=\"checkmark\"><i class=\"material-symbols-rounded\">check</i></span></span>\n             </div>\n             <div class=\"d-flex\">\n                 <img  src='" + contextPath + "/assets/img/csv file.png' alt='CSV'>                 <h5 class='Body14pxSemiBold'>Format .csv</h5>                 <p class='Body12pxRegular'>Parfait pour l&#x27importation dans des bases de donn&eacute;es.</p>             </div>\n      </label>";
    temp = temp + "<label class=\"toggle-button-export export-card col-md-4\">\n         <input type=\"radio\" name=\"ext\" value=\"xml\">\n            <div class=\"checkbox\">\n                <span class=\"checkmark\"><i class=\"material-symbols-rounded\">check</i></span></span>\n             </div>\n             <div class=\"d-flex\">\n                 <img  src='" + contextPath + "/assets/img/xml file.png' alt='CSV'>                 <h5 class='Body14pxSemiBold'>Format .xml</h5>                 <p class='Body12pxRegular'>Recommand&eacute; pour les &eacute;changes de donn&eacute;es entre syst&egrave;mes.</p>             </div>\n      </label>";
    temp = temp + "<label class=\"toggle-button-export export-card col-md-4\">\n         <input type=\"radio\" name=\"ext\" value=\"pdf\">\n            <div class=\"checkbox\">\n                <span class=\"checkmark\"><i class=\"material-symbols-rounded\">check</i></span></span>\n             </div>\n             <div class=\"d-flex\">\n                 <img  src='" + contextPath + "/assets/img/pdf file.png' alt='CSV'>                 <h5 class='Body14pxSemiBold'>Format .pdf</h5>                 <p class='Body12pxRegular'>Id&eacute;al pour l&#x27impression ou le partage de rapports. Contenu non modifiable.</p>             </div>\n      </label>";
    temp = temp + "</div>";
    temp = temp + "<div class='row m-0' >";
    temp = temp + "<div class='col-md-8'>";
    temp = temp + "<label class='Body14pxRegular' for='donnee'>S&eacute;lectionnez les donn&eacute;es &agrave; exporter : </label>";
    temp = temp + "<div class='d-flex gap-2' >";
    temp = temp + "<label class=\"toggle-button-export pages\">\n   <input type=\"radio\" name=\"donnee\" value=\"0\">\n   <div class=\"checkbox\">\n     <span class=\"checkmark\"><i class=\"material-symbols-rounded\">check</i></span></span>\n   </div>\n   <div class=\"d-flex\" style='flex-direction:column' >\n     <h6 class='Body14pxSemiBold'>Page actuelle</h6>   </div>\n</label>";
    temp = temp + "<label class=\"toggle-button-export pages\">\n   <input type=\"radio\" name=\"donnee\" value=\"1\">\n   <div class=\"checkbox\">\n     <span class=\"checkmark\"><i class=\"material-symbols-rounded\">check</i></span></span>\n   </div>\n   <div class=\"d-flex\" style='flex-direction:column' >\n     <h6 class='Body14pxSemiBold'>Tous les donn&eacute;es</h6>   </div>\n</label>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "<div class='col-md-4 orientation-section' id=\"orientation-section\">";
    temp = temp + "<label class='Body14pxRegular' for='donnee'>Orientation (PDF uniquement) :</label>";
    temp = temp + "<div class='d-flex gap-2' >";
    temp = temp + "<label class=\"toggle-button-export orientation\">\n  <input type=\"radio\" name=\"landscape\" value=\"0\">\n     <div class=\"checkbox d-none\">\n       <span class=\"checkmark\"><i class=\"material-symbols-rounded\">check</i></span></span>\n     </div>\n     <div class=\"d-flex\">\n        <i class='material-symbols-rounded'>crop_portrait</i>\n        <p class='Body14pxSemiBold'>Portrait</p>\n     </div>\n</label>";
    temp = temp + "<label class=\"toggle-button-export orientation\">\n  <input type=\"radio\" name=\"landscape\" value=\"1\">\n     <div class=\"checkbox d-none\">\n       <span class=\"checkmark\"><i class=\"material-symbols-rounded\">check</i></span></span>\n     </div>\n     <div class=\"d-flex\">\n        <i class='material-symbols-rounded'>crop_landscape</i>\n        <p class='Body14pxSemiBold'>Paysage</p>\n     </div>\n</label>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    if (getTableau().getExpxml() != null) {
      string valXml = getTableau().getExpxml();
      if (valXml.startsWith("null")) {
        valXml = valXml.substring(4).trim();
      }
      temp = temp + "<input type=\"hidden\" name=\"xml\" value=\"" + valXml.replace('"', '*') + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"csv\" value=\"" + getTableau().getExpcsv().replace('"', '*') + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"awhere\" value=\"" + awhere + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"table\" value=\"" + tab1.replace('"', '*').replace("'", " ").replace("\"", " ") + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"entete\" value=\"" + Utilitaire.tabToString(getTableau().getLibeEntete(), "", ";") + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"entetelibelle\" value=\"" + Utilitaire.tabToString(getTableau().getLibelleAffiche(), "", ";") + "\" />";
    }
    int sommeId = Utilitaire.estIlDedans("montant", getColSomme());
    if (sommeId > -1) {
      temp = temp + "<input type=\"hidden\" name=\"nombreEncours\" value=\"" + Utilitaire.formaterSansVirgule(this.rs.getSommeEtNombre()[(getColSomme()).Length]) + "\" />";
      double test = this.rs.getSommeEtNombre()[sommeId];
      string testEnString = Utilitaire.enleverExponentielleDouble(test);
      temp = temp + "<input type=\"hidden\" name=\"recap\" value=\"" + testEnString + "\" />";
    }
    Gson gson = new Gson();
    string rawRequete = (getCritere() != null) ? getCritere().getRequete() : null;
    if (rawRequete == null || rawRequete.trim().isEmpty() || rawRequete.equalsIgnoreCase("null")) {
      rawRequete = "SELECT * FROM " + getBase().getNomTable() + " WHERE 1=1 " + ((getAWhere() != null) ? getAWhere() : "");
    }
    string requete = StringEscapeUtils.escapeHtml4(rawRequete);
    temp = temp + "<input type=\"hidden\" name=\"requete\" value=\"" + requete + "\" />";
    temp = temp + "<input type=\"hidden\" name=\"nomTable\" value=\"" + getBase().getNomTable() + "\" />";
    string titreExport = (getTitre() != null && !getTitre().trim().isEmpty() && !getTitre().equalsIgnoreCase("null")) ? getTitre().trim() : ((getBase() != null && getBase().getNomTable() != null) ? getBase().getNomTable() : "Export");
    temp = temp + "<input type=\"hidden\" name=\"titre\" value=\"" + StringEscapeUtils.escapeHtml4(titreExport) + "\" />";
    temp = temp + "<input type=\"hidden\" name=\"className\" value=\"" + getBase().getClassName() + "\" />";
    string[] cols = (getTableauAfficheDefaut() != null) ? getTableauAfficheDefaut() : getTableauAffiche();
    if (cols == null || cols.Length == 0) {
      cols = (getTableau() != null) ? getTableau().getLibeEntete() : null;
    }
    temp = temp + "<input type='hidden' name='colonneExcel' value='" + gson.toJson(cols) + "' />";
    temp = temp + "<input type='hidden' name='libColonneExcel' value='" + gson.toJson(getTableau().getLibelleAffiche()) + "' />";
    temp = temp + "</div>";
    return temp;
  }
  public virtual string getBasPageTemplate() {
    string lang = JString.valueOf(getReq().getSession().getAttribute("lang"));
    ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(lang));
    string contextPath = getReq().getContextPath();
    string retour = "";
    if ((getListe()).Length == 0) {
      return retour;
    }
    retour = retour + "<div class=\" pagination-bas-page \">";
    retour = retour + getHtmlSelectNpp();
    retour = retour + "<h3 class=\"Body12pxRegular pagination-title m-0 \" multi-lang>" + getNbObject() + "</h3>";
    retour = retour + getTableau().getPagination();
    retour = retour + "</div>";
    retour = retour + "<div class=\"modal fade\" id=\"exporter\" tabindex=\"-1\" role=\"dialog\" aria-labelledby=\"filtreColonnneTitle\" aria-hidden=\"true\">\r\n  <div class=\"modal-dialog modal-dialog-centered\" role=\"document\">\r\n    <div style=\"border-radius: 16px;padding:15px;\" class=\"modal-content\">\r\n      <div class=\"modal-body\">\r\n";
    retour = retour + "<form action=\"" + contextPath + "/download\" method=\"post\">";
    retour = retour + "<div class='box cardsearch' id='pagerecherche'>   <div class=\"box-body\">\r\n";
    retour = retour + "     <h3 class='h520pxSemibold m-0' multi-lang>Exportation des donn&eacute;es</h3>\r\n";
    retour = retour + "     <h4 class='Body14pxRegular' multi-lang>S&eacute;lectionnez le type de fichier dans lequel vous souhaitez exporter vos donn&eacute;es.</h4>\r\n";
    retour = retour + getDownloadFormTemplate();
    retour = retour + "</div>\r\n<div class='box-footer borderless' ><input type='submit' value='T&eacute;l&eacute;charger le fichier' type='submit' class='btn btn-primary pull-right' style='margin-left:8px' /><input type='reset' value='Annuler' type='submit' class='btn btn-secondary pull-right' data-dismiss=\"modal\" /></div>    </div>\r\n <button class='btn-exit' data-dismiss=\"modal\" type='button'><i class='fa fa-close'></i></button>     </form>\r\n    </div>\r\n    </div>\r\n  </div>\r\n</div>";
    retour = retour + "<script>";
    retour = retour + "document.addEventListener('DOMContentLoaded', function() {\n    // S\u00E9lection des diff\u00E9rents groupes de toggle buttons\n    const formatButtons = Array.from(document.querySelectorAll('.export-card'));\n    const dataButtons = Array.from(document.querySelectorAll('.pages'));\n    const orientationButtons = Array.from(document.querySelectorAll('.orientation'));\n    const orientationSection = document.querySelector('#orientation-section'); // La section orientation\n\n    // Fonction pour activer un bouton dans un groupe\n    function activateButton(buttons, value) {\n        buttons.forEach(btn => {\n            const input = btn.querySelector('input');\n            if (input && input.value === value) {\n                btn.classList.add('active');\n                input.checked = true;\n            } else {\n                btn.classList.remove('active');\n                if (input) input.checked = false;\n            }\n        });\n    }\n\n    // Fonction pour g\u00E9rer l'affichage de la section orientation\n    function updateOrientationVisibility() {\n        const activeFormat = formatButtons.find(b => b.classList.contains('active'));\n        if (activeFormat) {\n            const input = activeFormat.querySelector('input[name=\"ext\"]');\n            const isPDF = input && input.value === 'pdf';\n            \n            if (orientationSection) {\n                orientationSection.style.display = isPDF ? 'block' : 'none';\n            }\n        }\n    }\n\n    // Initialisation : activer les valeurs par d\u00E9faut selon le design\n    activateButton(formatButtons, 'xml');  // Format XML par d\u00E9faut\n    activateButton(dataButtons, '0');      // Page actuelle par d\u00E9faut\n    activateButton(orientationButtons, '0'); // Portrait par d\u00E9faut\n\n    // Gestion des clics sur les formats\n    formatButtons.forEach(btn => {\n        btn.addEventListener('click', function() {\n            const input = this.querySelector('input[name=\"ext\"]');\n            if (input) {\n                formatButtons.forEach(b => {\n                    b.classList.remove('active');\n                    const inp = b.querySelector('input[name=\"ext\"]');\n                    if (inp) inp.checked = false;\n                });\n                \n                this.classList.add('active');\n                input.checked = true;\n                updateOrientationVisibility();\n            }\n        });\n    });\n\n    // Gestion des clics sur les donn\u00E9es\n    dataButtons.forEach(btn => {\n        btn.addEventListener('click', function() {\n            const input = this.querySelector('input[name=\"donnee\"]');\n            if (input) {\n                dataButtons.forEach(b => {\n                    b.classList.remove('active');\n                    const inp = b.querySelector('input[name=\"donnee\"]');\n                    if (inp) inp.checked = false;\n                });\n                \n                this.classList.add('active');\n                input.checked = true;\n            }\n        });\n    });\n\n    // Gestion des clics sur l'orientation\n    orientationButtons.forEach(btn => {\n        btn.addEventListener('click', function() {\n            const input = this.querySelector('input[name=\"landscape\"]');\n            if (input) {\n                orientationButtons.forEach(b => {\n                    b.classList.remove('active');\n                    const inp = b.querySelector('input[name=\"landscape\"]');\n                    if (inp) inp.checked = false;\n                });\n                \n                this.classList.add('active');\n                input.checked = true;\n            }\n        });\n    });\n\n    // Appel initial pour g\u00E9rer la visibilit\u00E9 de l'orientation\n    updateOrientationVisibility();\n});";
    retour = retour + "</script>";
    return retour;
  }
  public virtual string getBasPageOnglet() {
    string lang = JString.valueOf(getReq().getSession().getAttribute("lang"));
    ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(lang));
    string retour = "";
    retour = retour + "<div style=\"padding: 5px 0px 10px 0px;\">";
    retour = retour + "<div class=\"col-md-12 page-page-container onglet \">";
    retour = retour + "<div class=\" pagination-bas-page col-offset-md-6 \">";
    retour = retour + "<h3 class=\"box-title cardtitle fontinter\" align=\"left\"> <span style=\"color: #686868;font-size: 18px;font-weight: 400;font-family: 'Inter', sans-serif;display:flex;align-items:center;\">" + getNbObject() + "</span></h3>";
    retour = retour + getTableau().getPagination();
    retour = retour + "</div>";
    retour = retour + "</div>";
    retour = retour + "</div>";
    return retour;
  }
  public virtual string getBasPagee() {
    string lang = JString.valueOf(getReq().getSession().getAttribute("lang"));
    ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(lang));
    string retour = "";
    retour = retour + "<table border=0 cellpadding=0 cellspacing=0 align=center width='100%'>";
    retour = retour + "<tr><td height=25><b>" + RB.getString("nbresultat") + " :</b> " + Utilitaire.formaterAr(JString.valueOf(this.rs.getSommeEtNombre()[getNombreColonneSomme()])) + "</td><td align='right'><strong>page</strong> " + getNumPage() + " <b>sur</b> " + getNombrePage() + "</td>";
    retour = retour + "</tr>";
    retour = retour + "<tr>";
    retour = retour + "<td width=50% valign='top' height=25>";
    if (getNumPage() > 1) {
      retour = retour + "<a href=" + getApres() + "?a=1" + this.formu.getListeCritereString() + "&premier=" + JString.valueOf(getPremier()) + "&numPag=" + JString.valueOf(getNumPage() - 1) + getNppLien() + getApresLienPage() + "&champReturn=" + getReq().getParameter("champReturn") + ">&lt;&lt;" + RB.getString("pageprecedente") + "</a>";
    }
    retour = retour + "</td>";
    retour = retour + "<td width=50% align=right>";
    if (getNumPage() < getNombrePage()) {
      retour = retour + "<a href=" + getApres() + "?a=1" + this.formu.getListeCritereString() + "&premier=" + JString.valueOf(getPremier()) + "&numPag=" + JString.valueOf(getNumPage() + 1) + getNppLien() + getApresLienPage() + "&champReturn=" + getReq().getParameter("champReturn") + ">" + RB.getString("pagesuivante") + "&gt;&gt;</a>";
    }
    retour = retour + "</td>";
    retour = retour + "</tr>";
    retour = retour + "</table>";
    return retour;
  }
  public virtual void setApres(string apres) {
    this.apres = apres;
  }
  public virtual string getApres() {
    if (this.apres == null || this.apres.isEmpty()) {
      this.apres = getReq().getQueryString().split("&")[0].split("=")[1];
    }
    return this.apres;
  }
  public virtual string getAWhere() {
    return this.aWhere;
  }
  public virtual void setAWhere(string aWhere) {
    this.aWhere = aWhere;
  }
  public virtual string getMultipleAwhere() {
    return this.multipleAwhere;
  }
  public virtual void setMultipleAwhere(string multipleAwhere) {
    this.multipleAwhere = multipleAwhere;
  }
  public virtual void setApresLienPage(string apresLienPage) {
    this.apresLienPage = apresLienPage;
  }
  public virtual string getApresLienPage() {
    return this.apresLienPage;
  }
  public virtual void setNpp(int npp) {
    this.nppParDefautJsp = Math.Max(npp, 0);
    synchroniserNppDansFormulaire();
  }
  public virtual int getNpp() {
    return this.npp;
  }
  internal virtual void appliquerNppDepuisRequete() {
    this.npp = getNppParDefaut();
    if (getReq() != null) {
      string valeurDemandee = getReq().getParameter("npp");
      if (valeurDemandee != null && !valeurDemandee.trim().isEmpty()) {
        try {
          int valeur = Integer.parseInt(valeurDemandee.trim());
          if (estChoixNppStandard(valeur) || valeur == getNppParDefaut()) {
            this.npp = valeur;
          }
        } catch (NumberFormatException e) {
          e.printStackTrace();
          throw new RuntimeException("Erreur appliquerNppDepuisRequete: " + e.getMessage());
        }
      }
    }
    synchroniserNppDansFormulaire();
  }
  private void synchroniserNppDansFormulaire() {
    if (this.formu != null) {
      this.formu.setHtmlChampCacheSupplementaire("<input type=\"hidden\" name=\"npp\" value=\"" +
          getValeurNppParametre() + "\" data-apj-npp-hidden>");
    }
  }
  private static bool estChoixNppStandard(int valeur) {
    foreach (int choix in NPP_CHOIX) {
      if (choix == valeur) {
        return true;
      }
    }
    return false;
  }
  private int getNppParDefaut() {
    return this.nppParDefautJsp;
  }
  internal virtual int getNppEffectif() {
    return (this.npp > 0) ? this.npp : getNppParDefaut();
  }
  private string getValeurNppParametre() {
    return JString.valueOf(getNppEffectif());
  }
  private string getNppLien() {
    return "&npp=" + getValeurNppParametre();
  }
  private string getLienChangementNpp() {
    return getLien() + "?but=" + getApres() + "&recap=" +
      getFormu().getRecapcheck() + "&premier=" +
      getPremier() + "&numPag=1" +
      getApresLienPage() + this.formu
      .getListeCritereStringCheckbox(this);
  }
  internal virtual string getHtmlSelectNpp() {
    HashSet<int> choix = new HashSet<int>();
    int nppParDefaut = getNppParDefaut();
    if (!estChoixNppStandard(nppParDefaut)) {
      choix.add(Integer.valueOf(nppParDefaut));
    }
    foreach (int valeur in NPP_CHOIX) {
      choix.add(Integer.valueOf(valeur));
    }
    string valeurSelectionnee = getValeurNppParametre();
    string lien = StringEscapeUtils.escapeHtml4(getLienChangementNpp());
    StringBuilder html = new StringBuilder();
    html.append("<label class=\"apj-npp-control\" data-apj-npp-control>")
      .append("<span class=\"apj-npp-label\" multi-lang>R&eacute;sultats par page</span>")
      .append("<select class=\"apj-npp-select\" name=\"npp\" aria-label=\"Nombre de r&eacute;sultats par page\" data-apj-npp-url=\"")
      .append(lien)
      .append("\" onchange=\"window.location.href=this.getAttribute('data-apj-npp-url')+'&amp;npp='+encodeURIComponent(this.value)\">");
    foreach (int valeur in choix) {
      string valeurTexte = JString.valueOf(valeur);
      html.append("<option value=\"").append(valeurTexte).append("\"");
      if (valeurTexte.Equals(valeurSelectionnee)) {
        html.append(" selected=\"selected\"");
      }
      html.append(">").append(valeurTexte).append("</option>");
    }
    html.append("</select></label>");
    return html.toString();
  }
  public virtual void setTableauAffiche(string[] tableauAffiche) {
    this.tableauAffiche = tableauAffiche;
  }
  public virtual int getNbTableauAffiche() {
    return this.nbTableauAffiche;
  }
  public virtual void setNbTableauAffiche(int nbTableauAffiche) {
    this.nbTableauAffiche = nbTableauAffiche;
  }
  public virtual string getDownloadForm() {
    string lang = JString.valueOf(getReq().getSession().getAttribute("lang"));
    ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(lang));
    string contextPath = getReq().getContextPath();
    string tab = "";
    string tab1 = "";
    try {
      tab = getTableau().getHtml();
      tab1 = getTableau().getHtmlPDF();
    } catch (Exception e) {
      e.printStackTrace();
    }
    string awhere = " AND " + CGenUtil.makeWhere(getBase()) + CGenUtil.makeWhereIntervalle(this.colInt, this.valInt) + getAWhere().replace('"', '\'');
    string temp = "";
    temp = temp + "<div class='row'>";
    temp = temp + "<div class='row col-md-12'>";
    temp = temp + "<div class='box box-solid '>";
    temp = temp + "<div style='background-color:" + constante.ConstanteAffichage.couleurPrimaire + "; color:white;'class='box-header with-border'>";
    temp = temp + "<h3 class='box-title'>" + RB.getString("exporter") + "</h3>";
    temp = temp + "<div class='box-tools pull-right'><button data-original-title='Collapse' class='btn btn-box-tool' data-widget='collapse' data-toggle='tooltip' title=''><i class='fa fa-plus'></i></button> </div>";
    temp = temp + "</div>";
    temp = temp + "<div class='box-body'>";
    temp = temp + "<form action=\"" + contextPath + "/download\" method=\"post\">";
    temp = temp + "<table id='export'>";
    temp = temp + "<tr>";
    temp = temp + "<th colspan='4'><h3 class='box-title'>" + RB.getString("format") + "</h3></th>";
    temp = temp + "<th colspan='2'><h3 class='box-title'>" + RB.getString("donneeexport") + "</h3></th>";
    temp = temp + "<th colspan='2'><h3 class='box-title'><strong>LANDSCAPE</strong>(pour pdf)</h3></th>";
    temp = temp + "<th></th>";
    temp = temp + "</tr>";
    temp = temp + "<tr>";
    temp = temp + "<td>";
    temp = temp + "<img src='" + contextPath + "/dist/img/csv_text.png'>";
    temp = temp + "<input type='radio' name='ext' value='csv' checked='checked' />";
    temp = temp + "</td>";
    temp = temp + "<td>";
    temp = temp + "<img src='" + contextPath + "/dist/img/file_xls.png'>";
    temp = temp + "<input type='radio' name='ext' value='xls' />";
    temp = temp + "</td>";
    temp = temp + "<td>";
    temp = temp + "<img src='" + contextPath + "/dist/img/file_xml.png'>";
    temp = temp + "<input type='radio' name='ext' value='xml' />";
    temp = temp + "</td>";
    temp = temp + "<td>";
    temp = temp + "<img src='" + contextPath + "/dist/img/file_pdf.png'>";
    temp = temp + "<input type='radio' name='ext' value='pdf' />";
    temp = temp + "</td>";
    temp = temp + "<td>";
    temp = temp + "<label for='donnee'>" + RB.getString("pageencours") + " </label>";
    temp = temp + "<input type='radio' name='donnee' value=\"0\" checked='checked' />";
    temp = temp + "</td>";
    temp = temp + "<td>";
    temp = temp + "<label for='donnee'>" + RB.getString("toutes") + " </label>";
    temp = temp + "<input type='radio' name='donnee' value=\"1\" />";
    temp = temp + "</td>";
    temp = temp + "<td>";
    temp = temp + "<label for='landscape'>Portrait</label>";
    temp = temp + "<input type='radio' name='landscape' value=\"0\" checked='checked' />";
    temp = temp + "</td>";
    temp = temp + "<td>";
    temp = temp + "<label for='landscape'>Paysage</label>";
    temp = temp + "<input type='radio' name='landscape' value=\"1\" />";
    temp = temp + "</td>";
    temp = temp + "<td>";
    if (getTableau().getExpxml() != null) {
      string valXml = getTableau().getExpxml();
      if (valXml.startsWith("null")) {
        valXml = valXml.substring(4).trim();
      }
      temp = temp + "<input type=\"hidden\" name=\"xml\" value=\"" + valXml.replace('"', '*') + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"csv\" value=\"" + getTableau().getExpcsv().replace('"', '*') + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"awhere\" value=\"" + awhere + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"table\" value=\"" + tab1.replace('"', '*').replace("'", " ").replace("\"", " ") + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"entete\" value=\"" + Utilitaire.tabToString(getTableau().getLibeEntete(), "", ";") + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"entetelibelle\" value=\"" + Utilitaire.tabToString(getTableau().getLibelleAffiche(), "", ";") + "\" />";
    }
    int sommeId = Utilitaire.estIlDedans("montant", getColSomme());
    if (sommeId > -1) {
      temp = temp + "<input type=\"hidden\" name=\"nombreEncours\" value=\"" + Utilitaire.formaterSansVirgule(this.rs.getSommeEtNombre()[(getColSomme()).Length]) + "\" />";
      double test = this.rs.getSommeEtNombre()[sommeId];
      string testEnString = Utilitaire.enleverExponentielleDouble(test);
      temp = temp + "<input type=\"hidden\" name=\"recap\" value=\"" + testEnString + "\" />";
    }
    Gson gson = new Gson();
    string requete = StringEscapeUtils.escapeHtml4(getCritere().getRequete());
    temp = temp + "<input type=\"hidden\" name=\"requete\" value=\"" + requete + "\" />";
    temp = temp + "<input type=\"hidden\" name=\"nomTable\" value=\"" + getBase().getNomTable() + "\" />";
    temp = temp + "<input type=\"hidden\" name=\"titre\" value=\"" + getTitre() + "\" />";
    temp = temp + "<input type=\"hidden\" name=\"className\" value=\"" + getBase().getClassName() + "\" />";
    temp = temp + "<input type='hidden' name='colonneExcel' value='" + gson.toJson(getTableauAfficheDefaut()) + "' />";
    temp = temp + "<input type='hidden' name='libColonneExcel' value='" + gson.toJson(getTableau().getLibelleAffiche()) + "' />";
    temp = temp + "<input type='submit' value='" + RB.getString("exporter") + "' class='btn btn-default' />";
    temp = temp + "<input type='hidden' name='titre' value='" + getTitre() + "' />";
    temp = temp + "</td>";
    temp = temp + "</tr>";
    temp = temp + "</table>";
    temp = temp + "</form>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    temp = temp + "</div>";
    return temp;
  }
  public virtual string[] getTableauAffiche() {
    return this.tableauAfficheDefaut;
  }
  public virtual string[] getTableauAfficheDefaut() {
    return this.tableauAfficheDefaut;
  }
  public virtual void setTableauAfficheDefaut(string[] tableauAfficheDefaut) {
    this.tableauAfficheDefaut = tableauAfficheDefaut;
  }
  public virtual string getCritereHttp() {
    return this.critereHttp;
  }
  public virtual void setCritereHttp(string critereHttp) {
    this.critereHttp = critereHttp;
  }
  public PageRecherche(ClassMAPTable o, HttpServletRequest req, string[] vrt, string[] listInterval, int nbRange, string[] tabAff) {
    setBase(o);
    setCritere((ClassMAPTable)JClass.forName(o.getClassName()).newInstance());
    setReq(req);
    if (getReq().getParameter("premier") != null && getReq().getParameter("premier").compareToIgnoreCase("") != 0) {
      setPremier(JBoolean.valueOf(getReq().getParameter("premier")));
    }
    this.formu = new Formulaire();
    this.formu.setObjet(getBase());
    this.formu.makeChampFormu(vrt, listInterval, nbRange);
    setNbTableauAffiche(tabAff.Length);
    setTableauAfficheDefaut(tabAff);
    makeTableauAffiche();
    this.formu.makeChampTableauAffiche(getNbTableauAffiche(), tabAff);
  }
  public virtual string getPagination() {
    string lang = JString.valueOf(getReq().getSession().getAttribute("lang"));
    ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(lang));
    string formLien = getApres() + getCritereHttp();
    string retour = "";
    int maxPageAffiche = 2;
    int startPage = Math.Max(1, getNumPage() - maxPageAffiche);
    int endPage = Math.Min(getNombrePage(), getNumPage() + maxPageAffiche);
    retour = retour + "<div class=\"pagination d-flex justify-content-between align-items-center \">\n                <div class=\"number \" multi-lang>\n                    " + (getListe()).Length + " r&eacute;sultats sur " + Utilitaire.formaterSansVirgule(this.rs.getSommeEtNombre()[getNombreColonneSomme()]) + "\n                </div>\n                <div class=\"page d-flex justify-content-around \">\n";
    if (getNumPage() > 1) {
      retour = retour + "<div class=\"btn pagination-apj nav-btn \"><a href=" + getLien() + "?but=" + formLien + "&recap=" + getFormu().getRecapcheck() + "&premier=" + JString.valueOf(getPremier()) + "&numPag=" + JString.valueOf(getNumPage() - 1) + getNppLien() + getApresLienPage() + this.formu.getListeCritereString() + "><i class=\"fas fa-chevron-left\"></i></a></div>\n";
    }
    if (startPage > 1) {
      retour = retour + "<div class=\"btn pagination-apj\"><a href=" + getLien() + "?but=" + formLien + "&recap=" + getFormu().getRecapcheck() + "&premier=" + JString.valueOf(getPremier()) + "&numPag=" + JString.valueOf("1") + getNppLien() + getApresLienPage() + this.formu.getListeCritereString() + ">1</a></div>\n";
      retour = retour + "<div class=\"btn pagination-apj \">...</div>\n";
    }
    for (int i = startPage; i <= endPage; i++) {
      string current = (getNumPage() == i) ? "current-page" : "";
      retour = retour + "<div class=\"btn pagination-apj " + current + "\"><a href=" + getLien() + "?but=" + formLien + "&recap=" + getFormu().getRecapcheck() + "&premier=" + JString.valueOf(getPremier()) + "&numPag=" + JString.valueOf(i) + getNppLien() + getApresLienPage() + this.formu.getListeCritereString() + ">" + i + "</a></div>\n";
    }
    if (endPage < getNombrePage()) {
      retour = retour + "<div class=\"btn pagination-apj \">...</div>\n";
      retour = retour + "<div class=\"btn pagination-apj \"><a href=" + getLien() + "?but=" + formLien + "&recap=" + getFormu().getRecapcheck() + "&premier=" + JString.valueOf(getPremier()) + "&numPag=" + JString.valueOf(getNombrePage()) + getNppLien() + getApresLienPage() + this.formu.getListeCritereString() + ">" + getNombrePage() + "</a></div>\n";
    }
    if (getNumPage() < getNombrePage()) {
      retour = retour + "<div class=\"btn pagination-apj nav-btn \"><a href=" + getLien() + "?but=" + formLien + "&recap=" + getFormu().getRecapcheck() + "&premier=" + JString.valueOf(getPremier()) + "&numPag=" + JString.valueOf(getNumPage() + 1) + getNppLien() + getApresLienPage() + this.formu.getListeCritereString() + "><i class=\"fas fa-chevron-right\"></i></a></div>\n";
    }
    retour = retour + "</div></div>";
    return retour;
  }
  public virtual string getBouttonExport() {
    string lang = JString.valueOf(getReq().getSession().getAttribute("lang"));
    ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(lang));
    string contextPath = getReq().getContextPath();
    string tab = "";
    string tab1 = "";
    try {
      tab1 = getTableau().getHtmlPDF();
    } catch (Exception e) {
      e.printStackTrace();
    }
    string awhere = " AND " + CGenUtil.makeWhere(getBase()) + CGenUtil.makeWhereIntervalle(this.colInt, this.valInt) + getAWhere().replace('"', '\'');
    string temp = "";
    temp = temp + "<div id='sourceDiv' class=\"export-block inactive\">\n                    <h4 multi-lang>Exporter les donn&eacute;es</h4>\n                    <hr>\n                       <form action=\"" + contextPath + "/download\" method=\"post\">                    <div class=\"form-group\">\n                        <label for=\"\" multi-lang>Format</label>\n                        <select name='ext' id='ext' class=\"form-control\">\n                           <option value='csv' style=\"background-image: url('" + contextPath + "/dist/img/csv_text.png')\" selected><img src='" + contextPath + "/dist/img/csv_text.png' alt=\"logo\">CSV</option>\n                           <option value='xls' style=\"background-image: url('" + contextPath + "/dist/img/file_xls.png')\"><img src='" + contextPath + "/dist/img/file_xls.png' alt=\"logo\">XLS</option>\n                           <option value='xml' style=\"background-image: url('" + contextPath + "/dist/img/file_xml.png')\"><img src='" + contextPath + "/dist/img/file_xml.png' alt=\"logo\">XML</option>\n                           <option value='pdf' style=\"background-image: url('" + contextPath + "/dist/img/file_pdf.png')\"><img src='" + contextPath + "/dist/img/file_pdf.png' alt=\"logo\">PDF</option>\n                        </select>\n                    </div>\n                    <div class=\"form-group\">\n                        <label for=\"\" multi-lang>Donn&eacute;es &agrave; exporter</label>\n                        <select name='donnee' id='donnee' class=\"form-control\">\n                           <option value='0' selected multi-lang>" + RB.getString("pageencours") + "</option>\n                           <option value='1' multi-lang>" + RB.getString("toutes") + "</option>\n                       </select>\n                    </div>\n                    <div class=\"form-group\">\n                        <label for=\"\" multi-lang>Orientation</label>\n                    </div>\n                    <select name='landscape' id='landscape' class=\"form-control\">\n                        <option value='0' multi-lang>Portrait</option>\n                        <option value='1' multi-lang>Paysage</option>\n                    </select>\n";
    if (getTableau().getExpxml() != null) {
      string valXml = getTableau().getExpxml();
      if (valXml.startsWith("null")) {
        valXml = valXml.substring(4).trim();
      }
      temp = temp + "<input type=\"hidden\" name=\"xml\" value=\"" + valXml.replace('"', '*') + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"csv\" value=\"" + getTableau().getExpcsv().replace('"', '*') + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"awhere\" value=\"" + awhere + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"table\" value=\"" + tab1.replace('"', '*').replace("'", " ").replace("\"", " ") + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"entete\" value=\"" + Utilitaire.tabToString(getTableau().getLibeEntete(), "", ";") + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"entetelibelle\" value=\"" + Utilitaire.tabToString(getTableau().getLibelleAffiche(), "", ";") + "\" />";
    }
    int sommeId = Utilitaire.estIlDedans("montant", getColSomme());
    if (sommeId > -1) {
      temp = temp + "<input type=\"hidden\" name=\"nombreEncours\" value=\"" + Utilitaire.formaterSansVirgule(this.rs.getSommeEtNombre()[(getColSomme()).Length]) + "\" />";
      double test = this.rs.getSommeEtNombre()[sommeId];
      string testEnString = Utilitaire.enleverExponentielleDouble(test);
      temp = temp + "<input type=\"hidden\" name=\"recap\" value=\"" + testEnString + "\" />";
    }
    Gson gson = new Gson();
    string requete = StringEscapeUtils.escapeHtml4(getCritere().getRequete());
    temp = temp + "<input type=\"hidden\" name=\"requete\" value=\"" + requete + "\" />";
    temp = temp + "<input type=\"hidden\" name=\"nomTable\" value=\"" + getBase().getNomTable() + "\" />";
    temp = temp + "<input type=\"hidden\" name=\"titre\" value=\"" + getTitre() + "\" />";
    temp = temp + "<input type=\"hidden\" name=\"className\" value=\"" + getBase().getClassName() + "\" />";
    temp = temp + "<input type='hidden' name='colonneExcel' value='" + gson.toJson(getTableauAfficheDefaut()) + "' />";
    temp = temp + "<input type='hidden' name='libColonneExcel' value='" + gson.toJson(getTableau().getLibelleAffiche()) + "' />";
    temp = temp + "<div class=\"form-group d-flex mt-2 justify-content-center justify-items-center\">";
    temp = temp + "<input type='submit' value='" + RB.getString("exporter") + "' class='btn btn-search' />";
    temp = temp + "<input type='hidden' name='titre' value='" + getTitre() + "' />";
    temp = temp + "</div></form></div>";
    return temp;
  }
  public virtual string getHtmlEnsemble() {
    string temp = "";
    temp = temp + "<div class=\"result mt-5 \">";
    temp = temp + "<div class=\"export-container mb-1\"><div class=\"btn btn-export \" onclick=\"exprt()\">\n                    <i class=\"fas fa-file-export\"></i> <span multi-lang>Exporter</span>\n                </div>";
    temp = temp + "<div id='destinationDiv'></div></div>";
    temp = temp + getTableau().getHtmlAvecOrdre();
    temp = temp + getPagination();
    temp = temp + getBouttonExport();
    temp = temp + "</div>";
    return temp;
  }
  public static void creerObjetPage(PageRecherche[] pr) {
    { using Connection con = (new UtilDB()).GetConn();
      foreach (PageRecherche p in pr) {
        p.creerObjetPage(new string[0], (string[])null, con);
      }
    }
  }
  public virtual void setFormatTitre(string formatTitre) {
    this.formatTitre = formatTitre;
  }
  public virtual string getFormatTitre() {
    return this.formatTitre;
  }
  public virtual void setCssBoxExtraMobile(string cssBoxExtraMobile) {
    this.cssBoxExtraMobile = cssBoxExtraMobile;
  }
  public virtual string getCssBoxExtraMobile() {
    return this.cssBoxExtraMobile;
  }
  public virtual string getHtmlSearchMobile() {
    return "    <div class=\"mobile__search-container mb-5\">\n        <div class=\"input-with-addons with-btn-left\">\n            <div class=\"btn btn-left\">\n                <i class=\"material-symbols-rounded\">search</i>\n            </div>\n            <input type=\"text\" class=\"form-control mobile__search-box\" />\n        </div>\n    </div>\n";
  }
  public virtual string getHtmlInterfaceMobile() {
    if (Utilitaire.champNull(this.htmlMobile).isEmpty()) {
      makeHtmlInterfaceMobile();
    }
    return Utilitaire.champNull(this.htmlMobile).isEmpty() ? "<h2 class='no-data-msg' style='margin-left:0'>Aucune donn\u00E9e disponible</h2>" : this.htmlMobile;
  }
  private void makeHtmlInterfaceMobile() {
    ClassMAPTable[] liste = getListe();
    if (liste == null || liste.Length == 0) {
      this.htmlMobile = "";
      return;
    }
    StringBuilder temp = new StringBuilder();
    temp.append("<div class=\"search-result-container\">");
    foreach (ClassMAPTable objet in liste) {
      string classeBox = "search-result__box" + (Utilitaire.champNull(getCssBoxExtraMobile()).isEmpty() ? "client-box" : (" " + getCssBoxExtraMobile()));
      string titreMobile = construireTitreMobile(objet);
      StringBuilder recherche = new StringBuilder(Utilitaire.champNull(titreMobile));
      string[] valeursAffichees = null;
      if (getTableauAfficheDefaut() != null) {
        valeursAffichees = new string[(getTableauAfficheDefaut()).Length];
        for (int j = 0; j < (getTableauAfficheDefaut()).Length; j++) {
          valeursAffichees[j] = formaterValeurChampMobile(objet, getTableauAfficheDefaut()[j]);
          recherche.append(" ").append(Utilitaire.champNull(valeursAffichees[j]));
        }
      }
      temp.append("<div class=\"").append(classeBox)
        .append("\" data-search-value=\"")
        .append(Utilitaire.champNull(recherche.toString()).replace("\"", "&quot;"))
        .append("\">");
      if (getImageDefaut() != null) {
        string valeurImage = formaterValeurChampMobile(objet, "image");
        if (!Utilitaire.champNull(valeurImage).isEmpty()) {
          valeurImage = "/dossier/async/" + valeurImage;
        } else {
          valeurImage = getImageDefaut();
        }
        temp.append("<img src=\"").append(valeurImage).append("\" alt=\"item\" class=\"search-result__image\" />");
      }
      temp.append("<div class=\"search-result__details\">");
      temp.append("<h3 class=\"h617pxSemibold search-result__title m-0\">").append(construireTitreMobile(objet)).append("</h3>");
      if (getTableauAfficheDefaut() != null) {
        for (int j = 0; j < (getTableauAfficheDefaut()).Length; j++) {
          string valeur = formaterValeurChampMobile(objet, getTableauAfficheDefaut()[j]);
          temp.append("<p class=\"Body14pxRegular m-0\">");
          if (isVisibleColMobile()) {
            temp.append(getTableau().getLibelleAffiche()[j]);
            temp.append(": ");
          }
          temp.append("<span>").append(Utilitaire.champNull(valeur)).append("</span></p>");
        }
      }
      temp.append("</div>");
      string lien = construireLienCarteMobile(objet);
      if (lien != null) {
        temp.append("<a href=\"").append(lien).append("\" class=\"search-result__link\">");
        temp.append("<i class=\"material-symbols-rounded\">arrow_forward_ios</i>");
        temp.append("</a>");
      }
      temp.append("</div>");
    }
    temp.append("</div>");
    this.htmlMobile = temp.toString();
  }
  private string construireTitreMobile(ClassMAPTable objet) {
    if (getFormatTitre() == null) {
      return "";
    }
    StringBuilder titre = new StringBuilder();
    string format = getFormatTitre();
    int i = 0;
    while (i < format.length()) {
      int debut = format.indexOf("{", i);
      if (debut == -1) {
        titre.append(format.substring(i));
        break;
      }
      titre.append(format.substring(i, debut));
      int fin = format.indexOf("}", debut);
      if (fin == -1) {
        titre.append(format.substring(debut));
        break;
      }
      string nomChamp = format.substring(debut + 1, fin);
      object valeur = CGenUtil.getValeurFieldByMethod(objet, nomChamp);
      titre.append((valeur == null) ? "" : JString.valueOf(valeur));
      i = fin + 1;
    }
    return titre.toString();
  }
  private string formaterValeurChampMobile(ClassMAPTable objet, string nomChamp) {
    BeanChamp c = ListeColonneTable.getChamp(objet, nomChamp);
    object valeurC = CGenUtil.getValeurFieldByMethod(objet, nomChamp);
    if (valeurC == null && c == null)
      return "";
    if (valeurC != null && c == null) {
      if (JNumbers.isNumber(valeurC)) {
        return Utilitaire.formaterAr(JString.valueOf(valeurC));
      }
      return JString.valueOf(valeurC);
    }  if (c.getTypeJava().compareToIgnoreCase("double") == 0)
      return Utilitaire.formaterAr(JString.valueOf(valeurC));
    if (c.getTypeJava().compareToIgnoreCase("java.sql.Date") == 0) {
      return Utilitaire.formatterDaty((Date)valeurC);
    }
    return JString.valueOf(valeurC);
  }
  private string construireLienCarteMobile(ClassMAPTable objet) {
    string[] lien = getTableau().getLien();
    string[] colonneLien = getTableau().getColonneLien();
    string[] attLien = getTableau().getAttLien();
    if (lien == null || lien.Length == 0) {
      return null;
    }
    if (colonneLien == null || colonneLien.Length == 0) {
      return lien[0];
    }
    object valeur = CGenUtil.getValeurFieldByMethod(objet, colonneLien[0]);
    string att = colonneLien[0];
    if (attLien != null && attLien.Length > 0) {
      att = attLien[0];
    }
    return lien[0] + "&" + att + "=" + ((valeur == null) ? "" : JString.valueOf(valeur));
  }
    }
}

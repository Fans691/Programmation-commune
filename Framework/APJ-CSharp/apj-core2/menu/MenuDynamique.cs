using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using historique;
using mg.cnaps.utilisateur;
using AdminGen = bean.AdminGen;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using MapUtilisateur = historique.MapUtilisateur;
using CNAPSUser = mg.cnaps.utilisateur.CNAPSUser;
using BeanChamp = bean.Champ;

namespace menu
{
    public class MenuDynamique : ClassMAPTable
    {
  private string id;
  private string libelle;
  private string icone;
  private string href;
  private int rang;
  private int niveau;
  private string id_pere;
  private object element;
  private List<MenuDynamique> fils = new List<MenuDynamique>();
  private string description;
  public virtual string getDescription() {
    return this.description;
  }
  public virtual void setDescription(string description) {
    this.description = description;
  }
  public virtual List<MenuDynamique> getFils() {
    return this.fils;
  }
  public virtual void setFils(List<MenuDynamique> fils) {
    this.fils = fils;
  }
  public virtual void setRang(int value) {
    this.rang = value;
  }
  public virtual int getRang() {
    return this.rang;
  }
  public virtual void setNiveau(int value) {
    this.niveau = value;
  }
  public virtual int getNiveau() {
    return this.niveau;
  }
  public virtual void setId_pere(string value) {
    this.id_pere = value;
  }
  public virtual string getId_pere() {
    return this.id_pere;
  }
  public virtual void setIcone(string value) {
    this.icone = value;
  }
  public virtual string getIcone() {
    return this.icone;
  }
  public virtual void setId(string value) {
    this.id = value;
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setLibelle(string value) {
    this.libelle = value;
  }
  public virtual string getLibelle() {
    return this.libelle;
  }
  public virtual void setHref(string value) {
    this.href = value;
  }
  public virtual string getHref() {
    return this.href;
  }
  public virtual bool estFeuille() {
    return (getHref() != null || getHref().compareTo("") == 0);
  }
  public virtual MenuDynamique[] getElem_menu(int niveau) {
    MenuDynamique[] elem = (MenuDynamique[])CGenUtil.rechercher(this, null, null, " AND NIVEAU='" + niveau + "' ORDER BY rang");
    if (elem != null && elem.Length > 0)
    {
      return elem;
    }
    throw new Exception("ID NON VALIDE");
  }
  public virtual string toString() {
    return "[" + this.id + ", " + this.libelle + ", " + this.niveau + ", " + this.rang + ", " + this.icone + ", " + this.id_pere + ", " + this.href + "]";
  }
  public MenuDynamique() {
    setNomTable("MENUDYNAMIQUE");
  }
  public MenuDynamique(string id, string libelle, string href, string icone, string pere, int niveau, int rang) {
    setId(id);
    setLibelle(libelle);
    setHref(href);
    setIcone(icone);
    setId_pere(pere);
    setNiveau(niveau);
    setRang(rang);
    setNomTable("MENUDYNAMIQUE");
  }
  public MenuDynamique(string id) {
    MenuDynamique[] elem = (MenuDynamique[])CGenUtil.rechercher(new MenuDynamique(), null, null, " AND id='" + id + "'");
    if (elem != null && elem.Length > 0) {
      MenuDynamique el = elem[0];
      setId(el.getId());
      setLibelle(el.getLibelle());
      setHref(el.getHref());
      setIcone(el.getIcone());
      setId_pere(el.getId_pere());
      setNiveau(el.getNiveau());
      setRang(el.getRang());
      setNomTable("MENUDYNAMIQUE");
    }
    throw new Exception("ID NON VALIDE");
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public override void construirePK(Connection c) {
    setNomTable("MENUDYNAMIQUE");
    preparePk("MENU", "getSeqmenud");
    setId(makePK(c));
  }
  public virtual int hashCode() {
    int hash = 7;
    hash = 59 * hash + Objects.hashCode(this.id);
    return hash;
  }
  public virtual bool equals(object obj) {
    if (obj == null) {
      return false;
    }
    if (GetType() != obj.GetType()) {
      return false;
    }
    MenuDynamique other = (MenuDynamique)obj;
    if (!Objects.Equals(this.id, other.id)) {
      return false;
    }
    return true;
  }
  public static List<List<MenuDynamique>> getElementMenu(HttpServletRequest request, MapUtilisateur user, CNAPSUser cnapsUser) {
    MenuDynamique[] interdit = null;
    MenuDynamique[] autorise = null;
    MenuDynamique[] tabMenu = null;
    List<List<MenuDynamique>> arbre = new List<List<MenuDynamique>>();
    try {
      if (request.getServletContext().getAttribute("tabMenu") != null) {
        tabMenu = (MenuDynamique[])request.getServletContext().getAttribute("tabMenu");
      } else {
        tabMenu = (MenuDynamique[])CGenUtil.rechercher(new MenuDynamique(), null, null, " order by niveau,rang asc");
        request.getServletContext().setAttribute("tabMenu", tabMenu);
      }
      string codeService = "%";
      string codeDr = "%";
      if (cnapsUser != null) {
        codeService = cnapsUser.getCode_service().trim();
        codeDr = cnapsUser.getCode_dr().trim();
      }
      string reketyInterdit = "select MENUDYNAMIQUE.* from MENUDYNAMIQUE inner join usermenu on usermenu.IDMENU=MENUDYNAMIQUE.ID  where interdit=1 and (refuser='*' or refuser='" + user.getRefuser() + "' OR idrole='" + user.getIdrole() + "' OR CODESERVICE='" + codeService + "' OR CODEDIR='" + codeDr + "'  ) order by MENUDYNAMIQUE.niveau,MENUDYNAMIQUE.rang asc";
      string reketyAutorise = "select MENUDYNAMIQUE.* from MENUDYNAMIQUE inner join usermenu on ( usermenu.IDMENU=MENUDYNAMIQUE.ID)  where (interdit=0 OR interdit is null) and (  refuser='*' or refuser='" + user.getRefuser() + "' OR idrole='" + user.getIdrole() + "' OR CODESERVICE='" + codeService + "' OR CODEDIR='" + codeDr + "'  ) order by MENUDYNAMIQUE.niveau,MENUDYNAMIQUE.rang asc";
      interdit = (MenuDynamique[])CGenUtil.rechercher(new MenuDynamique(), reketyInterdit);
      autorise = (MenuDynamique[])CGenUtil.rechercher(new MenuDynamique(), reketyAutorise);
      List<MenuDynamique> listInterdit = JArrays.asList(interdit);
      HashSet<MenuDynamique> listAutorise = getParentsAndFils(autorise, tabMenu);
      List<MenuDynamique> arbreNiveau = new List<MenuDynamique>();
      foreach (MenuDynamique elt in tabMenu) {
        if (!listInterdit.contains(elt) && listAutorise.contains(elt))
        {
          if (arbre.isEmpty()) {
            arbreNiveau.add(elt);
            arbre.add(arbreNiveau);
          }
          else if (arbre.size() >= elt.getNiveau()) {
            ((List<MenuDynamique>)arbre.get(elt.getNiveau() - 1)).add(elt);
          } else {
            arbreNiveau = new List<MenuDynamique>();
            arbreNiveau.add(elt);
            arbre.add(arbreNiveau);
          }
        }
      }
    } catch (Exception ex) {
      Logger.getLogger(typeof(MenuDynamique).getName()).log(Level.SEVERE, (string)null, ex);
      return null;
    }
    return arbre;
  }
  public static MenuDynamique addFirstElement(List<List<MenuDynamique>> arbre, List<MenuDynamique> listAutorise, int niveau) {
    try {
      MenuDynamique retour = null;
      if (arbre.size() != niveau) {
        retour = addFirstElement(arbre, listAutorise, niveau - 1);
      } else {
        foreach (MenuDynamique elt in listAutorise) {
          if (elt.getNiveau() == niveau + 1) {
            List<MenuDynamique> arbreNiveau = new List<MenuDynamique>();
            arbreNiveau.add(elt);
            arbre.add(arbreNiveau);
            return elt;
          }
        }
      }
      return retour;
    } catch (Exception ex) {
      throw ex;
    }
  }
  public static void getParents(HashSet<MenuDynamique> set, MenuDynamique[] tab, MenuDynamique[] total) {
    foreach (MenuDynamique elt in tab) {
      set.add(elt);
      checkParent(set, elt, total);
    }
  }
  private static void checkParent(HashSet<MenuDynamique> set, MenuDynamique elt, MenuDynamique[] total) {
    foreach (MenuDynamique em in total) {
      if (em.getId().Equals(elt.getId_pere())) {
        set.add(em);
        checkParent(set, em, total);
      }
    }
  }
  public static void getFils(HashSet<MenuDynamique> set, MenuDynamique[] tab, MenuDynamique[] total) {
    foreach (MenuDynamique elt in tab) {
      set.add(elt);
      checkFils(set, elt, total);
    }
  }
  private static void checkFils(HashSet<MenuDynamique> set, MenuDynamique elt, MenuDynamique[] total) {
    foreach (MenuDynamique em in total) {
      if (em.getId_pere() != null && em.getId_pere().Equals(elt.getId())) {
        set.add(em);
        checkFils(set, em, total);
      }
    }
  }
  public static HashSet<MenuDynamique> getParentsAndFils(MenuDynamique[] tab, MenuDynamique[] total) {
    HashSet<MenuDynamique> set = new HashSet<MenuDynamique>();
    getParents(set, tab, total);
    getFils(set, tab, total);
    return set;
  }
  public static bool containsParent(List<MenuDynamique> liste, string id) {
    bool ret = false;
    foreach (MenuDynamique elt in liste) {
      if (elt.getId_pere() != null && elt.getId_pere().Equals(id)) {
        ret = true;
        break;
      }
    }
    return ret;
  }
  public static string renderMenuHorizontal(List<List<MenuDynamique>> arbre, string currentMenu, MenuDynamique[] tabMenu, ResourceBundle RB) {
    string ret = "";
    if (arbre == null || arbre.size() == 0)
      return ret;
    int index = 0;
    HashSet<MenuDynamique> set = new HashSet<MenuDynamique>();
    if (currentMenu != null && !currentMenu.equalsIgnoreCase("")) {
      try {
        MenuDynamique m = new MenuDynamique();
        m.setId(currentMenu);
        string[] attr = { "id" };
        string[] val = { currentMenu };
        ClassMAPTable[] arrayOfClassMAPTable = AdminGen.find((ClassMAPTable[])tabMenu, attr, val);
        MenuDynamique[] tab = new MenuDynamique[1];
        if (arrayOfClassMAPTable.Length > 0) {
          tab[0] = (MenuDynamique)arrayOfClassMAPTable[0];
          getParents(set, tab, tabMenu);
        }
      } catch (Exception exception) {}
    }
    List<MenuDynamique> arbreNiveau = arbre.get(0);
    foreach (MenuDynamique elt in arbreNiveau) {
      ret = ret + renderMenuFilsHorizontal(elt, arbre, index, currentMenu, set, RB);
    }
    return ret;
  }
  public static string renderMenu(List<List<MenuDynamique>> arbre, string currentMenu, MenuDynamique[] tabMenu, ResourceBundle RB) {
    string ret = "";
    if (arbre == null || arbre.size() == 0)
      return ret;
    int index = 0;
    HashSet<MenuDynamique> set = new HashSet<MenuDynamique>();
    if (currentMenu != null && !currentMenu.equalsIgnoreCase("")) {
      try {
        MenuDynamique m = new MenuDynamique();
        m.setId(currentMenu);
        string[] attr = { "id" };
        string[] val = { currentMenu };
        ClassMAPTable[] arrayOfClassMAPTable = AdminGen.find((ClassMAPTable[])tabMenu, attr, val);
        MenuDynamique[] tab = new MenuDynamique[1];
        if (arrayOfClassMAPTable.Length > 0) {
          tab[0] = (MenuDynamique)arrayOfClassMAPTable[0];
          getParents(set, tab, tabMenu);
        }
      } catch (Exception exception) {}
    }
    List<MenuDynamique> arbreNiveau = arbre.get(0);
    ret = ret + "<div class=\"dropdown\">";
    foreach (MenuDynamique elt in arbreNiveau) {
      ret = ret + renderMenuFils(elt, arbre, index, currentMenu, set, RB);
    }
    ret = ret + "</div>";
    ret = ret + "<script>\n$(document).ready(function () {\n    // 1. RETIRER data-toggle=\"offcanvas\" via JS pour \u00E9viter les comportements natifs doubles\n    $('.sidebar-toggle').removeAttr('data-toggle');\n\n    // 2. Forcer la fermeture du menu par d\u00E9faut UNIQUEMENT sur mobile\n    if (window.innerWidth <= 768) {\n        localStorage.setItem('menuCollapse', 'true');\n    }\n\n    // 3. Restaurer l'\u00E9tat du menu au chargement\n    var savedState = localStorage.getItem('menuCollapse');\n    if (savedState === 'true') {\n        $('body').addClass('sidebar-collapse');\n        $('.treeview-menu').hide();\n    } else if (savedState === null) {\n        // Premi\u00E8re visite (sur PC) : menu OUVERT par d\u00E9faut\n        localStorage.setItem('menuCollapse', 'false');\n        $('body').removeClass('sidebar-collapse');\n    }\n\n    // 4. Nettoyer les \u00E9v\u00E9nements et g\u00E9rer le clic sur le Toggle\n    $('.sidebar-toggle').off().on('click', function(e) {\n        e.preventDefault();\n        e.stopImmediatePropagation();\n        \n        var isCollapsed = $('body').hasClass('sidebar-collapse');\n        \n        if (isCollapsed) {\n            // OUVRIR la sidebar\n            localStorage.setItem('menuCollapse', 'false');\n            $('body').removeClass('sidebar-collapse');\n        } else {\n            // FERMER la sidebar\n            localStorage.setItem('menuCollapse', 'true');\n            $('body').addClass('sidebar-collapse');\n            $('.treeview-menu').slideUp(300);\n        }\n    });\n\n    // 5. G\u00E9rer le clic sur un lien dans la sidebar\n    $('.sidebar a').on('click', function() {\n        if (window.innerWidth <= 768) {\n            // Sur mobile : refermer automatiquement le menu quand on clique sur un lien\n            localStorage.setItem('menuCollapse', 'true');\n            $('body').addClass('sidebar-collapse');\n        } else {\n            // Sur PC : ouvrir le menu complet s'il \u00E9tait ferm\u00E9 (mode ic\u00F4nes)\n            var isCollapsed = $('body').hasClass('sidebar-collapse');\n            if (isCollapsed) {\n                localStorage.setItem('menuCollapse', 'false');\n                $('body').removeClass('sidebar-collapse');\n            }\n        }\n    });\n});\n</script>";
    return ret;
  }
  public static string renderMenuFils(MenuDynamique elt, List<List<MenuDynamique>> arbre, int niveau, string currentMenu, HashSet<MenuDynamique> tabMenuParent, ResourceBundle RB) {
    string ret = "";
    List<MenuDynamique> fils = new List<MenuDynamique>();
    string classCurrent = "";
    string classeMenu = "left-menu";
    if (currentMenu != null && currentMenu.equalsIgnoreCase(elt.getId())) {
      classCurrent = " currentMenu ";
    }
    if (arbre.size() > niveau + 1) {
      List<MenuDynamique> arbreNiveauPlusUn = arbre.get(niveau + 1);
      foreach (MenuDynamique em in arbreNiveauPlusUn) {
        if (em.getId_pere() != null && em.getId_pere().Equals(elt.getId())) {
          fils.add(em);
        }
      }
      if (containsParent(arbreNiveauPlusUn, elt.getId())) {
        string style = "";
        string classUl = "";
        if (tabMenuParent.contains(elt)) {
          style = " style=\"display: block;\" ";
          classUl = " menu-open  ";
        }
        string libtemp1 = elt.getLibelle();
        if (RB.containsKey(libtemp1)) {
          libtemp1 = RB.getString(libtemp1);
        }
        string redirection = "onclick=\"window.location.href='" + getHref(elt) + "'\"";
        ret = ret + "<li><a style='display: block;padding: 8px;' href='" + getHref(elt) + "' class='" + classCurrent + " " + classeMenu + "' " + redirection + " ><i style='margin-right: 3.6px;' class='material-symbols-rounded'>" + elt.getIcone() + "</i> <span>" + libtemp1 + "</span> <i class='material-symbols-rounded pull-right'>arrow_drop_down</i></a>\n<ul class=\"treeview-menu " + classUl + "\" " + style + "  >\n";
        foreach (MenuDynamique ee in fils) {
          ret = ret + renderMenuFils(ee, arbre, niveau + 1, currentMenu, tabMenuParent, RB);
        }
        ret = ret + "</ul></li>";
      } else {
        string libtemp2 = elt.getLibelle();
        if (RB.containsKey(libtemp2)) {
          libtemp2 = RB.getString(libtemp2);
        }
        ret = ret + "<li><a href=\"" + getHref(elt) + "\" class='" + classCurrent + "' ><i class=\"material-symbols-rounded\">" + elt.getIcone() + "</i><span>" + libtemp2 + "</span></a></li>";
      }
    } else {
      string libtemp3 = elt.getLibelle();
      if (RB.containsKey(libtemp3)) {
        libtemp3 = RB.getString(libtemp3);
      }
      ret = ret + "<li><a href=\"" + getHref(elt) + "\" class='" + classCurrent + "'><i class=\"material-symbols-rounded\">" + elt.getIcone() + "</i><span>" + libtemp3 + "</span></a></li>";
    }
    return ret;
  }
  public static string renderMenuFilsHorizontal(MenuDynamique elt, List<List<MenuDynamique>> arbre, int niveau, string currentMenu, HashSet<MenuDynamique> tabMenuParent, ResourceBundle RB) {
    string ret = "";
    List<MenuDynamique> fils = new List<MenuDynamique>();
    string classCurrent = "";
    string dataToggle = "";
    string classParent = "";
    if (niveau == 0) {
      dataToggle = " type='button' data-toggle='dropdown' ";
      classParent = " btn btn-menu ";
    }
    if (currentMenu != null && currentMenu.equalsIgnoreCase(elt.getId())) {
      classCurrent = " currentMenu ";
    }
    if (arbre.size() > niveau + 1) {
      List<MenuDynamique> arbreNiveauPlusUn = arbre.get(niveau + 1);
      foreach (MenuDynamique em in arbreNiveauPlusUn) {
        if (em.getId_pere() != null && em.getId_pere().Equals(elt.getId())) {
          fils.add(em);
        }
      }
      if (containsParent(arbreNiveauPlusUn, elt.getId())) {
        string style = "";
        string classUl = "";
        if (tabMenuParent.contains(elt)) {
          style = " style=\"display: block;\" ";
          classUl = " menu-open  ";
        }
        string libtemp1 = elt.getLibelle();
        if (RB.containsKey(libtemp1)) {
          libtemp1 = RB.getString(libtemp1);
        }
        string redirection = "onclick=\"window.location.href='" + getHref(elt) + "'\"";
        ret = ret + "<li class=\"dropdown-submenu\"><a href='" + getHref(elt) + "' class='apj-menu-nouveau " + classCurrent + classParent + " dropdown-toggle' " + dataToggle + " " + redirection + " > <span>" + libtemp1 + "</span></a>\n<ul class=\"dropdown-menu " + classUl + " \" " + style + "  >\n\n";
        foreach (MenuDynamique ee in fils) {
          ret = ret + renderMenuFilsHorizontal(ee, arbre, niveau + 1, currentMenu, tabMenuParent, RB);
        }
        ret = ret + "</ul></li>";
      } else {
        string libtemp2 = elt.getLibelle();
        if (RB.containsKey(libtemp2)) {
          libtemp2 = RB.getString(libtemp2);
        }
        ret = ret + "<li tabindex=\"-1\"><a href=\"" + getHref(elt) + "\" class='" + classCurrent + classParent + "' >" + libtemp2 + "</a></li>";
      }
    } else {
      string libtemp3 = elt.getLibelle();
      if (RB.containsKey(libtemp3)) {
        libtemp3 = RB.getString(libtemp3);
      }
      ret = ret + "<li tabindex=\"-1\"><a href=\"" + getHref(elt) + "\" class='" + classCurrent + classParent + "'>" + libtemp3 + "</a></li>";
    }
    return ret;
  }
  private static string getHref(MenuDynamique em) {
    string unificateur = "?";
    if (em.getHref() != null && !em.getHref().isEmpty() && em.getHref().indexOf("?") >= 0) {
      unificateur = "&";
    }
    string ret = (em.getHref() != null && !em.getHref().isEmpty()) ? (em.getHref() + unificateur + "currentMenu=" + em.getId()) : "#";
    return ret;
  }
  public static string renderMenuEdition(List<List<MenuDynamique>> arbre) {
    string ret = "";
    if (arbre == null || arbre.isEmpty()) {
      return ret;
    }
    List<MenuDynamique> arbreNiveauZero = arbre.get(0);
    foreach (MenuDynamique item in arbreNiveauZero) {
      ret = ret + renderMenuEditionFils(item, arbre, 0);
    }
    return ret;
  }
  public static string renderMenuEditionFils(MenuDynamique elt, List<List<MenuDynamique>> arbre, int niveau) {
    string ret = "";
    List<MenuDynamique> fils = new List<MenuDynamique>();
    if (arbre.size() > niveau + 1) {
      List<MenuDynamique> arbreNiveauSuivant = arbre.get(niveau + 1);
      foreach (MenuDynamique item in arbreNiveauSuivant) {
        if (item.getId_pere() != null && item.getId_pere().Equals(elt.getId())) {
          fils.add(item);
        }
      }
      if (!fils.isEmpty()) {
        ret = ret + "<li>" + elt.getLibelle() + "<ul>";
        foreach (MenuDynamique itemFils in fils) {
          ret = ret + renderMenuEditionFils(itemFils, arbre, niveau + 1);
        }
        ret = ret + "</ul></li>";
      } else {
        ret = ret + "<li>" + elt.getLibelle() + "</li>";
      }
    } else {
      ret = ret + "<li>" + elt.getLibelle() + "</li>";
    }
    return ret;
  }
  public static MenuDynamique[] orderMenuRecurs(List<MenuDynamique> dynamMen, MenuDynamique[] di, MenuDynamique[] tabMenu, bool follow) {
    MenuDynamique[] rst = null;
    for (int i = 0; i < di.Length; i++) {
      if (!dynamMen.contains(di[i])) dynamMen.add(di[i]);
      string[] attr = { "id_pere" };
      string[] val = { di[i].getId() };
      ClassMAPTable[] cmta = AdminGen.find((ClassMAPTable[])tabMenu, attr, val);
      MenuDynamique[] tmpFils = new MenuDynamique[cmta.Length];
      for (int co = 0; co < tmpFils.Length; co++) {
        tmpFils[co] = (MenuDynamique)cmta[co];
      }
      if (tmpFils.Length != 0)
        orderMenuRecurs(dynamMen, tmpFils, tabMenu, false);
    }
    if (follow) {
      rst = new MenuDynamique[dynamMen.size()];
      int co = 0;
      foreach (MenuDynamique tmp in dynamMen) {
        rst[co] = tmp;
        co++;
      }
      return rst;
    }
    return rst;
  }
  public static List<List<MenuDynamique>> getElementMenu(HttpServletRequest request, MapUtilisateur user) {
    MenuDynamique[] interdit = null;
    MenuDynamique[] autorise = null;
    MenuDynamique[] tabMenu = null;
    List<List<MenuDynamique>> arbre = new List<List<MenuDynamique>>();
    try {
      if (request.getServletContext().getAttribute("tabMenu") != null) {
        tabMenu = (MenuDynamique[])request.getServletContext().getAttribute("tabMenu");
      } else {
        tabMenu = (MenuDynamique[])CGenUtil.rechercher(new MenuDynamique(), null, null, " order by rang");
        request.getServletContext().setAttribute("tabMenu", tabMenu);
      }
      string reketyInterdit = "select MENUDYNAMIQUE.* from MENUDYNAMIQUE inner join usermenu on usermenu.IDMENU=MENUDYNAMIQUE.ID  where interdit=1 and (refuser='*' or refuser='" + user.getRefuser() + "' OR idrole='" + user.getIdrole() + "'  ) order by MENUDYNAMIQUE.niveau,MENUDYNAMIQUE.rang asc";
      string reketyAutorise = "select MENUDYNAMIQUE.* from MENUDYNAMIQUE inner join usermenu on ( usermenu.IDMENU=MENUDYNAMIQUE.ID)  where (interdit=0 OR interdit is null) and (  refuser='*' or refuser='" + user.getRefuser() + "' OR idrole='" + user.getIdrole() + "'  ) order by MENUDYNAMIQUE.niveau,MENUDYNAMIQUE.rang asc";
      interdit = (MenuDynamique[])CGenUtil.rechercher(new MenuDynamique(), reketyInterdit);
      autorise = (MenuDynamique[])CGenUtil.rechercher(new MenuDynamique(), reketyAutorise);
      List<MenuDynamique> listInterdit = JArrays.asList(interdit);
      HashSet<MenuDynamique> listAutorise = getParentsAndFils(autorise, tabMenu);
      List<MenuDynamique> arbreNiveau = new List<MenuDynamique>();
      foreach (MenuDynamique elt in tabMenu) {
        if (!listInterdit.contains(elt) && listAutorise.contains(elt)) {
          if (arbre.isEmpty() && elt.getNiveau() != 1) {
            for (int i = 0; i < elt.getNiveau(); i++) {
              arbre.add(new List<MenuDynamique>());
            }
          }
          if (arbre.isEmpty()) {
            arbreNiveau.add(elt);
            arbre.add(arbreNiveau);
          }
          else if (arbre.size() >= elt.getNiveau()) {
            ((List<MenuDynamique>)arbre.get(elt.getNiveau() - 1)).add(elt);
          } else {
            arbreNiveau = new List<MenuDynamique>();
            arbreNiveau.add(elt);
            arbre.add(arbreNiveau);
          }
        }
      }
    } catch (Exception ex) {
      Logger.getLogger(typeof(MenuDynamique).getName()).log(Level.SEVERE, (string)null, ex);
      return null;
    }
    return arbre;
  }
  public static string renderMenu(List<List<MenuDynamique>> arbre, string currentMenu, MenuDynamique[] tabMenu) {
    string ret = "";
    if (arbre == null || arbre.size() == 0)
      return ret;
    int index = 0;
    HashSet<MenuDynamique> set = new HashSet<MenuDynamique>();
    if (currentMenu != null && !currentMenu.equalsIgnoreCase("")) {
      try {
        MenuDynamique m = new MenuDynamique();
        m.setId(currentMenu);
        string[] attr = { "id" };
        string[] val = { currentMenu };
        ClassMAPTable[] arrayOfClassMAPTable = AdminGen.find((ClassMAPTable[])tabMenu, attr, val);
        MenuDynamique[] tab = new MenuDynamique[1];
        if (arrayOfClassMAPTable.Length > 0) {
          tab[0] = (MenuDynamique)arrayOfClassMAPTable[0];
          getParents(set, tab, tabMenu);
        }
      } catch (Exception exception) {}
    }
    List<MenuDynamique> arbreNiveau = arbre.get(0);
    foreach (MenuDynamique elt in arbreNiveau) {
      ret = ret + renderMenuFils(elt, arbre, index, currentMenu, set);
    }
    return ret;
  }
  public static string renderMenuFils(MenuDynamique elt, List<List<MenuDynamique>> arbre, int niveau, string currentMenu, HashSet<MenuDynamique> tabMenuParent) {
    string ret = "";
    List<MenuDynamique> fils = new List<MenuDynamique>();
    string classCurrent = "";
    if (currentMenu != null && currentMenu.equalsIgnoreCase(elt.getId())) {
      classCurrent = " currentMenu ";
    }
    if (arbre.size() > niveau + 1) {
      List<MenuDynamique> arbreNiveauPlusUn = arbre.get(niveau + 1);
      foreach (MenuDynamique em in arbreNiveauPlusUn) {
        if (em.getId_pere() != null && em.getId_pere().Equals(elt.getId())) {
          fils.add(em);
        }
      }
      if (containsParent(arbreNiveauPlusUn, elt.getId())) {
        string style = "";
        string classUl = "";
        if (tabMenuParent.contains(elt)) {
          style = " style=\"display: block;\" ";
          classUl = " menu-open  ";
        }
        ret = ret + "<li><a href='" + getHref(elt) + "' class=' " + classCurrent + "' ><i class='material-symbols-rounded'>" + elt.getIcone() + "</i> <span>" + elt.getLibelle() + "</span> <i class='material-symbols-rounded pull-right'>arrow_drop_down</i></a>\n<ul class=\"treeview-menu " + classUl + " \" " + style + "  >\n\n";
        foreach (MenuDynamique ee in fils) {
          ret = ret + renderMenuFils(ee, arbre, niveau + 1, currentMenu, tabMenuParent);
        }
        ret = ret + "</ul></li>";
      } else {
        ret = ret + "<li><a href=\"" + getHref(elt) + "\" class='" + classCurrent + "' ><i style=\"display: block;\" class=\"material-symbols-rounded\">" + elt.getIcone() + "</i><span>" + elt.getLibelle() + "</span></a></li>";
      }
    } else {
      ret = ret + "<li><a href=\"" + getHref(elt) + "\" class='" + classCurrent + "'><i style=\"display: block;\" class=\"material-symbols-rounded\">" + elt.getIcone() + "</i><span>" + elt.getLibelle() + "</span></a></li>";
    }
    return ret;
  }
  public static string renderMenuJson(List<List<MenuDynamique>> arbre, ResourceBundle RB) {
    if (arbre == null || arbre.isEmpty()) {
      return "[]";
    }
    StringBuilder sb = new StringBuilder();
    sb.append("[");
    List<MenuDynamique> niveau1 = arbre.get(0);
    for (int i = 0; i < niveau1.size(); i++) {
      if (i > 0) sb.append(",");
      appendMenuJson(sb, niveau1.get(i), arbre, 0, RB);
    }
    sb.append("]");
    return sb.toString();
  }
  private static void appendMenuJson(StringBuilder sb, MenuDynamique elt, List<List<MenuDynamique>> arbre, int niveau, ResourceBundle RB) {
    string libelle = elt.getLibelle();
    if (RB != null && RB.containsKey(libelle)) {
      libelle = RB.getString(libelle);
    }
    sb.append("{");
    sb.append("\"id\":").append(jsonString(elt.getId())).append(",");
    sb.append("\"libelle\":").append(jsonString(libelle)).append(",");
    sb.append("\"icone\":").append(jsonString(elt.getIcone())).append(",");
    sb.append("\"href\":").append(jsonString(getHref(elt))).append(",");
    sb.append("\"description\":").append(jsonString(elt.getDescription())).append(",");
    sb.append("\"niveau\":").append(elt.getNiveau()).append(",");
    sb.append("\"fils\":[");
    if (arbre.size() > niveau + 1) {
      List<MenuDynamique> niveauSuivant = arbre.get(niveau + 1);
      bool premierFils = true;
      foreach (MenuDynamique enfant in niveauSuivant) {
        if (enfant.getId_pere() != null && enfant
          .getId_pere().Equals(elt.getId())) {
          if (!premierFils) sb.append(",");
          appendMenuJson(sb, enfant, arbre, niveau + 1, RB);
          premierFils = false;
        }
      }
    }
    sb.append("]}");
  }
  private static string jsonString(string value) {
    if (value == null) return "null";
    return "\"" + value
      .replace("\\", "\\\\")
      .replace("\"", "\\\"")
      .replace("\n", "\\n")
      .replace("\r", "\\r")
      .replace("\t", "\\t") + "\"";
  }
  /// <summary>Java equals/hashCode/toString : utilises aussi par les collections et la concatenation .NET.</summary>
  public override bool Equals(object obj) { return equals(obj); }
  public override int GetHashCode() { return hashCode(); }
  public override string ToString() { return toString(); }

    }
}

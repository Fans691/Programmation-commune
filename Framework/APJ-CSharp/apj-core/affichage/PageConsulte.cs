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
using configuration;
using mg.spat;
using service;

namespace affichage
{
    public class PageConsulte : Page
    {
  private Champ[] listeChamp;
  private ClassMAPTable critere;
  private string[] libAffichage;
  private string cssTableau = "monographe";
  private string apres;
  private string apresLienPage = "";
  private string donnee;
  private string titre;
  private bool canUploadFile = true;
  private string fichier_table_cible = "ATTACHER_FICHIER";
  private string fichier_table_procedure = "getSeq_attacher_fichier";
  private string nomClasseFilleADuplique = "";
  private string nomColonneMere = "";
  private string nomtable = "";
  string[] ordre = null;
  Button[] buttons = null;
  OngletOP[] onglets = null;
  string[] listeCritere = new string[0];
  private string dossier;
  public virtual string getPageSaisie() {
    return this.pageSaisie;
  }
  private string pageSaisie; private Dictionary<string, string[]> rubrique;
  public virtual void setPageSaisie(string pageSaisie) {
    this.pageSaisie = pageSaisie;
  }
  public virtual string getDossier() {
    return this.dossier;
  }
  public virtual void setDossier(string dossier) {
    if (dossier != null) {
      dossier = dossier.toUpperCase();
    }
    this.dossier = dossier;
  }
  public virtual Dictionary<string, string[]> getRubrique() {
    return this.rubrique;
  }
  public virtual void setRubrique(Dictionary<string, string[]> rubrique) {
    this.rubrique = rubrique;
  }
  public virtual string[] getListeCritere() {
    return this.listeCritere;
  }
  public virtual void setListeCritere(string[] listeCritere) {
    this.listeCritere = listeCritere;
    this.formu = new Formulaire();
    this.formu.setObjet(getCritere());
    this.formu.makeChampFormu(listeCritere, new string[0], 4);
    if (getReq().getParameter(listeCritere[0]) != null) {
      makeCriterePlus();
      getData();
      makeChamp();
    }
  }
  public virtual void setButtons(Button[] buttons) {
    if (buttons != null && buttons.Length > 0) {
      List<Button> buttonList = new List<Button>(JArrays.asList(buttons));
      buttonList.add(new Button(getLien() + "?but=pageupload.jsp", "&id=" + getBase().getTuppleID() + "&dossier=" + getBase().GetType().getSimpleName() + "&nomtable=ATTACHER_FICHIER&procedure=GETSEQ_ATTACHER_FICHIER&bute=" + getReq().getQueryString().split("&")[0].split("=")[1] + "&nomprj=" + getBase().GetType().getSimpleName(), "Attacher Fichier", "btn btn-info", null, null));
      this.buttons = buttonList.toArray(new Button[0]);
    } else {
      this.buttons = buttons;
    }
  }
  public virtual void setButtons(List<Button> buttons) {
    if (buttons != null && !buttons.isEmpty()) {
      buttons.add(new Button(getLien() + "?but=pageupload.jsp", "&id=" + getBase().getTuppleID() + "&dossier=" + getBase().GetType().getSimpleName() + "&nomtable=ATTACHER_FICHIER&procedure=GETSEQ_ATTACHER_FICHIER&bute=" + getReq().getQueryString().split("&")[0].split("=")[1] + "&nomprj=" + getBase().GetType().getSimpleName(), "Attacher Fichier", "btn btn-info", null, null));
      this.buttons = buttons.toArray(new Button[0]);
    } else {
      this.buttons = buttons.toArray(new Button[0]);
    }
  }
  public virtual Button[] getButtons() {
    return this.buttons;
  }
  public virtual void setOnglets(OngletOP[] onglets) {
    this.onglets = onglets;
    if (onglets != null && onglets.Length > 0) {
      for (int i = 0; i < onglets.Length; i++) {
        onglets[i].setOnePage(isOnePage());
      }
    }
  }
  public virtual void setOnglets(List<OngletOP> onglets) {
    setOnglets(onglets.toArray(new OngletOP[0]));
  }
  public virtual OngletOP[] getOnglets() {
    return this.onglets;
  }
  public virtual string[] getOrdre() {
    return this.ordre;
  }
  public virtual Button getButton(string nom) {
    for (int i = 0; i < this.buttons.Length; i++) {
      if (this.buttons[i].getNom() != null && this.buttons[i].getNom().compareToIgnoreCase(nom) == 0) {
        return this.buttons[i];
      }
    }
    return null;
  }
  public virtual string getOngletsHtml() {
    string retour = "";
    if (this.onglets != null && this.onglets.Length > 0) {
      for (int i = 0; i < this.onglets.Length; i++) {
        retour = retour + this.onglets[i].getHtml();
      }
    }
    return retour;
  }
  public virtual string getButtonsHtml() {
    string retour = "";
    if (this.buttons != null && this.buttons.Length > 0) {
      for (int i = 0; i < this.buttons.Length; i++) {
        retour = retour + this.buttons[i].getHtml();
      }
    }
    return retour;
  }
  public virtual OngletOP getOnglet(string name) {
    for (int i = 0; i < this.onglets.Length; i++) {
      if (this.onglets[i].getNom().compareToIgnoreCase(name) == 0) {
        return this.onglets[i];
      }
    }
    return null;
  }
  public virtual void setOrdre(string[] ordre) {
    this.ordre = ordre;
    Champ[] listeChamp = getListeChamp();
    Champ[] listeVaovao = new Champ[listeChamp.Length];
    int index = 0;
    foreach (string nomOrdre in ordre) {
      foreach (Champ champ in listeChamp) {
        if (champ.getNom().equalsIgnoreCase(nomOrdre)) {
          listeVaovao[index++] = champ;
          break;
        }
      }
    }
    foreach (Champ champ in listeChamp) {
      bool dejaPris = false;
      foreach (string nomOrdre in ordre) {
        if (champ.getNom().equalsIgnoreCase(nomOrdre)) {
          dejaPris = true;
          break;
        }
      }
      if (!dejaPris && index < listeVaovao.Length) {
        listeVaovao[index++] = champ;
      }
    }
    setListeChamp(listeVaovao);
  }
  public virtual string getNomColonneMere() {
    return this.nomColonneMere;
  }
  public virtual void setNomColonneMere(string nomColonneMere) {
    this.nomColonneMere = nomColonneMere;
  }
  public virtual string getNomClasseFilleADuplique() {
    return this.nomClasseFilleADuplique;
  }
  public virtual void setNomClasseFilleADuplique(string nomClasseFilleADuplique) {
    this.nomClasseFilleADuplique = nomClasseFilleADuplique;
  }
  public override string getTitre() {
    return this.titre;
  }
  public override void setTitre(string titre) {
    this.titre = titre;
  }
  public PageConsulte() {}
  public virtual bool isCanUploadFile() {
    return this.canUploadFile;
  }
  public virtual void setCanUploadFile(bool canUploadFile) {
    this.canUploadFile = canUploadFile;
  }
  public virtual string getFichier_table_cible() {
    return this.fichier_table_cible;
  }
  public virtual void setFichier_table_cible(string fichier_table_cible) {
    this.fichier_table_cible = fichier_table_cible;
  }
  public virtual string getFichier_table_procedure() {
    return this.fichier_table_procedure;
  }
  public virtual void setFichier_table_procedure(string fichier_table_procedure) {
    this.fichier_table_procedure = fichier_table_procedure;
  }
  public PageConsulte(ClassMAPTable o, HttpServletRequest req, UserEJB u) {
    setCritere(o);
    if (req != null && (req.getParameter(o.getAttributIDName()) == null || req.getParameter(o.getAttributIDName()).equalsIgnoreCase(""))) throw new Exception("Pas d identifiant");
    setReq(req);
    makeCritere();
    setUtilisateur(u);
    getData();
    makeChamp();
  }
  public virtual void getData() {
    ClassMAPTable[] result = (ClassMAPTable[])getUtilisateur().getData(getCritere(), null, null, null, "");
    if (result == null || result.Length == 0) {
      throw new Exception("Pas de resultat pour votre consultation");
    }
    result[0].setNomTable(getCritere().getNomTable());
    setBase(result[0]);
  }
  public virtual void makeChamp() {
    Champ[] listeChamp = null;
    BeanChamp[] t = ListeColonneTable.getFromListe(getBase(), null);
    listeChamp = new Champ[t.Length];
    for (int i = 0; i < t.Length; i++) {
      listeChamp[i] = new Champ(t[i].getNomColonne());
      listeChamp[i].setObjet(getBase());
      listeChamp[i].setLibelle(t[i].getLibelleAfficheAnnotation());
      object tempVal = CGenUtil.getValeurFieldByMethod(getBase(), t[i].getNomColonne());
      string valeur = JString.valueOf(tempVal);
      if (valeur != null && valeur.contains("'")) {
        valeur = valeur.replaceAll("'", "&apos;");
      }
      if (valeur != null && valeur.contains("\"")) {
        valeur = valeur.replaceAll("\"", " ");
      }
      if (tempVal == null) {
        valeur = "";
      } else if (t[i].getTypeJava().compareToIgnoreCase("java.sql.Date") == 0) {
        valeur = Utilitaire.formatterDaty(valeur);
      } else if (t[i].getTypeJava().compareToIgnoreCase("double") == 0) {
        valeur = Utilitaire.formaterAr(valeur);
      }
      listeChamp[i].setValeur(valeur);
      listeChamp[i].setUserEJB(getUtilisateur());
    }
    setListeChamp(listeChamp);
  }
  public virtual void makeCritere() {
    string valeur = getReq().getParameter(getCritere().getAttributIDName());
    FieldInfo f = CGenUtil.getField(getCritere(), getCritere().getAttributIDName());
    if ((f.getName().compareToIgnoreCase("refuser") == 0 && f.getType().Equals("int")) || f.getType().Equals("Integer")) {
      CGenUtil.setValChamp(getCritere(), f, Integer.valueOf(Integer.parseInt(valeur)));
    } else {
      CGenUtil.setValChamp(getCritere(), f, valeur);
    }
  }
  public virtual void makeCriterePlus() {
    FieldInfo id = CGenUtil.getField(getCritere(), getCritere().getAttributIDName());
    if ((id.getName().compareToIgnoreCase("refuser") == 0 && id.getType().Equals("int")) || id.getType().Equals("Integer")) {
      CGenUtil.setValChamp(getCritere(), id, Integer.valueOf(Integer.parseInt("")));
    } else {
      CGenUtil.setValChamp(getCritere(), id, "");
    }
    for (int i = 0; i < (getListeCritere()).Length; i++) {
      string valeur = getReq().getParameter(getListeCritere()[i]);
      FieldInfo f = CGenUtil.getField(getCritere(), getListeCritere()[i]);
      CGenUtil.setValChamp(getCritere(), f, valeur);
    }
  }
  public virtual Champ[] getListeChamp() {
    return this.listeChamp;
  }
  public virtual void setListeChamp(Champ[] listeChamp) {
    this.listeChamp = listeChamp;
  }
  public virtual string getDuplicateButtonJS(string pageModif, string id) {
    pageModif = pageModif.split("&")[0];
    return "<script>document.addEventListener('DOMContentLoaded', function () {\n    // Cr\u00E9ation du lien\n    const btnLink = document.createElement('a');\n\n    // Classes Bootstrap (\u00E0 adapter selon tes besoins)\n    btnLink.classList.add('btn', 'btn-secondary', 'pull-right');\n    btnLink.style.marginRight = '10px';\n\n    // Attributs de base\n    btnLink.href = '" +
      getReq().getSession().getValue("lien") + "?but=" + pageModif + "&acte=dupliquer&id=" + id + "';\n    btnLink.textContent = 'Dupliquer';\n\n    // Endroit o\u00F9 l'ins\u00E9rer\n    const container = document.querySelector('.box-footer');\n    if (container) {\n        // On cherche tous les .btn-secondary du container\n        const secondaryBtns = container.querySelectorAll('.btn-secondary');\n        if (secondaryBtns.length > 0) {\n            // On l'ins\u00E8re apr\u00E8s le DERNIER btn-secondary\n            const lastSecondary = secondaryBtns[secondaryBtns.length - 1];\n            lastSecondary.insertAdjacentElement('afterend', btnLink);\n        } else {\n            const primaryBtns = container.querySelectorAll('.btn-primary');\n            if (primaryBtns.length > 0) {\n                // Aucun secondary, on l'ins\u00E8re apr\u00E8s le DERNIER btn-primary\n                const lastPrimary = primaryBtns[primaryBtns.length - 1];\n                lastPrimary.insertAdjacentElement('afterend', btnLink);\n            } else {\n                // Ni secondary ni primary, on ajoute normalement\n                container.appendChild(btnLink);\n            }\n        }\n    }\n});</script>";
  }
  public override void makeHtml() {
    Properties prop = CynthiaConf.load();
    string temp = "";
    Type[] paramType = { typeof(int) };
    if ((getListeChamp()).Length < 13) {
      temp = temp + "<div class='row'>";
      temp = temp + "<div class='col-md-12'>";
      temp = temp + "<table class='table table-bordered'>";
      int nbChampAdditionel = 0;
      if (getChampAdditionnel() != null) nbChampAdditionel = (getChampAdditionnel()).Length;
      for (int i = 0; i < (getListeChamp()).Length + nbChampAdditionel; i++) {
        Champ champ;
        if (i < (getListeChamp()).Length) { champ = getListeChamp()[i]; }
        else { champ = getListeChamp()[i - (getListeChamp()).Length]; }
         string lienDebut = (champ.getLien() == null) ? "" : (" <a href='" + champ.getLien().getLien() + "&" + champ.getLien().getQueryString() + champ.getValeur() + "'>");
        string lienFin = (champ.getLien() == null) ? "" : "</a>";
        if (champ.getTypeData().compareToIgnoreCase("date") == 0);
        if (champ.isPhoto()) {
          temp = temp + "<tr>";
          temp = temp + "<td class='" + champ.getCssLibelle() + "'><B>" + champ.getLibelleAfficheAnnotation() + "</B></td>";
          temp = temp + "<td>" + lienDebut + "<img src='" + prop.getProperty("cdnReadUri") + champ.getValeur() + "' alt='" + champ.getValeur() + "' style='width:100%;'/>" + lienFin + " </td>";
          temp = temp + "</tr>";
        } else if (champ.getVisible() == true) {
          temp = temp + "<tr>";
          temp = temp + "<td class='" + champ.getCssLibelle() + "'><B>" + champ.getLibelleAfficheAnnotation() + "</B></td>";
          if (champ.getNom().compareToIgnoreCase("etat") == 0 && getBase() is ClassEtat) {
            temp = temp + "<td>" + lienDebut + "<b>" + ((ClassEtat)getBase()).chaineEtat() + "</b>" + lienFin + "</td>";
          } else {
            string css = "";
            if (champ.getLibelleAfficheAnnotation().contains("mail")) {
              css = "style='text-transform: lowercase;'";
            }
            temp = temp + "<td " + css + ">" + lienDebut + champ.getValeur() + lienFin + "</td>";
          }
          temp = temp + "</tr>";
        }
      }
      temp = temp + "<input type='hidden' name='id' value='" + getListeChamp()[0].getValeur() + "'/>";
      temp = temp + "</table>";
      temp = temp + "</div></div>";
    } else {
      int nb2 = (getListeChamp()).Length / 2;
      temp = temp + "<div class='row'>";
      temp = temp + "<div class='col-md-6'>";
      temp = temp + "<table class='table table-bordered'>"; int i;
      for (i = 0; i < nb2; i++) {
        Champ champ = getListeChamp()[i];
        string lienDebut = (champ.getLien() == null) ? "" : (" <a href='" + champ.getLien().getLien() + "&" + champ.getLien().getQueryString() + getListeChamp()[i].getValeur() + "'>");
        string lienFin = (champ.getLien() == null) ? "" : "</a>";
        if (getListeChamp()[i].getTypeData().compareToIgnoreCase("date") == 0);
        if (getListeChamp()[i].isPhoto()) {
          temp = temp + "<tr>";
          temp = temp + "<td class='" + getListeChamp()[i].getCssLibelle() + "'><B>" + getListeChamp()[i].getLibelleAfficheAnnotation() + "</B></td>";
          temp = temp + "<td>" + lienDebut + "<img src='" + prop.getProperty("cdnReadUri") + getListeChamp()[i].getValeur() + "' alt='" + getListeChamp()[i].getValeur() + "' style='width:100%;'/>" + lienFin + " </td>";
          temp = temp + "</tr>";
        } else if (getListeChamp()[i].getVisible() == true) {
          temp = temp + "<tr>";
          temp = temp + "<td class='" + getListeChamp()[i].getCssLibelle() + "'><B>" + getListeChamp()[i].getLibelleAfficheAnnotation() + "</B></td>";
          if (getListeChamp()[i].getNom().compareToIgnoreCase("etat") == 0 && getBase() is ClassEtat) {
            temp = temp + "<td>" + lienDebut + "<b>" + ((ClassEtat)getBase()).chaineEtat() + "</b>" + lienFin + "</td>";
          } else {
            string css = "";
            if (getListeChamp()[i].getLibelleAfficheAnnotation().contains("mail")) {
              css = "style='text-transform: lowercase;'";
            }
            temp = temp + "<td " + css + ">" + lienDebut + getListeChamp()[i].getValeur() + lienFin + "</td>";
          }
          temp = temp + "</tr>";
        }
      }
      temp = temp + "</table>";
      temp = temp + "</div>";
      temp = temp + "<div class='col-md-6'>";
      temp = temp + "<table class='table table-bordered'>";
      for (i = nb2; i < (getListeChamp()).Length; i++) {
        Champ champ = getListeChamp()[i];
        string lienDebut = (champ.getLien() == null) ? "" : (" <a href='" + champ.getLien().getLien() + "&" + champ.getLien().getQueryString() + getListeChamp()[i].getValeur() + "'>");
        string lienFin = (champ.getLien() == null) ? "" : "</a>";
        if (getListeChamp()[i].getTypeData().compareToIgnoreCase("date") == 0);
        if (getListeChamp()[i].isPhoto()) {
          temp = temp + "<tr>";
          temp = temp + "<td class='" + getListeChamp()[i].getCssLibelle() + "'><B>" + getListeChamp()[i].getLibelleAfficheAnnotation() + "</B></td>";
          temp = temp + "<td>" + lienDebut + "<img src='" + prop.getProperty("cdnReadUri") + getListeChamp()[i].getValeur() + "' alt='" + getListeChamp()[i].getValeur() + "' style='width:100%;'/>" + lienFin + " </td>";
          temp = temp + "</tr>";
        } else if (getListeChamp()[i].getVisible() == true) {
          temp = temp + "<tr>";
          temp = temp + "<td class='" + getListeChamp()[i].getCssLibelle() + "'><B>" + getListeChamp()[i].getLibelleAfficheAnnotation() + "</B></td>";
          if (getListeChamp()[i].getNom().compareToIgnoreCase("etat") == 0 && getBase() is ClassEtat) {
            temp = temp + "<td>" + lienDebut + "<b>" + ((ClassEtat)getBase()).chaineEtat() + "</b>" + lienFin + "</td>";
          } else {
            temp = temp + "<td>" + lienDebut + getListeChamp()[i].getValeur() + lienFin + "</td>";
          }
          temp = temp + "</tr>";
        }
      }
      temp = temp + "</table>";
      temp = temp + "</div>";
      temp = temp + "</div>";
    }
    setHtml(temp);
  }
  public override void makeHtmlTemplate() {
    Properties prop = CynthiaConf.load();
    string temp = "";
    Type[] paramType = { typeof(int) };
    string idObject = "";
    if (getRubrique() == null) {
      temp = temp + "<div class='fiche-details-container'>";
      for (int i = 0; i < (getListeChamp()).Length; i++) {
        if (getListeChamp()[i].getNom().equalsIgnoreCase("id")) {
          idObject = getListeChamp()[i].getValeur();
          getListeChamp()[i].setVisible(false);
        }
        if (getListeChamp()[i].getNom().equalsIgnoreCase("motsClesss")) {
          getListeChamp()[i].setVisible(false);
        }
        Champ champ = getListeChamp()[i];
        string lien = (champ.getLien() == null) ? "" : champ.getLien().getLien();
        string lienDebut = (champ.getLien() == null) ? "" : (" <a href='" + champ.getLien().getLien() + "&" + champ.getLien().getQueryString() + getListeChamp()[i].getValeur() + "'>");
        string lienFin = (champ.getLien() == null) ? "" : "</a>";
        if (getListeChamp()[i].isPhoto()) {
          temp = temp + "<div class='fiche-details' style='margin: 0px 0px 20px 0;'>";
          temp = temp + "<div class='" + getListeChamp()[i].getCssLibelle() + "'><span class=\"fiche-label Body14pxRegular\">" + Character.toUpperCase(getListeChamp()[i].getLibelleAfficheAnnotation().charAt(0)) + getListeChamp()[i].getLibelleAfficheAnnotation().substring(1) + "</span></div>";
          temp = temp + "<div>" + lienDebut + "<img src='" + prop.getProperty("cdnReadUri") + getListeChamp()[i].getValeur() + "' alt='" + getListeChamp()[i].getValeur() + "' style='width:100%;'/>" + lienFin + " </div>";
          temp = temp + "</div>";
        } else if (getListeChamp()[i].getVisible() == true) {
          temp = temp + "<div class='fiche-details' style='margin-bottom: 15px;'>";
          temp = temp + "<div class='" + getListeChamp()[i].getCssLibelle() + "'><span class=\"fiche-label Body14pxRegular\" multi-lang>" + Character.toUpperCase(getListeChamp()[i].getLibelleAfficheAnnotation().charAt(0)) + getListeChamp()[i].getLibelleAfficheAnnotation().substring(1) + "</span></div>";
          temp = temp + "<div>";
          if (getListeChamp()[i].getNom().compareToIgnoreCase("etat") == 0 && getBase() is ClassEtat) {
            temp = temp + lienDebut + "<span style=\"font-size: 14px;\" class=\"fiche-label Body14pxRegular\">" + ((ClassEtat)getBase()).getEtatText(Utilitaire.stringToInt(getListeChamp()[i].getValeur())) + "</span>" + lienFin;
          } else {
            string css = "class='h617pxSemibold fiche-details'";
            if (getListeChamp()[i].getLibelleAfficheAnnotation().contains("mail")) {
              css = "class='h617pxSemibold fiche-details lower-case'";
            }
            if (getListeChamp()[i].getValeur().Equals("")) {
              temp = temp + "<span " + css + ">-</span>";
            }
            else if (!isModalOnClick()) {
              temp = temp + "<span " + css + ">" + lienDebut + getListeChamp()[i].getValeur() + lienFin + "</span>";
            }
            else if (!lien.equalsIgnoreCase("")) {
              string lienLeger = lien.replace("module.jsp", "moduleLeger.jsp");
              string lienModal = lienLeger + "&" + champ.getLien().getQueryString() + getListeChamp()[i].getValeur();
              lienDebut = "<a href='#' onclick=\"ouvrirModal(event, '" + lienModal + "&ismodal=true','modalContent')\">";
              temp = temp + "<span " + css + ">" + lienDebut + getListeChamp()[i].getValeur() + lienFin + "</span>";
            } else {
              temp = temp + "<span " + css + ">" + getListeChamp()[i].getValeur() + "</span>";
            }
          }
          temp = temp + "</div>";
          temp = temp + "</div>";
        }
      }
      temp = temp + "</div>";
    }
    else {
      HashSet<string> champsAssignes = new HashSet<string>();
      foreach (KeyValuePair<string, string[]> entry in getRubrique().entrySet()) {
        foreach (string nomChamp in (string[])entry.getValue()) {
          champsAssignes.add(nomChamp.toLowerCase());
        }
      }
      foreach (KeyValuePair<string, string[]> entry in getRubrique().entrySet()) {
        string titreRubrique = entry.getKey();
        string[] nomsChamps = entry.getValue();
        temp = temp + "<div class='rubrique-section' style='margin-bottom: 25px;'>";
        temp = temp + "<div class='rubrique-header' style='border-bottom: 0.5px solid #e0e0e0; padding-bottom: 8px; margin-bottom: 15px;'>";
        temp = temp + "<h5 class='Body14pxSemiBold' >" + titreRubrique + "</h5>";
        temp = temp + "</div>";
        temp = temp + "<div class='fiche-details-container'>";
        for (int j = 0; j < (getListeChamp()).Length; j++) {
          if (getListeChamp()[j].getNom().equalsIgnoreCase("id")) {
            idObject = getListeChamp()[j].getValeur();
            getListeChamp()[j].setVisible(false);
          }
          if (getListeChamp()[j].getNom().equalsIgnoreCase("motsClesss")) {
            getListeChamp()[j].setVisible(false);
          }
          Champ champ = getListeChamp()[j];
          bool appartientRubrique = false;
          foreach (string nomChamp in nomsChamps) {
            if (champ.getNom().equalsIgnoreCase(nomChamp)) {
              appartientRubrique = true;
              break;
            }
          }
          if (appartientRubrique) {
            string lien = (champ.getLien() == null) ? "" : champ.getLien().getLien();
            string lienDebut = (champ.getLien() == null) ? "" : (" <a href='" + champ.getLien().getLien() + "&" + champ.getLien().getQueryString() + getListeChamp()[j].getValeur() + "'>");
            string lienFin = (champ.getLien() == null) ? "" : "</a>";
            if (getListeChamp()[j].isPhoto()) {
              temp = temp + "<div class='fiche-details' style='margin: 0px 0px 20px 0;'>";
              temp = temp + "<div class='" + getListeChamp()[j].getCssLibelle() + "'><span class=\"fiche-label Body14pxRegular\">" + Character.toUpperCase(getListeChamp()[j].getLibelleAfficheAnnotation().charAt(0)) + getListeChamp()[j].getLibelleAfficheAnnotation().substring(1) + "</span></div>";
              temp = temp + "<div>" + lienDebut + "<img src='" + prop.getProperty("cdnReadUri") + getListeChamp()[j].getValeur() + "' alt='" + getListeChamp()[j].getValeur() + "' style='width:100%;'/>" + lienFin + " </div>";
              temp = temp + "</div>";
            } else if (getListeChamp()[j].getVisible() == true) {
              temp = temp + "<div class='fiche-details' style='margin-bottom: 15px;'>";
              temp = temp + "<div class='" + getListeChamp()[j].getCssLibelle() + "'><span class=\"fiche-label Body14pxRegular\" multi-lang>" + Character.toUpperCase(getListeChamp()[j].getLibelleAfficheAnnotation().charAt(0)) + getListeChamp()[j].getLibelleAfficheAnnotation().substring(1) + "</span></div>";
              temp = temp + "<div>";
              if (getListeChamp()[j].getNom().compareToIgnoreCase("etat") == 0 && getBase() is ClassEtat) {
                temp = temp + lienDebut + "<span style=\"font-size: 14px;\" class=\"fiche-label Body14pxRegular\">" + ((ClassEtat)getBase()).getEtatText(Utilitaire.stringToInt(getListeChamp()[j].getValeur())) + "</span>" + lienFin;
              } else {
                string css = "class='h617pxSemibold fiche-details'";
                if (getListeChamp()[j].getLibelleAfficheAnnotation().contains("mail")) {
                  css = "class='h617pxSemibold fiche-details lower-case'";
                }
                if (getListeChamp()[j].getValeur().Equals("")) {
                  temp = temp + "<span " + css + ">-</span>";
                }
                else if (!isModalOnClick()) {
                  temp = temp + "<span " + css + ">" + lienDebut + getListeChamp()[j].getValeur() + lienFin + "</span>";
                }
                else if (!lien.equalsIgnoreCase("")) {
                  string lienLeger = lien.replace("module.jsp", "moduleLeger.jsp");
                  string lienModal = lienLeger + "&" + champ.getLien().getQueryString() + getListeChamp()[j].getValeur();
                  lienDebut = "<a href='#' onclick=\"ouvrirModal(event, '" + lienModal + "&ismodal=true','modalContent')\">";
                  temp = temp + "<span " + css + ">" + lienDebut + getListeChamp()[j].getValeur() + lienFin + "</span>";
                } else {
                  temp = temp + "<span " + css + ">" + getListeChamp()[j].getValeur() + "</span>";
                }
              }
              temp = temp + "</div>";
              temp = temp + "</div>";
            }
          }
        }
        temp = temp + "</div>";
        temp = temp + "</div>";
      }
      bool hasAutres = false; int i;
      for (i = 0; i < (getListeChamp()).Length; i++) {
        Champ champ = getListeChamp()[i];
        if (!champsAssignes.contains(champ.getNom().toLowerCase()) && champ.getVisible()) {
          hasAutres = true;
          break;
        }
      }
      if (hasAutres) {
        temp = temp + "<div class='rubrique-section' style='margin-bottom: 25px;'>";
        temp = temp + "<div class='rubrique-header' style='border-bottom: 0.5px solid #e0e0e0; padding-bottom: 8px; margin-bottom: 15px;'>";
        temp = temp + "<h5 class='Body14pxSemiBold' >Autres</h5>";
        temp = temp + "</div>";
        temp = temp + "<div class='fiche-details-container'>";
        for (i = 0; i < (getListeChamp()).Length; i++) {
          Champ champ = getListeChamp()[i];
          if (!champsAssignes.contains(champ.getNom().toLowerCase()) && champ.getVisible()) {
            string lien = (champ.getLien() == null) ? "" : champ.getLien().getLien();
            string lienDebut = (champ.getLien() == null) ? "" : (" <a href='" + champ.getLien().getLien() + "&" + champ.getLien().getQueryString() + getListeChamp()[i].getValeur() + "'>");
            string lienFin = (champ.getLien() == null) ? "" : "</a>";
            if (getListeChamp()[i].isPhoto()) {
              temp = temp + "<div class='fiche-details' style='margin: 0px 0px 20px 0;'>";
              temp = temp + "<div class='" + getListeChamp()[i].getCssLibelle() + "'><span class=\"fiche-label Body14pxRegular\">" + Character.toUpperCase(getListeChamp()[i].getLibelleAfficheAnnotation().charAt(0)) + getListeChamp()[i].getLibelleAfficheAnnotation().substring(1) + "</span></div>";
              temp = temp + "<div>" + lienDebut + "<img src='" + prop.getProperty("cdnReadUri") + getListeChamp()[i].getValeur() + "' alt='" + getListeChamp()[i].getValeur() + "' style='width:100%;'/>" + lienFin + " </div>";
              temp = temp + "</div>";
            } else if (getListeChamp()[i].getVisible() == true) {
              temp = temp + "<div class='fiche-details' style='margin-bottom: 15px;'>";
              temp = temp + "<div class='" + getListeChamp()[i].getCssLibelle() + "'><span class=\"fiche-label Body14pxRegular\" multi-lang>" + Character.toUpperCase(getListeChamp()[i].getLibelleAfficheAnnotation().charAt(0)) + getListeChamp()[i].getLibelleAfficheAnnotation().substring(1) + "</span></div>";
              temp = temp + "<div>";
              if (getListeChamp()[i].getNom().compareToIgnoreCase("etat") == 0 && getBase() is ClassEtat) {
                temp = temp + lienDebut + "<span style=\"font-size: 14px;\" class=\"fiche-label Body14pxRegular\">" + ((ClassEtat)getBase()).getEtatText(Utilitaire.stringToInt(getListeChamp()[i].getValeur())) + "</span>" + lienFin;
              } else {
                string css = "class='h617pxSemibold fiche-details'";
                if (getListeChamp()[i].getLibelleAfficheAnnotation().contains("mail")) {
                  css = "class='h617pxSemibold fiche-details lower-case'";
                }
                if (getListeChamp()[i].getValeur().Equals("")) {
                  temp = temp + "<span " + css + ">-</span>";
                }
                else if (!isModalOnClick()) {
                  temp = temp + "<span " + css + ">" + lienDebut + getListeChamp()[i].getValeur() + lienFin + "</span>";
                }
                else if (!lien.equalsIgnoreCase("")) {
                  string lienLeger = lien.replace("module.jsp", "moduleLeger.jsp");
                  string lienModal = lienLeger + "&" + champ.getLien().getQueryString() + getListeChamp()[i].getValeur();
                  lienDebut = "<a href='#' onclick=\"ouvrirModal(event, '" + lienModal + "&ismodal=true','modalContent')\">";
                  temp = temp + "<span " + css + ">" + lienDebut + getListeChamp()[i].getValeur() + lienFin + "</span>";
                } else {
                  temp = temp + "<span " + css + ">" + getListeChamp()[i].getValeur() + "</span>";
                }
              }
              temp = temp + "</div>";
              temp = temp + "</div>";
            }
          }
        }
        temp = temp + "</div>";
        temp = temp + "</div>";
      }
    }
    temp = temp + "<input type='hidden' name='id' value='" + getListeChamp()[0].getValeur() + "'/>";
    if (isOnePage())
    {
      temp = temp + "\n<div class=\"box-footer\">\n" + getButtonsHtml() + "</div>\n";
    }
    if (getPageSaisie() != null && !getPageSaisie().equalsIgnoreCase(""))
      temp = temp + "<a class=\"btn btn-secondary pull-right\"  href=\"module.jsp?but=facturefournisseur/dmdachat/dmdachat-saisie.jsp&acte=dupliquer&id=" + idObject + "\" style=\"margin-left: 1em; margin-top: 1.2em;\">Dupliquer</a>";
    setHtml(temp);
  }
  public virtual string getValeurByNom(string nomChamp) {
    return CGenUtil.getValeurFieldByMethod(getBase(), nomChamp).toString();
  }
  public virtual void setCritere(ClassMAPTable critere) {
    this.critere = critere;
  }
  public virtual ClassMAPTable getCritere() {
    return this.critere;
  }
  public virtual void setLibAffichage(string[] libAffichag) {
    for (int i = 0; i < libAffichag.Length; i++) {
      Champ c = getListeChamp()[i];
      c.setLibelle(libAffichag[i]);
    }
  }
  public virtual string[] getLibAffichage() {
    return this.libAffichage;
  }
  public virtual void setCssTableau(string cssTableau) {
    this.cssTableau = cssTableau;
  }
  public virtual string getCssTableau() {
    return this.cssTableau;
  }
  public virtual string getBasPage() {
    string uploadXhtml = isCanUploadFile() ? ("<td style=\"padding:5px;\"><a class=\"btn btn-success\" href=\"" + getReq().getSession().getAttribute("lien") + "?but=pageupload.jsp&id=" + getReq().getParameter("id") + "&nomtable=" + this.fichier_table_cible + "&procedure=" + this.fichier_table_procedure + "&bute=" + getReq().getParameter("but") + "\">Attacher fichier</a></td>") : "";
    string retour = "";
    retour = retour + "<table border=0 cellpadding=0 cellspacing=0 align=center style=\"text-align: center;\">";
    retour = retour + "<tr>" + uploadXhtml + "<td style=\"padding:5px;\"><form action=\"" + getReq().getSession().getAttribute("lien") + "?but=apresTarif.jsp\" method=\"POST\"><input type=\"hidden\" name=\"nomClasseFille\" value=\"" + getNomClasseFilleADuplique() + "\"><input type=\"hidden\" name=\"nomColonneMere\" value=\"" + getNomColonneMere() + "\"><input type=\"hidden\" name=\"bute\" value=\"" + getReq().getParameter("but") + "\"><input type=\"hidden\" name=\"id\" value=\"" + getReq().getParameter("id") + "\"><input type=\"hidden\" name=\"rajoutLien\" value=\"id\"><input type=\"hidden\" name=\"acte\" value=\"dupliquer\"><input type=\"hidden\" name=\"nomtable\" value=\"" + getNomtable() + "\"><input type=\"hidden\" name=\"classe\" value=\"" + getCritere().getClassName() + "\"><td style=\"padding:5px;\"><form action=\"../ExportServlet\" method=\"POST\"><input type=\"hidden\" name=\"but\" value=\"" + getReq().getParameter("but") + "\"><input type=\"hidden\" name=\"titre\" value=\"" + getTitre() + "\"><input type=\"hidden\" name=\"htmlcontent\" value=\"" + getHtml() + "\"></form></td>";
    if (getBase().GetType().getSuperclass().getSimpleName() != null && getBase().GetType().getSuperclass().getSimpleName().compareToIgnoreCase("ClassEtat") == 0) {
      retour = retour + "<td style=\"padding:5px;\"><form action=\"" + getReq().getSession().getAttribute("lien") + "?but=apresTarif.jsp\" method=\"POST\"><input type=\"hidden\" name=\"bute\" value=\"" + getReq().getParameter("but") + "\"><input type=\"hidden\" name=\"id\" value=\"" + getReq().getParameter("id") + "\"><input type=\"hidden\" name=\"rajoutLien\" value=\"id\"><input type=\"hidden\" name=\"acte\" value=\"annulerVisa\"><input type=\"hidden\" name=\"nomtable\" value=\"" + getNomtable() + "\"><input type=\"hidden\" name=\"classe\" value=\"" + getCritere().getClassName() + "\">";
      retour = retour + "</form></td>";
    }
    retour = retour + "</tr>";
    retour = retour + "</table>";
    return retour;
  }
  public virtual string getBasPageSansUpload() {
    string retour = "";
    retour = retour + "<table border=0 cellpadding=0 cellspacing=0 align=center style=\"text-align: center;\">";
    retour = retour + "<tr><td style=\"padding:5px;\"><form action=\"../ExportServlet\" method=\"POST\"><input type=\"hidden\" name=\"but\" value=\"" + getReq().getParameter("but") + "\"><input type=\"hidden\" name=\"titre\" value=\"" + getTitre() + "\"><input type=\"hidden\" name=\"htmlcontent\" value=\"" + getHtml() + "\"><button type=\"submit\" class=\"btn btn-warning\">Export PDF</button></form></td>";
    retour = retour + "</tr>";
    retour = retour + "</table>";
    return retour;
  }
  public virtual void setApres(string apres) {
    this.apres = apres;
  }
  public virtual string getApres() {
    return this.apres;
  }
  public virtual void setApresLienPage(string apresLienPage) {
    this.apresLienPage = apresLienPage;
  }
  public virtual string getApresLienPage() {
    return this.apresLienPage;
  }
  public virtual void setDonnee(string d) {
    getReq().getSession().setAttribute("donnee", d);
  }
  public virtual string getDonnee() {
    return this.donnee;
  }
  public virtual string getNomtable() {
    return this.nomtable;
  }
  public virtual void setNomtable(string nomtable) {
    this.nomtable = nomtable;
  }
  public virtual Champ getChampByName(string nomChamp) {
    for (int i = 0; i < (getListeChamp()).Length; i++) {
      if (getListeChamp()[i].getNom().compareToIgnoreCase(nomChamp) == 0) {
        return getListeChamp()[i];
      }
    }
    return null;
  }
  public virtual string getHtmlAttacherFichier() {
    string html = "";
    string dossier = getBase().GetType().getSimpleName();
    if (getDossier() != null) {
      dossier = getDossier();
    }
    AttacherFichier[] fichiers = UploadService.getUploadFile(getReq().getParameter("id"));
    html = html + "<div class=\"row m-0 attache-fichier\">\n<div class=\"col-md-12 nopadding bottom-vente-fiche\">\n    <div class=\"box\">\n        <h2 class=\"box-title\">Les fichiers attach&eacute;s</h2>\n        <div class=\"box-body\">\n            <table class=\"table table-striped table-bordered table-condensed tree\" style=\"color: #4e4e4e;\">\n                <thead>\n                    <tr>\n                        <th class='contenuetable '></th>\n                        <th class='contenuetable ' style='width:20%'>Aper&ccedil;u</th>\n                        <th class='contenuetable '>Libell&eacute;</th>\n                        <th class='contenuetable '>Fichier</th>\n                        <th class='contenuetable '>Date d`upload</th>\n                        <th class='contenuetable '>T&eacute;l&eacute;charger</th>\n                     </tr>\n                </thead>\n                <tbody>";
    if (fichiers == null || fichiers.Length == 0) {
      html = html + "<tr>\n    <td colspan=\"3\" style=\"text-align: center;\"><strong>Aucun fichier</strong></td>\n</tr>";
    }
    else {
      foreach (AttacherFichier fichier in fichiers)
      {
        html = html + "<tr class=\"treegrid-1 treegrid-expanded\">\n    <td><span class=\"treegrid-expander glyphicon glyphicon-minus\"></span></td>\n    <td><img class='preview-img' onclick=\"openPreview(this.src)\" name=" + fichier.getChemin() + " id=" + fichier.getChemin() + " src=\"/dossier/async/" + dossier + "/" + fichier.getChemin() + "\" style=\"width:100%;\"></td>\n    <td>" + fichier.getChemin() + "</td>\n    <td>" + Utilitaire.champNull(fichier.getLibelle()) + "</td>\n    <td>" + fichier.getDaty() + "</td>\n    <td>\n        <a href=\"" + getReq().getContextPath() + "/FileManager2?parent=/" + dossier + "/" + fichier.getChemin() + "\" class=\"btn btn-success\" >T&eacute;l&eacute;charger</a>\n    </td>\n</tr>";
      }
    }
    html = html + "</tbody>\n\n                </table>\n            </div>\n        </div>\n    </div>\n</div>\n<div id=\"imageModal\" class=\"modal\">\n    <span class=\"close\" onclick=\"closePreview()\">&times;</span>\n    <img class=\"modal-content\" id=\"modalImage\">\n</div><script>\nfunction openPreview(src) {\n    const modal = document.getElementById(\"imageModal\");\n    const modalImg = document.getElementById(\"modalImage\");\n\n    modal.style.display = \"flex\";\n    modalImg.src = src;\n}\n\nfunction closePreview() {\n    document.getElementById(\"imageModal\").style.display = \"none\";\n}\ndocument.getElementById(\"imageModal\").onclick = function (e) {\n    if (e.target === this) closePreview();\n};\n</script>\n<style>\n#imageModal {\n    display: none;              /* cach\u00E9 par d\u00E9faut */\n    position: fixed;\n    inset: 0;\n    background: rgba(0,0,0,0.4);\n\n    /* centrage */\n    justify-content: center;\n    align-items: center;\n}</style>";
    return html;
  }
    }
}

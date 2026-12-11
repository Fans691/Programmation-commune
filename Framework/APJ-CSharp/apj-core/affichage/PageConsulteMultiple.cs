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
    public class PageConsulteMultiple : Page
    {
  private Champ[] listeChamp;
  private Champ[][] listeChampfle;
  private ClassMAPTable critere;
  private ClassMAPTable criterefille;
  private ClassMAPTable[] listeFille;
  private string[] libAffichage;
  private string[] libAffichagefille;
  private string cssTableau = "monographe";
  private string apres;
  private string apresLienPage = "";
  private string donnee;
  private string bute = "";
  private string titre;
  private bool canUploadFile = true;
  private string fichier_table_cible = "ATTACHER_FICHIER";
  private string fichier_table_procedure = "getSeq_attacher_fichier";
  private string nomClasseFilleADuplique = "";
  private string nomColonneMere = "";
  private string nomTableBudget = "";
  public virtual string getNomTableBudget() {
    return this.nomTableBudget;
  }
  public virtual void setNomTableBudget(string nomTableBudget) {
    this.nomTableBudget = nomTableBudget;
  }
  public virtual string getBute() {
    return this.bute;
  }
  public virtual string[] getLibAffichagefille() {
    return this.libAffichagefille;
  }
  public virtual void setLibAffichagefille(string[] libAffichagefille) {
    if (getListeChampfle() != null && (getListeChampfle()).Length > 0 && (getListeChampfle()[0]).Length > 0) {
      for (int i = 0; i < (getListeChampfle()[0]).Length; i++) {
        Champ c = getListeChampfle()[0][i];
        c.setLibelle(libAffichagefille[i]);
      }
    }
  }
  public virtual void setBute(string bute) {
    this.bute = bute;
  }
  public virtual Champ[][] getListeChampfle() {
    return this.listeChampfle;
  }
  public virtual void setListeChampfle(Champ[][] listeChampfle) {
    this.listeChampfle = listeChampfle;
  }
  public virtual ClassMAPTable[] getListeFille() {
    return this.listeFille;
  }
  public virtual void setListeFille(ClassMAPTable[] listeFille) {
    this.listeFille = listeFille;
  }
  public virtual Champ[] getListeChamp() {
    return this.listeChamp;
  }
  public virtual void setListeChamp(Champ[] listeChamp) {
    this.listeChamp = listeChamp;
  }
  public virtual ClassMAPTable getCritere() {
    return this.critere;
  }
  public virtual void setCritere(ClassMAPTable critere) {
    this.critere = critere;
  }
  public virtual ClassMAPTable getCriterefille() {
    return this.criterefille;
  }
  public virtual void setCriterefille(ClassMAPTable criterefille) {
    this.criterefille = criterefille;
  }
  public virtual string[] getLibAffichage() {
    return this.libAffichage;
  }
  public virtual void setLibAffichage(string[] libAffichage) {
    for (int i = 0; i < libAffichage.Length; i++) {
      Champ c = getListeChamp()[i];
      c.setLibelle(libAffichage[i]);
    }
  }
  public virtual string getApresLienPage() {
    return this.apresLienPage;
  }
  public virtual void setApresLienPage(string apresLienPage) {
    this.apresLienPage = apresLienPage;
  }
  public PageConsulteMultiple(ClassMAPTable o, ClassMAPTable fille, string nomColMere, HttpServletRequest req, UserEJB u) {
    try {
      setCritere(o);
      setCriterefille(fille);
      setNomColonneMere(nomColMere);
      setReq(req);
      makeCritere();
      setUtilisateur(u);
      getData();
      makeChamp();
    }
    catch (Exception ex) {
      ex.printStackTrace();
      throw new Exception(ex.getMessage());
    }
  }
  public virtual void getData() {
    ClassMAPTable[] result = (ClassMAPTable[])getUtilisateur().getData(getCritere(), null, null, null, "");
    ClassMAPTable[] resultfille = (ClassMAPTable[])getUtilisateur().getData(getCriterefille(), null, null, null, " and " + getNomColonneMere() + " = '" + getCritere().getTuppleID() + "'");
    if (result == null || result.Length == 0) {
      throw new Exception("Pas de resultat pour votre consultation");
    }
    setBase(result[0]);
    setListeFille(resultfille);
  }
  public virtual void makeChamp() {
    try {
      Champ[] listeChamp = null;
      Champ[][] listeChampfle = (Champ[][])null;
      BeanChamp[] t = ListeColonneTable.getFromListe(getBase(), null);
      listeChamp = new Champ[t.Length];
      for (int i = 0; i < t.Length; i++) {
        listeChamp[i] = new Champ(t[i].getNomColonne());
        listeChamp[i].setLibelle(t[i].getNomColonne());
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
      }
      setListeChamp(listeChamp);
      BeanChamp[] tfle = ListeColonneTable.getFromListe(getCriterefille(), null);
      int tmpIndice = 0;
      if (this.listeFille.Length > 0) {
        listeChampfle = JArrays.newMatrix<Champ>(this.listeFille.Length, tfle.Length);
        for (int j = 0; j < this.listeFille.Length; j++) {
          listeChampfle[j] = new Champ[tfle.Length];
          for (int k = 0; k < tfle.Length; k++) {
            listeChampfle[j][k] = new Champ(tfle[k].getNomColonne());
            listeChampfle[j][k].setLibelle(tfle[k].getNomColonne());
            object tempVal = CGenUtil.getValeurFieldByMethod(this.listeFille[j], tfle[k].getNomColonne());
            string valeur = JString.valueOf(tempVal);
            if (valeur != null && valeur.contains("'")) {
              valeur = valeur.replaceAll("'", "&apos;");
            }
            if (valeur != null && valeur.contains("\"")) {
              valeur = valeur.replaceAll("\"", " ");
            }
            if (tempVal == null) {
              valeur = "";
            } else if (tfle[k].getTypeJava().compareToIgnoreCase("java.sql.Date") == 0) {
              valeur = Utilitaire.formatterDaty(valeur);
            } else if (tfle[k].getTypeJava().compareToIgnoreCase("double") == 0) {
              valeur = Utilitaire.formaterAr(valeur);
            }
            listeChampfle[j][k].setValeur(valeur);
            tmpIndice++;
          }
        }
      } else {
        listeChampfle = JArrays.newMatrix<Champ>(1, tfle.Length);
        for (int j = 0; j < 1; j++) {
          listeChampfle[j] = new Champ[tfle.Length];
          for (int k = 0; k < tfle.Length; k++) {
            listeChampfle[j][k] = new Champ(tfle[k].getNomColonne());
            listeChampfle[j][k].setLibelle(tfle[k].getNomColonne());
            tmpIndice++;
          }
        }
      }
      setListeChampfle(listeChampfle);
    } catch (Exception ex) {
      ex.printStackTrace();
      throw new Exception(ex.getMessage());
    }
  }
  public virtual void makeCritere() {
    string valeur = getReq().getParameter(getCritere().getAttributIDName());
    FieldInfo f = CGenUtil.getField(getCritere(), getCritere().getAttributIDName());
    CGenUtil.setValChamp(getCritere(), f, valeur);
  }
  public override void makeHtml() {
    try {
      string temp = "";
      Type[] paramType = { typeof(int) };
      if ((getListeChamp()).Length < 13) {
        temp = temp + "<div class='row'>";
        temp = temp + "<div class='col-md-3'></div><div class='col-md-6'><div class='box'><div class='box-title with-border' style='margin-top:-100px;'><h1 class='box-title'><a onclick='history.back()'><i class='fa fa-arrow-circle-left'></i></a>" + getTitre() + " " + getCritere().getTuppleID() + "</h1></div><div class='box-body'>";
        temp = temp + "<table class='table table-bordered'>";
        for (int i = 0; i < (getListeChamp()).Length; i++) {
          Champ champ = getListeChamp()[i];
          string lienDebut = (champ.getLien() == null) ? "" : (" <a href='" + champ.getLien().getLien() + "&" + champ.getLien().getQueryString() + getListeChamp()[i].getValeur() + "'>");
          string lienFin = (champ.getLien() == null) ? "" : "</a>";
          if (getListeChamp()[i].getTypeData().compareToIgnoreCase("date") == 0);
          if (getListeChamp()[i].isPhoto()) {
            temp = temp + "<tr>";
            temp = temp + "<td class='" + getListeChamp()[i].getCssLibelle() + "'><B>" + getListeChamp()[i].getLibelle() + "</B></td>";
            temp = temp + "</tr>";
          } else if (getListeChamp()[i].getVisible() == true) {
            temp = temp + "<tr>";
            temp = temp + "<td class='" + getListeChamp()[i].getCssLibelle() + "'><B>" + getListeChamp()[i].getLibelle() + "</B></td>";
            if (getListeChamp()[i].getNom().compareToIgnoreCase("etat") == 0 && getBase() is ClassEtat) {
              temp = temp + "<td>" + lienDebut + "<b>" + ((ClassEtat)getBase()).getEtatText(Utilitaire.stringToInt(getListeChamp()[i].getValeur())) + "</b>" + lienFin + "</td>";
            } else {
              temp = temp + "<td>" + lienDebut + getListeChamp()[i].getValeur() + lienFin + "</td>";
            }
            temp = temp + "</tr>";
          }
        }
        temp = temp + "<input type='hidden' name='id' value='" + getListeChamp()[0].getValeur() + "'/>";
        temp = temp + "</table>";
        temp = temp + "<br/></div></div></div></div>";
      } else {
        int nb2 = (getListeChamp()).Length / 2;
        temp = temp + "<div class='row'>";
        temp = temp + "<div class='col-md-12'><div><div class='box'><div class='box-title with-border' style='margin-top:-100px;'><h1 class='box-title'><a onclick='history.back()'><i class='fa fa-arrow-circle-left'></i></a>" + getTitre() + " " + getCritere().getTuppleID() + "</h1></div><div class='box-body'>";
        temp = temp + "<div class='col-md-6'>";
        temp = temp + "<table class='table table-bordered'>";
        int i;
        for (i = 0; i < nb2; i++) {
          Champ champ = getListeChamp()[i];
          string lienDebut = (champ.getLien() == null) ? "" : (" <a href='" + champ.getLien().getLien() + "&" + champ.getLien().getQueryString() + getListeChamp()[i].getValeur() + "'>");
          string lienFin = (champ.getLien() == null) ? "" : "</a>";
          if (getListeChamp()[i].getTypeData().compareToIgnoreCase("date") == 0);
          if (getListeChamp()[i].isPhoto()) {
            temp = temp + "<tr>";
            temp = temp + "<td class='" + getListeChamp()[i].getCssLibelle() + "'><B>" + getListeChamp()[i].getLibelle() + "</B></td>";
            temp = temp + "</tr>";
          } else if (getListeChamp()[i].getVisible() == true) {
            temp = temp + "<tr>";
            temp = temp + "<td class='" + getListeChamp()[i].getCssLibelle() + "'><B>" + getListeChamp()[i].getLibelle() + "</B></td>";
            if (getListeChamp()[i].getNom().compareToIgnoreCase("etat") == 0 && getBase() is ClassEtat) {
              temp = temp + "<td>" + lienDebut + "<b>" + ((ClassEtat)getBase()).getEtatText(Utilitaire.stringToInt(getListeChamp()[i].getValeur())) + "</b>" + lienFin + "</td>";
            } else {
              temp = temp + "<td>" + lienDebut + getListeChamp()[i].getValeur() + lienFin + "</td>";
            }
            temp = temp + "</tr>";
          }
        }
        temp = temp + "<input type='hidden' name='id' value='" + getListeChamp()[0].getValeur() + "'/>";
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
            temp = temp + "<td class='" + getListeChamp()[i].getCssLibelle() + "'><B>" + getListeChamp()[i].getLibelle() + "</B></td>";
            temp = temp + "</tr>";
          } else if (getListeChamp()[i].getVisible() == true) {
            temp = temp + "<tr>";
            temp = temp + "<td class='" + getListeChamp()[i].getCssLibelle() + "'><B>" + getListeChamp()[i].getLibelle() + "</B></td>";
            if (getListeChamp()[i].getNom().compareToIgnoreCase("etat") == 0 && getBase() is ClassEtat) {
              temp = temp + "<td>" + lienDebut + "<b>" + ((ClassEtat)getBase()).getEtatText(Utilitaire.stringToInt(getListeChamp()[i].getValeur())) + "</b>" + lienFin + "</td>";
            } else {
              temp = temp + "<td>" + lienDebut + getListeChamp()[i].getValeur() + lienFin + "</td>";
            }
            temp = temp + "</tr>";
          }
        }
        temp = temp + "</table>";
        temp = temp + "</div>";
        temp = temp + "<br/></div></div></div></div></div>";
      }
      if (getListeChampfle() != null && (getListeChampfle()).Length > 0) {
        temp = temp + "<div class='row'>";
        temp = temp + "<div class='row col-md-12'>";
        temp = temp + "<div class='box'>";
        temp = temp + "<div class='box box-primary'>";
        temp = temp + "<div class='box-body'>";
        temp = temp + "<table class=\"table table-bordered\">";
        temp = temp + "<tr>";
        for (int i = 0; i < (getListeChampfle()[0]).Length; i++) {
          Champ c = getListeChampfle()[0][i];
          if (c.getNom().compareToIgnoreCase("etat") != 0 || !(getCriterefille() is ClassEtat))
          {
            if (c.getVisible() == true) {
              c.setAutre("tabindex='" + (i + 1) + "'" + c.getAutre());
              temp = temp + "<th style='background-color:#bed1dd' ><label for='" + getListeChampfle()[0][i].getLibelle() + "' " + c.getAutre() + ">" + getListeChampfle()[0][i].getLibelle() + "</label></th>";
            }
          }
        }
        temp = temp + "</tr>";
        for (int iLigne = 0; iLigne < (getListeFille()).Length; iLigne++) {
          string troisiemeTd = "";
          temp = temp + "<tr>";
          for (int iCol = 0; iCol < (getListeChampfle()[iLigne]).Length; iCol++) {
            Champ ch = getListeChampfle()[iLigne][iCol];
            string lienDebut = (ch.getLien() == null) ? "" : (" <a href='" + ch.getLien().getLien() + "&" + ch.getLien().getQueryString() + ch.getValeur() + "'>");
            string lienFin = (ch.getLien() == null) ? "" : "</a>";
            if (ch.getNom().compareToIgnoreCase("etat") != 0 || !(getCriterefille() is ClassEtat))
            {
              if (getListeChampfle()[0][iCol].getVisible() == true) {
                if (ch.getNom().compareToIgnoreCase("etat") == 0 && getCriterefille() is ClassEtat) {
                  temp = temp + "<td>" + lienDebut + "<b>" + ((ClassEtat)getCriterefille()).getEtatText(Utilitaire.stringToInt(ch.getValeur())) + "</b>" + lienFin + "</td>";
                } else {
                  temp = temp + "<td>" + lienDebut + ch.getValeur() + lienFin + "</td>";
                }
              }
            }
          }
          temp = temp + "<td><a href='" + getLien() + "?but=apresInsertMultiple.jsp&idmultiple=" + getListeFille()[iLigne].getTuppleID() + "&acte=deleteMultiple&classe=" + getCriterefille().GetType().getName() + "&idmere=" + getBase().getTuppleID() + "&bute=" + getBute() + "'><span class='glyphicon glyphicon-remove'></span></a></td>";
          temp = temp + "</tr>";
        }
        temp = temp + "</table>";
        temp = temp + "</div>";
        temp = temp + "<div class='box-footer'>";
        temp = temp + "</div>";
        temp = temp + "</div>";
        temp = temp + "</div>";
        temp = temp + "</div>";
        temp = temp + "</div>";
      }
      setHtml(temp);
    } catch (Exception ex) {
      ex.printStackTrace();
    }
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
  public PageConsulteMultiple() {}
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
  public virtual Champ getChampByName(string nomChamp) {
    for (int i = 0; i < (getListeChamp()).Length; i++) {
      if (getListeChamp()[i].getNom().compareToIgnoreCase(nomChamp) == 0) {
        return getListeChamp()[i];
      }
    }
    return null;
  }
  public virtual Champ getChampFilleByName(string nomChamp) {
    for (int i = 0; i < (getListeChampfle()[0]).Length; i++) {
      if (getListeChampfle()[0][i].getNom().compareToIgnoreCase(nomChamp) == 0) {
        return getListeChampfle()[0][i];
      }
    }
    return null;
  }
  public virtual string getBasPagePask() {
    string uploadXhtml = isCanUploadFile() ? ("<td style=\"padding:5px;\"><a class=\"btn btn-success\" href=\"" + getReq().getSession().getAttribute("lien") + "?but=pageupload.jsp&id=" + getReq().getParameter("id") + "&nomtable=" + this.fichier_table_cible + "&procedure=" + this.fichier_table_procedure + "&bute=" + getReq().getParameter("but") + "\">Attacher fichier</a></td>") : "";
    string retour = "";
    retour = retour + "<table border=0 cellpadding=0 cellspacing=0 align=center style=\"text-align: center;\">";
    retour = retour + "<tr>" + uploadXhtml;
    retour = retour + "</tr>";
    retour = retour + "</table>";
    return retour;
  }
    }
}

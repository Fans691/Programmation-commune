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
    public class TableauRechercheGroupe : TableauRecherche
    {
  List<string> ligne = new List<string>();
  List<string> colonne = new List<string>();
  Dictionary<string, ValeurCroises> valeur = new Dictionary<string, ValeurCroises>();
  Dictionary<string, ValeurCroises> somme = new Dictionary<string, ValeurCroises>();
  private ValeurCroises sommeGenerale;
  string[] attrLig;
  string[] attrColonne;
  public virtual void setPageProprietaire(PageRechercheGroupe pageProprietaire) {
    this.pageProprietaire = pageProprietaire;
  }
  int nombreMesures; private PageRechercheGroupe pageProprietaire; private bool dndAffiche;
  public virtual void setAttrLig(string[] a) {
    this.attrLig = a;
  }
  public virtual void setAttrColonne(string[] c) {
    this.attrColonne = c;
  }
  public virtual void setAttrLigneColonne(string[] lign, string[] colonne) {
    List<string> ligne = new List<string>();
    for (int i = 0; i < lign.Length; i++) {
      if (Utilitaire.estIlDedans(lign[i], colonne) == -1)
      {
        ligne.add(lign[i]);
      }
    }
    setAttrLig(getAttr(ligne));
    setAttrColonne(colonne);
  }
  public virtual void setAttrLigneColonne(string[] c) {
    List<string> col = new List<string>();
    List<string> ligne = new List<string>();
    for (int i = 0; i < c.Length; i++) {
      if (i % 2 == 0) {
        ligne.add(c[i]);
      }
      else {
        col.add(c[i]);
      }
    }
    setAttrLig(getAttr(ligne));
    setAttrColonne(getAttr(col));
  }
  public static string[] getAttr(List<string> c) {
    string[] attr = new string[c.size()];
    c.toArray(attr);
    return attr;
  }
  public TableauRechercheGroupe(ClassMAPTable[] liste, string[] attrLigneC, string[] attrCentre, string lien) {
    this.nombreMesures = (attrCentre == null) ? 0 : attrCentre.Length;
    setAttrLigneColonne(attrLigneC);
    transformer(liste, attrCentre, lien);
    setValeurEtiquette(getValeur());
  }
  public override string getHtml() {
    StringBuilder sortie = new StringBuilder();
    if (this.pageProprietaire != null && this.pageProprietaire
      .isAfficherDnDAutomatique() && !this.dndAffiche) {
      this.dndAffiche = true;
      sortie.append(this.pageProprietaire.getDragAndDropColumnChangerHtml(this.pageProprietaire.getIdentifiantFormulaire()));
    }
    sortie.append(base.getHtml());
    return sortie.toString();
  }
  public virtual void afficher(string[] aAfficher) {
    for (int i = 0; i < aAfficher.Length; i++)
    {
      Console.WriteLine("a Afficher " + aAfficher[i]);
    }
  }
  public TableauRechercheGroupe(ClassMAPTable[] liste, string[] attrLigne, string[] attrCol, string[] attrCentre, string lien) {
    this.nombreMesures = (attrCentre == null) ? 0 : attrCentre.Length;
    setAttrLigneColonne(attrLigne, attrCol);
    transformer(liste, attrCentre, lien);
    setValeurEtiquette(getValeur());
  }
  public virtual void transformer(ClassMAPTable[] liste, string[] attrCentre, string lie) {
    if (liste.Length == 0)
      return;  string lien = lie;
    double[] totalGeneral = new double[attrCentre.Length];
    for (int i = 0; i < liste.Length; i++) {
      double[] valeurCentre = new double[attrCentre.Length];
      for (int iCentre = 0; iCentre < attrCentre.Length; iCentre++) {
        valeurCentre[iCentre] = JDouble.valueOf(JString.valueOf(CGenUtil.getValeurFieldByMethod(liste[i], attrCentre[iCentre])));
        totalGeneral[iCentre] = totalGeneral[iCentre] + valeurCentre[iCentre];
      }
      string lig = transformer(liste[i], this.attrLig);
      string col = transformer(liste[i], this.attrColonne);
      if (!estDejaDansListe(this.ligne, lig))
      {
        this.ligne.add(lig);
      }
      if (!estDejaDansListe(this.colonne, col))
      {
        this.colonne.add(col);
      }
      ValeurCroises valCroise = new ValeurCroises(valeurCentre, lien + makeLien(lig, col));
      this.valeur.put(lig + "::" + col, valCroise);
      getSomme(lig, valeurCentre, lien + makeLien(lig, ""));
      getSomme(col, valeurCentre, lien + makeLien("", col));
    }
    this.sommeGenerale = new ValeurCroises(totalGeneral, lien);
  }
  public virtual void getSomme(string ligCol, double[] valeur, string lien) {
    ValeurCroises efaAo = this.somme.get(ligCol);
    if (efaAo != null) {
      double[] nouvelleVal = new double[valeur.Length];
      for (int i = 0; i < valeur.Length; i++)
      {
        nouvelleVal[i] = efaAo.getListeVal()[i] + valeur[i];
      }
      efaAo.setListeVal(nouvelleVal);
    }
    else {
      this.somme.put(ligCol, new ValeurCroises(valeur, lien));
    }
  }
  public virtual void getSomme(string ligCol, double valeur, string lien) {
    ValeurCroises efaAo = this.somme.get(ligCol);
    if (efaAo != null) {
      efaAo.setValeur(efaAo.getValeur() + valeur);
    }
    else {
      this.somme.put(ligCol, new ValeurCroises(valeur, lien));
    }
  }
  public virtual string makeLien(string ligne, string colonne) {
    string[] listeL = getAttrSansSep(ligne);
    string[] listeC = getAttrSansSep(colonne);
    string retour = "";
    if (ligne != null && ligne.compareToIgnoreCase("") != 0)
    {
      for (int l = 0; l < this.attrLig.Length && l < listeL.Length; l++)
      {
        retour = retour + "&" + this.attrLig[l] + "=" + ValeurEtiquette.formatter(listeL[l]);
      }
    }
    if (colonne != null && colonne.compareToIgnoreCase("") != 0)
    {
      for (int c = 0; c < this.attrColonne.Length && c < listeC.Length; c++)
      {
        retour = retour + "&" + this.attrColonne[c] + "=" + ValeurEtiquette.formatter(listeC[c]);
      }
    }
    return retour;
  }
  public static void init(ValeurEtiquette[][] retour) {
    for (int i = 0; i < retour.Length; i++) {
      for (int j = 0; j < (retour[i]).Length; j++)
      {
        retour[i][j] = new ValeurEtiquette("", "");
      }
    }
  }
  public virtual ValeurEtiquette[][] getValeur() {
    int nbLigne = this.attrLig.Length;
    int nbColonne = this.attrColonne.Length;
    ValeurEtiquette[][] retour = JArrays.newMatrix<ValeurEtiquette>(this.ligne.size() + nbColonne + 1, this.colonne.size() + nbLigne + 1);
    init(retour); int i;
    for (i = this.attrColonne.Length; i < this.ligne.size() + this.attrColonne.Length; i++) {
      string[] listeLigne = getAttrSansSep(this.ligne.get(i - this.attrColonne.Length));
      for (int c = 0; c < listeLigne.Length; c++) {
        string libelle = listeLigne[c];
        if (c < this.attrLig.Length && (libelle == null || libelle.trim().isEmpty())) libelle = "Autre";
        retour[i][c] = new ValeurEtiquette(libelle, "");
      }
    }
    for (i = this.attrLig.Length; i < this.colonne.size() + this.attrLig.Length; i++) {
      string[] listeColonne = getAttrSansSep(this.colonne.get(i - this.attrLig.Length));
      for (int c = 0; c < listeColonne.Length; c++) {
        string libelle = listeColonne[c];
        if (c < this.attrColonne.Length && (libelle == null || libelle.trim().isEmpty())) libelle = "Autre";
        retour[c][i] = new ValeurEtiquette(libelle, "");
      }
    }
    for (int iLigne = nbColonne; iLigne < this.ligne.size() + nbColonne + 1; iLigne++) {
      for (int iColonne = nbLigne; iColonne < this.colonne.size() + nbLigne + 1; iColonne++) {
        ValeurCroises val = null;
        if (iLigne == this.ligne.size() + nbColonne && iColonne < this.colonne.size() + nbLigne) { val = this.somme.get(this.colonne.get(iColonne - nbLigne)); }
        else if (iColonne == this.colonne.size() + nbLigne && iLigne < this.ligne.size() + nbColonne) { val = this.somme.get(this.ligne.get(iLigne - nbColonne)); }
        else if (iLigne < this.ligne.size() + nbColonne && iColonne < this.colonne.size() + nbLigne) { val = this.valeur.get((string)this.ligne.get(iLigne - nbColonne) + "::" + (string)this.colonne.get(iColonne - nbLigne)); }
        else { val = this.sommeGenerale; }
         if (val != null)
        {
          retour[iLigne][iColonne] = new ValeurEtiquette(val);
        }
      }
    }
    return retour;
  }
  public static string[] getAttrSansSep(string valeur) {
    string[] retour = valeur.split("\\.\\.");
    if (retour.Length <= 1) {
      string[] ret = { valeur, "" };
      return ret;
    }
    return retour;
  }
  public static string transformer(ClassMAPTable e, string[] attr) {
    string retour = "";
    for (int iLigne = 0; iLigne < attr.Length; iLigne++) {
      string valeurLigne = "";
      object o = CGenUtil.getValeurFieldByMethod(e, attr[iLigne]);
      if (o != null)
      {
        valeurLigne = o.toString();
      }
      retour = retour + valeurLigne;
      if (iLigne < attr.Length - 1)
      {
        retour = retour + "..";
      }
    }
    return retour;
  }
  public static bool estDejaDansListe(List<string> liste, string valeur) {
    foreach (string val in liste) {
      if (val.compareToIgnoreCase(valeur) == 0) return true;
    }
    return false;
  }
  public virtual bool estDejaDansEtiquette(List<EtiquetteLigneCol> liste, EtiquetteLigneCol valeur) {
    JIterator<EtiquetteLigneCol> iterator = liste.iterator(); if (iterator.hasNext()) { EtiquetteLigneCol lc = iterator.next();
      return lc.comparer(valeur); }
    return false;
  }
  public override int[] getPropEntet() {
    int[] ret = new int[this.colonne.size() + this.attrLig.Length + 1];
    for (int i = 0; i < ret.Length; i++) {
      ret[i] = 100 / ret.Length;
    }
    return ret;
  }
  public override void makeHtml() {
    if (getValeurEtiquette() == null || (getValeurEtiquette()).Length == 0) {
      return;
    }
    string temp = "";
    string tempcsv = "";
    string tempxml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau>";
    temp = temp + "<div >";
    temp = temp + "<div class=\"row m-0 nopadding col-md-12\">";
    temp = temp + "<div class=\"box\">";
    temp = temp + "<div class=\"contenuetable\">";
    temp = temp + "<h3 class=\"h520pxSemibold\" align=\"center\">" + getTitre() + "</h3>";
    temp = temp + "</div>";
    temp = temp + "<div class=\"box-body table-responsive no-padding\">";
    temp = temp + "<div id=\"selectnonee\">";
    temp = temp + "<table width=\"" + getTailleTableau() + "\" border=\"0\" align=\"center\" cellpadding=\"3\" cellspacing=\"3\" class=\"table  table-bordered table-striped \">";
    int nombreLigne = 0, nombreColonne = 0;
    nombreLigne = (getValeurEtiquette()).Length;
    nombreColonne = (getValeurEtiquette()[0]).Length;
    temp = temp + "<tbody>";
    for (int i = 0; i < nombreLigne; i++) {
      temp = temp + "<tr>";
      tempxml = tempxml + "<row>";
      int j = 0, l = 0;
      for (j = 0; j < nombreColonne; j++) {
        string lien = "";
        string apresLien = "";
        if (getValeurEtiquette()[i][j].getLien() != null && getValeurEtiquette()[i][j].getLien().compareTo("") != 0) {
          lien = "<a href='" + getValeurEtiquette()[i][j].getLien() + "'>";
          apresLien = "</a>";
        }
        temp = temp + "<td width=\"" + getPropEntet()[j] + "%\" align=\"" + getValeurEtiquette()[i][j].getAlign() + "\" >" + lien + Utilitaire.champNull(getValeurEtiquette()[i][j].getValeur()) + apresLien + "</td>";
        if (i > 0 && j > 0)
        {
          tempcsv = tempcsv + cleanCsv(getValeurEtiquette()[i][j].getValeur());
        }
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
  public override void makeHtmlTemplate() {
    ValeurEtiquette[][] valeurEtiquette = getValeurEtiquette();
    if (valeurEtiquette == null || valeurEtiquette.Length == 0) {
      return;
    }
    StringBuilder temp = new StringBuilder(4096);
    StringBuilder tempcsv = new StringBuilder(2048);
    StringBuilder tempxml = new StringBuilder(2048);
    int nombreLigne = valeurEtiquette.Length;
    int nombreColonne = (valeurEtiquette[0]).Length;
    int lastIndex = nombreLigne - 1;
    int[] propEntet = getPropEntet();
    string tailleTableau = getTailleTableau();
    string titre = getTitre();
    tempxml.append("<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau>");
    temp.append("<div >")
      .append("<div class=\"row m-0 nopadding col-md-12\">")
      .append("<div class=\"box mb-5\">")
      .append("<div class=\"contenuetable\">")
      .append("<h3 style=\"text-align:center;\">").append(titre).append("</h3>")
      .append("</div>")
      .append("<div class=\"box-body table-responsive no-padding\">")
      .append("<div id=\"selectnonee\">")
      .append("<table width=\"").append(tailleTableau).append("\" border=\"0\" align=\"center\" cellpadding=\"3\" cellspacing=\"3\" class=\"table table-hover table-stripped table-bordered\" data-apj-analysis-table=\"true\">")
      .append("<tbody>");
    bool totalRowAdded = false;
    for (int i = 0; i < lastIndex; i++) {
      ValeurEtiquette[] ligne = valeurEtiquette[i];
      if (i < this.attrColonne.Length) {
        temp.append("<tr data-apj-analysis-field=\"ligneGroupe")
          .append(i + 1)
          .append("\" role=\"button\" tabindex=\"0\" aria-label=\"Modifier la colonne group&eacute;e\" style=\"cursor:pointer;\">");
      } else {
        temp.append("<tr>");
      }
      tempxml.append("<row>");
      for (int j = 0; j < nombreColonne; j++) {
        ValeurEtiquette cellule = ligne[j];
        string valeurCellule = Utilitaire.champNull(cellule.getValeur());
        string align = cellule.getAlign();
        if (valeurCellule.isEmpty()) {
          valeurCellule = "-";
          align = "right";
        } else if (i <= 0 || j > 0) {
        }
        string lien = "";
        string apresLien = "";
        string lienUrl = cellule.getLien();
        if (lienUrl != null && !lienUrl.isEmpty()) {
          lien = "<a href='" + lienUrl + "'>";
          apresLien = "</a>";
        }
        bool celluleAxeLigne = (i >= this.attrColonne.Length && j < this.attrLig.Length);
        bool celluleMesure = (i >= this.attrColonne.Length && j >= this.attrLig.Length);
        string contenuCellule = celluleMesure ? getHtmlValeursMesures(valeurCellule) : valeurCellule;
        temp.append("<td");
        if (celluleAxeLigne) {
          temp.append(" data-apj-analysis-field=\"colGroupe")
            .append(j + 1)
            .append("\" role=\"button\" tabindex=\"0\" aria-label=\"Modifier la ligne group&eacute;e\"");
        }
        temp.append(" width=\"").append(propEntet[j]).append("%\" style=\"border:1px solid #eeeeee;text-align:").append(align).append(";");
        if (celluleAxeLigne) {
          temp.append("cursor:pointer;");
        }
        temp.append("\"><span>")
          .append(lien).append(contenuCellule).append(apresLien).append("</span></td>");
        tempcsv.append(cleanCsv(cellule.getValeur()));
        if (j < nombreColonne - 1) {
          tempcsv.append(";");
        }
      }
      temp.append("</tr>");
      tempcsv.append("\r\n");
      tempxml.append("</row>\r\n");
      if (i == this.attrColonne.Length - 1 && nombreLigne > 1 && !totalRowAdded) {
        ValeurEtiquette[] ligneTotal = valeurEtiquette[lastIndex];
        temp.append("<tr>");
        tempxml.append("<row>");
        for (int k = 0; k < nombreColonne; k++) {
          string valeurCellule; ValeurEtiquette cellule = ligneTotal[k];
          if (k == 0) {
            valeurCellule = "Total";
          } else {
            valeurCellule = Utilitaire.champNull(cellule.getValeur());
            if (!valeurCellule.isEmpty() && !valeurCellule.Equals("-")) {
              valeurCellule = Utilitaire.arrondirValeur(valeurCellule);
            }
          }
          string lien = "";
          string apresLien = "";
          string lienUrl = cellule.getLien();
          if (lienUrl != null && !lienUrl.isEmpty()) {
            lien = "<a href='" + lienUrl + "'>";
            apresLien = "</a>";
          }
          bool celluleAxeLigne = (k < this.attrLig.Length);
          string contenuCellule = celluleAxeLigne ? valeurCellule : getHtmlValeursMesures(valeurCellule);
          temp.append("<td");
          if (celluleAxeLigne) {
            temp.append(" data-apj-analysis-field=\"colGroupe")
              .append(k + 1)
              .append("\" role=\"button\" tabindex=\"0\" aria-label=\"Modifier la ligne group&eacute;e\"");
          }
          temp.append(" width=\"").append(propEntet[k]).append("%\" style=\"text-align:").append(cellule.getAlign()).append(";");
          if (k == nombreColonne - 1) {
            temp.append("font-weight:bold;");
          }
          if (celluleAxeLigne) {
            temp.append("cursor:pointer;");
          }
          temp.append("\">")
            .append(lien).append(contenuCellule).append(apresLien).append("</td>");
          tempcsv.append(cleanCsv(cellule.getValeur()));
          if (k < nombreColonne - 1) {
            tempcsv.append(";");
          }
        }
        temp.append("</tr>");
        tempcsv.append("\r\n");
        tempxml.append("</row>\r\n");
        totalRowAdded = true;
      }
    }
    temp.append("</tbody>")
      .append("</table>")
      .append("</div>")
      .append("</div>")
      .append("</div>")
      .append("</div>")
      .append("</div>");
    tempxml.append("</tableau>\r\n");
    setHtml(temp.toString());
    setExpcsv(tempcsv.toString());
    setExpxml(tempxml.toString());
  }
  private string getHtmlValeursMesures(string valeurCellule) {
    string valeur = (valeurCellule == null || valeurCellule.isEmpty()) ? "-" : valeurCellule;
    string[] lignes = valeur.split("(?i)<br\\s*/?>", -1);
    int nombreLignes = Math.Max(this.nombreMesures, lignes.Length);
    StringBuilder html = new StringBuilder(Math.Max(1, nombreLignes) * 96);
    for (int i = 0; i < nombreLignes; i++) {
      string valeurLigne = (i < lignes.Length && !lignes[i].isEmpty()) ? lignes[i] : "-";
      string valeurTemp = "";
      if (!valeurLigne.equalsIgnoreCase("-")) {
        string vt = Utilitaire.enleverEspace(valeurLigne).replace(",", ".");
        valeurTemp = Utilitaire.formaterAr(Utilitaire.arrondir(JDouble.parseDouble(vt), 2));
      } else {
        valeurTemp = valeurLigne;
      }  html.append("<span data-apj-analysis-field=\"colSomme")
        .append(i + 1)
        .append("\" role=\"button\" tabindex=\"0\" aria-label=\"Modifier cette valeur\" style=\"display:block;min-height:22px;padding:1px 3px;text-align:right;cursor:pointer;\">")
        .append(valeurTemp)
        .append("</span>");
    }
    return html.toString();
  }
    }
}

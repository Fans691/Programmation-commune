using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using reporting.utilitaire;
using utilitaire;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using UtilitaireCR = reporting.utilitaire.UtilitaireCR;
using UtilDB = utilitaire.UtilDB;
using BeanChamp = bean.Champ;

namespace reporting.mail
{
    public class MailContentGroupe : MailContent
    {
  private string[] sommeDefaut;
  private string[] colDefaut;
  private string[] colGrCol;
  private string[] explications;
  private HashSet<string> colDefautSet = new HashSet<string>();
  private SortedSet<string> colGrColSet = new SortedSet<string>();
  private Dictionary<string, Dictionary<string, double[]>> map = new Dictionary<string, Dictionary<string, double[]>>();
  private Dictionary<string, double[]> totauxColonnes = new Dictionary<string, double[]>();
  private ClassMAPTable[] data;
  public virtual string[] getSommeDefaut() {
    return this.sommeDefaut;
  }
  public virtual void setSommeDefaut(string[] sommeDefaut) {
    this.sommeDefaut = sommeDefaut;
  }
  public virtual string[] getColDefaut() {
    return this.colDefaut;
  }
  public virtual void setColDefaut(string[] colDefaut) {
    this.colDefaut = colDefaut;
  }
  public virtual string[] getColGrCol() {
    return this.colGrCol;
  }
  public virtual void setColGrCol(string[] colGrCol) {
    this.colGrCol = colGrCol;
  }
  public virtual string[] getExplications() {
    return this.explications;
  }
  public virtual void setExplications(string[] explications) {
    this.explications = explications;
  }
  public virtual void cleanAttributes() {
    this.colDefautSet.clear();
    this.colGrColSet.clear();
    this.map.clear();
    this.totauxColonnes.clear();
    this.data = new ClassMAPTable[0];
  }
  public virtual void genererMailContentData(Connection c, string aWhere) {
    cleanAttributes();
    ClassMAPTable mapping = getMapping();
    if (getRequeteSql() != null && !getRequeteSql().Equals("")) {
      string requete = getRequeteSql().replace("{filtre date}", aWhere);
      setRequeteSql(requete);
      this.data = (ClassMAPTable[])CGenUtil.rechercher(mapping, getRequeteSql(), c);
    } else {
      this.data = (ClassMAPTable[])CGenUtil.rechercher(mapping, null, null, c, aWhere);
    }
    if (this.data == null || this.data.Length == 0)
      return;
    bool hasColDefaut = (this.colDefaut != null && this.colDefaut.Length > 0);
    bool hasColGrCol = (this.colGrCol != null && this.colGrCol.Length > 0);
    if (!hasColDefaut) this.colDefautSet.add("Total");
    foreach (ClassMAPTable h in this.data) {
      object colDefautVal = hasColDefaut ? UtilitaireCR.mappingAttributContent(h, this.colDefaut[0]) : "Total";
      object colGrColVal = hasColGrCol ? UtilitaireCR.mappingAttributContent(h, this.colGrCol[0]) : "Total";
      if (colDefautVal != null) this.colDefautSet.add((string)colDefautVal);
      if (colGrColVal != null) this.colGrColSet.add((string)colGrColVal);
    }
    foreach (string grCol in this.colGrColSet) {
      this.map.put(grCol, new Dictionary<string, double[]>());
    }
    foreach (string defaut in this.colDefautSet) {
      this.totauxColonnes.put(defaut, UtilitaireCR.emptyDoubleTable(this.sommeDefaut.Length));
    }
    foreach (ClassMAPTable h in this.data) {
      object colDefautVal = hasColDefaut ? UtilitaireCR.mappingAttributContent(h, this.colDefaut[0]) : "Total";
      object colGrColVal = hasColGrCol ? UtilitaireCR.mappingAttributContent(h, this.colGrCol[0]) : "Total";
      if (colDefautVal != null && colGrColVal != null) {
        string colDefaut = (string)colDefautVal;
        string colGrCol = (string)colGrColVal;
        double[] cellule = ((Dictionary<string, double[]>)this.map.get(colGrCol)).computeIfAbsent(colDefaut, k => UtilitaireCR.emptyDoubleTable(this.sommeDefaut.Length));
        double[] totCol = this.totauxColonnes.get(colDefaut);
        for (int i = 0; i < this.sommeDefaut.Length; i++) {
          double valeur = JNumbers.doubleValue(UtilitaireCR.mappingAttributContent(h, this.sommeDefaut[i]));
          double[] arrayOfDouble = cellule; int j = i; arrayOfDouble[j] = JDouble.valueOf(arrayOfDouble[j] + valeur); JDouble.valueOf(arrayOfDouble[j] + valeur);
          arrayOfDouble = totCol; j = i; arrayOfDouble[j] = JDouble.valueOf(arrayOfDouble[j] + valeur); JDouble.valueOf(arrayOfDouble[j] + valeur);
        }
      }
    }
  }
  public virtual void genererMailContentData(int nature, Date daty, Connection c) {
    cleanAttributes();
    string aWhere = "";
    aWhere = aWhere + genererAWhere(nature, daty);
    ClassMAPTable mapping = getMapping();
    if (getRequeteSql() != null && !getRequeteSql().Equals("")) {
      string requete = getRequeteSql().replace("{filtre date}", aWhere);
      setRequeteSql(requete);
      this.data = (ClassMAPTable[])CGenUtil.rechercher(mapping, getRequeteSql(), c);
    } else {
      this.data = (ClassMAPTable[])CGenUtil.rechercher(mapping, null, null, c, aWhere);
    }
    if (this.data == null || this.data.Length == 0)
      return;
    bool hasColDefaut = (this.colDefaut != null && this.colDefaut.Length > 0);
    bool hasColGrCol = (this.colGrCol != null && this.colGrCol.Length > 0);
    if (!hasColDefaut) this.colDefautSet.add("Total");
    foreach (ClassMAPTable h in this.data) {
      object colDefautVal = hasColDefaut ? UtilitaireCR.mappingAttributContent(h, this.colDefaut[0]) : "Total";
      object colGrColVal = hasColGrCol ? UtilitaireCR.mappingAttributContent(h, this.colGrCol[0]) : "Total";
      if (colDefautVal != null) this.colDefautSet.add((string)colDefautVal);
      if (colGrColVal != null) this.colGrColSet.add((string)colGrColVal);
    }
    foreach (string grCol in this.colGrColSet) {
      this.map.put(grCol, new Dictionary<string, double[]>());
    }
    foreach (string defaut in this.colDefautSet) {
      this.totauxColonnes.put(defaut, UtilitaireCR.emptyDoubleTable(this.sommeDefaut.Length));
    }
    foreach (ClassMAPTable h in this.data) {
      object colDefautVal = hasColDefaut ? UtilitaireCR.mappingAttributContent(h, this.colDefaut[0]) : "Total";
      object colGrColVal = hasColGrCol ? UtilitaireCR.mappingAttributContent(h, this.colGrCol[0]) : "Total";
      if (colDefautVal != null && colGrColVal != null) {
        string colDefaut = (string)colDefautVal;
        string colGrCol = (string)colGrColVal;
        double[] cellule = ((Dictionary<string, double[]>)this.map.get(colGrCol)).computeIfAbsent(colDefaut, k => UtilitaireCR.emptyDoubleTable(this.sommeDefaut.Length));
        double[] totCol = this.totauxColonnes.get(colDefaut);
        for (int i = 0; i < this.sommeDefaut.Length; i++) {
          double valeur = JNumbers.doubleValue(UtilitaireCR.mappingAttributContent(h, this.sommeDefaut[i]));
          double[] arrayOfDouble = cellule; int j = i; arrayOfDouble[j] = JDouble.valueOf(arrayOfDouble[j] + valeur); JDouble.valueOf(arrayOfDouble[j] + valeur);
          arrayOfDouble = totCol; j = i; arrayOfDouble[j] = JDouble.valueOf(arrayOfDouble[j] + valeur); JDouble.valueOf(arrayOfDouble[j] + valeur);
        }
      }
    }
  }
  public virtual string genererMailContentHtml() {
    StringBuilder sb = new StringBuilder();
    sb.append("<h3>").append(getTitre()).append("</h3>");
    if (getParagraphe() != null && !getParagraphe().Equals("")) {
      sb.append("<p>").append(getParagraphe()).append("</p>");
    }
    if (getExplications() != null && (getExplications()).Length > 0) {
      sb.append("<ul>\n");
      foreach (string explication in getExplications()) {
        sb.append("  <li>").append(explication).append("</li>\n");
      }
      sb.append("</ul>\n");
    }
    if (this.colGrColSet.isEmpty() && this.colDefautSet.isEmpty()) {
      sb.append("<p>Aucune donnees disponible</p>");
      return sb.toString();
    }
    if (getColSomme() != null) {
      sb.append(UtilitaireCR.sommeTable(this.data, getColSomme()));
    }
    bool hasColDefaut = (this.colDefaut != null && this.colDefaut.Length > 0);
    bool hasColGrCol = (this.colGrCol != null && this.colGrCol.Length > 0);
    sb.append("<table>\n");
    sb.append("  <thead><tr>\n");
    if (hasColGrCol) sb.append("    <th>-</th>\n");
    if (hasColDefaut) {
      foreach (string colDefaut in this.colDefautSet) {
        sb.append("    <th>").append(colDefaut).append("</th>\n");
      }
    }
    sb.append("    <th>Total</th>\n");
    sb.append("  </tr></thead>\n");
    sb.append("  <tbody>\n");
    double[] totalGeneral = UtilitaireCR.emptyDoubleTable(this.sommeDefaut.Length);
    if (hasColGrCol) {
      foreach (string grCol in this.colGrColSet) {
        sb.append("  <tr>\n");
        sb.append("    <td class=\"col-libelle\"><b>").append(grCol).append("</b></td>\n");
        double[] totalLigne = UtilitaireCR.emptyDoubleTable(this.sommeDefaut.Length);
        if (hasColDefaut) {
          foreach (string defaut in this.colDefautSet) {
            double[] val = (double[])(this.map.get(grCol)).getOrDefault(defaut, UtilitaireCR.emptyDoubleTable(this.sommeDefaut.Length));
            bool vide = true;
            for (int i = 0; i < val.Length; i++) {
              double[] arrayOfDouble = totalLigne; int j = i; arrayOfDouble[j] = JDouble.valueOf(arrayOfDouble[j] + val[i]); JDouble.valueOf(arrayOfDouble[j] + val[i]);
              arrayOfDouble = totalGeneral; j = i; arrayOfDouble[j] = JDouble.valueOf(arrayOfDouble[j] + val[i]); JDouble.valueOf(arrayOfDouble[j] + val[i]);
              if (val[i] != 0.0D) vide = false;
            }
            sb.append("    <td>").append(vide ? "-" : UtilitaireCR.totalContent(val)).append("</td>\n");
          }
        } else {
          double[] val = (double[])(this.map.get(grCol)).getOrDefault("Total", UtilitaireCR.emptyDoubleTable(this.sommeDefaut.Length));
          for (int i = 0; i < val.Length; i++) {
            double[] arrayOfDouble = totalLigne; int j = i; arrayOfDouble[j] = JDouble.valueOf(arrayOfDouble[j] + val[i]); JDouble.valueOf(arrayOfDouble[j] + val[i]);
            arrayOfDouble = totalGeneral; j = i; arrayOfDouble[j] = JDouble.valueOf(arrayOfDouble[j] + val[i]); JDouble.valueOf(arrayOfDouble[j] + val[i]);
          }
        }
        sb.append("    <td>").append(UtilitaireCR.totalContent(totalLigne)).append("</td>\n");
        sb.append("  </tr>\n");
      }
      sb.append("  <tr>\n");
      sb.append("    <td class=\"col-libelle\">Total</td>\n");
      if (hasColDefaut) {
        foreach (string defaut in this.colDefautSet) {
          sb.append("    <td>").append(UtilitaireCR.totalContent(this.totauxColonnes.get(defaut))).append("</td>\n");
        }
      }
      sb.append("    <td>").append(UtilitaireCR.totalContent(totalGeneral)).append("</td>\n");
      sb.append("  </tr>\n");
    } else {
      sb.append("  <tr>\n");
      if (hasColDefaut) {
        foreach (string defaut in this.colDefautSet) {
          double[] val = this.totauxColonnes.get(defaut);
          for (int i = 0; i < val.Length; ) { double[] arrayOfDouble = totalGeneral; int j = i; arrayOfDouble[j] = JDouble.valueOf(arrayOfDouble[j] + val[i]); JDouble.valueOf(arrayOfDouble[j] + val[i]); i++; }
           sb.append("    <td>").append(UtilitaireCR.totalContent(val)).append("</td>\n");
        }
      }
      sb.append("    <td>").append(UtilitaireCR.totalContent(totalGeneral)).append("</td>\n");
      sb.append("  </tr>\n");
    }
    sb.append("  </tbody>\n</table>");
    return sb.toString();
  }
  public virtual string genererMailContentGroupe(int nature, Date daty, Connection c) {
    if (c == null) {
      c = (new UtilDB()).GetConn();
    }
    genererMailContentData(nature, daty, c);
    string message = genererMailContentHtml();
    return message;
  }
  public virtual string genererMailContentGroupeAWhere(Connection c, string aWhere) {
    if (c == null) {
      c = (new UtilDB()).GetConn();
    }
    genererMailContentData(c, aWhere);
    string message = genererMailContentHtml();
    return message;
  }
    }
}

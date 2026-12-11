using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using reporting.mapping;
using reporting.utilitaire;
using utilitaire;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using CRContent = reporting.mapping.CRContent;
using CRContentFille = reporting.mapping.CRContentFille;
using UtilitaireCR = reporting.utilitaire.UtilitaireCR;
using UtilDB = utilitaire.UtilDB;
using BeanChamp = bean.Champ;

namespace reporting.mail
{
    public class MailContent
    {
  private string titre;
  private string paragraphe;
  private ClassMAPTable mapping;
  private string[] libEntete;
  private string[] libEnteteAffiche;
  private string[] colSomme;
  private string colDate;
  private int graphe;
  private int ordre;
  private string requeteSql;
  private ClassMAPTable[] dataDirect;
  public virtual ClassMAPTable[] getDataDirect() {
    return this.dataDirect;
  }
  public virtual void setDataDirect(ClassMAPTable[] dataDirect) {
    this.dataDirect = dataDirect;
  }
  public MailContent() {}
  public MailContent(ClassMAPTable mapping, string titre, string paragraphe, string colDate) {
    this.titre = titre;
    this.paragraphe = paragraphe;
    this.mapping = mapping;
    this.colDate = colDate;
  }
  public MailContent(ClassMAPTable mapping, string titre, string[] libEntete) {
    this.titre = titre;
    this.mapping = mapping;
    this.libEntete = libEntete;
  }
  public MailContent(ClassMAPTable mapping, string titre, string[] libEntete, string[] libEnteteAffiche) {
    this.titre = titre;
    this.mapping = mapping;
    this.libEntete = libEntete;
    this.libEnteteAffiche = libEnteteAffiche;
  }
  public virtual string getTitre() {
    return this.titre;
  }
  public virtual void setTitre(string titre) {
    this.titre = titre;
  }
  public virtual string getParagraphe() {
    return this.paragraphe;
  }
  public virtual void setParagraphe(string paragraphe) {
    this.paragraphe = paragraphe;
  }
  public virtual ClassMAPTable getMapping() {
    return this.mapping;
  }
  public virtual void setMapping(ClassMAPTable mapping) {
    this.mapping = mapping;
  }
  public virtual string[] getLibEntete() {
    return this.libEntete;
  }
  public virtual void setLibEntete(string[] libEntete) {
    this.libEntete = libEntete;
  }
  public virtual string[] getLibEnteteAffiche() {
    return this.libEnteteAffiche;
  }
  public virtual void setLibEnteteAffiche(string[] libEnteteAffiche) {
    this.libEnteteAffiche = libEnteteAffiche;
  }
  public virtual string[] getColSomme() {
    return this.colSomme;
  }
  public virtual void setColSomme(string[] colSomme) {
    this.colSomme = colSomme;
  }
  public virtual string getColDate() {
    return this.colDate;
  }
  public virtual void setColDate(string colDate) {
    this.colDate = colDate;
  }
  public virtual int getGraphe() {
    return this.graphe;
  }
  public virtual void setGraphe(int graphe) {
    this.graphe = graphe;
  }
  public virtual int getOrdre() {
    return this.ordre;
  }
  public virtual void setOrdre(int ordre) {
    this.ordre = ordre;
  }
  public virtual string getRequeteSql() {
    return this.requeteSql;
  }
  public virtual void setRequeteSql(string requeteSql) {
    this.requeteSql = requeteSql;
  }
  public static MailContent transformerCRtoMail(CRContent crContent, Connection c) {
    if (c == null) {
      c = (new UtilDB()).GetConn();
    }
    MailContent mailContent = new MailContent();
    mailContent.setTitre(crContent.getTitre());
    mailContent.setParagraphe(crContent.getParagraphe());
    string classe = crContent.getMapping();
    ClassMAPTable map = (ClassMAPTable) (ClassMAPTable)JClass.forName(classe).newInstance();
    map.setNomTable(crContent.getVue());
    mailContent.setMapping(map);
    transformerFilleToMail(mailContent, crContent, c);
    mailContent.setGraphe(crContent.getGraphe());
    mailContent.setOrdre(crContent.getOrdre());
    mailContent.setRequeteSql(crContent.getRequeteSql());
    return mailContent;
  }
  public static void transformerFilleToMail(MailContent mailContent, CRContent crContent, Connection c) {
    if (c == null) {
      c = (new UtilDB()).GetConn();
    }
    CRContentFille[] crContentFilles = (CRContentFille[])crContent.getFille("CRCONTENTFILLE", c, "");
    List<string> libEnteteList = new List<string>();
    List<string> libEnteteAfficherList = new List<string>();
    List<string> colSommeList = new List<string>();
    string colDate = "";
    string temp = "";
    for (int i = 0; i < crContentFilles.Length; i++) {
      if (!crContentFilles[i].getLibEntete().Equals("")) {
        temp = crContentFilles[i].getLibEntete();
        libEnteteList.add(temp);
        if (crContentFilles[i].getColSomme() == 1) {
          colSommeList.add(crContentFilles[i].getLibEntete());
        }
        if (crContentFilles[i].getColDate() == 1) {
          colDate = temp;
        }
        if (crContentFilles[i].getLibEnteteAfficher() != null && !crContentFilles[i].getLibEnteteAfficher().Equals("")) {
          temp = crContentFilles[i].getLibEnteteAfficher();
        }
        libEnteteAfficherList.add(temp);
      }
    }
    string[] libEntete = libEnteteList.toArray(new string[0]);
    string[] libEnteteAffiche = libEnteteAfficherList.toArray(new string[0]);
    string[] colSomme = colSommeList.toArray(new string[0]);
    mailContent.setLibEntete(libEntete);
    mailContent.setLibEnteteAffiche(libEnteteAffiche);
    mailContent.setColSomme(colSomme);
    mailContent.setColDate(colDate);
  }
  public virtual string genererAWhere(int nature, Date daty) {
    if (getColDate() == null || getColDate().Equals("")) {
      return "";
    }
    string aWhere = " and " + getColDate();
    if (nature == 1) {
      aWhere = aWhere + " = " + UtilitaireCR.dateRequete(daty);
    } else if (nature == 2) {
      Date semaineDerniere = UtilitaireCR.dateSemaineDerniere(daty);
      aWhere = aWhere + " > " + UtilitaireCR.dateRequete(semaineDerniere) + "" + aWhere + " <= " + UtilitaireCR.dateRequete(daty);
    } else {
      Date moisDernier = UtilitaireCR.dateMoisDernier(daty);
      aWhere = aWhere + " > " + UtilitaireCR.dateRequete(moisDernier) + "" + aWhere + " <= " + UtilitaireCR.dateRequete(daty);
    }
    aWhere = aWhere + " order by " + getColDate() + " asc";
    return aWhere;
  }
  public virtual string genererMailContent(int nature, Date daty, Connection c) {
    ClassMAPTable[] mappings;
    if (c == null) {
      c = (new UtilDB()).GetConn();
    }
    string aWhere = "";
    aWhere = aWhere + genererAWhere(nature, daty);
    ClassMAPTable mapping = getMapping();
    if (getDataDirect() != null) {
      mappings = getDataDirect();
    }
    else if (getRequeteSql() != null && !getRequeteSql().Equals("")) {
      string requete = getRequeteSql().replace("{filtre date}", aWhere);
      setRequeteSql(requete);
      mappings = (ClassMAPTable[])CGenUtil.rechercher(mapping, getRequeteSql(), c);
    } else {
      mappings = (ClassMAPTable[])CGenUtil.rechercher(mapping, null, null, c, aWhere);
    }
    string contenus = "<div class=\"crcontent\">";
    contenus = contenus + "<h3>" + getTitre() + "</h3>";
    if (getParagraphe() != null && !getParagraphe().Equals("")) {
      contenus = contenus + "<p>" + getParagraphe() + "</p>";
    }
    if (getColSomme() != null) {
      contenus = contenus + UtilitaireCR.sommeTable(mappings, getColSomme());
    }
    string header = UtilitaireCR.tableHeader(getLibEntete());
    if (getLibEnteteAffiche() != null && (getLibEnteteAffiche()).Length != 0) {
      header = UtilitaireCR.tableHeader(getLibEnteteAffiche());
    }
    contenus = contenus + header;
    contenus = contenus + UtilitaireCR.tableContent(mappings, getLibEntete());
    contenus = contenus + "</div>";
    contenus = contenus + "<br></br>";
    return contenus;
  }
  public virtual string genererMailContent(Connection c, string aWhere) {
    ClassMAPTable[] mappings;
    if (c == null) {
      c = (new UtilDB()).GetConn();
    }
    ClassMAPTable mapping = getMapping();
    if (getDataDirect() != null) {
      mappings = getDataDirect();
    }
    else if (getRequeteSql() != null && !getRequeteSql().Equals("")) {
      string requete = getRequeteSql().replace("{filtre date}", aWhere);
      setRequeteSql(requete);
      mappings = (ClassMAPTable[])CGenUtil.rechercher(mapping, getRequeteSql(), c);
    } else {
      mappings = (ClassMAPTable[])CGenUtil.rechercher(mapping, null, null, c, aWhere);
    }
    string contenus = "<div class=\"crcontent\">";
    contenus = contenus + "<h3>" + getTitre() + "</h3>";
    if (getParagraphe() != null && !getParagraphe().Equals("")) {
      contenus = contenus + "<p>" + getParagraphe() + "</p>";
    }
    if (getColSomme() != null) {
      contenus = contenus + UtilitaireCR.sommeTable(mappings, getColSomme());
    }
    string header = UtilitaireCR.tableHeader(getLibEntete());
    if (getLibEnteteAffiche() != null && (getLibEnteteAffiche()).Length != 0) {
      header = UtilitaireCR.tableHeader(getLibEnteteAffiche());
    }
    contenus = contenus + header;
    contenus = contenus + UtilitaireCR.tableContent(mappings, getLibEntete());
    contenus = contenus + "</div>";
    contenus = contenus + "<br></br>";
    return contenus;
  }
    }
}

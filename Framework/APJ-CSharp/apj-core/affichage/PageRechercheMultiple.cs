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
    public class PageRechercheMultiple : Page
    {
  private TableauRecherche listeTabDet;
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
  private string[] tableauAffiche;
  private string[] tableauAfficheDefaut;
  private int nbTableauAffiche;
  private bool premier = false;
  public virtual void makeTableauAffiche() {
    string[] temp = new string[getNbTableauAffiche()];
    for (int i = 0; i < temp.Length; i++) {
      temp[i] = getReq().getParameter("colAffiche" + (i + 1));
    }
    setTableauAffiche(Utilitaire.formerTableauGroupe(temp));
  }
  public virtual void preparerDataList(Connection c) {
    string recap = getReq().getParameter("recap");
    this.critere.setNomTable(getBase().getNomTable());
    makeCritere();
    if (recap != null && recap.compareToIgnoreCase("checked") == 0) {
      recap = "checked";
      getFormu().setRecapcheck(recap);
      this.rs = getUtilisateur().getDataPage(this.critere, getColInt(), getValInt(), getNumPage(), getAWhere(), getColSomme(), c, this.npp);
    }
    else {
      recap = "";
      this.rs = getUtilisateur().getDataPageMaxSansRecap(this.critere, getColInt(), getValInt(), getNumPage(), getAWhere(), getColSomme(), c, this.npp);
    }
    setListe((ClassMAPTable[])this.rs.getResultat());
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
  public virtual void preparerData() {
    Connection c = null;
    try {
      c = (new UtilDB()).GetConn();
      preparerDataList(c);
      this.formu.getAllData(c);
    } catch (Exception ex) {
      throw ex;
    } finally {
      if (c != null) {
        c.close();
      }
    }
  }
  public virtual void makeCritere() {
    List<string> colIntv = new List<string>();
    List<string> valIntv = new List<string>();
    Champ[] tempChamp = this.formu.getCrtFormu();
    string temp = "";
    for (int i = 0; i < tempChamp.Length; i++) {
      FieldInfo f = CGenUtil.getField(getBase(), tempChamp[i].getNom());
      Champ champConfigure = this.formu.getChamp(tempChamp[i].getNom());
      bool recherchePrecis = (champConfigure != null && champConfigure.isRecherchePrecis());
      if (tempChamp[i].getEstIntervalle() == 1) {
        colIntv.add(tempChamp[i].getNom());
        valIntv.add(getParamSansNull(tempChamp[i].getNom() + "1"));
        valIntv.add(getParamSansNull(tempChamp[i].getNom() + "2"));
      } else if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0) {
        string valeurChamp = getReq().getParameter(Utilitaire.remplacerUnderscore(tempChamp[i].getNom()));
        if (valeurChamp != null && valeurChamp.compareTo("") != 0) {
          CGenUtil.setValChamp(getCritere(), f, getParamSansNull(tempChamp[i].getNom()));
          if (recherchePrecis) {
            getCritere().addAttributRecherchePrecis(f.getName());
          }
        }
      } else {
        string operateur = " like ";
        if (recherchePrecis) {
          operateur = " = ";
        }
        this.aWhere += " and " + f.getName() + operateur + "'" + Utilitaire.getValeurNonNull(getParamSansNull(tempChamp[i].getNom())) + "'";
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
    if (this.formu.getChamp("colonne").getValeur() != null && this.formu.getChamp("colonne").getValeur().compareToIgnoreCase("") != 0) {
      setOrdre(" order by " + this.formu.getChamp("colonne").getValeur() + " " + this.formu.getChamp("ordre").getValeur());
    }
    this.aWhere += getOrdre();
  }
  public virtual void creerObjetPage(string[] libEntete) {
    getValeurFormulaire();
    preparerData();
    makeTableauRecap();
    string critereLienTab = "<a href=" + getLien() + "?but=" + getApres() + "&numPag=1" + getApresLienPage() + this.formu.getListeCritereString() + "";
    setTableau(new TableauRecherche(getListe(), libEntete, critereLienTab));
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
    string critereLienTab = "<a href=" + getLien() + "?but=" + getApres() + "&numPag=1" + getApresLienPage() + this.formu.getListeCritereString();
    string[] enteteAuto = getTableauAffiche();
    if (getTableauAffiche() == null) {
      setTableau(new TableauRecherche(getListe(), libEnteteDefaut, critereLienTab));
    } else {
      setTableau(new TableauRecherche(getListe(), enteteAuto, critereLienTab));
    }
  }
  public PageRechercheMultiple(ClassMAPTable o, HttpServletRequest req, string[] vrt, string[] listInterval, int nbRange, string[] tabAff, int nbAff) {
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
  }
  public PageRechercheMultiple(ClassMAPTable o, string[] vrt, string[] listInterval, int nbRange) {
    setBase(o);
    setCritere((ClassMAPTable)JClass.forName(o.getClassName()).newInstance());
    this.formu = new Formulaire();
    this.formu.setObjet(getBase());
    this.formu.makeChampFormu(vrt, listInterval, nbRange);
  }
  public PageRechercheMultiple() {}
  public PageRechercheMultiple(ClassMAPTable o, HttpServletRequest req, string[] vrt, string[] listInterval, int nbRange) {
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
  public virtual void makeTableauRecap() {
    string[][] data = (string[][])null;
    string[] entete = null;
    int nbColSomme = 0;
    if (getColSomme() != null) {
      nbColSomme = (getColSomme()).Length;
    }
    entete = new string[nbColSomme + 2];
    data = JArrays.newMatrix<string>(1, entete.Length);
    entete[0] = "";
    data[0][0] = "Total";
    entete[1] = "Nombre";
    data[0][1] = Utilitaire.formaterSansVirgule(this.rs.getSommeEtNombre()[nbColSomme]);
    for (int i = 0; i < nbColSomme; i++) {
      data[0][i + 2] = Utilitaire.formaterAr(JString.valueOf(this.rs.getSommeEtNombre()[i]));
      entete[i + 2] = "Somme de " + JString.valueOf(getColSomme()[i]);
    }
    TableauRecherche t = new TableauRecherche(data, entete);
    t.setTitre("RECAPITULATION");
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
  public virtual bool getPremier() {
    return this.premier;
  }
  public virtual string getBasPage() {
    string retour = "";
    retour = retour + "<table border=0 cellpadding=0 cellspacing=0 align=center width='100%'>";
    retour = retour + "<tr><td height=25><b>Nombre de r&eacute;sultat :</b> " + Utilitaire.formaterSansVirgule(this.rs.getSommeEtNombre()[getNombreColonneSomme()]) + "</td><td align='right'><strong>page</strong> " + getNumPage() + " <b>sur</b> " + getNombrePage() + "</td>";
    retour = retour + "</tr>";
    retour = retour + "<tr>";
    retour = retour + "<td width=50% valign='top' height=25>";
    if (getNumPage() > 1) {
      retour = retour + "<a href=" + getLien() + "?but=" + getApres() + "&recap=" + getFormu().getRecapcheck() + "&premier=" + JString.valueOf(getPremier()) + "&numPag=" + JString.valueOf(getNumPage() - 1) + getApresLienPage() + this.formu.getListeCritereString() + ">&lt;&lt;Page pr&eacute;c&eacute;dente</a>";
    }
    retour = retour + "</td>";
    retour = retour + "<td width=50% align=right>";
    if (getNumPage() < getNombrePage()) {
      retour = retour + "<a href=" + getLien() + "?but=" + getApres() + "&recap=" + getFormu().getRecapcheck() + "&premier=" + JString.valueOf(getPremier()) + "&numPag=" + JString.valueOf(getNumPage() + 1) + getApresLienPage() + this.formu.getListeCritereString() + ">Page suivante&gt;&gt;</a>";
    }
    retour = retour + "</td>";
    retour = retour + "</tr>";
    retour = retour + "</table>";
    retour = retour + getDownloadForm();
    return retour;
  }
  public virtual string getBasPagee() {
    string retour = "";
    retour = retour + "<table border=0 cellpadding=0 cellspacing=0 align=center width='100%'>";
    retour = retour + "<tr><td height=25><b>Nombre de r&eacute;sultat :</b> " + Utilitaire.formaterAr(JString.valueOf(this.rs.getSommeEtNombre()[getNombreColonneSomme()])) + "</td><td align='right'><strong>page</strong> " + getNumPage() + " <b>sur</b> " + getNombrePage() + "</td>";
    retour = retour + "</tr>";
    retour = retour + "<tr>";
    retour = retour + "<td width=50% valign='top' height=25>";
    if (getNumPage() > 1) {
      retour = retour + "<a href=" + getApres() + "?a=1" + this.formu.getListeCritereString() + "&premier=" + JString.valueOf(getPremier()) + "&numPag=" + JString.valueOf(getNumPage() - 1) + getApresLienPage() + "&champReturn=etudiant>&lt;&lt;Page pr&eacute;c&eacute;dente</a>";
    }
    retour = retour + "</td>";
    retour = retour + "<td width=50% align=right>";
    if (getNumPage() < getNombrePage()) {
      retour = retour + "<a href=" + getApres() + "?a=1" + this.formu.getListeCritereString() + "&premier=" + JString.valueOf(getPremier()) + "&numPag=" + JString.valueOf(getNumPage() + 1) + getApresLienPage() + "&champReturn=etudiant>Page suivante&gt;&gt;</a>";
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
    return this.apres;
  }
  public virtual string getAWhere() {
    return this.aWhere;
  }
  public virtual void setAWhere(string aWhere) {
    this.aWhere = aWhere;
  }
  public virtual void setApresLienPage(string apresLienPage) {
    this.apresLienPage = apresLienPage;
  }
  public virtual string getApresLienPage() {
    return this.apresLienPage;
  }
  public virtual void setNpp(int npp) {
    this.npp = npp;
  }
  public virtual int getNpp() {
    return this.npp;
  }
  public virtual string[] getTableauAffiche() {
    if (this.tableauAffiche == null || this.tableauAffiche.Length == 0) {
      return this.tableauAfficheDefaut;
    }
    return this.tableauAffiche;
  }
  public virtual string[] getTableauAfficheDefaut() {
    return this.tableauAfficheDefaut;
  }
  public virtual void setTableauAfficheDefaut(string[] tableauAfficheDefaut) {
    this.tableauAfficheDefaut = tableauAfficheDefaut;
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
  public virtual void setPremier(bool premier) {
    this.premier = premier;
  }
  public virtual bool isPremier() {
    return this.premier;
  }
  public virtual string getDownloadForm() {
    string tab = "";
    string tab1 = "";
    try {
      tab = getTableau().getHtml();
      tab1 = getTableau().getHtmlPDF();
    } catch (Exception e) {
      e.printStackTrace();
    }
    string temp = "";
    temp = temp + "<div class='row'>";
    temp = temp + "<div class='row col-md-12'>";
    temp = temp + "<div class='box box-primary box-solid collapsed-box'>";
    temp = temp + "<div class='box-header with-border'>";
    temp = temp + "<h3 class='box-title'>Exporter</h3>";
    temp = temp + "<div class='box-tools pull-right'><button data-original-title='Collapse' class='btn btn-box-tool' data-widget='collapse' data-toggle='tooltip' title=''><i class='fa fa-plus'></i></button> </div>";
    temp = temp + "</div>";
    temp = temp + "<div class='box-body'>";
    temp = temp + "<form action=\"../download\" method=\"post\">";
    temp = temp + "<table id='export'>";
    temp = temp + "<tr>";
    temp = temp + "<th colspan='4'><h3 class='box-title'>Format</h3></th>";
    temp = temp + "<th colspan='2'><h3 class='box-title'>Donn&eacute;es &agrave; exporter</h3></th>";
    temp = temp + "<th></th>";
    temp = temp + "</tr>";
    temp = temp + "<tr>";
    temp = temp + "<td>";
    temp = temp + "<img src='../dist/img/csv_text.png'>";
    temp = temp + "<input type='radio' name='ext' value='csv' checked='checked' />";
    temp = temp + "</td>";
    temp = temp + "<td>";
    temp = temp + "<img src='../dist/img/file_xls.png'>";
    temp = temp + "<input type='radio' name='ext' value='xls' />";
    temp = temp + "</td>";
    temp = temp + "<td>";
    temp = temp + "<img src='../dist/img/file_xml.png'>";
    temp = temp + "<input type='radio' name='ext' value='xml' />";
    temp = temp + "</td>";
    temp = temp + "<td>";
    temp = temp + "<img src='../dist/img/file_pdf.png'>";
    temp = temp + "<input type='radio' name='ext' value='pdf' />";
    temp = temp + "</td>";
    temp = temp + "<td>";
    temp = temp + "<label for='donnee'>Page En Cours </label>";
    temp = temp + "<input type='radio' name='donnee' value=\"0\" checked='checked' />";
    temp = temp + "</td>";
    temp = temp + "<td>";
    temp = temp + "<label for='donnee'>Toutes </label>";
    temp = temp + "<input type='radio' name='donnee' value=\"1\" />";
    temp = temp + "</td>";
    temp = temp + "<td>";
    if (getTableau().getExpxml() != null) {
      temp = temp + "<input type=\"hidden\" name=\"xml\" value=\"" + getTableau().getExpxml().replace('"', '*') + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"csv\" value=\"" + getTableau().getExpcsv().replace('"', '*') + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"awhere\" value=\"" + getAWhere().replace('"', '\'') + "\" />";
      temp = temp + "<input type=\"hidden\" name=\"table\" value=\"" + tab1.replace('"', '*') + "\" />";
    }
    temp = temp + "<input type='submit' value='Exporter' class='btn btn-default' />";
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
    }
}

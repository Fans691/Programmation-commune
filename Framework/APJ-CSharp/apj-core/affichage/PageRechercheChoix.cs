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
    public class PageRechercheChoix : Page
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
  private string champReturn;
  private bool preciserChoix = JBoolean.valueOf(false);
  private bool premier = JBoolean.valueOf(false);
  public virtual bool getPremier() {
    return this.premier;
  }
  public virtual void setPremier(bool premier) {
    this.premier = premier;
  }
  public virtual bool getPreciserChoix() {
    return this.preciserChoix;
  }
  public virtual void setPreciserChoix(bool preciserChoix) {
    this.preciserChoix = preciserChoix;
  }
  public virtual string getChampReturn() {
    return this.champReturn;
  }
  public virtual void setChampReturn(string champReturn) {
    this.champReturn = champReturn;
  }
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
      this.rs = getUtilisateur().getDataPageMax(this.critere, getColInt(), getValInt(), getNumPage(), getAWhere(), getColSomme(), c, this.npp);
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
      getReq().getSession().setAttribute("critere", getCritere());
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
    if (getPreciserChoix() && !getPremier()) {
      Console.WriteLine("choix==");
      getCritere().setMode("choix");
    }
    Console.WriteLine(getCritere().getMode());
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
    if (this.formu.getChamp("colonne").getValeur() != null && this.formu.getChamp("ordre").getValeur().compareToIgnoreCase("-") != 0 && this.formu.getChamp("ordre").getValeur().compareToIgnoreCase("") != 0) {
      setOrdre(" order by " + this.formu.getChamp("colonne").getValeur() + " " + this.formu.getChamp("ordre").getValeur());
    }
    this.aWhere += getOrdre();
  }
  public virtual void creerObjetPage(string[] libEntete) {
    getValeurFormulaire();
    preparerData();
    makeTableauRecap();
    string critereLienTab = "<a href=" + getLien() + "?but=" + getApres() + "&numPag=1" + getApresLienPage() + this.formu.getListeCritereString() + "";
    ClassMAPTable crt = getCritere();
    FieldInfo[] listF = crt.GetType().getDeclaredFields();
    setTableau(new TableauRecherche(getListe(), libEntete, critereLienTab, listF));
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
    ClassMAPTable crt = getCritere();
    FieldInfo[] listF = crt.GetType().getDeclaredFields();
    string[] enteteAuto = getTableauAffiche();
    if (getTableauAffiche() == null) {
      setTableau(new TableauRecherche(getListe(), libEnteteDefaut, critereLienTab, listF));
    } else {
      setTableau(new TableauRecherche(getListe(), enteteAuto, critereLienTab, listF));
    }
  }
  private void updateBaseLien() {
    string temp = "../" + getLien();
    setLien(temp);
  }
  public PageRechercheChoix(ClassMAPTable o, HttpServletRequest req, string[] vrt, string[] listInterval, int nbRange, string[] tabAff, int nbAff) {
    setBase(o);
    setCritere((ClassMAPTable)JClass.forName(o.getClassName()).newInstance());
    setReq(req);
    this.formu = new Formulaire();
    this.formu.setObjet(getBase());
    this.formu.makeChampFormu(vrt, listInterval, nbRange);
    setNbTableauAffiche(nbAff);
    setTableauAfficheDefaut(tabAff);
    makeTableauAffiche();
    this.formu.makeChampTableauAffiche(getNbTableauAffiche(), tabAff);
  }
  public PageRechercheChoix(ClassMAPTable o, HttpServletRequest req, string[] vrt, string[] listInterval, int nbRange, string[] tabAff, int nbAff, bool premier) {
    setReq(req);
    setBase(o);
    setCritere((ClassMAPTable)JClass.forName(o.getClassName()).newInstance());
    this.formu = new Formulaire();
    this.formu.setObjet(getBase());
    this.formu.makeChampFormu(vrt, listInterval, nbRange);
    setNbTableauAffiche(nbAff);
    setTableauAfficheDefaut(tabAff);
    setPremier(premier);
    Console.WriteLine("premierr====" + getReq().getParameter("premier"));
    if (getReq().getParameter("premier") != null && getReq().getParameter("premier").compareToIgnoreCase("") != 0) {
      setPremier(JBoolean.valueOf(JBoolean.valueOf(getReq().getParameter("premier"))));
    }
    makeTableauAffiche();
    this.formu.makeChampTableauAffiche(getNbTableauAffiche(), tabAff);
  }
  public PageRechercheChoix(ClassMAPTable o, HttpServletRequest req, string[] vrt, string[] listInterval, int nbRange) {
    setBase(o);
    setCritere((ClassMAPTable)JClass.forName(o.getClassName()).newInstance());
    setReq(req);
    this.formu = new Formulaire();
    this.formu.setObjet(getBase());
    this.formu.makeChampFormu(vrt, listInterval, nbRange);
  }
  public PageRechercheChoix(ClassMAPTable o, HttpServletRequest req, string[] vrt, string[] listInterval, int nbRange, string champReturn) {
    setBase(o);
    setCritere((ClassMAPTable)JClass.forName(o.getClassName()).newInstance());
    setReq(req);
    setChampReturn(champReturn);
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
  public virtual string getBasPage() {
    string retour = "";
    retour = retour + "<table border=0 cellpadding=0 cellspacing=0 align=center width='100%'>";
    retour = retour + "<tr><td height=25><b>Nombre de r&eacute;sultat :</b> " + Utilitaire.formaterSansVirgule(this.rs.getSommeEtNombre()[getNombreColonneSomme()]) + "</td><td align='right'><strong>page</strong> " + getNumPage() + " <b>sur</b> " + getNombrePage() + "</td>";
    retour = retour + "</tr>";
    retour = retour + "<tr>";
    retour = retour + "<td width=50% valign='top' height=25>";
    if (getNumPage() > 1) {
      retour = retour + "<a href=" + getApres() + "?numPag=" + JString.valueOf(getNumPage() - 1) + getApresLienPage() + this.formu.getListeCritereString() + "&recap=" + getFormu().getRecapcheck() + "&champReturn=" + getChampReturn() + ">&lt;&lt;Page pr&eacute;c&eacute;dente</a>";
    }
    retour = retour + "</td>";
    retour = retour + "<td width=50% align=right>";
    if (getNumPage() < getNombrePage()) {
      retour = retour + "<a href=" + getApres() + "?numPag=" + JString.valueOf(getNumPage() + 1) + getApresLienPage() + this.formu.getListeCritereString() + "&recap=" + getFormu().getRecapcheck() + "&champReturn=" + getChampReturn() + ">Page suivante&gt;&gt;</a>";
    }
    retour = retour + "</td>";
    retour = retour + "</tr>";
    retour = retour + "</table>";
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
      retour = retour + "<a href=" + getApres() + "?a=1" + this.formu.getListeCritereString() + "&numPag=" + JString.valueOf(getNumPage() - 1) + getApresLienPage() + "&champReturn=etudiant>&lt;&lt;Page pr&eacute;c&eacute;dente</a>";
    }
    retour = retour + "</td>";
    retour = retour + "<td width=50% align=right>";
    if (getNumPage() < getNombrePage()) {
      retour = retour + "<a href=" + getApres() + "?a=1" + this.formu.getListeCritereString() + "&numPag=" + JString.valueOf(getNumPage() + 1) + getApresLienPage() + "&champReturn=etudiant>Page suivante&gt;&gt;</a>";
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
    }
}

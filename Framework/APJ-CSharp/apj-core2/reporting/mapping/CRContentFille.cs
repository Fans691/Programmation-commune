using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using ClassFille = bean.ClassFille;
using BeanChamp = bean.Champ;

namespace reporting.mapping
{
    public class CRContentFille : ClassFille
    {
  private string id;
  private string idCrContent;
  private string libEntete;
  private string libEnteteAfficher;
  private int colSomme;
  private int colDate;
  public CRContentFille() {
    setNomTable("CRCONTENTFILLE");
    setNomClasseMere("reporting.mapping.CRContent");
    setLiaisonMere("idCrContent");
  }
  public override void construirePK(Connection c) {
    preparePk("CRCF", "getseqCRContentFille");
    setId(makePK(c));
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getIdCrContent() {
    return this.idCrContent;
  }
  public virtual void setIdCrContent(string idCrContent) {
    this.idCrContent = idCrContent;
  }
  public virtual string getLibEntete() {
    return this.libEntete;
  }
  public virtual void setLibEntete(string libEntete) {
    this.libEntete = libEntete;
  }
  public virtual string getLibEnteteAfficher() {
    return this.libEnteteAfficher;
  }
  public virtual void setLibEnteteAfficher(string libEnteteAfficher) {
    this.libEnteteAfficher = libEnteteAfficher;
  }
  public virtual int getColSomme() {
    return this.colSomme;
  }
  public virtual void setColSomme(int colSomme) {
    this.colSomme = colSomme;
  }
  public virtual int getColDate() {
    return this.colDate;
  }
  public virtual void setColDate(int colDate) {
    this.colDate = colDate;
  }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using ClassMere = bean.ClassMere;
using BeanChamp = bean.Champ;

namespace reporting.mapping
{
    public class CRContent : ClassMere
    {
  private string id;
  private string titre;
  private string paragraphe;
  private string mapping;
  private string vue;
  private int graphe;
  private int ordre;
  private string requeteSql;
  public CRContent() {
    setNomTable("CRCONTENT");
    setNomClasseFille("reporting.mapping.CRContentFille");
    setLiaisonFille("idCrContent");
  }
  public override void construirePK(Connection c) {
    preparePk("CRC", "getseqCRContent");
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
  public virtual string getMapping() {
    return this.mapping;
  }
  public virtual void setMapping(string mapping) {
    this.mapping = mapping;
  }
  public virtual string getVue() {
    return this.vue;
  }
  public virtual void setVue(string vue) {
    this.vue = vue;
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
    }
}

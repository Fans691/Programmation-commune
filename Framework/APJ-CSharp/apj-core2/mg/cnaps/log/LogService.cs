using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using utilitaire;
using ClassMAPTable = bean.ClassMAPTable;
using Utilitaire = utilitaire.Utilitaire;
using BeanChamp = bean.Champ;

namespace mg.cnaps.log
{
    public class LogService : ClassMAPTable
    {
  private string id;
  private string libelle;
  private string code_dr;
  private string dr_rattache;
  private string code_service;
  public virtual void setCode_service(string code_service) {
    this.code_service = code_service;
  }
  public virtual string getCode_service() {
    return this.code_service;
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public override void construirePK(Connection c) {
    preparePk("SERV", "GETSEQLOGSERVICE");
    setId(makePK(c));
  }
  public LogService() {
    setNomTable("log_service");
  }
  public LogService(string libelle, string code_dr, string dr_rattache) {
    setNomTable("log_service");
    setLibelle(libelle);
    setCode_dr(code_dr);
    setDr_rattache(dr_rattache);
  }
  public LogService(string id, string libelle, string code_dr, string dr_rattache) {
    setNomTable("log_service");
    setId(id);
    setLibelle(libelle);
    setCode_dr(code_dr);
    setDr_rattache(dr_rattache);
  }
  public LogService(string id, string libelle, string code_dr, string dr_rattache, string code_service) {
    setNomTable("log_service");
    setId(id);
    setLibelle(libelle);
    setCode_dr(code_dr);
    setDr_rattache(dr_rattache);
    setCode_service(code_service);
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getLibelle() {
    return Utilitaire.champNull(this.libelle);
  }
  public virtual void setLibelle(string libelle) {
    this.libelle = libelle;
  }
  public virtual string getCode_dr() {
    return Utilitaire.champNull(this.code_dr);
  }
  public virtual void setCode_dr(string code_dr) {
    if (getMode().compareTo("modif") != 0) {
      this.code_dr = code_dr;
      return;
    }
    if (code_dr == "") throw new Exception("Champ Code Direction Regionale manquant");
    this.code_dr = code_dr;
  }
  public virtual string getDr_rattache() {
    return Utilitaire.champNull(this.dr_rattache);
  }
  public virtual void setDr_rattache(string dr_rattache) {
    this.dr_rattache = dr_rattache;
  }
  public override string getValColLibelle() {
    return this.libelle;
  }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using ClassMAPTable = bean.ClassMAPTable;
using BeanChamp = bean.Champ;

namespace utilisateur
{
    public class UtilisateurRole : ClassMAPTable
    {
  private int rang;
  private int refuser;
  private string loginuser;
  private string pwduser;
  private string direction;
  private string service;
  private string codeEtablissement;
  private string idrole;
  private string nomuser;
  private string teluser;
  private string adruser;
  public virtual string getDirection() {
    return this.direction;
  }
  public virtual void setDirection(string direction) {
    this.direction = direction;
  }
  public virtual string getCodeEtablissement() {
    return this.codeEtablissement;
  }
  public virtual void setCodeEtablissement(string codeEtablissement) {
    this.codeEtablissement = codeEtablissement;
  }
  public virtual string getService() {
    return this.service;
  }
  public virtual void setService(string service) {
    this.service = service;
  }
  public virtual int getRefuser() {
    return this.refuser;
  }
  public virtual void setRefuser(int refuser) {
    this.refuser = refuser;
  }
  public virtual string getLoginuser() {
    return this.loginuser;
  }
  public virtual void setLoginuser(string loginuser) {
    this.loginuser = loginuser;
  }
  public virtual string getPwduser() {
    return this.pwduser;
  }
  public virtual void setPwduser(string pwduser) {
    this.pwduser = pwduser;
  }
  public virtual string getIdrole() {
    return this.idrole;
  }
  public virtual void setIdrole(string idrole) {
    this.idrole = idrole;
  }
  public virtual string getNomuser() {
    return this.nomuser;
  }
  public virtual void setNomuser(string nomuser) {
    this.nomuser = nomuser;
  }
  public virtual string getTeluser() {
    return this.teluser;
  }
  public virtual void setTeluser(string teluser) {
    this.teluser = teluser;
  }
  public virtual string getAdruser() {
    return this.adruser;
  }
  public virtual void setAdruser(string adruser) {
    this.adruser = adruser;
  }
  public UtilisateurRole() {
    setNomTable("utilisateurrole");
  }
  public virtual int getRang() {
    return this.rang;
  }
  public virtual void setRang(int rang) {
    this.rang = rang;
  }
  public override string getTuppleID() {
    return this.refuser + "";
  }
  public override string getAttributIDName() {
    return "refuser";
  }
    }
}

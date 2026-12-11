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
    public class Utilisateur : ClassMAPTable
    {
  private string refuser;
  private string loginuser;
  private string pwduser;
  private string idrole;
  private string nomuser;
  private string teluser;
  private string adruser;
  public Utilisateur() {
    setNomTable("utilisateur");
  }
  public Utilisateur(string loginuser, string pwduser, string idrole, string nomuser, string teluser) {
    setLoginuser(loginuser);
    setPwduser(pwduser);
    setIdrole(idrole);
    setNomuser(nomuser);
    setTeluser(teluser);
  }
  public Utilisateur(string loginuser, string pwduser, string idrole, string nomuser, string teluser, string adruser) {
    setLoginuser(loginuser);
    setPwduser(pwduser);
    setIdrole(idrole);
    setNomuser(nomuser);
    setTeluser(teluser);
    setAdruser(adruser);
  }
  public virtual string getAdruser() {
    return this.adruser;
  }
  public virtual void setAdruser(string adruser) {
    this.adruser = adruser;
  }
  public virtual string getRefuser() {
    return this.refuser;
  }
  public virtual void setRefuser(string refuser) {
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
  public virtual string getIdRole() {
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
  public override string getTuppleID() {
    return this.refuser;
  }
  public override string getAttributIDName() {
    return "refuser";
  }
  public override void construirePK(Connection c) {
    setNomTable("user_bo");
    preparePk("USER", "getSeqUtilisateur");
    setRefuser(makePK(c));
  }
    }
}

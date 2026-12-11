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
    public class UserMenu : ClassMAPTable
    {
  private string id;
  private string idrole;
  private string idmenu;
  private string codeservice;
  private string codedir;
  private int interdit;
  private string refuser;
  public UserMenu(string idrole, string idmenu, string codeservice, string codedir, int interdit, string refuser) {
    this.idrole = idrole;
    this.idmenu = idmenu;
    this.codeservice = codeservice;
    this.codedir = codedir;
    this.interdit = interdit;
    this.refuser = refuser;
  }
  public override void construirePK(Connection c) {
    setNomTable("usermenu");
    preparePk("MEN", "getSeqUserMenu");
    setId(makePK(c));
  }
  public UserMenu() {
    setNomTable("usermenu");
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getIdrole() {
    return this.idrole;
  }
  public virtual void setIdrole(string idrole) {
    this.idrole = idrole;
  }
  public virtual string getIdmenu() {
    return this.idmenu;
  }
  public virtual void setIdmenu(string idmenu) {
    this.idmenu = idmenu;
  }
  public virtual string getCodeservice() {
    return this.codeservice;
  }
  public virtual void setCodeservice(string codeservice) {
    this.codeservice = codeservice;
  }
  public virtual string getCodedir() {
    return this.codedir;
  }
  public virtual void setCodedir(string codedir) {
    this.codedir = codedir;
  }
  public virtual string getRefuser() {
    return this.refuser;
  }
  public virtual void setRefuser(string refuser) {
    this.refuser = refuser;
  }
  public virtual int getInterdit() {
    return this.interdit;
  }
  public virtual void setInterdit(int interdit) {
    this.interdit = interdit;
  }
  public override string getTuppleID() {
    return getId();
  }
  public override string getAttributIDName() {
    return "id";
  }
    }
}

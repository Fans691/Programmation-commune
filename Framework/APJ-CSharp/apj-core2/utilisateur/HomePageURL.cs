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
    public class HomePageURL : ClassMAPTable
    {
  private string id;
  private string codeservice;
  private string urlpage;
  private string idrole;
  private string codedir;
  public HomePageURL() {
    setNomTable("USERHOMEPAGE");
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getCodeservice() {
    return this.codeservice;
  }
  public virtual void setCodeservice(string codeservice) {
    this.codeservice = codeservice;
  }
  public virtual string getUrlpage() {
    return this.urlpage;
  }
  public virtual void setUrlpage(string urlpage) {
    this.urlpage = urlpage;
  }
  public virtual string getIdrole() {
    return this.idrole;
  }
  public virtual void setIdrole(string idrole) {
    this.idrole = idrole;
  }
  public virtual string getCodedir() {
    return this.codedir;
  }
  public virtual void setCodedir(string codedir) {
    this.codedir = codedir;
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public override void construirePK(Connection c) {
    preparePk("UHP", "getSeqHomePageURL");
    setId(makePK(c));
  }
    }
}

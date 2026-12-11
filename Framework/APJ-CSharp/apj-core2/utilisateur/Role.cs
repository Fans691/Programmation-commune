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
    public class Role : ClassMAPTable
    {
  private string idrole;
  private string descrole;
  private int rang;
  public Role() {
    setNomTable("roles");
  }
  public virtual string getIdrole() {
    return this.idrole;
  }
  public virtual void setIdrole(string idrole) {
    this.idrole = idrole;
  }
  public virtual string getDescrole() {
    return this.descrole;
  }
  public virtual void setDescrole(string descrole) {
    this.descrole = descrole;
  }
  public virtual int getRang() {
    return this.rang;
  }
  public virtual void setRang(int rang) {
    this.rang = rang;
  }
  public override void construirePK(Connection c) {
    setNomTable("roles");
    preparePk("ROL", "getSeqRoles");
    setIdrole(makePK(c));
  }
  public override string getTuppleID() {
    return getIdrole();
  }
  public override string getAttributIDName() {
    return "idrole";
  }
    }
}

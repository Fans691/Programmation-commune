using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using ClassEtat = bean.ClassEtat;
using BeanChamp = bean.Champ;

namespace chatbot.templates
{
    public class ExempleEtat : ClassEtat
    {
  string id;
  string var1;
  string var2;
  public ExempleEtat() {
    setNomTable("exemple_etat");
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public override void construirePK(Connection c) {
    preparePk("ET", "getSeqExempleEtat");
    setId(makePK(c));
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getVar1() {
    return this.var1;
  }
  public virtual void setVar1(string var1) {
    this.var1 = var1;
  }
  public virtual string getVar2() {
    return this.var2;
  }
  public virtual void setVar2(string var2) {
    this.var2 = var2;
  }
    }
}

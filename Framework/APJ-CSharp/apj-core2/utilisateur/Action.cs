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
    public class Action : ClassMAPTable
    {
  private string id;
  private string val;
  private string desce;
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getVal() {
    return this.val;
  }
  public virtual void setVal(string val) {
    this.val = val;
  }
  public virtual string getDesce() {
    return this.desce;
  }
  public virtual void setDesce(string desce) {
    this.desce = desce;
  }
  public override void construirePK(Connection c) {
    setNomTable("action");
    preparePk("ACT", "SEQ_ACT");
    setId(makePK(c));
  }
  public override string getTuppleID() {
    return getId();
  }
  public override string getAttributIDName() {
    return "id";
  }
    }
}

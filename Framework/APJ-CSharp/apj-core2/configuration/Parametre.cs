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

namespace configuration
{
    public class Parametre : ClassMAPTable
    {
  private string id;
  private string idrole;
  private double valeurpourc;
  public virtual string getId() {
    return this.id;
  }
  public Parametre(string id, string idrole, double valeurpourc) {
    setNomTable("parametre");
    setId(id);
    setIdrole(idrole);
    setValeurpourc(valeurpourc);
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
  public virtual double getValeurpourc() {
    return this.valeurpourc;
  }
  public virtual void setValeurpourc(double valeurpourc) {
    this.valeurpourc = valeurpourc;
  }
  public Parametre() {
    setNomTable("parametre");
  }
  public override string getAttributIDName() {
    return "id";
  }
  public override string getTuppleID() {
    return this.id;
  }
    }
}

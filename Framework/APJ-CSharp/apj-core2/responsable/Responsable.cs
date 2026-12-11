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

namespace responsable
{
    public class Responsable : ClassMAPTable
    {
  private string id;
  private string nom;
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getNom() {
    return this.nom;
  }
  public virtual void setNom(string nom) {
    this.nom = nom;
  }
  public Responsable() {
    setNomTable("RESPONSABLE");
  }
  public override void construirePK(Connection c) {
    setNomTable("RESPONSABLE");
    preparePk("RESP", "getseqresponsable");
    setId(makePK(c));
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
    }
}

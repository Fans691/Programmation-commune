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

namespace config
{
    public class ClasseEtFiche : ClassMAPTable
    {
  string id;
  string classe;
  public virtual string getId() {
    return this.id;
  }
  string fiche; string libelle;
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getClasse() {
    return this.classe;
  }
  public virtual void setClasse(string classe) {
    this.classe = classe;
  }
  public virtual string getFiche() {
    return this.fiche;
  }
  public virtual void setFiche(string fiche) {
    this.fiche = fiche;
  }
  public virtual string getLibelle() {
    return this.libelle;
  }
  public virtual void setLibelle(string libelle) {
    this.libelle = libelle;
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
    }
}

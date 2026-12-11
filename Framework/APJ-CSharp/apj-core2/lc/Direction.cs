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

namespace lc
{
    public class Direction : ClassMAPTable
    {
  public string idDir;
  public string libelledir;
  public string descdir;
  public double idDirecteur;
  public string abbrevDir;
  public Direction() {
    setNomTable("direction");
  }
  public Direction(string libelledir, string descdir, double idDirecteur, string abbrevDir) {
    this.libelledir = libelledir;
    this.descdir = descdir;
    this.idDirecteur = idDirecteur;
    this.abbrevDir = abbrevDir;
    setNomTable("direction");
  }
  public Direction(string idDir, string libelledir, string descdir, double idDirecteur, string abbrevDir) {
    this.idDir = idDir;
    this.libelledir = libelledir;
    this.descdir = descdir;
    this.idDirecteur = idDirecteur;
    this.abbrevDir = abbrevDir;
    setNomTable("direction");
  }
  public override string getAttributIDName() {
    return "idDir";
  }
  public override string getTuppleID() {
    return JString.valueOf(this.idDir);
  }
  public virtual string getAbbrevDir() {
    return this.abbrevDir;
  }
  public virtual void setAbbrevDir(string abbrevDir) {
    this.abbrevDir = abbrevDir;
  }
  public virtual string getDescdir() {
    return this.descdir;
  }
  public virtual void setDescdir(string descdi) {
    this.descdir = descdi;
  }
  public virtual string getIdDir() {
    return this.idDir;
  }
  public virtual void setIdDir(string id) {
    this.idDir = id;
  }
  public virtual double getIdDirecteur() {
    return this.idDirecteur;
  }
  public virtual void setIdDirecteur(double idDirecteur) {
    this.idDirecteur = idDirecteur;
  }
  public virtual string getLibelledir() {
    return this.libelledir;
  }
  public virtual void setLibelledir(string libelledir) {
    this.libelledir = libelledir;
  }
  public override void construirePK(Connection c) {
    setNomTable("direction");
    preparePk("DIR", "getSeqDirection");
    setIdDir(makePK(c));
  }
    }
}

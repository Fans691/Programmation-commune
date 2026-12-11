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
    public class RestrictionLibelle : ClassMAPTable
    {
  private string idrole;
  private string tablename;
  private string ajout;
  private string modif;
  private string suppr;
  private string read;
  private string idaction;
  private string iddirection;
  public RestrictionLibelle(string idrole, string tablename, string ajout, string modif, string suppr, string read, string idaction, string iddirection) {
    setIdrole(idrole);
    setTablename(tablename);
    setAjout(ajout);
    setModif(modif);
    setSuppr(suppr);
    setRead(read);
    setIdaction(idaction);
    setIddirection(iddirection);
    setNomTable("RESTRICTION_LIBELLE");
  }
  public virtual string getIddirection() {
    return this.iddirection;
  }
  public virtual void setIddirection(string iddirection) {
    this.iddirection = iddirection;
  }
  public RestrictionLibelle() {
    setNomTable("RESTRICTION_LIBELLE");
  }
  public virtual string getIdrole() {
    return this.idrole;
  }
  public virtual void setIdrole(string idrole) {
    this.idrole = idrole;
  }
  public virtual string getTablename() {
    return this.tablename;
  }
  public virtual void setTablename(string tablename) {
    this.tablename = tablename;
  }
  public virtual string getAjout() {
    return this.ajout;
  }
  public virtual void setAjout(string ajout) {
    this.ajout = ajout;
  }
  public virtual string getModif() {
    return this.modif;
  }
  public virtual void setModif(string modif) {
    this.modif = modif;
  }
  public virtual string getSuppr() {
    return this.suppr;
  }
  public virtual void setSuppr(string suppr) {
    this.suppr = suppr;
  }
  public virtual string getRead() {
    return this.read;
  }
  public virtual void setRead(string read) {
    this.read = read;
  }
  public override string getTuppleID() {
    return getIdrole();
  }
  public override string getAttributIDName() {
    return "idrole";
  }
  public virtual string getIdaction() {
    return this.idaction;
  }
  public virtual void setIdaction(string idaction) {
    this.idaction = idaction;
  }
    }
}

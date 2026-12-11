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
    public class Restriction : ClassMAPTable
    {
  private string id;
  private string idrole;
  private string idaction;
  private string tablename;
  private string autorisation;
  private string description;
  private string iddirection;
  public Restriction(string idrole, string idaction, string tablename, string autorisation, string description, string iddirection) {
    setIdrole(idrole);
    setIdaction(idaction);
    setTablename(tablename);
    setAutorisation("false");
    setDescription(description);
    setIddirection(iddirection);
    setNomTable("restriction");
  }
  public virtual string getIddirection() {
    return this.iddirection;
  }
  public virtual void setIddirection(string iddirection) {
    this.iddirection = iddirection;
  }
  public Restriction(string idrole, string idpermission, string nt) {
    setNomTable("restriction");
    setIdrole(idrole);
    setIdaction(idpermission);
    setTablename(nt);
    setAutorisation("false");
    setDescription("");
  }
  public Restriction(string idrole, string action, string nt, string direction) {
    setNomTable("restriction");
    setIdrole(idrole);
    setIdaction(action);
    setTablename(nt);
    setAutorisation("non");
    setIddirection(direction);
  }
  public Restriction() {
    setNomTable("restriction");
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public override void construirePK(Connection c) {
    setNomTable("restriction");
    preparePk("RES", "getSeqRestriction");
    setId(makePK(c));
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
  public virtual string getIdaction() {
    return this.idaction;
  }
  public virtual void setIdaction(string idaction) {
    this.idaction = idaction;
  }
  public virtual string getTablename() {
    return this.tablename;
  }
  public virtual void setTablename(string idelement) {
    this.tablename = idelement;
  }
  public virtual string getAutorisation() {
    return this.autorisation;
  }
  public virtual void setAutorisation(string autorisation) {
    this.autorisation = autorisation;
  }
  public virtual string getDescription() {
    return this.description;
  }
  public virtual void setDescription(string description) {
    this.description = description;
  }
    }
}

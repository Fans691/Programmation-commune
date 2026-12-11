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

namespace mg.spat
{
    public class AttacherFichier : ClassMAPTable
    {
  private string id;
  private string chemin;
  private string libelle;
  private string mere;
  private Timestamp daty;
  public virtual string getChemin() {
    return this.chemin;
  }
  public virtual void setChemin(string chemin) {
    this.chemin = chemin;
  }
  public virtual string getLibelle() {
    return this.libelle;
  }
  public virtual void setLibelle(string libelle) {
    this.libelle = libelle;
  }
  public virtual string getMere() {
    return this.mere;
  }
  public virtual void setMere(string mere) {
    this.mere = mere;
  }
  public virtual Timestamp getDaty() {
    return this.daty;
  }
  public virtual void setDaty(Timestamp daty) {
    this.daty = daty;
  }
  public AttacherFichier() {
    setNomTable("ATTACHER_FICHIER");
  }
  public override void construirePK(Connection c) {
    preparePk("ATT", "GETSEQ_ATTACHER_FICHIER");
    setId(makePK(c));
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
    }
}

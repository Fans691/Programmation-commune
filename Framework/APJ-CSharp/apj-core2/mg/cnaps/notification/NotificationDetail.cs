using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using utilitaire;
using ClassMAPTable = bean.ClassMAPTable;
using Utilitaire = utilitaire.Utilitaire;
using BeanChamp = bean.Champ;

namespace mg.cnaps.notification
{
    public class NotificationDetail : ClassMAPTable
    {
  private string id;
  private string idnotif;
  private string refuser;
  private string nom;
  private string prenom;
  private string iduser;
  private string idobjet;
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public override void construirePK(Connection c) {
    preparePk("NFD", "getSeqNOTIFDETAIL");
    setId(makePK(c));
  }
  public NotificationDetail() {
    setNomTable("notif_detail");
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getIdnotif() {
    return this.idnotif;
  }
  public virtual void setIdnotif(string idnotif) {
    this.idnotif = idnotif;
  }
  public virtual string getRefuser() {
    return this.refuser;
  }
  public virtual void setRefuser(string refuser) {
    this.refuser = refuser;
  }
  public virtual string getNom() {
    return this.nom;
  }
  public virtual void setNom(string nom) {
    this.nom = nom;
  }
  public virtual string getPrenom() {
    return this.prenom;
  }
  public virtual void setPrenom(string prenom) {
    this.prenom = prenom;
  }
  public virtual string getIduser() {
    return this.iduser;
  }
  public virtual void setIduser(string iduser) {
    if (getMode().compareTo("modif") == 0 && iduser != null && iduser.contains("/")) {
      string[] g = Utilitaire.split(iduser, "/");
      string t = g[0];
      this.iduser = g[0];
      return;
    }
    this.iduser = iduser;
  }
  public virtual string getIdobjet() {
    return this.idobjet;
  }
  public virtual void setIdobjet(string idobjet) {
    this.idobjet = idobjet;
  }
    }
}

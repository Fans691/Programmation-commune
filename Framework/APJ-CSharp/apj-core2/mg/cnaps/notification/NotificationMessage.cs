using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using utilitaire;
using Annotation = bean.Annotation;
using ClassEtat = bean.ClassEtat;
using Utilitaire = utilitaire.Utilitaire;
using BeanChamp = bean.Champ;

namespace mg.cnaps.notification
{
    public class NotificationMessage : ClassEtat
    {
  private string id;
  private string message;
  private Date daty;
  private string objet;
  private string destinataire;
  private string idobjet;
  private string lien;
  private new string service;
  private int priorite;
  private int classee;
  private string heure;
  [Annotation("Utilisateur")]
  private string iduser_recevant;
  private string prestation;
  public virtual string getPrestation() {
    return this.prestation;
  }
  public virtual void setPrestation(string prestation) {
    this.prestation = prestation;
  }
  public virtual int getPriorite() {
    return this.priorite;
  }
  public override string getService() {
    return this.service;
  }
  public override void setService(string service) {
    this.service = service;
  }
  public virtual void setPriorite(int priorite) {
    this.priorite = priorite;
  }
  public virtual int getClassee() {
    return this.classee;
  }
  public virtual void setClassee(int classee) {
    this.classee = classee;
  }
  public virtual string getIduser_recevant() {
    return this.iduser_recevant;
  }
  public virtual void setIduser_recevant(string iduser_recevant) {
    if (getMode().compareTo("modif") == 0 && iduser_recevant != null && iduser_recevant.contains("/")) {
      string[] g = Utilitaire.split(iduser_recevant, "/");
      this.iduser_recevant = g[0];
      return;
    }
    this.iduser_recevant = iduser_recevant;
  }
  public virtual string getIdobjet() {
    return this.idobjet;
  }
  public virtual void setIdobjet(string idobjet) {
    if ((getMode().compareTo("modif") == 0 && idobjet == null) || (idobjet != null && idobjet.compareToIgnoreCase("") == 0)) {
      throw new Exception("Le champ id objet ne doit pas etre vide");
    }
    this.idobjet = idobjet;
  }
  public virtual string getLien() {
    return this.lien;
  }
  public virtual void setLien(string lien) {
    this.lien = lien;
  }
  public virtual string getDestinataire() {
    return this.destinataire;
  }
  public virtual void setDestinataire(string destinataire) {
    this.destinataire = destinataire;
  }
  public virtual Date getDaty() {
    return this.daty;
  }
  public virtual void setDaty(Date daty) {
    this.daty = daty;
  }
  public virtual string getObjet() {
    return this.objet;
  }
  public virtual void setObjet(string objet) {
    this.objet = objet;
  }
  public NotificationMessage() {
    setNomTable("NOTIFICATION");
  }
  public override void construirePK(Connection c) {
    preparePk("NOTIF", "getSeqNotification");
    setId(makePK(c));
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getMessage() {
    return this.message;
  }
  public virtual void setMessage(string message) {
    this.message = message;
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public virtual string getHeure() {
    return this.heure;
  }
  public virtual void setHeure(string heure) {
    this.heure = heure;
  }
    }
}

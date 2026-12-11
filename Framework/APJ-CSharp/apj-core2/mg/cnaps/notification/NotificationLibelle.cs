using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using utilitaire;
using ClassEtat = bean.ClassEtat;
using Utilitaire = utilitaire.Utilitaire;
using BeanChamp = bean.Champ;

namespace mg.cnaps.notification
{
    public class NotificationLibelle : ClassEtat
    {
  private string id;
  private string objet;
  private string message;
  private string expediteur;
  private string idobjet;
  private string idpers;
  private string idservice;
  private string iddirection;
  private int priorite;
  private int classee;
  private string lien;
  private Date daty;
  private string iduser_recevant;
  private string destinataire;
  public NotificationLibelle() {
    setNomTable("NOTIFICATION_LIBELLE2");
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getObjet() {
    return this.objet;
  }
  public virtual void setObjet(string objet) {
    this.objet = objet;
  }
  public virtual string getMessage() {
    return this.message;
  }
  public virtual void setMessage(string message) {
    this.message = message;
  }
  public virtual string getIdobjet() {
    return this.idobjet;
  }
  public virtual void setIdobjet(string idobjet) {
    this.idobjet = idobjet;
  }
  public virtual int getPriorite() {
    return this.priorite;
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
  public virtual string getLien() {
    return this.lien;
  }
  public virtual void setLien(string lien) {
    this.lien = lien;
  }
  public virtual Date getDaty() {
    return this.daty;
  }
  public virtual void setDaty(Date daty) {
    this.daty = daty;
  }
  public virtual string getIduser_recevant() {
    return this.iduser_recevant;
  }
  public virtual void setIduser_recevant(string iduser_recevant) {
    if (getMode().compareTo("modif") == 0 && iduser_recevant != null && iduser_recevant.contains("/")) {
      string[] g = Utilitaire.split(iduser_recevant, "/");
      string t = g[0];
      this.iduser_recevant = g[0];
      return;
    }
    this.iduser_recevant = iduser_recevant;
  }
  public virtual string getExpediteur() {
    return this.expediteur;
  }
  public virtual void setExpediteur(string expediteur) {
    this.expediteur = expediteur;
  }
  public virtual string getDestinataire() {
    return this.destinataire;
  }
  public virtual void setDestinataire(string destinataire) {
    this.destinataire = destinataire;
  }
  public virtual string getIdpers() {
    return this.idpers;
  }
  public virtual void setIdpers(string idpers) {
    this.idpers = idpers;
  }
  public virtual string getIdservice() {
    return this.idservice;
  }
  public virtual void setIdservice(string idservice) {
    this.idservice = idservice;
  }
  public virtual string getIddirection() {
    return this.iddirection;
  }
  public virtual void setIddirection(string iddirection) {
    this.iddirection = iddirection;
  }
    }
}

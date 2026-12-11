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
    public class NotificationMessageLibelle : ClassMAPTable
    {
  private string id;
  private string objet_message;
  private string message;
  private string expediteur;
  private string direction_expediteur;
  private string service;
  private string service_destinataire;
  private string idobjet;
  private int etat;
  private int priorite;
  private int classee;
  private string lien;
  private Date daty;
  private string IDUSER_RECEVANT;
  private string iduser;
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
  public virtual string getIDUSER_RECEVANT() {
    return this.IDUSER_RECEVANT;
  }
  public virtual void setIDUSER_RECEVANT(string IDUSER_RECEVANT) {
    if (getMode().compareTo("modif") == 0 && IDUSER_RECEVANT != null && IDUSER_RECEVANT.contains("/")) {
      string[] g = Utilitaire.split(IDUSER_RECEVANT, "/");
      string t = g[0];
      this.IDUSER_RECEVANT = g[0];
      return;
    }
    this.IDUSER_RECEVANT = IDUSER_RECEVANT;
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getObjet_message() {
    return this.objet_message;
  }
  public virtual void setObjet_message(string objet_message) {
    this.objet_message = objet_message;
  }
  public virtual string getMessage() {
    return this.message;
  }
  public virtual void setMessage(string message) {
    this.message = message;
  }
  public virtual string getExpediteur() {
    return this.expediteur;
  }
  public virtual void setExpediteur(string expediteur) {
    this.expediteur = expediteur;
  }
  public virtual string getDirection_expediteur() {
    return this.direction_expediteur;
  }
  public virtual void setDirection_expediteur(string direction_expediteur) {
    this.direction_expediteur = direction_expediteur;
  }
  public virtual string getService() {
    return this.service;
  }
  public virtual void setService(string service) {
    this.service = service;
  }
  public virtual string getService_destinataire() {
    return this.service_destinataire;
  }
  public virtual void setService_destinataire(string service_destinataire) {
    this.service_destinataire = service_destinataire;
  }
  public virtual string getIdobjet() {
    return this.idobjet;
  }
  public virtual void setIdobjet(string idobjet) {
    this.idobjet = idobjet;
  }
  public virtual int getEtat() {
    return this.etat;
  }
  public virtual void setEtat(int etat) {
    this.etat = etat;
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
  public NotificationMessageLibelle() {
    setNomTable("notification_libelle");
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using ClassEtat = bean.ClassEtat;
using BeanChamp = bean.Champ;

namespace notification
{
    public class NotificationLibelle : ClassEtat
    {
  private string id;
  private string objet;
  private string message;
  private string iduser;
  private string direction;
  private new string service;
  private string destinataire;
  public NotificationLibelle() {
    setNomTable("NOTIFICATION");
  }
  private string idobjet; private string lien; private string iduser_recevant; private string prestation; private string heure; private Date daty; private int priorite; private int classee;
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
  public virtual string getPrestation() {
    return this.prestation;
  }
  public virtual void setPrestation(string prestation) {
    this.prestation = prestation;
  }
  public virtual string getIdobjet() {
    return this.idobjet;
  }
  public virtual void setIdobjet(string idobjet) {
    this.idobjet = idobjet;
  }
  public override string getIduser() {
    return this.iduser;
  }
  public override void setIduser(string iduser) {
    this.iduser = iduser;
  }
  public override string getService() {
    return this.service;
  }
  public override void setService(string service) {
    this.service = service;
  }
  public override string getDirection() {
    return this.direction;
  }
  public override void setDirection(string direction) {
    this.direction = direction;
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
    this.iduser_recevant = iduser_recevant;
  }
  public virtual string getDestinataire() {
    return this.destinataire;
  }
  public virtual void setDestinataire(string destinataire) {
    this.destinataire = destinataire;
  }
  public virtual string getHeure() {
    return this.heure;
  }
  public virtual void setHeure(string heure) {
    this.heure = heure;
  }
    }
}

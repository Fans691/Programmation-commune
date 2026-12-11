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
    public class NotifRecu : ClassEtat
    {
  private Date daty;
  private string objet;
  private string message;
  private string direction_initiale;
  private string service_initiale;
  private string destinataire;
  private string lien;
  private string id;
  private string idnotif;
  private string refuser;
  private string nom;
  private string prenom;
  private string iduser;
  private string idobjet;
  public NotifRecu(Date daty, string objet, string message, string direction_initiale, string service_initiale, string destinataire, string lien, string id, string idnotif, string refuser, string nom, string prenom, string iduser, string idobjet) {
    setDaty(daty);
    setObjet(objet);
    setMessage(message);
    setDirection_initiale(direction_initiale);
    setService_initiale(service_initiale);
    setDestinataire(destinataire);
    setLien(lien);
    setId(id);
    setIdnotif(idnotif);
    setRefuser(refuser);
    setNom(nom);
    setPrenom(prenom);
    setIduser(iduser);
    setIdobjet(idobjet);
  }
  public virtual string getDirection_initiale() {
    return this.direction_initiale;
  }
  public virtual void setDirection_initiale(string direction_initiale) {
    this.direction_initiale = direction_initiale;
  }
  public virtual string getService_initiale() {
    return this.service_initiale;
  }
  public virtual void setService_initiale(string service_initiale) {
    this.service_initiale = service_initiale;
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
  public virtual string getMessage() {
    return this.message;
  }
  public virtual void setMessage(string message) {
    this.message = message;
  }
  public virtual string getDestinataire() {
    return this.destinataire;
  }
  public virtual void setDestinataire(string destinataire) {
    this.destinataire = destinataire;
  }
  public virtual string getLien() {
    return this.lien;
  }
  public virtual void setLien(string lien) {
    this.lien = lien;
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public NotifRecu() {
    setNomTable("NOTIF_COMPLET");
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
  public override string getIduser() {
    return this.iduser;
  }
  public override void setIduser(string iduser) {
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

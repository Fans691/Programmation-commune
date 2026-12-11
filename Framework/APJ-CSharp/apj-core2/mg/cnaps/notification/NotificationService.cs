using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using constante;
using historique;
using utilitaire;
using ConstanteEtat = constante.ConstanteEtat;
using MapUtilisateur = historique.MapUtilisateur;
using MapUtilisateurServiceDirection = historique.MapUtilisateurServiceDirection;
using Utilitaire = utilitaire.Utilitaire;
using BeanChamp = bean.Champ;

namespace mg.cnaps.notification
{
    public class NotificationService
    {
  public static void createNotification(string currentUser, string objet, string message, string userDest, string serviceDest, string directionDest, string idObjet, string lien, int priorite, int classee, Connection c) {
    JDate daty = new JDate();
    Date dateZao = new Date(daty.getTime());
    Time timeZao = new Time(daty.getHours(), daty.getMinutes(), daty.getSeconds());
    NotificationMessage notification = new NotificationMessage();
    notification.setDaty(dateZao);
    notification.setHeure("" + timeZao);
    notification.setIduser(currentUser);
    notification.setObjet(objet);
    notification.setMessage(message);
    notification.setDestinataire(userDest);
    notification.setService(serviceDest);
    notification.setDirection(directionDest);
    notification.setIdobjet(idObjet);
    notification.setLien(lien);
    notification.setPriorite(priorite);
    notification.setClassee(classee);
    notification.setEtat(ConstanteEtat.getEtatCreer());
    notification.construirePK(c);
    notification.insertToTable(c);
  }
  public static string createNotification(string currentUser, string objet, string message, string userDest, string serviceDest, string directionDest, string idObjet, string lien, Connection c) {
    JDate daty = new JDate();
    Date dateZao = new Date(daty.getTime());
    Time timeZao = new Time(daty.getHours(), daty.getMinutes(), daty.getSeconds());
    NotificationMessage notification = new NotificationMessage();
    notification.setDaty(dateZao);
    notification.setHeure("" + timeZao);
    notification.setIduser(currentUser);
    notification.setObjet(objet);
    notification.setMessage(message);
    notification.setDestinataire(userDest);
    notification.setIduser_recevant(userDest);
    notification.setService(serviceDest);
    notification.setDirection(directionDest);
    notification.setIdobjet(idObjet);
    notification.setLien(lien);
    notification.setEtat(ConstanteEtat.getEtatCreer());
    notification.construirePK(c);
    notification.insertToTable(c);
    return notification.getId();
  }
  public static void createNotification(Date daty, string objetDeLaNotification, string message, string destinataire, string idobjet, string lien, MapUtilisateur u, string service, string direction, Connection c) {
    Time timeZao = new Time(daty.getHours(), daty.getMinutes(), daty.getSeconds());
    NotificationMessage notification = new NotificationMessage();
    notification.setDaty(daty);
    notification.setHeure("" + timeZao);
    notification.setObjet(objetDeLaNotification);
    notification.setMessage(message);
    notification.setIdobjet(idobjet);
    notification.setLien(lien);
    notification.setEtat(ConstanteEtat.getEtatCreer());
    notification.setIduser(u.getTuppleID());
    notification.setService(service);
    notification.setDirection(direction);
    notification.setDestinataire(destinataire);
    notification.construirePK(c);
    notification.insertToTable(c);
  }
  public static string createNotification(Date daty, string objetDeLaNotification, string message, string destinataire, string idobjet, string lien, MapUtilisateur u, Connection c) {
    Time timeZao = new Time(daty.getHours(), daty.getMinutes(), daty.getSeconds());
    NotificationMessage notification = new NotificationMessage();
    notification.setDaty(daty);
    notification.setHeure("" + timeZao);
    notification.setObjet(objetDeLaNotification);
    notification.setMessage(message);
    notification.setDestinataire(destinataire);
    notification.setIdobjet(idobjet);
    notification.setLien(lien);
    notification.setEtat(ConstanteEtat.getEtatCreer());
    notification.setIduser(u.getTuppleID());
    notification.construirePK(c);
    notification.insertToTable(c);
    return notification.getId();
  }
  public static string createNotification(Date daty, string objetDeLaNotification, string message, string destinataire, string idobjet, string lien, int priorite, MapUtilisateur u, Connection c) {
    Time timeZao = new Time(daty.getHours(), daty.getMinutes(), daty.getSeconds());
    NotificationMessage notification = new NotificationMessage();
    notification.setDaty(daty);
    notification.setHeure("" + timeZao);
    notification.setObjet(objetDeLaNotification);
    notification.setMessage(message);
    notification.setDestinataire(destinataire);
    notification.setIdobjet(idobjet);
    notification.setLien(lien);
    notification.setPriorite(priorite);
    notification.setEtat(ConstanteEtat.getEtatCreer());
    notification.setIduser(u.getTuppleID());
    notification.construirePK(c);
    notification.insertToTable(c);
    return notification.getId();
  }
  public static string createNotification(Date daty, string objetDeLaNotification, string message, string destinataire, string idobjet, string lien, int priorite, string iduser, string direction, string service, MapUtilisateur u, Connection c) {
    Time timeZao = new Time(daty.getHours(), daty.getMinutes(), daty.getSeconds());
    NotificationMessage notification = new NotificationMessage();
    notification.setDaty(daty);
    notification.setHeure("" + timeZao);
    notification.setObjet(objetDeLaNotification);
    notification.setMessage(message);
    notification.setDestinataire(destinataire);
    notification.setIdobjet(idobjet);
    notification.setLien(lien);
    notification.setPriorite(priorite);
    notification.setEtat(ConstanteEtat.getEtatCreer());
    notification.setIduser(u.getTuppleID());
    notification.setIduser(iduser);
    notification.setDirection(direction);
    notification.setService(service);
    notification.construirePK(c);
    notification.insertToTable(c);
    return notification.getId();
  }
  public static void updateNotif(string idnotif, string serviceDest, string directionDest, string userDest, Connection c) {
    string apresSet = " daty ='" + Utilitaire.dateDuJour() + "'";
    if (serviceDest != null && serviceDest.compareToIgnoreCase("") != 0) {
      apresSet = apresSet + " , service = '" + serviceDest + "'";
    }
    if (directionDest != null && directionDest.compareToIgnoreCase("") != 0) {
      apresSet = apresSet + " , direction = '" + directionDest + "'";
    }
    if (userDest != null && userDest.compareToIgnoreCase("") != 0) {
      apresSet = apresSet + " , destinataire = '" + userDest + "'";
    }
    NotificationMessage notif = new NotificationMessage();
    apresSet = apresSet + " where id = '" + idnotif + "'";
    notif.updateToTable(apresSet, c);
  }
  public static string conditionLectureNotification(MapUtilisateurServiceDirection currentUser) {
    return "";
  }
  public static string createNotificationAccueil(string prestation, string currentUser, string objet, string message, string userDest, string serviceDest, string directionDest, string idObjet, string lien, Connection c) {
    NotificationMessage notification = new NotificationMessage();
    notification.setDaty(Utilitaire.dateDuJourSql());
    notification.setIduser(currentUser);
    notification.setObjet(objet);
    notification.setMessage(message);
    notification.setDestinataire(userDest);
    notification.setService(serviceDest);
    notification.setDirection(directionDest);
    notification.setIdobjet(idObjet);
    notification.setLien(lien);
    notification.setPrestation(prestation);
    notification.setEtat(ConstanteEtat.getEtatCreer());
    notification.construirePK(c);
    notification.insertToTable(c);
    return notification.getId();
  }
    }
}

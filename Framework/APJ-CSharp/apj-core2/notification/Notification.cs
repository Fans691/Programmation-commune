using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using historique;
using user;
using utilitaire;
using ClassEtat = bean.ClassEtat;
using ClassMAPTable = bean.ClassMAPTable;
using MapUtilisateur = historique.MapUtilisateur;
using UserEJB = user.UserEJB;
using UtilDB = utilitaire.UtilDB;
using Utilitaire = utilitaire.Utilitaire;
using BeanChamp = bean.Champ;

namespace notification
{
    public class Notification : ClassEtat
    {
  private string id;
  private string message;
  private string receiverlib;
  private string etatlib;
  public virtual string getEcartdate() {
    return this.ecartdate;
  }
  private int receiver; private Date daty; private string heure; private string ecartdate;
  public virtual void setEcartdate(string ecartdate) {
    this.ecartdate = ecartdate;
  }
  public Notification() {
    setNomTable("notification2");
  }
  public virtual string getEtatlib() {
    return this.etatlib;
  }
  public virtual void setEtatlib(string etatlib) {
    this.etatlib = etatlib;
  }
  public virtual string getReceiverlib() {
    return this.receiverlib;
  }
  public virtual void setReceiverlib(string receiverlib) {
    this.receiverlib = receiverlib;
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
  public virtual string getHeure() {
    return this.heure;
  }
  public virtual void setHeure(string heure) {
    this.heure = heure;
  }
  public virtual int getReceiver() {
    return this.receiver;
  }
  public virtual void setReceiver(int receiver) {
    this.receiver = receiver;
  }
  public virtual Date getDaty() {
    return this.daty;
  }
  public virtual void setDaty(Date daty) {
    this.daty = daty;
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public override void construirePK(Connection c) {
    preparePk("NT", "getseq_notification");
    setId(makePK(c));
  }
  public virtual void vu(UserEJB u, Connection c) {
    bool canClose = false;
    try {
      if (c == null) {
        c = (new UtilDB()).GetConn();
        c.setAutoCommit(false);
        canClose = true;
      }
      u.validerObject((ClassMAPTable)this);
    } catch (Exception e) {
      if (c != null && canClose) c.rollback();
      throw;
    } finally {
      if (c != null && canClose) c.close();
    }
  }
  public virtual void vu(UserEJB u, Connection c, Notification[] notifs) {
    bool canClose = false;
    try {
      if (c == null) {
        c = (new UtilDB()).GetConn();
        canClose = true;
      }
      foreach (Notification notif in notifs) {
        notif.vu(u, c);
      }
    } catch (Exception ex) {
      if (c != null) {
        c.rollback();
      }
      throw ex;
    } finally {
      if (c != null && canClose) c.close();
    }
  }
  public override void creerNotification(string u, Connection c) {
    bool canClose = false;
    try {
      if (c == null) {
        c = (new UtilDB()).GetConn();
        canClose = true;
      }
      setDaty(Utilitaire.dateDuJourSql());
      setHeure(Utilitaire.heureCouranteHMS());
      createObject(u, c);
    } catch (Exception ex) {
      if (c != null) {
        c.rollback();
      }
      throw ex;
    } finally {
      if (c != null && canClose) c.close();
    }
  }
  public virtual void creerNotificationMultiple(string u, MapUtilisateur[] receiver, Connection c) {
    bool canClose = false;
    try {
      if (c == null) {
        c = (new UtilDB()).GetConn();
        canClose = true;
      }
      foreach (MapUtilisateur r in receiver) {
        Notification n = new Notification();
        n.setReceiver(r.getRefuser());
        n.setMessage(getMessage());
        n.creerNotification(u, c);
      }
    } catch (Exception e) {
      e.printStackTrace();
      if (c != null) {
        c.rollback();
      }
      throw;
    } finally {
      if (c != null && canClose) c.close();
    }
  }
  public static void notifSys(string message) {
    SystemTray tray = SystemTray.getSystemTray();
    Image image = Toolkit.getDefaultToolkit().createImage("icon.png");
    TrayIcon trayIcon = new TrayIcon(image, "Tray Demo");
    trayIcon.setImageAutoSize(true);
    trayIcon.setToolTip("System tray icon demo");
    tray.add(trayIcon);
    trayIcon.displayMessage(" ", message, TrayIcon.MessageType.INFO);
  }
  public virtual string toString() {
    return "Notification [ message=" + this.message + ", receiver=" + this.receiver + "]";
  }
  /// <summary>Java equals/hashCode/toString : utilises aussi par les collections et la concatenation .NET.</summary>
  public override string ToString() { return toString(); }

    }
}

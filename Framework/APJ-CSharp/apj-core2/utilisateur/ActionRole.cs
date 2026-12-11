using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using historique;
using utilitaire;
using ClassMAPTable = bean.ClassMAPTable;
using MapUtilisateur = historique.MapUtilisateur;
using ConstanteUser = utilitaire.ConstanteUser;
using BeanChamp = bean.Champ;

namespace utilisateur
{
    public class ActionRole : ClassMAPTable
    {
  private string id;
  private string nomTableObjet;
  private string action;
  private int roleminimum;
  private string direction;
  string utilisateur;
  string groupeTable;
  public override string getGroupeTable() {
    return this.groupeTable;
  }
  public virtual void setGroupeTable(string groupeTable) {
    this.groupeTable = groupeTable;
  }
  public virtual string getUtilisateur() {
    return this.utilisateur;
  }
  public virtual void setUtilisateur(string utilisateur) {
    this.utilisateur = utilisateur;
  }
  public ActionRole() {
    setNomTable("ACTIONROLE");
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public override void construirePK(Connection c) {
    preparePk("ACT", "getSeqactionrole");
    setId(makePK(c));
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public virtual string getAction() {
    return this.action;
  }
  public virtual void setAction(string action) {
    this.action = action;
  }
  public virtual int getRoleminimum() {
    return this.roleminimum;
  }
  public virtual void setRoleminimum(int roleminimum) {
    this.roleminimum = roleminimum;
  }
  public virtual string getDirection() {
    return this.direction;
  }
  public virtual void setDirection(string direction) {
    this.direction = direction;
  }
  public virtual bool estAutorise(MapUtilisateur user, string action, ClassMAPTable objet) {
    bool directionAutorisee = false;
    if (getDirection() == null || getDirection().compareToIgnoreCase("") == 0 || "%".equalsIgnoreCase(getDirection())) {
      directionAutorisee = true;
    } else if (getDirection() != null && !getDirection().trim().isEmpty()) {
      string[] dir = getDirection().split(";");
      foreach (string d in dir) {
        if (user.getAdruser().equalsIgnoreCase(d.trim())) {
          directionAutorisee = true;
          break;
        }
      }
    }
    if (getGroupeTable() != null && !objet.estDansleGroupeTable(getGroupeTable())) return false;
    if (getNomTableObjet() != null && getNomTableObjet().compareToIgnoreCase(objet.getNomTable()) != 0) return false;
    if (getRoleminimum() > user.getRang()) return false;
    if (getAction() != null && getAction().compareToIgnoreCase("") != 0 && getAction().compareToIgnoreCase(action) != 0) return false;
    return directionAutorisee;
  }
  public static bool estAutorise(ActionRole[] listeRole, MapUtilisateur user, string action, ClassMAPTable objet) {
    if ("HISTORIQUE".equalsIgnoreCase(objet.getNomTable()) || user.getRang() >= ConstanteUser.getRangDG()) {
      return true;
    }
    if (listeRole == null || listeRole.Length == 0) return true;
    foreach (ActionRole rol in listeRole) {
      if (rol.estAutorise(user, action, objet) == true) return true;
    }
    return false;
  }
  public static bool estAutorise(string action, ClassMAPTable objet) {
    return true;
  }
  public virtual string getNomTableObjet() {
    return this.nomTableObjet;
  }
  public virtual void setNomTableObjet(string nomTableObjet) {
    this.nomTableObjet = nomTableObjet;
  }
    }
}

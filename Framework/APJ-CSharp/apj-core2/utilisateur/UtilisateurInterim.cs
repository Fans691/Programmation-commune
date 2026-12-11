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

namespace utilisateur
{
    public class UtilisateurInterim : ClassEtat
    {
  private string id;
  private string iduser_interim;
  private string iduser_a_remplacer;
  private Date daty;
  private Date date_debut;
  private Date date_fin;
  public override void construirePK(Connection c) {
    preparePk("UI", "getSeqUtilisateurInterim");
    setId(makePK(c));
  }
  public UtilisateurInterim() {
    setNomTable("UTILISATEUR_INTERIM");
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getIduser_interim() {
    return this.iduser_interim;
  }
  public virtual void setIduser_interim(string iduser_interim) {
    try {
      if (getMode().compareTo("modif") != 0) {
        this.iduser_interim = iduser_interim;
        return;
      }
      if (iduser_interim == null || iduser_interim.compareToIgnoreCase("") == 0) {
        throw new Exception("Le Champs interim est obligatoire");
      }
      if (getMode().compareTo("modif") == 0 && iduser_interim != null && iduser_interim.contains("/")) {
        string[] g = Utilitaire.split(iduser_interim, "/");
        string t = g[0];
        this.iduser_interim = g[0];
        return;
      }
      this.iduser_interim = iduser_interim;
    } catch (Exception e) {
      throw;
    }
  }
  public virtual string getIduser_a_remplacer() {
    return this.iduser_a_remplacer;
  }
  public virtual void setIduser_a_remplacer(string iduser_a_remplacer) {
    try {
      if (getMode().compareTo("modif") != 0) {
        this.iduser_a_remplacer = iduser_a_remplacer;
        return;
      }
      if (iduser_a_remplacer == null || iduser_a_remplacer.compareToIgnoreCase("") == 0) {
        throw new Exception("Le Champ a remplacer est obligatoire");
      }
      if (getMode().compareTo("modif") == 0 && iduser_a_remplacer != null && iduser_a_remplacer.contains("/")) {
        string[] g = Utilitaire.split(iduser_a_remplacer, "/");
        string t = g[0];
        this.iduser_a_remplacer = g[0];
        return;
      }
      this.iduser_a_remplacer = iduser_a_remplacer;
    } catch (Exception e) {
      throw;
    }
  }
  public virtual Date getDaty() {
    return this.daty;
  }
  public virtual void setDaty(Date daty) {
    try {
      if (getMode().compareTo("modif") != 0) {
        this.daty = daty;
        return;
      }
      if (daty == null) {
        throw new Exception("Le Champs date est obligatoire");
      }
      this.daty = daty;
    } catch (Exception e) {
      throw;
    }
  }
  public virtual Date getDate_debut() {
    return this.date_debut;
  }
  public virtual void setDate_debut(Date date_debut) {
    try {
      if (getMode().compareTo("modif") != 0) {
        this.date_debut = date_debut;
        return;
      }
      if (date_debut == null) {
        throw new Exception("Le Champs date debut est obligatoire");
      }
      this.date_debut = date_debut;
    } catch (Exception e) {
      throw;
    }
  }
  public virtual Date getDate_fin() {
    return this.date_fin;
  }
  public virtual void setDate_fin(Date date_fin) {
    this.date_fin = date_fin;
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
    }
}

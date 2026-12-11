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

namespace mg.cnaps.configuration
{
    public class Configuration : ClassMAPTable
    {
  string id;
  string valmin;
  string valmax;
  string desce;
  string remarque;
  Date daty;
  string typeconfig;
  string compte_credit;
  public virtual string getCompte_credit() {
    return this.compte_credit;
  }
  public virtual void setCompte_credit(string compte_credit) {
    this.compte_credit = compte_credit;
  }
  public Configuration() {
    setNomTable("configuration");
  }
  public Configuration(string valmin, string valmax, string desce, string remarque, Date daty, string typeconfig) {
    setNomTable("configuration");
    setValmin(valmin);
    setValmax(valmax);
    setDesce(desce);
    setRemarque(remarque);
    setDaty(daty);
    setTypeconfig(typeconfig);
  }
  public override void construirePK(Connection c) {
    preparePk("CONF", "getSeqConfiguration");
    setId(makePK(c));
  }
  public override string getTuppleID() {
    return getId();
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
  public virtual string getValmin() {
    return Utilitaire.champNull(this.valmin);
  }
  public virtual void setValmin(string valmin) {
    try {
      if (getMode().compareTo("modif") != 0) {
        this.valmin = valmin;
        return;
      }
      if (valmin == null || valmin.compareToIgnoreCase("") == 0) {
        throw new Exception("Valeur minimale vide");
      }
      this.valmin = valmin;
    } catch (Exception e) {
      throw;
    }
  }
  public virtual string getValmax() {
    return Utilitaire.champNull(this.valmax);
  }
  public virtual void setValmax(string valmax) {
    try {
      if (getMode().compareTo("modif") != 0) {
        this.valmax = valmax;
        return;
      }
      if (valmax == null || valmax.compareToIgnoreCase("") == 0) {
        throw new Exception("Valeur maximale vide");
      }
      this.valmax = valmax;
    } catch (Exception e) {
      throw;
    }
  }
  public virtual string getDesce() {
    return Utilitaire.champNull(this.desce);
  }
  public virtual void setDesce(string desce) {
    try {
      if (getMode().compareTo("modif") != 0) {
        this.desce = desce;
        return;
      }
      if (desce == null || desce.compareToIgnoreCase("") == 0) {
        throw new Exception("Description vide");
      }
      this.desce = desce;
    } catch (Exception e) {
      throw;
    }
  }
  public virtual string getRemarque() {
    return Utilitaire.champNull(this.remarque);
  }
  public virtual void setRemarque(string remarque) {
    this.remarque = remarque;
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
        throw new Exception("Date vide");
      }
      this.daty = daty;
    } catch (Exception e) {
      throw;
    }
  }
  public virtual string getTypeconfig() {
    return Utilitaire.champNull(this.typeconfig);
  }
  public virtual void setTypeconfig(string typeconfig) {
    this.typeconfig = typeconfig;
  }
    }
}

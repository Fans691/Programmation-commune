using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using ClassMAPTable = bean.ClassMAPTable;
using BeanChamp = bean.Champ;

namespace evenement
{
    public class Evenement : ClassMAPTable
    {
  private string id;
  private string titre;
  private Date daty;
  private string heure;
  private double startHour;
  private string id_Theme;
  private string description;
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getTitre() {
    return this.titre;
  }
  public virtual void setTitre(string titre) {
    this.titre = titre;
  }
  public virtual Date getDaty() {
    return this.daty;
  }
  public virtual void setDaty(Date daty) {
    this.daty = daty;
  }
  public virtual string getHeure() {
    return this.heure;
  }
  public virtual void setHeure(string heure) {
    this.heure = heure;
  }
  public virtual double getStartHour() {
    return this.startHour;
  }
  public virtual void setStartHour(double start_Hour) {
    this.startHour = this.startHour;
  }
  public virtual string getId_Theme() {
    return this.id_Theme;
  }
  public virtual void setId_Theme(string id_Theme) {
    this.id_Theme = id_Theme;
  }
  public virtual string getDescription() {
    return this.description;
  }
  public virtual void setDescription(string description) {
    this.description = description;
  }
  public Evenement() {
    setNomTable("EVENEMENT_CALENDRIER");
  }
  public override void construirePK(Connection c) {
    preparePk("EVT", "getseqEVENEMENT_CALENDRIER");
    setId(makePK(c));
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
    }
}

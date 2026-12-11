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

namespace reporting.mapping
{
    public class CRConfig : ClassMAPTable
    {
  private string id;
  private string heureEnvoi;
  private string jourEnvoi;
  private int dateEnvoi;
  private int finMois;
  private int journaliere;
  private int hebdomadaire;
  private int mensuel;
  public CRConfig() {
    setNomTable("CRCONFIG");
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
  public virtual string getHeureEnvoi() {
    return this.heureEnvoi;
  }
  public virtual void setHeureEnvoi(string heureEnvoi) {
    this.heureEnvoi = heureEnvoi;
  }
  public virtual string getJourEnvoi() {
    return this.jourEnvoi;
  }
  public virtual void setJourEnvoi(string jourEnvoi) {
    this.jourEnvoi = jourEnvoi;
  }
  public virtual int getDateEnvoi() {
    return this.dateEnvoi;
  }
  public virtual void setDateEnvoi(int dateEnvoi) {
    this.dateEnvoi = dateEnvoi;
  }
  public virtual int getJournaliere() {
    return this.journaliere;
  }
  public virtual void setJournaliere(int journaliere) {
    this.journaliere = journaliere;
  }
  public virtual int getHebdomadaire() {
    return this.hebdomadaire;
  }
  public virtual void setHebdomadaire(int hebdomadaire) {
    this.hebdomadaire = hebdomadaire;
  }
  public virtual int getMensuel() {
    return this.mensuel;
  }
  public virtual void setMensuel(int mensuel) {
    this.mensuel = mensuel;
  }
  public virtual int getFinMois() {
    return this.finMois;
  }
  public virtual void setFinMois(int finMois) {
    this.finMois = finMois;
  }
    }
}

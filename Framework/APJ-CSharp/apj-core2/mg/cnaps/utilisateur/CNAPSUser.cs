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

namespace mg.cnaps.utilisateur
{
    public class CNAPSUser : ClassMAPTable
    {
  private string id;
  private string code_dr;
  private string user_init;
  private string agent_mo;
  private string agent_disponible;
  private string username;
  private string code_service;
  private string id_utilisateur;
  public CNAPSUser(string code_dr, string user_init, string agent_mo, string agent_disponible, string username, string code_service, string id_utilisateur) {
    this.code_dr = code_dr;
    this.user_init = user_init;
    this.agent_mo = agent_mo;
    this.agent_disponible = agent_disponible;
    this.username = username;
    this.code_service = code_service;
    this.id_utilisateur = id_utilisateur;
    setNomTable("cnaps_user");
  }
  public CNAPSUser(string id1, string code_dr, string user_init, string agent_mo, string agent_disponible, string username, string code_service, string id_utilisateur) {
    setNomTable("cnaps_user");
    setId(id1);
    this.code_dr = code_dr;
    this.user_init = user_init;
    this.agent_mo = agent_mo;
    this.agent_disponible = agent_disponible;
    this.username = username;
    this.code_service = code_service;
    this.id_utilisateur = id_utilisateur;
  }
  public CNAPSUser() {
    setNomTable("cnaps_user");
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public override void construirePK(Connection c) {
    preparePk("CNP", "getSeqcnapsuser");
    setId(makePK(c));
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getCode_dr() {
    return Utilitaire.champNull(this.code_dr);
  }
  public virtual void setCode_dr(string code_dr) {
    this.code_dr = code_dr;
  }
  public virtual string getUser_init() {
    return Utilitaire.champNull(this.user_init);
  }
  public virtual void setUser_init(string user_init) {
    this.user_init = user_init;
  }
  public virtual string getAgent_mo() {
    return Utilitaire.champNull(this.agent_mo);
  }
  public virtual void setAgent_mo(string agent_mo) {
    this.agent_mo = agent_mo;
  }
  public virtual string getAgent_disponible() {
    return Utilitaire.champNull(this.agent_disponible);
  }
  public virtual void setAgent_disponible(string agent_disponible) {
    this.agent_disponible = agent_disponible;
  }
  public virtual string getUsername() {
    return Utilitaire.champNull(this.username);
  }
  public virtual void setUsername(string username) {
    this.username = username;
  }
  public virtual string getCode_service() {
    return Utilitaire.champNull(this.code_service);
  }
  public virtual void setCode_service(string code_service) {
    this.code_service = code_service;
  }
  public virtual string getId_utilisateur() {
    return Utilitaire.champNull(this.id_utilisateur);
  }
  public virtual void setId_utilisateur(string id_utilisateur) {
    this.id_utilisateur = id_utilisateur;
  }
    }
}

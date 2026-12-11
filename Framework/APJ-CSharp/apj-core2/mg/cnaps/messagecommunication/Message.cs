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

namespace mg.cnaps.messagecommunication
{
    public class Message : ClassMAPTable
    {
  private string id;
  private string idconversation;
  private string sender;
  private string receiver;
  private string msg;
  private Timestamp dateheure;
  private string statut;
  public Message() {
    setNomTable("message");
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public override void construirePK(Connection c) {
    preparePk("MSG", "getSeqmessage");
    setId(makePK(c));
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getSender() {
    return Utilitaire.champNull(this.sender);
  }
  public virtual void setSender(string sender) {
    this.sender = sender;
  }
  public virtual string getMsg() {
    return Utilitaire.champNull(this.msg);
  }
  public virtual void setMsg(string msg) {
    this.msg = msg;
  }
  public virtual string getStatut() {
    return Utilitaire.champNull(this.statut);
  }
  public virtual void setStatut(string statut) {
    this.statut = statut;
  }
  public virtual Timestamp getDateheure() {
    return this.dateheure;
  }
  public virtual void setDateheure(Timestamp dateheure) {
    this.dateheure = dateheure;
  }
  public virtual string getIdconversation() {
    return Utilitaire.champNull(this.idconversation);
  }
  public virtual void setIdconversation(string idconversation) {
    this.idconversation = idconversation;
  }
  public virtual string getReceiver() {
    return Utilitaire.champNull(this.receiver);
  }
  public virtual void setReceiver(string receiver) {
    this.receiver = receiver;
  }
    }
}

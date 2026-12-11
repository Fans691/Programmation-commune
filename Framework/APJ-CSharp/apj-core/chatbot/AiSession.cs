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

namespace chatbot
{
    public class AiSession : ClassMAPTable
    {
  string id;
  string userId;
  string status;
  Date dateStartedAt;
  string timeStartedAt;
  string lastSeenAt;
  int ttlMinutes;
  string metadataJson;
  public AiSession() {
    setNomTable("ai_session");
  }
  public AiSession(string userId, int ttlMinutes) {
    setNomTable("ai_session");
    setUserId(userId);
    setStatus("ACTIVE");
    setDateStartedAt(Utilitaire.dateDuJourSql());
    setTimeStartedAt(Utilitaire.heureCourante());
    setTtlMinutes(ttlMinutes);
  }
  public virtual int updateLastSeenAt(string userId, string lastSeenAt) {
    setLastSeenAt(lastSeenAt);
    return updateToTableWithHisto(userId);
  }
  public override string getTuppleID() {
    return this.id;
  } public override string getAttributIDName() {
    return "id";
  }
  public override void construirePK(Connection c) {
    preparePk("AIS", "get_seq_ai_session");
    setId(makePK(c));
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getUserId() {
    return this.userId;
  }
  public virtual void setUserId(string userId) {
    this.userId = userId;
  }
  public virtual string getStatus() {
    return this.status;
  }
  public virtual void setStatus(string status) {
    this.status = status;
  }
  public virtual Date getDateStartedAt() {
    return this.dateStartedAt;
  }
  public virtual void setDateStartedAt(Date dateStartedAt) {
    this.dateStartedAt = dateStartedAt;
  }
  public virtual string getTimeStartedAt() {
    return this.timeStartedAt;
  }
  public virtual void setTimeStartedAt(string timeStartedAt) {
    this.timeStartedAt = timeStartedAt;
  }
  public virtual string getLastSeenAt() {
    return this.lastSeenAt;
  }
  public virtual void setLastSeenAt(string lastSeenAt) {
    this.lastSeenAt = lastSeenAt;
  }
  public virtual int getTtlMinutes() {
    return this.ttlMinutes;
  }
  public virtual void setTtlMinutes(int ttlMinutes) {
    this.ttlMinutes = ttlMinutes;
  }
  public virtual string getMetadataJson() {
    return this.metadataJson;
  }
  public virtual void setMetadataJson(string metadataJson) {
    this.metadataJson = metadataJson;
  }
    }
}

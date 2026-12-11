using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using utilitaire;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using Utilitaire = utilitaire.Utilitaire;
using BeanChamp = bean.Champ;

namespace chatbot
{
    [AiTabDesc("These are the summaries for all conversations you've had, summaries you can learn from.")]
    public class ChatSummary : ClassMAPTable, ClassIA
    {
  private string id;
  private string sessionId;
  private string userId;
  private string summaryText;
  private string keywords;
  private Date dateCreatedAt;
  private string timeCreatedAt;
  public virtual string getNomTableIA() {
    return "chat_summary";
  }
  public virtual ClassIA getClassSaisie() {
    return this;
  }
  public virtual ClassIA getClassListe() {
    return this;
  }
  public virtual ClassIA getClassAnalyse() {
    return this;
  }
  public virtual string getUrlSaisie() {
    return "";
  }
  public virtual string getUrlListe() {
    return "";
  }
  public virtual string getUrlAnalyse() {
    return "";
  }
  public ChatSummary() {
    setNomTable("chat_summary");
  }
  public ChatSummary(string sessionId, string userId, string summary, string keywords) {
    setNomTable("chat_summary");
    setSessionId(sessionId);
    setUserId(userId);
    setSummaryText(summary);
    setKeywords(keywords);
    setDateCreatedAt(Utilitaire.dateDuJourSql());
    setTimeCreatedAt(Utilitaire.heureCourante());
  }
  public static string summary() {
    ChatSummary chatSummary = new ChatSummary();
    ChatSummary[] chatSummaries = (ChatSummary[])CGenUtil.rechercher(chatSummary, null, null, "");
    StringBuilder allText = new StringBuilder();
    foreach (ChatSummary chatSummary1 in chatSummaries) {
      allText.append(chatSummary1.getSummaryText()).append("\n");
    }
    return UtilChatbot.escapeQuotes(allText.toString());
  }
  public override string getTuppleID() {
    return this.id;
  } public override string getAttributIDName() {
    return "id";
  }
  public override void construirePK(Connection c) {
    preparePk("CHS", "get_seq_chat_summary");
    setId(makePK(c));
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getSessionId() {
    return this.sessionId;
  }
  public virtual void setSessionId(string sessionId) {
    this.sessionId = sessionId;
  }
  public virtual string getUserId() {
    return this.userId;
  }
  public virtual void setUserId(string userId) {
    this.userId = userId;
  }
  public virtual string getSummaryText() {
    return this.summaryText;
  }
  public virtual void setSummaryText(string summaryText) {
    this.summaryText = summaryText;
  }
  public virtual string getKeywords() {
    return this.keywords;
  }
  public virtual void setKeywords(string keywords) {
    this.keywords = keywords;
  }
  public virtual Date getDateCreatedAt() {
    return this.dateCreatedAt;
  }
  public virtual void setDateCreatedAt(Date dateCreatedAt) {
    this.dateCreatedAt = dateCreatedAt;
  }
  public virtual string getTimeCreatedAt() {
    return this.timeCreatedAt;
  }
  public virtual void setTimeCreatedAt(string timeCreatedAt) {
    this.timeCreatedAt = timeCreatedAt;
  }
    }
}

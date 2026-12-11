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
    [AiTabDesc("This table is your entire chat history with all users across multiple sessions.")]
    public class AiTurn : ClassMAPTable, ClassIA
    {
  string id;
  [AiColDesc("The session that was used during this prompt")]
  string sessionId;
  [AiColDesc("The role that sent the content, can either be bot aka you or user")]
  string role;
  string content;
  int tokensPrompt;
  int tokensCompletion;
  [AiColDesc("The agent that executed the prompt")]
  string agent;
  int latencyMs;
  Date dateCreatedAt;
  string timeCreatedAt;
  public virtual string getNomTableIA() {
    return "ai_turn";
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
  public AiTurn() {
    setNomTable("ai_turn");
  }
  public AiTurn(string sessionId, string role, string content, int tokensPrompt, int tokensCompletion, string agent, int latencyMs) {
    setNomTable("ai_turn");
    setSessionId(sessionId);
    setRole(role);
    setContent(content);
    setTokensPrompt(tokensPrompt);
    setTokensCompletion(tokensCompletion);
    setAgent(agent);
    setLatencyMs(latencyMs);
    setDateCreatedAt(Utilitaire.dateDuJourSql());
    setTimeCreatedAt(Utilitaire.heureCourante());
  }
  public static string context(string sessionId, int len) {
    AiTurn turn = new AiTurn();
    turn.setSessionId(sessionId);
    AiTurn[] turns = (AiTurn[])CGenUtil.rechercher(turn, null, null, " order by dateCreatedAt,timeCreatedAt desc");
    StringBuilder allText = new StringBuilder();
    allText.append("Here is the context:").append("\n");
    if (turns.Length > 0) {
      for (int i = 0; i < len; i++) {
        AiTurn turn1 = turns[i];
        allText.append(turn1.toString()).append("\n");
      }
    }
    return allText.toString();
  }
  public static string history(string sessionId) {
    AiTurn turn = new AiTurn();
    turn.setSessionId(sessionId);
    AiTurn[] turns = (AiTurn[])CGenUtil.rechercher(turn, null, null, " order by dateCreatedAt,timeCreatedAt");
    StringBuilder allText = new StringBuilder();
    foreach (AiTurn turn1 in turns) {
      allText.append(turn1.history()).append("\n");
    }
    return allText.toString();
  }
  public virtual string toString() {
    return "Content=" + UtilChatbot.escapeQuotes(this.content) + " sent by " + this.role + ", using agent=" + this.agent + ", latency=" + this.latencyMs + "ms, tokensIn=" + this.tokensPrompt + ", tokensOut=" + this.tokensCompletion;
  }
  public virtual string history() {
    return "Content=" + UtilChatbot.escapeQuotes(this.content) + " sent by " + this.role + ", using agent=" + this.agent;
  }
  public override void construirePK(Connection c) {
    preparePk("AIT", "get_seq_ai_turn");
    setId(makePK(c));
  }
  public override string getTuppleID() {
    return this.id;
  } public override string getAttributIDName() {
    return "id";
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
  public virtual string getRole() {
    return this.role;
  }
  public virtual void setRole(string role) {
    this.role = role;
  }
  public virtual string getContent() {
    return this.content;
  }
  public virtual void setContent(string content) {
    if (content != null && content.length() > 4000) {
      try {
        JSONObject json = new JSONObject(content);
        string iaResp = json.getString("iaResp");
        JSONObject reduced = new JSONObject();
        reduced.put("iaResp", iaResp);
        this.content = reduced.toString();
      } catch (Exception e) {
        this.content = content.substring(0, 3999);
      }
    } else {
      this.content = content;
    }
  }
  public virtual int getTokensPrompt() {
    return this.tokensPrompt;
  }
  public virtual void setTokensPrompt(int tokensPrompt) {
    this.tokensPrompt = tokensPrompt;
  }
  public virtual int getTokensCompletion() {
    return this.tokensCompletion;
  }
  public virtual void setTokensCompletion(int tokensCompletion) {
    this.tokensCompletion = tokensCompletion;
  }
  public virtual string getAgent() {
    return this.agent;
  }
  public virtual void setAgent(string agent) {
    this.agent = agent;
  }
  public virtual int getLatencyMs() {
    return this.latencyMs;
  }
  public virtual void setLatencyMs(int latencyMs) {
    this.latencyMs = latencyMs;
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
  /// <summary>Java equals/hashCode/toString : utilises aussi par les collections et la concatenation .NET.</summary>
  public override string ToString() { return toString(); }

    }
}

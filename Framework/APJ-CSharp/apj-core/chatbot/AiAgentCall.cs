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
using Constante = bean.Constante;
using Utilitaire = utilitaire.Utilitaire;
using BeanChamp = bean.Champ;

namespace chatbot
{
    [AiTabDesc("If the user wants to know about user metrics like token usage and cost and latency or even agent usage, this is the right table.")]
    public class AiAgentCall : ClassMAPTable, ClassIA
    {
  private string id;
  private string userId;
  private string sessionId;
  [AiColDesc("The agent that executed the prompt")]
  private string agent;
  [AiColDesc("The approximate number of tokens for the prompt sent")]
  private int tokensIn;
  [AiColDesc("The approximate number of tokens for your response")]
  private int tokensOut;
  [AiColDesc("The total cost of the call")]
  private double costMga;
  private string success;
  [AiColDesc("The latency in Ms for the response")]
  private int latencyMs;
  private Date createdAt;
  public virtual string getNomTableIA() {
    return "ai_agent_call";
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
  public AiAgentCall() {
    setNomTable("ai_agent_call");
  }
  public AiAgentCall(string userId, string sessionId, string agent, int tokensIn, int tokensOut, int latencyMs) {
    setNomTable("ai_agent_call");
    setUserId(userId);
    setSessionId(sessionId);
    setAgent(agent);
    setTokensIn(tokensIn);
    setTokensOut(tokensOut);
    setLatencyMs(latencyMs);
    setCreatedAt(Utilitaire.dateDuJourSql());
  }
  public static double calculateCostUSD(int tokensIn, int tokensOut) {
    double costIn = tokensIn * Constante.GeminicostIn;
    double costOut = tokensOut * Constante.GeminicostOut;
    return costIn + costOut;
  }
  public virtual void calculateCostMGA(double usdToMgaRate) {
    double c = calculateCostUSD(getTokensIn(), getTokensOut()) * usdToMgaRate;
    setCostMga(c);
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public override void construirePK(Connection c) {
    preparePk("AIC", "get_seq_ai_agent_call");
    setId(makePK(c));
  }
  public virtual string getId() { return this.id; } public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getUserId() { return this.userId; } public virtual void setUserId(string userId) {
    this.userId = userId;
  }
  public virtual string getSessionId() { return this.sessionId; } public virtual void setSessionId(string sessionId) {
    this.sessionId = sessionId;
  }
  public virtual string getAgent() { return this.agent; } public virtual void setAgent(string agent) {
    this.agent = agent;
  }
  public virtual int getTokensIn() { return this.tokensIn; } public virtual void setTokensIn(int tokensIn) {
    this.tokensIn = tokensIn;
  }
  public virtual int getTokensOut() { return this.tokensOut; } public virtual void setTokensOut(int tokensOut) {
    this.tokensOut = tokensOut;
  }
  public virtual double getCostMga() { return this.costMga; } public virtual void setCostMga(double costMga) {
    this.costMga = costMga;
  }
  public virtual string getSuccess() { return this.success; } public virtual void setSuccess(string success) {
    this.success = success;
  }
  public virtual int getLatencyMs() { return this.latencyMs; } public virtual void setLatencyMs(int latencyMs) {
    this.latencyMs = latencyMs;
  }
  public virtual Date getCreatedAt() { return this.createdAt; } public virtual void setCreatedAt(Date createdAt) {
    this.createdAt = createdAt;
  }
    }
}

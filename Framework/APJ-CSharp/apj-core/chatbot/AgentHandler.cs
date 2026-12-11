using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using Champ = bean.Champ;
using ListeColonneTable = bean.ListeColonneTable;
using BeanChamp = bean.Champ;

namespace chatbot
{
    public class AgentHandler
    {
  public static string dateToday = "Aujourd'hui on est le " + LocalDateTime.now();
  public static string dispatchAgent(string query, string type, string bdd, Type[] tables, Connection c, string context, string summary) {
    switch (type) {
      case "liste":
        return dateToday + ",context: " + context + "\n" + generateQueryDB(query, bdd, tables, c) + "\n what you've learnt in the past:" + summary;
      case "analyse":
        return dateToday + ",context: " + context + "\n" + generateQueryDB(query, bdd, tables, c) + "\n what you've learnt in the past:" + summary;
      case "saisie":
        return dateToday + ",context: " + context + "\n" + generateQuerySaisie(query, tables, c) + "\n what you've learnt in the past:" + summary;
      case "lister":
        return dateToday + ",context: " + context + "\n" + generateQueryLister(query, bdd, tables, c) + "\n what you've learnt in the past:" + summary;
      case "prevision":
        return dateToday + ",context: " + context + "\n" + generateQueryPrevi(query) + "\n what you've learnt in the past:" + summary;
      case "dev":
        return dateToday + ",context: " + context + "\n" + generateQueryDeveloppeur(query, tables, c) + "\n what you've learnt in the past:" + summary;
      case "compta":
        return dateToday + ",context: " + context + "\n" + generateQueryCompta(query, bdd) + "\n what you've learnt in the past:" + summary;
      case "decisionnel":
        return dateToday + ",context: " + context + "\n" + generateQueryDecisionnel(query, bdd) + "\n what you've learnt in the past:" + summary;
      case "analytics":
        return dateToday + ",context: " + context + "\n" + generateQueryAnalytics(query, tables, c) + "\n what you've learnt in the past:" + summary;
    }
    return null;
  }
  public static string dispatchAgentResponse(string type, string data, string prompt, string query, string context, string summary) {
    switch (type) {
      case "compta":
        return dateToday + ",context: " + context + "\n" + generateComptaResponse(data, prompt, query) + "\n what you've learnt in the past:" + summary;
      case "decisionnel":
        return dateToday + ",context: " + context + "\n" + generateDecisionnelResponse(data, prompt, query) + "\n what you've learnt in the past:" + summary;
      case "analyse":
        return "Context: " + context + "\n" + generateAnalytics(data, prompt, query) + "\n what you've learnt in the past:" + summary;
      case "liste":
        return "Context: " + context + "\n" + generateAnalytics(data, prompt, query) + "\n what you've learnt in the past:" + summary;
    }
    return dateToday + ",context: " + context + "\n" + generateDefaultResponse(data, prompt, query) + "\n what you've learnt in the past:" + summary;
  }
  public static string generateDefaultResponse(string data, string prompt, string query) {
    Dictionary<string, string> @params = new Dictionary<string, string>();
    @params.put("prompt", prompt);
    @params.put("data", data);
    @params.put("query", query);
    return PromptLoader.format("default_response", @params);
  }
  public static string generateComptaResponse(string data, string prompt, string query) {
    Dictionary<string, string> @params = new Dictionary<string, string>();
    @params.put("prompt", prompt);
    @params.put("data", data);
    @params.put("query", query);
    return PromptLoader.format("compta_response", @params);
  }
  public static string generateDecisionnelResponse(string data, string prompt, string query) {
    Dictionary<string, string> @params = new Dictionary<string, string>();
    @params.put("prompt", prompt);
    @params.put("data", data);
    @params.put("query", query);
    return PromptLoader.format("decisionnel_response", @params);
  }
  public static string generateAnalytics(string data, string prompt, string query) {
    Dictionary<string, string> @params = new Dictionary<string, string>();
    @params.put("prompt", prompt);
    @params.put("data", data);
    @params.put("query", query);
    return PromptLoader.format("analytics", @params);
  }
  public static string generateQueryType(string prompt, string appContext, string definitions) {
    Dictionary<string, string> @params = new Dictionary<string, string>();
    @params.put("prompt", prompt);
    @params.put("appContext", appContext);
    @params.put("definitions", definitions);
    return PromptLoader.format("query_type", @params);
  }
  public static string generateQueryLog(string prompt) {
    Dictionary<string, string> @params = new Dictionary<string, string>();
    @params.put("prompt", prompt);
    return PromptLoader.format("query_log", @params);
  }
  public static string summarize(string history) {
    Dictionary<string, string> @params = new Dictionary<string, string>();
    @params.put("history", history);
    return PromptLoader.format("summary", @params);
  }
  public static string generateQueryPrevi(string prompt) {
    Dictionary<string, string> @params = new Dictionary<string, string>();
    @params.put("prompt", prompt);
    return PromptLoader.format("query_previ", @params);
  }
  public static string generateQueryDeveloppeur(string query, Type[] tables, Connection c) {
    return generateJavaCode(query) + " " + generateJSPPage(query);
  }
  public static string generateQueryCompta(string prompt, string bdd) {
    Dictionary<string, string> @params = new Dictionary<string, string>();
    @params.put("prompt", prompt);
    @params.put("bdd", bdd);
    return PromptLoader.format("query_compta", @params);
  }
  public static string generateQueryDecisionnel(string prompt, string bdd) {
    Dictionary<string, string> @params = new Dictionary<string, string>();
    @params.put("prompt", prompt);
    @params.put("bdd", bdd);
    return PromptLoader.format("query_decisionnel", @params);
  }
  public static string generateQueryAnalytics(string query, Type[] tables, Connection c) {
    return "";
  }
  public static string generateJavaCode(string prompt) {
    Dictionary<string, string> @params = new Dictionary<string, string>();
    @params.put("besoin", prompt);
    return PromptLoader.format("java_code", @params);
  }
  public static string generateJSPPage(string besoin) {
    Dictionary<string, string> @params = new Dictionary<string, string>();
    @params.put("besoin", besoin);
    return PromptLoader.format("jsp_page", @params);
  }
  public static string generateQueryDB(string prompt, string bdd, Type[] tables, Connection c) {
    string tableString = getTables(bdd, tables, c);
    Dictionary<string, string> @params = new Dictionary<string, string>();
    @params.put("prompt", prompt);
    @params.put("bdd", bdd);
    @params.put("tables", tableString);
    return PromptLoader.format("query_db", @params);
  }
  public static string generateQuerySaisie(string prompt, Type[] tables, Connection c) {
    string tableString = getTablesSaisie(tables, c);
    Dictionary<string, string> @params = new Dictionary<string, string>();
    @params.put("prompt", prompt);
    @params.put("tables", tableString);
    return PromptLoader.format("query_saisie", @params);
  }
  public static string generateQueryLister(string prompt, string bdd, Type[] tables, Connection c) {
    string tableString = getTables(bdd, tables, c);
    Dictionary<string, string> @params = new Dictionary<string, string>();
    @params.put("prompt", prompt);
    @params.put("tables", tableString);
    return PromptLoader.format("query_lister", @params);
  }
  private static string getTables(string bdd, Type[] tables, Connection c) {
    StringBuilder tablesString = new StringBuilder();
    foreach (Type tableClass in tables) {
      ClassIA table = (ClassIA)tableClass.newInstance();
      List<Champ> champs = ListeColonneTable.getChampFromTable(table.getNomTableIA(), c).Cast<Champ>().ToList();
      tablesString.append("Nom table: ").append(table.getNomTableIA()).append(" => ");
      if (table.GetType().isAnnotationPresent<AiTabDesc>()) {
        string description = ((AiTabDesc)table.GetType().getAnnotation<AiTabDesc>()).value();
        tablesString.append(description);
      }
      foreach (Champ champ in champs) {
        FieldInfo field = UtilChatbot.getDeclaredFieldIgnoreCase(table.GetType(), champ.getNomColonne());
        if (field != null) {
          field.setAccessible(true);
          tablesString.append(" ");
          tablesString.append(champ.getNomColonne()).append(" ").append(champ.getTypeColonne().toLowerCase());
          if (field.isAnnotationPresent<AiColDesc>()) {
            string description = ((AiColDesc)field.getAnnotation<AiColDesc>()).value();
            tablesString.append(": ");
            tablesString.append(description);
          }
        }
      }
      tablesString.append("Utilise les id_lib si tu veux chercher les noms, par example noms de produits : idproduitlib, noms des magasins : idmagasinlib, etc etc.\nTu ne peux pas utiliser d'autres colonnes que ce que je t'ai donner car je vais mapper la requete a un objet deja defini donc pas d'alias mais met dans les colonnes existant sauf ID la reponse des sommes, groupes, counts, etc.\nPas de FETCH FIRST ROWS ONLY, tu ne peux en aucun cas l'utiliser\nBase de donnee: " + bdd + ";");
      tablesString.append("\n");
    }
    Console.WriteLine(tablesString.toString());
    return tablesString.toString();
  }
  private static string getTablesSaisie(Type[] tables, Connection c) {
    StringBuilder tablesString = new StringBuilder();
    foreach (Type tableClass in tables) {
      ClassIA table = (ClassIA)tableClass.newInstance();
      List<Champ> champs = ListeColonneTable.getChampFromTable(table.getNomTableIA(), c).Cast<Champ>().ToList();
      tablesString.append("Nom table: ").append(table.getNomTableIA()).append(" => ");
      if (table.GetType().isAnnotationPresent<AiTabDesc>()) {
        string description = ((AiTabDesc)table.GetType().getAnnotation<AiTabDesc>()).value();
        tablesString.append(description);
      }
      foreach (Champ champ in champs) {
        FieldInfo field = UtilChatbot.getDeclaredFieldIgnoreCase(table.GetType(), champ.getNomColonne());
        if (field != null) {
          field.setAccessible(true);
          tablesString.append(" ");
          tablesString.append(champ.getNomColonne()).append(" ").append(champ.getTypeColonne().toLowerCase());
          if (field.isAnnotationPresent<AiColDesc>()) {
            string description = ((AiColDesc)field.getAnnotation<AiColDesc>()).value();
            tablesString.append(": ");
            tablesString.append(description);
          }
        }
      }
      tablesString.append(table.getSaisiePromptCompletion(c));
      tablesString.append(" | ");
    }
    tablesString.append("\nTu ne peux pas utiliser d'autres colonnes que ce que je t'ai donner car je vais mapper la requete a un objet deja defini donc pas d'alias mais met dans les colonnes existant sauf ID la reponse des sommes, groupes, counts, etc.\n");
    Console.WriteLine(tablesString.toString());
    return tablesString.toString();
  }
    }
}

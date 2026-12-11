using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using utilitaire;
using AdminGen = bean.AdminGen;
using ClassMAPTable = bean.ClassMAPTable;
using Utilitaire = utilitaire.Utilitaire;
using BeanChamp = bean.Champ;

namespace reporting.utilitaire
{
    public class UtilitaireCR
    {
  private static string asyncLogoUrl = "https://i.ibb.co/xq63bfvD/2-Logo-Async-Footer.png";
  private static string biciLogoUrl = "https://i.ibb.co/ZRwF8Xqs/logo-bici.png";
  public static string pageEntete() {
    string entete = "<!DOCTYPE html>\n<html>\n<head>\n  <meta charset=\"UTF-8\">\n  <style>\n    body {\n        font-family: Arial, sans-serif;\n        margin: 20px;\n        color: #333;\n        background-color: #f9f9f9;\n    }\n\n    h2 {\n        text-align: center;\n        text-transform: uppercase;\n        letter-spacing: 2px;\n        color: #004080;\n        border-bottom: 2px solid #004080;\n        padding-bottom: 8px;\n        margin-bottom: 16px;\n    }\n\n    h3 {\n        color: #004080;\n        font-size: 13px;\n        text-transform: uppercase;\n        letter-spacing: 1px;\n        border-left: 4px solid #2c7fb8;\n        padding-left: 8px;\n        margin-top: 24px;\n        margin-bottom: 8px;\n    }\n\n    p {\n        font-size: 11px;\n        color: #555;\n        margin-bottom: 10px;\n    }\n\n    table {\n        border-collapse: collapse;\n        width: 100%;\n        font-family: Arial, sans-serif;\n        font-size: 11px;\n        margin-bottom: 20px;\n        background-color: #ffffff;\n        box-shadow: 0 1px 3px rgba(0,0,0,0.08);\n    }\n\n    th {\n        background-color: #004080;\n        color: white;\n        padding: 8px 6px;\n        border: 1px solid #003060;\n        font-weight: normal;\n        letter-spacing: 0.5px;\n        vertical-align: top;\n        min-width: 80px;\n    }\n\n    td {\n        padding: 6px;\n        border: 1px solid #dde4ed;\n        text-align: center;\n        line-height: 1.4;\n        color: #333;\n    }\n\n    tr:nth-child(even) {\n        background-color: #f4f8fd;\n    }\n\n    tr:hover {\n        background-color: #e8f0fa;\n    }\n\n    .col-libelle {\n        text-align: left;\n        padding-left: 10px;\n        color: #333;\n        font-weight: bold;\n        width: 150px;\n    }\n\n    .row-total {\n        font-weight: bold;\n        background-color: #e8f0fa;\n    }\n\n    .row-total td {\n        color: #004080;\n        font-weight: bold;\n    }\n\n    table.total-table {\n        width: 50%;\n        margin-top: 10px;\n        border: 1px solid #dde4ed;\n        box-shadow: 0 1px 3px rgba(0,0,0,0.06);\n    }\n\n    table.total-table td {\n        padding: 6px 10px;\n        border: 1px solid #dde4ed;\n        font-size: 11px;\n        color: #333;\n    }\n\n    table.total-table td:last-child {\n        font-weight: bold;\n        color: #004080;\n        text-align: right;\n    }\n  </style>\n</head>\n<body>";
    return entete;
  }
  public static string basPage() {
    return "</body></html>";
  }
  public static string tableHeader(string[] headers) {
    string tableHeader = "<table class=\"crcontentfille\"><thead>";
    if (headers != null) {
      tableHeader = tableHeader + "<tr>";
      for (int i = 0; i < headers.Length; i++) {
        tableHeader = tableHeader + "<th>" + headers[i] + "</th>";
      }
      tableHeader = tableHeader + "</tr>";
    }
    tableHeader = tableHeader + "</thead><tbody>";
    return tableHeader;
  }
  public static string tableFooter() {
    return "</tbody></table><br></br>";
  }
  public static string sommeTable(ClassMAPTable[] data, string[] colSomme) {
    string somme = "<table class=\"total-table\" align=\"center\">\n";
    for (int i = 0; i < colSomme.Length; i++)
    {
      somme = somme + "<tr>\n      <td><b>Total " + colSomme[i] + " :</b></td>\n      <td><b>" + AdminGen.calculSommeDouble(data, colSomme[i]) + "</b></td>\n    </tr>\n";
    }
    somme = somme + "  </table><br></br>";
    return somme;
  }
  public static string mappingContent(ClassMAPTable data, string[] libEntete) {
    string content = "";
    for (int i = 0; i < libEntete.Length; i++) {
      string maj = Utilitaire.convertDebutMajuscule(libEntete[i]);
      object obj = mappingAttributContent(data, maj);
      if (JNumbers.isNumber(obj)) {
        obj = formatNombre(obj);
      }
      content = content + "<td>" + obj + "</td>";
    }
    return content;
  }
  public static List<object> mappingContentList(ClassMAPTable[] data, string libEntete) {
    List<object> content = new List<object>();
    string maj = Utilitaire.convertDebutMajuscule(libEntete);
    for (int i = 0; i < data.Length; i++) {
      object obj = mappingAttributContent(data[i], maj);
      content.add(obj);
    }
    return content;
  }
  public static object mappingAttributContent(ClassMAPTable data, string libEntete) {
    string maj = Utilitaire.convertDebutMajuscule(libEntete);
    MethodInfo method = data.GetType().getMethod("get" + maj, null);
    object obj = method.invoke(data, null);
    return obj;
  }
  public static List<string> castListString(List<object> list) {
    List<string> strings = (List<string>)list.Select(o => (string)o).ToList();
    return strings;
  }
  public static List<double> castListDouble(List<object> list) {
    List<double> doubles = (List<double>)list.Select(o => JDouble.valueOf(JNumbers.doubleValue(o))).ToList();
    return doubles;
  }
  public static string tableContent(ClassMAPTable[] mappings, string[] libEntete) {
    string content = "";
    if (mappings.Length == 0) {
      content = content + tableFooter();
      content = content + "<p>Aucune donnees disponible</p>";
      return content;
    }
    for (int i = 0; i < mappings.Length; i++) {
      content = content + "<tr>";
      content = content + mappingContent(mappings[i], libEntete);
      content = content + "</tr>";
    }
    content = content + tableFooter();
    return content;
  }
  public static Date dateSemaineDerniere(Date daty) {
    LocalDate localDate = daty.toLocalDate();
    LocalDate semaineDerniere = localDate.minusWeeks(1L);
    return Date.valueOf(semaineDerniere);
  }
  public static Date dateMoisDernier(Date daty) {
    LocalDate localDate = daty.toLocalDate();
    LocalDate moisDernier = localDate.minusMonths(1L);
    return Date.valueOf(moisDernier);
  }
  public static string dateRequeteOracle(Date daty) {
    return "TO_DATE('" + daty + "', 'yyyy-MM-dd')";
  }
  public static string dateRequete(Date daty) {
    return "'" + daty + "'";
  }
  public static bool isNumericType(string typeName) {
    return (typeName.Equals("int") || typeName.Equals("float") || typeName.Equals("double"));
  }
  public static void createDirectory(string url) {
    JFile file = new JFile(url);
    if (!file.exists()) {
      file.mkdirs();
    }
  }
  public static string formatNombre(object valeur) {
    if (JNumbers.isNumber(valeur)) {
      double num = JNumbers.doubleValue(valeur);
      DecimalFormatSymbols symbols = new DecimalFormatSymbols(Locale.FRANCE);
      symbols.setGroupingSeparator(' ');
      symbols.setDecimalSeparator(',');
      DecimalFormat df = new DecimalFormat("#,##0.00", symbols);
      return df.format(num);
    }
    return valeur.toString();
  }
  public static string pageRappelEntete() {
    return "<!DOCTYPE html>\n<html lang=\"fr\">\n<head>\n  <meta charset=\"UTF-8\">\n  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">\n  <title>Rappel \u00E9ch\u00E9ance de facture</title>\n</head>\n<body style=\"margin: 0; padding: 0; background-color: #dde8f0; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Helvetica, Arial, sans-serif;\">\n\n  <table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"background-color: #dde8f0; padding: 40px 20px;\">\n    <tr>\n      <td align=\"center\">\n\n        <table width=\"600\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"background-color: #ffffff; border-radius: 12px; overflow: hidden; max-width: 600px; width: 100%;\">\n          <tr>\n            <td style=\"padding: 40px 48px 36px 48px;\">";
  }
  public static string pageRappelLogoTitre(string lienLogo, string nom, string titre) {
    string lienLogoHtml = "                          <span style=\"display: inline-block; width: 18px; height: 18px; background-color: #111111; border-radius: 2px; margin-right: 4px; vertical-align: middle;\"></span>\n                          <span style=\"display: inline-block; width: 18px; height: 18px; background-color: #111111; border-radius: 50%; margin-right: 4px; vertical-align: middle;\"></span>\n                          <span style=\"display: inline-block; width: 18px; height: 18px; background-color: #111111; border-radius: 50%; vertical-align: middle;\"></span>\n";
    if (lienLogo != null && !lienLogo.Equals("")) {
      lienLogoHtml = "<img src=\"" + lienLogo + "\" style=\"height: 64px; width: auto\" alt=\"logo\" border=\"0\">";
    }
    string content = "   <table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"margin-bottom: 36px;\">\n                <tr>\n                  <td>\n                    <table cellpadding=\"0\" cellspacing=\"0\" border=\"0\">\n                      <tr>\n                        <td style=\"padding-bottom: 4px;\">\n" + lienLogoHtml + "                        </td>\n                      </tr>\n                      <tr>\n                        <td>\n                          <span style=\"font-size: 15px; font-weight: 700; color: #111111; letter-spacing: -0.3px;\">" + nom + "</span>\n                        </td>\n                      </tr>\n                    </table>\n                  </td>\n                </tr>\n              </table>\n              <table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"margin-bottom: 28px;\">\n                <tr>\n                  <td>\n                    <h1 style=\"margin: 0; font-size: 20px; font-weight: 700; color: #111111; line-height: 1.3;\">" + titre + "</h1>\n                  </td>\n                </tr>\n              </table>";
    return content;
  }
  public static string pageRappelCorpsMessage(string[] paragraphes, string[] contacts) {
    string paragraphesHtml = "";
    if (paragraphes != null) {
      for (int i = 0; i < paragraphes.Length; i++) {
        paragraphesHtml = paragraphesHtml + "<p style=\"margin: 0 0 18px 0; font-size: 15px; color: #222222; line-height: 1.6;\">\n" + paragraphes[i] + "\n</p>\n";
      }
    }
    string contactsHtml = "";
    if (contacts != null) {
      for (int i = 0; i < contacts.Length; i++) {
        contactsHtml = contactsHtml + "<p style=\"margin: 0; font-size: 14px; color: #aaaaaa; line-height: 1.7;\">" + contacts[i] + "</p>\n";
      }
    }
    string content = "<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"margin-bottom: 28px;\">\n                <tr>\n                  <td>\n                    <p style=\"margin: 0 0 18px 0; font-size: 15px; color: #222222; line-height: 1.6;\">Bonjour,</p>\n" + paragraphesHtml + "                    <p style=\"margin: 0 0 8px 0; font-size: 15px; color: #222222; line-height: 1.6;\">Cordialement,</p>\n                  </td>\n                </tr>\n              </table>\n              <table cellpadding=\"0\" cellspacing=\"0\" border=\"0\">\n                <tr>\n                  <td>\n" + contactsHtml + "                  </td>\n                </tr>\n              </table>\n            </td>\n          </tr>";
    return content;
  }
  public static string pageRappelFooter() {
    return "<tr>\n            <td style=\"background-color: #f7f9fb; padding: 16px 48px; border-top: 1px solid #eeeeee;\">\n              <table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\">\n                <tr>\n                  <td style=\"font-size: 12px; color: #888888; vertical-align: middle;\">\n                    Powered by\n                    <img src=\"https://i.ibb.co/xq63bfvD/2-Logo-Async-Footer.png\" style=\"height: 25px; width: auto; vertical-align: middle;\" alt=\"Logo Async Footer\" border=\"0\">\n                  </td>\n                  <td align=\"right\" style=\"font-size: 12px; color: #888888; vertical-align: middle;\">\n                    Created by\n                    <img src=\"https://i.ibb.co/ZRwF8Xqs/logo-bici.png\" style=\"height: 25px; width: auto; vertical-align: middle;\" alt=\"Logo BICI\" border=\"0\">\n                  </td>\n                </tr>\n              </table>\n            </td>\n          </tr>\n\n        </table>\n\n      </td>\n    </tr>\n  </table>\n\n</body>\n</html>";
  }
  public static string bindDynamicData(string message, Dictionary<string, object> data) {
    if (data == null) {
      return message;
    }
    foreach (KeyValuePair<string, object> entry in data.entrySet()) {
      string placeholder = "[" + (string)entry.getKey() + "]";
      message = message.replace(placeholder, entry.getValue().toString());
    }
    return message;
  }
  public static string pageGroupeEntete() {
    string entete = "<!DOCTYPE html>\n<html>\n<head>\n    <meta charset=\"UTF-8\">\n    <style>\n        body {\n            font-family: Arial, sans-serif;\n            margin: 20px;\n            color: #333;\n        }\n\n        h2 {\n            text-align: center;\n            text-transform: uppercase;\n            padding-bottom: 10px;\n            letter-spacing: 2px;\n        }\n\n        h3 {\n            color: #004080;\n            font-size: 13px;\n            text-transform: uppercase;\n            letter-spacing: 1px;\n            border-left: 4px solid #2c7fb8;\n            padding-left: 8px;\n            margin-top: 24px;\n            margin-bottom: 8px;\n        }\n\n        p, ul {\n            font-size: 11px;\n            color: #555;\n            margin-bottom: 10px;\n        }\n\n        table {\n            width: 100%;\n            border-collapse: collapse;\n            font-size: 11px;\n        }\n\n        th {\n            border: 1px solid #ccc;\n            padding: 8px 4px;\n            font-weight: normal;\n            vertical-align: top;\n            min-width: 80px;\n        }\n\n        td {\n            border: 1px solid #ccc;\n            padding: 6px;\n            text-align: center;\n            line-height: 1.4;\n            color: #2c7fb8;\n        }\n\n        .col-libelle {\n            text-align: left;\n            padding-left: 10px;\n            color: #333 !important;\n            width: 150px;\n        }\n\n        .row-total {\n            font-weight: bold;\n            background-color: #ffffff;\n        }\n\n        .row-total td {\n            color: #2c7fb8;\n        }\n        table.total-table {\n            width: 50%;\n            margin-top: 10px;\n            border: 1px solid #f2f8ff;\n        }\n    </style>\n</head>\n<body>";
    return entete;
  }
  public static double[] emptyDoubleTable(int length) {
    double[] valeurs = new double[length];
    for (int i = 0; i < length; i++) {
      valeurs[i] = JDouble.valueOf(0.0D);
    }
    return valeurs;
  }
  public static string totalContent(double[] tables) {
    string colonneTotalVal = "";
    for (int i = 0; i < tables.Length; i++) {
      DecimalFormatSymbols symbols = new DecimalFormatSymbols(Locale.FRANCE);
      symbols.setGroupingSeparator(' ');
      symbols.setDecimalSeparator(',');
      DecimalFormat df = new DecimalFormat("#,##0.00", symbols);
      colonneTotalVal = colonneTotalVal + df.format(tables[i]);
      colonneTotalVal = colonneTotalVal + "<br>";
    }
    return colonneTotalVal;
  }
    }
}

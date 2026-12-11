using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using utilitaire;
using Utilitaire = utilitaire.Utilitaire;
using BeanChamp = bean.Champ;

namespace chatbot.utils
{
    public class CodeExtractor
    {
  public static void extractAndDeploy(string ant, string buildFile, string projectDir, string aiResp, string javaPath, string jspPath) {
    KeyValuePair<string, string>? javaFile = extractJava(aiResp);
    if (javaFile != null) {
      saveFile(javaPath, javaFile.Value.getKey(), javaFile.Value.getValue());
    }
    List<KeyValuePair<string, string>> jspFiles = extractJsps(aiResp, "aiGenerated_" + Utilitaire.getCurrentHeure() + "_" + Utilitaire.dateDuJour());
    foreach (KeyValuePair<string, string> jspFile in jspFiles) {
      saveFile(jspPath, jspFile.getKey(), jspFile.getValue());
    }
    AntRunner antRunner = new AntRunner(ant);
    antRunner.runAnt(projectDir, null, buildFile);
  }
  public static void saveFile(string basePath, string fileName, string content) {
    JFile file = new JFile(basePath, fileName);
    file.getParentFile().mkdirs();
    { using FileWriter writer = new FileWriter(file);
      writer.write(content);
    }
    Console.WriteLine("Saved: " + file.getAbsolutePath());
  }
  public static KeyValuePair<string, string>? extractJava(string aiResp) {
    string javaCode = null;
    Matcher javaBlock = Pattern.compile("java\\s+([\\s\\S]*?)(?=\\n(?:jsp|sql)\\b|\\Z)", 32).matcher(aiResp);
    if (javaBlock.find()) {
      javaCode = javaBlock.group(1).trim();
    }
    if (javaCode == null) return null;
    string className = "Unknown";
    Matcher m = Pattern.compile("public\\s+class\\s+(\\w+)").matcher(javaCode);
    if (m.find()) {
      className = m.group(1);
    }
    return JEntry.of(className + ".java", javaCode);
  }
  public static List<KeyValuePair<string, string>> extractJsps(string aiResp, string fallbackBaseName) {
    List<KeyValuePair<string, string>> jspFiles = new List<KeyValuePair<string, string>>();
    Matcher jspBlock = Pattern.compile("jsp\\s+([\\s\\S]*?)(?=\\n(?:java|sql)\\b|\\Z)", 32).matcher(aiResp);
    int counter = 1;
    while (jspBlock.find()) {
      string jspFileName, jspCode = jspBlock.group(1).trim();
      Matcher docMatch = Pattern.compile("Document\\s*:\\s*(\\S+)").matcher(jspCode);
      if (docMatch.find()) {
        jspFileName = docMatch.group(1);
      } else {
        jspFileName = fallbackBaseName.toLowerCase() + "-page" + counter + ".jsp";
      }
      jspFiles.add(JEntry.of(jspFileName, jspCode));
      counter++;
    }
    return jspFiles;
  }
    }
}

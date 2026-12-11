using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace reporting.utilitaire
{
    public class ConstanteCR
    {
  public static string[] mailRapport = new string[] { "noreplyasync@gmail.com", "lhcp apld qdgt tjqp" };
  public static string PROJECT_NAME = "TeamTask.war";
  public static string JAR_NAME = "teamTask-ejb.jar";
  public static string BASE_DIR = JSystem.getProperty("jboss.server.base.dir") + "/deployments/dossier.war/";
  public static string[] getMailRapport() {
    return mailRapport;
  }
  public static string RAPPELECHEANCEFACTURETEMPLATE = "MRT00001";
  public static string RELANCECONCERNANTDEVISTEMPLATE = "MRT00002";
  public static string CONFIRMATIONBDCTEMPLATE = "MRT00003";
  public static string RELANCEFACTUREECHUETEMPLATE = "MRT00004";
  public static int CRJOURNALIER = 1;
  public static int CRHEBDOMADAIRE = 2;
  public static int CRMENSUEL = 3;
    }
}

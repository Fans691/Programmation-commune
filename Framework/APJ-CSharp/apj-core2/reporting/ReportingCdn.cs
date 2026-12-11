using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using configuration;
using CynthiaConf = configuration.CynthiaConf;
using BeanChamp = bean.Champ;

namespace reporting
{
    public class ReportingCdn
    {
  static Properties prop = CynthiaConf.load();
  static string chemin = prop.getProperty("cdnPDF");
  public enum Fonctionnalite {
    TRESORERIE, DN, PAIE, RECETTE, DEFAUT
  }
  public static string getExtension(ReportingUtils.ReportType reportType) {
    // Etiquettes retablies : JD-GUI affichait celles de Fonctionnalite (switch Java sur $SwitchMap)
    switch (reportType) {
      case ReportingUtils.ReportType.PDF:
        return ".pdf";
      case ReportingUtils.ReportType.XLSX:
        return ".xlsx";
      case ReportingUtils.ReportType.XLS:
        return ".xls";
    }
    return null;
  }
  public static string cheminFonct(Fonctionnalite fonctionnalite) {
    Properties prop = CynthiaConf.load();
    switch (fonctionnalite) {
      case Fonctionnalite.TRESORERIE:
        return prop.getProperty("cdnTresorerie");
      case Fonctionnalite.DN:
        return prop.getProperty("cdnDN");
      case Fonctionnalite.PAIE:
        return prop.getProperty("cdnPaie");
      case Fonctionnalite.RECETTE:
        return prop.getProperty("cdnRecette");
      case Fonctionnalite.DEFAUT:
        return "/";
    }
    return null;
  }
  public static string cheminReport(Fonctionnalite fonctionnalite) {
    return chemin + cheminFonct(fonctionnalite) + "/";
  }
  public static JFile getFile(string filename, Fonctionnalite fonctionnalite) {
    JFile file = new JFile(cheminReport(fonctionnalite) + "/" + filename);
    return file;
  }
  private static void exportFileServeurXLS(JasperPrint print, Fonctionnalite fonctionnalite, string fileName) {
    string fonct = cheminFonct(fonctionnalite);
    Stream output = new FileOutputStream(new JFile(chemin + fonct + "/" + fileName + ".xlsx"));
    ReportingUtils reporting = new ReportingUtils();
    reporting.exportReport(print, ReportingUtils.ReportType.XLSX, output);
  }
  private static void exportFileServeurPDF(JasperPrint print, Fonctionnalite fonctionnalite, string fileName) {
    string fonct = cheminFonct(fonctionnalite);
    Stream output = new FileOutputStream(new JFile(chemin + fonct + "/" + fileName + ".pdf"));
    JasperExportManager.exportReportToPdfStream(print, output);
  }
  public static void exportFile(JasperPrint print, Fonctionnalite fonctionnalite, string fileName, ReportingUtils.ReportType typeFile) {
    // Etiquettes retablies (voir getExtension) ; retombee Java sans break conservee (goto case)
    switch (typeFile) {
      case ReportingUtils.ReportType.XLSX:
        exportFileServeurXLS(print, fonctionnalite, fileName);
        goto case ReportingUtils.ReportType.PDF;
      case ReportingUtils.ReportType.PDF:
        exportFileServeurPDF(print, fonctionnalite, fileName);
        break;
    }
  }
  public static void exportFile(JasperPrint print, Fonctionnalite fonctionnalite, string fileName) {
    exportFile(print, fonctionnalite, fileName, ReportingUtils.ReportType.PDF);
  }
  public static void exportFileXLS(JasperPrint print, Fonctionnalite fonctionnalite, string fileName) {
    exportFile(print, fonctionnalite, fileName, ReportingUtils.ReportType.XLSX);
  }
  public static bool checkExistingFile(Fonctionnalite fonctionnalite, string fileName) {
    JFile file = getFile(fileName, fonctionnalite);
    if (file.exists()) return true;
    return false;
  }
  public static void deleteFiles(JFile path, string id) {
    if (path.exists()) {
      path.delete();
      UtilitaireServeurPDF.deleteFromServeur(id);
    }
  }
    }
}

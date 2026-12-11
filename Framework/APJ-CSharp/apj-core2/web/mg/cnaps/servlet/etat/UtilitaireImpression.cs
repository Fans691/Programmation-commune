using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using reporting;
using web.servlet.etat;
using ReportingCdn = reporting.ReportingCdn;
using ReportingUtils = reporting.ReportingUtils;
using Reporting = web.servlet.etat.Reporting;
using BeanChamp = bean.Champ;

namespace web.mg.cnaps.servlet.etat
{
    public class UtilitaireImpression
    {
  public static void loadFileFromServeur(HttpServletRequest request, HttpServletResponse response, string filename, string id, ReportingCdn.Fonctionnalite fonctionnalite, ReportingUtils.ReportType typeFile) {
    string fileNameFinal = filename + "-" + id + ReportingCdn.getExtension(typeFile);
    JFile file = ReportingCdn.getFile(fileNameFinal, fonctionnalite);
    response.setHeader("Content-Disposition", "attachment;filename=" + fileNameFinal);
    FileInputStream fileIn = new FileInputStream(file);
    ServletOutputStream @out = response.getOutputStream();
    byte[] outputByte = new byte[4096];
    while (fileIn.read(outputByte, 0, 4096) != -1) {
      @out.write(outputByte, 0, 4096);
    }
    fileIn.close();
    @out.flush();
    @out.close();
  }
  public static void genererServeur(string path, string filename, Dictionary<object, object> param, List<object> dataSource, string id, ReportingUtils.ReportType typeFile, string reportPath) {
    ReportingUtils report = new ReportingUtils();
    JFile destination = new JFile(path);
    if (!destination.exists()) {
      destination.mkdirs();
    }
    { using Stream outputStream = new FileOutputStream(path + JFile.separator + filename + ReportingCdn.getExtension(typeFile));
      report.export(reportPath, dataSource, param, outputStream, typeFile);
    }
  }
  public static void loadFileFromServeur(HttpServletRequest request, HttpServletResponse response, string filename, string id, ReportingCdn.Fonctionnalite fonctionnalite) {
    loadFileFromServeur(request, response, filename, id, fonctionnalite, ReportingUtils.ReportType.PDF);
  }
  public static void imprimerServeur(HttpServletRequest request, HttpServletResponse response, string filename, Dictionary<object, object> param, List<object> dataSource, string id, ReportingUtils.ReportType typeFile, string reportPath, ReportingCdn.Fonctionnalite fonctionnalite) {
    ReportingUtils report = new ReportingUtils();
    string fileNameFinal = filename + "-" + id;
    JasperPrint print = report.fillReport(reportPath, dataSource, param);
    ReportingCdn.exportFile(print, fonctionnalite, fileNameFinal, typeFile);
    response.addHeader("Content-disposition", "attachment; filename=" + filename + ReportingCdn.getExtension(typeFile));
    loadFileFromServeur(request, response, filename, id, fonctionnalite, typeFile);
  }
  public static void imprimerServeur(HttpServletRequest request, HttpServletResponse response, string filename, Dictionary<object, object> param, List<object> dataSource, string id, string reportPath, ReportingCdn.Fonctionnalite fonctionnalite) {
    imprimerServeur(request, response, filename, param, dataSource, id, ReportingUtils.ReportType.PDF, reportPath, fonctionnalite);
  }
  public static void imprimerServeurWithFileName(HttpServletRequest request, HttpServletResponse response, string filename, Dictionary<object, object> param, List<object> dataSource, string id, string reportPath, ReportingCdn.Fonctionnalite fonctionnalite, string fileNameFinal) {
    imprimerServeur(request, response, filename, param, dataSource, id, ReportingUtils.ReportType.PDF, reportPath, fonctionnalite);
  }
  public static void imprimerEnUnServeur(HttpServletRequest request, HttpServletResponse response, JasperPrint print, string filename, string id, ReportingCdn.Fonctionnalite fonctionnalite, ReportingUtils.ReportType typeFile) {
    ReportingCdn.exportFile(print, fonctionnalite, filename, typeFile);
    response.addHeader("Content-disposition", "attachment; filename=" + filename + ReportingCdn.getExtension(typeFile));
    loadFileFromServeur(request, response, filename, id, fonctionnalite, typeFile);
  }
  public static void imprimerEnUn(HttpServletRequest request, HttpServletResponse response, JasperPrint jp, string filename, ReportingUtils.ReportType typeFile) {
    ReportingUtils reporting = new ReportingUtils();
    ServletOutputStream servletOutputStream = response.getOutputStream();
    response.addHeader("Content-disposition", "attachment; filename=" + filename + ReportingCdn.getExtension(typeFile));
    reporting.exportReport(jp, typeFile, (Stream)servletOutputStream);
  }
  public static void imprimerEnUn(HttpServletRequest request, HttpServletResponse response, JasperPrint jp, string filename) {
    imprimerEnUn(request, response, jp, filename, ReportingUtils.ReportType.PDF);
  }
  public static void imprimerEnUn(HttpServletRequest request, HttpServletResponse response, JasperPrint jp, string filename, string type) {
    if (type != null && type.equalsIgnoreCase("xls")) {
      imprimerEnUn(request, response, jp, filename, ReportingUtils.ReportType.XLSX);
    } else {
      imprimerEnUn(request, response, jp, filename, ReportingUtils.ReportType.PDF);
    }
  }
  public static void imprimer(HttpServletRequest request, HttpServletResponse response, string filename, Dictionary<object, object> param, List<object> dataSource, string reportPath, ReportingUtils.ReportType typeFile) {
    ReportingUtils report = new ReportingUtils();
    ServletOutputStream servletOutputStream = response.getOutputStream();
    response.addHeader("Content-disposition", "attachment; filename=" + filename + ReportingCdn.getExtension(typeFile));
    report.export(reportPath, dataSource, param, (Stream)servletOutputStream, typeFile);
  }
  public static void imprimerPageIndex(HttpServletRequest request, HttpServletResponse response, string filename, Dictionary<object, object> param, List<object> dataSource, string reportPath, ReportingUtils.ReportType typeFile, int index) {
    ReportingUtils report = new ReportingUtils();
    ServletOutputStream servletOutputStream = response.getOutputStream();
    response.addHeader("Content-disposition", "attachment; filename=" + filename + ReportingCdn.getExtension(typeFile));
    report.export(reportPath, dataSource, param, (Stream)servletOutputStream, index);
  }
  public static void imprimer(HttpServletRequest request, HttpServletResponse response, string filename, Dictionary<object, object> param, List<object> dataSource, string reportPath) {
    imprimer(request, response, filename, param, dataSource, reportPath, ReportingUtils.ReportType.PDF);
  }
  public static JasperPrint multipageLink(JasperPrint jp1, JasperPrint jp2) {
    List<JRPrintPage> pages = jp2.getPages();
    for (int count = 0; count < pages.size(); count++) {
      jp1.addPage(pages.get(count));
    }
    return jp1;
  }
  public static JasperPrint fillReport(HttpServletResponse response, List<object> dataSource, Dictionary<object, object> param, string reportPath) {
    if (dataSource == null || dataSource.isEmpty()) {
      return JasperFillManager.fillReport(reportPath, param, (JRDataSource)new JREmptyDataSource());
    }
    JRBeanCollectionDataSource beanCollectionDataSource = new JRBeanCollectionDataSource(dataSource);
    return JasperFillManager.fillReport(reportPath, param, (JRDataSource)beanCollectionDataSource);
  }
  public static void impressionDefault(HttpServletRequest request, HttpServletResponse response) {
    loadFileFromServeur(request, response, "NO_RESULT", "", ReportingCdn.Fonctionnalite.DEFAUT, ReportingUtils.ReportType.PDF);
  }
  public static Dictionary<object, object> setParam(string[] key, object[] values) {
    if (key.Length != values.Length) throw new Exception("Donn\u00E9e incoh\u00E9rent");
    Dictionary<object, object> param = new Dictionary<object, object>();
    for (int i = 0; i < key.Length; i++) {
      param.put(key[i], values[i]);
    }
    return param;
  }
  public static void imprimerFichier(HttpServletRequest request, HttpServletResponse response, Reporting reporting) {
    switch (reporting.getTypeImpression()) {
      // Retombees Java (pas de break) conservees avec goto case
      case Reporting.TypeImpression.DEFAUT:
        impressionDefault(request, response);
        goto case Reporting.TypeImpression.SERVEUR;
      case Reporting.TypeImpression.SERVEUR:
        imprimerServeur(request, response, reporting.getFileName(), reporting.getParam(), reporting.getDataSource(), reporting.getIdFiltre(), reporting.getReportPath(), reporting.getFonctionnalite());
        goto case Reporting.TypeImpression.MULTIPLE;
      case Reporting.TypeImpression.MULTIPLE:
        imprimerEnUn(request, response, reporting.getJp(), reporting.getFileName(), reporting.getReportType());
        goto case Reporting.TypeImpression.SIMPLE;
      case Reporting.TypeImpression.SIMPLE:
        imprimer(request, response, reporting.getFileName(), reporting.getParam(), reporting.getDataSource(), reporting.getReportPath(), reporting.getReportType());
        goto case Reporting.TypeImpression.MULTIPLESERVEUR;
      case Reporting.TypeImpression.MULTIPLESERVEUR:
        imprimerEnUnServeur(request, response, reporting.getJp(), reporting.getFileName(), reporting.getIdFiltre(), reporting.getFonctionnalite(), reporting.getReportType());
        break;
    }
  }
    }
}

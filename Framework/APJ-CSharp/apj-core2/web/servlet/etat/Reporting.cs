using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using reporting;
using ReportingCdn = reporting.ReportingCdn;
using ReportingUtils = reporting.ReportingUtils;
using BeanChamp = bean.Champ;

namespace web.servlet.etat
{
    public class Reporting
    {
  private string nomJasper;
  private ReportingCdn.Fonctionnalite fonctionnalite;
  private string reportPath;
  private Dictionary<object, object> param;
  private List<object> dataSource;
  private ReportingUtils.ReportType reportType;
  private string idFiltre;
  private JasperPrint jp;
  private string fileName;
  private TypeImpression typeImpression;
  public enum TypeImpression
  {
    SERVEUR, SIMPLE, DEFAUT, MULTIPLE, MULTIPLESERVEUR
  }
  public Reporting() {}
  public virtual string getNomJasper() {
    return this.nomJasper;
  }
  public virtual void setNomJasper(string nomJasper) {
    this.nomJasper = nomJasper;
  }
  public virtual ReportingCdn.Fonctionnalite getFonctionnalite() {
    return this.fonctionnalite;
  }
  public virtual void setFonctionnalite(ReportingCdn.Fonctionnalite fonctionnalite) {
    this.fonctionnalite = fonctionnalite;
  }
  public virtual string getReportPath() {
    return this.reportPath;
  }
  public virtual void setReportPath(string reportPath) {
    this.reportPath = reportPath;
  }
  public virtual Dictionary<object, object> getParam() {
    return this.param;
  }
  public virtual void setParam(Dictionary<object, object> param) {
    this.param = param;
  }
  public virtual List<object> getDataSource() {
    return this.dataSource;
  }
  public virtual void setDataSource(List<object> dataSource) {
    this.dataSource = dataSource;
  }
  public virtual ReportingUtils.ReportType getReportType() {
    return this.reportType;
  }
  public virtual void setReportType(ReportingUtils.ReportType reportType) {
    this.reportType = reportType;
  }
  public virtual string getIdFiltre() {
    return this.idFiltre;
  }
  public virtual void setIdFiltre(string idFiltre) {
    this.idFiltre = idFiltre;
  }
  public virtual JasperPrint getJp() {
    return this.jp;
  }
  public virtual void setJp(JasperPrint jp) {
    this.jp = jp;
  }
  public virtual string getFileName() {
    return this.fileName;
  }
  public virtual void setFileName(string fileName) {
    this.fileName = fileName;
  }
  public Reporting(string nomJasper, ReportingCdn.Fonctionnalite fonctionnalite, string reportPath, Dictionary<object, object> param, List<object> dataSource, ReportingUtils.ReportType reportType, string idFiltre, JasperPrint jp, string fileName) {
    this.nomJasper = nomJasper;
    this.fonctionnalite = fonctionnalite;
    this.reportPath = reportPath;
    this.param = param;
    this.dataSource = dataSource;
    this.reportType = reportType;
    this.idFiltre = idFiltre;
    this.jp = jp;
    this.fileName = fileName;
  }
  public virtual void setParametreJasper(string nomJasper, string fileName, List<object> dataSource, Dictionary<object, object> param, ReportingUtils.ReportType reportType, string idFiltre) {
    this.nomJasper = nomJasper;
    this.fileName = fileName;
    this.dataSource = dataSource;
    this.param = param;
    this.reportType = reportType;
    this.idFiltre = idFiltre;
  }
  public virtual TypeImpression getTypeImpression() {
    return this.typeImpression;
  }
  public virtual void setTypeImpression(TypeImpression typeImpression) {
    this.typeImpression = typeImpression;
  }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace reporting
{
    public class ReportingUtils
    {
  private JasperPrint jasperPrint = null;
  public virtual void PDF(string reportPath, List<object> dataSource, Dictionary<object, object> param, Stream @out) {
    this.jasperPrint = fillReport(reportPath, dataSource, param);
    exportReport(this.jasperPrint, ReportType.PDF, @out);
  }
  public virtual void DOCX(string reportPath, List<object> dataSource, Dictionary<object, object> param, Stream @out) {
    this.jasperPrint = fillReport(reportPath, dataSource, param);
    exportReport(this.jasperPrint, ReportType.DOCX, @out);
  }
  public virtual void XLSX(string reportPath, List<object> dataSource, Dictionary<object, object> param, Stream @out) {
    this.jasperPrint = fillReport(reportPath, dataSource, param);
    exportReport(this.jasperPrint, ReportType.XLSX, @out);
  }
  public virtual void ODT(string reportPath, List<object> dataSource, Dictionary<object, object> param, Stream @out) {
    this.jasperPrint = fillReport(reportPath, dataSource, param);
    exportReport(this.jasperPrint, ReportType.ODT, @out);
  }
  public virtual void PPT(string reportPath, List<object> dataSource, Dictionary<object, object> param, Stream @out) {
    this.jasperPrint = fillReport(reportPath, dataSource, param);
    exportReport(this.jasperPrint, ReportType.PPT, @out);
  }
  public virtual void export(string reportPath, List<object> dataSource, Dictionary<object, object> param, Stream @out, ReportType reportType) {
    this.jasperPrint = fillReport(reportPath, dataSource, param);
    exportReport(this.jasperPrint, reportType, @out);
  }
  public virtual void export(string reportPath, List<object> dataSource, Dictionary<object, object> param, Stream @out, int pageIndex) {
    this.jasperPrint = fillReport(reportPath, dataSource, param);
    exportReportSpecPageStart(this.jasperPrint, @out, pageIndex);
  }
  public virtual JasperPrint fillReport(string reportPath, List<object> dataSource, Dictionary<object, object> param) {
    if (dataSource == null || dataSource.isEmpty()) {
      return JasperFillManager.fillReport(reportPath, param, (JRDataSource)new JREmptyDataSource());
    }
    JRBeanCollectionDataSource beanCollectionDataSource = new JRBeanCollectionDataSource(dataSource);
    return JasperFillManager.fillReport(reportPath, param, (JRDataSource)beanCollectionDataSource);
  }
  public virtual void exportReport(JasperPrint jasperPrint, ReportType reporType, Stream @out) {
    try {
      JRPdfExporter jRPdfExporter;
      JRDocxExporter jRDocxExporter;
      JRXlsxExporter jRXlsxExporter;
      JRPptxExporter jRPptxExporter;
      JROdtExporter jROdtExporter;
      SimplePdfReportConfiguration simplePdfReportConfiguration;
      SimpleDocxReportConfiguration configurationDocx;
      SimpleXlsxReportConfiguration configurationXLS;
      SimplePptxReportConfiguration configurationPpt;
      SimpleOdtReportConfiguration simpleOdtReportConfiguration;
      Exporter jRExporter = null;
      // JD-GUI avait eclate la variable unique "jRExporter" par type (le code affiche ne compile pas en Java) :
      // chaque cas affecte l'exporteur choisi a jRExporter, utilise apres le switch.
      switch (reporType) {
        case ReportType.PDF:
          jRPdfExporter = new JRPdfExporter();
          jRExporter = jRPdfExporter;
          simplePdfReportConfiguration = new SimplePdfReportConfiguration();
          jRPdfExporter.setConfiguration((ReportExportConfiguration)simplePdfReportConfiguration);
          break;
        case ReportType.DOCX:
          jRDocxExporter = new JRDocxExporter();
          jRExporter = jRDocxExporter;
          configurationDocx = new SimpleDocxReportConfiguration();
          break;
        case ReportType.XLSX:
          jRXlsxExporter = new JRXlsxExporter();
          jRExporter = jRXlsxExporter;
          configurationXLS = new SimpleXlsxReportConfiguration();
          configurationXLS.setDetectCellType(JBoolean.valueOf(true));
          configurationXLS.setCollapseRowSpan(JBoolean.valueOf(false));
          jRXlsxExporter.setConfiguration((ReportExportConfiguration)configurationXLS);
          break;
        case ReportType.PPT:
          jRPptxExporter = new JRPptxExporter();
          jRExporter = jRPptxExporter;
          configurationPpt = new SimplePptxReportConfiguration();
          break;
        case ReportType.ODT:
          jROdtExporter = new JROdtExporter();
          jRExporter = jROdtExporter;
          simpleOdtReportConfiguration = new SimpleOdtReportConfiguration();
          break;
      }
      jRExporter.setExporterInput((ExporterInput)new SimpleExporterInput(jasperPrint));
      jRExporter.setExporterOutput((ExporterOutput)new SimpleOutputStreamExporterOutput(@out));
      jRExporter.exportReport();
    }
    catch (JRException jreException) {
      jreException.printStackTrace();
      throw jreException;
    }
    catch (Exception e) {
      e.printStackTrace();
      throw;
    }
  }
  public virtual void exportReportSpecPageStart(JasperPrint jasperPrint, Stream @out, int pageStart) {
    try {
      JRPdfExporter jRPdfExporter = new JRPdfExporter();
      SimplePdfReportConfiguration configuration = new SimplePdfReportConfiguration();
      configuration.setStartPageIndex(Integer.valueOf(pageStart));
      jRPdfExporter.setConfiguration((ReportExportConfiguration)configuration);
      jRPdfExporter.setExporterInput((ExporterInput)new SimpleExporterInput(jasperPrint));
      jRPdfExporter.setExporterOutput((ExporterOutput)new SimpleOutputStreamExporterOutput(@out));
      jRPdfExporter.exportReport();
    } catch (JRException jreException) {
      jreException.printStackTrace();
      throw jreException;
    }
    catch (Exception e) {
      e.printStackTrace();
      throw;
    }
  }
  public enum ReportType { PDF, DOCX, XLSX, ODT, PPT, XLS }
  private string setName(ReportType reportType) {
    return null;
  }
    }
}

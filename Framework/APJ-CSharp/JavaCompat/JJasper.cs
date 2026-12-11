using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace JavaCompat
{
    /// <summary>
    /// Moteur de rapports remplacant JasperReports (bibliotheque Java sans equivalent .NET direct).
    /// L'application hote enregistre une implementation via JasperEngine.setEngine(...) ;
    /// par defaut toute operation leve NotSupportedException (choix "le plus sur" : aucun rendu silencieux faux).
    /// </summary>
    public interface IJasperEngine
    {
        /// <summary>JasperFillManager.fillReport(fichier .jasper, parametres, source de donnees).</summary>
        JasperPrint fillReport(string reportPath, IDictionary<string, object> parameters, JRDataSource dataSource);

        /// <summary>Export du rapport rempli : format = pdf, xlsx, docx, pptx, odt.</summary>
        void exportReport(JasperPrint print, string format, ReportExportConfiguration configuration, Stream output);
    }

    public static class JasperEngine
    {
        private static IJasperEngine engine = new MoteurNonDisponible();
        public static IJasperEngine getEngine() { return engine; }
        public static void setEngine(IJasperEngine e) { engine = e ?? new MoteurNonDisponible(); }

        private sealed class MoteurNonDisponible : IJasperEngine
        {
            private const string MSG = "JasperReports n'est pas disponible en .NET : enregistrez une implementation IJasperEngine avec JasperEngine.setEngine(...).";
            public JasperPrint fillReport(string reportPath, IDictionary<string, object> parameters, JRDataSource dataSource) { throw new NotSupportedException(MSG); }
            public void exportReport(JasperPrint print, string format, ReportExportConfiguration configuration, Stream output) { throw new NotSupportedException(MSG); }
        }
    }

    /// <summary>net.sf.jasperreports.engine.JRException</summary>
    public class JRException : Exception
    {
        public JRException(string message) : base(message) { }
        public JRException(string message, Exception cause) : base(message, cause) { }
        public JRException(Exception cause) : base(cause?.Message, cause) { }
    }

    /// <summary>net.sf.jasperreports.engine.JRPrintPage</summary>
    public class JRPrintPage
    {
        /// <summary>Contenu propre au moteur (page rendue).</summary>
        public object contenu;
        public JRPrintPage() { }
        public JRPrintPage(object contenu) { this.contenu = contenu; }
    }

    /// <summary>net.sf.jasperreports.engine.JasperPrint</summary>
    public class JasperPrint
    {
        private readonly List<JRPrintPage> pages = new List<JRPrintPage>();
        private string name;
        /// <summary>Objet natif du moteur enregistre (document rendu).</summary>
        public object natif;

        public virtual List<JRPrintPage> getPages() { return pages; }
        public virtual void addPage(JRPrintPage page) { pages.Add(page); }
        public virtual void addPage(int index, JRPrintPage page) { pages.Insert(index, page); }
        public virtual JRPrintPage removePage(int index) { JRPrintPage p = pages[index]; pages.RemoveAt(index); return p; }
        public virtual string getName() { return name; }
        public virtual void setName(string name) { this.name = name; }
    }

    /// <summary>net.sf.jasperreports.engine.JRDataSource</summary>
    public interface JRDataSource
    {
        bool next();
        object getFieldValue(string nomChamp);
    }

    /// <summary>net.sf.jasperreports.engine.JREmptyDataSource (un enregistrement vide par defaut).</summary>
    public class JREmptyDataSource : JRDataSource
    {
        private int restants;
        public JREmptyDataSource() : this(1) { }
        public JREmptyDataSource(int taille) { restants = taille; }
        public bool next() { return restants-- > 0; }
        public object getFieldValue(string nomChamp) { return null; }
    }

    /// <summary>net.sf.jasperreports.engine.data.JRBeanCollectionDataSource : valeurs lues par getXxx() sur chaque bean.</summary>
    public class JRBeanCollectionDataSource : JRDataSource
    {
        private readonly List<object> donnees;
        private int index = -1;

        public JRBeanCollectionDataSource(IEnumerable collection)
        {
            donnees = new List<object>();
            if (collection != null) foreach (object o in collection) donnees.Add(o);
        }

        public virtual ICollection<object> getData() { return donnees; }
        public int getRecordCount() { return donnees.Count; }
        public bool next() { return ++index < donnees.Count; }
        public void moveFirst() { index = -1; }

        public object getFieldValue(string nomChamp)
        {
            object bean = donnees[index];
            if (bean == null) return null;
            string m = "get" + char.ToUpperInvariant(nomChamp[0]) + nomChamp.Substring(1);
            var mi = bean.GetType().GetMethod(m, Type.EmptyTypes);
            if (mi != null) return mi.Invoke(bean, null);
            var fi = bean.GetType().GetField(nomChamp, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            return fi?.GetValue(bean);
        }
    }

    /// <summary>net.sf.jasperreports.engine.JasperFillManager</summary>
    public static class JasperFillManager
    {
        public static JasperPrint fillReport(string sourceFileName, IDictionary<string, object> parameters, JRDataSource dataSource)
        {
            return JasperEngine.getEngine().fillReport(sourceFileName, parameters, dataSource);
        }

        public static JasperPrint fillReport(string sourceFileName, IDictionary<object, object> parameters, JRDataSource dataSource)
        {
            var p = new Dictionary<string, object>();
            if (parameters != null) foreach (var kv in parameters) p[JString.valueOf(kv.Key)] = kv.Value;
            return fillReport(sourceFileName, p, dataSource);
        }
    }

    /// <summary>net.sf.jasperreports.engine.JasperExportManager</summary>
    public static class JasperExportManager
    {
        public static void exportReportToPdfStream(JasperPrint print, Stream output)
        {
            JasperEngine.getEngine().exportReport(print, "pdf", null, output);
        }

        public static byte[] exportReportToPdf(JasperPrint print)
        {
            using (var ms = new MemoryStream()) { exportReportToPdfStream(print, ms); return ms.ToArray(); }
        }

        public static void exportReportToPdfFile(JasperPrint print, string destFileName)
        {
            using (var fs = new FileStream(destFileName, FileMode.Create)) exportReportToPdfStream(print, fs);
        }
    }

    // ---------- API d'export (net.sf.jasperreports.export) ----------
    public interface ExporterInput { }
    public interface ExporterOutput { }
    public interface ReportExportConfiguration { }

    public class SimpleExporterInput : ExporterInput
    {
        private readonly JasperPrint print;
        public SimpleExporterInput(JasperPrint print) { this.print = print; }
        public JasperPrint getJasperPrint() { return print; }
    }

    public class SimpleOutputStreamExporterOutput : ExporterOutput
    {
        private readonly Stream sortie;
        public SimpleOutputStreamExporterOutput(Stream sortie) { this.sortie = sortie; }
        public SimpleOutputStreamExporterOutput(string fichier) { this.sortie = new FileStream(fichier, FileMode.Create); }
        public Stream getOutputStream() { return sortie; }
    }

    /// <summary>Configuration commune : pages a exporter.</summary>
    public class SimpleReportExportConfiguration : ReportExportConfiguration
    {
        public int? startPageIndex;
        public int? endPageIndex;
        public int? pageIndex;
        public virtual void setStartPageIndex(int? i) { startPageIndex = i; }
        public virtual void setEndPageIndex(int? i) { endPageIndex = i; }
        public virtual void setPageIndex(int? i) { pageIndex = i; }
        public virtual int? getStartPageIndex() { return startPageIndex; }
        public virtual int? getEndPageIndex() { return endPageIndex; }
        public virtual int? getPageIndex() { return pageIndex; }
    }

    public class SimplePdfReportConfiguration : SimpleReportExportConfiguration { }
    public class SimpleDocxReportConfiguration : SimpleReportExportConfiguration { }
    public class SimplePptxReportConfiguration : SimpleReportExportConfiguration { }
    public class SimpleOdtReportConfiguration : SimpleReportExportConfiguration { }

    public class SimpleXlsxReportConfiguration : SimpleReportExportConfiguration
    {
        public bool? collapseRowSpan;
        public bool? detectCellType;
        public bool? onePagePerSheet;
        public bool? removeEmptySpaceBetweenRows;
        public bool? whitePageBackground;
        public virtual void setCollapseRowSpan(bool? b) { collapseRowSpan = b; }
        public virtual void setDetectCellType(bool? b) { detectCellType = b; }
        public virtual void setOnePagePerSheet(bool? b) { onePagePerSheet = b; }
        public virtual void setRemoveEmptySpaceBetweenRows(bool? b) { removeEmptySpaceBetweenRows = b; }
        public virtual void setWhitePageBackground(bool? b) { whitePageBackground = b; }
    }

    /// <summary>net.sf.jasperreports.export.Exporter</summary>
    public interface Exporter
    {
        void setExporterInput(ExporterInput input);
        void setExporterOutput(ExporterOutput output);
        void setConfiguration(ReportExportConfiguration configuration);
        void exportReport();
    }

    /// <summary>Base des exporteurs : delegue au moteur enregistre.</summary>
    public abstract class JRAbstractExporter : Exporter
    {
        protected ExporterInput entree;
        protected ExporterOutput sortie;
        protected ReportExportConfiguration configuration;
        protected abstract string format();

        public virtual void setExporterInput(ExporterInput input) { entree = input; }
        public virtual void setExporterOutput(ExporterOutput output) { sortie = output; }
        public virtual void setConfiguration(ReportExportConfiguration c) { configuration = c; }

        public virtual void exportReport()
        {
            JasperPrint print = (entree as SimpleExporterInput)?.getJasperPrint();
            Stream s = (sortie as SimpleOutputStreamExporterOutput)?.getOutputStream();
            if (print == null || s == null) throw new JRException("Entree ou sortie d'export non definie");
            JasperEngine.getEngine().exportReport(print, format(), configuration, s);
        }
    }

    public class JRPdfExporter : JRAbstractExporter { protected override string format() { return "pdf"; } }
    public class JRXlsxExporter : JRAbstractExporter { protected override string format() { return "xlsx"; } }
    public class JRDocxExporter : JRAbstractExporter { protected override string format() { return "docx"; } }
    public class JRPptxExporter : JRAbstractExporter { protected override string format() { return "pptx"; } }
    public class JROdtExporter : JRAbstractExporter { protected override string format() { return "odt"; } }
}

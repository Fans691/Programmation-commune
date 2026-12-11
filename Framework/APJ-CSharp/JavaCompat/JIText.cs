using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using JavaCompat;

namespace JavaCompat
{
    /// <summary>Methodes iText 5 (noms Java) sur iTextSharp (portage .NET d'iText).</summary>
    public static class JITextExtensions
    {
        public static void open(this Document d) { d.Open(); }
        public static void close(this Document d) { d.Close(); }
        public static bool add(this Document d, IElement e) { return d.Add(e); }
        public static bool newPage(this Document d) { return d.NewPage(); }
        public static bool setPageSize(this Document d, Rectangle r) { return d.SetPageSize(r); }
        public static Rectangle rotate(this Rectangle r) { return r.Rotate(); }

        /// <summary>HtmlWorker.parse(Reader) Java.</summary>
        public static void parse(this HtmlWorker w, Reader r) { w.Parse(r.Interne()); }
        public static void parse(this HtmlWorker w, TextReader r) { w.Parse(r); }
    }
}

namespace com.openhtmltopdf.pdfboxout
{
    /// <summary>
    /// PdfRendererBuilder (openhtmltopdf) : rendu HTML -> PDF realise ici avec iTextSharp (HtmlWorker),
    /// moteur HTML plus simple que celui d'openhtmltopdf (CSS avance non pris en charge).
    /// </summary>
    public class PdfRendererBuilder
    {
        private string html;
        private Stream sortie;

        public virtual PdfRendererBuilder withHtmlContent(string html, string baseUri) { this.html = html; return this; }
        public virtual PdfRendererBuilder toStream(Stream os) { sortie = os; return this; }
        public virtual PdfRendererBuilder useFastMode() { return this; }

        public virtual void run()
        {
            if (sortie == null) throw new IllegalStateException("Aucune sortie definie (toStream)");
            var document = new Document(PageSize.A4, 20f, 20f, 20f, 20f);
            PdfWriter writer = PdfWriter.GetInstance(document, sortie);
            writer.CloseStream = false;
            document.Open();
            var worker = new HtmlWorker(document);
            worker.Parse(new System.IO.StringReader(html ?? ""));
            document.Close();
        }
    }
}

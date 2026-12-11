using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using JavaCompat;

namespace org.krysalis.barcode4j.output.bitmap
{
    /// <summary>
    /// BitmapCanvasProvider (barcode4j) : image du code-barres ecrite dans le flux au finish()
    /// (format image/png, resolution en dpi).
    /// </summary>
    public class BitmapCanvasProvider
    {
        private readonly Stream sortie;
        private readonly string mime;
        internal readonly int dpi;
        internal Bitmap image;

        public BitmapCanvasProvider(Stream sortie, string mime, int dpi, int imageType, bool antiAlias, int orientation)
        {
            this.sortie = sortie;
            this.mime = mime;
            this.dpi = dpi;
        }

        public virtual void finish()
        {
            if (image == null) return;
            ImageFormat f = (mime ?? "").ToLowerInvariant().Contains("jpeg") ? ImageFormat.Jpeg : ImageFormat.Png;
            image.Save(sortie, f);
            sortie.Flush();
        }
    }
}

namespace org.krysalis.barcode4j.impl.code128
{
    using org.krysalis.barcode4j.output.bitmap;

    /// <summary>
    /// Code128Bean (barcode4j) sur ZXing.Net (Code128Writer) : largeur de module et hauteur de barre en mm,
    /// zone de silence (10 modules de chaque cote, comme barcode4j), taille de police du texte (0 = pas de texte).
    /// </summary>
    public class Code128Bean
    {
        private double moduleWidth = 0.21;   // mm (valeur par defaut barcode4j)
        private double barHeight = 15;        // mm
        private bool quietZone = true;
        private double fontSize = 2.8;        // mm

        public virtual void setModuleWidth(double mm) { moduleWidth = mm; }
        public virtual double getModuleWidth() { return moduleWidth; }
        public virtual void setBarHeight(double mm) { barHeight = mm; }
        public virtual double getBarHeight() { return barHeight; }
        public virtual void doQuietZone(bool b) { quietZone = b; }
        public virtual void setFontSize(double mm) { fontSize = mm; }

        private static int Px(double mm, int dpi) { return Math.Max(1, (int)Math.Round(mm * dpi / 25.4)); }

        public virtual void generateBarcode(BitmapCanvasProvider canvas, string message)
        {
            int dpi = canvas.dpi > 0 ? canvas.dpi : 300;
            var writer = new ZXing.OneD.Code128Writer();
            ZXing.Common.BitMatrix m = writer.encode(message ?? "", ZXing.BarcodeFormat.CODE_128, 0, 1);
            int module = Px(moduleWidth, dpi);
            int marge = quietZone ? 10 * module : 0;
            int hauteurBarre = Px(barHeight, dpi);
            int hauteurTexte = fontSize > 0 ? Px(fontSize, dpi) + 4 : 0;
            int largeur = m.Width * module + 2 * marge;
            var bmp = new Bitmap(largeur, hauteurBarre + hauteurTexte, PixelFormat.Format24bppRgb);
            using (var g = System.Drawing.Graphics.FromImage(bmp))
            {
                g.Clear(System.Drawing.Color.White);
                for (int x = 0; x < m.Width; x++)
                    if (m[x, 0]) g.FillRectangle(Brushes.Black, marge + x * module, 0, module, hauteurBarre);
                if (hauteurTexte > 0)
                    using (var f = new System.Drawing.Font(FontFamily.GenericSansSerif, Px(fontSize, dpi), GraphicsUnit.Pixel))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center };
                        g.DrawString(message, f, Brushes.Black, new RectangleF(0, hauteurBarre + 2, largeur, hauteurTexte), sf);
                    }
            }
            canvas.image = bmp;
        }
    }
}

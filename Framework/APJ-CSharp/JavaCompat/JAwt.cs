using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using SD = System.Drawing;

namespace JavaCompat
{
    /// <summary>java.awt.Color (sous-ensemble).</summary>
    public sealed class Color
    {
        public static readonly Color WHITE = new Color(255, 255, 255);
        public static readonly Color BLACK = new Color(0, 0, 0);
        public static readonly Color RED = new Color(255, 0, 0);
        public static readonly Color GREEN = new Color(0, 255, 0);
        public static readonly Color BLUE = new Color(0, 0, 255);
        public static readonly Color GRAY = new Color(128, 128, 128);
        public static readonly Color LIGHT_GRAY = new Color(192, 192, 192);
        public static readonly Color DARK_GRAY = new Color(64, 64, 64);
        public static readonly Color YELLOW = new Color(255, 255, 0);
        public static readonly Color ORANGE = new Color(255, 200, 0);
        public static readonly Color white = WHITE, black = BLACK, red = RED, green = GREEN, blue = BLUE;

        internal readonly SD.Color c;
        public Color(int r, int g, int b) : this(r, g, b, 255) { }
        public Color(int r, int g, int b, int a) { c = SD.Color.FromArgb(a, r, g, b); }
        public Color(int rgb) { c = SD.Color.FromArgb(255, (rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF); }
        public int getRed() { return c.R; }
        public int getGreen() { return c.G; }
        public int getBlue() { return c.B; }
        public int getAlpha() { return c.A; }
        public int getRGB() { return c.ToArgb(); }
    }

    /// <summary>java.awt.image.BufferedImage sur System.Drawing.Bitmap.</summary>
    public class BufferedImage : IDisposable
    {
        public const int TYPE_INT_RGB = 1;
        public const int TYPE_INT_ARGB = 2;
        public const int TYPE_BYTE_GRAY = 10;
        public const int TYPE_BYTE_BINARY = 12;

        internal readonly Bitmap bitmap;

        public BufferedImage(int largeur, int hauteur, int type)
        {
            bitmap = new Bitmap(Math.Max(1, largeur), Math.Max(1, hauteur), type == TYPE_INT_ARGB ? PixelFormat.Format32bppArgb : PixelFormat.Format24bppRgb);
        }

        internal BufferedImage(Bitmap b) { bitmap = b; }

        public virtual int getWidth() { return bitmap.Width; }
        public virtual int getHeight() { return bitmap.Height; }
        public virtual int getRGB(int x, int y) { return bitmap.GetPixel(x, y).ToArgb(); }
        public virtual void setRGB(int x, int y, int rgb) { bitmap.SetPixel(x, y, SD.Color.FromArgb(rgb | unchecked((int)0xFF000000))); }
        public virtual Graphics2D createGraphics() { return new Graphics2D(SD.Graphics.FromImage(bitmap)); }
        public virtual Graphics getGraphics() { return createGraphics(); }
        public void Dispose() { bitmap.Dispose(); }
    }

    /// <summary>java.awt.Font (nom, style, taille en points).</summary>
    public class Font
    {
        public const int PLAIN = 0;
        public const int BOLD = 1;
        public const int ITALIC = 2;
        private readonly string nom;
        private readonly int style;
        private readonly int taille;
        public Font(string nom, int style, int taille) { this.nom = nom; this.style = style; this.taille = taille; }
        public virtual string getName() { return nom; }
        public virtual int getStyle() { return style; }
        public virtual int getSize() { return taille; }
        internal SD.Font Creer()
        {
            FontStyle fs = FontStyle.Regular;
            if ((style & BOLD) != 0) fs |= FontStyle.Bold;
            if ((style & ITALIC) != 0) fs |= FontStyle.Italic;
            try { return new SD.Font(nom ?? "Arial", taille, fs, GraphicsUnit.Pixel); }
            catch (ArgumentException) { return new SD.Font(FontFamily.GenericSansSerif, taille, fs, GraphicsUnit.Pixel); }
        }
    }

    /// <summary>java.awt.FontMetrics (largeur de texte, ascendante, hauteur).</summary>
    public class FontMetrics
    {
        private readonly SD.Graphics g;
        private readonly Font font;
        internal FontMetrics(SD.Graphics g, Font font) { this.g = g; this.font = font; }
        public virtual Font getFont() { return font; }
        public virtual int stringWidth(string s)
        {
            using (var f = font.Creer())
                return (int)Math.Round(g.MeasureString(s ?? "", f, PointF.Empty, StringFormat.GenericTypographic).Width);
        }
        public virtual int getAscent()
        {
            using (var f = font.Creer())
                return (int)Math.Round(f.Size * f.FontFamily.GetCellAscent(f.Style) / f.FontFamily.GetEmHeight(f.Style));
        }
        public virtual int getDescent()
        {
            using (var f = font.Creer())
                return (int)Math.Round(f.Size * f.FontFamily.GetCellDescent(f.Style) / f.FontFamily.GetEmHeight(f.Style));
        }
        public virtual int getHeight()
        {
            using (var f = font.Creer())
                return (int)Math.Round(f.Size * f.FontFamily.GetLineSpacing(f.Style) / f.FontFamily.GetEmHeight(f.Style));
        }
    }

    /// <summary>java.awt.Graphics sur System.Drawing.Graphics.</summary>
    public class Graphics : IDisposable
    {
        internal readonly SD.Graphics g;
        private Color couleur = Color.BLACK;
        private Font police = new Font("Dialog", Font.PLAIN, 12);
        internal Graphics(SD.Graphics g) { this.g = g; }

        public virtual void setColor(Color c) { couleur = c; }
        public virtual Color getColor() { return couleur; }
        public virtual void setFont(Font f) { if (f != null) police = f; }
        public virtual Font getFont() { return police; }
        public virtual FontMetrics getFontMetrics() { return new FontMetrics(g, police); }
        public virtual FontMetrics getFontMetrics(Font f) { return new FontMetrics(g, f); }
        public virtual void fillRect(int x, int y, int l, int h) { if (g != null) using (var b = new SolidBrush(couleur.c)) g.FillRect(b, x, y, l, h); }
        public virtual void drawRect(int x, int y, int l, int h) { if (g != null) using (var p = new Pen(couleur.c)) g.DrawRectangle(p, x, y, l, h); }
        public virtual void clearRect(int x, int y, int l, int h) { if (g != null) using (var b = new SolidBrush(SD.Color.White)) g.FillRectangle(b, x, y, l, h); }
        public virtual void drawLine(int x1, int y1, int x2, int y2) { if (g != null) using (var p = new Pen(couleur.c)) g.DrawLine(p, x1, y1, x2, y2); }
        /// <summary>Java : y = ligne de base du texte (System.Drawing : y = haut du texte).</summary>
        public virtual void drawString(string s, int x, int y)
        {
            if (g == null) return;
            using (var b = new SolidBrush(couleur.c))
            using (var f = police.Creer())
            {
                float ascent = f.Size * f.FontFamily.GetCellAscent(f.Style) / f.FontFamily.GetEmHeight(f.Style);
                g.DrawString(s, f, b, x, y - ascent, StringFormat.GenericTypographic);
            }
        }
        public virtual bool drawImage(BufferedImage img, int x, int y, object observer) { if (g != null && img != null) g.DrawImage(img.bitmap, x, y); return true; }
        public virtual bool drawImage(BufferedImage img, int x, int y, int l, int h, object observer) { if (g != null && img != null) g.DrawImage(img.bitmap, x, y, l, h); return true; }
        public virtual void dispose() { g?.Dispose(); }
        public void Dispose() { dispose(); }
    }

    /// <summary>java.awt.Graphics2D</summary>
    public class Graphics2D : Graphics
    {
        internal Graphics2D(SD.Graphics g) : base(g) { }
    }

    internal static class SDGraphicsExtensions
    {
        public static void FillRect(this SD.Graphics g, Brush b, int x, int y, int l, int h) { g.FillRectangle(b, x, y, l, h); }
    }

    /// <summary>
    /// javax.swing.JPanel (sans affichage) : taille, couleur de fond et paint(Graphics),
    /// ce qui suffit aux classes qui dessinent un panneau dans une BufferedImage.
    /// </summary>
    public class JPanel
    {
        private int largeur, hauteur;
        private Color fond = new Color(238, 238, 238);

        public virtual void setSize(int l, int h) { largeur = l; hauteur = h; }
        public virtual int getWidth() { return largeur; }
        public virtual int getHeight() { return hauteur; }
        public virtual void setBackground(Color c) { fond = c; }
        public virtual Color getBackground() { return fond; }
        public virtual void repaint() { }

        /// <summary>Peint le fond (comme JComponent.paint qui appelle paintComponent).</summary>
        public virtual void paint(Graphics g)
        {
            Color c = g.getColor();
            g.setColor(fond);
            g.fillRect(0, 0, largeur, hauteur);
            g.setColor(c);
        }
    }

    /// <summary>javax.imageio.ImageIO</summary>
    public static class ImageIO
    {
        public static BufferedImage read(JFile f)
        {
            if (!File.Exists(f.getPath())) throw new IIOException("Can't read input file!");
            return new BufferedImage(new Bitmap(f.getPath()));
        }

        public static BufferedImage read(Stream s) { return new BufferedImage(new Bitmap(s)); }

        public static bool write(BufferedImage img, string format, JFile f)
        {
            img.bitmap.Save(f.getPath(), Format(format));
            return true;
        }

        public static bool write(BufferedImage img, string format, Stream s)
        {
            img.bitmap.Save(s, Format(format));
            return true;
        }

        private static ImageFormat Format(string f)
        {
            switch ((f ?? "png").ToLowerInvariant())
            {
                case "jpg": case "jpeg": return ImageFormat.Jpeg;
                case "gif": return ImageFormat.Gif;
                case "bmp": return ImageFormat.Bmp;
                default: return ImageFormat.Png;
            }
        }
    }

    /// <summary>javax.imageio.IIOException</summary>
    public class IIOException : IOException
    {
        public IIOException(string message) : base(message) { }
    }

    /// <summary>Methodes Java de com.google.zxing.common.BitMatrix sur ZXing.Common.BitMatrix (ZXing.Net).</summary>
    public static class JZXingExtensions
    {
        public static int getWidth(this ZXing.Common.BitMatrix m) { return m.Width; }
        public static int getHeight(this ZXing.Common.BitMatrix m) { return m.Height; }
        public static bool get(this ZXing.Common.BitMatrix m, int x, int y) { return m[x, y]; }
    }
}

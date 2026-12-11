using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace JavaCompat
{
    /// <summary>
    /// java.io sur System.IO : InputStream/OutputStream Java sont des System.IO.Stream (le convertisseur
    /// remplace ces types par Stream) ; ces extensions donnent les methodes Java (read, write, close...).
    /// </summary>
    public static class JStreamExtensions
    {
        /// <summary>InputStream.read() : un octet (0..255) ou -1 en fin de flux.</summary>
        public static int read(this Stream s) { return s.ReadByte(); }

        /// <summary>InputStream.read(byte[]) : nombre d'octets lus ou -1 en fin de flux.</summary>
        public static int read(this Stream s, byte[] b) { return read(s, b, 0, b.Length); }

        public static int read(this Stream s, byte[] b, int off, int len)
        {
            if (len == 0) return 0;
            int n = s.Read(b, off, len);
            return n == 0 ? -1 : n;
        }

        public static byte[] readAllBytes(this Stream s)
        {
            using (var ms = new MemoryStream()) { s.CopyTo(ms); return ms.ToArray(); }
        }

        public static long transferTo(this Stream s, Stream o) { long avant = o.CanSeek ? o.Position : 0; s.CopyTo(o); return o.CanSeek ? o.Position - avant : 0; }

        public static int available(this Stream s)
        {
            try { return s.CanSeek ? (int)Math.Max(0, s.Length - s.Position) : 0; } catch (NotSupportedException) { return 0; }
        }

        public static long skip(this Stream s, long n) { if (s.CanSeek) { long r = Math.Min(n, s.Length - s.Position); s.Position += r; return r; } long k = 0; while (k < n && s.ReadByte() >= 0) k++; return k; }

        /// <summary>OutputStream.write(int) : ecrit l'octet de poids faible.</summary>
        public static void write(this Stream s, int b) { s.WriteByte((byte)b); }
        public static void write(this Stream s, byte[] b) { s.Write(b, 0, b.Length); }
        public static void write(this Stream s, byte[] b, int off, int len) { s.Write(b, off, len); }
        public static void write(this Stream s, sbyte[] b) { s.Write((byte[])(Array)b, 0, b.Length); }
        public static void flush(this Stream s) { s.Flush(); }
        public static void close(this Stream s) { s.Dispose(); }
    }

    /// <summary>java.io.FileInputStream</summary>
    public class FileInputStream : FileStream
    {
        public FileInputStream(string nom) : base(Verifier(nom), FileMode.Open, FileAccess.Read, FileShare.ReadWrite) { }
        public FileInputStream(JFile f) : this(f.getPath()) { }

        private static string Verifier(string nom)
        {
            if (nom == null) throw new NullReferenceException();
            if (!File.Exists(nom)) throw new FileNotFoundException(nom + " (Le fichier spécifié est introuvable)");
            return nom;
        }
    }

    /// <summary>java.io.FileOutputStream</summary>
    public class FileOutputStream : FileStream
    {
        public FileOutputStream(string nom) : base(nom, FileMode.Create, FileAccess.Write) { }
        public FileOutputStream(string nom, bool append) : base(nom, append ? FileMode.Append : FileMode.Create, FileAccess.Write) { }
        public FileOutputStream(JFile f) : this(f.getPath()) { }
        public FileOutputStream(JFile f, bool append) : this(f.getPath(), append) { }
    }

    /// <summary>java.io.ByteArrayOutputStream</summary>
    public class ByteArrayOutputStream : MemoryStream
    {
        public ByteArrayOutputStream() { }
        public ByteArrayOutputStream(int taille) : base(taille) { }
        public byte[] toByteArray() { return ToArray(); }
        public int size() { return (int)Length; }
        public void reset() { SetLength(0); }
        public void writeTo(Stream o) { WriteTo(o); }
        public string toString() { return Encoding.UTF8.GetString(ToArray()); }
        public string toString(string charset) { return JCharset.forName(charset).GetString(ToArray()); }
        public override string ToString() { return toString(); }
    }

    /// <summary>java.io.ByteArrayInputStream</summary>
    public class ByteArrayInputStream : MemoryStream
    {
        public ByteArrayInputStream(byte[] b) : base(b, false) { }
        public ByteArrayInputStream(sbyte[] b) : base((byte[])(Array)b, false) { }
        public ByteArrayInputStream(byte[] b, int off, int len) : base(b, off, len, false) { }
    }

    /// <summary>java.io.Reader (base des lecteurs de caracteres).</summary>
    public abstract class Reader : IDisposable
    {
        protected TextReader interne;
        protected Reader() { }
        protected Reader(TextReader r) { interne = r; }
        public virtual int read() { return interne.Read(); }
        public virtual int read(char[] buf) { return read(buf, 0, buf.Length); }
        public virtual int read(char[] buf, int off, int len) { int n = interne.Read(buf, off, len); return n == 0 && len > 0 ? -1 : n; }
        public virtual bool ready() { return interne.Peek() >= 0; }
        public virtual void close() { interne?.Dispose(); }
        public void Dispose() { close(); }
        internal TextReader Interne() { return interne; }
        /// <summary>Un Reader Java est utilisable la ou le framework attend un TextReader .NET.</summary>
        public static implicit operator TextReader(Reader r) { return r == null ? null : r.Interne(); }
    }

    /// <summary>java.io.InputStreamReader</summary>
    public class InputStreamReader : Reader
    {
        public InputStreamReader(Stream s) : base(new StreamReader(s, new UTF8Encoding(false))) { }
        public InputStreamReader(Stream s, string charset) : base(new StreamReader(s, JCharset.forName(charset))) { }
        public InputStreamReader(Stream s, Encoding charset) : base(new StreamReader(s, charset)) { }
    }

    /// <summary>java.io.FileReader</summary>
    public class FileReader : Reader
    {
        public FileReader(string nom) : base(new StreamReader(new FileInputStream(nom), new UTF8Encoding(false))) { }
        public FileReader(JFile f) : this(f.getPath()) { }
    }

    /// <summary>java.io.StringReader</summary>
    public class StringReader : Reader
    {
        public StringReader(string s) : base(new System.IO.StringReader(s)) { }
    }

    /// <summary>java.io.BufferedReader</summary>
    public class BufferedReader : Reader
    {
        public BufferedReader(Reader r) : base(r.Interne()) { }
        public BufferedReader(Reader r, int taille) : base(r.Interne()) { }
        public BufferedReader(TextReader r) : base(r) { }
        public static implicit operator BufferedReader(TextReader r) { return r == null ? null : new BufferedReader(r); }
        public virtual string readLine() { return interne.ReadLine(); }
        public virtual IEnumerable<string> lines() { string l; while ((l = interne.ReadLine()) != null) yield return l; }
    }

    /// <summary>java.io.Writer</summary>
    public abstract class Writer : IDisposable
    {
        protected TextWriter interne;
        protected Writer(TextWriter w) { interne = w; }
        public virtual void write(string s) { interne.Write(s); }
        public virtual void write(int c) { interne.Write((char)c); }
        public virtual void write(char[] buf) { interne.Write(buf); }
        public virtual void write(char[] buf, int off, int len) { interne.Write(buf, off, len); }
        public virtual void write(string s, int off, int len) { interne.Write(s.Substring(off, len)); }
        public virtual Writer append(string s) { interne.Write(s); return this; }
        public virtual void flush() { interne.Flush(); }
        public virtual void close() { interne.Flush(); interne.Dispose(); }
        public void Dispose() { close(); }
        internal TextWriter Interne() { return interne; }
    }

    /// <summary>java.io.OutputStreamWriter</summary>
    public class OutputStreamWriter : Writer
    {
        public OutputStreamWriter(Stream s) : base(new StreamWriter(s, new UTF8Encoding(false))) { }
        public OutputStreamWriter(Stream s, string charset) : base(new StreamWriter(s, JCharset.forName(charset))) { }
        public OutputStreamWriter(Stream s, Encoding charset) : base(new StreamWriter(s, charset)) { }
    }

    /// <summary>java.io.FileWriter</summary>
    public class FileWriter : Writer
    {
        public FileWriter(string nom) : base(new StreamWriter(nom, false, new UTF8Encoding(false))) { }
        public FileWriter(string nom, bool append) : base(new StreamWriter(nom, append, new UTF8Encoding(false))) { }
        public FileWriter(JFile f) : this(f.getPath()) { }
        public FileWriter(JFile f, bool append) : this(f.getPath(), append) { }
    }

    /// <summary>java.io.BufferedWriter</summary>
    public class BufferedWriter : Writer
    {
        public BufferedWriter(Writer w) : base(w.Interne()) { }
        public BufferedWriter(Writer w, int taille) : base(w.Interne()) { }
        public virtual void newLine() { interne.Write(Environment.NewLine); }
    }

    /// <summary>java.io.StringWriter</summary>
    public class StringWriter : Writer
    {
        public StringWriter() : base(new System.IO.StringWriter()) { }
        public StringBuilder getBuffer() { return ((System.IO.StringWriter)interne).GetStringBuilder(); }
        public string toString() { return interne.ToString(); }
        public override string ToString() { return interne.ToString(); }
    }

    /// <summary>java.nio.charset.StandardCharsets</summary>
    public static class StandardCharsets
    {
        public static readonly Encoding UTF_8 = new UTF8Encoding(false);
        public static readonly Encoding ISO_8859_1 = Encoding.Latin1;
        public static readonly Encoding US_ASCII = Encoding.ASCII;
        public static readonly Encoding UTF_16 = Encoding.Unicode;
    }

    /// <summary>java.lang.ClassLoader : ressources recherchees comme Class.getResourceAsStream.</summary>
    public class ClassLoader
    {
        public static ClassLoader getSystemClassLoader() { return new ClassLoader(); }
        public static Stream getSystemResourceAsStream(string nom) { return new ClassLoader().getResourceAsStream(nom); }
        public virtual Stream getResourceAsStream(string nom) { return JClass.getResourceAsStream(nom.StartsWith("/") ? nom.Substring(1) : nom); }
        public virtual Type loadClass(string nom) { return JClass.forName(nom); }
        public virtual Uri getResource(string nom)
        {
            string chemin = Path.Combine(AppContext.BaseDirectory, nom.TrimStart('/'));
            return File.Exists(chemin) || Directory.Exists(chemin) ? new Uri(chemin) : null;
        }
    }

    /// <summary>java.lang.Thread (sous-ensemble utilise : currentThread, getContextClassLoader, sleep).</summary>
    public class JThread
    {
        private static readonly JThread courant = new JThread();
        public static JThread currentThread() { return courant; }
        public virtual ClassLoader getContextClassLoader() { return new ClassLoader(); }
        public static void sleep(long ms) { System.Threading.Thread.Sleep((int)ms); }
        public virtual string getName() { return System.Threading.Thread.CurrentThread.Name ?? "main"; }
        public virtual void interrupt() { }
    }

    /// <summary>java.util.logging.Level</summary>
    public sealed class Level
    {
        public static readonly Level SEVERE = new Level("SEVERE", 1000);
        public static readonly Level WARNING = new Level("WARNING", 900);
        public static readonly Level INFO = new Level("INFO", 800);
        public static readonly Level CONFIG = new Level("CONFIG", 700);
        public static readonly Level FINE = new Level("FINE", 500);
        public static readonly Level FINER = new Level("FINER", 400);
        public static readonly Level FINEST = new Level("FINEST", 300);
        public static readonly Level ALL = new Level("ALL", int.MinValue);
        public static readonly Level OFF = new Level("OFF", int.MaxValue);
        private readonly string nom;
        internal readonly int valeur;
        private Level(string nom, int valeur) { this.nom = nom; this.valeur = valeur; }
        public string getName() { return nom; }
        public int intValue() { return valeur; }
        public override string ToString() { return nom; }
    }

    /// <summary>java.util.logging.Logger : ecrit sur la sortie d'erreur (comme le ConsoleHandler par defaut).</summary>
    public class Logger
    {
        private readonly string nom;
        private Level niveau = Level.INFO;
        private Logger(string nom) { this.nom = nom; }
        public static Logger getLogger(string nom) { return new Logger(nom); }
        public virtual void setLevel(Level l) { niveau = l; }
        public virtual bool isLoggable(Level l) { return l.valeur >= niveau.valeur && niveau != Level.OFF; }
        public virtual void log(Level l, string msg) { if (isLoggable(l)) Console.Error.WriteLine(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " " + nom + "\n" + l + ": " + msg); }
        public virtual void log(Level l, string msg, Exception e) { log(l, msg); if (isLoggable(l) && e != null) e.printStackTrace(); }
        public virtual void log(Level l, string msg, object param) { log(l, msg == null ? null : msg.Replace("{0}", JString.valueOf(param))); }
        public virtual void severe(string msg) { log(Level.SEVERE, msg); }
        public virtual void warning(string msg) { log(Level.WARNING, msg); }
        public virtual void info(string msg) { log(Level.INFO, msg); }
        public virtual void fine(string msg) { log(Level.FINE, msg); }
        public virtual void config(string msg) { log(Level.CONFIG, msg); }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JavaCompat
{
    /// <summary>Operations terminales des Stream Java sur IEnumerable (apres conversion map/filter -> Select/Where).</summary>
    public static class JStreamLinq
    {
        /// <summary>collect(Collectors.joining(sep)) : chaque element via String.valueOf.</summary>
        public static string joining<T>(this IEnumerable<T> e, string sep) { return string.Join(sep, e.Select(x => JString.valueOf(x))); }
        public static string joining<T>(this IEnumerable<T> e, string sep, string prefixe, string suffixe) { return prefixe + joining(e, sep) + suffixe; }

        /// <summary>Iterable.forEach(action).</summary>
        public static void forEach<T>(this IEnumerable<T> e, Action<T> a) { foreach (T x in e.ToList()) a(x); }

        public static Dictionary<K, V> toMap<T, K, V>(this IEnumerable<T> e, Func<T, K> cle, Func<T, V> valeur)
        {
            var d = new Dictionary<K, V>();
            foreach (T x in e)
            {
                K k = cle(x);
                if (d.ContainsKey(k)) throw new IllegalStateException("Duplicate key " + JString.valueOf(k));
                d[k] = valeur(x);
            }
            return d;
        }
    }

    /// <summary>java.lang.NoClassDefFoundError</summary>
    public class NoClassDefFoundError : Exception
    {
        public NoClassDefFoundError() : base() { }
        public NoClassDefFoundError(string message) : base(message) { }
    }

    /// <summary>java.util.Objects</summary>
    public static class Objects
    {
        public static int hashCode(object o) { return o == null ? 0 : o.GetHashCode(); }
        public static int hash(params object[] valeurs) { return JArrays.hashCode(valeurs); }
        public static bool equals(object a, object b) { return a == b || (a != null && a.Equals(b)); }
        public static bool isNull(object o) { return o == null; }
        public static bool nonNull(object o) { return o != null; }
        public static T requireNonNull<T>(T o) { if (o == null) throw new NullReferenceException(); return o; }
        public static T requireNonNull<T>(T o, string message) { if (o == null) throw new NullReferenceException(message); return o; }
        public static string toString(object o) { return JString.valueOf(o); }
        public static string toString(object o, string defaut) { return o == null ? defaut : JString.valueOf(o); }
        public static T requireNonNullElse<T>(T o, T defaut) { return o != null ? o : defaut; }
    }

    /// <summary>java.util.Enumeration sur une collection .NET.</summary>
    public class JEnumeration<T>
    {
        private readonly IEnumerator<T> it;
        private bool aSuivant;
        public JEnumeration(IEnumerable<T> source) { it = (source ?? Enumerable.Empty<T>()).ToList().GetEnumerator(); aSuivant = it.MoveNext(); }
        public bool hasMoreElements() { return aSuivant; }
        public T nextElement()
        {
            if (!aSuivant) throw new NoSuchElementException();
            T v = it.Current;
            aSuivant = it.MoveNext();
            return v;
        }
    }

    /// <summary>new AbstractMap.SimpleEntry&lt;&gt;(cle, valeur) / Map.entry(cle, valeur).</summary>
    public static class JEntry
    {
        public static KeyValuePair<K, V> of<K, V>(K cle, V valeur) { return new KeyValuePair<K, V>(cle, valeur); }
    }

    /// <summary>java.util.Base64</summary>
    public static class Base64
    {
        public static Encoder getEncoder() { return new Encoder(false); }
        public static Encoder getUrlEncoder() { return new Encoder(true); }
        public static Encoder getMimeEncoder() { return new Encoder(false); }
        public static Decoder getDecoder() { return new Decoder(false); }
        public static Decoder getUrlDecoder() { return new Decoder(true); }
        public static Decoder getMimeDecoder() { return new Decoder(false); }

        public sealed class Encoder
        {
            private readonly bool url;
            internal Encoder(bool url) { this.url = url; }
            public string encodeToString(byte[] b) { string s = Convert.ToBase64String(b); return url ? s.Replace('+', '-').Replace('/', '_') : s; }
            public string encodeToString(sbyte[] b) { return encodeToString((byte[])(Array)b); }
            public byte[] encode(byte[] b) { return Encoding.ASCII.GetBytes(encodeToString(b)); }
        }

        public sealed class Decoder
        {
            private readonly bool url;
            internal Decoder(bool url) { this.url = url; }
            public byte[] decode(string s)
            {
                if (s == null) throw new NullReferenceException();
                string t = url ? s.Replace('-', '+').Replace('_', '/') : s;
                t = t.Replace("\r", "").Replace("\n", "");
                while (t.Length % 4 != 0) t += "=";
                try { return Convert.FromBase64String(t); }
                catch (FormatException e) { throw new IllegalArgumentException(e.Message); }
            }
            public byte[] decode(byte[] b) { return decode(Encoding.ASCII.GetString(b)); }
        }
    }

    /// <summary>java.util.BitSet</summary>
    public class BitSet
    {
        private readonly List<bool> bits;
        public BitSet() { bits = new List<bool>(); }
        public BitSet(int taille) { bits = new List<bool>(taille); }
        private void Assurer(int i) { while (bits.Count <= i) bits.Add(false); }
        public void set(int i) { set(i, true); }
        public void set(int i, bool v) { if (i < 0) throw new IndexOutOfBoundsException("bitIndex < 0: " + i); Assurer(i); bits[i] = v; }
        public void clear(int i) { if (i < bits.Count) bits[i] = false; }
        public void clear() { bits.Clear(); }
        public bool get(int i) { if (i < 0) throw new IndexOutOfBoundsException("bitIndex < 0: " + i); return i < bits.Count && bits[i]; }
        /// <summary>Indice du bit a 1 le plus haut + 1.</summary>
        public int length() { for (int i = bits.Count - 1; i >= 0; i--) if (bits[i]) return i + 1; return 0; }
        public int size() { return Math.Max(64, (bits.Capacity + 63) / 64 * 64); }
        public int cardinality() { return bits.Count(b => b); }
        public bool isEmpty() { return length() == 0; }
        public void flip(int i) { Assurer(i); bits[i] = !bits[i]; }
    }

    /// <summary>java.awt.Image (marqueur).</summary>
    public class Image { }

    /// <summary>java.awt.Toolkit</summary>
    public class Toolkit
    {
        public static Toolkit getDefaultToolkit() { return new Toolkit(); }
        public virtual Image createImage(string fichier) { return new Image(); }
    }

    /// <summary>java.awt.AWTException</summary>
    public class AWTException : Exception
    {
        public AWTException(string message) : base(message) { }
    }

    /// <summary>
    /// java.awt.SystemTray : une application web .NET n'a pas de zone de notification ; comme Java en mode
    /// headless (serveur), getSystemTray() leve UnsupportedOperationException.
    /// </summary>
    public class SystemTray
    {
        public static bool isSupported() { return false; }
        public static SystemTray getSystemTray() { throw new UnsupportedOperationException("The system tray is not supported on the current platform."); }
        public virtual void add(TrayIcon t) { }
    }

    /// <summary>java.awt.TrayIcon</summary>
    public class TrayIcon
    {
        public enum MessageType { ERROR, WARNING, INFO, NONE }
        public TrayIcon(Image image, string tooltip) { }
        public virtual void setImageAutoSize(bool b) { }
        public virtual void setToolTip(string s) { }
        public virtual void displayMessage(string titre, string message, MessageType type) { }
    }
}

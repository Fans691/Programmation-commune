using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace JavaCompat
{
    /// <summary>
    /// Initialisation du module : Java formate les nombres de facon independante de la locale
    /// (Double.toString, concatenation...). On force donc la culture invariante pour que
    /// les requetes SQL et les chaines generees soient identiques a la version Java.
    /// </summary>
    internal static class ModuleInit
    {
        [ModuleInitializer]
        internal static void Init()
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            try { Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); } catch { }
        }
    }

    /// <summary>Cache des expressions regulieres (Pattern.compile).</summary>
    public static class JRegex
    {
        private static readonly ConcurrentDictionary<string, Regex> cache = new ConcurrentDictionary<string, Regex>();
        public static Regex Get(string regex)
        {
            return cache.GetOrAdd(regex, r => new Regex(ConvertPattern(r), RegexOptions.CultureInvariant));
        }

        /// <summary>
        /// Convertit une expression reguliere Java en .NET : \Q...\E (Pattern.quote) et classes POSIX
        /// \p{Digit}, \p{Alpha}... (ASCII en Java) qui n'existent pas en .NET.
        /// </summary>
        public static string ConvertPattern(string p)
        {
            if (p == null) throw new NullReferenceException();
            if (p.IndexOf("\\Q", StringComparison.Ordinal) < 0 && p.IndexOf("\\p{", StringComparison.Ordinal) < 0 && p.IndexOf("\\P{", StringComparison.Ordinal) < 0) return p;
            var sb = new StringBuilder();
            int depth = 0;
            for (int i = 0; i < p.Length; i++)
            {
                char c = p[i];
                if (c == '\\' && i + 1 < p.Length)
                {
                    char n = p[i + 1];
                    if (n == 'Q')
                    {
                        int end = p.IndexOf("\\E", i + 2, StringComparison.Ordinal);
                        string lit = (end < 0) ? p.Substring(i + 2) : p.Substring(i + 2, end - i - 2);
                        sb.Append(Regex.Escape(lit).Replace("]", "\\]").Replace("-", "\\-"));
                        i = (end < 0) ? p.Length : end + 1;
                        continue;
                    }
                    if ((n == 'p' || n == 'P') && i + 2 < p.Length && p[i + 2] == '{')
                    {
                        int close = p.IndexOf('}', i + 3);
                        if (close > 0)
                        {
                            string name = p.Substring(i + 3, close - i - 3);
                            string set = PosixSet(name);
                            if (set != null)
                            {
                                if (depth > 0) sb.Append(set);
                                else sb.Append(n == 'p' ? "[" : "[^").Append(set).Append(']');
                                i = close;
                                continue;
                            }
                        }
                    }
                    sb.Append(c).Append(n);
                    i++;
                    continue;
                }
                if (c == '[') depth++;
                else if (c == ']' && depth > 0) depth--;
                sb.Append(c);
            }
            return sb.ToString();
        }

        private static string PosixSet(string name)
        {
            switch (name)
            {
                case "Digit": return "0-9";
                case "Alpha": return "a-zA-Z";
                case "Alnum": return "a-zA-Z0-9";
                case "Upper": return "A-Z";
                case "Lower": return "a-z";
                case "XDigit": return "0-9a-fA-F";
                case "Space": return " \\t\\n\\x0B\\f\\r";
                case "Blank": return " \\t";
                case "Punct": return "!-/:-@\\[-`{-~";
                case "Graph": return "!-~";
                case "Print": return " -~";
                case "Cntrl": return "\\x00-\\x1F\\x7F";
                case "ASCII": return "\\x00-\\x7F";
                default: return null;
            }
        }

        /// <summary>Convertit une chaine de remplacement Java ($1, \$) en chaine .NET (${1}, $$).</summary>
        public static string ConvertReplacement(string replacement)
        {
            if (replacement == null) throw new NullReferenceException();
            var sb = new StringBuilder();
            for (int i = 0; i < replacement.Length; i++)
            {
                char c = replacement[i];
                if (c == '\\')
                {
                    i++;
                    if (i >= replacement.Length) throw new ArgumentException("character to be escaped is missing");
                    char e = replacement[i];
                    if (e == '$') sb.Append("$$"); else sb.Append(e);
                }
                else if (c == '$')
                {
                    i++;
                    if (i >= replacement.Length) throw new ArgumentException("Illegal group reference: group index is missing");
                    if (replacement[i] == '{')
                    {
                        int end = replacement.IndexOf('}', i);
                        sb.Append("${").Append(replacement.Substring(i + 1, end - i - 1)).Append('}');
                        i = end;
                    }
                    else
                    {
                        int start = i;
                        while (i < replacement.Length && char.IsDigit(replacement[i])) i++;
                        if (start == i) throw new ArgumentException("Illegal group reference");
                        sb.Append("${").Append(replacement.Substring(start, i - start)).Append('}');
                        i--;
                    }
                }
                else sb.Append(c);
            }
            return sb.ToString();
        }
    }

    /// <summary>
    /// Methodes de java.lang.String avec la semantique Java exacte.
    /// </summary>
    public static class JString
    {
        // ------------------------------------------------------------------ valueOf
        /// <summary>obj.toString() Java : NullPointerException si null, sinon meme rendu que String.valueOf.</summary>
        public static string toStr(object o)
        {
            if (o == null) throw new NullReferenceException();
            return valueOf(o);
        }

        /// <summary>new String(...) Java : char[], byte[] (UTF-8 par defaut), String.</summary>
        public static string newString(char[] c) { if (c == null) throw new NullReferenceException(); return new string(c); }
        public static string newString(char[] c, int off, int len) { return new string(c, off, len); }
        public static string newString(byte[] b) { if (b == null) throw new NullReferenceException(); return Encoding.UTF8.GetString(b); }
        public static string newString(sbyte[] b) { return newString((byte[])(Array)b); }
        public static string newString(byte[] b, int off, int len) { return Encoding.UTF8.GetString(b, off, len); }
        public static string newString(byte[] b, string charset) { return JCharset.forName(charset).GetString(b); }
        public static string newString(byte[] b, Encoding charset) { return charset.GetString(b); }
        public static string newString(byte[] b, int off, int len, string charset) { return JCharset.forName(charset).GetString(b, off, len); }
        public static string newString(string s) { if (s == null) throw new NullReferenceException(); return new string(s.ToCharArray()); }
        public static string newString(StringBuilder sb) { return sb.ToString(); }
        public static string newString() { return ""; }

        public static string valueOf(object o)
        {
            if (o == null) return "null";
            switch (o)
            {
                case string s: return s;
                case double d: return valueOf(d);
                case float f: return valueOf(f);
                case bool b: return valueOf(b);
                case char[] ca: return new string(ca);
                default: return o.ToString();
            }
        }
        public static string valueOf(string s) { return s ?? "null"; }
        public static string valueOf(char[] c) { return new string(c); }
        public static string valueOf(char[] c, int offset, int count) { return new string(c, offset, count); }
        public static string valueOf(char c) { return c.ToString(); }
        public static string valueOf(int i) { return i.ToString(CultureInfo.InvariantCulture); }
        public static string valueOf(long l) { return l.ToString(CultureInfo.InvariantCulture); }
        public static string valueOf(short l) { return l.ToString(CultureInfo.InvariantCulture); }
        public static string valueOf(byte l) { return ((sbyte)l).ToString(CultureInfo.InvariantCulture); }
        public static string valueOf(bool b) { return b ? "true" : "false"; }
        public static string valueOf(double d) { return JavaDoubleToString(d); }
        public static string valueOf(float f) { return JavaFloatToString(f); }
        public static string copyValueOf(char[] c) { return new string(c); }

        /// <summary>Reproduit Double.toString de Java (1.0, 1.5E10, 1.0E-4 ...).</summary>
        public static string JavaDoubleToString(double d)
        {
            if (double.IsNaN(d)) return "NaN";
            if (double.IsPositiveInfinity(d)) return "Infinity";
            if (double.IsNegativeInfinity(d)) return "-Infinity";
            if (d == 0) return (1 / d < 0) ? "-0.0" : "0.0";
            return FormatJava(d.ToString("R", CultureInfo.InvariantCulture), Math.Abs(d));
        }

        public static string JavaFloatToString(float f)
        {
            if (float.IsNaN(f)) return "NaN";
            if (float.IsPositiveInfinity(f)) return "Infinity";
            if (float.IsNegativeInfinity(f)) return "-Infinity";
            if (f == 0) return (1 / f < 0) ? "-0.0" : "0.0";
            return FormatJava(f.ToString("R", CultureInfo.InvariantCulture), Math.Abs(f));
        }

        private static string FormatJava(string r, double abs)
        {
            bool neg = r.StartsWith("-");
            if (neg) r = r.Substring(1);
            // Decomposition en mantisse (chiffres) et exposant decimal
            string digits; int exp; // valeur = 0.digits * 10^exp
            int ePos = r.IndexOfAny(new[] { 'E', 'e' });
            string mant = ePos >= 0 ? r.Substring(0, ePos) : r;
            int e10 = ePos >= 0 ? int.Parse(r.Substring(ePos + 1), CultureInfo.InvariantCulture) : 0;
            int dot = mant.IndexOf('.');
            string intPart = dot >= 0 ? mant.Substring(0, dot) : mant;
            string fracPart = dot >= 0 ? mant.Substring(dot + 1) : "";
            digits = (intPart + fracPart);
            exp = intPart.Length + e10;
            // supprime les zeros de tete
            int lead = 0;
            while (lead < digits.Length - 1 && digits[lead] == '0') { lead++; exp--; }
            digits = digits.Substring(lead);
            digits = digits.TrimEnd('0');
            if (digits.Length == 0) digits = "0";
            var sb = new StringBuilder();
            if (neg) sb.Append('-');
            if (abs >= 1e-3 && abs < 1e7)
            {
                if (exp <= 0)
                {
                    sb.Append("0.");
                    sb.Append('0', -exp);
                    sb.Append(digits);
                }
                else if (exp >= digits.Length)
                {
                    sb.Append(digits);
                    sb.Append('0', exp - digits.Length);
                    sb.Append(".0");
                }
                else
                {
                    sb.Append(digits.Substring(0, exp));
                    sb.Append('.');
                    sb.Append(digits.Substring(exp));
                }
            }
            else
            {
                // notation scientifique Java : d.dddE<exp>
                sb.Append(digits[0]);
                sb.Append('.');
                sb.Append(digits.Length > 1 ? digits.Substring(1) : "0");
                sb.Append('E');
                sb.Append((exp - 1).ToString(CultureInfo.InvariantCulture));
            }
            return sb.ToString();
        }

        /// <summary>Concatenation a la Java : null => "null", double => "1.0", bool => "true".</summary>
        public static string str(object o) { return valueOf(o); }

        public static string join(string sep, IEnumerable<string> items) { return string.Join(sep, items); }
        public static string join(string sep, params string[] items) { return string.Join(sep, items); }

        public static string format(string fmt, params object[] args) { return JFormatter.format(fmt, args); }
        public static string format(CultureInfo loc, string fmt, params object[] args) { return JFormatter.format(loc, fmt, args); }

        // ------------------------------------------------------------------ extensions
        private static void Npe(string s) { if (s == null) throw new NullReferenceException(); }

        public static int length(this string s) { Npe(s); return s.Length; }
        public static bool isEmpty(this string s) { Npe(s); return s.Length == 0; }
        public static bool isBlank(this string s) { Npe(s); return s.Trim().Length == 0; }
        public static char charAt(this string s, int i)
        {
            Npe(s);
            if (i < 0 || i >= s.Length) throw new StringIndexOutOfBoundsException("index " + i + ", length " + s.Length);
            return s[i];
        }

        public static bool equals(this string s, object o) { Npe(s); return o is string os && string.Equals(s, os, StringComparison.Ordinal); }
        public static bool equalsIgnoreCase(this string s, string o)
        {
            Npe(s);
            if (o == null) return false;
            if (s.Length != o.Length) return false;
            return compareToIgnoreCase(s, o) == 0;
        }

        public static int compareTo(this string s, string o)
        {
            Npe(s); Npe(o);
            int lim = Math.Min(s.Length, o.Length);
            for (int k = 0; k < lim; k++)
            {
                char c1 = s[k], c2 = o[k];
                if (c1 != c2) return c1 - c2;
            }
            return s.Length - o.Length;
        }

        public static int compareToIgnoreCase(this string s, string o)
        {
            Npe(s); Npe(o);
            int n1 = s.Length, n2 = o.Length, min = Math.Min(n1, n2);
            for (int i = 0; i < min; i++)
            {
                char c1 = s[i], c2 = o[i];
                if (c1 != c2)
                {
                    c1 = char.ToUpperInvariant(c1); c2 = char.ToUpperInvariant(c2);
                    if (c1 != c2)
                    {
                        c1 = char.ToLowerInvariant(c1); c2 = char.ToLowerInvariant(c2);
                        if (c1 != c2) return c1 - c2;
                    }
                }
            }
            return n1 - n2;
        }

        public static string substring(this string s, int begin)
        {
            Npe(s);
            if (begin < 0 || begin > s.Length) throw new StringIndexOutOfBoundsException("begin " + begin + ", length " + s.Length);
            return s.Substring(begin);
        }
        public static string substring(this string s, int begin, int end)
        {
            Npe(s);
            if (begin < 0 || end > s.Length || begin > end)
                throw new StringIndexOutOfBoundsException("begin " + begin + ", end " + end + ", length " + s.Length);
            return s.Substring(begin, end - begin);
        }
        public static string subSequence(this string s, int begin, int end) { return substring(s, begin, end); }

        public static int indexOf(this string s, string str) { Npe(s); Npe(str); return s.IndexOf(str, StringComparison.Ordinal); }
        public static int indexOf(this string s, string str, int from)
        {
            Npe(s); Npe(str);
            if (from < 0) from = 0;
            if (from > s.Length) return str.Length == 0 ? s.Length : -1;
            return s.IndexOf(str, from, StringComparison.Ordinal);
        }
        public static int indexOf(this string s, char c) { Npe(s); return s.IndexOf(c); }
        public static int indexOf(this string s, char c, int from)
        {
            Npe(s);
            if (from < 0) from = 0;
            if (from >= s.Length) return -1;
            return s.IndexOf(c, from);
        }
        public static int lastIndexOf(this string s, string str) { Npe(s); Npe(str); return s.LastIndexOf(str, StringComparison.Ordinal); }
        public static int lastIndexOf(this string s, char c) { Npe(s); return s.LastIndexOf(c); }
        public static int lastIndexOf(this string s, string str, int from)
        {
            Npe(s); Npe(str);
            if (from < 0) return -1;
            int start = Math.Min(from, s.Length - str.Length);
            for (int i = start; i >= 0; i--)
                if (string.CompareOrdinal(s, i, str, 0, str.Length) == 0) return i;
            return -1;
        }

        public static bool contains(this string s, string str) { Npe(s); Npe(str); return s.Contains(str, StringComparison.Ordinal); }
        public static bool startsWith(this string s, string p) { Npe(s); Npe(p); return s.StartsWith(p, StringComparison.Ordinal); }
        public static bool startsWith(this string s, string p, int offset)
        {
            Npe(s); Npe(p);
            if (offset < 0 || offset > s.Length - p.Length) return false;
            return string.CompareOrdinal(s, offset, p, 0, p.Length) == 0;
        }
        public static bool endsWith(this string s, string p) { Npe(s); Npe(p); return s.EndsWith(p, StringComparison.Ordinal); }

        /// <summary>trim() Java : supprime les caracteres &lt;= ' ' (y compris '\0').</summary>
        public static string trim(this string s)
        {
            Npe(s);
            int len = s.Length, st = 0;
            while (st < len && s[st] <= ' ') st++;
            while (st < len && s[len - 1] <= ' ') len--;
            return (st > 0 || len < s.Length) ? s.Substring(st, len - st) : s;
        }
        public static string strip(this string s) { Npe(s); return s.Trim(); }

        public static string toLowerCase(this string s) { Npe(s); return s.ToLowerInvariant(); }
        public static string toUpperCase(this string s) { Npe(s); return s.ToUpperInvariant(); }
        public static string toLowerCase(this string s, CultureInfo c) { Npe(s); return s.ToLower(c ?? CultureInfo.InvariantCulture); }
        public static string toUpperCase(this string s, CultureInfo c) { Npe(s); return s.ToUpper(c ?? CultureInfo.InvariantCulture); }
        public static string toString(this string s) { Npe(s); return s; }
        /// <summary>obj.toString() sur un objet quelconque (meme rendu que String.valueOf, NullPointerException si null).</summary>
        public static string toString(this object o) { return toStr(o); }
        public static string intern(this string s) { Npe(s); return string.Intern(s); }

        public static string concat(this string s, string o) { Npe(s); Npe(o); return s + o; }

        public static string replace(this string s, char a, char b) { Npe(s); return s.Replace(a, b); }
        public static string replace(this string s, string target, string repl)
        {
            Npe(s); Npe(target); Npe(repl);
            if (target.Length == 0)
            {
                var sb = new StringBuilder();
                sb.Append(repl);
                foreach (char c in s) { sb.Append(c); sb.Append(repl); }
                return sb.ToString();
            }
            return s.Replace(target, repl, StringComparison.Ordinal);
        }
        public static string replaceAll(this string s, string regex, string repl)
        {
            Npe(s);
            return JRegex.Get(regex).Replace(s, JRegex.ConvertReplacement(repl));
        }
        public static string replaceFirst(this string s, string regex, string repl)
        {
            Npe(s);
            return JRegex.Get(regex).Replace(s, JRegex.ConvertReplacement(repl), 1);
        }
        public static bool matches(this string s, string regex)
        {
            Npe(s);
            return JRegex.Get("^(?:" + regex + ")\\z").IsMatch(s);
        }

        /// <summary>String.split(regex) Java : les chaines vides de fin sont supprimees.</summary>
        public static string[] split(this string s, string regex) { return split(s, regex, 0); }
        public static string[] split(this string s, string regex, int limit)
        {
            Npe(s);
            var list = new List<string>();
            int index = 0;
            bool matchLimited = limit > 0;
            Regex re = JRegex.Get(regex);
            Match m = re.Match(s);
            while (m.Success)
            {
                if (!matchLimited || list.Count < limit - 1)
                {
                    if (index == 0 && m.Index == 0 && m.Length == 0)
                    {
                        // un match de largeur nulle au debut ne produit pas de chaine vide
                        m = m.NextMatch();
                        continue;
                    }
                    list.Add(s.Substring(index, m.Index - index));
                    index = m.Index + m.Length;
                }
                else break;
                m = m.NextMatch();
            }
            if (index == 0) return new[] { s };
            list.Add(s.Substring(index));
            int resultSize = list.Count;
            if (limit == 0)
                while (resultSize > 0 && list[resultSize - 1].Length == 0) resultSize--;
            return list.GetRange(0, resultSize).ToArray();
        }

        public static char[] toCharArray(this string s) { Npe(s); return s.ToCharArray(); }
        public static byte[] getBytes(this string s) { Npe(s); return Encoding.UTF8.GetBytes(s); }
        public static byte[] getBytes(this string s, string charset) { Npe(s); return JCharset.forName(charset).GetBytes(s); }
        public static byte[] getBytes(this string s, Encoding charset) { Npe(s); return charset.GetBytes(s); }

        public static int hashCode(this string s)
        {
            Npe(s);
            int h = 0;
            foreach (char c in s) h = unchecked(31 * h + c);
            return h;
        }

        public static string repeat(this string s, int count)
        {
            Npe(s);
            var sb = new StringBuilder();
            for (int i = 0; i < count; i++) sb.Append(s);
            return sb.ToString();
        }

        public static int codePointAt(this string s, int i) { Npe(s); return char.ConvertToUtf32(s, i); }

        public static bool contentEquals(this string s, string o) { Npe(s); return string.Equals(s, o, StringComparison.Ordinal); }
        public static bool regionMatches(this string s, bool ignoreCase, int toffset, string other, int ooffset, int len)
        {
            if (toffset < 0 || ooffset < 0 || toffset > (long)s.Length - len || ooffset > (long)other.Length - len) return false;
            return string.Compare(s, toffset, other, ooffset, len, ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) == 0;
        }
    }

    /// <summary>Charset.forName / StandardCharsets</summary>
    public static class JCharset
    {
        public static Encoding forName(string name)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));
            string n = name.Trim().ToUpperInvariant();
            if (n == "UTF-8" || n == "UTF8") return new UTF8Encoding(false);
            if (n == "ISO-8859-1" || n == "ISO8859-1" || n == "LATIN1") return Encoding.Latin1;
            if (n == "US-ASCII" || n == "ASCII") return Encoding.ASCII;
            if (n == "UTF-16") return Encoding.BigEndianUnicode;
            return Encoding.GetEncoding(name);
        }
        public static readonly Encoding UTF_8 = new UTF8Encoding(false);
        public static readonly Encoding ISO_8859_1 = Encoding.Latin1;
    }

    /// <summary>Equivalents de java.lang.Character.</summary>
    public static class Character
    {
        public static bool isDigit(char c) { return char.IsDigit(c); }
        public static bool isLetter(char c) { return char.IsLetter(c); }
        public static bool isLetterOrDigit(char c) { return char.IsLetterOrDigit(c); }
        public static bool isWhitespace(char c)
        {
            // Java : espace unicode SAUF espaces insecables, plus \t \n \u000B \f \r \u001C-\u001F
            if (c == ' ' || c == ' ' || c == ' ') return false;
            if (c == '\t' || c == '\n' || c == '\u000B' || c == '\f' || c == '\r' || (c >= '\u001C' && c <= '\u001F')) return true;
            var cat = char.GetUnicodeCategory(c);
            return cat == UnicodeCategory.SpaceSeparator || cat == UnicodeCategory.LineSeparator || cat == UnicodeCategory.ParagraphSeparator;
        }
        public static bool isSpaceChar(char c)
        {
            var cat = char.GetUnicodeCategory(c);
            return cat == UnicodeCategory.SpaceSeparator || cat == UnicodeCategory.LineSeparator || cat == UnicodeCategory.ParagraphSeparator;
        }
        public static bool isUpperCase(char c) { return char.IsUpper(c); }
        public static bool isLowerCase(char c) { return char.IsLower(c); }
        public static char toUpperCase(char c) { return char.ToUpperInvariant(c); }
        public static char toLowerCase(char c) { return char.ToLowerInvariant(c); }
        public static string toString(char c) { return c.ToString(); }
        public static int getNumericValue(char c)
        {
            if (c >= '0' && c <= '9') return c - '0';
            if (c >= 'a' && c <= 'z') return c - 'a' + 10;
            if (c >= 'A' && c <= 'Z') return c - 'A' + 10;
            double v = char.GetNumericValue(c);
            return v < 0 ? -1 : (int)v;
        }
        public static char forDigit(int digit, int radix)
        {
            if (digit >= radix || digit < 0) return Character.MIN_VALUE;
            if (radix < 2 || radix > 36) return Character.MIN_VALUE;
            if (digit < 10) return (char)('0' + digit);
            return (char)('a' - 10 + digit);
        }
        public static int digit(char c, int radix)
        {
            int v = getNumericValue(c);
            return v >= 0 && v < radix ? v : -1;
        }
        public static bool isAlphabetic(int c) { return char.IsLetter((char)c); }
        public static char valueOf(char c) { return c; }
        public const char MIN_VALUE = '\u0000';
        public const char MAX_VALUE = '￿';
    }

    /// <summary>java.util.StringTokenizer</summary>
    public class StringTokenizer
    {
        private readonly string str;
        private readonly string delimiters;
        private readonly bool retDelims;
        private int currentPosition;
        private readonly int maxPosition;

        public StringTokenizer(string str) : this(str, " \t\n\r\f", false) { }
        public StringTokenizer(string str, string delim) : this(str, delim, false) { }
        public StringTokenizer(string str, string delim, bool returnDelims)
        {
            if (str == null) throw new NullReferenceException();
            this.str = str;
            this.delimiters = delim;
            this.retDelims = returnDelims;
            this.currentPosition = 0;
            this.maxPosition = str.Length;
        }

        private bool IsDelim(char c) { return delimiters != null && delimiters.IndexOf(c) >= 0; }

        private int SkipDelimiters(int startPos)
        {
            int position = startPos;
            while (!retDelims && position < maxPosition && IsDelim(str[position])) position++;
            return position;
        }

        private int ScanToken(int startPos)
        {
            int position = startPos;
            while (position < maxPosition && !IsDelim(str[position])) position++;
            if (retDelims && startPos == position && position < maxPosition && IsDelim(str[position])) position++;
            return position;
        }

        public bool hasMoreTokens() { return SkipDelimiters(currentPosition) < maxPosition; }
        public bool hasMoreElements() { return hasMoreTokens(); }

        public string nextToken()
        {
            currentPosition = SkipDelimiters(currentPosition);
            if (currentPosition >= maxPosition) throw new NoSuchElementException();
            int start = currentPosition;
            currentPosition = ScanToken(currentPosition);
            return str.Substring(start, currentPosition - start);
        }
        public object nextElement() { return nextToken(); }

        public int countTokens()
        {
            int count = 0;
            int currpos = currentPosition;
            while (currpos < maxPosition)
            {
                currpos = SkipDelimiters(currpos);
                if (currpos >= maxPosition) break;
                currpos = ScanToken(currpos);
                count++;
            }
            return count;
        }
    }

    /// <summary>
    /// String.format Java minimal (%s %d %f %.2f %n %%, largeurs et drapeaux simples).
    /// </summary>
    public static class JFormatter
    {
        private static readonly Regex spec = new Regex(@"%(\d+\$)?([-#+ 0,(]*)?(\d+)?(\.\d+)?([a-zA-Z%])");

        public static string format(string fmt, params object[] args) { return format(Locale.Default, fmt, args); }

        public static string format(CultureInfo loc, string fmt, params object[] args)
        {
            if (loc == null) loc = CultureInfo.InvariantCulture;
            int argIndex = 0;
            return spec.Replace(fmt, m =>
            {
                string conv = m.Groups[5].Value;
                if (conv == "%") return "%";
                if (conv == "n") return Environment.NewLine;
                object arg;
                if (m.Groups[1].Success) arg = args[int.Parse(m.Groups[1].Value.TrimEnd('$')) - 1];
                else arg = args[argIndex++];
                string flags = m.Groups[2].Value;
                int width = m.Groups[3].Success ? int.Parse(m.Groups[3].Value) : -1;
                int prec = m.Groups[4].Success ? int.Parse(m.Groups[4].Value.Substring(1)) : -1;
                string res;
                switch (conv)
                {
                    case "d":
                        {
                            long v = Convert.ToInt64(arg, CultureInfo.InvariantCulture);
                            res = flags.Contains(",") ? v.ToString("#,0", loc) : v.ToString(CultureInfo.InvariantCulture);
                            if (flags.Contains("+") && v >= 0) res = "+" + res;
                            break;
                        }
                    case "f":
                        {
                            double v = Convert.ToDouble(arg, CultureInfo.InvariantCulture);
                            int p = prec < 0 ? 6 : prec;
                            decimal dv;
                            try { dv = Math.Round((decimal)v, p, MidpointRounding.AwayFromZero); }
                            catch { dv = 0; }
                            res = flags.Contains(",") ? dv.ToString("#,0." + new string('0', p), loc) : dv.ToString("0." + new string('0', p), loc);
                            if (p == 0) res = res.TrimEnd('.');
                            if (flags.Contains("+") && v >= 0) res = "+" + res;
                            break;
                        }
                    case "e":
                    case "E":
                        {
                            double v = Convert.ToDouble(arg, CultureInfo.InvariantCulture);
                            int p = prec < 0 ? 6 : prec;
                            res = v.ToString((conv == "e" ? "0." + new string('0', p) + "e+00" : "0." + new string('0', p) + "E+00"), loc);
                            break;
                        }
                    case "x":
                    case "X":
                        {
                            long v = Convert.ToInt64(arg, CultureInfo.InvariantCulture);
                            res = conv == "x" ? v.ToString("x") : v.ToString("X");
                            break;
                        }
                    case "b":
                    case "B":
                        res = arg == null ? "false" : (arg is bool bb ? JString.valueOf(bb) : "true");
                        break;
                    case "c":
                        res = arg == null ? "null" : Convert.ToChar(arg).ToString();
                        break;
                    case "S":
                        res = JString.valueOf(arg).ToUpperInvariant();
                        if (prec >= 0 && res.Length > prec) res = res.Substring(0, prec);
                        break;
                    default:
                        res = JString.valueOf(arg);
                        if (prec >= 0 && res.Length > prec) res = res.Substring(0, prec);
                        break;
                }
                if (width > 0 && res.Length < width)
                {
                    if (flags.Contains("-")) res = res.PadRight(width);
                    else if (flags.Contains("0") && conv != "s") res = (res.StartsWith("-") ? "-" + res.Substring(1).PadLeft(width - 1, '0') : res.PadLeft(width, '0'));
                    else res = res.PadLeft(width);
                }
                return res;
            });
        }
    }
}

using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace JavaCompat
{
    /// <summary>java.lang.Integer</summary>
    public static class Integer
    {
        public const int MAX_VALUE = int.MaxValue;
        public const int MIN_VALUE = int.MinValue;

        public static int parseInt(string s)
        {
            if (s == null) throw new NumberFormatException("Cannot parse null string: null");
            if (s.Length == 0) throw NumberFormatException.forInputString(s);
            // Java n'accepte ni espaces ni separateurs : seulement [+-]?[0-9]+
            int i = 0;
            if (s[0] == '-' || s[0] == '+') { i = 1; if (s.Length == 1) throw NumberFormatException.forInputString(s); }
            for (; i < s.Length; i++) if (s[i] < '0' || s[i] > '9') throw NumberFormatException.forInputString(s);
            if (!int.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int r))
                throw NumberFormatException.forInputString(s);
            return r;
        }
        public static int parseInt(string s, int radix)
        {
            if (radix == 10) return parseInt(s);
            try { return Convert.ToInt32(s, radix); } catch { throw NumberFormatException.forInputString(s); }
        }
        public static int valueOf(string s) { return parseInt(s); }
        public static int valueOf(int i) { return i; }
        public static string toString(int i) { return i.ToString(CultureInfo.InvariantCulture); }
        public static string toHexString(int i) { return i.ToString("x"); }
        public static string toBinaryString(int i) { return Convert.ToString(i, 2); }
        public static int compare(int a, int b) { return a < b ? -1 : (a == b ? 0 : 1); }
        public static int max(int a, int b) { return Math.Max(a, b); }
        public static int min(int a, int b) { return Math.Min(a, b); }
        public static int sum(int a, int b) { return a + b; }
    }

    /// <summary>java.lang.Long</summary>
    public static class Long
    {
        public const long MAX_VALUE = long.MaxValue;
        public const long MIN_VALUE = long.MinValue;
        public static long parseLong(string s)
        {
            if (s == null) throw new NumberFormatException("Cannot parse null string: null");
            if (s.Length == 0) throw NumberFormatException.forInputString(s);
            int i = 0;
            if (s[0] == '-' || s[0] == '+') { i = 1; if (s.Length == 1) throw NumberFormatException.forInputString(s); }
            for (; i < s.Length; i++) if (s[i] < '0' || s[i] > '9') throw NumberFormatException.forInputString(s);
            if (!long.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long r))
                throw NumberFormatException.forInputString(s);
            return r;
        }
        public static long valueOf(string s) { return parseLong(s); }
        public static long valueOf(long l) { return l; }
        public static string toString(long l) { return l.ToString(CultureInfo.InvariantCulture); }
        public static int compare(long a, long b) { return a < b ? -1 : (a == b ? 0 : 1); }
    }

    /// <summary>java.lang.Short / Byte</summary>
    public static class Short
    {
        public static short parseShort(string s)
        {
            int v = Integer.parseInt(s);
            if (v < short.MinValue || v > short.MaxValue) throw new NumberFormatException("Value out of range. Value:\"" + s + "\" Radix:10");
            return (short)v;
        }
        public static short valueOf(string s) { return parseShort(s); }
    }

    public static class JByte
    {
        public static sbyte parseByte(string s)
        {
            int v = Integer.parseInt(s);
            if (v < sbyte.MinValue || v > sbyte.MaxValue) throw new NumberFormatException("Value out of range. Value:\"" + s + "\" Radix:10");
            return (sbyte)v;
        }
    }

    /// <summary>java.lang.Double</summary>
    public static class JDouble
    {
        public const double MAX_VALUE = double.MaxValue;
        public const double MIN_VALUE = double.Epsilon;
        public const double NaN = double.NaN;
        public const double POSITIVE_INFINITY = double.PositiveInfinity;
        public const double NEGATIVE_INFINITY = double.NegativeInfinity;

        private static readonly Regex javaFloat = new Regex(
            @"^[+-]?(NaN|Infinity|((\d+\.?\d*|\.\d+)([eE][+-]?\d+)?)|(0[xX][0-9a-fA-F]+(\.[0-9a-fA-F]*)?[pP][+-]?\d+))[fFdD]?$",
            RegexOptions.CultureInvariant);

        /// <summary>Double.parseDouble : accepte espaces de bord, suffixe d/f, NaN, Infinity.</summary>
        public static double parseDouble(string s)
        {
            if (s == null) throw new NullReferenceException();
            string t = s.trim();
            if (!javaFloat.IsMatch(t)) throw NumberFormatException.forInputString(s);
            if (t.EndsWith("d") || t.EndsWith("D") || t.EndsWith("f") || t.EndsWith("F"))
            {
                if (!t.EndsWith("Infinity") ) t = t.Substring(0, t.Length - 1);
            }
            if (t == "NaN" || t == "+NaN" || t == "-NaN") return double.NaN;
            if (t == "Infinity" || t == "+Infinity") return double.PositiveInfinity;
            if (t == "-Infinity") return double.NegativeInfinity;
            if (double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out double r)) return r;
            throw NumberFormatException.forInputString(s);
        }
        public static double valueOf(string s) { return parseDouble(s); }
        public static double valueOf(double d) { return d; }
        public static string toString(double d) { return JString.valueOf(d); }
        public static bool isNaN(double d) { return double.IsNaN(d); }
        public static bool isInfinite(double d) { return double.IsInfinity(d); }
        public static int compare(double a, double b) { return a.CompareTo(b); }
        public static double sum(double a, double b) { return a + b; }
        public static double max(double a, double b) { return Math.Max(a, b); }
        public static double min(double a, double b) { return Math.Min(a, b); }
        public static long doubleToLongBits(double d) { return BitConverter.DoubleToInt64Bits(d); }
    }

    /// <summary>java.lang.Float</summary>
    public static class JFloat
    {
        public static float parseFloat(string s) { return (float)JDouble.parseDouble(s); }
        public static float valueOf(string s) { return parseFloat(s); }
        public static float valueOf(float f) { return f; }
        public static int compare(float a, float b) { return a.CompareTo(b); }
        public static bool isNaN(float f) { return float.IsNaN(f); }
        public static string toString(float f) { return JString.valueOf(f); }
    }

    /// <summary>java.lang.Boolean</summary>
    public static class JBoolean
    {
        public static bool parseBoolean(string s) { return s != null && s.equalsIgnoreCase("true"); }
        public static bool valueOf(string s) { return parseBoolean(s); }
        public static bool valueOf(bool b) { return b; }
        public static readonly bool TRUE = true;
        public static readonly bool FALSE = false;
        public static int compare(bool a, bool b) { return a == b ? 0 : (a ? 1 : -1); }
        public static string toString(bool b) { return b ? "true" : "false"; }
    }

    /// <summary>java.lang.Math (fonctions qui different de System.Math)</summary>
    public static class JMath
    {
        /// <summary>Math.round(double) Java : floor(x + 0.5)</summary>
        public static long round(double d)
        {
            if (double.IsNaN(d)) return 0;
            return (long)Math.Floor(d + 0.5d);
        }
        public static int round(float f)
        {
            if (float.IsNaN(f)) return 0;
            return (int)Math.Floor(f + 0.5f);
        }
        public static double random() { return JRandom.Shared.NextDouble(); }
        public static double signum(double d) { return Math.Sign(d); }
        public static double rint(double d) { return Math.Round(d, MidpointRounding.ToEven); }
    }

    internal static class JRandom
    {
        public static readonly Random Shared = new Random();
    }

    /// <summary>
    /// Conversions de "cast" Java : (int) d tronque vers zero, NaN => 0, saturation aux bornes.
    /// </summary>
    public static class JCast
    {
        public static int toInt(double d)
        {
            if (double.IsNaN(d)) return 0;
            if (d >= int.MaxValue) return int.MaxValue;
            if (d <= int.MinValue) return int.MinValue;
            return (int)d;
        }
        public static long toLong(double d)
        {
            if (double.IsNaN(d)) return 0;
            if (d >= long.MaxValue) return long.MaxValue;
            if (d <= long.MinValue) return long.MinValue;
            return (long)d;
        }
    }
}

namespace JavaCompat
{
    /// <summary>Equivalent de "instanceof Number" / Number.doubleValue().</summary>
    public static class JNumbers
    {
        public static bool isNumber(object o)
        {
            return o is int || o is long || o is double || o is float || o is short || o is sbyte || o is byte || o is decimal || o is BigDecimal;
        }
        public static double doubleValue(object o)
        {
            if (o is BigDecimal bd) return bd.doubleValue();
            return System.Convert.ToDouble(o, System.Globalization.CultureInfo.InvariantCulture);
        }
        public static int intValue(object o)
        {
            if (o is double d) return JCast.toInt(d);
            if (o is float f) return JCast.toInt(f);
            if (o is BigDecimal bd) return bd.intValue();
            return (int)System.Convert.ToInt64(o, System.Globalization.CultureInfo.InvariantCulture);
        }
        public static float floatValue(object o) { return (float)doubleValue(o); }
        public static short shortValue(object o) { return (short)intValue(o); }
        public static long longValue(object o)
        {
            if (o is double d) return JCast.toLong(d);
            if (o is float f) return JCast.toLong(f);
            if (o is BigDecimal bd) return bd.longValue();
            return System.Convert.ToInt64(o, System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}

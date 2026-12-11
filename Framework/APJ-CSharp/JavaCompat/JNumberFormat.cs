using System;
using System.Globalization;
using System.Numerics;
using System.Text;

namespace JavaCompat
{
    /// <summary>java.math.RoundingMode</summary>
    public enum RoundingMode { UP, DOWN, CEILING, FLOOR, HALF_UP, HALF_DOWN, HALF_EVEN, UNNECESSARY }

    /// <summary>
    /// java.text.DecimalFormatSymbols avec les valeurs de Java 8
    /// (fr : separateur de milliers U+00A0, decimal ',').
    /// </summary>
    public class DecimalFormatSymbols
    {
        private char decimalSeparator = '.';
        private char groupingSeparator = ',';
        private char minusSign = '-';

        public DecimalFormatSymbols() : this(Locale.Default) { }

        public DecimalFormatSymbols(CultureInfo locale)
        {
            string lang = (locale ?? Locale.Default).TwoLetterISOLanguageName;
            string name = (locale ?? Locale.Default).Name;
            switch (lang)
            {
                case "fr":
                    decimalSeparator = ',';
                    groupingSeparator = name == "fr-CH" ? '\'' : ' ';
                    break;
                case "de":
                case "it":
                case "es":
                case "pt":
                case "nl":
                    decimalSeparator = ',';
                    groupingSeparator = name == "de-CH" ? '\'' : '.';
                    break;
                case "iv":
                    decimalSeparator = '.';
                    groupingSeparator = ',';
                    break;
                default:
                    decimalSeparator = '.';
                    groupingSeparator = ',';
                    break;
            }
        }

        public static DecimalFormatSymbols getInstance() { return new DecimalFormatSymbols(Locale.Default); }
        public static DecimalFormatSymbols getInstance(CultureInfo loc) { return new DecimalFormatSymbols(loc); }

        public char getDecimalSeparator() { return decimalSeparator; }
        public void setDecimalSeparator(char c) { decimalSeparator = c; }
        public char getGroupingSeparator() { return groupingSeparator; }
        public void setGroupingSeparator(char c) { groupingSeparator = c; }
        public char getMinusSign() { return minusSign; }
        public void setMinusSign(char c) { minusSign = c; }
        public char getMonetaryDecimalSeparator() { return decimalSeparator; }
        public object clone() { return MemberwiseClone(); }
    }

    /// <summary>java.text.NumberFormat</summary>
    public abstract class NumberFormat
    {
        public static NumberFormat getInstance() { return getInstance(Locale.Default); }
        public static NumberFormat getInstance(CultureInfo locale) { return new DecimalFormat("#,##0.###", new DecimalFormatSymbols(locale)); }
        public static NumberFormat getNumberInstance() { return getInstance(Locale.Default); }
        public static NumberFormat getNumberInstance(CultureInfo locale) { return getInstance(locale); }
        public static NumberFormat getIntegerInstance(CultureInfo locale)
        {
            var df = new DecimalFormat("#,##0", new DecimalFormatSymbols(locale));
            df.setRoundingMode(RoundingMode.HALF_EVEN);
            df.parseIntegerOnly = true;
            return df;
        }
        public static NumberFormat getPercentInstance(CultureInfo locale) { return new DecimalFormat("#,##0%", new DecimalFormatSymbols(locale)); }
        public static NumberFormat getCurrencyInstance(CultureInfo locale) { return new DecimalFormat("#,##0.00", new DecimalFormatSymbols(locale)); }

        public abstract string format(double number);
        public abstract string format(long number);
        public string format(object o)
        {
            switch (o)
            {
                case null: throw new IllegalArgumentException("Cannot format given Object as a Number");
                case int i: return format((long)i);
                case long l: return format(l);
                case short s: return format((long)s);
                case decimal m: return format((double)m);
                default: return format(Convert.ToDouble(o, CultureInfo.InvariantCulture));
            }
        }
        public abstract double parse(string source);

        public abstract void setMinimumFractionDigits(int n);
        public abstract void setMaximumFractionDigits(int n);
        public abstract void setMinimumIntegerDigits(int n);
        public abstract void setMaximumIntegerDigits(int n);
        public abstract int getMinimumFractionDigits();
        public abstract int getMaximumFractionDigits();
        public abstract void setGroupingUsed(bool b);
        public abstract bool isGroupingUsed();
        public abstract void setRoundingMode(RoundingMode m);
        internal bool parseIntegerOnly;
        public void setParseIntegerOnly(bool b) { parseIntegerOnly = b; }
    }

    /// <summary>
    /// java.text.DecimalFormat : motifs "#,##0.00", "0.##", "#", "000,000", prefixe/suffixe, pourcentage.
    /// Arrondi HALF_EVEN par defaut comme Java.
    /// </summary>
    public class DecimalFormat : NumberFormat
    {
        private DecimalFormatSymbols symbols;
        private string positivePrefix = "", positiveSuffix = "", negativePrefix = null, negativeSuffix = null;
        private int minInt = 1, maxInt = int.MaxValue, minFrac = 0, maxFrac = 3;
        private int groupingSize = 3;
        private bool groupingUsed = true;
        private int multiplier = 1;
        private RoundingMode roundingMode = RoundingMode.HALF_EVEN;

        public DecimalFormat() : this("#,##0.###") { }
        public DecimalFormat(string pattern) : this(pattern, new DecimalFormatSymbols(Locale.Default)) { }
        public DecimalFormat(string pattern, DecimalFormatSymbols symbols)
        {
            this.symbols = symbols ?? new DecimalFormatSymbols(Locale.Default);
            applyPattern(pattern);
        }

        public void applyPattern(string pattern)
        {
            string pos = pattern, neg = null;
            int semi = IndexOfUnquoted(pattern, ';');
            if (semi >= 0) { pos = pattern.Substring(0, semi); neg = pattern.Substring(semi + 1); }

            int start = 0;
            while (start < pos.Length && "#0,.".IndexOf(pos[start]) < 0) start++;
            int end = start;
            while (end < pos.Length && "#0,.E".IndexOf(pos[end]) >= 0) end++;
            positivePrefix = Unquote(pos.Substring(0, start));
            positiveSuffix = Unquote(pos.Substring(end));
            string num = pos.Substring(start, end - start);
            multiplier = (positivePrefix + positiveSuffix).Contains("%") ? 100 : 1;

            int dot = num.IndexOf('.');
            string intPart = dot >= 0 ? num.Substring(0, dot) : num;
            string fracPart = dot >= 0 ? num.Substring(dot + 1) : "";
            int lastComma = intPart.LastIndexOf(',');
            groupingUsed = lastComma >= 0;
            groupingSize = lastComma >= 0 ? intPart.Length - lastComma - 1 : 3;
            if (groupingSize <= 0) groupingUsed = false;
            string intDigits = intPart.Replace(",", "");
            minInt = 0;
            foreach (char c in intDigits) if (c == '0') minInt++;
            if (minInt == 0 && fracPart.Length == 0 && intDigits.Length > 0) minInt = 0;
            minFrac = 0; maxFrac = 0;
            foreach (char c in fracPart) { if (c == '0') { minFrac++; maxFrac++; } else if (c == '#') maxFrac++; }
            maxInt = int.MaxValue;

            if (neg != null)
            {
                int ns = 0;
                while (ns < neg.Length && "#0,.".IndexOf(neg[ns]) < 0) ns++;
                int ne = ns;
                while (ne < neg.Length && "#0,.E".IndexOf(neg[ne]) >= 0) ne++;
                negativePrefix = Unquote(neg.Substring(0, ns));
                negativeSuffix = Unquote(neg.Substring(ne));
            }
            else
            {
                negativePrefix = null; negativeSuffix = null;
            }
        }

        private static int IndexOfUnquoted(string s, char c)
        {
            bool q = false;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '\'') q = !q;
                else if (!q && s[i] == c) return i;
            }
            return -1;
        }

        private static string Unquote(string s)
        {
            if (s.IndexOf('\'') < 0) return s;
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '\'')
                {
                    if (i + 1 < s.Length && s[i + 1] == '\'') { sb.Append('\''); i++; }
                    continue;
                }
                sb.Append(s[i]);
            }
            return sb.ToString();
        }

        public void setDecimalFormatSymbols(DecimalFormatSymbols s) { symbols = s; }
        public DecimalFormatSymbols getDecimalFormatSymbols() { return (DecimalFormatSymbols)symbols.clone(); }
        public override void setMinimumFractionDigits(int n) { minFrac = Math.Max(0, n); if (maxFrac < minFrac) maxFrac = minFrac; }
        public override void setMaximumFractionDigits(int n) { maxFrac = Math.Max(0, n); if (minFrac > maxFrac) minFrac = maxFrac; }
        public override void setMinimumIntegerDigits(int n) { minInt = Math.Max(0, n); }
        public override void setMaximumIntegerDigits(int n) { maxInt = Math.Max(0, n); }
        public override int getMinimumFractionDigits() { return minFrac; }
        public override int getMaximumFractionDigits() { return maxFrac; }
        public override void setGroupingUsed(bool b) { groupingUsed = b; }
        public override bool isGroupingUsed() { return groupingUsed; }
        public void setGroupingSize(int n) { groupingSize = n; }
        public override void setRoundingMode(RoundingMode m) { roundingMode = m; }
        public void setPositivePrefix(string p) { positivePrefix = p; }
        public void setNegativePrefix(string p) { negativePrefix = p; }

        public override string format(long number) { return FormatDecimal(number, number < 0); }

        public override string format(double number)
        {
            if (double.IsNaN(number)) return "NaN";
            if (double.IsInfinity(number)) return (number < 0 ? "-" : "") + "∞";
            bool neg = number < 0 || (number == 0 && 1 / number < 0);
            decimal m;
            try
            {
                // G17 conserve la valeur binaire exacte a ~17 chiffres (comportement Java 8+)
                m = decimal.Parse(number.ToString("G17", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                return FormatBig(number, neg);
            }
            return FormatDecimal(m, neg);
        }

        private string FormatBig(double number, bool neg)
        {
            var bi = new BigInteger(Math.Abs(number));
            string digits = bi.ToString(CultureInfo.InvariantCulture);
            return Assemble(digits, "", neg);
        }

        private string FormatDecimal(decimal value, bool neg)
        {
            value = Math.Abs(value) * multiplier;
            decimal rounded = Round(value, maxFrac);
            string s = rounded.ToString("0.############################", CultureInfo.InvariantCulture);
            int dot = s.IndexOf('.');
            string intDigits = dot >= 0 ? s.Substring(0, dot) : s;
            string fracDigits = dot >= 0 ? s.Substring(dot + 1) : "";
            if (fracDigits.Length > maxFrac) fracDigits = fracDigits.Substring(0, maxFrac);
            fracDigits = fracDigits.TrimEnd('0');
            if (fracDigits.Length < minFrac) fracDigits = fracDigits.PadRight(minFrac, '0');
            if (intDigits == "0") intDigits = "";
            // Java : si la valeur arrondie est nulle, pas de signe moins
            if (rounded == 0m) neg = false;
            return Assemble(intDigits, fracDigits, neg);
        }

        private string Assemble(string intDigits, string fracDigits, bool neg)
        {
            if (intDigits.Length > maxInt) intDigits = intDigits.Substring(intDigits.Length - maxInt);
            if (intDigits.Length < minInt) intDigits = intDigits.PadLeft(minInt, '0');
            if (intDigits.Length == 0 && fracDigits.Length == 0) intDigits = "0";
            var sb = new StringBuilder();
            if (groupingUsed && groupingSize > 0)
            {
                for (int i = 0; i < intDigits.Length; i++)
                {
                    if (i > 0 && (intDigits.Length - i) % groupingSize == 0) sb.Append(symbols.getGroupingSeparator());
                    sb.Append(intDigits[i]);
                }
            }
            else sb.Append(intDigits);
            if (fracDigits.Length > 0) sb.Append(symbols.getDecimalSeparator()).Append(fracDigits);
            string body = sb.ToString();
            if (neg)
            {
                if (negativePrefix != null) return negativePrefix + body + negativeSuffix;
                return symbols.getMinusSign() + positivePrefix + body + positiveSuffix;
            }
            return positivePrefix + body + positiveSuffix;
        }

        private decimal Round(decimal v, int digits)
        {
            if (digits > 28) digits = 28;
            switch (roundingMode)
            {
                case RoundingMode.HALF_UP: return Math.Round(v, digits, MidpointRounding.AwayFromZero);
                case RoundingMode.HALF_DOWN:
                    {
                        decimal f = Pow10(digits);
                        decimal scaled = v * f;
                        decimal fl = decimal.Floor(scaled);
                        return (scaled - fl > 0.5m ? fl + 1 : fl) / f;
                    }
                case RoundingMode.DOWN: case RoundingMode.FLOOR: return Math.Round(v, digits, MidpointRounding.ToZero);
                case RoundingMode.UP: case RoundingMode.CEILING:
                    {
                        decimal f = Pow10(digits);
                        return decimal.Ceiling(v * f) / f;
                    }
                default: return Math.Round(v, digits, MidpointRounding.ToEven);
            }
        }

        private static decimal Pow10(int n) { decimal r = 1; for (int i = 0; i < n; i++) r *= 10; return r; }

        /// <summary>
        /// parse Java : lit le plus long prefixe valide ; ParseException si rien n'est lisible.
        /// </summary>
        public override double parse(string source)
        {
            if (source == null) throw new NullReferenceException();
            int pos = 0;
            bool neg = false;
            if (positivePrefix.Length > 0 && source.StartsWith(positivePrefix)) pos += positivePrefix.Length;
            else if (negativePrefix != null && negativePrefix.Length > 0 && source.StartsWith(negativePrefix)) { pos += negativePrefix.Length; neg = true; }
            else if (pos < source.Length && source[pos] == symbols.getMinusSign()) { neg = true; pos++; }
            var sb = new StringBuilder();
            bool seenDot = false, any = false;
            char gs = symbols.getGroupingSeparator(), ds = symbols.getDecimalSeparator();
            while (pos < source.Length)
            {
                char c = source[pos];
                if (c >= '0' && c <= '9') { sb.Append(c); any = true; pos++; }
                else if (c == ds && !seenDot && !parseIntegerOnly) { seenDot = true; sb.Append('.'); pos++; }
                else if (c == gs && groupingUsed && !seenDot) { pos++; }
                else break;
            }
            if (!any) throw new ParseException("Unparseable number: \"" + source + "\"", 0);
            double r = double.Parse(sb.ToString().TrimEnd('.'), NumberStyles.Float, CultureInfo.InvariantCulture);
            if (multiplier != 1) r /= multiplier;
            return neg ? -r : r;
        }

        public string toPattern() { return positivePrefix + "#,##0." + new string('0', minFrac) + positiveSuffix; }
    }

    /// <summary>
    /// java.math.BigDecimal (sous-ensemble) base sur System.Decimal.
    /// </summary>
    public struct BigDecimal
    {
        private readonly decimal v;
        public BigDecimal(decimal v) { this.v = v; }
        public BigDecimal(string s) { v = decimal.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture); }
        public BigDecimal(double d) { v = decimal.Parse(d.ToString("G17", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture); }
        public BigDecimal(int i) { v = i; }
        public BigDecimal(long l) { v = l; }
        public static BigDecimal valueOf(double d) { return new BigDecimal(decimal.Parse(JString.valueOf(d), NumberStyles.Float, CultureInfo.InvariantCulture)); }
        public static BigDecimal valueOf(long l) { return new BigDecimal(l); }
        public static readonly BigDecimal ZERO = new BigDecimal(0m);
        public static readonly BigDecimal ONE = new BigDecimal(1m);
        public static readonly BigDecimal TEN = new BigDecimal(10m);

        // constantes de l'ancienne API (BigDecimal.ROUND_xxx)
        public const int ROUND_UP = 0, ROUND_DOWN = 1, ROUND_CEILING = 2, ROUND_FLOOR = 3, ROUND_HALF_UP = 4, ROUND_HALF_DOWN = 5, ROUND_HALF_EVEN = 6;

        public BigDecimal add(BigDecimal o) { return new BigDecimal(v + o.v); }
        public BigDecimal subtract(BigDecimal o) { return new BigDecimal(v - o.v); }
        public BigDecimal multiply(BigDecimal o) { return new BigDecimal(v * o.v); }
        public BigDecimal negate() { return new BigDecimal(-v); }
        public BigDecimal abs() { return new BigDecimal(Math.Abs(v)); }

        /// <summary>divide(o, roundingMode) : l'echelle du resultat est celle de this (comme Java).</summary>
        public BigDecimal divide(BigDecimal o, int roundingMode)
        {
            int scale = Scale(v);
            return new BigDecimal(RoundTo(v / o.v, scale, roundingMode));
        }
        public BigDecimal divide(BigDecimal o, int scale, int roundingMode) { return new BigDecimal(RoundTo(v / o.v, scale, roundingMode)); }
        public BigDecimal divide(BigDecimal o, int scale, RoundingMode mode) { return new BigDecimal(RoundTo(v / o.v, scale, (int)ModeToInt(mode))); }
        public BigDecimal divide(BigDecimal o, RoundingMode mode) { return new BigDecimal(RoundTo(v / o.v, Scale(v), (int)ModeToInt(mode))); }
        public BigDecimal divide(BigDecimal o) { return new BigDecimal(v / o.v); }
        public BigDecimal setScale(int scale, int roundingMode) { return new BigDecimal(RoundTo(v, scale, roundingMode)); }
        public BigDecimal setScale(int scale, RoundingMode mode) { return new BigDecimal(RoundTo(v, scale, ModeToInt(mode))); }
        public BigDecimal setScale(int scale) { return new BigDecimal(RoundTo(v, scale, ROUND_HALF_UP)); }

        private static int ModeToInt(RoundingMode m)
        {
            switch (m)
            {
                case RoundingMode.UP: return ROUND_UP;
                case RoundingMode.DOWN: return ROUND_DOWN;
                case RoundingMode.CEILING: return ROUND_CEILING;
                case RoundingMode.FLOOR: return ROUND_FLOOR;
                case RoundingMode.HALF_DOWN: return ROUND_HALF_DOWN;
                case RoundingMode.HALF_EVEN: return ROUND_HALF_EVEN;
                default: return ROUND_HALF_UP;
            }
        }

        private static int Scale(decimal d) { return (decimal.GetBits(d)[3] >> 16) & 0xFF; }

        private static decimal RoundTo(decimal d, int scale, int mode)
        {
            if (scale > 28) scale = 28;
            switch (mode)
            {
                case ROUND_UP: { decimal f = (decimal)Math.Pow(10, scale); return (d >= 0 ? decimal.Ceiling(d * f) : decimal.Floor(d * f)) / f; }
                case ROUND_DOWN: return Math.Round(d, scale, MidpointRounding.ToZero);
                case ROUND_CEILING: return Math.Round(d, scale, MidpointRounding.ToPositiveInfinity);
                case ROUND_FLOOR: return Math.Round(d, scale, MidpointRounding.ToNegativeInfinity);
                case ROUND_HALF_EVEN: return Math.Round(d, scale, MidpointRounding.ToEven);
                case ROUND_HALF_DOWN:
                    {
                        decimal f = (decimal)Math.Pow(10, scale);
                        decimal s = Math.Abs(d * f);
                        decimal fl = decimal.Floor(s);
                        decimal r = (s - fl > 0.5m ? fl + 1 : fl) / f;
                        return d < 0 ? -r : r;
                    }
                default: return Math.Round(d, scale, MidpointRounding.AwayFromZero);
            }
        }

        public int intValue() { return (int)decimal.Truncate(v); }
        public long longValue() { return (long)decimal.Truncate(v); }
        public double doubleValue() { return (double)v; }
        public int compareTo(BigDecimal o) { return v.CompareTo(o.v); }
        public int signum() { return Math.Sign(v); }
        public int scale() { return Scale(v); }
        public decimal ToDecimal() { return v; }
        public string toPlainString() { return v.ToString(CultureInfo.InvariantCulture); }
        public override string ToString() { return v.ToString(CultureInfo.InvariantCulture); }
        public string toString() { return ToString(); }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;

namespace JavaCompat
{
    /// <summary>java.net.URLEncoder (application/x-www-form-urlencoded, espace -> '+').</summary>
    public static class URLEncoder
    {
        public static string encode(string s, string charset) { return encode(s, JCharset.forName(charset)); }
        public static string encode(string s, Encoding enc)
        {
            if (s == null) throw new NullReferenceException();
            var sb = new StringBuilder();
            foreach (byte b in enc.GetBytes(s))
            {
                char c = (char)b;
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '.' || c == '-' || c == '*' || c == '_') sb.Append(c);
                else if (c == ' ') sb.Append('+');
                else sb.Append('%').Append(((int)b).ToString("X2"));
            }
            return sb.ToString();
        }
        public static string encode(string s) { return encode(s, Encoding.UTF8); }
    }

    /// <summary>java.net.URLDecoder</summary>
    public static class URLDecoder
    {
        public static string decode(string s, string charset) { return decode(s, JCharset.forName(charset)); }
        public static string decode(string s, Encoding enc)
        {
            if (s == null) throw new NullReferenceException();
            var octets = new List<byte>();
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '%')
                {
                    if (i + 2 >= s.Length) throw new IllegalArgumentException("URLDecoder: Incomplete trailing escape (%) pattern");
                    octets.Add(Convert.ToByte(s.Substring(i + 1, 2), 16));
                    i += 2;
                    continue;
                }
                if (octets.Count > 0) { sb.Append(enc.GetString(octets.ToArray())); octets.Clear(); }
                sb.Append(c == '+' ? ' ' : c);
            }
            if (octets.Count > 0) sb.Append(enc.GetString(octets.ToArray()));
            return sb.ToString();
        }
        public static string decode(string s) { return decode(s, Encoding.UTF8); }
    }

    /// <summary>java.net.URL</summary>
    public class URL
    {
        private readonly Uri uri;
        public URL(string spec) { uri = new Uri(spec); }
        public virtual URLConnection openConnection() { return new HttpURLConnection(uri); }
        public virtual Stream openStream() { return openConnection().getInputStream(); }
        public virtual string getHost() { return uri.Host; }
        public virtual int getPort() { return uri.IsDefaultPort ? -1 : uri.Port; }
        public virtual string getProtocol() { return uri.Scheme; }
        public virtual string getPath() { return uri.AbsolutePath; }
        public virtual string getQuery() { return uri.Query.Length > 0 ? uri.Query.Substring(1) : null; }
        public virtual string toExternalForm() { return uri.ToString(); }
        public override string ToString() { return uri.ToString(); }
    }

    /// <summary>java.net.URLConnection</summary>
    public abstract class URLConnection
    {
        public abstract Stream getInputStream();
        public abstract Stream getOutputStream();
        public abstract void setRequestProperty(string cle, string valeur);
        public abstract void setDoOutput(bool b);
        public virtual void setDoInput(bool b) { }
        public virtual void setConnectTimeout(int ms) { }
        public virtual void setReadTimeout(int ms) { }
        public virtual void setUseCaches(bool b) { }
        public virtual void connect() { }
    }

    /// <summary>java.net.HttpURLConnection sur HttpClient (requete envoyee au premier acces a la reponse).</summary>
    public class HttpURLConnection : URLConnection
    {
        public const int HTTP_OK = 200;
        public const int HTTP_CREATED = 201;
        public const int HTTP_BAD_REQUEST = 400;
        public const int HTTP_UNAUTHORIZED = 401;
        public const int HTTP_NOT_FOUND = 404;
        public const int HTTP_INTERNAL_ERROR = 500;

        private static readonly HttpClient client = new HttpClient();
        private readonly Uri uri;
        private string methode = "GET";
        private readonly List<KeyValuePair<string, string>> entetes = new List<KeyValuePair<string, string>>();
        private MemoryStream corps;
        private HttpResponseMessage reponse;
        private byte[] contenu;
        private int timeout = 0;

        internal HttpURLConnection(Uri uri) { this.uri = uri; }

        public virtual void setRequestMethod(string m) { methode = m; }
        public virtual string getRequestMethod() { return methode; }
        public override void setRequestProperty(string cle, string valeur) { entetes.Add(new KeyValuePair<string, string>(cle, valeur)); }
        public virtual void addRequestProperty(string cle, string valeur) { setRequestProperty(cle, valeur); }
        public override void setDoOutput(bool b) { if (b && methode == "GET") methode = "POST"; }
        public override void setConnectTimeout(int ms) { timeout = ms; }
        public override void setReadTimeout(int ms) { timeout = Math.Max(timeout, ms); }

        public override Stream getOutputStream()
        {
            if (corps == null) corps = new MemoryStream();
            return new FluxNonFermant(corps);
        }

        private void Envoyer()
        {
            if (reponse != null) return;
            var req = new HttpRequestMessage(new HttpMethod(methode), uri);
            string typeContenu = null;
            foreach (var e in entetes)
            {
                if (e.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase)) { typeContenu = e.Value; continue; }
                req.Headers.TryAddWithoutValidation(e.Key, e.Value);
            }
            if (corps != null)
            {
                req.Content = new ByteArrayContent(corps.ToArray());
                if (typeContenu != null) req.Content.Headers.TryAddWithoutValidation("Content-Type", typeContenu);
            }
            using (var cts = timeout > 0 ? new System.Threading.CancellationTokenSource(timeout) : new System.Threading.CancellationTokenSource())
            {
                reponse = client.SendAsync(req, cts.Token).GetAwaiter().GetResult();
                contenu = reponse.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
            }
        }

        public virtual int getResponseCode() { Envoyer(); return (int)reponse.StatusCode; }
        public virtual string getResponseMessage() { Envoyer(); return reponse.ReasonPhrase; }

        public override Stream getInputStream()
        {
            Envoyer();
            int code = (int)reponse.StatusCode;
            if (code >= 400) throw new IOException("Server returned HTTP response code: " + code + " for URL: " + uri);
            return new MemoryStream(contenu, false);
        }

        public virtual Stream getErrorStream()
        {
            Envoyer();
            return (int)reponse.StatusCode >= 400 ? new MemoryStream(contenu, false) : null;
        }

        public virtual string getHeaderField(string nom)
        {
            Envoyer();
            if (reponse.Headers.TryGetValues(nom, out var v)) return string.Join(",", v);
            if (reponse.Content.Headers.TryGetValues(nom, out var v2)) return string.Join(",", v2);
            return null;
        }

        public virtual string getContentType() { return getHeaderField("Content-Type"); }
        public virtual void disconnect() { reponse?.Dispose(); }

        /// <summary>Flux d'ecriture dont la fermeture (try-with-resources) ne perd pas le corps de la requete.</summary>
        private sealed class FluxNonFermant : Stream
        {
            private readonly MemoryStream m;
            public FluxNonFermant(MemoryStream m) { this.m = m; }
            public override bool CanRead => false;
            public override bool CanSeek => false;
            public override bool CanWrite => true;
            public override long Length => m.Length;
            public override long Position { get => m.Position; set => m.Position = value; }
            public override void Flush() { }
            public override int Read(byte[] buffer, int offset, int count) { throw new NotSupportedException(); }
            public override long Seek(long offset, SeekOrigin origin) { throw new NotSupportedException(); }
            public override void SetLength(long value) { m.SetLength(value); }
            public override void Write(byte[] buffer, int offset, int count) { m.Write(buffer, offset, count); }
        }
    }

    /// <summary>java.time.LocalDateTime / LocalDate (sous-ensemble : now, of, parse, toString ISO).</summary>
    public sealed class LocalDateTime
    {
        private readonly DateTime d;
        private LocalDateTime(DateTime d) { this.d = d; }
        public static LocalDateTime now() { return new LocalDateTime(DateTime.Now); }
        public static LocalDateTime of(int a, int m, int j, int h, int mi) { return new LocalDateTime(new DateTime(a, m, j, h, mi, 0)); }
        public static LocalDateTime of(int a, int m, int j, int h, int mi, int s) { return new LocalDateTime(new DateTime(a, m, j, h, mi, s)); }
        public int getYear() { return d.Year; }
        public int getMonthValue() { return d.Month; }
        public int getDayOfMonth() { return d.Day; }
        public int getHour() { return d.Hour; }
        public int getMinute() { return d.Minute; }
        public int getSecond() { return d.Second; }
        public LocalDate toLocalDate() { return LocalDate.of(d.Year, d.Month, d.Day); }
        public LocalDateTime minusDays(long n) { return new LocalDateTime(d.AddDays(-n)); }
        public LocalDateTime plusDays(long n) { return new LocalDateTime(d.AddDays(n)); }
        internal static LocalDateTime De(DateTime x) { return new LocalDateTime(x); }

        /// <summary>Format ISO Java : 2026-11-30T10:15:30.123 (secondes/fraction omises si nulles).</summary>
        public override string ToString()
        {
            string s = d.ToString("yyyy-MM-dd'T'HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            int ms = d.Millisecond;
            long ticks = d.Ticks % TimeSpan.TicksPerSecond;
            if (d.Second != 0 || ticks != 0)
            {
                s += ":" + d.Second.ToString("00");
                if (ticks != 0)
                {
                    string frac = (ticks * 100).ToString("000000000");
                    if (frac.EndsWith("000000")) frac = frac.Substring(0, 3);
                    else if (frac.EndsWith("000")) frac = frac.Substring(0, 6);
                    s += "." + frac;
                }
            }
            return s;
        }
    }

    public sealed class LocalDate
    {
        private readonly DateTime d;
        private LocalDate(DateTime d) { this.d = d.Date; }
        public static LocalDate now() { return new LocalDate(DateTime.Now); }
        public static LocalDate of(int a, int m, int j) { return new LocalDate(new DateTime(a, m, j)); }
        public static LocalDate parse(string s) { return new LocalDate(DateTime.ParseExact(s, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)); }
        public int getYear() { return d.Year; }
        public int getMonthValue() { return d.Month; }
        public int getDayOfMonth() { return d.Day; }
        public int lengthOfMonth() { return DateTime.DaysInMonth(d.Year, d.Month); }
        public LocalDate plusDays(long n) { return new LocalDate(d.AddDays(n)); }
        public LocalDate minusDays(long n) { return new LocalDate(d.AddDays(-n)); }
        public LocalDate plusWeeks(long n) { return new LocalDate(d.AddDays(7 * n)); }
        public LocalDate minusWeeks(long n) { return new LocalDate(d.AddDays(-7 * n)); }
        public LocalDate minusMonths(long n) { return new LocalDate(d.AddMonths(-(int)n)); }
        public LocalDate plusYears(long n) { return new LocalDate(d.AddYears((int)n)); }
        public LocalDate minusYears(long n) { return new LocalDate(d.AddYears(-(int)n)); }
        public int getDayOfYear() { return d.DayOfYear; }
        public static implicit operator DateOnly(LocalDate l) { return DateOnly.FromDateTime(l.d); }
        internal DateTime ToDateTime() { return d; }
        /// <summary>LocalDate.atStartOfDay() : minuit du jour.</summary>
        public LocalDateTime atStartOfDay() { return LocalDateTime.De(d.Date); }
        public LocalDate plusMonths(long n) { return new LocalDate(d.AddMonths((int)n)); }
        public LocalDate withDayOfMonth(int j) { return new LocalDate(new DateTime(d.Year, d.Month, j)); }
        /// <summary>LocalDate.with(TemporalAdjuster) : date ajustee (TemporalAdjusters.previousOrSame(MONDAY)...).</summary>
        public LocalDate with(TemporalAdjuster a) { return a.adjustInto(this); }
        public JDayOfWeek getDayOfWeek() { return JDayOfWeek.De(d.DayOfWeek); }
        public bool isBefore(LocalDate o) { return d < o.d; }
        public bool isAfter(LocalDate o) { return d > o.d; }
        public bool isEqual(LocalDate o) { return d == o.d; }
        public override bool Equals(object o) { return o is LocalDate l && l.d == d; }
        public override int GetHashCode() { return d.GetHashCode(); }
        public override string ToString() { return d.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture); }
    }
}

namespace JavaCompat
{
    /// <summary>java.time.DayOfWeek (MONDAY = 1 ... SUNDAY = 7). Nom JDayOfWeek pour ne pas masquer System.DayOfWeek.</summary>
    public sealed class JDayOfWeek
    {
        public static readonly JDayOfWeek MONDAY = new JDayOfWeek(1);
        public static readonly JDayOfWeek TUESDAY = new JDayOfWeek(2);
        public static readonly JDayOfWeek WEDNESDAY = new JDayOfWeek(3);
        public static readonly JDayOfWeek THURSDAY = new JDayOfWeek(4);
        public static readonly JDayOfWeek FRIDAY = new JDayOfWeek(5);
        public static readonly JDayOfWeek SATURDAY = new JDayOfWeek(6);
        public static readonly JDayOfWeek SUNDAY = new JDayOfWeek(7);
        private static readonly JDayOfWeek[] TOUS = { MONDAY, TUESDAY, WEDNESDAY, THURSDAY, FRIDAY, SATURDAY, SUNDAY };
        private readonly int v;
        private JDayOfWeek(int v) { this.v = v; }
        public int getValue() { return v; }
        public static JDayOfWeek of(int v) { return TOUS[v - 1]; }
        internal static JDayOfWeek De(System.DayOfWeek j) { return TOUS[((int)j + 6) % 7]; }
        public override string ToString() { return new[] { "MONDAY", "TUESDAY", "WEDNESDAY", "THURSDAY", "FRIDAY", "SATURDAY", "SUNDAY" }[v - 1]; }
    }

    /// <summary>java.time.temporal.TemporalAdjuster (restreint a LocalDate).</summary>
    public interface TemporalAdjuster
    {
        LocalDate adjustInto(LocalDate d);
    }

    /// <summary>java.time.temporal.TemporalAdjusters (ajusteurs usuels sur LocalDate).</summary>
    public static class TemporalAdjusters
    {
        private sealed class Ajusteur : TemporalAdjuster
        {
            private readonly Func<LocalDate, LocalDate> f;
            public Ajusteur(Func<LocalDate, LocalDate> f) { this.f = f; }
            public LocalDate adjustInto(LocalDate d) { return f(d); }
        }
        public static TemporalAdjuster previousOrSame(JDayOfWeek j) { return new Ajusteur(d => d.minusDays((d.getDayOfWeek().getValue() - j.getValue() + 7) % 7)); }
        public static TemporalAdjuster nextOrSame(JDayOfWeek j) { return new Ajusteur(d => d.plusDays((j.getValue() - d.getDayOfWeek().getValue() + 7) % 7)); }
        public static TemporalAdjuster previous(JDayOfWeek j) { return new Ajusteur(d => { int n = (d.getDayOfWeek().getValue() - j.getValue() + 7) % 7; return d.minusDays(n == 0 ? 7 : n); }); }
        public static TemporalAdjuster next(JDayOfWeek j) { return new Ajusteur(d => { int n = (j.getValue() - d.getDayOfWeek().getValue() + 7) % 7; return d.plusDays(n == 0 ? 7 : n); }); }
        public static TemporalAdjuster firstDayOfMonth() { return new Ajusteur(d => d.withDayOfMonth(1)); }
        public static TemporalAdjuster lastDayOfMonth() { return new Ajusteur(d => d.withDayOfMonth(d.lengthOfMonth())); }
    }

    /// <summary>java.time.temporal.ChronoUnit (DAYS / WEEKS / MONTHS / YEARS entre deux LocalDate).</summary>
    public sealed class ChronoUnit
    {
        public static readonly ChronoUnit DAYS = new ChronoUnit(0);
        public static readonly ChronoUnit WEEKS = new ChronoUnit(1);
        public static readonly ChronoUnit MONTHS = new ChronoUnit(2);
        public static readonly ChronoUnit YEARS = new ChronoUnit(3);
        private readonly int u;
        private ChronoUnit(int u) { this.u = u; }

        /// <summary>Nombre d'unites completes entre debut (inclus) et fin (exclu), negatif si fin est avant debut.</summary>
        public long between(LocalDate debut, LocalDate fin)
        {
            DateTime a = debut.ToDateTime(), b = fin.ToDateTime();
            switch (u)
            {
                case 0: return (long)(b - a).TotalDays;
                case 1: return (long)(b - a).TotalDays / 7;
                default:
                    long mois = (b.Year - a.Year) * 12L + (b.Month - a.Month);
                    if (mois > 0 && b.Day < a.Day) mois--;
                    else if (mois < 0 && b.Day > a.Day) mois++;
                    return u == 2 ? mois : mois / 12;
            }
        }
    }
}

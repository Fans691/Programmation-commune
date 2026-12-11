using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace JavaCompat
{
    /// <summary>java.util.TimeZone (fuseau par defaut utilise pour toutes les conversions de dates).</summary>
    public class TimeZone
    {
        private static TimeZoneInfo defaultZone = TimeZoneInfo.Local;
        public TimeZoneInfo Info { get; }
        private TimeZone(TimeZoneInfo info) { Info = info; }

        public static TimeZone getTimeZone(string id)
        {
            try { return new TimeZone(TimeZoneInfo.FindSystemTimeZoneById(id)); }
            catch
            {
                try
                {
                    if (TimeZoneInfo.TryConvertIanaIdToWindowsId(id, out string win))
                        return new TimeZone(TimeZoneInfo.FindSystemTimeZoneById(win));
                }
                catch { }
                return new TimeZone(TimeZoneInfo.Utc);
            }
        }
        public static TimeZone getDefault() { return new TimeZone(defaultZone); }
        public static void setDefault(TimeZone tz) { defaultZone = tz == null ? TimeZoneInfo.Local : tz.Info; }
        public string getID() { return Info.Id; }
        public static TimeZoneInfo Default => defaultZone;

        internal static DateTime ToLocal(long millis) { return ToLocal(millis, null); }
        internal static DateTime ToLocal(long millis, TimeZoneInfo zone)
        {
            var utc = DateTime.UnixEpoch.AddMilliseconds(millis);
            return TimeZoneInfo.ConvertTimeFromUtc(utc, zone ?? defaultZone);
        }
        internal static long FromLocal(DateTime local) { return FromLocal(local, null); }
        internal static long FromLocal(DateTime local, TimeZoneInfo zone)
        {
            var defaultZone = zone ?? TimeZone.defaultZone;
            var unspecified = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
            DateTime utc;
            try { utc = TimeZoneInfo.ConvertTimeToUtc(unspecified, defaultZone); }
            catch (ArgumentException)
            {
                // heure inexistante (passage a l'heure d'ete) : decalage d'une heure comme Java
                utc = TimeZoneInfo.ConvertTimeToUtc(unspecified.AddHours(1), defaultZone);
            }
            return (long)(utc - DateTime.UnixEpoch).TotalMilliseconds;
        }
    }

    /// <summary>Locale par defaut pour les noms de mois/jours (Locale.getDefault()).</summary>
    public sealed class Locale
    {
        /// <summary>Culture .NET correspondant a cette Locale Java.</summary>
        public readonly CultureInfo culture;

        /// <summary>Code de langue tel que donne (Java accepte tout code, ex. "null" : culture invariante en repli).</summary>
        private readonly string codeLangue;

        public Locale(string language) : this(Culture(string.IsNullOrEmpty(language) ? "" : language.Replace('_', '-')), language) { }
        public Locale(string language, string country) : this(Culture(string.IsNullOrEmpty(country) ? language : language + "-" + country), language) { }
        private Locale(CultureInfo c) : this(c, null) { }
        private Locale(CultureInfo c, string code) { culture = c ?? CultureInfo.InvariantCulture; codeLangue = code; }

        private static CultureInfo Culture(string nom)
        {
            try { return CultureInfo.GetCultureInfo(nom ?? ""); }
            catch (CultureNotFoundException) { return CultureInfo.InvariantCulture; }
        }

        public static implicit operator CultureInfo(Locale l) { return l?.culture; }
        public static implicit operator Locale(CultureInfo c) { return c == null ? null : new Locale(c); }

        public string getLanguage() { if (culture.Equals(CultureInfo.InvariantCulture) && !string.IsNullOrEmpty(codeLangue)) return codeLangue.ToLowerInvariant(); return culture.TwoLetterISOLanguageName == "iv" ? "" : culture.TwoLetterISOLanguageName; }
        public string getCountry() { string n = culture.Name; int i = n.IndexOf('-'); return i < 0 ? "" : n.Substring(i + 1); }
        public string getDisplayName() { return culture.DisplayName; }
        public string toLanguageTag() { return culture.Name.Length == 0 ? "und" : culture.Name; }
        public override string ToString() { return culture.Name.Replace('-', '_'); }
        public override bool Equals(object o) { return o is Locale l && l.culture.Equals(culture); }
        public override int GetHashCode() { return culture.GetHashCode(); }
        public static void setDefault(Locale l) { Default = l.culture; }

        public static CultureInfo Default = CultureInfo.GetCultureInfo("fr-FR");
        public static readonly CultureInfo FRENCH = CultureInfo.GetCultureInfo("fr");
        public static readonly CultureInfo FRANCE = CultureInfo.GetCultureInfo("fr-FR");
        public static readonly CultureInfo ENGLISH = CultureInfo.GetCultureInfo("en");
        public static readonly CultureInfo US = CultureInfo.GetCultureInfo("en-US");
        public static readonly CultureInfo UK = CultureInfo.GetCultureInfo("en-GB");
        public static readonly CultureInfo ROOT = CultureInfo.InvariantCulture;
        public static readonly CultureInfo GERMAN = CultureInfo.GetCultureInfo("de");
        public static CultureInfo getDefault() { return Default; }
        public static CultureInfo forLanguageTag(string tag) { return CultureInfo.GetCultureInfo(tag); }
        public static CultureInfo of(string lang, string country) { return CultureInfo.GetCultureInfo(lang + "-" + country); }
        public static CultureInfo of(string lang) { return CultureInfo.GetCultureInfo(lang); }
        public static CultureInfo create(string lang) { return CultureInfo.GetCultureInfo(lang); }
        public static CultureInfo create(string lang, string country) { return CultureInfo.GetCultureInfo(lang + "-" + country); }
    }

    /// <summary>java.util.Date : instant en millisecondes depuis l'epoque (UTC).</summary>
    [Serializable]
    public class JDate : IComparable<JDate>, IComparable
    {
        protected long fastTime;

        public JDate() { fastTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(); }
        public JDate(long date) { fastTime = date; }
        /// <summary>Constructeur deprecie Date(annee-1900, mois 0-11, jour)</summary>
        public JDate(int year, int month, int date) : this(year, month, date, 0, 0, 0) { }
        public JDate(int year, int month, int date, int hrs, int min) : this(year, month, date, hrs, min, 0) { }
        public JDate(int year, int month, int date, int hrs, int min, int sec)
        {
            fastTime = TimeZone.FromLocal(Calendar.Compose(year + 1900, month, date, hrs, min, sec, 0));
        }

        public virtual long getTime() { return fastTime; }
        public virtual void setTime(long time) { fastTime = time; }

        protected DateTime Local => TimeZone.ToLocal(getTime());

        public int getYear() { return Local.Year - 1900; }
        public int getMonth() { return Local.Month - 1; }
        public int getDate() { return Local.Day; }
        public int getDay() { return (int)Local.DayOfWeek; }
        public virtual int getHours() { return Local.Hour; }
        public virtual int getMinutes() { return Local.Minute; }
        public virtual int getSeconds() { return Local.Second; }

        private void SetField(int field, int value)
        {
            var c = Calendar.getInstance();
            c.setTimeInMillis(getTime());
            c.set(field, value);
            setTime(c.getTimeInMillis());
        }
        public void setYear(int y) { SetField(Calendar.YEAR, y + 1900); }
        public void setMonth(int m) { SetField(Calendar.MONTH, m); }
        public void setDate(int d) { SetField(Calendar.DAY_OF_MONTH, d); }
        public virtual void setHours(int h) { SetField(Calendar.HOUR_OF_DAY, h); }
        public virtual void setMinutes(int m) { SetField(Calendar.MINUTE, m); }
        public virtual void setSeconds(int s) { SetField(Calendar.SECOND, s); }

        public bool before(JDate when) { return getTime() < when.getTime(); }
        public bool after(JDate when) { return getTime() > when.getTime(); }
        public virtual int compareTo(JDate other)
        {
            long a = getTime(), b = other.getTime();
            return a < b ? -1 : (a == b ? 0 : 1);
        }
        public int CompareTo(JDate other) { return compareTo(other); }
        public int CompareTo(object obj) { return compareTo((JDate)obj); }

        public virtual bool equals(object obj) { return Equals(obj); }
        public override bool Equals(object obj) { return obj is JDate d && getTime() == d.getTime(); }
        public override int GetHashCode() { long ht = getTime(); return (int)ht ^ (int)(ht >> 32); }
        public int hashCode() { return GetHashCode(); }

        /// <summary>Format Java : "EEE MMM dd HH:mm:ss zzz yyyy"</summary>
        public override string ToString()
        {
            var l = Local;
            var en = CultureInfo.GetCultureInfo("en-US");
            return l.ToString("ddd MMM dd HH:mm:ss ", en) + TimeZoneAbbrev() + l.ToString(" yyyy", en);
        }
        public string toString() { return ToString(); }

        private static string TimeZoneAbbrev()
        {
            var off = TimeZone.Default.BaseUtcOffset;
            if (off == TimeSpan.Zero) return "UTC";
            return "GMT" + (off < TimeSpan.Zero ? "-" : "+") + off.ToString("hh\\:mm");
        }

        public object clone() { return MemberwiseClone(); }

        /// <summary>Conversion vers DateTime (heure locale du fuseau par defaut).</summary>
        public DateTime ToDateTime() { return Local; }
        public static long MillisOf(DateTime local) { return TimeZone.FromLocal(local); }

        public static bool operator <(JDate a, JDate b) { return a.getTime() < b.getTime(); }
        public static bool operator >(JDate a, JDate b) { return a.getTime() > b.getTime(); }
    }

    /// <summary>java.sql.Date : toString() au format yyyy-MM-dd.</summary>
    [Serializable]
    public class Date : JDate
    {
        public Date(long date) : base(date) { }
        public Date(int year, int month, int day) : base(year, month, day) { }

        /// <summary>Date.valueOf("yyyy-[m]m-[d]d")</summary>
        public static Date valueOf(string s)
        {
            if (s == null) throw new IllegalArgumentException();
            int firstDash = s.IndexOf('-');
            int secondDash = s.IndexOf('-', firstDash + 1);
            int len = s.Length;
            if (firstDash > 0 && secondDash > 0 && secondDash < len - 1)
            {
                if (firstDash == 4 && (secondDash - firstDash > 1 && secondDash - firstDash <= 3) && (len - secondDash > 1 && len - secondDash <= 3))
                {
                    if (int.TryParse(s.Substring(0, firstDash), NumberStyles.None, CultureInfo.InvariantCulture, out int year)
                        && int.TryParse(s.Substring(firstDash + 1, secondDash - firstDash - 1), NumberStyles.None, CultureInfo.InvariantCulture, out int month)
                        && int.TryParse(s.Substring(secondDash + 1), NumberStyles.None, CultureInfo.InvariantCulture, out int day))
                    {
                        if (month >= 1 && month <= 12 && day >= 1 && day <= 31)
                            return new Date(year - 1900, month - 1, day);
                    }
                }
            }
            throw new IllegalArgumentException();
        }

        public static Date valueOf(DateOnly d) { return new Date(d.Year - 1900, d.Month - 1, d.Day); }

        public override string ToString()
        {
            var l = Local;
            return l.Year.ToString("0000", CultureInfo.InvariantCulture) + "-" + l.Month.ToString("00", CultureInfo.InvariantCulture) + "-" + l.Day.ToString("00", CultureInfo.InvariantCulture);
        }

        public LocalDate toLocalDate() { var l = Local; return LocalDate.of(l.Year, l.Month, l.Day); }
    }

    /// <summary>java.sql.Time : toString() au format HH:mm:ss.</summary>
    [Serializable]
    public class Time : JDate
    {
        public Time(long time) : base(time) { }
        public Time(int hour, int minute, int second) : base(70, 0, 1, hour, minute, second) { }

        public static Time valueOf(string s)
        {
            if (s == null) throw new IllegalArgumentException();
            int firstColon = s.IndexOf(':');
            int secondColon = s.IndexOf(':', firstColon + 1);
            if (firstColon > 0 && secondColon > 0 && secondColon < s.Length - 1)
            {
                int hour = Integer.parseInt(s.Substring(0, firstColon));
                int minute = Integer.parseInt(s.Substring(firstColon + 1, secondColon - firstColon - 1));
                int second = Integer.parseInt(s.Substring(secondColon + 1));
                return new Time(hour, minute, second);
            }
            throw new IllegalArgumentException();
        }

        public override string ToString()
        {
            var l = Local;
            return l.Hour.ToString("00", CultureInfo.InvariantCulture) + ":" + l.Minute.ToString("00", CultureInfo.InvariantCulture) + ":" + l.Second.ToString("00", CultureInfo.InvariantCulture);
        }

        public TimeSpan toLocalTime() { var l = Local; return new TimeSpan(l.Hour, l.Minute, l.Second); }
    }

    /// <summary>java.sql.Timestamp : toString() au format yyyy-mm-dd hh:mm:ss.fffffffff</summary>
    [Serializable]
    public class Timestamp : JDate
    {
        private int nanos;

        public Timestamp(long time) : base((time / 1000) * 1000)
        {
            nanos = (int)((time % 1000) * 1000000);
            if (nanos < 0)
            {
                nanos = 1000000000 + nanos;
                fastTime = ((time / 1000) - 1) * 1000;
            }
        }

        public Timestamp(int year, int month, int date, int hour, int minute, int second, int nano)
            : base(year, month, date, hour, minute, second)
        {
            if (nano > 999999999 || nano < 0) throw new IllegalArgumentException("nanos > 999999999 or < 0");
            nanos = nano;
        }

        public override long getTime()
        {
            long time = fastTime;
            return time + (nanos / 1000000);
        }

        public override void setTime(long time)
        {
            fastTime = (time / 1000) * 1000;
            nanos = (int)((time % 1000) * 1000000);
            if (nanos < 0)
            {
                nanos = 1000000000 + nanos;
                fastTime = ((time / 1000) - 1) * 1000;
            }
        }

        public int getNanos() { return nanos; }
        public void setNanos(int n)
        {
            if (n > 999999999 || n < 0) throw new IllegalArgumentException("nanos > 999999999 or < 0");
            nanos = n;
        }

        /// <summary>Timestamp.valueOf("yyyy-[m]m-[d]d hh:mm:ss[.f...]")</summary>
        public static Timestamp valueOf(string s)
        {
            if (s == null) throw new IllegalArgumentException("null string");
            s = s.Trim();
            int dividingSpace = s.IndexOf(' ');
            if (dividingSpace < 0) throw new IllegalArgumentException("Timestamp format must be yyyy-mm-dd hh:mm:ss[.fffffffff]");
            string datePart = s.Substring(0, dividingSpace);
            string timePart = s.Substring(dividingSpace + 1);
            var d = datePart.Split('-');
            if (d.Length != 3) throw new IllegalArgumentException("Timestamp format must be yyyy-mm-dd hh:mm:ss[.fffffffff]");
            int year = int.Parse(d[0], CultureInfo.InvariantCulture);
            int month = int.Parse(d[1], CultureInfo.InvariantCulture);
            int day = int.Parse(d[2], CultureInfo.InvariantCulture);
            string frac = null;
            int period = timePart.IndexOf('.');
            if (period >= 0) { frac = timePart.Substring(period + 1); timePart = timePart.Substring(0, period); }
            var t = timePart.Split(':');
            if (t.Length != 3) throw new IllegalArgumentException("Timestamp format must be yyyy-mm-dd hh:mm:ss[.fffffffff]");
            int hour = int.Parse(t[0], CultureInfo.InvariantCulture);
            int minute = int.Parse(t[1], CultureInfo.InvariantCulture);
            int second = int.Parse(t[2], CultureInfo.InvariantCulture);
            int a_nanos = 0;
            if (!string.IsNullOrEmpty(frac))
            {
                if (frac.Length > 9) throw new IllegalArgumentException("Timestamp format must be yyyy-mm-dd hh:mm:ss[.fffffffff]");
                a_nanos = int.Parse(frac.PadRight(9, '0'), CultureInfo.InvariantCulture);
            }
            return new Timestamp(year - 1900, month - 1, day, hour, minute, second, a_nanos);
        }

        public static Timestamp valueOf(DateTime dt)
        {
            var ts = new Timestamp(TimeZone.FromLocal(dt));
            ts.setNanos((int)((dt.Ticks % TimeSpan.TicksPerSecond) * 100));
            return ts;
        }

        public override string ToString()
        {
            var l = TimeZone.ToLocal(fastTime);
            var sb = new StringBuilder();
            sb.Append(l.Year.ToString("0000", CultureInfo.InvariantCulture)).Append('-')
              .Append(l.Month.ToString("00", CultureInfo.InvariantCulture)).Append('-')
              .Append(l.Day.ToString("00", CultureInfo.InvariantCulture)).Append(' ')
              .Append(l.Hour.ToString("00", CultureInfo.InvariantCulture)).Append(':')
              .Append(l.Minute.ToString("00", CultureInfo.InvariantCulture)).Append(':')
              .Append(l.Second.ToString("00", CultureInfo.InvariantCulture)).Append('.');
            if (nanos == 0) sb.Append('0');
            else sb.Append(nanos.ToString("000000000", CultureInfo.InvariantCulture).TrimEnd('0'));
            return sb.ToString();
        }

        public override bool Equals(object obj) { return obj is Timestamp t && getTime() == t.getTime() && nanos == t.nanos; }
        public override int GetHashCode() { return base.GetHashCode(); }

        public DateTime toLocalDateTime() { return TimeZone.ToLocal(fastTime).AddTicks(nanos / 100); }
    }

    /// <summary>
    /// java.util.Calendar / GregorianCalendar en mode "lenient" : les champs sont stockes
    /// tels quels puis normalises au prochain calcul (comme Java).
    /// </summary>
    public class Calendar : IComparable<Calendar>
    {
        public const int ERA = 0, YEAR = 1, MONTH = 2, WEEK_OF_YEAR = 3, WEEK_OF_MONTH = 4, DATE = 5, DAY_OF_MONTH = 5,
            DAY_OF_YEAR = 6, DAY_OF_WEEK = 7, DAY_OF_WEEK_IN_MONTH = 8, AM_PM = 9, HOUR = 10, HOUR_OF_DAY = 11,
            MINUTE = 12, SECOND = 13, MILLISECOND = 14, ZONE_OFFSET = 15, DST_OFFSET = 16;
        public const int SUNDAY = 1, MONDAY = 2, TUESDAY = 3, WEDNESDAY = 4, THURSDAY = 5, FRIDAY = 6, SATURDAY = 7;
        public const int JANUARY = 0, FEBRUARY = 1, MARCH = 2, APRIL = 3, MAY = 4, JUNE = 5, JULY = 6, AUGUST = 7,
            SEPTEMBER = 8, OCTOBER = 9, NOVEMBER = 10, DECEMBER = 11;
        public const int AM = 0, PM = 1;

        // champs "bruts" (peuvent etre hors bornes jusqu'a normalisation)
        private int year, month, day, hour, minute, second, millis;
        private bool dirty;
        private int pendingDayOfWeek = -1;
        private int pendingDayOfYear = -1;
        private int firstDayOfWeek;

        protected Calendar()
        {
            setTimeInMillis(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
            firstDayOfWeek = (int)Locale.Default.DateTimeFormat.FirstDayOfWeek + 1;
        }

        public static Calendar getInstance() { return new GregorianCalendar(); }
        public static Calendar getInstance(CultureInfo locale) { return new GregorianCalendar(); }
        public static Calendar getInstance(TimeZone tz) { return new GregorianCalendar(); }

        internal static DateTime Compose(int y, int m0, int d, int h, int mi, int s, int ms)
        {
            // Normalisation "lenient" : debordements reportes sur les champs superieurs
            long totalMonths = (long)y * 12 + m0;
            int ny = (int)Math.Floor(totalMonths / 12.0);
            int nm = (int)(totalMonths - (long)ny * 12);
            if (ny < 1) ny = 1;
            if (ny > 9999) ny = 9999;
            var dt = new DateTime(ny, nm + 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
            dt = dt.AddDays(d - 1).AddHours(h).AddMinutes(mi).AddSeconds(s).AddMilliseconds(ms);
            return dt;
        }

        private void Load(DateTime l)
        {
            year = l.Year; month = l.Month - 1; day = l.Day;
            hour = l.Hour; minute = l.Minute; second = l.Second; millis = l.Millisecond;
            dirty = false; pendingDayOfWeek = -1; pendingDayOfYear = -1;
        }

        private DateTime Normalized()
        {
            if (dirty)
            {
                DateTime dt;
                if (pendingDayOfYear >= 0)
                    dt = Compose(year, 0, 1, hour, minute, second, millis).AddDays(pendingDayOfYear - 1);
                else
                    dt = Compose(year, month, day, hour, minute, second, millis);
                if (pendingDayOfWeek >= 0)
                {
                    // meme semaine (premier jour de semaine selon la locale), jour demande
                    int cur = (int)dt.DayOfWeek + 1; // 1 = dimanche
                    int offCur = (cur - firstDayOfWeek + 7) % 7;
                    int offNew = (pendingDayOfWeek - firstDayOfWeek + 7) % 7;
                    dt = dt.AddDays(offNew - offCur);
                }
                Load(dt);
            }
            return new DateTime(year, month + 1, day, hour, minute, second, millis, DateTimeKind.Unspecified);
        }

        public int get(int field)
        {
            var dt = Normalized();
            switch (field)
            {
                case ERA: return 1;
                case YEAR: return dt.Year;
                case MONTH: return dt.Month - 1;
                case DAY_OF_MONTH: return dt.Day;
                case DAY_OF_YEAR: return dt.DayOfYear;
                case DAY_OF_WEEK: return (int)dt.DayOfWeek + 1;
                case DAY_OF_WEEK_IN_MONTH: return (dt.Day - 1) / 7 + 1;
                case HOUR_OF_DAY: return dt.Hour;
                case HOUR: return dt.Hour % 12;
                case AM_PM: return dt.Hour < 12 ? AM : PM;
                case MINUTE: return dt.Minute;
                case SECOND: return dt.Second;
                case MILLISECOND: return dt.Millisecond;
                case WEEK_OF_YEAR: return WeekOfYear(dt);
                case WEEK_OF_MONTH: return WeekOfMonth(dt);
                case ZONE_OFFSET: return (int)TimeZone.Default.BaseUtcOffset.TotalMilliseconds;
                case DST_OFFSET: return (int)(TimeZone.Default.GetUtcOffset(dt) - TimeZone.Default.BaseUtcOffset).TotalMilliseconds;
                default: throw new ArgumentException("Champ Calendar non supporte : " + field);
            }
        }

        private int WeekOfYear(DateTime dt)
        {
            var rule = firstDayOfWeek == MONDAY ? CalendarWeekRule.FirstFourDayWeek : CalendarWeekRule.FirstDay;
            return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(dt, rule, (DayOfWeek)(firstDayOfWeek - 1));
        }

        private int WeekOfMonth(DateTime dt)
        {
            var first = new DateTime(dt.Year, dt.Month, 1);
            int offset = ((int)first.DayOfWeek + 1 - firstDayOfWeek + 7) % 7;
            return (dt.Day + offset - 1) / 7 + 1;
        }

        public void set(int field, int value)
        {
            if (dirty == false) { /* champs deja normalises */ }
            switch (field)
            {
                case YEAR: year = value; break;
                case MONTH: month = value; break;
                case DAY_OF_MONTH: day = value; pendingDayOfYear = -1; break;
                case HOUR_OF_DAY: hour = value; break;
                case HOUR: hour = (hour >= 12 ? 12 : 0) + value; break;
                case AM_PM: hour = (hour % 12) + (value == PM ? 12 : 0); break;
                case MINUTE: minute = value; break;
                case SECOND: second = value; break;
                case MILLISECOND: millis = value; break;
                case DAY_OF_WEEK: pendingDayOfWeek = value; break;
                case DAY_OF_YEAR: pendingDayOfYear = value; break;
                case WEEK_OF_YEAR:
                    {
                        var dt = Normalized();
                        int cur = WeekOfYear(dt);
                        Load(dt.AddDays((value - cur) * 7));
                        return;
                    }
                default: throw new ArgumentException("Champ Calendar non supporte : " + field);
            }
            dirty = true;
        }

        public void set(int year, int month, int date)
        {
            this.year = year; this.month = month; this.day = date; pendingDayOfYear = -1; dirty = true;
        }
        public void set(int year, int month, int date, int hourOfDay, int minute)
        {
            set(year, month, date); this.hour = hourOfDay; this.minute = minute;
        }
        public void set(int year, int month, int date, int hourOfDay, int minute, int second)
        {
            set(year, month, date, hourOfDay, minute); this.second = second;
        }

        public void add(int field, int amount)
        {
            var dt = Normalized();
            switch (field)
            {
                case YEAR: dt = dt.AddYears(amount); break;
                case MONTH: dt = dt.AddMonths(amount); break;
                case DAY_OF_MONTH:
                case DAY_OF_YEAR:
                case DAY_OF_WEEK: dt = dt.AddDays(amount); break;
                case WEEK_OF_YEAR:
                case WEEK_OF_MONTH: dt = dt.AddDays(7L * amount); break;
                case HOUR_OF_DAY:
                case HOUR: dt = dt.AddHours(amount); break;
                case MINUTE: dt = dt.AddMinutes(amount); break;
                case SECOND: dt = dt.AddSeconds(amount); break;
                case MILLISECOND: dt = dt.AddMilliseconds(amount); break;
                default: throw new ArgumentException("Champ Calendar non supporte : " + field);
            }
            Load(dt);
        }

        public void roll(int field, int amount)
        {
            int min = getActualMinimum(field), max = getActualMaximum(field);
            int range = max - min + 1;
            int v = get(field) - min;
            v = ((v + amount) % range + range) % range;
            set(field, v + min);
        }
        public void roll(int field, bool up) { roll(field, up ? 1 : -1); }

        public int getActualMaximum(int field)
        {
            var dt = Normalized();
            switch (field)
            {
                case DAY_OF_MONTH: return DateTime.DaysInMonth(dt.Year, dt.Month);
                case DAY_OF_YEAR: return DateTime.IsLeapYear(dt.Year) ? 366 : 365;
                case MONTH: return 11;
                case DAY_OF_WEEK: return 7;
                case HOUR_OF_DAY: return 23;
                case HOUR: return 11;
                case MINUTE: return 59;
                case SECOND: return 59;
                case MILLISECOND: return 999;
                case WEEK_OF_YEAR: return WeekOfYear(new DateTime(dt.Year, 12, 28));
                case WEEK_OF_MONTH: return WeekOfMonth(new DateTime(dt.Year, dt.Month, DateTime.DaysInMonth(dt.Year, dt.Month)));
                case YEAR: return 292278994;
                default: return getMaximum(field);
            }
        }

        public int getActualMinimum(int field)
        {
            switch (field)
            {
                case DAY_OF_MONTH: case DAY_OF_YEAR: case DAY_OF_WEEK: case WEEK_OF_YEAR: case YEAR: return 1;
                default: return 0;
            }
        }

        public int getMaximum(int field)
        {
            switch (field)
            {
                case DAY_OF_MONTH: return 31;
                case DAY_OF_YEAR: return 366;
                case MONTH: return 11;
                case DAY_OF_WEEK: return 7;
                case HOUR_OF_DAY: return 23;
                case HOUR: return 11;
                case MINUTE: return 59;
                case SECOND: return 59;
                case MILLISECOND: return 999;
                case WEEK_OF_YEAR: return 53;
                case WEEK_OF_MONTH: return 6;
                default: return int.MaxValue;
            }
        }
        public int getMinimum(int field) { return getActualMinimum(field); }

        public JDate getTime() { return new JDate(getTimeInMillis()); }
        public void setTime(JDate date) { setTimeInMillis(date.getTime()); }
        public long getTimeInMillis() { return TimeZone.FromLocal(Normalized()); }
        public void setTimeInMillis(long millis) { Load(TimeZone.ToLocal(millis)); }

        public void clear()
        {
            year = 1970; month = 0; day = 1; hour = 0; minute = 0; second = 0; millis = 0;
            pendingDayOfWeek = -1; pendingDayOfYear = -1; dirty = true;
        }
        public void clear(int field)
        {
            switch (field)
            {
                case YEAR: year = 1970; break;
                case MONTH: month = 0; break;
                case DAY_OF_MONTH: day = 1; break;
                case HOUR_OF_DAY: case HOUR: hour = 0; break;
                case MINUTE: minute = 0; break;
                case SECOND: second = 0; break;
                case MILLISECOND: millis = 0; break;
            }
            dirty = true;
        }

        private int minimalDaysInFirstWeek = 1;
        public void setMinimalDaysInFirstWeek(int v) { minimalDaysInFirstWeek = v; }
        public int getMinimalDaysInFirstWeek() { return minimalDaysInFirstWeek; }
        public int getFirstDayOfWeek() { return firstDayOfWeek; }
        public void setFirstDayOfWeek(int v) { firstDayOfWeek = v; }
        public void setLenient(bool lenient) { }
        public TimeZone getTimeZone() { return TimeZone.getDefault(); }
        public void setTimeZone(TimeZone tz) { }

        public bool before(object when) { return when is Calendar c && getTimeInMillis() < c.getTimeInMillis(); }
        public bool after(object when) { return when is Calendar c && getTimeInMillis() > c.getTimeInMillis(); }
        public int compareTo(Calendar other) { return getTimeInMillis().CompareTo(other.getTimeInMillis()); }
        public int CompareTo(Calendar other) { return compareTo(other); }
        public object clone() { return MemberwiseClone(); }

        public override string ToString() { return getTime().ToString(); }
    }

    public class GregorianCalendar : Calendar
    {
        public GregorianCalendar() : base() { }
        public GregorianCalendar(int year, int month, int dayOfMonth) : base() { clear(); set(year, month, dayOfMonth); }
        public GregorianCalendar(int year, int month, int dayOfMonth, int hourOfDay, int minute)
            : base() { clear(); set(year, month, dayOfMonth, hourOfDay, minute); }
        public GregorianCalendar(int year, int month, int dayOfMonth, int hourOfDay, int minute, int second)
            : base() { clear(); set(year, month, dayOfMonth, hourOfDay, minute, second); }
        public bool isLeapYear(int year) { return DateTime.IsLeapYear(year); }
    }

    /// <summary>java.text.DateFormat (base de SimpleDateFormat).</summary>
    public abstract class DateFormat
    {
        public const int FULL = 0, LONG = 1, MEDIUM = 2, SHORT = 3, DEFAULT = 2;
        public abstract string format(JDate date);
        public abstract JDate parse(string source);
        public string format(object o)
        {
            if (o is JDate d) return format(d);
            if (o is long l) return format(new JDate(l));
            if (o is DateTime dt) return format(new JDate(JDate.MillisOf(dt)));
            throw new IllegalArgumentException("Cannot format given Object as a Date");
        }
        public static DateFormat getInstance() { return new SimpleDateFormat("dd/MM/yy HH:mm"); }
        public static DateFormat getDateInstance() { return new SimpleDateFormat("dd/MM/yyyy"); }
        public static DateFormat getDateInstance(int style) { return getDateInstance(style, Locale.Default); }
        public static DateFormat getDateInstance(int style, CultureInfo loc)
        {
            switch (style)
            {
                case FULL: return new SimpleDateFormat("EEEE d MMMM yyyy", loc);
                case LONG: return new SimpleDateFormat("d MMMM yyyy", loc);
                case MEDIUM: return new SimpleDateFormat("d MMM yyyy", loc);
                default: return new SimpleDateFormat("dd/MM/yyyy", loc);
            }
        }
        public static DateFormat getDateTimeInstance() { return new SimpleDateFormat("d MMM yyyy HH:mm:ss"); }
        public static DateFormat getTimeInstance() { return new SimpleDateFormat("HH:mm:ss"); }
        public virtual void setLenient(bool lenient) { }
        public virtual void setTimeZone(TimeZone tz) { }
    }

    /// <summary>
    /// java.text.SimpleDateFormat : formatage et analyse avec les motifs Java (y M d H h m s S E a D u z Z).
    /// L'analyse est "lenient" comme Java (32/01 => 01/02, chiffres de longueur variable...).
    /// </summary>
    public class SimpleDateFormat : DateFormat
    {
        private string pattern;
        private readonly CultureInfo locale;
        private bool lenient = true;
        private TimeZoneInfo zone;
        public override void setTimeZone(TimeZone tz) { zone = tz?.Info; }
        public TimeZone getTimeZone() { return zone == null ? TimeZone.getDefault() : TimeZone.getTimeZone(zone.Id); }

        private class Token { public char Letter; public int Count; public string Literal; }
        private List<Token> tokens;

        public SimpleDateFormat() : this("dd/MM/yy HH:mm") { }
        public SimpleDateFormat(string pattern) : this(pattern, Locale.Default) { }
        public SimpleDateFormat(string pattern, CultureInfo locale)
        {
            if (pattern == null) throw new NullReferenceException();
            this.locale = locale ?? Locale.Default;
            applyPattern(pattern);
        }

        public void applyPattern(string p)
        {
            pattern = p;
            tokens = Compile(p);
        }
        public string toPattern() { return pattern; }
        public override void setLenient(bool l) { lenient = l; }

        private static List<Token> Compile(string p)
        {
            var list = new List<Token>();
            int i = 0;
            while (i < p.Length)
            {
                char c = p[i];
                if (c == '\'')
                {
                    // texte entre apostrophes ('' = apostrophe)
                    if (i + 1 < p.Length && p[i + 1] == '\'') { list.Add(new Token { Literal = "'" }); i += 2; continue; }
                    var sb = new StringBuilder();
                    i++;
                    while (i < p.Length)
                    {
                        if (p[i] == '\'')
                        {
                            if (i + 1 < p.Length && p[i + 1] == '\'') { sb.Append('\''); i += 2; continue; }
                            break;
                        }
                        sb.Append(p[i]); i++;
                    }
                    i++;
                    list.Add(new Token { Literal = sb.ToString() });
                }
                else if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
                {
                    int j = i;
                    while (j < p.Length && p[j] == c) j++;
                    list.Add(new Token { Letter = c, Count = j - i });
                    i = j;
                }
                else
                {
                    list.Add(new Token { Literal = c.ToString() });
                    i++;
                }
            }
            return list;
        }

        public override string format(JDate date)
        {
            if (date == null) throw new NullReferenceException();
            var dt = TimeZone.ToLocal(date.getTime(), zone);
            var dfi = locale.DateTimeFormat;
            var sb = new StringBuilder();
            foreach (var t in tokens)
            {
                if (t.Literal != null) { sb.Append(t.Literal); continue; }
                int n = t.Count;
                switch (t.Letter)
                {
                    case 'G': sb.Append("AD"); break;
                    case 'y':
                    case 'Y':
                        if (n == 2) sb.Append((dt.Year % 100).ToString("00", CultureInfo.InvariantCulture));
                        else sb.Append(dt.Year.ToString(new string('0', Math.Max(n, 1)), CultureInfo.InvariantCulture));
                        break;
                    case 'M':
                    case 'L':
                        if (n >= 4) sb.Append(dfi.MonthGenitiveNames[dt.Month - 1].Length > 0 && t.Letter == 'M' ? dfi.MonthNames[dt.Month - 1] : dfi.MonthNames[dt.Month - 1]);
                        else if (n == 3) sb.Append(dfi.AbbreviatedMonthNames[dt.Month - 1]);
                        else sb.Append(dt.Month.ToString(new string('0', n), CultureInfo.InvariantCulture));
                        break;
                    case 'd': sb.Append(dt.Day.ToString(new string('0', n), CultureInfo.InvariantCulture)); break;
                    case 'D': sb.Append(dt.DayOfYear.ToString(new string('0', n), CultureInfo.InvariantCulture)); break;
                    case 'E':
                        if (n >= 4) sb.Append(dfi.DayNames[(int)dt.DayOfWeek]);
                        else sb.Append(dfi.AbbreviatedDayNames[(int)dt.DayOfWeek]);
                        break;
                    case 'u':
                        {
                            int u = dt.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)dt.DayOfWeek;
                            sb.Append(u.ToString(new string('0', n), CultureInfo.InvariantCulture));
                            break;
                        }
                    case 'F': sb.Append(((dt.Day - 1) / 7 + 1).ToString(new string('0', n), CultureInfo.InvariantCulture)); break;
                    case 'w':
                        {
                            var c = Calendar.getInstance(); c.setTime(date);
                            sb.Append(c.get(Calendar.WEEK_OF_YEAR).ToString(new string('0', n), CultureInfo.InvariantCulture));
                            break;
                        }
                    case 'W':
                        {
                            var c = Calendar.getInstance(); c.setTime(date);
                            sb.Append(c.get(Calendar.WEEK_OF_MONTH).ToString(new string('0', n), CultureInfo.InvariantCulture));
                            break;
                        }
                    case 'a': sb.Append(dt.Hour < 12 ? "AM" : "PM"); break;
                    case 'H': sb.Append(dt.Hour.ToString(new string('0', n), CultureInfo.InvariantCulture)); break;
                    case 'k': sb.Append((dt.Hour == 0 ? 24 : dt.Hour).ToString(new string('0', n), CultureInfo.InvariantCulture)); break;
                    case 'K': sb.Append((dt.Hour % 12).ToString(new string('0', n), CultureInfo.InvariantCulture)); break;
                    case 'h': sb.Append((dt.Hour % 12 == 0 ? 12 : dt.Hour % 12).ToString(new string('0', n), CultureInfo.InvariantCulture)); break;
                    case 'm': sb.Append(dt.Minute.ToString(new string('0', n), CultureInfo.InvariantCulture)); break;
                    case 's': sb.Append(dt.Second.ToString(new string('0', n), CultureInfo.InvariantCulture)); break;
                    case 'S':
                        {
                            long ms = date.getTime() % 1000; if (ms < 0) ms += 1000;
                            sb.Append(ms.ToString(new string('0', n), CultureInfo.InvariantCulture));
                            break;
                        }
                    case 'z':
                    case 'Z':
                    case 'X':
                        {
                            var off = TimeZone.Default.GetUtcOffset(dt);
                            string sign = off < TimeSpan.Zero ? "-" : "+";
                            var a = off.Duration();
                            if (t.Letter == 'z') sb.Append("GMT" + sign + a.ToString("hh\\:mm"));
                            else if (t.Letter == 'X' && off == TimeSpan.Zero) sb.Append('Z');
                            else if (t.Letter == 'X' && n == 3) sb.Append(sign + a.ToString("hh\\:mm"));
                            else sb.Append(sign + a.ToString("hhmm"));
                            break;
                        }
                    default:
                        throw new IllegalArgumentException("Illegal pattern character '" + t.Letter + "'");
                }
            }
            return sb.ToString();
        }

        private static bool IsNumericToken(Token t)
        {
            if (t == null || t.Literal != null) return false;
            switch (t.Letter)
            {
                case 'M': case 'L': return t.Count <= 2;
                case 'E': case 'a': case 'G': case 'z': case 'Z': case 'X': return false;
                default: return true;
            }
        }

        public override JDate parse(string source)
        {
            if (source == null) throw new NullReferenceException();
            int pos = 0;
            int year = 1970, month = 0, day = 1, hour = 0, minute = 0, second = 0, ms = 0;
            int ampm = -1; bool hour12 = false;
            int? tzOffsetMin = null;
            for (int ti = 0; ti < tokens.Count; ti++)
            {
                var t = tokens[ti];
                if (t.Literal != null)
                {
                    if (pos + t.Literal.Length <= source.Length && string.CompareOrdinal(source, pos, t.Literal, 0, t.Literal.Length) == 0)
                    {
                        pos += t.Literal.Length;
                        continue;
                    }
                    // Java tolere les espaces si le litteral est un espace
                    throw new ParseException("Unparseable date: \"" + source + "\"", pos);
                }
                var next = ti + 1 < tokens.Count ? tokens[ti + 1] : null;
                bool adjacentNumeric = IsNumericToken(t) && IsNumericToken(next);
                if (IsNumericToken(t))
                {
                    int start = pos;
                    bool neg = false;
                    if (pos < source.Length && (source[pos] == '-' || source[pos] == '+') && (t.Letter == 'y'))
                    {
                        neg = source[pos] == '-'; pos++;
                    }
                    int maxLen = adjacentNumeric ? t.Count : int.MaxValue;
                    int digitsStart = pos;
                    while (pos < source.Length && pos - digitsStart < maxLen && source[pos] >= '0' && source[pos] <= '9') pos++;
                    if (pos == digitsStart) throw new ParseException("Unparseable date: \"" + source + "\"", start);
                    string num = source.Substring(digitsStart, pos - digitsStart);
                    if (!long.TryParse(num, NumberStyles.None, CultureInfo.InvariantCulture, out long lv) || lv > int.MaxValue)
                        throw new ParseException("Unparseable date: \"" + source + "\"", start);
                    int v = (int)lv;
                    if (neg) v = -v;
                    switch (t.Letter)
                    {
                        case 'y':
                        case 'Y':
                            if (t.Count <= 2 && num.Length == 2 && !neg)
                            {
                                // fenetre de 80 ans en arriere / 20 ans en avant
                                int now = DateTime.Now.Year;
                                int defaultCenturyStart = now - 80;
                                int ambiguous = defaultCenturyStart % 100;
                                v += (defaultCenturyStart / 100) * 100 + (v < ambiguous ? 100 : 0);
                            }
                            year = v; break;
                        case 'M': case 'L': month = v - 1; break;
                        case 'd': day = v; break;
                        case 'H': hour = v; break;
                        case 'k': hour = v == 24 ? 0 : v; break;
                        case 'K': hour = v; hour12 = true; break;
                        case 'h': hour = v == 12 ? 0 : v; hour12 = true; break;
                        case 'm': minute = v; break;
                        case 's': second = v; break;
                        case 'S': ms = v; break;
                        case 'D': month = 0; day = v; break;
                        default: break;
                    }
                }
                else
                {
                    var dfi = locale.DateTimeFormat;
                    switch (t.Letter)
                    {
                        case 'M':
                        case 'L':
                            {
                                int found = MatchName(source, ref pos, dfi.MonthNames, dfi.AbbreviatedMonthNames, dfi.MonthGenitiveNames, dfi.AbbreviatedMonthGenitiveNames);
                                if (found < 0) throw new ParseException("Unparseable date: \"" + source + "\"", pos);
                                month = found; break;
                            }
                        case 'E':
                            {
                                int found = MatchName(source, ref pos, dfi.DayNames, dfi.AbbreviatedDayNames);
                                if (found < 0) throw new ParseException("Unparseable date: \"" + source + "\"", pos);
                                break;
                            }
                        case 'a':
                            {
                                if (pos + 2 <= source.Length)
                                {
                                    string s2 = source.Substring(pos, 2).ToUpperInvariant();
                                    if (s2 == "AM") { ampm = 0; pos += 2; break; }
                                    if (s2 == "PM") { ampm = 1; pos += 2; break; }
                                }
                                throw new ParseException("Unparseable date: \"" + source + "\"", pos);
                            }
                        case 'z':
                        case 'Z':
                        case 'X':
                            {
                                int p0 = pos;
                                if (pos < source.Length && source[pos] == 'Z') { tzOffsetMin = 0; pos++; break; }
                                if (source.Length - pos >= 3 && source.Substring(pos, 3) == "GMT") pos += 3;
                                if (pos < source.Length && (source[pos] == '+' || source[pos] == '-'))
                                {
                                    int sign = source[pos] == '-' ? -1 : 1; pos++;
                                    int hs = pos; while (pos < source.Length && char.IsDigit(source[pos]) && pos - hs < 2) pos++;
                                    int hh = int.Parse(source.Substring(hs, pos - hs), CultureInfo.InvariantCulture);
                                    if (pos < source.Length && source[pos] == ':') pos++;
                                    int msx = pos; while (pos < source.Length && char.IsDigit(source[pos]) && pos - msx < 2) pos++;
                                    int mm = pos > msx ? int.Parse(source.Substring(msx, pos - msx), CultureInfo.InvariantCulture) : 0;
                                    tzOffsetMin = sign * (hh * 60 + mm);
                                }
                                else if (pos == p0) throw new ParseException("Unparseable date: \"" + source + "\"", pos);
                                break;
                            }
                        case 'G':
                            if (source.Length - pos >= 2) pos += 2;
                            break;
                    }
                }
            }
            if (hour12 && ampm == 1) hour += 12;
            if (!lenient)
            {
                if (month < 0 || month > 11 || day < 1 || day > DateTime.DaysInMonth(Math.Max(1, year), Math.Min(12, Math.Max(1, month + 1)))
                    || hour > 23 || minute > 59 || second > 59)
                    throw new ParseException("Unparseable date: \"" + source + "\"", 0);
            }
            var local = Calendar.Compose(year, month, day, hour, minute, second, ms);
            if (tzOffsetMin.HasValue)
            {
                var utc = local.AddMinutes(-tzOffsetMin.Value);
                return new JDate((long)(DateTime.SpecifyKind(utc, DateTimeKind.Utc) - DateTime.UnixEpoch).TotalMilliseconds);
            }
            return new JDate(TimeZone.FromLocal(local, zone));
        }

        private static int MatchName(string source, ref int pos, params string[][] nameSets)
        {
            int best = -1, bestLen = 0;
            foreach (var set in nameSets)
            {
                if (set == null) continue;
                for (int i = 0; i < set.Length; i++)
                {
                    string n = set[i];
                    if (string.IsNullOrEmpty(n)) continue;
                    if (pos + n.Length <= source.Length && string.Compare(source, pos, n, 0, n.Length, StringComparison.OrdinalIgnoreCase) == 0 && n.Length > bestLen)
                    {
                        best = i % 12; bestLen = n.Length;
                        if (set.Length == 7) best = i;
                    }
                }
            }
            if (best >= 0) pos += bestLen;
            return best;
        }
    }
}

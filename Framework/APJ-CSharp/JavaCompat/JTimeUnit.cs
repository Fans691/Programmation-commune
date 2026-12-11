using System;

namespace JavaCompat
{
    /// <summary>java.util.concurrent.TimeUnit</summary>
    public sealed class TimeUnit
    {
        private readonly long nanosPerUnit;
        private readonly string name;
        private TimeUnit(string name, long nanos) { this.name = name; nanosPerUnit = nanos; }

        public static readonly TimeUnit NANOSECONDS = new TimeUnit("NANOSECONDS", 1L);
        public static readonly TimeUnit MICROSECONDS = new TimeUnit("MICROSECONDS", 1000L);
        public static readonly TimeUnit MILLISECONDS = new TimeUnit("MILLISECONDS", 1000000L);
        public static readonly TimeUnit SECONDS = new TimeUnit("SECONDS", 1000000000L);
        public static readonly TimeUnit MINUTES = new TimeUnit("MINUTES", 60000000000L);
        public static readonly TimeUnit HOURS = new TimeUnit("HOURS", 3600000000000L);
        public static readonly TimeUnit DAYS = new TimeUnit("DAYS", 86400000000000L);

        /// <summary>convert(duree, uniteSource) : conversion vers cette unite (troncature).</summary>
        public long convert(long sourceDuration, TimeUnit sourceUnit)
        {
            if (sourceUnit.nanosPerUnit >= nanosPerUnit)
            {
                long ratio = sourceUnit.nanosPerUnit / nanosPerUnit;
                long max = long.MaxValue / ratio;
                if (sourceDuration > max) return long.MaxValue;
                if (sourceDuration < -max) return long.MinValue;
                return sourceDuration * ratio;
            }
            return sourceDuration / (nanosPerUnit / sourceUnit.nanosPerUnit);
        }
        public long toMillis(long d) { return MILLISECONDS.convert(d, this); }
        public long toSeconds(long d) { return SECONDS.convert(d, this); }
        public long toMinutes(long d) { return MINUTES.convert(d, this); }
        public long toHours(long d) { return HOURS.convert(d, this); }
        public long toDays(long d) { return DAYS.convert(d, this); }
        public void sleep(long d) { System.Threading.Thread.Sleep(TimeSpan.FromMilliseconds(toMillis(d))); }
        public override string ToString() { return name; }
    }
}

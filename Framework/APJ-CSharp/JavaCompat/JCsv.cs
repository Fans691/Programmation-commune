using System;
using System.Collections;
using System.IO;
using System.Text;

namespace JavaCompat
{
    /// <summary>org.apache.commons.csv.CSVFormat (DEFAULT : virgule, guillemets, CRLF, quoting minimal).</summary>
    public class CSVFormat
    {
        public static readonly CSVFormat DEFAULT = new CSVFormat(',', '"', "\r\n");
        public static readonly CSVFormat EXCEL = new CSVFormat(',', '"', "\r\n");

        public char Delimiter { get; }
        public char Quote { get; }
        public string RecordSeparator { get; }

        private CSVFormat(char delimiter, char quote, string recordSeparator)
        {
            Delimiter = delimiter; Quote = quote; RecordSeparator = recordSeparator;
        }

        public CSVFormat withDelimiter(char d) { return new CSVFormat(d, Quote, RecordSeparator); }
    }

    /// <summary>org.apache.commons.csv.CSVPrinter</summary>
    public class CSVPrinter : IDisposable
    {
        private readonly TextWriter @out;
        private readonly CSVFormat format;
        private bool newRecord = true;

        public CSVPrinter(TextWriter @out, CSVFormat format)
        {
            this.@out = @out;
            this.format = format;
        }

        private void Print(object value)
        {
            string s = value == null ? "" : JString.valueOf(value);
            if (!newRecord) @out.Write(format.Delimiter);
            bool quote = false;
            if (s.Length == 0)
            {
                if (newRecord) quote = true;
            }
            else
            {
                char c = s[0];
                if (newRecord && (c < 0x20 || (c > 0x21 && c < 0x23) || (c > 0x2B && c < 0x2D) || c > 0x7E)) quote = true;
                else if (c <= '#') quote = true;
                else
                {
                    foreach (char ch in s)
                    {
                        if (ch == '\n' || ch == '\r' || ch == format.Quote || ch == format.Delimiter) { quote = true; break; }
                    }
                    if (!quote && s[s.Length - 1] <= ' ') quote = true;
                }
            }
            if (quote)
            {
                var sb = new StringBuilder();
                sb.Append(format.Quote);
                foreach (char ch in s)
                {
                    if (ch == format.Quote) sb.Append(format.Quote);
                    sb.Append(ch);
                }
                sb.Append(format.Quote);
                @out.Write(sb.ToString());
            }
            else @out.Write(s);
            newRecord = false;
        }

        public void printRecord(params object[] values)
        {
            if (values != null) foreach (var v in values) Print(v);
            println();
        }

        public void printRecord(IEnumerable values)
        {
            foreach (var v in values) Print(v);
            println();
        }

        public void print(object value) { Print(value); }

        public void println()
        {
            @out.Write(format.RecordSeparator);
            newRecord = true;
        }

        public void flush() { @out.Flush(); }
        public void close() { @out.Flush(); @out.Dispose(); }
        public void Dispose() { close(); }
    }
}

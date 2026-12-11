using System;
using System.Text.RegularExpressions;

namespace JavaCompat
{
    /// <summary>java.util.regex.Pattern</summary>
    public sealed class Pattern
    {
        public const int UNIX_LINES = 1;
        public const int CASE_INSENSITIVE = 2;
        public const int COMMENTS = 4;
        public const int MULTILINE = 8;
        public const int LITERAL = 16;
        public const int DOTALL = 32;
        public const int UNICODE_CASE = 64;

        private readonly string javaPattern;
        private readonly int javaFlags;
        internal readonly Regex regex;
        internal readonly Regex regexEntier;

        private Pattern(string p, int flags)
        {
            if (p == null) throw new NullReferenceException();
            javaPattern = p;
            javaFlags = flags;
            string net = ((flags & LITERAL) != 0) ? Regex.Escape(p) : JRegex.ConvertPattern(p);
            RegexOptions o = RegexOptions.CultureInvariant;
            if ((flags & CASE_INSENSITIVE) != 0) o |= RegexOptions.IgnoreCase;
            if ((flags & COMMENTS) != 0) o |= RegexOptions.IgnorePatternWhitespace;
            if ((flags & MULTILINE) != 0) o |= RegexOptions.Multiline;
            if ((flags & DOTALL) != 0) o |= RegexOptions.Singleline;
            regex = new Regex(net, o);
            regexEntier = new Regex("^(?:" + net + ")\\z", o);
        }

        public static Pattern compile(string regex) { return new Pattern(regex, 0); }
        public static Pattern compile(string regex, int flags) { return new Pattern(regex, flags); }

        public static string quote(string s)
        {
            if (s == null) throw new NullReferenceException();
            int slashEIndex = s.IndexOf("\\E", StringComparison.Ordinal);
            if (slashEIndex == -1) return "\\Q" + s + "\\E";
            var sb = new System.Text.StringBuilder(s.Length * 2);
            sb.Append("\\Q");
            int current = 0;
            while ((slashEIndex = s.IndexOf("\\E", current, StringComparison.Ordinal)) != -1)
            {
                sb.Append(s, current, slashEIndex - current);
                current = slashEIndex + 2;
                sb.Append("\\E\\\\E\\Q");
            }
            sb.Append(s, current, s.Length - current);
            sb.Append("\\E");
            return sb.ToString();
        }

        public static bool matches(string regex, string input)
        {
            return compile(regex).matcher(input).matches();
        }

        public Matcher matcher(string input)
        {
            return new Matcher(this, input);
        }

        public string pattern() { return javaPattern; }
        public int flags() { return javaFlags; }
        public override string ToString() { return javaPattern; }

        public string[] split(string input) { return input.split(javaPattern); }
    }

    /// <summary>java.util.regex.Matcher</summary>
    public sealed class Matcher
    {
        private readonly Pattern pattern;
        private readonly string input;
        private Match current;
        private int searchFrom;

        internal Matcher(Pattern p, string input)
        {
            if (input == null) throw new NullReferenceException();
            this.pattern = p;
            this.input = input;
        }

        public bool matches()
        {
            Match m = pattern.regexEntier.Match(input);
            current = m.Success ? m : null;
            if (m.Success) searchFrom = m.Index + m.Length;
            return m.Success;
        }

        public bool lookingAt()
        {
            Match m = pattern.regex.Match(input);
            bool ok = m.Success && m.Index == 0;
            current = ok ? m : null;
            if (ok) searchFrom = m.Index + m.Length;
            return ok;
        }

        public bool find()
        {
            if (searchFrom > input.Length) { current = null; return false; }
            Match m = pattern.regex.Match(input, searchFrom);
            if (!m.Success) { current = null; searchFrom = input.Length + 1; return false; }
            current = m;
            searchFrom = (m.Length == 0) ? m.Index + 1 : m.Index + m.Length;
            return true;
        }

        public bool find(int start)
        {
            if (start < 0 || start > input.Length) throw new IndexOutOfBoundsException("Illegal start index");
            searchFrom = start;
            return find();
        }

        public Matcher reset() { current = null; searchFrom = 0; return this; }

        private Match Courant()
        {
            if (current == null) throw new IllegalStateException("No match found");
            return current;
        }

        public string group() { return Courant().Value; }

        public string group(int g)
        {
            Match m = Courant();
            if (g < 0 || g >= m.Groups.Count) throw new IndexOutOfBoundsException("No group " + g);
            Group gr = m.Groups[g];
            return gr.Success ? gr.Value : null;
        }

        public string group(string name)
        {
            Group gr = Courant().Groups[name];
            return gr.Success ? gr.Value : null;
        }

        public int groupCount() { return pattern.regex.GetGroupNumbers().Length - 1; }
        public int start() { return Courant().Index; }
        public int end() { Match m = Courant(); return m.Index + m.Length; }
        public int start(int g) { Group gr = Courant().Groups[g]; return gr.Success ? gr.Index : -1; }
        public int end(int g) { Group gr = Courant().Groups[g]; return gr.Success ? gr.Index + gr.Length : -1; }

        public string replaceAll(string replacement)
        {
            return pattern.regex.Replace(input, JRegex.ConvertReplacement(replacement));
        }

        public string replaceFirst(string replacement)
        {
            return pattern.regex.Replace(input, JRegex.ConvertReplacement(replacement), 1);
        }
    }
}

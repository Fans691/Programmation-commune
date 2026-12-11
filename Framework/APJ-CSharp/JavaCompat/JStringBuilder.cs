using System;
using System.Text;

namespace JavaCompat
{
    /// <summary>
    /// Methodes de java.lang.StringBuffer / StringBuilder (append(double) => "1.0", append(null) => "null"...).
    /// </summary>
    public static class JStringBuilderExtensions
    {
        public static StringBuilder append(this StringBuilder sb, object o) { return sb.Append(JString.valueOf(o)); }
        public static StringBuilder append(this StringBuilder sb, string s) { return sb.Append(s ?? "null"); }
        public static StringBuilder append(this StringBuilder sb, StringBuilder s) { return sb.Append(s == null ? "null" : s.ToString()); }
        public static StringBuilder append(this StringBuilder sb, char c) { return sb.Append(c); }
        public static StringBuilder append(this StringBuilder sb, char[] c) { return sb.Append(c); }
        public static StringBuilder append(this StringBuilder sb, char[] c, int offset, int len) { return sb.Append(c, offset, len); }
        public static StringBuilder append(this StringBuilder sb, string s, int start, int end) { return sb.Append(s, start, end - start); }
        public static StringBuilder append(this StringBuilder sb, int i) { return sb.Append(JString.valueOf(i)); }
        public static StringBuilder append(this StringBuilder sb, long l) { return sb.Append(JString.valueOf(l)); }
        public static StringBuilder append(this StringBuilder sb, double d) { return sb.Append(JString.valueOf(d)); }
        public static StringBuilder append(this StringBuilder sb, float f) { return sb.Append(JString.valueOf(f)); }
        public static StringBuilder append(this StringBuilder sb, bool b) { return sb.Append(JString.valueOf(b)); }
        public static string toString(this StringBuilder sb) { return sb.ToString(); }
        public static int length(this StringBuilder sb) { return sb.Length; }
        public static void setLength(this StringBuilder sb, int n)
        {
            if (n < sb.Length) sb.Length = n;
            else sb.Append('\0', n - sb.Length);
        }
        public static char charAt(this StringBuilder sb, int i)
        {
            if (i < 0 || i >= sb.Length) throw new StringIndexOutOfBoundsException("index " + i + ",length " + sb.Length);
            return sb[i];
        }
        public static void setCharAt(this StringBuilder sb, int i, char c) { sb[i] = c; }
        public static StringBuilder insert(this StringBuilder sb, int offset, object o) { return sb.Insert(offset, JString.valueOf(o)); }
        public static StringBuilder insert(this StringBuilder sb, int offset, string s) { return sb.Insert(offset, s ?? "null"); }
        public static StringBuilder insert(this StringBuilder sb, int offset, char c) { return sb.Insert(offset, c); }
        public static StringBuilder deleteCharAt(this StringBuilder sb, int i)
        {
            if (i < 0 || i >= sb.Length) throw new StringIndexOutOfBoundsException("index " + i + ",length " + sb.Length);
            return sb.Remove(i, 1);
        }
        public static StringBuilder delete(this StringBuilder sb, int start, int end)
        {
            if (end > sb.Length) end = sb.Length;
            if (start < 0 || start > end) throw new StringIndexOutOfBoundsException();
            return sb.Remove(start, end - start);
        }
        public static StringBuilder replace(this StringBuilder sb, int start, int end, string str)
        {
            if (end > sb.Length) end = sb.Length;
            sb.Remove(start, end - start);
            return sb.Insert(start, str);
        }
        public static StringBuilder reverse(this StringBuilder sb)
        {
            var arr = sb.ToString().ToCharArray();
            Array.Reverse(arr);
            sb.Clear();
            return sb.Append(arr);
        }
        public static int indexOf(this StringBuilder sb, string s) { return sb.ToString().IndexOf(s, StringComparison.Ordinal); }
        public static int lastIndexOf(this StringBuilder sb, string s) { return sb.ToString().LastIndexOf(s, StringComparison.Ordinal); }
        public static string substring(this StringBuilder sb, int start) { return sb.ToString().substring(start); }
        public static string substring(this StringBuilder sb, int start, int end) { return sb.ToString().substring(start, end); }
        public static bool isEmpty(this StringBuilder sb) { return sb.Length == 0; }
    }
}

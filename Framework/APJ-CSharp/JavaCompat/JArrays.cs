using System;

namespace JavaCompat
{
    /// <summary>Tableaux multidimensionnels Java (new T[a][b]) : tableaux de tableaux deja alloues.</summary>
    public static class JArrays
    {
        public static T[][] newMatrix<T>(int lignes, int colonnes)
        {
            if (lignes < 0 || colonnes < 0) throw new NegativeArraySizeException(lignes < 0 ? lignes : colonnes);
            T[][] m = new T[lignes][];
            for (int i = 0; i < lignes; i++) m[i] = new T[colonnes];
            return m;
        }

        public static T[][][] newCube<T>(int a, int b, int c)
        {
            T[][][] m = new T[a][][];
            for (int i = 0; i < a; i++) m[i] = newMatrix<T>(b, c);
            return m;
        }

        // ---------- java.util.Arrays ----------
        /// <summary>Arrays.asList : vue liste (copie modifiable en .NET).</summary>
        public static System.Collections.Generic.List<T> asList<T>(params T[] a) { return new System.Collections.Generic.List<T>(a); }

        public static void sort<T>(T[] a) { var l = new System.Collections.Generic.List<T>(a); JCollections.sort(l); l.CopyTo(a); }
        public static void sort<T>(T[] a, System.Collections.Generic.IComparer<T> c) { var l = new System.Collections.Generic.List<T>(a); JCollections.sort(l, c); l.CopyTo(a); }
        public static void sort<T>(T[] a, Comparison<T> c) { sort(a, System.Collections.Generic.Comparer<T>.Create(c)); }
        public static void fill<T>(T[] a, T v) { for (int i = 0; i < a.Length; i++) a[i] = v; }
        public static T[] copyOf<T>(T[] a, int n) { T[] r = new T[n]; Array.Copy(a, r, Math.Min(n, a.Length)); return r; }
        public static T[] copyOfRange<T>(T[] a, int de, int a2) { T[] r = new T[a2 - de]; Array.Copy(a, de, r, 0, Math.Min(a2, a.Length) - de); return r; }
        public static System.Collections.Generic.IEnumerable<T> stream<T>(T[] a) { return a; }
        public static bool equals<T>(T[] a, T[] b)
        {
            if (a == b) return true;
            if (a == null || b == null || a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (!Equals(a[i], b[i])) return false;
            return true;
        }

        /// <summary>Arrays.toString : [a, b, c] ("null" si tableau null).</summary>
        public static string toString<T>(T[] a)
        {
            if (a == null) return "null";
            var sb = new System.Text.StringBuilder("[");
            for (int i = 0; i < a.Length; i++) { if (i > 0) sb.Append(", "); sb.Append(JString.valueOf(a[i])); }
            return sb.Append(']').ToString();
        }

        public static int hashCode<T>(T[] a)
        {
            if (a == null) return 0;
            int h = 1;
            foreach (T x in a) h = 31 * h + (x == null ? 0 : x.GetHashCode());
            return h;
        }
    }

    /// <summary>java.lang.NegativeArraySizeException</summary>
    public class NegativeArraySizeException : Exception
    {
        public NegativeArraySizeException(int taille) : base(taille.ToString()) { }
    }
}

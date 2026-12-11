using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JavaCompat
{
    /// <summary>
    /// Methodes de java.util.List / Vector / ArrayList sur les listes .NET (List&lt;T&gt;).
    /// </summary>
    public static class JListExtensions
    {
        public static int size<T>(this ICollection<T> c) { return c.Count; }
        public static bool isEmpty<T>(this ICollection<T> c) { return c.Count == 0; }
        public static bool add<T>(this ICollection<T> c, T item) { if (c is ISet<T> s) return s.Add(item); c.Add(item); return true; }
        public static bool contains<T>(this ICollection<T> c, T item) { return c.Contains(item); }
        public static void clear<T>(this ICollection<T> c) { c.Clear(); }
        public static bool addAll<T>(this ICollection<T> c, IEnumerable<T> items)
        {
            bool changed = false;
            foreach (var i in items.ToList()) changed |= add(c, i);
            return changed;
        }
        public static bool removeAll<T>(this ICollection<T> c, IEnumerable<T> items)
        {
            bool changed = false;
            var set = items.ToList();
            foreach (var i in c.ToList()) if (set.Contains(i)) { c.Remove(i); changed = true; }
            return changed;
        }
        public static bool retainAll<T>(this ICollection<T> c, IEnumerable<T> items)
        {
            bool changed = false;
            var set = items.ToList();
            foreach (var i in c.ToList()) if (!set.Contains(i)) { c.Remove(i); changed = true; }
            return changed;
        }
        public static bool containsAll<T>(this ICollection<T> c, IEnumerable<T> items) { return items.All(c.Contains); }

        public static object[] toArray<T>(this ICollection<T> c)
        {
            var r = new object[c.Count];
            int i = 0;
            foreach (var x in c) r[i++] = x;
            return r;
        }

        /// <summary>toArray(T[] a) : copie dans un tableau du type demande (cast de chaque element).</summary>
        public static TA[] toArray<T, TA>(this ICollection<T> c, TA[] a)
        {
            var elementType = a.GetType().GetElementType();
            TA[] r = a.Length >= c.Count ? a : (TA[])Array.CreateInstance(elementType, c.Count);
            int i = 0;
            foreach (var x in c) r[i++] = (TA)(object)x;
            if (r.Length > c.Count) r[c.Count] = default;
            return r;
        }

        // ---- List
        public static T get<T>(this IList<T> l, int index)
        {
            if (index < 0 || index >= l.Count) throw new ArrayIndexOutOfBoundsException("Index " + index + " out of bounds for length " + l.Count);
            return l[index];
        }
        public static T set<T>(this IList<T> l, int index, T item)
        {
            if (index < 0 || index >= l.Count) throw new ArrayIndexOutOfBoundsException("Index " + index + " out of bounds for length " + l.Count);
            T old = l[index]; l[index] = item; return old;
        }
        public static void add<T>(this IList<T> l, int index, T item)
        {
            if (index < 0 || index > l.Count) throw new ArrayIndexOutOfBoundsException("Index: " + index + ", Size: " + l.Count);
            l.Insert(index, item);
        }
        /// <summary>remove(int index)</summary>
        public static T remove<T>(this IList<T> l, int index)
        {
            if (index < 0 || index >= l.Count) throw new ArrayIndexOutOfBoundsException("Index " + index + " out of bounds for length " + l.Count);
            T old = l[index]; l.RemoveAt(index); return old;
        }
        /// <summary>remove(Object o)</summary>
        public static bool remove<T>(this ICollection<T> l, T item) { return l.Remove(item); }
        public static int indexOf<T>(this IList<T> l, T item) { return l.IndexOf(item); }
        public static int lastIndexOf<T>(this IList<T> l, T item)
        {
            for (int i = l.Count - 1; i >= 0; i--) if (Equals(l[i], item)) return i;
            return -1;
        }
        public static List<T> subList<T>(this IList<T> l, int from, int to)
        {
            if (from < 0 || to > l.Count || from > to) throw new ArrayIndexOutOfBoundsException();
            return l.Skip(from).Take(to - from).ToList();
        }
        public static bool addAll<T>(this IList<T> l, int index, IEnumerable<T> items)
        {
            var list = items.ToList();
            for (int i = 0; i < list.Count; i++) l.Insert(index + i, list[i]);
            return list.Count > 0;
        }
        public static void sort<T>(this List<T> l, IComparer<T> cmp) { JCollections.sort(l, cmp); }
        public static void sort<T>(this List<T> l, Comparison<T> cmp) { JCollections.sort(l, cmp); }

        // ---- Vector
        public static T elementAt<T>(this IList<T> l, int index) { return get(l, index); }
        public static void addElement<T>(this IList<T> l, T item) { l.Add(item); }
        public static void insertElementAt<T>(this IList<T> l, T item, int index) { add(l, index, item); }
        public static void removeElementAt<T>(this IList<T> l, int index) { remove(l, index); }
        public static bool removeElement<T>(this IList<T> l, T item) { return l.Remove(item); }
        public static void setElementAt<T>(this IList<T> l, T item, int index) { set(l, index, item); }
        public static void removeAllElements<T>(this IList<T> l) { l.Clear(); }
        public static T firstElement<T>(this IList<T> l) { if (l.Count == 0) throw new NoSuchElementException(); return l[0]; }
        public static T lastElement<T>(this IList<T> l) { if (l.Count == 0) throw new NoSuchElementException(); return l[l.Count - 1]; }
        public static T getFirst<T>(this IList<T> l) { return firstElement(l); }
        public static T getLast<T>(this IList<T> l) { return lastElement(l); }
        public static void setSize<T>(this List<T> l, int n)
        {
            if (n < l.Count) l.RemoveRange(n, l.Count - n);
            else while (l.Count < n) l.Add(default);
        }

        /// <summary>Vector.copyInto(Object[]) : copie les elements (avec cast vers le type du tableau).</summary>
        public static void copyInto<T, TA>(this IList<T> l, TA[] array)
        {
            for (int i = 0; i < l.Count; i++) array[i] = (TA)(object)l[i];
        }

        public static JIterator<T> iterator<T>(this IEnumerable<T> c) { return new JIterator<T>(c); }

        public static string toString<T>(this IEnumerable<T> c) { return JCollections.ToJavaString(c); }
    }

    /// <summary>java.util.Iterator</summary>
    public class JIterator<T>
    {
        private readonly List<T> snapshot;
        private readonly ICollection<T> source;
        private int index;
        public JIterator(IEnumerable<T> c) { snapshot = c.ToList(); source = c as ICollection<T>; }
        public bool hasNext() { return index < snapshot.Count; }
        public T next()
        {
            if (index >= snapshot.Count) throw new NoSuchElementException();
            return snapshot[index++];
        }
        public void remove() { source?.Remove(snapshot[index - 1]); }
    }

    /// <summary>java.util.Map sur les IDictionary .NET : get() renvoie null si absent.</summary>
    public static class JMapExtensions
    {
        public static V get<K, V>(this IDictionary<K, V> m, object key)
        {
            if (key == null) return default;
            if (key is K k && m.TryGetValue(k, out V v)) return v;
            return default;
        }
        public static V getOrDefault<K, V>(this IDictionary<K, V> m, object key, V def)
        {
            if (key is K k && m.TryGetValue(k, out V v)) return v;
            return def;
        }
        public static V put<K, V>(this IDictionary<K, V> m, K key, V value)
        {
            m.TryGetValue(key, out V old);
            m[key] = value;
            return old;
        }
        public static V putIfAbsent<K, V>(this IDictionary<K, V> m, K key, V value)
        {
            if (m.TryGetValue(key, out V old) && old != null) return old;
            m[key] = value;
            return default;
        }
        public static void putAll<K, V>(this IDictionary<K, V> m, IDictionary<K, V> other)
        {
            foreach (var kv in other) m[kv.Key] = kv.Value;
        }
        public static V computeIfAbsent<K, V>(this IDictionary<K, V> m, K key, Func<K, V> f)
        {
            if (m.TryGetValue(key, out V old) && old != null) return old;
            V v = f(key);
            if (v != null) m[key] = v;
            return v;
        }
        public static V merge<K, V>(this IDictionary<K, V> m, K key, V value, Func<V, V, V> f)
        {
            if (m.TryGetValue(key, out V old) && old != null) { V n = f(old, value); if (n == null) m.Remove(key); else m[key] = n; return n; }
            m[key] = value; return value;
        }
        public static bool containsKey<K, V>(this IDictionary<K, V> m, object key) { return key is K k && m.ContainsKey(k); }
        public static bool containsValue<K, V>(this IDictionary<K, V> m, V value) { return m.Values.Contains(value); }
        public static V remove<K, V>(this IDictionary<K, V> m, K key)
        {
            if (key == null) return default;
            if (m.TryGetValue(key, out V old)) { m.Remove(key); return old; }
            return default;
        }
        public static int size<K, V>(this IDictionary<K, V> m) { return m.Count; }
        public static bool isEmpty<K, V>(this IDictionary<K, V> m) { return m.Count == 0; }
        public static void clear<K, V>(this IDictionary<K, V> m) { m.Clear(); }
        public static ICollection<K> keySet<K, V>(this IDictionary<K, V> m) { return m.Keys.ToList(); }
        public static ICollection<V> values<K, V>(this IDictionary<K, V> m) { return m.Values.ToList(); }
        public static ICollection<KeyValuePair<K, V>> entrySet<K, V>(this IDictionary<K, V> m) { return m.ToList(); }
        // java.util.TreeMap (SortedDictionary) : premiere / derniere cle et entree
        public static K firstKey<K, V>(this SortedDictionary<K, V> m) { if (m.Count == 0) throw new NoSuchElementException(); return m.Keys.First(); }
        public static K lastKey<K, V>(this SortedDictionary<K, V> m) { if (m.Count == 0) throw new NoSuchElementException(); return m.Keys.Last(); }
        public static KeyValuePair<K, V> firstEntry<K, V>(this SortedDictionary<K, V> m) { if (m.Count == 0) throw new NullReferenceException(); return m.First(); }
        public static KeyValuePair<K, V> lastEntry<K, V>(this SortedDictionary<K, V> m) { if (m.Count == 0) throw new NullReferenceException(); return m.Last(); }
        public static void forEach<K, V>(this IDictionary<K, V> m, Action<K, V> a) { foreach (var kv in m.ToList()) a(kv.Key, kv.Value); }

        public static K getKey<K, V>(this KeyValuePair<K, V> e) { return e.Key; }
        public static V getValue<K, V>(this KeyValuePair<K, V> e) { return e.Value; }
    }

    /// <summary>java.util.Arrays / java.util.Collections</summary>
    public static class JCollections
    {
        /// <summary>Cast Java brut (List)x : la meme instance si c'est deja une List&lt;object&gt;, sinon une copie.</summary>
        public static List<object> raw(object o)
        {
            if (o == null) return null;
            if (o is List<object> l) return l;
            if (o is System.Collections.IEnumerable e) return e.Cast<object>().ToList();
            throw new InvalidCastException(o.GetType().FullName + " cannot be cast to java.util.List");
        }

        /// <summary>Tri stable (Java utilise un tri stable pour les objets).</summary>
        public static void sort<T>(List<T> list, IComparer<T> cmp)
        {
            cmp ??= Comparer<T>.Default;
            var sorted = list.Select((x, i) => (x, i)).OrderBy(p => p.x, cmp).ThenBy(p => p.i).Select(p => p.x).ToList();
            list.Clear(); list.AddRange(sorted);
        }
        public static void sort<T>(List<T> list, Comparison<T> cmp) { sort(list, Comparer<T>.Create(cmp)); }
        public static void sort<T>(List<T> list) { sort(list, (IComparer<T>)null); }
        public static void sort<T>(T[] arr, IComparer<T> cmp)
        {
            cmp ??= Comparer<T>.Default;
            var sorted = arr.Select((x, i) => (x, i)).OrderBy(p => p.x, cmp).ThenBy(p => p.i).Select(p => p.x).ToArray();
            Array.Copy(sorted, arr, arr.Length);
        }
        public static void sort<T>(T[] arr, Comparison<T> cmp) { sort(arr, Comparer<T>.Create(cmp)); }
        public static void sort<T>(T[] arr) { sort(arr, (IComparer<T>)null); }
        public static void sort(string[] arr) { sort(arr, Comparer<string>.Create((a, b) => a.compareTo(b))); }
        public static void sort(List<string> list) { sort(list, Comparer<string>.Create((a, b) => a.compareTo(b))); }

        public static void reverse<T>(List<T> list) { list.Reverse(); }
        public static List<T> asList<T>(params T[] items) { return new List<T>(items); }
        public static List<T> emptyList<T>() { return new List<T>(); }
        public static List<T> singletonList<T>(T item) { return new List<T> { item }; }
        public static List<T> unmodifiableList<T>(List<T> l) { return l; }
        public static T max<T>(IEnumerable<T> c) { return c.Max(); }
        public static T min<T>(IEnumerable<T> c) { return c.Min(); }

        public static void fill<T>(T[] arr, T value) { for (int i = 0; i < arr.Length; i++) arr[i] = value; }
        public static T[] copyOf<T>(T[] arr, int newLength)
        {
            var r = (T[])Array.CreateInstance(arr.GetType().GetElementType(), newLength);
            Array.Copy(arr, r, Math.Min(arr.Length, newLength));
            return r;
        }
        public static T[] copyOfRange<T>(T[] arr, int from, int to)
        {
            var r = (T[])Array.CreateInstance(arr.GetType().GetElementType(), to - from);
            Array.Copy(arr, from, r, 0, Math.Min(arr.Length - from, to - from));
            return r;
        }
        public static bool equals<T>(T[] a, T[] b)
        {
            if (a == b) return true;
            if (a == null || b == null || a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (!Equals(a[i], b[i])) return false;
            return true;
        }
        public static string toString<T>(T[] a)
        {
            if (a == null) return "null";
            return ToJavaString(a);
        }

        public static string ToJavaString<T>(IEnumerable<T> c)
        {
            var sb = new StringBuilder("[");
            bool first = true;
            foreach (var x in c)
            {
                if (!first) sb.Append(", ");
                sb.Append(JString.valueOf(x));
                first = false;
            }
            return sb.Append(']').ToString();
        }
    }

    /// <summary>System.arraycopy</summary>
    public static class JSystem
    {
        /// <summary>System.identityHashCode : hash d'identite (ignore une redefinition de GetHashCode).</summary>
        public static int identityHashCode(object o) { return o == null ? 0 : System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o); }
        public static void arraycopy(Array src, int srcPos, Array dest, int destPos, int length)
        {
            Array.Copy(src, srcPos, dest, destPos, length);
        }
        public static long currentTimeMillis() { return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(); }
        public static long nanoTime() { return System.Diagnostics.Stopwatch.GetTimestamp() * (1000000000L / System.Diagnostics.Stopwatch.Frequency); }
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> proprietes = new System.Collections.Concurrent.ConcurrentDictionary<string, string>(StringComparer.Ordinal);

        /// <summary>System.setProperty : equivalent des -Dcle=valeur de la JVM (ex. jboss.server.base.dir), prioritaire sur l'environnement.</summary>
        public static string setProperty(string key, string value)
        {
            if (key == null) throw new NullReferenceException();
            proprietes.TryGetValue(key, out string ancien);
            if (value == null) throw new NullReferenceException();
            proprietes[key] = value;
            return ancien;
        }

        public static string clearProperty(string key)
        {
            proprietes.TryRemove(key, out string ancien);
            return ancien;
        }

        public static string getProperty(string key)
        {
            if (key != null && proprietes.TryGetValue(key, out string defini)) return defini;
            switch (key)
            {
                case "user.dir": return Environment.CurrentDirectory;
                case "user.home": return Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                case "java.io.tmpdir": return System.IO.Path.GetTempPath();
                case "line.separator": return Environment.NewLine;
                case "file.separator": return System.IO.Path.DirectorySeparatorChar.ToString();
                case "os.name": return Environment.OSVersion.Platform.ToString();
                case "user.name": return Environment.UserName;
                default: return Environment.GetEnvironmentVariable(key);
            }
        }
        public static string getProperty(string key, string def) { return getProperty(key) ?? def; }
        public static string getenv(string key) { return Environment.GetEnvironmentVariable(key); }
        public static string lineSeparator() { return Environment.NewLine; }
        public static void gc() { GC.Collect(); }
    }
}

namespace JavaCompat
{
    /// <summary>java.util.Hashtable brute (non generique) : System.Collections.Hashtable.</summary>
    public static class JHashtableExtensions
    {
        public static object get(this System.Collections.Hashtable m, object key) { return key == null ? null : m[key]; }
        public static object put(this System.Collections.Hashtable m, object key, object value)
        {
            object old = m[key];
            m[key] = value;
            return old;
        }
        public static bool containsKey(this System.Collections.Hashtable m, object key) { return key != null && m.Contains(key); }
        public static object remove(this System.Collections.Hashtable m, object key)
        {
            object old = m[key];
            m.Remove(key);
            return old;
        }
        public static int size(this System.Collections.Hashtable m) { return m.Count; }
        public static bool isEmpty(this System.Collections.Hashtable m) { return m.Count == 0; }
        public static void clear(this System.Collections.Hashtable m) { m.Clear(); }
        public static System.Collections.ICollection keySet(this System.Collections.Hashtable m) { return new System.Collections.ArrayList(m.Keys); }
        public static System.Collections.ICollection values(this System.Collections.Hashtable m) { return new System.Collections.ArrayList(m.Values); }
    }
}

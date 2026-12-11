using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace JavaCompat
{
    /// <summary>
    /// Equivalents de java.lang.Class / java.lang.reflect pour la reflexion .NET.
    /// - Class.forName(nom) cherche le type dans tous les assemblies charges (nom complet "package.Classe").
    /// - getMethod/getDeclaredField levent NoSuchMethodException/NoSuchFieldException comme Java.
    /// </summary>
    public static class JClass
    {
        private static readonly ConcurrentDictionary<string, Type> cache = new ConcurrentDictionary<string, Type>();

        public const BindingFlags DeclaredFlags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        public static Type forName(string name)
        {
            if (name == null) throw new NullReferenceException();
            if (cache.TryGetValue(name, out Type t)) return t;
            t = Type.GetType(name, false);
            if (t == null)
            {
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    try { t = asm.GetType(name, false); } catch { t = null; }
                    if (t != null) break;
                }
            }
            if (t == null)
            {
                // classes internes Java "A$B" => .NET "A+B"
                string alt = name.Replace('$', '+');
                if (alt != name)
                    foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        try { t = asm.GetType(alt, false); } catch { t = null; }
                        if (t != null) break;
                    }
            }
            if (t == null) throw new ClassNotFoundException(name);
            cache[name] = t;
            return t;
        }

        /// <summary>Class.newInstance()</summary>
        public static object newInstance(Type t)
        {
            if (t == null) throw new NullReferenceException();
            if (t.IsAbstract || t.IsInterface) throw new InstantiationException(t.FullName);
            try { return Activator.CreateInstance(t, true); }
            catch (MissingMethodException) { throw new InstantiationException(t.FullName); }
            catch (TargetInvocationException e) { throw e.InnerException ?? e; }
        }
        public static T newInstance<T>(Type t) { return (T)newInstance(t); }

        /// <summary>getName() : nom complet .NET ("bean.ClassMAPTable").</summary>
        public static string getName(Type t) { return javaName(t); }

        /// <summary>
        /// Nom du type tel que Java Class.getName() le renverrait ("int", "double", "java.lang.String",
        /// "java.sql.Date"...). Utilise partout ou le code Java compare des noms de types.
        /// </summary>
        public static string javaName(Type t)
        {
            if (t == null) return null;
            if (t == typeof(int)) return "int";
            if (t == typeof(double)) return "double";
            if (t == typeof(float)) return "float";
            if (t == typeof(short)) return "short";
            if (t == typeof(long)) return "long";
            if (t == typeof(bool)) return "boolean";
            if (t == typeof(sbyte) || t == typeof(byte)) return "byte";
            if (t == typeof(char)) return "char";
            if (t == typeof(string)) return "java.lang.String";
            if (t == typeof(object)) return "java.lang.Object";
            if (t == typeof(Date)) return "java.sql.Date";
            if (t == typeof(Timestamp)) return "java.sql.Timestamp";
            if (t == typeof(Time)) return "java.sql.Time";
            if (t == typeof(JDate)) return "java.util.Date";
            if (t == typeof(int?)) return "java.lang.Integer";
            if (t == typeof(double?)) return "java.lang.Double";
            if (t == typeof(float?)) return "java.lang.Float";
            if (t == typeof(long?)) return "java.lang.Long";
            if (t == typeof(short?)) return "java.lang.Short";
            if (t == typeof(bool?)) return "java.lang.Boolean";
            if (t == typeof(decimal) || t == typeof(BigDecimal)) return "java.math.BigDecimal";
            if (t == typeof(Blob)) return "java.sql.Blob";
            if (t.IsArray)
            {
                var e = t.GetElementType();
                if (e == typeof(int)) return "[I";
                if (e == typeof(double)) return "[D";
                if (e == typeof(byte)) return "[B";
                return "[L" + javaName(e) + ";";
            }
            return t.FullName;
        }

        /// <summary>getSimpleName() Java ("int", "String", "Date"...).</summary>
        public static string javaSimpleName(Type t)
        {
            if (t == null) return null;
            if (t.IsArray) return javaSimpleName(t.GetElementType()) + "[]";
            string n = javaName(t);
            int i = n.LastIndexOf('.');
            return i >= 0 ? n.Substring(i + 1) : n;
        }
        public static string getSimpleName(Type t) { return javaSimpleName(t); }
        public static string getPackageName(Type t) { return t.Namespace; }

        /// <summary>getDeclaredFields() : champs declares (instance et static), dans l'ordre de declaration.</summary>
        public static FieldInfo[] getDeclaredFields(Type t)
        {
            return t.GetFields(DeclaredFlags)
                .Where(f => !f.Name.Contains("<") && !IsCompilerGenerated(f))
                .OrderBy(f => f.MetadataToken)
                .ToArray();
        }
        /// <summary>getFields() : champs publics, y compris herites.</summary>
        public static FieldInfo[] getFields(Type t)
        {
            return t.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy)
                .Where(f => !f.Name.Contains("<")).ToArray();
        }

        private static bool IsCompilerGenerated(FieldInfo f)
        {
            return f.GetCustomAttribute<System.Runtime.CompilerServices.CompilerGeneratedAttribute>() != null;
        }

        public static FieldInfo getDeclaredField(Type t, string name)
        {
            var f = t.GetField(name, DeclaredFlags);
            if (f == null) throw new NoSuchFieldException(name);
            return f;
        }

        public static FieldInfo getField(Type t, string name)
        {
            var f = t.GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
            if (f == null) throw new NoSuchFieldException(name);
            return f;
        }

        /// <summary>getMethod(nom, types...) : methode publique (heritee incluse).</summary>
        public static MethodInfo getMethod(Type t, string name, params Type[] parameterTypes)
        {
            parameterTypes ??= Type.EmptyTypes;
            MethodInfo m = null;
            try
            {
                m = t.GetMethod(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy, null, parameterTypes, null);
            }
            catch (AmbiguousMatchException)
            {
                m = t.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy)
                    .FirstOrDefault(x => x.Name == name && x.GetParameters().Select(p => p.ParameterType).SequenceEqual(parameterTypes));
            }
            if (m == null) throw new NoSuchMethodException(t.FullName + "." + name + "(" + string.Join(", ", parameterTypes.Select(p => p.FullName)) + ")");
            return m;
        }

        public static MethodInfo getDeclaredMethod(Type t, string name, params Type[] parameterTypes)
        {
            parameterTypes ??= Type.EmptyTypes;
            var m = t.GetMethod(name, DeclaredFlags, null, parameterTypes, null);
            if (m == null) throw new NoSuchMethodException(t.FullName + "." + name);
            return m;
        }

        public static MethodInfo[] getMethods(Type t)
        {
            return t.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
        }

        public static MethodInfo[] getDeclaredMethods(Type t)
        {
            return t.GetMethods(DeclaredFlags).Where(m => !m.IsSpecialName).ToArray();
        }

        /// <summary>Method.invoke : les exceptions de la methode sont relancees telles quelles (InvocationTargetException en Java).</summary>
        public static object invoke(MethodInfo m, object target, params object[] args)
        {
            try { return m.Invoke(m.IsStatic ? null : target, args ?? new object[0]); }
            catch (TargetInvocationException e) { throw new InvocationTargetException(e.InnerException); }
            catch (ArgumentException e) { throw new IllegalArgumentException(e.Message, e); }
        }

        public static ConstructorInfo getConstructor(Type t, params Type[] parameterTypes)
        {
            var c = t.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, parameterTypes ?? Type.EmptyTypes, null);
            if (c == null) throw new NoSuchMethodException(t.FullName + ".<init>");
            return c;
        }

        public static object newInstance(ConstructorInfo c, params object[] args)
        {
            try { return c.Invoke(args); }
            catch (TargetInvocationException e) { throw new InvocationTargetException(e.InnerException); }
        }

        /// <summary>Class.isInstance</summary>
        public static bool isInstance(Type t, object o) { return o != null && t.IsInstanceOfType(o); }
        public static bool isAssignableFrom(Type t, Type other) { return t.IsAssignableFrom(other); }

        /// <summary>Array.newInstance(type, n)</summary>
        public static Array newArray(Type elementType, int length) { return Array.CreateInstance(elementType, length); }

        /// <summary>Lecture d'une ressource (getResourceAsStream) : fichier relatif au repertoire de l'application.</summary>
        public static Stream getResourceAsStream(string name)
        {
            string n = name.TrimStart('/');
            foreach (var dir in new[] { AppContext.BaseDirectory, Environment.CurrentDirectory })
            {
                var p = Path.Combine(dir, n);
                if (File.Exists(p)) return File.OpenRead(p);
            }
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (asm.IsDynamic) continue;
                string res;
                try { res = asm.GetManifestResourceNames().FirstOrDefault(r => r.EndsWith(n.Replace('/', '.'), StringComparison.OrdinalIgnoreCase)); }
                catch { continue; }
                if (res != null) return asm.GetManifestResourceStream(res);
            }
            return null;
        }
    }

    /// <summary>Extensions de FieldInfo / Type facon java.lang.reflect.</summary>
    public static class JReflectExtensions
    {
        public static string getName(this FieldInfo f) { return f.Name; }
        public static Type getType(this FieldInfo f) { return f.FieldType; }
        public static object get(this FieldInfo f, object o) { return f.GetValue(f.IsStatic ? null : o); }
        public static void set(this FieldInfo f, object o, object v) { f.SetValue(f.IsStatic ? null : o, v); }
        public static void setAccessible(this FieldInfo f, bool b) { }
        public static void setAccessible(this MethodInfo m, bool b) { }
        public static string getName(this MethodInfo m) { return m.Name; }
        public static Type getReturnType(this MethodInfo m) { return m.ReturnType; }
        public static Type[] getParameterTypes(this MethodInfo m) { return m.GetParameters().Select(p => p.ParameterType).ToArray(); }
        public static int getParameterCount(this MethodInfo m) { return m.GetParameters().Length; }
        public static object invoke(this MethodInfo m, object target, params object[] args) { return JClass.invoke(m, target, args); }
        public static Type getDeclaringClass(this MemberInfo m) { return m.DeclaringType; }
        public static T getAnnotation<T>(this MemberInfo m) where T : Attribute { return m.GetCustomAttribute<T>(true); }
        public static bool isAnnotationPresent<T>(this MemberInfo m) where T : Attribute { return m.GetCustomAttribute<T>(true) != null; }
        public static T getAnnotation<T>(this Type t) where T : Attribute { return t.GetCustomAttribute<T>(true); }
        public static bool isAnnotationPresent<T>(this Type t) where T : Attribute { return t.GetCustomAttribute<T>(true) != null; }
        public static string getName(this Type t) { return JClass.javaName(t); }
        public static string getSimpleName(this Type t) { return JClass.javaSimpleName(t); }
        public static Type getSuperclass(this Type t) { return t.BaseType; }
        public static FieldInfo[] getDeclaredFields(this Type t) { return JClass.getDeclaredFields(t); }
        public static FieldInfo getDeclaredField(this Type t, string n) { return JClass.getDeclaredField(t, n); }
        public static MethodInfo getMethod(this Type t, string name, params Type[] p) { return JClass.getMethod(t, name, p); }
        public static MethodInfo getDeclaredMethod(this Type t, string name, params Type[] p) { return JClass.getDeclaredMethod(t, name, p); }
        public static MethodInfo[] getMethods(this Type t) { return JClass.getMethods(t); }
        public static MethodInfo[] getDeclaredMethods(this Type t) { return JClass.getDeclaredMethods(t); }
        public static object newInstance(this Type t) { return JClass.newInstance(t); }
        public static Stream getResourceAsStream(this Type t, string nom) { return JClass.getResourceAsStream(nom.StartsWith("/") ? nom.Substring(1) : nom); }
        public static ConstructorInfo getConstructor(this Type t, params Type[] p) { return JClass.getConstructor(t, p); }
        public static ConstructorInfo getDeclaredConstructor(this Type t, params Type[] p) { return JClass.getConstructor(t, p); }
        /// <summary>Constructor.newInstance(args) : exception du constructeur enveloppee dans InvocationTargetException.</summary>
        public static object newInstance(this ConstructorInfo c, params object[] args)
        {
            try { return c.Invoke(args ?? new object[0]); }
            catch (TargetInvocationException e) { throw new InvocationTargetException(e.InnerException); }
        }
        public static T[] clone<T>(this T[] a) { return (T[])a.Clone(); }
        public static bool isInstance(this Type t, object o) { return JClass.isInstance(t, o); }
        public static bool isAssignableFrom(this Type t, Type o) { return t.IsAssignableFrom(o); }
        public static bool isArray(this Type t) { return t.IsArray; }
        public static bool isPrimitive(this Type t) { return t.IsPrimitive; }
        public static Type getComponentType(this Type t) { return t.GetElementType(); }
    }

    /// <summary>java.util.Properties (fichier .properties cle=valeur).</summary>
    public class Properties : Dictionary<string, string>
    {
        public Properties() : base(StringComparer.Ordinal) { }

        public string getProperty(string key)
        {
            if (key == null) throw new NullReferenceException();
            return TryGetValue(key, out string v) ? v : null;
        }
        public string getProperty(string key, string def) { return getProperty(key) ?? def; }
        public object setProperty(string key, string value) { TryGetValue(key, out string old); this[key] = value; return old; }
        public new object put(string key, string value) { return setProperty(key, value); }
        public ICollection<string> stringPropertyNames() { return Keys.ToList(); }

        public void load(Stream s) { load(new StreamReader(s, Encoding.Latin1)); }

        public void load(TextReader reader)
        {
            string line;
            var sb = new StringBuilder();
            while ((line = reader.ReadLine()) != null)
            {
                string l = line.TrimStart();
                if (sb.Length == 0 && (l.Length == 0 || l[0] == '#' || l[0] == '!')) continue;
                // continuation avec '\' en fin de ligne (nombre impair)
                int bs = 0;
                for (int i = l.Length - 1; i >= 0 && l[i] == '\\'; i--) bs++;
                if (bs % 2 == 1)
                {
                    sb.Append(l, 0, l.Length - 1);
                    continue;
                }
                sb.Append(l);
                ParseLine(sb.ToString());
                sb.Clear();
            }
            if (sb.Length > 0) ParseLine(sb.ToString());
        }

        private void ParseLine(string l)
        {
            int i = 0;
            var key = new StringBuilder();
            while (i < l.Length)
            {
                char c = l[i];
                if (c == '\\' && i + 1 < l.Length) { key.Append(Unescape(l, ref i)); continue; }
                if (c == '=' || c == ':' || c == ' ' || c == '\t' || c == '\f') break;
                key.Append(c); i++;
            }
            while (i < l.Length && (l[i] == ' ' || l[i] == '\t' || l[i] == '\f')) i++;
            if (i < l.Length && (l[i] == '=' || l[i] == ':')) i++;
            while (i < l.Length && (l[i] == ' ' || l[i] == '\t' || l[i] == '\f')) i++;
            var val = new StringBuilder();
            while (i < l.Length)
            {
                if (l[i] == '\\' && i + 1 < l.Length) { val.Append(Unescape(l, ref i)); continue; }
                val.Append(l[i]); i++;
            }
            this[key.ToString()] = val.ToString();
        }

        private static string Unescape(string l, ref int i)
        {
            char n = l[i + 1];
            i += 2;
            switch (n)
            {
                case 't': return "\t";
                case 'n': return "\n";
                case 'r': return "\r";
                case 'f': return "\f";
                case 'u':
                    if (i + 4 <= l.Length)
                    {
                        string hex = l.Substring(i, 4);
                        i += 4;
                        return ((char)Convert.ToInt32(hex, 16)).ToString();
                    }
                    return "u";
                default: return n.ToString();
            }
        }

        public void store(TextWriter w, string comments)
        {
            if (comments != null) w.WriteLine("#" + comments);
            w.WriteLine("#" + new JDate().ToString());
            foreach (var kv in this) w.WriteLine(kv.Key + "=" + kv.Value);
            w.Flush();
        }
        public void store(Stream s, string comments) { var w = new StreamWriter(s, Encoding.Latin1); store(w, comments); }
    }

    /// <summary>java.util.ResourceBundle (bundle .properties)</summary>
    public class ResourceBundle
    {
        private readonly Properties props;
        private ResourceBundle(Properties p) { props = p; }
        public static ResourceBundle getBundle(string baseName) { return getBundle(baseName, Locale.Default); }
        public static ResourceBundle getBundle(string baseName, System.Globalization.CultureInfo loc)
        {
            var p = new Properties();
            string path = baseName.Replace('.', '/');
            var candidates = new List<string>();
            if (loc != null && !string.IsNullOrEmpty(loc.Name))
            {
                candidates.Add(path + "_" + loc.Name.Replace('-', '_') + ".properties");
                candidates.Add(path + "_" + loc.TwoLetterISOLanguageName + ".properties");
            }
            candidates.Add(path + ".properties");
            foreach (var c in candidates)
            {
                var s = JClass.getResourceAsStream(c);
                if (s != null) { using (s) p.load(new StreamReader(s, Encoding.UTF8)); return new ResourceBundle(p); }
            }
            throw new MissingResourceException("Can't find bundle for base name " + baseName);
        }
        public string getString(string key)
        {
            var v = props.getProperty(key);
            if (v == null) throw new MissingResourceException("Can't find resource for key " + key);
            return v;
        }
        public bool containsKey(string key) { return props.ContainsKey(key); }
        public ICollection<string> keySet() { return props.Keys.ToList(); }
    }

    public class MissingResourceException : Exception
    {
        public MissingResourceException(string m) : base(m) { }
    }
}

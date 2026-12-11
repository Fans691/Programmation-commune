using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;

namespace JavaCompat
{
    /// <summary>
    /// com.google.gson.Gson (comportement par defaut de Gson) :
    /// - serialisation par reflexion sur les champs (classe puis superclasses), champs static et [NonSerialized] exclus ;
    /// - champs null omis dans les objets (serializeNulls = false) ;
    /// - echappement HTML (&lt; &gt; &amp; = ') en < ... ;
    /// - double au format Java (1.0).
    /// Un champ C# prefixe par '_' (renomme pour eviter un conflit avec une methode) est publie sans le '_'.
    /// </summary>
    public class Gson
    {
        private readonly bool serializeNulls;
        private readonly bool htmlSafe;
        private readonly bool pretty;

        public Gson() : this(false, true, false) { }

        internal Gson(bool serializeNulls, bool htmlSafe, bool pretty)
        {
            this.serializeNulls = serializeNulls;
            this.htmlSafe = htmlSafe;
            this.pretty = pretty;
        }

        public virtual string toJson(object src)
        {
            var sb = new StringBuilder();
            Ecrire(sb, src, 0);
            return sb.ToString();
        }

        public virtual JsonElement toJsonTree(object src)
        {
            return new JsonParser().parse(toJson(src));
        }

        public virtual object fromJson(string json, Type type)
        {
            if (json == null) return null;
            JsonElement e = new JsonParser().parse(json);
            return Convertir(e, type);
        }

        public virtual T fromJson<T>(string json)
        {
            return (T)fromJson(json, typeof(T));
        }

        public virtual object fromJson(JsonElement json, Type type)
        {
            return Convertir(json, type);
        }

        // ---------- serialisation ----------
        private void Ecrire(StringBuilder sb, object o, int niveau)
        {
            if (o == null) { sb.Append("null"); return; }
            if (o is JsonElement je) { sb.Append(je.toString()); return; }
            if (o is string s) { EcrireChaine(sb, s); return; }
            if (o is char c) { EcrireChaine(sb, c.ToString()); return; }
            if (o is bool b) { sb.Append(b ? "true" : "false"); return; }
            if (o is double d)
            {
                if (double.IsNaN(d) || double.IsInfinity(d)) throw new IllegalArgumentException(JString.valueOf(d) + " is not a valid double value as per JSON specification.");
                sb.Append(JString.valueOf(d)); return;
            }
            if (o is float f) { sb.Append(JString.valueOf(f)); return; }
            if (o is int || o is long || o is short || o is sbyte || o is byte || o is uint || o is ulong || o is ushort)
            {
                sb.Append(Convert.ToString(o, CultureInfo.InvariantCulture)); return;
            }
            if (o is decimal m) { sb.Append(m.ToString(CultureInfo.InvariantCulture)); return; }
            if (o is BigDecimal || o is JDate || o is Enum || o is Type)
            {
                EcrireChaine(sb, o is Type t ? t.getName() : JString.valueOf(o)); return;
            }
            if (o is IDictionary dict)
            {
                sb.Append('{');
                bool premier = true;
                foreach (DictionaryEntry kv in dict)
                {
                    if (kv.Value == null && !serializeNulls) continue;
                    if (!premier) sb.Append(',');
                    premier = false;
                    Indenter(sb, niveau + 1);
                    EcrireChaine(sb, JString.valueOf(kv.Key));
                    sb.Append(pretty ? ": " : ":");
                    Ecrire(sb, kv.Value, niveau + 1);
                }
                if (!premier) Indenter(sb, niveau);
                sb.Append('}');
                return;
            }
            if (o is IEnumerable en)
            {
                sb.Append('[');
                bool premier = true;
                foreach (object x in en)
                {
                    if (!premier) sb.Append(',');
                    premier = false;
                    Indenter(sb, niveau + 1);
                    Ecrire(sb, x, niveau + 1);
                }
                if (!premier) Indenter(sb, niveau);
                sb.Append(']');
                return;
            }
            // objet : champs de la classe puis des superclasses
            sb.Append('{');
            bool prem = true;
            Type type = o.GetType();
            var vus = new HashSet<string>();
            while (type != null && type != typeof(object))
            {
                foreach (FieldInfo fi in type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly).OrderBy(x => x.MetadataToken))
                {
                    if (fi.IsNotSerialized) continue;
                    if (fi.GetCustomAttribute<System.Runtime.CompilerServices.CompilerGeneratedAttribute>() != null) continue;
                    if (fi.Name.Contains("<")) continue;
                    string nom = NomJava(fi.Name);
                    if (!vus.Add(nom)) throw new IllegalArgumentException("class " + o.GetType().getName() + " declares multiple JSON fields named " + nom);
                    object v = fi.GetValue(o);
                    if (v == null && !serializeNulls) continue;
                    if (!prem) sb.Append(',');
                    prem = false;
                    Indenter(sb, niveau + 1);
                    EcrireChaine(sb, nom);
                    sb.Append(pretty ? ": " : ":");
                    Ecrire(sb, v, niveau + 1);
                }
                type = type.BaseType;
            }
            if (!prem) Indenter(sb, niveau);
            sb.Append('}');
        }

        private void Indenter(StringBuilder sb, int niveau)
        {
            if (!pretty) return;
            sb.Append('\n');
            sb.Append(' ', niveau * 2);
        }

        internal static string NomJava(string nomCSharp)
        {
            return (nomCSharp.Length > 1 && nomCSharp[0] == '_') ? nomCSharp.Substring(1) : nomCSharp;
        }

        private void EcrireChaine(StringBuilder sb, string s)
        {
            sb.Append('"');
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\t': sb.Append("\\t"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\f': sb.Append("\\f"); break;
                    case (char)0x2028: sb.Append("\\u2028"); break;
                    case (char)0x2029: sb.Append("\\u2029"); break;
                    case '<': case '>': case '&': case '=': case '\'':
                        if (htmlSafe) sb.Append("\\u").Append(((int)c).ToString("x4")); else sb.Append(c);
                        break;
                    default:
                        if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
        }

        // ---------- deserialisation ----------
        private object Convertir(JsonElement e, Type type)
        {
            if (e == null || e.isJsonNull()) return type.IsValueType ? Activator.CreateInstance(type) : null;
            if (type == typeof(object))
            {
                if (e.isJsonPrimitive())
                {
                    JsonPrimitive p = e.getAsJsonPrimitive();
                    if (p.isBoolean()) return p.getAsBoolean();
                    if (p.isNumber()) return p.getAsDouble();
                    return p.getAsString();
                }
                if (e.isJsonArray()) return e.getAsJsonArray().Select(x => Convertir(x, typeof(object))).ToList();
                var d = new Dictionary<string, object>();
                foreach (var kv in e.getAsJsonObject().entrySet()) d[kv.Key] = Convertir(kv.Value, typeof(object));
                return d;
            }
            if (typeof(JsonElement).IsAssignableFrom(type)) return e;
            Type nn = Nullable.GetUnderlyingType(type) ?? type;
            if (nn == typeof(string)) return e.isJsonPrimitive() ? e.getAsString() : e.toString();
            if (nn == typeof(int)) return e.getAsInt();
            if (nn == typeof(long)) return e.getAsLong();
            if (nn == typeof(double)) return e.getAsDouble();
            if (nn == typeof(float)) return (float)e.getAsDouble();
            if (nn == typeof(short)) return (short)e.getAsInt();
            if (nn == typeof(bool)) return e.getAsBoolean();
            if (nn == typeof(char)) { string s = e.getAsString(); return s.Length > 0 ? s[0] : '\0'; }
            if (type.IsArray)
            {
                Type et = type.GetElementType();
                JsonArray arr = e.getAsJsonArray();
                Array a = Array.CreateInstance(et, arr.size());
                for (int i = 0; i < arr.size(); i++) a.SetValue(Convertir(arr.get(i), et), i);
                return a;
            }
            if (type.IsGenericType && typeof(IList).IsAssignableFrom(type))
            {
                Type et = type.GetGenericArguments()[0];
                var list = (IList)Activator.CreateInstance(type);
                foreach (JsonElement x in e.getAsJsonArray()) list.Add(Convertir(x, et));
                return list;
            }
            if (type.IsGenericType && typeof(IDictionary).IsAssignableFrom(type))
            {
                Type[] ga = type.GetGenericArguments();
                var dict = (IDictionary)Activator.CreateInstance(type);
                foreach (var kv in e.getAsJsonObject().entrySet())
                    dict[Convert.ChangeType(kv.Key, ga[0], CultureInfo.InvariantCulture)] = Convertir(kv.Value, ga[1]);
                return dict;
            }
            // objet : champs par nom
            object o = JClass.newInstance(type);
            JsonObject jo = e.getAsJsonObject();
            Type t = type;
            while (t != null && t != typeof(object))
            {
                foreach (FieldInfo fi in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                {
                    if (fi.IsNotSerialized || fi.IsInitOnly || fi.Name.Contains("<")) continue;
                    string nom = NomJava(fi.Name);
                    if (jo.has(nom)) fi.SetValue(o, Convertir(jo.get(nom), fi.FieldType));
                }
                t = t.BaseType;
            }
            return o;
        }
    }

    /// <summary>com.google.gson.GsonBuilder</summary>
    public class GsonBuilder
    {
        private bool _serializeNulls;
        private bool htmlSafe = true;
        private bool pretty;

        public virtual GsonBuilder serializeNulls() { this._serializeNulls = true; return this; }
        public virtual GsonBuilder disableHtmlEscaping() { this.htmlSafe = false; return this; }
        public virtual GsonBuilder setPrettyPrinting() { this.pretty = true; return this; }
        public virtual GsonBuilder setDateFormat(string pattern) { return this; }
        public virtual Gson create() { return new Gson(_serializeNulls, htmlSafe, pretty); }
    }

    /// <summary>com.google.gson.JsonParseException / JsonSyntaxException</summary>
    public class JsonParseException : RuntimeException
    {
        public JsonParseException(string message) : base(message) { }
    }

    public class JsonSyntaxException : JsonParseException
    {
        public JsonSyntaxException(string message) : base(message) { }
    }

    /// <summary>com.google.gson.JsonElement</summary>
    public abstract class JsonElement
    {
        public virtual bool isJsonArray() { return this is JsonArray; }
        public virtual bool isJsonObject() { return this is JsonObject; }
        public virtual bool isJsonPrimitive() { return this is JsonPrimitive; }
        public virtual bool isJsonNull() { return this is JsonNull; }

        public virtual JsonObject getAsJsonObject()
        {
            if (this is JsonObject o) return o;
            throw new IllegalStateException("Not a JSON Object: " + toString());
        }

        public virtual JsonArray getAsJsonArray()
        {
            if (this is JsonArray a) return a;
            throw new IllegalStateException("Not a JSON Array: " + toString());
        }

        public virtual JsonPrimitive getAsJsonPrimitive()
        {
            if (this is JsonPrimitive p) return p;
            throw new IllegalStateException("Not a JSON Primitive: " + toString());
        }

        public virtual string getAsString() { throw new UnsupportedOperationException(GetType().Name); }
        public virtual double getAsDouble() { throw new UnsupportedOperationException(GetType().Name); }
        public virtual int getAsInt() { throw new UnsupportedOperationException(GetType().Name); }
        public virtual long getAsLong() { throw new UnsupportedOperationException(GetType().Name); }
        public virtual bool getAsBoolean() { throw new UnsupportedOperationException(GetType().Name); }

        public abstract string toString();
        public override string ToString() { return toString(); }
    }

    /// <summary>com.google.gson.JsonNull</summary>
    public sealed class JsonNull : JsonElement
    {
        public static readonly JsonNull INSTANCE = new JsonNull();
        private JsonNull() { }
        public override string toString() { return "null"; }
    }

    /// <summary>com.google.gson.JsonPrimitive</summary>
    public sealed class JsonPrimitive : JsonElement
    {
        private readonly object value;
        private readonly string numeroTexte;

        public JsonPrimitive(string s) { value = s ?? throw new NullReferenceException(); }
        public JsonPrimitive(bool b) { value = b; }
        public JsonPrimitive(double d) { value = d; numeroTexte = JString.valueOf(d); }
        public JsonPrimitive(int i) { value = (double)i; numeroTexte = i.ToString(CultureInfo.InvariantCulture); }
        public JsonPrimitive(long l) { value = (double)l; numeroTexte = l.ToString(CultureInfo.InvariantCulture); }
        internal JsonPrimitive(double d, string texte) { value = d; numeroTexte = texte; }

        public bool isBoolean() { return value is bool; }
        public bool isNumber() { return value is double; }
        public bool isString() { return value is string; }

        public override string getAsString()
        {
            if (value is bool b) return b ? "true" : "false";
            if (value is double) return numeroTexte;
            return (string)value;
        }

        public override double getAsDouble() { return (value is double d) ? d : JDouble.parseDouble(getAsString()); }

        public override int getAsInt()
        {
            if (value is double d && numeroTexte.IndexOfAny(new[] { '.', 'e', 'E' }) >= 0) return (int)d;
            return Integer.parseInt(getAsString());
        }

        public override long getAsLong()
        {
            if (value is double d && numeroTexte.IndexOfAny(new[] { '.', 'e', 'E' }) >= 0) return (long)d;
            return Long.parseLong(getAsString());
        }

        public override bool getAsBoolean() { return (value is bool b) ? b : JBoolean.parseBoolean(getAsString()); }

        public override string toString()
        {
            if (value is string s)
            {
                var sb = new StringBuilder("\"");
                foreach (char c in s)
                {
                    if (c == '"') sb.Append("\\\"");
                    else if (c == '\\') sb.Append("\\\\");
                    else if (c == '\n') sb.Append("\\n");
                    else if (c == '\r') sb.Append("\\r");
                    else if (c == '\t') sb.Append("\\t");
                    else if (c < 0x20 || c == '<' || c == '>' || c == '&' || c == '=' || c == '\'') sb.Append("\\u").Append(((int)c).ToString("x4"));
                    else sb.Append(c);
                }
                return sb.Append('"').ToString();
            }
            return getAsString();
        }
    }

    /// <summary>com.google.gson.JsonArray</summary>
    public sealed class JsonArray : JsonElement, IEnumerable<JsonElement>
    {
        private readonly List<JsonElement> elements = new List<JsonElement>();

        public void add(JsonElement e) { elements.Add(e ?? JsonNull.INSTANCE); }
        public void add(string s) { elements.Add(s == null ? (JsonElement)JsonNull.INSTANCE : new JsonPrimitive(s)); }
        public void add(bool b) { elements.Add(new JsonPrimitive(b)); }
        public void add(double d) { elements.Add(new JsonPrimitive(d)); }
        public void add(int i) { elements.Add(new JsonPrimitive(i)); }
        public JsonElement get(int i) { return elements[i]; }
        public int size() { return elements.Count; }
        public bool isEmpty() { return elements.Count == 0; }
        public IEnumerator<JsonElement> GetEnumerator() { return elements.GetEnumerator(); }
        IEnumerator IEnumerable.GetEnumerator() { return elements.GetEnumerator(); }

        public override string getAsString()
        {
            if (elements.Count == 1) return elements[0].getAsString();
            throw new IllegalStateException("Array must have size 1, but has size " + elements.Count);
        }

        public override string toString()
        {
            return "[" + string.Join(",", elements.Select(e => e.toString())) + "]";
        }
    }

    /// <summary>com.google.gson.JsonObject (ordre d'insertion conserve, comme LinkedTreeMap).</summary>
    public sealed class JsonObject : JsonElement
    {
        private readonly List<KeyValuePair<string, JsonElement>> membres = new List<KeyValuePair<string, JsonElement>>();

        private int Index(string nom)
        {
            for (int i = 0; i < membres.Count; i++) if (membres[i].Key == nom) return i;
            return -1;
        }

        public void add(string property, JsonElement value)
        {
            var kv = new KeyValuePair<string, JsonElement>(property, value ?? JsonNull.INSTANCE);
            int i = Index(property);
            if (i >= 0) membres[i] = kv; else membres.Add(kv);
        }

        public void addProperty(string property, string value) { add(property, value == null ? (JsonElement)JsonNull.INSTANCE : new JsonPrimitive(value)); }
        public void addProperty(string property, bool value) { add(property, new JsonPrimitive(value)); }
        public void addProperty(string property, double value) { add(property, new JsonPrimitive(value)); }
        public void addProperty(string property, int value) { add(property, new JsonPrimitive(value)); }

        public JsonElement remove(string property)
        {
            int i = Index(property);
            if (i < 0) return null;
            JsonElement e = membres[i].Value;
            membres.RemoveAt(i);
            return e;
        }

        public JsonElement get(string nom) { int i = Index(nom); return i < 0 ? null : membres[i].Value; }
        public bool has(string nom) { return Index(nom) >= 0; }
        public JsonObject getAsJsonObject(string nom) { return (JsonObject)get(nom); }
        public JsonArray getAsJsonArray(string nom) { return (JsonArray)get(nom); }
        public JsonPrimitive getAsJsonPrimitive(string nom) { return (JsonPrimitive)get(nom); }
        public int size() { return membres.Count; }
        public ICollection<string> keySet() { return membres.Select(m => m.Key).ToList(); }
        public List<KeyValuePair<string, JsonElement>> entrySet() { return new List<KeyValuePair<string, JsonElement>>(membres); }

        public override string toString()
        {
            var sb = new StringBuilder("{");
            for (int i = 0; i < membres.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(new JsonPrimitive(membres[i].Key).toString()).Append(':').Append(membres[i].Value.toString());
            }
            return sb.Append('}').ToString();
        }
    }

    /// <summary>com.google.gson.JsonParser (analyse tolerante comme Gson en mode lenient).</summary>
    public class JsonParser
    {
        private string s;
        private int p;

        public JsonParser() { }

        public virtual JsonElement parse(string json)
        {
            if (json == null) throw new NullReferenceException();
            s = json;
            p = 0;
            Blancs();
            if (p >= s.Length) return JsonNull.INSTANCE;
            JsonElement e = Valeur();
            Blancs();
            if (p < s.Length) throw new JsonSyntaxException("Did not consume the entire document.");
            return e;
        }

        public static JsonElement parseString(string json) { return new JsonParser().parse(json); }

        private void Blancs()
        {
            while (p < s.Length && char.IsWhiteSpace(s[p])) p++;
        }

        private JsonElement Valeur()
        {
            Blancs();
            if (p >= s.Length) throw new JsonSyntaxException("End of input");
            char c = s[p];
            if (c == '{') return Objet();
            if (c == '[') return Tableau();
            if (c == '"' || c == '\'') return new JsonPrimitive(Chaine());
            if (c == '-' || char.IsDigit(c)) return Nombre();
            string mot = Mot();
            if (mot == "true") return new JsonPrimitive(true);
            if (mot == "false") return new JsonPrimitive(false);
            if (mot == "null") return JsonNull.INSTANCE;
            return new JsonPrimitive(mot);
        }

        private string Mot()
        {
            int d = p;
            while (p < s.Length && ",:]} \t\r\n".IndexOf(s[p]) < 0) p++;
            if (d == p) throw new JsonSyntaxException("Unexpected character '" + s[p] + "' at " + p);
            return s.Substring(d, p - d);
        }

        private JsonElement Nombre()
        {
            int d = p;
            if (s[p] == '-') p++;
            while (p < s.Length && (char.IsDigit(s[p]) || s[p] == '.' || s[p] == 'e' || s[p] == 'E' || s[p] == '+' || s[p] == '-')) p++;
            string t = s.Substring(d, p - d);
            return new JsonPrimitive(double.Parse(t, NumberStyles.Float, CultureInfo.InvariantCulture), t);
        }

        private string Chaine()
        {
            char q = s[p++];
            var sb = new StringBuilder();
            while (p < s.Length && s[p] != q)
            {
                char c = s[p++];
                if (c == '\\' && p < s.Length)
                {
                    char e = s[p++];
                    switch (e)
                    {
                        case 'n': sb.Append('\n'); break;
                        case 't': sb.Append('\t'); break;
                        case 'r': sb.Append('\r'); break;
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'u': sb.Append((char)Convert.ToInt32(s.Substring(p, 4), 16)); p += 4; break;
                        default: sb.Append(e); break;
                    }
                }
                else sb.Append(c);
            }
            if (p >= s.Length) throw new JsonSyntaxException("Unterminated string");
            p++;
            return sb.ToString();
        }

        private JsonObject Objet()
        {
            var o = new JsonObject();
            p++;
            Blancs();
            if (p < s.Length && s[p] == '}') { p++; return o; }
            while (true)
            {
                Blancs();
                string cle = (s[p] == '"' || s[p] == '\'') ? Chaine() : Mot();
                Blancs();
                if (p >= s.Length || (s[p] != ':' && s[p] != '=')) throw new JsonSyntaxException("Expected ':' at " + p);
                p++;
                if (s[p - 1] == '=' && p < s.Length && s[p] == '>') p++;
                o.add(cle, Valeur());
                Blancs();
                if (p >= s.Length) throw new JsonSyntaxException("Unterminated object");
                if (s[p] == ',' || s[p] == ';') { p++; continue; }
                if (s[p] == '}') { p++; return o; }
                throw new JsonSyntaxException("Unterminated object at " + p);
            }
        }

        private JsonArray Tableau()
        {
            var a = new JsonArray();
            p++;
            Blancs();
            if (p < s.Length && s[p] == ']') { p++; return a; }
            while (true)
            {
                a.add(Valeur());
                Blancs();
                if (p >= s.Length) throw new JsonSyntaxException("Unterminated array");
                if (s[p] == ',' || s[p] == ';') { p++; continue; }
                if (s[p] == ']') { p++; return a; }
                throw new JsonSyntaxException("Unterminated array at " + p);
            }
        }
    }
}

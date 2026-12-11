using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JavaCompat
{
    /// <summary>org.json.JSONObject (ordre des cles conserve ; toString compact comme org.json).</summary>
    public class JSONObject
    {
        public static readonly object NULL = new NullJson();
        private readonly List<KeyValuePair<string, object>> m = new List<KeyValuePair<string, object>>();

        public JSONObject() { }

        public JSONObject(string source)
        {
            JsonElement e = new JsonParser().parse(source);
            if (!e.isJsonObject()) throw new JSONException("A JSONObject text must begin with '{'");
            foreach (var kv in e.getAsJsonObject().entrySet()) put(kv.Key, Depuis(kv.Value));
        }

        public JSONObject(IDictionary map)
        {
            if (map != null) foreach (DictionaryEntry kv in map) if (kv.Value != null) put(JString.valueOf(kv.Key), Envelopper(kv.Value));
        }

        internal static object Depuis(JsonElement e)
        {
            if (e == null || e.isJsonNull()) return NULL;
            if (e.isJsonObject())
            {
                var o = new JSONObject();
                foreach (var kv in e.getAsJsonObject().entrySet()) o.put(kv.Key, Depuis(kv.Value));
                return o;
            }
            if (e.isJsonArray())
            {
                var a = new JSONArray();
                foreach (JsonElement x in e.getAsJsonArray()) a.put(Depuis(x));
                return a;
            }
            JsonPrimitive p = e.getAsJsonPrimitive();
            if (p.isBoolean()) return p.getAsBoolean();
            if (p.isNumber())
            {
                string t = p.getAsString();
                if (t.IndexOfAny(new[] { '.', 'e', 'E' }) < 0)
                {
                    if (int.TryParse(t, out int i)) return i;
                    if (long.TryParse(t, out long l)) return l;
                }
                return p.getAsDouble();
            }
            return p.getAsString();
        }

        internal static object Envelopper(object v)
        {
            if (v == null) return NULL;
            if (v is JSONObject || v is JSONArray || v is string || v is bool || v is int || v is long || v is double || v is float || v is short) return v;
            if (v is IDictionary d) return new JSONObject(d);
            if (v is IEnumerable en) { var a = new JSONArray(); foreach (object x in en) a.put(Envelopper(x)); return a; }
            return v;
        }

        private int Index(string k) { for (int i = 0; i < m.Count; i++) if (m[i].Key == k) return i; return -1; }

        public virtual JSONObject put(string cle, object valeur)
        {
            if (cle == null) throw new NullReferenceException("Null key.");
            if (valeur == null) { remove(cle); return this; }
            if (valeur is double d && (double.IsNaN(d) || double.IsInfinity(d))) throw new JSONException("JSON does not allow non-finite numbers.");
            var kv = new KeyValuePair<string, object>(cle, valeur);
            int i = Index(cle);
            if (i >= 0) m[i] = kv; else m.Add(kv);
            return this;
        }

        public virtual JSONObject put(string cle, bool v) { return put(cle, (object)v); }
        public virtual JSONObject put(string cle, int v) { return put(cle, (object)v); }
        public virtual JSONObject put(string cle, long v) { return put(cle, (object)v); }
        public virtual JSONObject put(string cle, double v) { return put(cle, (object)v); }
        public virtual JSONObject put(string cle, ICollection v) { return put(cle, Envelopper(v)); }
        public virtual JSONObject put(string cle, IDictionary v) { return put(cle, Envelopper(v)); }

        public virtual object opt(string cle) { int i = cle == null ? -1 : Index(cle); return i < 0 ? null : m[i].Value; }

        public virtual object get(string cle)
        {
            if (cle == null) throw new JSONException("Null key.");
            object o = opt(cle);
            if (o == null) throw new JSONException("JSONObject[" + Quote(cle) + "] not found.");
            return o;
        }

        public virtual bool has(string cle) { return Index(cle) >= 0; }
        public virtual bool isNull(string cle) { object o = opt(cle); return o == null || o == NULL; }
        public virtual int length() { return m.Count; }
        public virtual object remove(string cle) { int i = Index(cle); if (i < 0) return null; object o = m[i].Value; m.RemoveAt(i); return o; }
        public virtual ICollection<string> keySet() { return m.Select(x => x.Key).ToList(); }
        public virtual JIterator<string> keys() { return keySet().iterator(); }

        public virtual string getString(string cle)
        {
            object o = get(cle);
            if (o is string s) return s;
            throw new JSONException("JSONObject[" + Quote(cle) + "] is not a string.");
        }

        public virtual string optString(string cle) { return optString(cle, ""); }
        public virtual string optString(string cle, string defaut) { object o = opt(cle); return o == null || o == NULL ? defaut : Texte(o); }

        public virtual int getInt(string cle) { object o = get(cle); return o is string s ? (int)JDouble.parseDouble(s) : JNumbers.intValue(o); }
        public virtual long getLong(string cle) { object o = get(cle); return o is string s ? (long)JDouble.parseDouble(s) : JNumbers.longValue(o); }
        public virtual double getDouble(string cle) { object o = get(cle); return o is string s ? JDouble.parseDouble(s) : JNumbers.doubleValue(o); }
        public virtual bool getBoolean(string cle)
        {
            object o = get(cle);
            if (o is bool b) return b;
            if (o is string s && (s.Equals("true", StringComparison.OrdinalIgnoreCase) || s.Equals("false", StringComparison.OrdinalIgnoreCase))) return s.Equals("true", StringComparison.OrdinalIgnoreCase);
            throw new JSONException("JSONObject[" + Quote(cle) + "] is not a Boolean.");
        }
        public virtual int optInt(string cle) { return optInt(cle, 0); }
        public virtual int optInt(string cle, int defaut) { try { return getInt(cle); } catch (Exception) { return defaut; } }
        public virtual double optDouble(string cle) { try { return getDouble(cle); } catch (Exception) { return double.NaN; } }
        public virtual bool optBoolean(string cle) { try { return getBoolean(cle); } catch (Exception) { return false; } }

        public virtual JSONObject getJSONObject(string cle)
        {
            object o = get(cle);
            if (o is JSONObject j) return j;
            throw new JSONException("JSONObject[" + Quote(cle) + "] is not a JSONObject.");
        }

        public virtual JSONArray getJSONArray(string cle)
        {
            object o = get(cle);
            if (o is JSONArray a) return a;
            throw new JSONException("JSONObject[" + Quote(cle) + "] is not a JSONArray.");
        }

        public virtual JSONObject optJSONObject(string cle) { return opt(cle) as JSONObject; }
        public virtual JSONArray optJSONArray(string cle) { return opt(cle) as JSONArray; }

        public override string ToString() { return toString(); }

        public virtual string toString()
        {
            var sb = new StringBuilder("{");
            bool premier = true;
            foreach (var kv in m)
            {
                if (!premier) sb.Append(',');
                premier = false;
                sb.Append(Quote(kv.Key)).Append(':').Append(Valeur(kv.Value));
            }
            return sb.Append('}').ToString();
        }

        internal static string Texte(object o) { return o is string s ? s : Valeur(o); }

        internal static string Valeur(object o)
        {
            if (o == null || o == NULL) return "null";
            if (o is string s) return Quote(s);
            if (o is bool b) return b ? "true" : "false";
            if (o is double d) { string t = JString.valueOf(d); if (t.EndsWith(".0")) t = t.Substring(0, t.Length - 2); return t; }
            if (o is float f) return Valeur((double)f);
            if (o is int || o is long || o is short) return Convert.ToString(o, System.Globalization.CultureInfo.InvariantCulture);
            if (o is JSONObject jo) return jo.toString();
            if (o is JSONArray ja) return ja.toString();
            return Quote(JString.valueOf(o));
        }

        /// <summary>JSONObject.quote : echappe ", \, / apres '&lt;', et les caracteres de controle.</summary>
        public static string Quote(string s)
        {
            if (s == null || s.Length == 0) return "\"\"";
            var sb = new StringBuilder("\"");
            char prec = '\0';
            foreach (char c in s)
            {
                switch (c)
                {
                    case '\\': case '"': sb.Append('\\').Append(c); break;
                    case '/': if (prec == '<') sb.Append('\\'); sb.Append(c); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\t': sb.Append("\\t"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\r': sb.Append("\\r"); break;
                    default:
                        if (c < ' ' || (c >= '\u0080' && c < ' ') || (c >= ' ' && c < '℀')) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
                prec = c;
            }
            return sb.Append('"').ToString();
        }

        private sealed class NullJson
        {
            public override string ToString() { return "null"; }
            public override bool Equals(object o) { return o == null || o == this; }
            public override int GetHashCode() { return 0; }
        }
    }

    /// <summary>org.json.JSONArray</summary>
    public class JSONArray : IEnumerable<object>
    {
        private readonly List<object> l = new List<object>();

        public JSONArray() { }

        public JSONArray(string source)
        {
            JsonElement e = new JsonParser().parse(source);
            if (!e.isJsonArray()) throw new JSONException("A JSONArray text must start with '['");
            foreach (JsonElement x in e.getAsJsonArray()) l.Add(JSONObject.Depuis(x));
        }

        public JSONArray(IEnumerable collection) { if (collection != null) foreach (object o in collection) l.Add(JSONObject.Envelopper(o)); }

        public virtual JSONArray put(object v) { l.Add(v ?? JSONObject.NULL); return this; }
        public virtual JSONArray put(int index, object v) { while (l.Count <= index) l.Add(JSONObject.NULL); l[index] = v ?? JSONObject.NULL; return this; }
        public virtual object get(int i) { if (i < 0 || i >= l.Count) throw new JSONException("JSONArray[" + i + "] not found."); return l[i]; }
        public virtual object opt(int i) { return i < 0 || i >= l.Count ? null : l[i]; }
        public virtual int length() { return l.Count; }
        public virtual bool isEmpty() { return l.Count == 0; }
        public virtual string getString(int i) { object o = get(i); if (o is string s) return s; throw new JSONException("JSONArray[" + i + "] not a string."); }
        public virtual string optString(int i) { object o = opt(i); return o == null || o == JSONObject.NULL ? "" : JSONObject.Texte(o); }
        public virtual int getInt(int i) { object o = get(i); return o is string s ? (int)JDouble.parseDouble(s) : JNumbers.intValue(o); }
        public virtual double getDouble(int i) { object o = get(i); return o is string s ? JDouble.parseDouble(s) : JNumbers.doubleValue(o); }
        public virtual JSONObject getJSONObject(int i) { object o = get(i); if (o is JSONObject j) return j; throw new JSONException("JSONArray[" + i + "] is not a JSONObject."); }
        public virtual JSONArray getJSONArray(int i) { object o = get(i); if (o is JSONArray j) return j; throw new JSONException("JSONArray[" + i + "] is not a JSONArray."); }
        public virtual JSONObject optJSONObject(int i) { return opt(i) as JSONObject; }
        public virtual object remove(int i) { object o = opt(i); if (i >= 0 && i < l.Count) l.RemoveAt(i); return o; }
        public IEnumerator<object> GetEnumerator() { return l.GetEnumerator(); }
        IEnumerator IEnumerable.GetEnumerator() { return l.GetEnumerator(); }
        public override string ToString() { return toString(); }
        public virtual string toString() { return "[" + string.Join(",", l.Select(JSONObject.Valeur)) + "]"; }
    }
}

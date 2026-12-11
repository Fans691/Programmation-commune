using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace JavaCompat
{
    /// <summary>net.sourceforge.jeval.EvaluationException</summary>
    public class EvaluationException : Exception
    {
        public EvaluationException(string message) : base(message) { }
        public EvaluationException(string message, Exception cause) : base(message, cause) { }
    }

    /// <summary>
    /// net.sourceforge.jeval.Evaluator : evaluation d'expressions avec variables #{nom}.
    /// Resultat numerique au format Double.toString ("3.0"), booleens "1.0" / "0.0",
    /// chaines entre apostrophes.
    /// </summary>
    public class Evaluator
    {
        private IDictionary<string, string> variables = new Dictionary<string, string>();

        public void setVariables(IDictionary<string, string> v) { variables = v ?? new Dictionary<string, string>(); }
        public IDictionary<string, string> getVariables() { return variables; }
        public void putVariable(string name, string value) { variables[name] = value; }
        public string getVariableValue(string name) { return variables.TryGetValue(name, out string v) ? v : null; }
        public void clearVariables() { variables.Clear(); }

        public string evaluate(string expression)
        {
            string expr = ReplaceVariables(expression);
            var p = new Parser(expr);
            object r = p.ParseExpression();
            p.SkipWs();
            if (!p.End) throw new EvaluationException("Expression is invalid: " + expression);
            return Format(r);
        }

        public bool getBooleanResult(string expression)
        {
            string r = evaluate(expression);
            return r == "1.0";
        }

        public double getNumberResult(string expression)
        {
            return JDouble.parseDouble(evaluate(expression));
        }

        private string ReplaceVariables(string expression)
        {
            var sb = new StringBuilder();
            int i = 0;
            while (i < expression.Length)
            {
                if (expression[i] == '#' && i + 1 < expression.Length && expression[i + 1] == '{')
                {
                    int end = expression.IndexOf('}', i + 2);
                    if (end < 0) throw new EvaluationException("Invalid variable reference in: " + expression);
                    string name = expression.Substring(i + 2, end - i - 2);
                    if (!variables.TryGetValue(name, out string val) || val == null)
                        throw new EvaluationException("Can not resolve variable with name equal to \"" + name + "\".");
                    sb.Append(val);
                    i = end + 1;
                }
                else sb.Append(expression[i++]);
            }
            return sb.ToString();
        }

        private static string Format(object r)
        {
            switch (r)
            {
                case double d: return JString.valueOf(d);
                case bool b: return b ? "1.0" : "0.0";
                case string s: return "'" + s + "'";
                default: return JString.valueOf(r);
            }
        }

        private class Parser
        {
            private readonly string s;
            private int pos;
            public Parser(string s) { this.s = s; }
            public bool End => pos >= s.Length;
            public void SkipWs() { while (pos < s.Length && char.IsWhiteSpace(s[pos])) pos++; }
            private bool Accept(string tok)
            {
                SkipWs();
                if (string.CompareOrdinal(s, pos, tok, 0, tok.Length) == 0) { pos += tok.Length; return true; }
                return false;
            }

            private static double Num(object o)
            {
                switch (o)
                {
                    case double d: return d;
                    case bool b: return b ? 1.0 : 0.0;
                    case string str:
                        try { return JDouble.parseDouble(str); }
                        catch (Exception) { throw new EvaluationException("Expression is invalid (operande non numerique : '" + str + "')"); }
                    default: throw new EvaluationException("Expression is invalid.");
                }
            }
            private static bool Bool(object o) { return o is bool b ? b : Num(o) != 0; }

            public object ParseExpression() { return ParseOr(); }

            private object ParseOr()
            {
                object l = ParseAnd();
                while (Accept("||")) { object r = ParseAnd(); l = Bool(l) || Bool(r); }
                return l;
            }
            private object ParseAnd()
            {
                object l = ParseEquality();
                while (Accept("&&")) { object r = ParseEquality(); l = Bool(l) && Bool(r); }
                return l;
            }
            private object ParseEquality()
            {
                object l = ParseRelational();
                while (true)
                {
                    if (Accept("==")) { object r = ParseRelational(); l = Eq(l, r); }
                    else if (Accept("!=")) { object r = ParseRelational(); l = !Eq(l, r); }
                    else return l;
                }
            }
            private static bool Eq(object a, object b)
            {
                if (a is string sa && b is string sb) return sa == sb;
                return Num(a) == Num(b);
            }
            private object ParseRelational()
            {
                object l = ParseAdditive();
                while (true)
                {
                    if (Accept("<=")) { l = Cmp(l, ParseAdditive()) <= 0; }
                    else if (Accept(">=")) { l = Cmp(l, ParseAdditive()) >= 0; }
                    else if (Accept("<")) { l = Cmp(l, ParseAdditive()) < 0; }
                    else if (Accept(">")) { l = Cmp(l, ParseAdditive()) > 0; }
                    else return l;
                }
            }
            private static int Cmp(object a, object b)
            {
                if (a is string sa && b is string sb) return string.CompareOrdinal(sa, sb);
                return Num(a).CompareTo(Num(b));
            }
            private object ParseAdditive()
            {
                object l = ParseMultiplicative();
                while (true)
                {
                    if (Accept("+"))
                    {
                        object r = ParseMultiplicative();
                        l = (l is string ls && r is string rs) ? (object)(ls + rs) : Num(l) + Num(r);
                    }
                    else if (Accept("-")) { l = Num(l) - Num(ParseMultiplicative()); }
                    else return l;
                }
            }
            private object ParseMultiplicative()
            {
                object l = ParseUnary();
                while (true)
                {
                    if (Accept("*")) l = Num(l) * Num(ParseUnary());
                    else if (Accept("/")) l = Num(l) / Num(ParseUnary());
                    else if (Accept("%")) l = Num(l) % Num(ParseUnary());
                    else return l;
                }
            }
            private object ParseUnary()
            {
                if (Accept("!")) return !Bool(ParseUnary());
                if (Accept("-")) return -Num(ParseUnary());
                if (Accept("+")) return Num(ParseUnary());
                return ParsePrimary();
            }
            private object ParsePrimary()
            {
                SkipWs();
                if (End) throw new EvaluationException("Expression is invalid.");
                char c = s[pos];
                if (c == '(')
                {
                    pos++;
                    object v = ParseExpression();
                    if (!Accept(")")) throw new EvaluationException("Expression is invalid (parenthese manquante).");
                    return v;
                }
                if (c == '\'')
                {
                    int end = s.IndexOf('\'', pos + 1);
                    if (end < 0) throw new EvaluationException("Expression is invalid (chaine non terminee).");
                    string str = s.Substring(pos + 1, end - pos - 1);
                    pos = end + 1;
                    return str;
                }
                if (char.IsDigit(c) || c == '.')
                {
                    int start = pos;
                    while (pos < s.Length && (char.IsDigit(s[pos]) || s[pos] == '.')) pos++;
                    if (pos < s.Length && (s[pos] == 'e' || s[pos] == 'E'))
                    {
                        int save = pos;
                        pos++;
                        if (pos < s.Length && (s[pos] == '+' || s[pos] == '-')) pos++;
                        if (pos < s.Length && char.IsDigit(s[pos])) { while (pos < s.Length && char.IsDigit(s[pos])) pos++; }
                        else pos = save;
                    }
                    return double.Parse(s.Substring(start, pos - start), NumberStyles.Float, CultureInfo.InvariantCulture);
                }
                if (char.IsLetter(c) || c == '_')
                {
                    int start = pos;
                    while (pos < s.Length && (char.IsLetterOrDigit(s[pos]) || s[pos] == '_' || s[pos] == '.')) pos++;
                    string name = s.Substring(start, pos - start);
                    if (!Accept("(")) throw new EvaluationException("Expression is invalid (fonction inconnue : " + name + ").");
                    var args = new List<object>();
                    if (!Accept(")"))
                    {
                        do { args.Add(ParseExpression()); } while (Accept(","));
                        if (!Accept(")")) throw new EvaluationException("Expression is invalid.");
                    }
                    return Call(name, args);
                }
                throw new EvaluationException("Expression is invalid (caractere inattendu '" + c + "').");
            }

            private static object Call(string name, List<object> a)
            {
                double A(int i) => Num(a[i]);
                switch (name)
                {
                    case "abs": return Math.Abs(A(0));
                    case "acos": return Math.Acos(A(0));
                    case "asin": return Math.Asin(A(0));
                    case "atan": return Math.Atan(A(0));
                    case "atan2": return Math.Atan2(A(0), A(1));
                    case "ceil": return Math.Ceiling(A(0));
                    case "cos": return Math.Cos(A(0));
                    case "exp": return Math.Exp(A(0));
                    case "floor": return Math.Floor(A(0));
                    case "IEEEremainder": return Math.IEEERemainder(A(0), A(1));
                    case "log": return Math.Log(A(0));
                    case "max": return Math.Max(A(0), A(1));
                    case "min": return Math.Min(A(0), A(1));
                    case "pow": return Math.Pow(A(0), A(1));
                    case "random": return JMath.random();
                    case "rint": return Math.Round(A(0), MidpointRounding.ToEven);
                    case "round": return (double)JMath.round(A(0));
                    case "sin": return Math.Sin(A(0));
                    case "sqrt": return Math.Sqrt(A(0));
                    case "tan": return Math.Tan(A(0));
                    case "toDegrees": return A(0) * 180.0 / Math.PI;
                    case "toRadians": return A(0) * Math.PI / 180.0;
                    case "length": return (double)((a[0] as string) ?? "").Length;
                    case "toLowerCase": return ((a[0] as string) ?? "").ToLowerInvariant();
                    case "toUpperCase": return ((a[0] as string) ?? "").ToUpperInvariant();
                    case "trim": return ((a[0] as string) ?? "").trim();
                    case "equals": return (a[0] as string) == (a[1] as string);
                    case "equalsIgnoreCase": return string.Equals(a[0] as string, a[1] as string, StringComparison.OrdinalIgnoreCase);
                    case "startsWith": return ((a[0] as string) ?? "").StartsWith((a[1] as string) ?? "", StringComparison.Ordinal);
                    case "endsWith": return ((a[0] as string) ?? "").EndsWith((a[1] as string) ?? "", StringComparison.Ordinal);
                    case "indexOf": return (double)((a[0] as string) ?? "").IndexOf((a[1] as string) ?? "", StringComparison.Ordinal);
                    case "concat": return ((a[0] as string) ?? "") + ((a[1] as string) ?? "");
                    default: throw new EvaluationException("A function is not defined (index=0): " + name);
                }
            }
        }
    }
}

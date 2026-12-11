using System.Collections.Generic;
using System.Text;

namespace JavaCompat
{
    /// <summary>org.apache.commons.lang3.StringEscapeUtils (escapeHtml4 / unescapeHtml4 / escapeJava / escapeEcmaScript)</summary>
    public static class StringEscapeUtils
    {
        private static readonly Dictionary<char, string> html4 = BuildHtml4();
        private static Dictionary<string, char> reverse;

        private static Dictionary<char, string> BuildHtml4()
        {
            var d = new Dictionary<char, string>
            {
                ['"'] = "quot", ['&'] = "amp", ['<'] = "lt", ['>'] = "gt",
            };
            string[] latin1 = {
                "nbsp","iexcl","cent","pound","curren","yen","brvbar","sect","uml","copy","ordf","laquo","not","shy","reg","macr",
                "deg","plusmn","sup2","sup3","acute","micro","para","middot","cedil","sup1","ordm","raquo","frac14","frac12","frac34","iquest",
                "Agrave","Aacute","Acirc","Atilde","Auml","Aring","AElig","Ccedil","Egrave","Eacute","Ecirc","Euml","Igrave","Iacute","Icirc","Iuml",
                "ETH","Ntilde","Ograve","Oacute","Ocirc","Otilde","Ouml","times","Oslash","Ugrave","Uacute","Ucirc","Uuml","Yacute","THORN","szlig",
                "agrave","aacute","acirc","atilde","auml","aring","aelig","ccedil","egrave","eacute","ecirc","euml","igrave","iacute","icirc","iuml",
                "eth","ntilde","ograve","oacute","ocirc","otilde","ouml","divide","oslash","ugrave","uacute","ucirc","uuml","yacute","thorn","yuml" };
            for (int i = 0; i < latin1.Length; i++) d[(char)(160 + i)] = latin1[i];
            var extra = new (int, string)[] {
                (338,"OElig"),(339,"oelig"),(352,"Scaron"),(353,"scaron"),(376,"Yuml"),(402,"fnof"),(710,"circ"),(732,"tilde"),
                (913,"Alpha"),(914,"Beta"),(915,"Gamma"),(916,"Delta"),(917,"Epsilon"),(918,"Zeta"),(919,"Eta"),(920,"Theta"),(921,"Iota"),
                (922,"Kappa"),(923,"Lambda"),(924,"Mu"),(925,"Nu"),(926,"Xi"),(927,"Omicron"),(928,"Pi"),(929,"Rho"),(931,"Sigma"),(932,"Tau"),
                (933,"Upsilon"),(934,"Phi"),(935,"Chi"),(936,"Psi"),(937,"Omega"),(945,"alpha"),(946,"beta"),(947,"gamma"),(948,"delta"),
                (949,"epsilon"),(950,"zeta"),(951,"eta"),(952,"theta"),(953,"iota"),(954,"kappa"),(955,"lambda"),(956,"mu"),(957,"nu"),(958,"xi"),
                (959,"omicron"),(960,"pi"),(961,"rho"),(962,"sigmaf"),(963,"sigma"),(964,"tau"),(965,"upsilon"),(966,"phi"),(967,"chi"),(968,"psi"),
                (969,"omega"),(977,"thetasym"),(978,"upsih"),(982,"piv"),(8194,"ensp"),(8195,"emsp"),(8201,"thinsp"),(8204,"zwnj"),(8205,"zwj"),
                (8206,"lrm"),(8207,"rlm"),(8211,"ndash"),(8212,"mdash"),(8216,"lsquo"),(8217,"rsquo"),(8218,"sbquo"),(8220,"ldquo"),(8221,"rdquo"),
                (8222,"bdquo"),(8224,"dagger"),(8225,"Dagger"),(8226,"bull"),(8230,"hellip"),(8240,"permil"),(8242,"prime"),(8243,"Prime"),
                (8249,"lsaquo"),(8250,"rsaquo"),(8254,"oline"),(8260,"frasl"),(8364,"euro"),(8465,"image"),(8472,"weierp"),(8476,"real"),
                (8482,"trade"),(8501,"alefsym"),(8592,"larr"),(8593,"uarr"),(8594,"rarr"),(8595,"darr"),(8596,"harr"),(8629,"crarr"),
                (8656,"lArr"),(8657,"uArr"),(8658,"rArr"),(8659,"dArr"),(8660,"hArr"),(8704,"forall"),(8706,"part"),(8707,"exist"),
                (8709,"empty"),(8711,"nabla"),(8712,"isin"),(8713,"notin"),(8715,"ni"),(8719,"prod"),(8721,"sum"),(8722,"minus"),
                (8727,"lowast"),(8730,"radic"),(8733,"prop"),(8734,"infin"),(8736,"ang"),(8743,"and"),(8744,"or"),(8745,"cap"),(8746,"cup"),
                (8747,"int"),(8756,"there4"),(8764,"sim"),(8773,"cong"),(8776,"asymp"),(8800,"ne"),(8801,"equiv"),(8804,"le"),(8805,"ge"),
                (8834,"sub"),(8835,"sup"),(8836,"nsub"),(8838,"sube"),(8839,"supe"),(8853,"oplus"),(8855,"otimes"),(8869,"perp"),(8901,"sdot"),
                (8968,"lceil"),(8969,"rceil"),(8970,"lfloor"),(8971,"rfloor"),(9001,"lang"),(9002,"rang"),(9674,"loz"),(9824,"spades"),
                (9827,"clubs"),(9829,"hearts"),(9830,"diams") };
            foreach (var (c, n) in extra) d[(char)c] = n;
            return d;
        }

        public static string escapeHtml4(string input)
        {
            if (input == null) return null;
            var sb = new StringBuilder(input.Length + 16);
            foreach (char c in input)
            {
                if (html4.TryGetValue(c, out string name)) sb.Append('&').Append(name).Append(';');
                else sb.Append(c);
            }
            return sb.ToString();
        }

        public static string escapeHtml(string input) { return escapeHtml4(input); }

        public static string unescapeHtml4(string input)
        {
            if (input == null) return null;
            if (reverse == null)
            {
                var r = new Dictionary<string, char>();
                foreach (var kv in html4) r[kv.Value] = kv.Key;
                reverse = r;
            }
            var sb = new StringBuilder();
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (c == '&')
                {
                    int semi = input.IndexOf(';', i);
                    if (semi > i + 1 && semi - i < 12)
                    {
                        string ent = input.Substring(i + 1, semi - i - 1);
                        if (ent.StartsWith("#"))
                        {
                            try
                            {
                                int code = ent.StartsWith("#x") || ent.StartsWith("#X") ? System.Convert.ToInt32(ent.Substring(2), 16) : int.Parse(ent.Substring(1));
                                sb.Append(char.ConvertFromUtf32(code)); i = semi; continue;
                            }
                            catch { }
                        }
                        else if (reverse.TryGetValue(ent, out char rc)) { sb.Append(rc); i = semi; continue; }
                    }
                }
                sb.Append(c);
            }
            return sb.ToString();
        }

        /// <summary>escapeJava : guillemets, antislash, caracteres de controle ; hors ASCII en \uXXXX.</summary>
        public static string escapeJava(string input)
        {
            if (input == null) return null;
            var sb = new StringBuilder();
            foreach (char c in input)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\t': sb.Append("\\t"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\r': sb.Append("\\r"); break;
                    default:
                        if (c < 32 || c > 0x7f) sb.Append("\\u").Append(((int)c).ToString("X4"));
                        else sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }

        public static string escapeEcmaScript(string input)
        {
            if (input == null) return null;
            var sb = new StringBuilder();
            foreach (char c in input)
            {
                switch (c)
                {
                    case '\'': sb.Append("\\'"); break;
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '/': sb.Append("\\/"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\t': sb.Append("\\t"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\r': sb.Append("\\r"); break;
                    default:
                        if (c < 32 || c > 0x7f) sb.Append("\\u").Append(((int)c).ToString("X4"));
                        else sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }
    }
}

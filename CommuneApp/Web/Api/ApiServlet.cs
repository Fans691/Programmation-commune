using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using JavaCompat;
using bean;
using user;
using utilitaire;
using BeanChamp = bean.Champ;
using CGenUtil = bean.CGenUtil;

namespace CommuneApp.Web.Api
{
    /// <summary>
    /// Servlet JSON lue par le moteur d'affichage TypeScript (dossier CommuneWeb). Ce sont des servlets du framework
    /// ([WebServlet] + HttpServlet, comme /autocomplete ou /calendrier-data) : la servlet lit la requete, appelle le
    /// framework (CGenUtil, UserEJB, PageInsert...) ou la classe metier, et renvoie du JSON (JSONObject du framework).
    /// Aucune regle metier ici : elles restent dans les classes de Metier/.
    /// - en-tete X-Requested-With obligatoire (un autre site ne peut pas l'envoyer : protection contre la falsification)
    /// - utilisateur connecte obligatoire (attribut "u" de la session, comme les pages JSP), sinon 401
    /// - erreur metier : 400 {"erreur": "message de l'exception"}
    /// </summary>
    public abstract class ApiServlet : HttpServlet
    {
        protected virtual bool connexionRequise() { return true; }

        protected virtual object lire(HttpServletRequest req, UserEJB u) { throw new Exception("Methode GET non prise en charge"); }

        protected virtual object ecrire(HttpServletRequest req, UserEJB u) { throw new Exception("Methode POST non prise en charge"); }

        protected override void doGet(HttpServletRequest req, HttpServletResponse resp) { executer(req, resp, false); }

        protected override void doPost(HttpServletRequest req, HttpServletResponse resp) { executer(req, resp, true); }

        private void executer(HttpServletRequest req, HttpServletResponse resp, bool post)
        {
            resp.setContentType("application/json; charset=UTF-8");
            resp.setHeader("Cache-Control", "no-store");
            PrintWriter sortie = resp.getWriter();
            if (!"XMLHttpRequest".Equals(req.getHeader("X-Requested-With")))
            {
                resp.setStatus(403);
                sortie.write(erreur("Requete refusee"));
                return;
            }
            UserEJB u = (UserEJB) req.getSession().getAttribute("u");
            if (u == null && connexionRequise())
            {
                resp.setStatus(401);
                sortie.write(erreur("Veuillez vous connecter"));
                return;
            }
            try
            {
                object r = post ? ecrire(req, u) : lire(req, u);
                sortie.write(r is JSONArray a ? a.toString() : r is JSONObject o ? o.toString() : "{}");
            }
            catch (Exception e)
            {
                string m = message(e);
                Console.WriteLine("API " + req.getRequestURI() + " : " + m);
                resp.setStatus(400);
                sortie.write(erreur(m));
            }
        }

        private static string erreur(string message) { return new JSONObject().put("erreur", message).toString(); }

        /// <summary>Message de l'exception metier (les appels par reflexion du framework l'enveloppent parfois).</summary>
        public static string message(Exception e)
        {
            Exception x = e;
            while (x.InnerException != null && (x is TargetInvocationException || x is AggregateException || string.IsNullOrEmpty(x.Message))) x = x.InnerException;
            return string.IsNullOrEmpty(x.Message) ? "Erreur" : x.Message;
        }

        protected static bool vide(string s) { return s == null || s.Trim().Length == 0; }

        protected static string param(HttpServletRequest req, string nom)
        {
            string v = req.getParameter(nom);
            return v == null ? null : v.Trim();
        }

        protected static string obligatoire(HttpServletRequest req, string nom)
        {
            string v = param(req, nom);
            if (vide(v)) throw new Exception("Parametre " + nom + " non renseigne");
            return v;
        }

        protected static int entier(HttpServletRequest req, string nom, int defaut)
        {
            int v;
            return int.TryParse(param(req, nom), out v) ? v : defaut;
        }

        /// <summary>Valeur texte placee entre apostrophes dans une condition SQL.</summary>
        protected static string sql(string s) { return s == null ? "" : s.Replace("'", "''"); }
    }

    /// <summary>
    /// Conversion des objets du framework (ClassMAPTable) en JSON pour le moteur d'affichage : colonnes de la table
    /// (ListeColonneTable du framework, memes champs que PageInsert / PageRecherche / PageConsulte) et valeurs lues par
    /// les accesseurs (CGenUtil.getValeurFieldByMethod). Dates au format JJ/MM/AAAA (Utilitaire.datetostring).
    /// </summary>
    public static class ApjJson
    {
        // classes techniques du projet jamais accessibles depuis le navigateur (utilisateurs, societe du gabarit)
        private static readonly string[] NON_EXPOSES = { "user.", "societe." };

        /// <summary>
        /// Classe metier du projet (dossier Metier/, namespace = module, ex. "acte.ActeCivil") : tout nouveau module est
        /// accessible sans rien modifier ici. Refuse les classes du framework, des servlets et les classes techniques.
        /// </summary>
        public static Type typeMetier(string classe)
        {
            if (string.IsNullOrEmpty(classe)) throw new Exception("Classe non renseignee");
            foreach (string m in NON_EXPOSES) if (classe.StartsWith(m, StringComparison.Ordinal)) throw new Exception("Classe non autorisee : " + classe);
            Type t = typeof(ApjJson).Assembly.GetType(classe, false);
            if (t == null || !t.IsClass || (t.Namespace ?? "").Length == 0 || t.Namespace.StartsWith("CommuneApp", StringComparison.Ordinal))
                throw new Exception("Classe non autorisee : " + classe);
            return t;
        }

        /// <summary>Objet neuf d'une classe metier du projet qui herite du framework (ClassMAPTable).</summary>
        public static ClassMAPTable instancier(string classe)
        {
            Type t = typeMetier(classe);
            if (!typeof(ClassMAPTable).IsAssignableFrom(t) || t.IsAbstract) throw new Exception("Classe non autorisee : " + classe);
            return (ClassMAPTable) Activator.CreateInstance(t);
        }

        /// <summary>
        /// Valeur renvoyee par une methode metier -> JSON : objet du framework (ses colonnes), tableau ou liste d'objets
        /// (lignes), dictionnaire (objet JSON), texte, nombre, date, booleen ; JSONObject / JSONArray tels quels.
        /// </summary>
        public static object versJson(object v, Connection c)
        {
            return versJson(v, c, new Dictionary<Type, BeanChamp[]>());
        }

        // colonnes lues une fois par classe (une liste de 100 objets ne relit pas 100 fois la structure de la table)
        private static object versJson(object v, Connection c, Dictionary<Type, BeanChamp[]> cache)
        {
            if (v == null) return JSONObject.NULL;
            if (v is JSONObject || v is JSONArray) return v;
            if (v is ClassMAPTable o)
            {
                BeanChamp[] cols;
                if (!cache.TryGetValue(o.GetType(), out cols)) cache[o.GetType()] = cols = colonnes(o, c);
                return objet(o, cols);
            }
            if (v is string || v is Date || v is JDate || v.GetType().IsPrimitive || v is decimal) return valeur(v);
            if (v is System.Collections.IDictionary d)
            {
                JSONObject j = new JSONObject();
                foreach (System.Collections.DictionaryEntry e in d) j.put(Convert.ToString(e.Key), versJson(e.Value, c, cache));
                return j;
            }
            if (v is System.Collections.IEnumerable liste)
            {
                JSONArray a = new JSONArray();
                foreach (object x in liste) a.put(versJson(x, c, cache));
                return a;
            }
            return valeur(v);
        }

        /// <summary>Type d'affichage d'un champ : date, nombre ou texte.</summary>
        public static string type(FieldInfo f)
        {
            Type t = f.FieldType;
            if (typeof(JDate).IsAssignableFrom(t)) return "date";
            if (t == typeof(int) || t == typeof(double) || t == typeof(float) || t == typeof(long) || t == typeof(short) || t == typeof(decimal)) return "nombre";
            return "texte";
        }

        public static object valeur(object v)
        {
            if (v == null) return JSONObject.NULL;
            if (v is Date d) return Utilitaire.datetostring(d);
            if (v is JDate) return JString.valueOf(v);
            if (v is string || v is int || v is long || v is short || v is double || v is bool) return v;
            if (v is float f) return (double) f;
            if (v is decimal m) return (double) m;
            return JString.valueOf(v);
        }

        public static BeanChamp[] colonnes(ClassMAPTable e, Connection c)
        {
            BeanChamp[] cols = ListeColonneTable.getFromListe(e, c);
            return cols ?? new BeanChamp[0];
        }

        /// <summary>Champ (colonne) de nom donne, sans tenir compte de la casse ; null s'il n'existe pas.</summary>
        public static BeanChamp champ(BeanChamp[] cols, string nom)
        {
            if (nom == null) return null;
            foreach (BeanChamp ch in cols)
            {
                if (ch.getNomClasse() != null && ch.getNomClasse().Name.Equals(nom, StringComparison.OrdinalIgnoreCase)) return ch;
            }
            return null;
        }

        /// <summary>{cle, champs:[{nom, type[, defaut]}]} : description d'une classe (defaut = valeur d'un objet neuf, comme PageInsert).</summary>
        public static JSONObject description(ClassMAPTable e, BeanChamp[] cols, bool avecDefaut)
        {
            ClassMAPTable neuf = avecDefaut ? (ClassMAPTable) Activator.CreateInstance(e.GetType()) : null;
            JSONArray a = new JSONArray();
            foreach (BeanChamp ch in cols)
            {
                FieldInfo f = ch.getNomClasse();
                if (f == null) continue;
                JSONObject o = new JSONObject();
                o.put("nom", f.Name);
                o.put("type", type(f));
                if (avecDefaut) o.put("defaut", valeur(CGenUtil.getValeurFieldByMethod(neuf, f.Name)));
                a.put(o);
            }
            JSONObject r = new JSONObject();
            r.put("cle", e.getAttributIDName() ?? "id");
            r.put("champs", a);
            return r;
        }

        public static JSONObject objet(ClassMAPTable o, BeanChamp[] cols)
        {
            JSONObject j = new JSONObject();
            foreach (BeanChamp ch in cols)
            {
                FieldInfo f = ch.getNomClasse();
                if (f == null) continue;
                j.put(f.Name, valeur(CGenUtil.getValeurFieldByMethod(o, f.Name)));
            }
            return j;
        }

        public static JSONArray lignes(object[] objets, BeanChamp[] cols)
        {
            JSONArray a = new JSONArray();
            if (objets != null) foreach (object o in objets) a.put(objet((ClassMAPTable) o, cols));
            return a;
        }

        /// <summary>Options d'une liste deroulante : [{valeur, libelle}].</summary>
        public static JSONArray options(object[] objets, string colValeur, string colLibelle)
        {
            JSONArray a = new JSONArray();
            if (objets == null) return a;
            foreach (object o in objets)
            {
                ClassMAPTable t = (ClassMAPTable) o;
                JSONObject j = new JSONObject();
                j.put("valeur", JString.valueOf(CGenUtil.getValeurFieldByMethod(t, colValeur)));
                object lib = CGenUtil.getValeurFieldByMethod(t, colLibelle);
                j.put("libelle", lib == null ? "" : (lib is Date d ? Utilitaire.datetostring(d) : JString.valueOf(lib)));
                a.put(j);
            }
            return a;
        }

        public static JSONArray texte(string[] valeurs)
        {
            JSONArray a = new JSONArray();
            if (valeurs != null) foreach (string v in valeurs) a.put(v ?? "");
            return a;
        }

        public static JSONArray texte(string[][] lignes)
        {
            JSONArray a = new JSONArray();
            if (lignes != null) foreach (string[] l in lignes) a.put(texte(l));
            return a;
        }
    }

    /// <summary>
    /// Criteres envoyes par le moteur d'affichage (equivalent des criteres de PageRecherche) :
    ///   crit_&lt;champ&gt;  critere de recherche : texte = LIKE du framework (CGenUtil.makeWhere), sinon egalite
    ///   min_&lt;champ&gt;, max_&lt;champ&gt;  intervalle (dates JJ/MM/AAAA ou nombres) : colInt / valInt du framework
    ///   eq_&lt;champ&gt;    egalite exacte (filtre fixe : onglet d'une fiche, liste liee)
    ///   ne_&lt;champ&gt;    difference
    ///   null_&lt;champ&gt;  1 = vide, 0 = renseigne
    ///   ordre          "champ [asc|desc] [nulls first|last], ..."
    ///   motscles       texte cherche dans toutes les colonnes texte (recherche par mots-cles)
    /// Les noms de champs sont controles (colonnes de la classe) et les valeurs echappees ou validees.
    /// </summary>
    public class Criteres
    {
        public string[] colInt;
        public string[] valInt;
        public string apresWhere = "";
        public string ordre = "";

        private static readonly Regex DATE = new Regex(@"^\d{2}/\d{2}/\d{4}$");
        private static readonly Regex NOMBRE = new Regex(@"^-?\d+([.,]\d+)?$");
        private static readonly Regex ORDRE = new Regex(@"^([A-Za-z_][A-Za-z0-9_]*)(\s+(asc|desc))?(\s+nulls\s+(first|last))?$", RegexOptions.IgnoreCase);

        public static Criteres lire(HttpServletRequest req, ClassMAPTable e, BeanChamp[] cols)
        {
            Criteres cr = new Criteres();
            StringBuilder w = new StringBuilder();
            List<string> intervalles = new List<string>();
            foreach (string p in req.getParameterNames())
            {
                int i = p.IndexOf('_');
                if (i <= 0) continue;
                string prefixe = p.Substring(0, i), nom = p.Substring(i + 1);
                if (prefixe != "crit" && prefixe != "min" && prefixe != "max" && prefixe != "eq" && prefixe != "ne" && prefixe != "null") continue;
                BeanChamp ch = ApjJson.champ(cols, nom);
                if (ch == null) throw new Exception("Champ inconnu : " + nom);
                FieldInfo f = ch.getNomClasse();
                string col = f.Name;
                string type = ApjJson.type(f);
                string v = req.getParameter(p);
                v = v == null ? "" : v.Trim();
                if (prefixe == "min" || prefixe == "max")
                {
                    if (!intervalles.Contains(col)) intervalles.Add(col);
                    continue;
                }
                if (prefixe == "null")
                {
                    if (v == "1") w.Append(" and ").Append(col).Append(" is null");
                    else if (v == "0") w.Append(" and ").Append(col).Append(" is not null");
                    continue;
                }
                if (v.Length == 0) continue;
                if (prefixe == "crit" && type == "texte")
                {
                    // critere du formulaire de recherche : place dans l'objet, le framework fait le LIKE (makeWhere)
                    CGenUtil.setValChamp(e, f, v);
                    continue;
                }
                string op = prefixe == "ne" ? " <> " : " = ";
                w.Append(" and ").Append(col).Append(op).Append(litteral(type, v));
            }
            // recherche par mots-cles : le texte dans au moins une colonne texte
            string motscles = req.getParameter("motscles");
            if (!string.IsNullOrWhiteSpace(motscles))
            {
                List<string> ou = new List<string>();
                string mc = motscles.Trim().Replace("'", "''");
                foreach (BeanChamp ch in cols)
                {
                    if (ch.getNomClasse() != null && ApjJson.type(ch.getNomClasse()) == "texte")
                        ou.Add("upper(" + ch.getNomClasse().Name + ") like upper('%" + mc + "%')");
                }
                if (ou.Count > 0) w.Append(" and (").Append(string.Join(" or ", ou)).Append(")");
            }
            if (intervalles.Count > 0)
            {
                cr.colInt = intervalles.ToArray();
                cr.valInt = new string[intervalles.Count * 2];
                for (int k = 0; k < intervalles.Count; k++)
                {
                    string type = ApjJson.type(ApjJson.champ(cols, intervalles[k]).getNomClasse());
                    cr.valInt[2 * k] = borne(type, req.getParameter("min_" + intervalles[k]));
                    cr.valInt[2 * k + 1] = borne(type, req.getParameter("max_" + intervalles[k]));
                }
            }
            cr.apresWhere = w.ToString();
            cr.ordre = ordreSql(req.getParameter("ordre"), cols);
            return cr;
        }

        private static string litteral(string type, string v)
        {
            if (type == "nombre")
            {
                if (!NOMBRE.IsMatch(v)) throw new Exception("Nombre invalide : " + v);
                return v.Replace(',', '.');
            }
            if (type == "date")
            {
                if (!DATE.IsMatch(v)) throw new Exception("Date invalide : " + v + " (format JJ/MM/AAAA)");
                return "TO_DATE('" + v + "','DD/MM/YYYY')";
            }
            return "'" + v.Replace("'", "''") + "'";
        }

        // borne d'un intervalle : le framework attend la chaine vide "" (litteral) quand la borne n'est pas donnee
        private static string borne(string type, string v)
        {
            v = v == null ? "" : v.Trim();
            if (v.Length == 0) return "";
            if (type == "date" && !DATE.IsMatch(v)) throw new Exception("Date invalide : " + v + " (format JJ/MM/AAAA)");
            if (type == "nombre" && !NOMBRE.IsMatch(v)) throw new Exception("Nombre invalide : " + v);
            if (type == "texte") throw new Exception("Intervalle impossible sur un texte");
            return type == "nombre" ? v.Replace(',', '.') : v;
        }

        public static string ordreSql(string ordre, BeanChamp[] cols)
        {
            if (string.IsNullOrWhiteSpace(ordre)) return "";
            List<string> parties = new List<string>();
            foreach (string p in ordre.Split(','))
            {
                string t = Regex.Replace(p.Trim(), @"\s+", " ");
                Match m = ORDRE.Match(t);
                if (!m.Success || ApjJson.champ(cols, m.Groups[1].Value) == null) throw new Exception("Tri invalide : " + p);
                parties.Add(t);
            }
            return " order by " + string.Join(", ", parties);
        }

        /// <summary>Colonnes a totaliser (nombres de la classe), null si aucune.</summary>
        public static string[] sommes(string liste, BeanChamp[] cols)
        {
            if (string.IsNullOrWhiteSpace(liste)) return null;
            List<string> r = new List<string>();
            foreach (string s in liste.Split(','))
            {
                BeanChamp ch = ApjJson.champ(cols, s.Trim());
                if (ch == null || ApjJson.type(ch.getNomClasse()) != "nombre") throw new Exception("Somme impossible : " + s);
                r.Add(ch.getNomClasse().Name);
            }
            return r.ToArray();
        }
    }
}

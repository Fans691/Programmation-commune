using System;
using System.Reflection;
using JavaCompat;
using user;
using utilitaire;

namespace CommuneApp.Web.Api
{
    /// <summary>
    /// Rend une methode d'une classe metier appelable depuis l'affichage, sans ecrire de servlet :
    ///   [ApiMethode]
    ///   public static object resume(Parametres p, string u, Connection c) { ... }
    /// p = parametres envoyes par la page, u = utilisateur connecte (refUser du framework), c = connexion (transaction).
    /// Affichage : apj.appeler('module.Classe', 'resume', { id }) (lecture) ou apj.executer(...) (enregistrement).
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ApiMethodeAttribute : Attribute { }

    /// <summary>Parametres envoyes par la page a une methode [ApiMethode] (comme request.getParameter).</summary>
    public sealed class Parametres
    {
        private readonly HttpServletRequest req;

        public Parametres(HttpServletRequest req) { this.req = req; }

        /// <summary>Texte du parametre (sans espaces autour), null s'il est absent.</summary>
        public string texte(string nom)
        {
            string v = req.getParameter(nom);
            return v == null ? null : v.Trim();
        }

        /// <summary>Texte obligatoire : erreur « Parametre ... non renseigne » s'il est vide.</summary>
        public string obligatoire(string nom)
        {
            string v = texte(nom);
            if (string.IsNullOrEmpty(v)) throw new Exception("Parametre " + nom + " non renseigne");
            return v;
        }

        /// <summary>Nombre entier, ou la valeur par defaut.</summary>
        public int entier(string nom, int defaut)
        {
            int v;
            return int.TryParse(texte(nom), out v) ? v : defaut;
        }

        /// <summary>Nombre a virgule (12,5 ou 12.5), ou la valeur par defaut.</summary>
        public double nombre(string nom, double defaut)
        {
            double v;
            string s = texte(nom);
            return s != null && double.TryParse(s.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out v) ? v : defaut;
        }

        /// <summary>Date au format JJ/MM/AAAA (Utilitaire.stringDate du framework), null si vide.</summary>
        public Date date(string nom)
        {
            string s = texte(nom);
            return string.IsNullOrEmpty(s) ? null : Utilitaire.stringDate(s);
        }
    }

    /// <summary>
    /// GET|POST /api/methode?classe=module.Classe&amp;methode=nom&amp;... : appelle la methode [ApiMethode] de la classe
    /// metier et renvoie son resultat en JSON (ApjJson.versJson ; un texte ou un nombre seul arrive dans {"valeur": ...}).
    /// GET = lecture : la transaction est toujours annulee (rien n'est enregistre).
    /// POST = enregistrement : la transaction est validee si la methode reussit, annulee sinon (tout ou rien).
    /// </summary>
    [WebServlet(name = "ApiMethode", urlPatterns = new[] { "/api/methode" })]
    public class MethodeServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u) { return appeler(req, u, false); }

        protected override object ecrire(HttpServletRequest req, UserEJB u) { return appeler(req, u, true); }

        private static object appeler(HttpServletRequest req, UserEJB u, bool enregistrer)
        {
            string classe = obligatoire(req, "classe");
            string nom = obligatoire(req, "methode");
            Type t = ApjJson.typeMetier(classe);
            MethodInfo m = t.GetMethod(nom, BindingFlags.Public | BindingFlags.Static, null,
                    new[] { typeof(Parametres), typeof(string), typeof(Connection) }, null);
            if (m == null || m.GetCustomAttribute<ApiMethodeAttribute>() == null)
                throw new Exception("Methode non disponible : " + classe + "." + nom + " (public static, [ApiMethode], parametres (Parametres p, string u, Connection c))");
            Connection c = new UtilDB().GetConn();
            try
            {
                c.setAutoCommit(false);
                object resultat = m.Invoke(null, new object[] { new Parametres(req), u.getUser().getTuppleID(), c });
                object json = ApjJson.versJson(resultat, c);
                if (enregistrer) c.commit();
                else c.rollback();
                if (json is JSONObject || json is JSONArray) return json;
                return new JSONObject().put("valeur", json);
            }
            catch
            {
                c.rollback();
                throw;
            }
            finally { c.close(); }
        }
    }
}

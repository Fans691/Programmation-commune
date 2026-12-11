using System;
using System.IO;
using JavaCompat;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace CinemaApp.Web
{
    /// <summary>
    /// Objets implicites des pages JSP (request, response) a partir du contexte ASP.NET : ce sont les memes objets
    /// "servlet" que ceux du framework (session JSESSIONID partagee avec les servlets APJ).
    /// </summary>
    public static class Jsp
    {
        public static HttpServletRequest Request(HttpContext ctx) { return ServletRegistry.GetRequest(ctx); }
        public static HttpServletResponse Response(HttpContext ctx) { return ServletRegistry.GetResponse(ctx); }

        /// <summary>Chemin de la vue Razor d'une page JSP : "cinema/film-liste.jsp" -> "/Pages/pages/cinema/film-liste.cshtml".</summary>
        public static string Vue(string pageJsp)
        {
            string p = pageJsp ?? "";
            int q = p.IndexOf('?'); if (q >= 0) p = p.Substring(0, q);
            int a = p.IndexOf('&'); if (a >= 0) p = p.Substring(0, a);
            p = p.Replace('\\', '/').TrimStart('/');
            if (p.StartsWith("pages/")) p = p.Substring("pages/".Length);
            if (p.EndsWith(".jsp")) p = p.Substring(0, p.Length - 4);
            return "/Pages/pages/" + p + ".cshtml";
        }
    }

    /// <summary>javax.servlet.jsp.JspWriter : ecrit directement dans la sortie de la vue (texte non encode, comme la JSP).</summary>
    public class JspWriter
    {
        private readonly TextWriter w;
        public JspWriter(TextWriter w) { this.w = w; }
        public virtual void write(string s) { if (s != null) w.Write(s); }
        public virtual void write(char c) { w.Write(c); }
        public virtual void write(int c) { w.Write((char)c); }
        public virtual void print(string s) { w.Write(s ?? "null"); }
        public virtual void print(object o) { w.Write(JString.valueOf(o)); }
        public virtual void print(bool b) { w.Write(JString.valueOf(b)); }
        public virtual void print(int i) { w.Write(JString.valueOf(i)); }
        public virtual void print(long l) { w.Write(JString.valueOf(l)); }
        public virtual void print(double d) { w.Write(JString.valueOf(d)); }
        public virtual void print(char c) { w.Write(c); }
        public virtual void println() { w.Write("\n"); }
        public virtual void println(string s) { print(s); println(); }
        public virtual void println(object o) { print(o); println(); }
        public virtual void println(int i) { print(i); println(); }
        public virtual void println(double d) { print(d); println(); }
        public virtual void println(bool b) { print(b); println(); }
        public virtual void flush() { w.Flush(); }
        public virtual void close() { }
    }

    /// <summary>&lt;jsp:include page="..."&gt; (+ &lt;jsp:param&gt;) : rend la vue Razor de la page incluse a cet endroit.</summary>
    public static class JspInclude
    {
        public static void inclure(IHtmlHelper html, HttpServletRequest request, JspWriter @out, string pageCourante, string page, params string[] nomsValeurs)
        {
            // chemin relatif a la page courante (comme une JSP)
            string chemin = page ?? "";
            if (!chemin.StartsWith("/"))
            {
                int i = pageCourante.LastIndexOf('/');
                string dir = i >= 0 ? pageCourante.Substring(0, i + 1) : "";
                chemin = dir + chemin;
            }
            string[] parts = chemin.TrimStart('/').Split('/');
            var pile = new System.Collections.Generic.List<string>();
            foreach (string s in parts)
            {
                if (s == "..") { if (pile.Count > 0) pile.RemoveAt(pile.Count - 1); }
                else if (s != "." && s != "") pile.Add(s);
            }
            string rel = string.Join("/", pile);
            @out.flush();
            using (request.inclureParametres(nomsValeurs))
            {
                html.RenderPartialAsync(Jsp.Vue(rel)).GetAwaiter().GetResult();
            }
        }
    }
}

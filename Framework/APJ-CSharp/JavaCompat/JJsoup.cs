using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using HtmlAgilityPack;
using org.jsoup.nodes;
using org.jsoup.select;

namespace org.jsoup
{
    /// <summary>org.jsoup.Jsoup sur HtmlAgilityPack.</summary>
    public static class Jsoup
    {
        public static Document parse(string html)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(html ?? "");
            return new Document(doc);
        }
    }
}

namespace org.jsoup.nodes
{
    /// <summary>org.jsoup.nodes.Element</summary>
    public class Element
    {
        internal readonly HtmlNode noeud;
        internal Element(HtmlNode n) { noeud = n; }

        /// <summary>select(css) : l'element et ses descendants, dans l'ordre du document.</summary>
        public virtual Elements select(string css) { return new Elements(Selecteur.Selectionner(noeud, css).Select(n => new Element(n))); }
        public virtual Element selectFirst(string css) { HtmlNode n = Selecteur.Selectionner(noeud, css).FirstOrDefault(); return n == null ? null : new Element(n); }

        /// <summary>text() : texte normalise (entites decodees, espaces fusionnes, sans blancs de bord).</summary>
        public virtual string text() { return Regex.Replace(HtmlEntity.DeEntitize(noeud.InnerText ?? ""), @"\s+", " ").Trim(); }
        public virtual string html() { return noeud.InnerHtml; }
        public virtual string outerHtml() { return noeud.OuterHtml; }
        public virtual string attr(string nom) { return HtmlEntity.DeEntitize(noeud.GetAttributeValue(nom, "")); }
        public virtual bool hasAttr(string nom) { return noeud.Attributes[nom] != null; }
        public virtual string tagName() { return noeud.Name; }
        public virtual string id() { return noeud.Id; }
        public virtual bool hasClass(string c) { return noeud.GetClasses().Contains(c); }
        public virtual Elements children() { return new Elements(noeud.ChildNodes.Where(x => x.NodeType == HtmlNodeType.Element).Select(x => new Element(x))); }
        public virtual Element parent() { return noeud.ParentNode == null ? null : new Element(noeud.ParentNode); }
        public override bool Equals(object o) { return o is Element e && ReferenceEquals(e.noeud, noeud); }
        public override int GetHashCode() { return noeud.GetHashCode(); }
        public override string ToString() { return outerHtml(); }
    }

    /// <summary>org.jsoup.nodes.Document</summary>
    public class Document : Element
    {
        internal Document(HtmlDocument d) : base(d.DocumentNode) { }
        public virtual Element body() { HtmlNode b = noeud.SelectSingleNode("//body"); return b == null ? null : new Element(b); }
        public virtual string title() { HtmlNode t = noeud.SelectSingleNode("//title"); return t == null ? "" : new Element(t).text(); }
    }

    /// <summary>
    /// Sous-ensemble des selecteurs CSS de jsoup : groupes separes par ',', combinateur descendant (espace),
    /// selecteurs simples "tag", ".classe", "tag.classe", "#id", "*".
    /// </summary>
    internal static class Selecteur
    {
        public static List<HtmlNode> Selectionner(HtmlNode contexte, string css)
        {
            var retenus = new HashSet<HtmlNode>();
            foreach (string groupe in css.Split(','))
            {
                string[] etapes = groupe.Trim().Split(new[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                if (etapes.Length == 0) continue;
                IEnumerable<HtmlNode> courant = new[] { contexte };
                for (int i = 0; i < etapes.Length; i++)
                {
                    string etape = etapes[i];
                    bool inclureSoi = i == 0;
                    courant = courant.SelectMany(n => (inclureSoi ? n.DescendantsAndSelf() : n.Descendants()).Where(d => d.NodeType == HtmlNodeType.Element && Correspond(d, etape))).Distinct().ToList();
                }
                foreach (HtmlNode n in courant) retenus.Add(n);
            }
            // ordre du document
            return contexte.DescendantsAndSelf().Where(retenus.Contains).ToList();
        }

        private static bool Correspond(HtmlNode n, string simple)
        {
            var m = Regex.Match(simple, @"^([\w*-]*)((?:[.#][\w-]+)*)$");
            if (!m.Success) return false;
            string tag = m.Groups[1].Value;
            if (tag.Length > 0 && tag != "*" && !n.Name.Equals(tag, StringComparison.OrdinalIgnoreCase)) return false;
            foreach (Match q in Regex.Matches(m.Groups[2].Value, @"([.#])([\w-]+)"))
            {
                if (q.Groups[1].Value == "." && !n.GetClasses().Contains(q.Groups[2].Value)) return false;
                if (q.Groups[1].Value == "#" && n.Id != q.Groups[2].Value) return false;
            }
            return true;
        }
    }
}

namespace org.jsoup.select
{
    /// <summary>org.jsoup.select.Elements (liste d'elements).</summary>
    public class Elements : List<Element>
    {
        public Elements() { }
        public Elements(IEnumerable<Element> e) : base(e) { }
        public virtual Element first() { return Count == 0 ? null : this[0]; }
        public virtual Element last() { return Count == 0 ? null : this[Count - 1]; }
        public virtual Elements select(string css) { var r = new Elements(); foreach (Element e in this) foreach (Element x in e.select(css)) if (!r.Contains(x)) r.Add(x); return r; }
        public virtual string text() { return string.Join(" ", this.Select(e => e.text()).Where(t => t.Length > 0)); }
    }
}

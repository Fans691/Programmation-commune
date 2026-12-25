using System;
using System.Collections.Generic;
using JavaCompat;
using affichage;
using bean;
using user;
using utilitaire;
using BeanChamp = bean.Champ;
using CGenUtil = bean.CGenUtil;
using ClassFille = bean.ClassFille;
using ClassMere = bean.ClassMere;

namespace CommuneApp.Web.Api
{
    /// <summary>GET /api/champs?classe=... : champs d'une classe (comme PageInsert : colonnes + valeurs d'un objet neuf).</summary>
    [WebServlet(name = "ApiChamps", urlPatterns = new[] { "/api/champs" })]
    public class ChampsServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u)
        {
            ClassMAPTable e = ApjJson.instancier(req.getParameter("classe"));
            Connection c = new UtilDB().GetConn();
            try
            {
                return ApjJson.description(e, ApjJson.colonnes(e, c), true);
            }
            finally { c.close(); }
        }
    }

    /// <summary>
    /// GET /api/rechercher : recherche paginee de PageRecherche (UserEJB.getDataPage / getData du framework, memes
    /// criteres, memes totaux). Parametres : classe, criteres (voir Criteres), page (1 par defaut), npp (0 = valeur du
    /// framework, -1 = tout), somme (colonnes a totaliser).
    /// Reponse : {cle, champs, lignes, total, page, npp, sommes}.
    /// </summary>
    [WebServlet(name = "ApiRechercher", urlPatterns = new[] { "/api/rechercher" })]
    public class RechercheServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u)
        {
            ClassMAPTable e = ApjJson.instancier(req.getParameter("classe"));
            Connection c = new UtilDB().GetConn();
            try
            {
                BeanChamp[] cols = ApjJson.colonnes(e, c);
                Criteres cr = Criteres.lire(req, e, cols);
                string[] sommes = Criteres.sommes(req.getParameter("somme"), cols);
                int npp = entier(req, "npp", 0);
                int page = Math.Max(1, entier(req, "page", 1));
                double[] valeurs = new double[sommes == null ? 0 : sommes.Length];
                object[] res;
                long total;
                if (npp < 0)
                {
                    res = u.getData(e, cr.colInt, cr.valInt, c, cr.apresWhere + cr.ordre);
                    total = res.Length;
                    page = 1;
                    foreach (object o in res)
                    {
                        for (int i = 0; i < valeurs.Length; i++)
                        {
                            object v = CGenUtil.getValeurFieldByMethod((ClassMAPTable) o, sommes[i]);
                            if (v != null) valeurs[i] += Convert.ToDouble(v);
                        }
                    }
                }
                else
                {
                    if (npp == 0) npp = Parametre.getNbParPage();
                    ResultatEtSomme rs = u.getDataPage(e, cr.colInt, cr.valInt, page, cr.apresWhere + cr.ordre, sommes, c, npp);
                    res = rs.getResultat();
                    double[] sn = rs.getSommeEtNombre();
                    total = sn == null || sn.Length == 0 ? res.Length : (long) sn[sn.Length - 1];
                    for (int i = 0; i < valeurs.Length && sn != null && i < sn.Length - 1; i++) valeurs[i] = sn[i];
                }
                JSONObject r = ApjJson.description(e, cols, false);
                r.put("lignes", ApjJson.lignes(res, cols));
                r.put("total", total);
                r.put("page", page);
                r.put("npp", npp);
                JSONObject s = new JSONObject();
                for (int i = 0; i < valeurs.Length; i++) s.put(sommes[i], valeurs[i]);
                r.put("sommes", s);
                return r;
            }
            finally { c.close(); }
        }
    }

    /// <summary>GET /api/objet?classe=...&amp;id=... : un objet (fiche, formulaire de modification) : {cle, champs, objet}.</summary>
    [WebServlet(name = "ApiObjet", urlPatterns = new[] { "/api/objet" })]
    public class ObjetServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u)
        {
            ClassMAPTable e = ApjJson.instancier(req.getParameter("classe"));
            string id = obligatoire(req, "id");
            Connection c = new UtilDB().GetConn();
            try
            {
                BeanChamp[] cols = ApjJson.colonnes(e, c);
                object[] res = u.getData(e, null, null, c, " and " + e.getAttributIDName() + " = '" + sql(id) + "'");
                if (res.Length == 0) throw new Exception("Introuvable : " + id);
                JSONObject r = ApjJson.description(e, cols, false);
                r.put("objet", ApjJson.objet((ClassMAPTable) res[0], cols));
                return r;
            }
            finally { c.close(); }
        }
    }

    /// <summary>
    /// GET /api/liste : options d'une liste deroulante (affichage.Liste du framework) : classe, valeur (colonne de la
    /// valeur, id par defaut), libelle (colonne affichee), criteres (eq_, null_...), tri (par libelle par defaut).
    /// </summary>
    [WebServlet(name = "ApiListe", urlPatterns = new[] { "/api/liste" })]
    public class ListeServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u)
        {
            ClassMAPTable e = ApjJson.instancier(req.getParameter("classe"));
            Connection c = new UtilDB().GetConn();
            try
            {
                BeanChamp[] cols = ApjJson.colonnes(e, c);
                BeanChamp valeur = ApjJson.champ(cols, param(req, "valeur") ?? e.getAttributIDName());
                BeanChamp libelle = ApjJson.champ(cols, obligatoire(req, "libelle"));
                if (valeur == null || libelle == null) throw new Exception("Colonne de liste inconnue");
                Criteres cr = Criteres.lire(req, e, cols);
                string ordre = cr.ordre.Length > 0 ? cr.ordre : " order by " + libelle.getNomClasse().Name;
                object[] res = u.getData(e, cr.colInt, cr.valInt, c, cr.apresWhere + ordre);
                return ApjJson.options(res, valeur.getNomClasse().Name, libelle.getNomClasse().Name);
            }
            finally { c.close(); }
        }
    }

    /// <summary>
    /// POST /api/crud : CRUD generique du framework, meme logique que pages/apresTarif.jsp :
    ///   acte=insert  : PageInsert(objet, requete).getObjectAvecValeur() puis UserEJB.createObject (insert avec id = update)
    ///   acte=update  : Page(objet, requete).getObjectAvecValeur() puis UserEJB.updateObject (tous les champs sont envoyes)
    ///   acte=delete, valider, annuler : UserEJB.deleteObject / validerObject / annulerObject sur l'id
    /// Parametres : acte, classe, nomtable, id + les champs (dates JJ/MM/AAAA). Reponse : {id}.
    /// </summary>
    [WebServlet(name = "ApiCrud", urlPatterns = new[] { "/api/crud" })]
    public class CrudServlet : ApiServlet
    {
        protected override object ecrire(HttpServletRequest req, UserEJB u)
        {
            ClassMAPTable t = ApjJson.instancier(req.getParameter("classe"));
            string acte = obligatoire(req, "acte");
            string nomtable = param(req, "nomtable");
            string id = param(req, "id");
            if (acte.Equals("insert", StringComparison.OrdinalIgnoreCase) && !vide(req.getParameter(t.getAttributIDName()))) acte = "update";
            switch (acte.ToLowerInvariant())
            {
                case "insert":
                {
                    ClassMAPTable f = new PageInsert(t, req).getObjectAvecValeur();
                    if (!vide(nomtable)) f.setNomTable(nomtable);
                    ClassMAPTable o = (ClassMAPTable) u.createObject(f);
                    id = o != null ? o.getTuppleID() : id;
                    break;
                }
                case "update":
                {
                    ClassMAPTable f = new Page(t, req).getObjectAvecValeur();
                    if (!vide(nomtable)) f.setNomTable(nomtable);
                    u.updateObject(f);
                    id = f.getTuppleID();
                    break;
                }
                case "delete":
                {
                    // sans id, le framework supprimerait la premiere ligne trouvee
                    if (vide(id)) throw new Exception("Identifiant obligatoire pour supprimer");
                    t.setValChamp(t.getAttributIDName(), id);
                    if (!vide(nomtable)) t.setNomTable(nomtable);
                    u.deleteObject(t);
                    break;
                }
                case "valider":
                {
                    if (vide(id)) throw new Exception("Identifiant obligatoire pour valider");
                    t.setValChamp(t.getAttributIDName(), id);
                    if (!vide(nomtable)) t.setNomTable(nomtable);
                    ClassMAPTable o = (ClassMAPTable) u.validerObject(t);
                    if (o != null) id = o.getTuppleID();
                    break;
                }
                case "annuler":
                {
                    if (vide(id)) throw new Exception("Identifiant obligatoire pour annuler");
                    t.setValChamp(t.getAttributIDName(), id);
                    u.annulerObject(t);
                    break;
                }
                default:
                    throw new Exception("Action inconnue : " + acte);
            }
            return new JSONObject().put("id", id ?? "");
        }
    }

    /// <summary>
    /// POST /api/multiple : document a lignes (ClassMere et ses ClassFille), meme logique que pages/apresMultiple.jsp :
    ///   acte=insert : PageInsertMultiple(mere, fille, requete) puis UserEJB.createObjectMultiple
    ///   acte=update : UserEJB.updateObjectMultiple ; les lignes retirees du formulaire sont supprimees
    /// Parametres : acte, classe (la mere : elle donne sa classe fille et la colonne de liaison), les champs de la mere,
    /// ids = indices des lignes ("0,1,2") et les champs de chaque ligne suivis de son indice (id_article_0, quantite_0...).
    /// Une seule transaction, tout ou rien. Reponse : {id}.
    /// </summary>
    [WebServlet(name = "ApiMultiple", urlPatterns = new[] { "/api/multiple" })]
    public class MultipleServlet : ApiServlet
    {
        protected override object ecrire(HttpServletRequest req, UserEJB u)
        {
            string acte = obligatoire(req, "acte");
            ClassMere mere = ApjJson.instancier(req.getParameter("classe")) as ClassMere;
            if (mere == null) throw new Exception("Cette classe n'a pas de lignes (elle doit heriter de ClassMere)");
            ClassMAPTable fille = ApjJson.instancier(mere.getNomClasseFille());
            string[] indices = vide(param(req, "ids")) ? new string[0] : param(req, "ids").Split(',');
            PageInsertMultiple p = new PageInsertMultiple(mere, fille, req, indices.Length, indices);
            ClassMere document = (ClassMere) p.getObjectAvecValeur();
            ClassMAPTable[] lignes = p.getObjectFilleAvecValeur();
            string liaison = mere.getLiaisonFille();
            if (acte.Equals("insert", StringComparison.OrdinalIgnoreCase))
            {
                ClassMAPTable cree = (ClassMAPTable) u.createObjectMultiple(document, liaison, lignes);
                return new JSONObject().put("id", cree.getTuppleID());
            }
            if (!acte.Equals("update", StringComparison.OrdinalIgnoreCase)) throw new Exception("Action inconnue : " + acte);
            modifier(document, liaison, fille, lignes, obligatoire(req, "id"), u);
            return new JSONObject().put("id", document.getTuppleID());
        }

        private static void modifier(ClassMere document, string liaison, ClassMAPTable fille, ClassMAPTable[] lignes, string id, UserEJB u)
        {
            Connection c = new UtilDB().GetConn();
            try
            {
                c.setAutoCommit(false);
                // lignes du document en base : une ligne modifiee doit en faire partie, une ligne absente du formulaire est supprimee
                object[] enBase = CGenUtil.rechercher((ClassMAPTable) Activator.CreateInstance(fille.GetType()), null, null, c, " and " + liaison + " = '" + sql(id) + "'");
                HashSet<string> retirees = new HashSet<string>();
                foreach (ClassMAPTable l in enBase) retirees.Add(l.getTuppleID());
                foreach (ClassMAPTable l in lignes)
                {
                    if (!vide(l.getTuppleID()) && !retirees.Remove(l.getTuppleID())) throw new Exception("Ligne etrangere au document : " + l.getTuppleID());
                }
                string utilisateur = u.getUser().getTuppleID();
                foreach (ClassMAPTable l in enBase) if (retirees.Contains(l.getTuppleID())) l.deleteToTableWithHisto(utilisateur, c);
                // lignes connues de la mere (controles), puis enregistrement par le framework : mere, puis chaque ligne
                document.setFille(Array.ConvertAll(lignes, l => (ClassFille) l));
                u.updateObjectMultiple(document, liaison, lignes, c);
                c.commit();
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

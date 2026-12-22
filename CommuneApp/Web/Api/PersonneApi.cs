using System;
using JavaCompat;
using bean;
using user;
using utilitaire;
using acte;
using BeanChamp = bean.Champ;
using CGenUtil = bean.CGenUtil;
using Personne = personne.Personne;
using PersonneLib = personne.PersonneLib;

namespace CommuneApp.Web.Api
{
    /// <summary>Personne en JSON court : {id, nom, decede, date_naissance}.</summary>
    internal static class PersonneJson
    {
        public static object court(Personne p)
        {
            if (p == null) return JSONObject.NULL;
            return new JSONObject().put("id", p.getId())
                    .put("nom", (p.getNom() + " " + Utilitaire.champNull(p.getPrenom())).Trim())
                    .put("decede", p.getDate_deces() != null)
                    .put("date_naissance", ApjJson.valeur(p.getDate_naissance()));
        }

        public static object acte(ActeCivil a)
        {
            if (a == null) return JSONObject.NULL;
            return new JSONObject().put("id", a.getId()).put("numero", a.getNumeroRegistre());
        }
    }

    /// <summary>
    /// GET /api/personne/fiche?id=... : fiche d'une personne (vue PERSONNE_LIB) + conjoint actuel et situation
    /// matrimoniale (ActeMariage.mariageEnCours / conjointDe / situation), age (Personne.getAge), comme personne-fiche.jsp.
    /// </summary>
    [WebServlet(name = "ApiPersonneFiche", urlPatterns = new[] { "/api/personne/fiche" })]
    public class PersonneFicheServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u)
        {
            string id = obligatoire(req, "id");
            Connection c = new UtilDB().GetConn();
            try
            {
                PersonneLib modele = new PersonneLib();
                BeanChamp[] cols = ApjJson.colonnes(modele, c);
                object[] res = u.getData(modele, null, null, c, " and id = '" + sql(id) + "'");
                if (res.Length == 0) throw new Exception("Personne introuvable");
                PersonneLib p = (PersonneLib) res[0];
                ActeCivil mariage = ActeMariage.mariageEnCours(p.getId(), c);
                Personne conjoint = mariage != null ? Personne.charger(ActeMariage.conjointDe(mariage, p.getId(), c), c) : null;
                bool decede = p.getDate_deces() != null;
                JSONObject r = ApjJson.description(modele, cols, false);
                r.put("objet", ApjJson.objet(p, cols));
                r.put("conjoint", PersonneJson.court(conjoint));
                r.put("situation", ActeMariage.situation(p.getId(), c));
                r.put("age", p.getAge(decede ? p.getDate_deces() : null));
                r.put("decede", decede);
                return r;
            }
            finally { c.close(); }
        }
    }

    /// <summary>
    /// GET /api/personne/famille?id=... : onglet « Situation matrimoniale et famille » (commune/inc/personne-famille.jsp) :
    /// historique des mariages (ActeMariage.historique), pere et mere (acte de naissance valide), conjoint, enfants.
    /// </summary>
    [WebServlet(name = "ApiPersonneFamille", urlPatterns = new[] { "/api/personne/famille" })]
    public class PersonneFamilleServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u)
        {
            string id = sql(obligatoire(req, "id"));
            Connection c = new UtilDB().GetConn();
            try
            {
                JSONObject r = new JSONObject();
                r.put("situation", ActeMariage.situation(id, c));
                r.put("mariages", ApjJson.texte(ActeMariage.historique(id, c)));
                JSONArray liens = new JSONArray();
                ActeCivil[] naiss = (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c,
                        " and etat = 11 and id_titulaire = '" + id + "' and " + TypeActe.conditionCode("NAISSANCE"));
                ActeCivil an = naiss.Length > 0 ? naiss[0] : null;
                ActeNaissance dn = an != null ? (ActeNaissance) an.chargerDetail(c) : null;
                string sansActe = "Non enregistré : pas d'acte de naissance dans le registre";
                liens.put(lien("Père", dn != null && dn.getId_pere() != null ? Personne.charger(dn.getId_pere(), c) : null, an, dn == null ? sansActe : "Non déclaré"));
                liens.put(lien("Mère", dn != null && dn.getId_mere() != null ? Personne.charger(dn.getId_mere(), c) : null, an, dn == null ? sansActe : "Non déclarée"));
                ActeCivil mariage = ActeMariage.mariageEnCours(id, c);
                liens.put(lien("Conjoint(e)", mariage == null ? null : Personne.charger(ActeMariage.conjointDe(mariage, id, c), c), mariage, "Aucun mariage en cours"));
                ActeCivil[] enfants = (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c,
                        " and etat = 11 and " + TypeActe.conditionCode("NAISSANCE")
                        + " and id in (select id_acte from acte_naissance where id_pere = '" + id + "' or id_mere = '" + id + "') order by date_acte");
                foreach (ActeCivil a in enfants) liens.put(lien("Enfant", Personne.charger(a.getId_titulaire(), c), a, ""));
                if (enfants.Length == 0) liens.put(lien("Enfant(s)", null, null, "Aucun enfant enregistré"));
                r.put("liens", liens);
                return r;
            }
            finally { c.close(); }
        }

        private static JSONObject lien(string nom, Personne p, ActeCivil a, string remarque)
        {
            return new JSONObject().put("lien", nom).put("personne", PersonneJson.court(p))
                    .put("acte", p == null ? JSONObject.NULL : PersonneJson.acte(a)).put("remarque", remarque);
        }
    }
}

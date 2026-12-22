using System;
using JavaCompat;
using affichage;
using bean;
using user;
using utilitaire;
using acte;
using BeanChamp = bean.Champ;
using CGenUtil = bean.CGenUtil;
using Commune = commune.Commune;
using FokotanyLib = fokotany.FokotanyLib;
using LogementLib = logement.LogementLib;
using MouvementLib = mouvement.MouvementLib;
using Personne = personne.Personne;
using PersonneLib = personne.PersonneLib;

namespace CommuneApp.Web.Api
{
    /// <summary>Lectures communes aux servlets du module Actes.</summary>
    internal static class ActeJson
    {
        public static object[] chercher(ClassMAPTable e, string apresWhere, Connection c)
        {
            return CGenUtil.rechercher(e, null, null, c, apresWhere);
        }

        public static JSONArray lignes(ClassMAPTable modele, string apresWhere, Connection c)
        {
            return ApjJson.lignes(chercher(modele, apresWhere, c), ApjJson.colonnes(modele, c));
        }

        public static ActeCivilLib acteLib(string id, Connection c)
        {
            object[] r = chercher(new ActeCivilLib(), " and id = '" + id.Replace("'", "''") + "'", c);
            if (r.Length == 0) throw new Exception("Acte introuvable : " + id);
            return (ActeCivilLib) r[0];
        }

        /// <summary>Options d'une liste de personnes (vue PERSONNE_LIB, libelle nom_complet) avec un filtre metier.</summary>
        public static JSONArray personnes(string filtre, Connection c)
        {
            return ApjJson.options(chercher(new PersonneLib(), filtre + " order by nom_complet", c), "id", "nom_complet");
        }

        public static JSONObject prix(TypeActe t)
        {
            return new JSONObject().put("nom", t.getNom()).put("prix", t.getPrix());
        }
    }

    /// <summary>GET /api/acte/types : types d'actes actifs (acte-choix), avec l'indicateur demenagement (interne / externe detecte a la creation).</summary>
    [WebServlet(name = "ApiActeTypes", urlPatterns = new[] { "/api/acte/types" })]
    public class ActeTypesServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u)
        {
            Connection c = new UtilDB().GetConn();
            try
            {
                TypeActeLib modele = new TypeActeLib();
                BeanChamp[] cols = ApjJson.colonnes(modele, c);
                JSONArray a = new JSONArray();
                foreach (object o in ActeJson.chercher(modele, " and actif = 1 order by rang, nom", c))
                {
                    TypeActeLib t = (TypeActeLib) o;
                    a.put(ApjJson.objet(t, cols).put("demenagement", ActeDemenagement.estDemenagement(t.getCode())));
                }
                return a;
            }
            finally { c.close(); }
        }
    }

    /// <summary>GET /api/acte/classes : informations specifiques possibles d'un type d'acte (TypeActe.CLASSES_DETAIL / LIBELLES_DETAIL).</summary>
    [WebServlet(name = "ApiActeClasses", urlPatterns = new[] { "/api/acte/classes" })]
    public class ActeClassesServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u)
        {
            JSONArray a = new JSONArray();
            for (int i = 0; i < TypeActe.CLASSES_DETAIL.Length; i++)
                a.put(new JSONObject().put("valeur", TypeActe.CLASSES_DETAIL[i] ?? "").put("libelle", TypeActe.LIBELLES_DETAIL[i] ?? ""));
            return a;
        }
    }

    /// <summary>
    /// GET /api/acte/formulaire?id_type_acte=... ou ?code=... : tout ce qu'il faut au formulaire de creation d'un acte
    /// (acte/acte-saisie) : type et prix, champs de l'acte, du detail (TYPE_ACTE.CLASSE_DETAIL) et de la personne creee
    /// par l'acte (naissance, arrivee : ActeDetail.champsNouvellePersonne), listes filtrees par les regles metier
    /// (ActeCivil.filtreTitulaire / filtreDemandeur...).
    /// </summary>
    [WebServlet(name = "ApiActeFormulaire", urlPatterns = new[] { "/api/acte/formulaire" })]
    public class ActeFormulaireServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u)
        {
            Connection c = new UtilDB().GetConn();
            try
            {
                string idType = param(req, "id_type_acte");
                TypeActe type = vide(idType) ? TypeActe.chargerParCode(param(req, "code"), c) : TypeActe.charger(idType, c);
                ActeDetail modele = type.creerDetail();
                bool creePersonne = modele != null && modele.creeTitulaire();
                bool demenagement = ActeDemenagement.estDemenagement(type.getCode());
                JSONObject r = new JSONObject();
                r.put("type", new JSONObject().put("id", type.getId()).put("code", type.getCode()).put("nom", type.getNom())
                        .put("prix", type.getPrix()).put("description", type.getDescription() ?? ""));
                r.put("creePersonne", creePersonne);
                r.put("demenagement", demenagement);
                if (demenagement || "MARIAGE".Equals(type.getCode()))
                {
                    r.put("interne", ActeJson.prix(TypeActe.chargerParCode(ActeDemenagement.INTERNE, c)));
                    r.put("externe", ActeJson.prix(TypeActe.chargerParCode(ActeDemenagement.EXTERNE, c)));
                }
                ActeCivil acte = new ActeCivil();
                r.put("acte", ApjJson.description(acte, ApjJson.colonnes(acte, c), true));
                if (modele != null)
                {
                    JSONObject d = ApjJson.description(modele, ApjJson.colonnes(modele, c), true);
                    d.put("classe", modele.GetType().FullName);
                    r.put("detail", d);
                }
                if (creePersonne)
                {
                    Personne p = new Personne();
                    JSONObject dp = ApjJson.description(p, ApjJson.colonnes(p, c), true);
                    dp.put("visibles", ApjJson.texte(modele.champsNouvellePersonne()));
                    r.put("personne", dp);
                }
                // listes deroulantes : filtres des regles metier
                JSONObject listes = new JSONObject();
                if (!creePersonne) listes.put("id_titulaire", ActeJson.personnes(ActeCivil.filtreTitulaire(type), c));
                listes.put("id_demandeur", ActeJson.personnes(ActeCivil.filtreDemandeur(), c));
                if (modele != null)
                {
                    BeanChamp[] cd = ApjJson.colonnes(modele, c);
                    if (ApjJson.champ(cd, "id_pere") != null) listes.put("id_pere", ActeJson.personnes(" and sexe = 'M'", c));
                    if (ApjJson.champ(cd, "id_mere") != null) listes.put("id_mere", ActeJson.personnes(" and sexe = 'F'", c));
                    if (ApjJson.champ(cd, "id_conjoint") != null) listes.put("id_conjoint", ActeJson.personnes(" and date_deces is null", c));
                    if (ApjJson.champ(cd, "id_logement_arrivee") != null)
                        listes.put("id_logement_arrivee", ApjJson.options(ActeJson.chercher(new LogementLib(), " order by libelle_complet", c), "id", "libelle_complet"));
                    if (ApjJson.champ(cd, "nature") != null) listes.put("nature", ApjJson.texte(ActeCin.NATURES));
                    if (ApjJson.champ(cd, "epoux_rejoint") != null) listes.put("epoux_rejoint", ApjJson.texte(new[] { ActeMariage.CONJOINT, ActeMariage.TITULAIRE }));
                }
                r.put("listes", listes);
                return r;
            }
            finally { c.close(); }
        }
    }

    /// <summary>
    /// POST /api/acte/creer : creation d'un acte, meme logique que acte/apres-acte.jsp (acte=creer) :
    /// PageInsert du framework pour l'acte, le detail et la personne creee, puis ActeCivil.creer. Reponse : {id}.
    /// </summary>
    [WebServlet(name = "ApiActeCreer", urlPatterns = new[] { "/api/acte/creer" })]
    public class ActeCreerServlet : ApiServlet
    {
        protected override object ecrire(HttpServletRequest req, UserEJB u)
        {
            TypeActe type = TypeActe.charger(obligatoire(req, "id_type_acte"), null);
            ActeCivil a = (ActeCivil) new PageInsert(new ActeCivil(), req).getObjectAvecValeur();
            a.setId_type_acte(type.getId());
            ActeDetail d = type.creerDetail();
            if (d != null) d = (ActeDetail) new PageInsert(d, req).getObjectAvecValeur();
            // naissance, arrivee : la personne est creee par l'acte
            Personne nouvelle = d != null && d.creeTitulaire() ? (Personne) new PageInsert(new Personne(), req).getObjectAvecValeur() : null;
            ActeCivil cree = ActeCivil.creer(a, d, nouvelle, u.getUser().getTuppleID(), null);
            return new JSONObject().put("id", cree.getId());
        }
    }

    /// <summary>
    /// POST /api/acte/participant : action=ajouter (id_acte, id_personne, id_role) ou action=retirer (id),
    /// comme apres-acte.jsp (UserEJB.createObject / deleteObject ; controles dans ActePersonne). Reponse : {id_acte}.
    /// </summary>
    [WebServlet(name = "ApiActeParticipant", urlPatterns = new[] { "/api/acte/participant" })]
    public class ActeParticipantServlet : ApiServlet
    {
        protected override object ecrire(HttpServletRequest req, UserEJB u)
        {
            string action = obligatoire(req, "action");
            if (action == "ajouter")
            {
                ActePersonne ap = new ActePersonne();
                ap.setId_acte(obligatoire(req, "id_acte"));
                ap.setId_personne(param(req, "id_personne"));
                ap.setId_role(param(req, "id_role"));
                u.createObject(ap);
                return new JSONObject().put("id_acte", ap.getId_acte());
            }
            if (action == "retirer")
            {
                string id = obligatoire(req, "id");
                object[] r = CGenUtil.rechercher(new ActePersonne(), null, null, " and id = '" + sql(id) + "'");
                if (r.Length == 0) throw new Exception("Participant introuvable");
                ActePersonne ap = (ActePersonne) r[0];
                u.deleteObject(ap);
                return new JSONObject().put("id_acte", ap.getId_acte());
            }
            throw new Exception("Action inconnue : " + action);
        }
    }

    /// <summary>GET /api/acte/fiche?id=... : acte (vue ACTE_CIVIL_LIB), acte principal, actes rattaches, total a payer.</summary>
    [WebServlet(name = "ApiActeFiche", urlPatterns = new[] { "/api/acte/fiche" })]
    public class ActeFicheServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u)
        {
            string id = obligatoire(req, "id");
            Connection c = new UtilDB().GetConn();
            try
            {
                ActeCivilLib modele = new ActeCivilLib();
                BeanChamp[] cols = ApjJson.colonnes(modele, c);
                object[] res = u.getData(modele, null, null, c, " and id = '" + sql(id) + "'");
                if (res.Length == 0) throw new Exception("Acte introuvable");
                ActeCivilLib a = (ActeCivilLib) res[0];
                JSONObject r = ApjJson.description(modele, cols, false);
                r.put("objet", ApjJson.objet(a, cols));
                if (!vide(a.getId_acte_principal()))
                {
                    ActeCivil principal = ActeCivil.charger(a.getId_acte_principal(), c);
                    r.put("principal", new JSONObject().put("id", principal.getId()).put("numero", principal.getNumeroRegistre()));
                }
                JSONArray rattaches = new JSONArray();
                foreach (ActeCivil x in a.actesRattaches(c))
                {
                    rattaches.put(new JSONObject().put("id", x.getId()).put("nom_type", x.getTypeActe(c).getNom()).put("montant", x.getMontant()));
                }
                r.put("rattaches", rattaches);
                r.put("total", a.montantTotal(c));
                return r;
            }
            finally { c.close(); }
        }
    }

    /// <summary>
    /// GET /api/acte/informations?id=... : informations specifiques (ActeDetail.getLignes) et autres personnes de l'acte
    /// (roles prevus par RoleParticipant.rolesPour, personnes proposees), comme acte/inc/acte-informations.jsp.
    /// </summary>
    [WebServlet(name = "ApiActeInformations", urlPatterns = new[] { "/api/acte/informations" })]
    public class ActeInformationsServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u)
        {
            string id = obligatoire(req, "id");
            Connection c = new UtilDB().GetConn();
            try
            {
                ActeCivil a = ActeCivil.charger(id, c);
                ActeDetail d = a.chargerDetail(c);
                string codeType = a.getTypeActe(c).getCode();
                bool cree = a.getEtat() == 1;
                JSONObject r = new JSONObject();
                r.put("id", a.getId());
                r.put("cree", cree);
                r.put("lignes", ApjJson.texte(d == null ? new string[0][] : d.getLignes(c)));
                JSONArray participants = new JSONArray();
                foreach (object o in ActeJson.chercher(new ActePersonneLib(), " and id_acte = '" + sql(a.getId()) + "' order by nom_role, nom", c))
                {
                    ActePersonneLib p = (ActePersonneLib) o;
                    participants.put(new JSONObject().put("id", p.getId()).put("id_personne", p.getId_personne())
                            .put("nom", (p.getNom() + " " + Utilitaire.champNull(p.getPrenom())).Trim()).put("role", RoleParticipant.libelle(p.getNom_role())));
                }
                r.put("participants", participants);
                string[] possibles = RoleParticipant.rolesPour(codeType);
                JSONArray roles = new JSONArray();
                foreach (object o in ActeJson.chercher(new RoleParticipant(), " order by nom", c))
                {
                    RoleParticipant rp = (RoleParticipant) o;
                    if (Array.IndexOf(possibles, rp.getNom()) < 0) continue;
                    roles.put(new JSONObject().put("id", rp.getId()).put("nom", rp.getNom())
                            .put("libelle", RoleParticipant.libelle(rp.getNom())).put("explication", RoleParticipant.explication(rp.getNom())));
                }
                r.put("roles", roles);
                // explications des roles prevus, dans l'ordre de RoleParticipant.rolesPour
                JSONArray explications = new JSONArray();
                foreach (string nom in possibles)
                    explications.put(new JSONObject().put("libelle", RoleParticipant.libelle(nom)).put("explication", RoleParticipant.explication(nom)));
                r.put("explications", explications);
                // accompagnant : seulement les habitants du logement du titulaire
                bool accompagnantSeul = possibles.Length == 1 && "ACCOMPAGNANT".Equals(possibles[0]);
                r.put("accompagnantSeul", accompagnantSeul);
                if (cree && possibles.Length > 0)
                {
                    string filtre = " and date_deces is null and id <> '" + sql(a.getId_titulaire()) + "'"
                            + (accompagnantSeul ? " and id_logement = (select id_logement from personne where id = '" + sql(a.getId_titulaire()) + "')" : "");
                    r.put("personnes", ActeJson.personnes(filtre, c));
                }
                else
                {
                    r.put("personnes", new JSONArray());
                }
                return r;
            }
            finally { c.close(); }
        }
    }

    /// <summary>GET /api/acte/suivi?id=... : mentions marginales, actes lies, mouvements produits (acte/inc/acte-suivi.jsp).</summary>
    [WebServlet(name = "ApiActeSuivi", urlPatterns = new[] { "/api/acte/suivi" })]
    public class ActeSuiviServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u)
        {
            string id = obligatoire(req, "id");
            Connection c = new UtilDB().GetConn();
            try
            {
                ActeCivilLib a = ActeJson.acteLib(id, c);
                string ids = sql(a.getId());
                JSONObject r = new JSONObject();
                r.put("etat", a.getEtat());
                r.put("id_acte_lie", a.getId_acte_lie() ?? "");
                r.put("mentions", ActeJson.lignes(new MentionMarginale(), " and id_acte = '" + ids + "' order by date_mention, id", c));
                r.put("lies", ActeJson.lignes(new ActeCivilLib(), " and (id_acte_lie = '" + ids + "' or id = '" + sql(a.getId_acte_lie() ?? "") + "') order by date_acte", c));
                r.put("mouvements", ActeJson.lignes(new MouvementLib(), " and id_acte = '" + ids + "' order by nom_personne", c));
                return r;
            }
            finally { c.close(); }
        }
    }

    /// <summary>
    /// GET /api/acte/document?id=... : contenu du document officiel imprimable (acte/inc/acte-document.jsp) :
    /// commune (en-tete), type (titres), redaction (ActeCivil.redaction -> ActeDetail.redaction) ou informations,
    /// participants, mentions, dates courtes et montant en lettres (ActeDetail.dateCourte, enLettres).
    /// </summary>
    [WebServlet(name = "ApiActeDocument", urlPatterns = new[] { "/api/acte/document" })]
    public class ActeDocumentServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u)
        {
            string id = obligatoire(req, "id");
            Connection c = new UtilDB().GetConn();
            try
            {
                ActeCivilLib a = ActeJson.acteLib(id, c);
                TypeActe type = a.getTypeActe(c);
                object[] communes = ActeJson.chercher(new Commune(), " and id = '" + sql(a.getId_commune()) + "'", c);
                if (communes.Length == 0) throw new Exception("Commune de l acte introuvable");
                ActeDetail d = a.chargerDetail(c);
                string[] corps = a.redaction(c);
                string ids = sql(a.getId());
                JSONObject r = new JSONObject();
                r.put("acte", ApjJson.objet(a, ApjJson.colonnes(a, c)));
                r.put("type", new JSONObject().put("nom", type.getNom()).put("titre_document", type.getTitre_document() ?? "")
                        .put("titre_malagasy", type.getTitre_malagasy() ?? "").put("est_registre", type.getEst_registre()));
                Commune com = (Commune) communes[0];
                r.put("commune", ApjJson.objet(com, ApjJson.colonnes(com, c)));
                r.put("corps", corps == null ? JSONObject.NULL : (object) ApjJson.texte(corps));
                r.put("extrait", d == null && corps != null);
                r.put("lignes", ApjJson.texte(corps == null && d != null ? d.getLignes(c) : new string[0][]));
                r.put("participants", ActeJson.lignes(new ActePersonneLib(), " and id_acte = '" + ids + "' order by nom_role, nom", c));
                r.put("mentions", ActeJson.lignes(new MentionMarginale(), " and id_acte = '" + ids + "' order by date_mention, id", c));
                r.put("delivrance", ActeDetail.dateCourte(Utilitaire.dateDuJourSql()));
                r.put("dateActe", ActeDetail.dateCourte(a.getDate_acte()));
                r.put("montantLettres", ActeDetail.enLettres((int) a.getMontant()));
                return r;
            }
            finally { c.close(); }
        }
    }

    /// <summary>
    /// GET /api/budget : entrees d'argent de la commune (acte/budget.jsp) : actes payes (vue RECETTE_ACTE, RecetteActe.rechercher)
    /// et actes non payes (a encaisser) avec les memes filtres (RecetteActe.filtre), listes des filtres.
    /// Les regroupements (mois, type, fokontany) sont faits par le moteur d'affichage.
    /// </summary>
    [WebServlet(name = "ApiBudget", urlPatterns = new[] { "/api/budget" })]
    public class BudgetServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u)
        {
            string dateDebut = param(req, "date_debut") ?? "";
            string dateFin = param(req, "date_fin") ?? "";
            string idCommune = param(req, "id_commune") ?? "";
            string idFokontany = param(req, "id_fokontany") ?? "";
            string idType = param(req, "id_type_acte") ?? "";
            Connection c = new UtilDB().GetConn();
            try
            {
                RecetteActe[] recettes = RecetteActe.rechercher(dateDebut, dateFin, idCommune, idFokontany, idType, c);
                object[] enAttente = ActeJson.chercher(new ActeCivil(), " and etat = 1" + RecetteActe.filtre(dateDebut, dateFin, idCommune, idFokontany, idType), c);
                double attente = 0;
                foreach (object o in enAttente) attente += ((ActeCivil) o).getMontant();
                JSONObject r = new JSONObject();
                r.put("recettes", ApjJson.lignes(recettes, ApjJson.colonnes(new RecetteActe(), c)));
                r.put("attente", new JSONObject().put("montant", attente).put("nb", enAttente.Length));
                r.put("communes", ApjJson.options(ActeJson.chercher(new Commune(), " order by nom", c), "id", "nom"));
                JSONArray fkt = new JSONArray();
                foreach (object o in ActeJson.chercher(new FokotanyLib(), " order by nom_commune, nom", c))
                {
                    FokotanyLib f = (FokotanyLib) o;
                    fkt.put(new JSONObject().put("valeur", f.getId()).put("libelle", f.getNom() + " (" + f.getNom_commune() + ")").put("nom", f.getNom()));
                }
                r.put("fokontany", fkt);
                r.put("types", ApjJson.options(ActeJson.chercher(new TypeActe(), " order by rang, nom", c), "id", "nom"));
                return r;
            }
            finally { c.close(); }
        }
    }
}

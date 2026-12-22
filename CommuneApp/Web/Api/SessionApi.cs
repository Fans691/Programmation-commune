using System;
using System.Collections.Generic;
using JavaCompat;
using bean;
using menu;
using user;
using utilitaire;
using CGenUtil = bean.CGenUtil;
using Configuration = mg.cnaps.configuration.Configuration;
using MapUtilisateur = historique.MapUtilisateur;
using TypeObjet = bean.TypeObjet;

namespace CommuneApp.Web.Api
{
    /// <summary>Utilisateur connecte : identite et logos de la societe (en-tete et menu du gabarit).</summary>
    internal static class Utilisateur
    {
        public static JSONObject json(UserEJB u)
        {
            MapUtilisateur m = u.getUser();
            JSONObject j = new JSONObject();
            j.put("id", m.getTuppleID() ?? "");
            j.put("login", m.getLoginuser() ?? "");
            j.put("nom", m.getNomuser() ?? "");
            j.put("logo", u.getMaSociete().getLogoHeader() ?? "");
            j.put("favicon", u.getMaSociete().getFavicon() ?? "");
            return j;
        }
    }

    /// <summary>
    /// POST /api/connexion (identifiant, passe) : meme ouverture de session que pages/testLogin.jsp
    /// (UserEJBBeanProjet.testLogin, puis les attributs de session u, config, lien, dir, dirlib, menu, langue).
    /// </summary>
    [WebServlet(name = "ApiConnexion", urlPatterns = new[] { "/api/connexion" })]
    public class ConnexionServlet : ApiServlet
    {
        protected override bool connexionRequise() { return false; }

        protected override object ecrire(HttpServletRequest req, UserEJB inutile)
        {
            HttpSession session = req.getSession();
            UserEJB u = new UserEJBBeanProjet();
            u.testLogin(req.getParameter("identifiant"), req.getParameter("passe"), null, null);
            u.setLangue("fr");
            Configuration[] configo = u.findConfiguration();
            session.setMaxInactiveInterval(216000);
            session.setAttribute("u", u);
            session.setAttribute("config", configo);
            session.setAttribute("entmenu", "_all-skins");
            session.setAttribute("langue", "fr");
            TypeObjet crd = new TypeObjet();
            crd.setNomTable("LOG_DIRECTION");
            crd.setId(u.getUser().getAdruser());
            TypeObjet[] ret = (TypeObjet[]) CGenUtil.rechercher(crd, null, null, "");
            if (ret.Length > 0)
            {
                session.setAttribute("dirlib", ret[0].getVal());
                u.setIdDirection(ret[0].getVal());
            }
            else
            {
                session.setAttribute("dirlib", "%");
            }
            session.setAttribute("dir", "%");
            session.setAttribute("lien", "module.jsp");
            session.setAttribute("menu", "admin.jsp");
            session.removeAttribute("MENU");
            return Utilisateur.json(u);
        }
    }

    /// <summary>GET /api/session : utilisateur connecte (401 sinon).</summary>
    [WebServlet(name = "ApiSession", urlPatterns = new[] { "/api/session" })]
    public class SessionServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u) { return Utilisateur.json(u); }
    }

    /// <summary>POST /api/deconnexion : meme fermeture que pages/deconnexion.jsp.</summary>
    [WebServlet(name = "ApiDeconnexion", urlPatterns = new[] { "/api/deconnexion" })]
    public class DeconnexionServlet : ApiServlet
    {
        protected override bool connexionRequise() { return false; }

        protected override object ecrire(HttpServletRequest req, UserEJB u)
        {
            HttpSession session = req.getSession();
            if (u != null)
            {
                u.ejbRemove();
                session.removeAttribute("u");
                session.removeAttribute("lien");
                session.removeAttribute("dir");
                session.removeAttribute("dirlib");
                session.removeAttribute("menu");
                session.invalidate();
            }
            return new JSONObject().put("ok", true);
        }
    }

    /// <summary>
    /// GET /api/menu : menu dynamique de l'utilisateur (MENUDYNAMIQUE + USERMENU), construit par le framework
    /// (MenuDynamique.getElementMenu) et rendu en JSON par MenuDynamique.renderMenuJson, comme elements/menu/module.jsp.
    /// Le moteur d'affichage garde les entrees dont il connait la page (base partagee avec Cinema).
    /// </summary>
    [WebServlet(name = "ApiMenu", urlPatterns = new[] { "/api/menu" })]
    public class MenuServlet : ApiServlet
    {
        protected override object lire(HttpServletRequest req, UserEJB u)
        {
            HttpSession session = req.getSession();
            string lang = session.getAttribute("lang") != null ? JString.valueOf(session.getAttribute("lang")) : "fr";
            ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(lang));
            List<List<MenuDynamique>> arbre = MenuDynamique.getElementMenu(req, u.getUser(), u.getCnapsUser());
            return new JSONArray(MenuDynamique.renderMenuJson(arbre, RB));
        }
    }
}

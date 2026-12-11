using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using user;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using UserEJB = user.UserEJB;
using BeanChamp = bean.Champ;

namespace web.servlet
{
    [WebServlet(name = "autocomplete", urlPatterns = new[] {"/autocomplete"})]
    public class AutoComplete : HttpServlet
    {
  protected internal virtual void processRequest(HttpServletRequest request, HttpServletResponse response) {
    response.setContentType("text/html;charset=UTF-8");
    { using PrintWriter @out = response.getWriter();
      @out.println("<!DOCTYPE html>");
      @out.println("<html>");
      @out.println("<head>");
      @out.println("<title>Servlet Autocomplete</title>");
      @out.println("</head>");
      @out.println("<body>");
      @out.println("<h1>Servlet Autocomplete at " + request.getContextPath() + "</h1>");
      @out.println("</body>");
      @out.println("</html>");
    }
  }
  protected override void doGet(HttpServletRequest request, HttpServletResponse response) {
    PrintWriter @out = null;
    response.setContentType("application/json");
    try {
      @out = response.getWriter();
      string libelle = request.getParameter("libelle");
      string nomTable = request.getParameter("nomTable");
      string classe = request.getParameter("classe");
      string colFiltre = request.getParameter("colFiltre");
      string valeur = request.getParameter("valeur");
      string affiche = request.getParameter("affiche");
      string isPrecisParam = request.getParameter("isPrecis");
      string isPropreParam = request.getParameter("isPropre");
      bool useMotcle = JBoolean.valueOf(request.getParameter("useMotcle"));
      bool isPrecis = false;
      if (isPrecisParam != null) {
        isPrecis = JBoolean.parseBoolean(isPrecisParam);
      }
      bool isPropre = false;
      if (isPropreParam != null) {
        isPropre = JBoolean.parseBoolean(isPropreParam);
      }
      string valeurRetour = request.getParameter("champRetour");
      UserEJB u = (UserEJB)request.getSession().getAttribute("u");
      if (isPropre) { @out.println(getContenuPropre(u, libelle, nomTable, classe, colFiltre, valeur, affiche, useMotcle, valeurRetour, request.getParameter("ac_Where"))); }
      else if (isPrecis) { @out.println(getContenuPrecis(u, libelle, nomTable, classe, colFiltre, valeur, affiche, useMotcle, valeurRetour, request.getParameter("ac_Where"))); }
      else { @out.println(getContenu(u, libelle, nomTable, classe, colFiltre, valeur, affiche, useMotcle, valeurRetour, request.getParameter("ac_Where"))); }
    } catch (Exception e) {
      e.printStackTrace();
    }
    finally {
      if (@out != null) @out.close();
    }
  }
  public static string getContenu(UserEJB u, string valeurFiltre, string nomTable, string nomClasse, string nomColoneFiltre, string nomColvaleur, string nomColAffiche, bool useMotcle, string colRetour, string aWhere) {
    ClassMAPTable filtre = (ClassMAPTable) (ClassMAPTable)JClass.forName(nomClasse).newInstance();
    filtre.setNomTable(nomTable);
    string rekety = "";
    string apresWhere = "";
    if (aWhere != null && aWhere.compareTo("") != 0 && aWhere.compareToIgnoreCase("null") != 0) apresWhere = " " + aWhere;
    if (useMotcle) {
      rekety = "SELECT * FROM " + nomTable + " WHERE (" + CGenUtil.makeWhereMotsCles(filtre, valeurFiltre) + ")" + apresWhere;
    } else {
      rekety = "SELECT * FROM " + nomTable + " WHERE UPPER(" + nomColoneFiltre + ") LIKE '%" + valeurFiltre.toUpperCase() + "%'" + apresWhere;
    }
    Console.WriteLine("REQ AUTOCOMPLETE " + rekety);
    ClassMAPTable[] listee = (ClassMAPTable[])u.getData(filtre, rekety, null);
    string valeur = "[";
    for (int i = 0; i < listee.Length; i++) {
      ClassMAPTable to = listee[i];
      string[] mts = to.getMotCles();
      string valeurId = (string)CGenUtil.getValeurFieldByMethod(to, nomColvaleur);
      string valeurAffiche = "";
      string valeurRetour = "";
      if (useMotcle) {
        valeurAffiche = CGenUtil.getValeurFieldByMotCle(to).replace("\n", " ").replace("'", "").replace("\"", "");
        if (colRetour != null && !colRetour.isEmpty())
        {
          valeurRetour = CGenUtil.getValeurFieldByMotCle(to, colRetour.split(";"), ";");
          valeurRetour.replace("\n", " ").replace("'", "").replace("\"", "");
        }
      }
      else {
        object val = CGenUtil.getValeurFieldByMethod(to, nomColAffiche);
        valeurAffiche = val.toString().replace("\n", " ").replace("'", "").replace("\"", "");
      }
      valeur = valeur + "{\"id\":\"" + valeurId + "\",\"valeur\":\"" + valeurAffiche + "\",\"retour\":\"" + valeurRetour + "\"}";
      if (i < listee.Length - 1) valeur = valeur + ",";
    }
    valeur = valeur + "]";
    return "{\"valeure\":" + valeur + "}";
  }
  public static string getContenuPrecis(UserEJB u, string valeurFiltre, string nomTable, string nomClasse, string nomColoneFiltre, string nomColvaleur, string nomColAffiche, bool useMotcle, string colRetour, string aWhere) {
    ClassMAPTable filtre = (ClassMAPTable) (ClassMAPTable)JClass.forName(nomClasse).newInstance();
    filtre.setNomTable(nomTable);
    string rekety = "";
    string apresWhere = "";
    if (aWhere != null && aWhere.compareTo("") != 0 && aWhere.compareToIgnoreCase("null") != 0) apresWhere = " " + aWhere;
    if (useMotcle) {
      rekety = "SELECT * FROM " + nomTable + " WHERE (" + CGenUtil.makeWhereMotsClesPrecis(filtre, valeurFiltre) + ")" + apresWhere;
    } else {
      rekety = "SELECT * FROM " + nomTable + " WHERE UPPER(" + nomColoneFiltre + ") LIKE '" + valeurFiltre.toUpperCase() + "'" + apresWhere;
    }
    Console.WriteLine("REQ AUTOCOMPLETE " + rekety);
    ClassMAPTable[] listee = (ClassMAPTable[])u.getData(filtre, rekety, null);
    string valeur = "[";
    for (int i = 0; i < listee.Length; i++) {
      ClassMAPTable to = listee[i];
      string[] mts = to.getMotCles();
      string valeurId = (string)CGenUtil.getValeurFieldByMethod(to, nomColvaleur);
      string valeurAffiche = "";
      string valeurRetour = "";
      if (useMotcle) {
        valeurAffiche = CGenUtil.getValeurFieldByMotCle(to);
        if (colRetour != null && !colRetour.isEmpty())
        {
          valeurRetour = CGenUtil.getValeurFieldByMotCle(to, colRetour.split(";"), ";");
        }
      } else {
        object val = CGenUtil.getValeurFieldByMethod(to, nomColAffiche);
        valeurAffiche = val.toString().replace("\n", " ");
      }
      valeur = valeur + "{\"id\":\"" + valeurId + "\",\"valeur\":\"" + valeurAffiche + "\",\"retour\":\"" + valeurRetour + "\"}";
      if (i < listee.Length - 1) valeur = valeur + ",";
    }
    valeur = valeur + "]";
    return "{\"valeure\":" + valeur + "}";
  }
  public static string getContenuPropre(UserEJB u, string valeurFiltre, string nomTable, string nomClasse, string nomColoneFiltre, string nomColvaleur, string nomColAffiche, bool useMotcle, string colRetour, string aWhere) {
    ClassMAPTable filtre = (ClassMAPTable) (ClassMAPTable)JClass.forName(nomClasse).newInstance();
    filtre.setNomTable(nomTable);
    string rekety = "";
    string apresWhere = "";
    if (aWhere != null && aWhere.compareTo("") != 0 && aWhere.compareToIgnoreCase("null") != 0) apresWhere = " " + aWhere;
    if (useMotcle) {
      rekety = "SELECT * FROM " + nomTable + " WHERE (" + CGenUtil.makeWhereMotsClesPropre(filtre, valeurFiltre) + ")" + apresWhere;
    } else {
      rekety = "SELECT * FROM " + nomTable + " WHERE UPPER(" + nomColoneFiltre + ") LIKE '" + valeurFiltre.toUpperCase() + "%'" + apresWhere;
    }
    Console.WriteLine("REQ AUTOCOMPLETE " + rekety);
    ClassMAPTable[] listee = (ClassMAPTable[])u.getData(filtre, rekety, null);
    string valeur = "[";
    for (int i = 0; i < listee.Length; i++) {
      ClassMAPTable to = listee[i];
      string[] mts = to.getMotCles();
      string valeurId = (string)CGenUtil.getValeurFieldByMethod(to, nomColvaleur);
      string valeurAffiche = "";
      string valeurRetour = "";
      if (useMotcle) {
        valeurAffiche = CGenUtil.getValeurFieldByMotCle(to);
        if (colRetour != null && !colRetour.isEmpty())
        {
          valeurRetour = CGenUtil.getValeurFieldByMotCle(to, colRetour.split(";"), ";");
        }
      } else {
        object val = CGenUtil.getValeurFieldByMethod(to, nomColAffiche);
        valeurAffiche = val.toString().replace("\n", " ");
      }
      valeur = valeur + "{\"id\":\"" + valeurId + "\",\"valeur\":\"" + valeurAffiche + "\",\"retour\":\"" + valeurRetour + "\"}";
      if (i < listee.Length - 1) valeur = valeur + ",";
    }
    valeur = valeur + "]";
    return "{\"valeure\":" + valeur + "}";
  }
  protected override void doPost(HttpServletRequest request, HttpServletResponse response) {
    processRequest(request, response);
  }
  public override string getServletInfo() {
    return "Short description";
  }
    }
}

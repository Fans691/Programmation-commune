using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using user;
using utilitaire;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using UserEJB = user.UserEJB;
using UtilDB = utilitaire.UtilDB;
using BeanChamp = bean.Champ;

namespace web.servlet
{
    [WebServlet(name = "CalendrierServlet", urlPatterns = new[] {"/calendrier"})]
    public class CalendrierServlet : HttpServlet
    {
  protected override void doPost(HttpServletRequest request, HttpServletResponse response) {
    request.setCharacterEncoding("UTF-8");
    response.setContentType("application/json;charset=UTF-8");
    PrintWriter @out = response.getWriter();
    try {
      UserEJB u = (UserEJB)request.getSession().getAttribute("u");
      if (u == null) {
        response.setStatus(401);
        @out.write("{\"error\": \"Session expir\u00E9e.\"}");
        return;
      }
      string id = request.getParameter("id");
      string nomTable = request.getParameter("nomTable");
      string nomClasse = request.getParameter("nomClasse");
      string daty = request.getParameter("daty");
      string heure = request.getParameter("heure");
      string colDate = request.getParameter("colDate");
      string colHeure = request.getParameter("colHeure");
      string colHeureFin = request.getParameter("colHeureFin");
      string heureFin = request.getParameter("heureFin");
      ClassMAPTable classe = (ClassMAPTable) (ClassMAPTable)JClass.forName(nomClasse).newInstance();
      classe.setNomTable(nomTable);
      classe.setTuppleId(id);
      updateObject(u.getUser().getTuppleID(), classe, colDate, colHeure, colHeureFin, heure, daty, heureFin);
      @out.write("{\"success\": true}");
    } catch (Exception e) {
      e.printStackTrace();
      response.setStatus(500);
      string msg = (e.getMessage() != null) ? e.getMessage() : e.toString();
      @out.write("{\"success\": false, \"message\": " + escapeJson(msg) + "}");
    } finally {
      @out.close();
    }
  }
  public virtual void updateObject(string u, ClassMAPTable classe, string colDate, string colHeure, string colHeureFin, string heure, string daty, string heureFin) {
    Connection c = null;
    try {
      c = (new UtilDB()).GetConn();
      classe = classe.getById(classe.getTuppleID(), classe.getNomTable(), c);
      if (classe != null) {
        bool withHeure = false;
        if (colHeure != null && !colHeure.isEmpty() && !colHeure.equalsIgnoreCase("null")) {
          FieldInfo fieldHeure = classe.getFieldByName(colHeure);
          CGenUtil.setValChamp(classe, fieldHeure, heure);
          withHeure = true;
        }
        if (colDate != null && !colDate.isEmpty() && !colDate.equalsIgnoreCase("null")) {
          if (!withHeure && !"00:00".equalsIgnoreCase(heure)) {
            throw new Exception("Cet \u00E9v\u00E9nement n'a pas d'heure d\u00E9finie.");
          }
          FieldInfo fieldDate = classe.getFieldByName(colDate);
          CGenUtil.setValChamp(classe, fieldDate, convertDate(daty));
        }
        if (colHeureFin != null && !colHeureFin.isEmpty() && !colHeureFin.equalsIgnoreCase("null") && heureFin != null &&
          !heureFin.isEmpty()) {
          FieldInfo fieldHeureFin = classe.getFieldByName(colHeureFin);
          CGenUtil.setValChamp(classe, fieldHeureFin, heureFin);
        }
        classe.updateToTableWithHisto(u, c);
      } else {
        throw new Exception("Objet introuvable !");
      }
    } catch (Exception e) {
      if (c != null) c.rollback();
      throw;
    } finally {
      if (c != null) c.close();
    }
  }
  private Date convertDate(string date) {
    if (date == null || date.isEmpty()) return null;
    try {
      if (date.matches("\\d{2}/\\d{2}/\\d{4}")) {
        SimpleDateFormat sdf = new SimpleDateFormat("dd/MM/yyyy");
        return new Date(sdf.parse(date).getTime());
      }  if (date.matches("\\d{4}-\\d{2}-\\d{2}")) {
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd");
        return new Date(sdf.parse(date).getTime());
      }
      Console.WriteLine("CALENDRIER WARNING : format de date inconnu : " + date);
      return null;
    }
    catch (Exception e) {
      Console.WriteLine("CALENDRIER ERROR : impossible de convertir la date : " + date);
      return null;
    }
  }
  private string escapeJson(string s) {
    if (s == null) return "\"null\"";
    return "\"" + s.replace("\\", "\\\\").replace("\"", "\\\"") + "\"";
  }
    }
}

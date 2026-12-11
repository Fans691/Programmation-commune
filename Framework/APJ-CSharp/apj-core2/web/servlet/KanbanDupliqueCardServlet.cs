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
using ClassMAPTable = bean.ClassMAPTable;
using UserEJB = user.UserEJB;
using UtilDB = utilitaire.UtilDB;
using BeanChamp = bean.Champ;

namespace web.servlet
{
    [WebServlet(name = "KanbanDupliqueCardServlet", urlPatterns = new[] {"/kanban/duplique"})]
    public class KanbanDupliqueCardServlet : HttpServlet
    {
  protected override void doPost(HttpServletRequest req, HttpServletResponse resp) {
    resp.setContentType("application/json;charset=UTF-8");
    req.setCharacterEncoding("UTF-8");
    resp.setCharacterEncoding("UTF-8");
    UserEJB u = (UserEJB)req.getSession().getAttribute("u");
    StringBuilder jsonBody = new StringBuilder();
    { using BufferedReader reader = req.getReader();
      string line;
      while ((line = reader.readLine()) != null) {
        jsonBody.append(line);
      }
    }
    try { using Connection c = (new UtilDB()).GetConn();
      JSONObject json = new JSONObject(jsonBody.toString());
      string cardId = json.getString("cardId");
      string table = json.getString("table");
      string classe = json.getString("classe");
      Console.WriteLine("KANBAN DUPLIQUE:");
      Console.WriteLine("cardId = " + cardId);
      Console.WriteLine("table = " + table);
      Console.WriteLine("classe = " + classe);
      ClassMAPTable cm = (ClassMAPTable) (ClassMAPTable)JClass.forName(classe).newInstance();
      cm.setNomTable(table);
      cm.setTuppleId(cardId);
      cm = cm.getById(cardId, table, c);
      cm.dupliquerSansBase();
      cm.setTuppleId(null);
      cm = cm.createObject(JString.valueOf(u.getUser().getRefuser()), c);
      Console.WriteLine("NEW IDD = " + cm.getTuppleID());
      JSONObject response = new JSONObject();
      response.put("success", true);
      response.put("message", cm.getTuppleID());
      resp.getWriter().write(response.toString());
    } catch (Exception e) {
      e.printStackTrace();
      JSONObject response = new JSONObject();
      try {
        response.put("success", false);
        response.put("message", e.getMessage());
      } catch (JSONException ex) {
        throw new RuntimeException(ex);
      }
      resp.getWriter().write(response.toString());
    }
  }
    }
}

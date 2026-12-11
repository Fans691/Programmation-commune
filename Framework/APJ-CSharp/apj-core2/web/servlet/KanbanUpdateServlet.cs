using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using utilitaire;
using ClassMAPTable = bean.ClassMAPTable;
using UtilDB = utilitaire.UtilDB;
using BeanChamp = bean.Champ;

namespace web.servlet
{
    [WebServlet(name = "KanbanUpdateServlet", urlPatterns = new[] {"/kanban/update"})]
    public class KanbanUpdateServlet : HttpServlet
    {
  protected override void doPost(HttpServletRequest req, HttpServletResponse resp) {
    resp.setContentType("application/json;charset=UTF-8");
    req.setCharacterEncoding("UTF-8");
    resp.setCharacterEncoding("UTF-8");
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
      string oldGroupId = json.optString("oldGroupId", null);
      string newGroupId = json.optString("newGroupId", null);
      string newGroupLabel = json.optString("newGroupLabel");
      string table = json.getString("table");
      string classe = json.getString("classe");
      string colonne = json.getString("colonne");
      Console.WriteLine("KANBAN MOVE:");
      Console.WriteLine("cardId = " + cardId);
      Console.WriteLine("oldGroupId = " + oldGroupId);
      Console.WriteLine("newGroupId = " + newGroupId);
      Console.WriteLine("table = " + table);
      Console.WriteLine("classe = " + classe);
      Console.WriteLine("colonne = " + colonne);
      ClassMAPTable cm = (ClassMAPTable) (ClassMAPTable)JClass.forName(classe).newInstance();
      cm.setNomTable(table);
      cm.setTuppleId(cardId);
      cm.changerDyn(cm, colonne, newGroupId, oldGroupId);
      JSONObject response = new JSONObject();
      response.put("success", true);
      response.put("message", cardId + " est maintenant " + newGroupLabel);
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

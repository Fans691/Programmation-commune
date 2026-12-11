using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using notification;
using user;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using Notification = notification.Notification;
using UserEJB = user.UserEJB;
using BeanChamp = bean.Champ;

namespace web.servlet
{
    [WebServlet(name = "Notification", urlPatterns = new[] {"/Notification"})]
    public class NotificationServlet : HttpServlet
    {
  protected internal virtual void processRequest(HttpServletRequest request, HttpServletResponse response) {
    response.setContentType("text/html;charset=UTF-8");
    { using PrintWriter @out = response.getWriter();
      @out.println("<!DOCTYPE html>");
      @out.println("<html>");
      @out.println("<head>");
      @out.println("<title>Servlet Notification</title>");
      @out.println("</head>");
      @out.println("<body>");
      @out.println("<h1>Servlet Notification at " + request.getContextPath() + "</h1>");
      @out.println("</body>");
      @out.println("</html>");
    }
  }
  protected override void doGet(HttpServletRequest request, HttpServletResponse response) {
    if (request.getParameter("notifSys") != null) {
      try {
        Notification.notifSys(request.getParameter("notifSys"));
      } catch (AWTException ex) {
        ex.printStackTrace();
      }
      return;
    }
    UserEJB u = (UserEJB)request.getSession().getAttribute("u");
    if (u == null) {
      return;
    }
    PrintWriter @out = response.getWriter();
    response.setContentType("text/html");
    response.setHeader("Cache-control", "no-cache, no-store");
    response.setHeader("Pragma", "no-cache");
    response.setHeader("Expires", "-1");
    response.setHeader("Access-Control-Allow-Origin", "*");
    response.setHeader("Access-Control-Allow-Methods", "GET");
    response.setHeader("Access-Control-Allow-Headers", "Content-Type");
    response.setHeader("Access-Control-Max-Age", "86400");
    Gson gson = (new GsonBuilder()).create();
    Notification[] top5 = null;
    try {
      Notification notif = new Notification();
      notif.setNomTable("notificationlibnonlu");
      string where = " and receiver = '%s' order by etat asc, daty desc, heure desc";
      where = JString.format(where, new object[] { Integer.valueOf(u.getUser().getRefuser()) });
      Notification[] mesnotifs = (Notification[])CGenUtil.rechercher((ClassMAPTable)notif, null, null, where);
      int n = Math.Min(mesnotifs.Length, 5);
      top5 = new Notification[n];
      for (int i = 0; i < n; i++) {
        top5[i] = mesnotifs[i];
      }
    } catch (Exception ex) {
      ex.printStackTrace();
      try {
        throw ex;
      } catch (Exception ex1) {
        Logger.getLogger(typeof(NotificationServlet).getName()).log(Level.SEVERE, (string)null, ex1);
      }
    }
    string countryObj = gson.toJson(top5);
    @out.println(countryObj);
    @out.close();
  }
  protected override void doPost(HttpServletRequest request, HttpServletResponse response) {
    processRequest(request, response);
  }
  public override string getServletInfo() {
    return "Short description";
  }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using user;
using UserEJB = user.UserEJB;
using BeanChamp = bean.Champ;

namespace web.servlet
{
    [WebServlet(name = "DeletePj", urlPatterns = new[] {"/DeletePj"})]
    public class DeletePj : HttpServlet
    {
  protected internal virtual void processRequest(HttpServletRequest request, HttpServletResponse response) {
    string idtodelete = request.getParameter("idpj");
    string nomtable = request.getParameter("nomtable");
    string procedure = request.getParameter("procedure");
    string but = request.getParameter("but");
    string bute = request.getParameter("bute");
    string id = request.getParameter("id");
    string enfant = request.getParameter("enfant");
    string dossier = request.getParameter("dossier");
    UserEJB u = null;
    try {
      u = (UserEJB)request.getSession().getAttribute("u");
      u.deleteUploadedPj(nomtable, idtodelete);
      string lien = request.getSession().getAttribute("lien").toString();
      response.sendRedirect(request.getContextPath() + "/pages/" + lien + "?but=" + but + "&bute=" + bute + "&id=" + id + "&nomtable=" + nomtable + "&procedure=" + procedure + "&enfant=" + enfant + "&dossier=" + dossier);
    } catch (Exception ex) {
      ex.printStackTrace();
    }
  }
  protected override void doGet(HttpServletRequest request, HttpServletResponse response) {
    processRequest(request, response);
  }
  protected override void doPost(HttpServletRequest request, HttpServletResponse response) {
    processRequest(request, response);
  }
  public override string getServletInfo() {
    return "Short description";
  }
    }
}

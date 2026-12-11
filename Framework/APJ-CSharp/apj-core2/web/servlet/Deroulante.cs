using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using affichage;
using Page = affichage.Page;
using BeanChamp = bean.Champ;

namespace web.servlet
{
    [WebServlet(name = "Deroulante", urlPatterns = new[] {"/Deroulante"})]
    public class Deroulante : HttpServlet
    {
  protected internal virtual void processRequest(HttpServletRequest request, HttpServletResponse response) {
    response.setContentType("text/html;charset=UTF-8");
  }
  protected override void doGet(HttpServletRequest request, HttpServletResponse response) {
    PrintWriter @out = null;
    try {
      processRequest(request, response);
      @out = response.getWriter();
      string nomClasse = request.getParameter("nomClasse");
      if (nomClasse == null || nomClasse.compareToIgnoreCase("") == 0) nomClasse = "bean.TypeObjet";
      string nomTable = request.getParameter("nomTable");
      if (nomTable == null || nomTable.compareToIgnoreCase("") == 0) nomTable = "place";
      string nomColoneFiltre = request.getParameter("nomColoneFiltre");
      if (nomColoneFiltre == null || nomColoneFiltre.compareToIgnoreCase("") == 0) nomColoneFiltre = "desce";
      string valeurFiltre = request.getParameter("valeurFiltre");
      if (valeurFiltre == null || valeurFiltre.compareToIgnoreCase("") == 0) valeurFiltre = request.getParameter("desce");
      string nomColvaleur = request.getParameter("nomColvaleur");
      if (nomColvaleur == null || nomColvaleur.compareToIgnoreCase("") == 0) nomColvaleur = "id";
      string nomColAffiche = request.getParameter("nomColAffiche");
      if (nomColAffiche == null || nomColAffiche.compareToIgnoreCase("") == 0) nomColAffiche = "val";
      string action = request.getParameter("action");
      if (action != null && action.equalsIgnoreCase("wittiret")) {
        @out.println(Page.getContenuServletWithTiret(valeurFiltre, nomTable, nomClasse, nomColoneFiltre, nomColvaleur, nomColAffiche, true));
      } else {
        @out.println(Page.getContenuServlet(valeurFiltre, nomTable, nomClasse, nomColoneFiltre, nomColvaleur, nomColAffiche));
      }
    } catch (Exception e) {
      e.printStackTrace();
    }
    finally {
      if (@out != null) @out.close();
    }
  }
  protected override void doPost(HttpServletRequest request, HttpServletResponse response) {
    processRequest(request, response);
  }
  public override string getServletInfo() {
    return "Short description";
  }
    }
}

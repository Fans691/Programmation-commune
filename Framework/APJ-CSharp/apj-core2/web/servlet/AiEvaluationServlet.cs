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
    [WebServlet(name = "Evaluation", urlPatterns = new[] {"/ai-evaluation"})]
    public class AiEvaluationServlet : HttpServlet
    {
  protected override void doPost(HttpServletRequest request, HttpServletResponse response) {
    request.setCharacterEncoding("UTF-8");
    response.setContentType("text/plain; charset=UTF-8");
    string prompt = request.getParameter("prompt");
    if (prompt == null || prompt.trim().isEmpty()) {
      response.setStatus(400);
      response.getWriter().write("Erreur : Aucun param\u00E8tre 'prompt' re\u00E7u.");
      return;
    }
    try {
      string apiUrl = request.getParameter("apiUrl");
      string apiKey = request.getParameter("apiKey");
      Page p = new Page();
      string evaluation = p.getEvaluation(apiUrl, apiKey, prompt);
      PrintWriter @out = response.getWriter();
      if (evaluation != null && !evaluation.isEmpty()) {
        response.setStatus(200);
        @out.write(evaluation);
      } else {
        response.setStatus(500);
        @out.write("Erreur : L'\u00E9valuation est vide.");
      }
    } catch (Exception e) {
      e.printStackTrace();
      response.setStatus(500);
      response.getWriter().write("Erreur serveur : " + e.getMessage());
    }
  }
    }
}

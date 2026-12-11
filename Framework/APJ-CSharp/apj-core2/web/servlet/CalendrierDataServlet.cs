using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using affichage;
using bean;
using evenement;
using user;
using PageCalendrier = affichage.PageCalendrier;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using Evenement = evenement.Evenement;
using UserEJB = user.UserEJB;
using BeanChamp = bean.Champ;

namespace web.servlet
{
    [WebServlet(name = "CalendrierData", urlPatterns = new[] {"/calendrier-data"})]
    public class CalendrierDataServlet : HttpServlet
    {
  protected override void doGet(HttpServletRequest request, HttpServletResponse response) {
    request.setCharacterEncoding("UTF-8");
    response.setContentType("application/json; charset=UTF-8");
    PrintWriter @out = null;
    try {
      @out = response.getWriter();
      string periode = request.getParameter("periode");
      if (periode == null || periode.isEmpty()) {
        response.setStatus(400);
        @out.write("{\"error\": \"Param\u00E8tres manquants : periode requis.\"}");
        return;
      }
      UserEJB u = (UserEJB)request.getSession().getAttribute("u");
      if (u == null) {
        response.setStatus(401);
        @out.write("{\"error\": \"Session expir\u00E9e.\"}");
        return;
      }
      string[] periodeParts = periode.split("-");
      if (periodeParts.Length != 2) {
        response.setStatus(400);
        @out.write("{\"error\": \"Format de p\u00E9riode invalide. Attendu : YYYY-MM.\"}");
        return;
      }
      string annee = periodeParts[0];
      string mois = periodeParts[1];
      string premierJour = annee + "-" + mois + "-01";
      Calendar cal = Calendar.getInstance();
      cal.set(Integer.parseInt(annee), Integer.parseInt(mois) - 1, 1);
      int dernierJourInt = cal.getActualMaximum(5);
      string dernierJour = annee + "-" + mois + "-" + JString.format("%02d", new object[] { Integer.valueOf(dernierJourInt) });
      string daty1 = request.getParameter("daty1");
      string daty2 = request.getParameter("daty2");
      string dateDebut = premierJour;
      if (daty1 != null && !daty1.isEmpty()) {
        string daty1Converted = convertDate(daty1);
        if (daty1Converted.compareTo(premierJour) > 0) {
          dateDebut = daty1Converted;
        }
      }
      string dateFin = dernierJour;
      if (daty2 != null && !daty2.isEmpty()) {
        string daty2Converted = convertDate(daty2);
        if (daty2Converted.compareTo(dernierJour) < 0) {
          dateFin = daty2Converted;
        }
      }
      if (dateDebut.compareTo(dateFin) > 0) {
        response.setStatus(200);
        @out.write("{\"events\": []}");
        return;
      }
      string aWhere = request.getParameter("aWhere");
      string apresWhere = "";
      if (aWhere != null && !aWhere.isEmpty() &&
        !aWhere.equalsIgnoreCase("null")) {
        apresWhere = " AND " + aWhere;
      }
      string[] colInt = { "daty" };
      string[] valInt = { dateDebut, dateFin };
      Evenement[] resultats = (Evenement[])CGenUtil.rechercher((ClassMAPTable)new Evenement(), colInt, valInt, apresWhere);
      PageCalendrier pc = new PageCalendrier();
      pc.setMockEventsData((ClassMAPTable[])resultats);
      response.setStatus(200);
      @out.write("{\"events\": " + pc.getMockEventsData() + "}");
    }
    catch (Exception e) {
      e.printStackTrace();
      response.setStatus(500);
      if (@out != null) {
        @out.write("{\"error\": \"Erreur serveur : " + e.getMessage() + "\"}");
      }
    } finally {
      if (@out != null) @out.close();
    }
  }
  protected override void doPost(HttpServletRequest request, HttpServletResponse response) {
    request.setCharacterEncoding("UTF-8");
    response.setContentType("application/json; charset=UTF-8");
    PrintWriter @out = null; try {
      Date nouvelleDate;
      @out = response.getWriter();
      UserEJB u = (UserEJB)request.getSession().getAttribute("u");
      if (u == null) {
        response.setStatus(401);
        @out.write("{\"error\": \"Session expir\u00E9e.\"}");
        return;
      }
      string id = request.getParameter("id");
      string datyStr = request.getParameter("daty");
      string heure = request.getParameter("heure");
      string startHourStr = request.getParameter("startHour");
      datyStr = datyStr.replace("-", "/");
      if (id == null || id.isEmpty() || datyStr == null || datyStr.isEmpty() || heure == null || heure
        .isEmpty()) {
        response.setStatus(400);
        @out.write("{\"error\": \"Param\u00E8tres manquants : id, daty, heure requis.\"}");
        return;
      }
      try {
        SimpleDateFormat sdf = new SimpleDateFormat("dd/MM/yyyy");
        JDate parsed = sdf.parse(datyStr);
        nouvelleDate = new Date(parsed.getTime());
      } catch (Exception e) {
        response.setStatus(400);
        @out.write("{\"error\": \"Format de date invalide. Attendu : dd-MM-yyyy.\"}");
        return;
      }
      double startHour = 0.0D;
      if (startHourStr != null && !startHourStr.isEmpty()) {
        try {
          startHour = JDouble.parseDouble(startHourStr);
        } catch (NumberFormatException e) {
          Console.WriteLine("CALENDRIER WARNING : startHour invalide : " + startHourStr);
        }
      }
      Evenement ev = new Evenement();
      ev.setId(id);
      Evenement[] resultats = (Evenement[])CGenUtil.rechercher((ClassMAPTable)ev, null, null, "");
      if (resultats == null || resultats.Length == 0) {
        response.setStatus(404);
        @out.write("{\"error\": \"\u00C9v\u00E9nement introuvable : id=" + id + "\"}");
        return;
      }
      Evenement evenement = resultats[0];
      evenement.setDaty(nouvelleDate);
      evenement.setHeure(heure);
      evenement.setStartHour(startHour);
      u.updateObject((ClassMAPTable)evenement);
      Console.WriteLine("CALENDRIER UPDATE OK : id=" + id + " daty=" + datyStr + " heure=" + heure + " startHour=" + startHour);
      response.setStatus(200);
      @out.write("{\"success\": true, \"id\": \"" + id + "\",\"daty\": \"" + datyStr + "\",\"heure\": \"" + heure + "\",\"startHour\": " + startHour + "}");
    }
    catch (Exception e) {
      e.printStackTrace();
      response.setStatus(500);
      if (@out != null) {
        @out.write("{\"error\": \"Erreur serveur : " + e.getMessage() + "\"}");
      }
    } finally {
      if (@out != null) @out.close();
    }
  }
  private string convertDate(string date) {
    if (date == null || date.isEmpty()) return date;
    try {
      if (date.matches("\\d{2}/\\d{2}/\\d{4}")) {
        SimpleDateFormat input = new SimpleDateFormat("dd/MM/yyyy");
        SimpleDateFormat output = new SimpleDateFormat("yyyy-MM-dd");
        return output.format(input.parse(date));
      }  if (date.matches("\\d{4}-\\d{2}-\\d{2}")) {
        return date;
      }
      Console.WriteLine("CALENDRIER WARNING : format de date inconnu : " + date);
      return date;
    }
    catch (Exception e) {
      Console.WriteLine("CALENDRIER ERROR : impossible de convertir la date : " + date);
      return date;
    }
  }
    }
}

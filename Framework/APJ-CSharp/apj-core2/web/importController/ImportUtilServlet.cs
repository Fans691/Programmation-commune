using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using affichage;
using bean;
using importUtils;
using importUtils.importable;
using user;
using utilitaire;
using PageUpload = affichage.PageUpload;
using ClassMAPTable = bean.ClassMAPTable;
using Importer = importUtils.Importer;
using Importable = importUtils.importable.Importable;
using UserEJB = user.UserEJB;
using UtilDB = utilitaire.UtilDB;
using BeanChamp = bean.Champ;

namespace web.importController
{
    [WebServlet(name = "ImportUtilServlet", urlPatterns = new[] {"/ImportUtilServlet"})]
    public class ImportUtilServlet : HttpServlet
    {
  DiskFileItemFactory factory = new DiskFileItemFactory();
  ServletFileUpload upload;
  // Java : initialiseur de champ execute a la construction (C# interdit "this" dans un initialiseur)
  public ImportUtilServlet() {
    this.upload = new ServletFileUpload((FileItemFactory)this.factory);
  }
  protected internal virtual void processRequest(HttpServletRequest request, HttpServletResponse response) {
    Importer importer = new Importer();
    Importable importable = null;
    Connection c = null;
    HttpSession session = request.getSession(true);
    bool connexionOuvert = false;
    PrintWriter @out = response.getWriter();
    try {
      if (c == null) {
        c = (new UtilDB()).GetConn();
        c.setAutoCommit(false);
        connexionOuvert = true;
      }
      UserEJB u = (UserEJB)session.getAttribute("u");
      string bute = "";
      string lien = (string)session.getValue("lien");
      List<FileItem> items = this.upload.parseRequest(request);
      DiskFileItem[] listeChamp = new DiskFileItem[items.size()];
      items.toArray(listeChamp);
      PageUpload p = new PageUpload(listeChamp);
      FileItem file = null;
      ClassMAPTable objet = p.getObjectAvecValeur();
      importable = (Importable)objet;
      bute = p.getValeur("bute");
      file = p.getFileItems().get(0);
      importer.importFile(importable, file, JString.valueOf(u.getUser().getRefuser()), c);
      c.commit();
      response.sendRedirect("pages/" + lien + "?but=" + bute);
    }
    catch (Exception e) {
      if (connexionOuvert) {
        try {
          c.rollback();
        } catch (SQLException ex) {
          ex.printStackTrace();
          @out.println("<script language='JavaScript'> alert('" + ex.getMessage() + "');history.back(); </script>");
        }
      }
      e.printStackTrace();
      @out.println("<script language='JavaScript'> alert('" + e.getMessage() + "');history.back(); </script>");
      @out.println("<script language=\"JavaScript\">history.back()</script>");
    } finally {
      if (connexionOuvert) {
        try {
          c.close();
        } catch (SQLException ex) {
          @out.println("<script language='JavaScript'> alert('" + ex.getMessage() + "');history.back(); </script>");
        }
      }
    }
  }
  protected override void doPost(HttpServletRequest request, HttpServletResponse response) {
    PrintWriter @out = response.getWriter();
    try {
      processRequest(request, response);
    } catch (FileUploadException ex) {
      @out.println("<script language=\"JavaScript\">alert('" + ex.getMessage() + "')</script>");
      @out.println("<script language=\"JavaScript\">history.back()</script>");
    } catch (NoClassDefFoundError notf) {
      @out.println("<script language=\"JavaScript\">alert('" + notf.getMessage() + "')</script>");
      @out.println("<script language=\"JavaScript\">history.back()</scr    ipt>");
    } catch (Exception ex) {
      Console.WriteLine("OOOO");
      @out.println("<script language=\"JavaScript\">alert('" + ex.getMessage() + "')</script>");
      @out.println("<script language=\"JavaScript\">history.back()</script>");
    }
  }
  public override string getServletInfo() {
    return "Short description";
  }
    }
}

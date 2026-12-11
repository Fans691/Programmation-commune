using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using AdminGen = bean.AdminGen;
using ClassMAPTable = bean.ClassMAPTable;
using BeanChamp = bean.Champ;

namespace web.upload
{
    [WebServlet(name = "UploadFile", urlPatterns = new[] {"/upload_excel"})]
    [MultipartConfig(fileSizeThreshold = 1048576, maxFileSize = 10485760L, maxRequestSize = 20971520L)]
    public class UploadFile : HttpServlet
    {
  private static string UPLOAD_DIR = "uploads";
  protected override void doPost(HttpServletRequest request, HttpServletResponse response) {
    Console.WriteLine(getServletContext().getRealPath(""));
    string uploadPath = getServletContext().getRealPath("") + JFile.separator + "uploads";
    string previousUrl = request.getRequestURL().toString().replace("upload_excel", request.getParameter("previousUrl"));
    JFile uploadDir = new JFile(uploadPath);
    string deploymentsPath = getDeploymentsPath(uploadDir) + JFile.separator + "uploads";
    JFile realUploadDir = new JFile(deploymentsPath);
    if (!realUploadDir.exists()) {
      realUploadDir.mkdirs();
    }
    Part part = request.getPart("file");
    string fileName = extractFileName(request.getPart("file"));
    if (fileName != null && !fileName.isEmpty()) {
      JFile targetFile = new JFile(deploymentsPath + JFile.separator + fileName);
      if (targetFile.exists()) {
        targetFile.delete();
      }
      part.write(targetFile.getAbsolutePath());
    }
    string filePath = deploymentsPath + JFile.separator + extractFileName(request.getPart("file"));
    HttpSession session = request.getSession();
    try {
      ClassMAPTable[] result = AdminGen.fromExcel(filePath, (ClassMAPTable)JClass.forName(request.getParameter("classeUpload")).newInstance());
      session.setAttribute("resultat", result);
    } catch (Exception e) {
      e.printStackTrace();
    }
    response.sendRedirect(previousUrl);
  }
  private string extractFileName(Part part) {
    string contentDisp = part.getHeader("content-disposition");
    foreach (string token in contentDisp.split(";")) {
      if (token.trim().startsWith("filename")) {
        return token.substring(token.indexOf("=") + 2, token.length() - 1);
      }
    }
    return null;
  }
  public static string getDeploymentsPath(JFile fullPath) {
    JFile current = fullPath;
    while (current != null) {
      if (current.getName().Equals("deployments") || current.getName().Equals("webapps")) {
        return current.getAbsolutePath();
      }
      current = current.getParentFile();
    }
    throw new IllegalStateException("Le dossier 'deployments' ou 'webapps' n'a pas \u00E9t\u00E9 trouv\u00E9 dans le chemin : " + fullPath.getAbsolutePath());
  }
    }
}

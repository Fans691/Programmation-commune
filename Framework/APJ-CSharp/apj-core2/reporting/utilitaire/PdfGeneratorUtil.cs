using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using utilitaire;
using com.openhtmltopdf.pdfboxout;
using Utilitaire = utilitaire.Utilitaire;
using BeanChamp = bean.Champ;

namespace reporting.utilitaire
{
    public class PdfGeneratorUtil
    {
  public static void generatePdfFromHtml(string htmlContent, string outputPdfPath) {
    htmlContent = htmlContent.replace("&eacute;", "e").replace("&egrave;", "e").replace("&agrave;", "a").replace("&nbsp;", " ");
    htmlContent = htmlContent.replace("<!--", "").replace("-->", "");
    { using Stream os = new FileOutputStream(outputPdfPath);
      PdfRendererBuilder builder = new PdfRendererBuilder();
      builder.withHtmlContent(htmlContent, null);
      builder.toStream(os);
      builder.run();
    }
  }
  public static string pdfUrl(int nature, Date daty) {
    string[] natures = { "rapport-journalier", "rapport-hebdomadaire", "rapport-mensuel" };
    string dir = ConstanteCR.BASE_DIR + "/" + "TeamTask.war" + "/Compte Rendus/pdf/";
    string xlsx = dir.replace("pdf", "xlsx");
    UtilitaireCR.createDirectory(dir);
    UtilitaireCR.createDirectory(xlsx);
    string heure = Utilitaire.heureCourante();
    string[] heures = heure.split(":");
    heure = heures[0] + "" + heures[1];
    string fileId = daty.toString().replace("-", "");
    dir = dir + natures[nature - 1] + "-" + fileId + "-" + heure + ".pdf";
    return dir;
  }
  public static string imgHtmlPdf(string url) {
    url = url.replace("\\", "/");
    string imgHtml = "<!-- <img src=\"file:///" + url + "\" alt=\"Image\" /> -->";
    return imgHtml;
  }
  public static void base64() {
    string url = ConstanteCR.BASE_DIR + "" + "TeamTask.war" + "/Json/test.png";
    byte[] fileContent = Files.readAllBytes(Paths.get(url, new string[0]));
    string base64Image = Base64.getEncoder().encodeToString(fileContent);
    Console.WriteLine(base64Image);
  }
    }
}

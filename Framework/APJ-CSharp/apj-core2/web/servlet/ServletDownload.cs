using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using affichage;
using bean;
using utilitaire;
using NPOI.SS.UserModel;
using NPOI.HSSF.UserModel;
using NPOI.XSSF.UserModel;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using TableauRecherche = affichage.TableauRecherche;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using ListeColonneTable = bean.ListeColonneTable;
using Utilitaire = utilitaire.Utilitaire;
using BeanChamp = bean.Champ;

namespace web.servlet
{
    [WebServlet(name = "ServletDownload", urlPatterns = new[] {"/download"})]
    public class ServletDownload : HttpServlet
    {
  private string normalizeDateStringForExcel(string value) {
    if (value == null) return null;
    string trimmed = value.trim();
    if (!trimmed.matches("\\d{2}/\\d{2}/\\d{4}")) {
      return value;
    }
    SimpleDateFormat @in = new SimpleDateFormat("dd/MM/yyyy");
    @in.setLenient(false);
    SimpleDateFormat @out = new SimpleDateFormat("yyyy-MM-dd");
    try {
      JDate parsed = @in.parse(trimmed);
      return @out.format(parsed);
    } catch (Exception e) {
      return value;
    }
  }
  protected override void doPost(HttpServletRequest arg0, HttpServletResponse arg1) {
    ServletOutputStream servletOutputStream = arg1.getOutputStream();
    processRequest(arg0, arg1);
    try {
      string ext = arg0.getParameter("ext");
      if (ext == null || ext.trim().isEmpty()) {
        ext = "csv";
      }
      if ("xls".equalsIgnoreCase(ext)) {
        return;
      }
      Console.WriteLine("****** ext " + ext);
      string awhere = arg0.getParameter("awhere");
      if (awhere == null) {
        awhere = "";
      } else {
        Console.WriteLine("================Tonga ato ilay awhere");
        Console.WriteLine("awhere = " + awhere);
      }
      arg1.setContentType("text/plain");
      SimpleDateFormat fd = new SimpleDateFormat("yyyy-MM-dd");
      string d = fd.format(new JDate());
      string titre = arg0.getParameter("titre");
      if (titre == null || titre.trim().isEmpty() || "null".equalsIgnoreCase(titre.trim())) {
        titre = arg0.getParameter("nomTable");
        if (titre == null || titre.trim().isEmpty() || "null".equalsIgnoreCase(titre.trim())) {
          titre = "export";
        }
      }
      titre = titre.trim().replaceAll("[\\\\/:*?\"<>|]", "_");
      string fileName = titre + "-" + d + "." + ext;
      arg1.setHeader("Content-Disposition", "attachment; filename=\"" + fileName + "\"");
      servletOutputStream = arg1.getOutputStream();
      Console.WriteLine("" + fileName);
      string type = arg0.getParameter("donnee");
      if (type == null) {
        type = arg0.getParameter("type");
      }
      if (type == null) {
        type = "0";
      }
      string logo = getServletContext().getRealPath(JFile.separator + "assets" + JFile.separator + "img" + JFile.separator + "logo.png");
      if (type.compareTo("0") == 0) {
        Console.WriteLine("0 : ");
        string htmlStringBasPage = "";
        if (arg0.getParameter("recap") != null && arg0.getParameter("nombreEncours") != null) {
          int nombre = Utilitaire.stringToInt(arg0.getParameter("nombreEncours"));
          double montant = Utilitaire.stringToDouble(arg0.getParameter("recap"));
          htmlStringBasPage = UtilitaireFormat.generateBasPage(nombre, montant);
        }
        if (ext.compareToIgnoreCase("pdf") == 0) {
          int estPaysage = 0;
          if ("1".Equals(arg0.getParameter("landscape"))) {
            estPaysage = 1;
          }
          arg1.setContentType("application/pdf");
          arg1.setHeader("Content-Disposition", "attachment; filename=\"" + fileName + "\"");
          string htmlStringEntete = UtilitaireFormat.generateEntete(titre, logo);
          string tableContent = arg0.getParameter("table");
          if (tableContent != null) {
            htmlStringEntete = htmlStringEntete + tableContent.replace('*', '"').replaceAll("\u00A0", " ");
          }
          string fullHtml = htmlStringEntete + htmlStringBasPage + "</body></html>";
          fullHtml = fullHtml.replaceAll("(?is)<style.*?>.*?</style>", "");
          Document document = null;
          if (estPaysage == 1) {
            document = new Document(PageSize.A4.rotate(), 20.0F, 20.0F, 20.0F, 20.0F);
          } else {
            document = new Document(PageSize.A4, 20.0F, 20.0F, 20.0F, 20.0F);
          }
          ByteArrayOutputStream baos = new ByteArrayOutputStream();
          try {
            PdfWriter.GetInstance(document, baos);
            document.open();
            HtmlWorker htmlWorker = new HtmlWorker((IDocListener)document);
            htmlWorker.parse(new JavaCompat.StringReader(fullHtml));
            document.close();
          } catch (Exception e) {
            e.printStackTrace();
          }
          Console.WriteLine("PDF Created!");
          arg1.setContentLength(baos.size());
          baos.writeTo((Stream)servletOutputStream);
          servletOutputStream.flush();
        } else if (ext.compareToIgnoreCase("csv") == 0) {
          arg1.setContentType("text/csv; charset=UTF-8");
          string donnee = arg0.getParameter(ext);
          if (donnee != null) {
            servletOutputStream.write(donnee.replace('*', '"').replaceAll("\u00A0", " ").getBytes());
          }
        } else if (ext.compareToIgnoreCase("xml") == 0) {
          arg1.setContentType("text/xml; charset=UTF-8");
          string donnee = arg0.getParameter(ext);
          if (donnee != null) {
            donnee = donnee.replace('*', '"').replaceAll("\u00A0", " ");
            if (donnee.startsWith("null")) {
              donnee = donnee.substring(4).trim();
            }
            if (donnee.trim().isEmpty()) {
              donnee = "<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau></tableau>\r\n";
            }
            servletOutputStream.write(donnee.getBytes("UTF-8"));
          }
        } else {
          string donnee = arg0.getParameter(ext);
          if (donnee != null) {
            servletOutputStream.write(donnee.replace('*', '"').replaceAll("\u00A0", " ").getBytes());
          }
        }
        servletOutputStream.flush();
      }
      else if (type.compareTo("1") == 0) {
        Console.WriteLine("1 : ");
        string enteteParam = arg0.getParameter("entete");
        string enteteLibelleParam = arg0.getParameter("entetelibelle");
        string[] entete = null;
        string[] entetelibelle = null;
        if (enteteParam != null && !enteteParam.trim().isEmpty()) {
          entete = Utilitaire.split(enteteParam, ";");
        }
        if (enteteLibelleParam != null && !enteteLibelleParam.trim().isEmpty()) {
          entetelibelle = Utilitaire.split(enteteLibelleParam, ";");
        }
        if (entete == null || entete.Length == 0) {
          string colExcelParam = arg0.getParameter("colonneExcel");
          if (colExcelParam != null && !colExcelParam.trim().isEmpty()) {
            try {
              Gson gson = new Gson();
              entete = (string[])gson.fromJson(colExcelParam, typeof(string[]));
            } catch (Exception exception) {}
          }
        }
        if (entetelibelle == null || entetelibelle.Length == 0) {
          string libColExcelParam = arg0.getParameter("libColonneExcel");
          if (libColExcelParam != null && !libColExcelParam.trim().isEmpty()) {
            try {
              Gson gson = new Gson();
              entetelibelle = (string[])gson.fromJson(libColExcelParam, typeof(string[]));
            } catch (Exception exception) {}
          }
        }
        ClassMAPTable o = (ClassMAPTable)arg0.getSession().getAttribute("critere");
        if (o == null && arg0.getParameter("className") != null) {
          string className = arg0.getParameter("className");
          o = (ClassMAPTable)JClass.forName(className).newInstance();
        }
        if (o != null && arg0.getParameter("nomTable") != null && !arg0.getParameter("nomTable").trim().isEmpty()) {
          o.setNomTable(arg0.getParameter("nomTable"));
        }
        if ((entete == null || entete.Length == 0) && o != null) {
          FieldInfo[] fields = ListeColonneTable.getFieldListeHeritage(o);
          if (fields != null && fields.Length > 0) {
            entete = new string[fields.Length];
            for (int i = 0; i < fields.Length; i++) {
              entete[i] = fields[i].getName();
            }
          }
        }
        if (entete != null && (entetelibelle == null || entetelibelle.Length != entete.Length)) {
          entetelibelle = entete;
        }
        ClassMAPTable[] c = (ClassMAPTable[])CGenUtil.rechercher(o, null, null, awhere);
        if (c == null) {
          c = new ClassMAPTable[0];
        }
        TableauRecherche tr = new TableauRecherche(c, entete);
        if (entetelibelle != null && entetelibelle.Length > 0) {
          tr.setLibelleAffiche(entetelibelle);
        }
        if (c.Length > 0) {
          tr.makeHtml();
        }
        string htmlStringBasPage = "";
        if (arg0.getParameter("recap") != null && !arg0.getParameter("recap").trim().isEmpty()) {
          int nombre = (tr.getData() != null) ? (tr.getData()).Length : c.Length;
          double montant = Utilitaire.stringToDouble(arg0.getParameter("recap"));
          htmlStringBasPage = UtilitaireFormat.generateBasPage(nombre, montant);
        }
        if (ext.compareToIgnoreCase("xml") == 0) {
          arg1.setContentType("text/xml; charset=UTF-8");
          string donnee = tr.getExpxml();
          if (donnee == null || donnee.trim().isEmpty()) {
            donnee = "<?xml version=\"1.0\" encoding=\"UTF-8\"?> \r\n <tableau></tableau>\r\n";
          } else if (donnee.startsWith("null")) {
            donnee = donnee.substring(4).trim();
          }
          servletOutputStream.write(donnee.getBytes("UTF-8"));
        } else if (ext.compareToIgnoreCase("pdf") == 0) {
          int estPaysage = 0;
          if ("1".Equals(arg0.getParameter("landscape"))) {
            estPaysage = 1;
          }
          arg1.setContentType("application/pdf");
          arg1.setHeader("Content-Disposition", "attachment; filename=\"" + fileName + "\"");
          Document document = null;
          if (estPaysage == 1) {
            document = new Document(PageSize.A4.rotate(), 20.0F, 20.0F, 20.0F, 20.0F);
          } else {
            document = new Document(PageSize.A4, 20.0F, 20.0F, 20.0F, 20.0F);
          }
          ByteArrayOutputStream baos = new ByteArrayOutputStream();
          try {
            PdfWriter.GetInstance(document, baos);
            document.open();
            string htmlStringEntete = UtilitaireFormat.generateEntete(titre, logo);
            string tableHtml = tr.getHtmlPDF();
            string fullHtml = htmlStringEntete + ((tableHtml != null) ? tableHtml : "") + htmlStringBasPage + "</body></html>";
            fullHtml = fullHtml.replaceAll("(?is)<style.*?>.*?</style>", "");
            HtmlWorker htmlWorker = new HtmlWorker((IDocListener)document);
            htmlWorker.parse(new JavaCompat.StringReader(fullHtml));
            document.close();
          } catch (Exception e) {
            e.printStackTrace();
          }
          Console.WriteLine("PDF Created!");
          arg1.setContentLength(baos.size());
          baos.writeTo((Stream)servletOutputStream);
          servletOutputStream.flush();
        } else if (ext.compareToIgnoreCase("csv") == 0) {
          arg1.setContentType("text/csv; charset=UTF-8");
          Console.WriteLine(tr.getExpcsv());
          Console.WriteLine("OS :: " + servletOutputStream);
          if (tr.getExpcsv() != null) {
            servletOutputStream.write(tr.getExpcsv().getBytes());
          }
        }
        servletOutputStream.flush();
      }
    } catch (Exception e) {
      e.printStackTrace();
    } finally {
      servletOutputStream.close();
    }
  }
  protected override void doGet(HttpServletRequest arg0, HttpServletResponse arg1) {
    doPost(arg0, arg1);
  }
  protected internal virtual void processRequest(HttpServletRequest request, HttpServletResponse response) {
    try {
      string ext = request.getParameter("ext");
      if (ext.equalsIgnoreCase("xls")) {
        exporterExcel(request, response);
      }
    } catch (Exception var4) {
      var4.printStackTrace();
    }
  }
  private ICellStyle getHeaderStyle(IWorkbook workbook) {
    ICellStyle headerStyle = workbook.createCellStyle();
    IFont boldFont = workbook.createFont();
    boldFont.setBoldweight((short)700);
    headerStyle.setFont(boldFont);
    headerStyle.setBorderTop((short)1);
    headerStyle.setBorderBottom((short)1);
    headerStyle.setBorderLeft((short)1);
    headerStyle.setBorderRight((short)1);
    return headerStyle;
  }
  public virtual ICellStyle getDataStyle(IWorkbook workbook) {
    ICellStyle dataStyle = workbook.createCellStyle();
    dataStyle.setBorderTop((short)1);
    dataStyle.setBorderBottom((short)1);
    dataStyle.setBorderLeft((short)1);
    dataStyle.setBorderRight((short)1);
    return dataStyle;
  }
  public virtual ICellStyle getTitleStyle(IWorkbook workbook) {
    ICellStyle titleStyle = workbook.createCellStyle();
    IFont titleFont = workbook.createFont();
    titleFont.setBoldweight((short)700);
    titleFont.setFontHeightInPoints((short)12);
    titleStyle.setFont(titleFont);
    return titleStyle;
  }
  public virtual void exporterExcel(HttpServletRequest request, HttpServletResponse response) {
    ServletOutputStream @out = null;
    try {
      string requete = request.getParameter("requete");
      string type = request.getParameter("donnee");
      string nomTable = request.getParameter("nomTable");
      if (requete != null) requete = StringEscapeUtils.unescapeHtml4(requete);
      if (requete == null || requete.trim().isEmpty() || requete.equalsIgnoreCase("null")) {
        requete = "SELECT * FROM " + request.getParameter("nomTable") + " WHERE 1=1 " + ((request.getParameter("awhere") != null) ? request.getParameter("awhere") : "");
      }
      if (type != null && type.equalsIgnoreCase("1")) {
        requete = requete.replaceAll("(?i)\\s*where\\s+r\\s+between\\s+\\d+\\s+and\\s+\\d+", "");
        requete = requete.replaceAll("(?i)\\s*where\\s+rownum\\s*<=\\s*\\d+", "");
      }
      Gson gson = new Gson();
      string[] colonneExcel = (string[])gson.fromJson(request.getParameter("colonneExcel"), typeof(string[]));
      string[] libColonneExcel = (string[])gson.fromJson(request.getParameter("libColonneExcel"), typeof(string[]));
      string className = request.getParameter("className");
      ClassMAPTable o = (ClassMAPTable) (ClassMAPTable)JClass.forName(className).newInstance();
      o.setNomTable(nomTable);
      ClassMAPTable[] c = (ClassMAPTable[])CGenUtil.rechercher(o, requete);
      if ((colonneExcel == null || colonneExcel.Length == 0) && request.getParameter("entete") != null && !request.getParameter("entete").trim().isEmpty()) {
        colonneExcel = Utilitaire.split(request.getParameter("entete"), ";");
      }
      if ((libColonneExcel == null || libColonneExcel.Length == 0) && request.getParameter("entetelibelle") != null && !request.getParameter("entetelibelle").trim().isEmpty()) {
        libColonneExcel = Utilitaire.split(request.getParameter("entetelibelle"), ";");
      }
      if (colonneExcel == null || colonneExcel.Length == 0) colonneExcel = libColonneExcel;
      if (libColonneExcel == null || libColonneExcel.Length == 0) libColonneExcel = colonneExcel;
      string titre = request.getParameter("titre");
      if (titre == null || titre.trim().isEmpty() || "null".equalsIgnoreCase(titre.trim())) {
        titre = request.getParameter("nomTable");
        if (titre == null || titre.trim().isEmpty() || "null".equalsIgnoreCase(titre.trim())) {
          titre = "Liste";
        }
      }
      titre = titre.trim().replaceAll("[\\\\/:*?\"<>|]", "_");
      SimpleDateFormat fd = new SimpleDateFormat("yyyy-MM-dd");
      string d = fd.format(new JDate());
      string fileName = titre + "-" + d + ".xlsx";
      XSSFWorkbook xSSFWorkbook = new XSSFWorkbook();
      ISheet sheet = xSSFWorkbook.createSheet(titre);
      ICellStyle headerStyle = getHeaderStyle((IWorkbook)xSSFWorkbook);
      ICellStyle dataStyle = getDataStyle((IWorkbook)xSSFWorkbook);
      ICellStyle titleStyle = getTitleStyle((IWorkbook)xSSFWorkbook);
      IRow headerRow = sheet.createRow(0);
      int rowNum;
      for (rowNum = 0; rowNum < libColonneExcel.Length; rowNum++) {
        ICell cell = headerRow.createCell(rowNum);
        cell.setCellValue(StringEscapeUtils.unescapeHtml4(libColonneExcel[rowNum]));
        cell.setCellStyle(headerStyle);
      }
      rowNum = 1;
      ClassMAPTable[] var32 = c;
      int var23 = c.Length;
      for (int var24 = 0; var24 < var23; var24++) {
        ClassMAPTable cm = var32[var24];
        IRow row = sheet.createRow(rowNum++);
        for (int j = 0; j < colonneExcel.Length; j++) {
          MethodInfo getter = CGenUtil.getMethod(cm, colonneExcel[j]);
          object value = (getter != null) ? getter.invoke(cm, new object[0]) : null;
          ICell cell = row.createCell(j);
          if (value == null) {
            cell.setCellValue("");
            cell.setCellStyle(dataStyle);
          } else if (value is Date) {
            Date date = (Date)value;
            cell.setCellValue((new SimpleDateFormat("yyyy-MM-dd")).format(date));
            cell.setCellStyle(dataStyle);
          } else if (value is Timestamp) {
            cell.setCellValue((new SimpleDateFormat("yyyy-MM-dd")).format(new Date(((Timestamp)value).getTime())));
            cell.setCellStyle(dataStyle);
          } else if (value is Date) {
            cell.setCellValue((new SimpleDateFormat("yyyy-MM-dd")).format((Date)value));
            cell.setCellStyle(dataStyle);
          } else if (!(value is int) && !(value is long) && !(value is short) && !(value is Byte) && !(value is float) && !(value is double)) {
            if (value is bool) {
              cell.setCellValue(((bool)value));
              cell.setCellStyle(dataStyle);
            } else {
              string str = value.toString();
              str = StringEscapeUtils.unescapeHtml4(str);
              str = normalizeDateStringForExcel(str);
              cell.setCellValue(str);
              cell.setCellStyle(dataStyle);
            }
          } else {
            cell.setCellValue(JNumbers.doubleValue(value));
            cell.setCellStyle(dataStyle);
          }
        }
      }
      for (int i = 0; i < libColonneExcel.Length; i++) {
        sheet.autoSizeColumn(i);
      }
      response.setContentType("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
      response.setHeader("Content-Disposition", "attachment; filename=\"" + fileName + "\"");
      @out = response.getOutputStream();
      xSSFWorkbook.write((Stream)@out);
      if (xSSFWorkbook is XSSFWorkbook) {
        xSSFWorkbook.close();
      }
    }
    catch (Exception e) {
      e.printStackTrace();
      throw new Exception("Erreur lors de l'import : " + e.getMessage());
    } finally {
      @out.flush();
      @out.close();
    }
  }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using NPOI.SS.UserModel;
using NPOI.HSSF.UserModel;
using NPOI.XSSF.UserModel;
using org.jsoup;
using org.jsoup.nodes;
using org.jsoup.select;

using BeanChamp = bean.Champ;

namespace reporting.utilitaire
{
    public class ExcelGeneratorUtil
    {
  public static void convertHtmlToExcel(string html, string outputFilePath) {
    Document doc = Jsoup.parse(html);
    XSSFWorkbook xSSFWorkbook = new XSSFWorkbook();
    ICellStyle headerStyle = xSSFWorkbook.createCellStyle();
    IFont headerFont = xSSFWorkbook.createFont();
    ICellStyle infoStyle = xSSFWorkbook.createCellStyle();
    headerFont.setBold(true);
    headerStyle.setFont(headerFont);
    Elements sections = doc.select("div.crcontent");
    foreach (Element section in sections) {
      string sheetName = (section.selectFirst("h3") != null) ? section.selectFirst("h3").text() : "SansTitre";
      if (sheetName.length() > 31) sheetName = sheetName.substring(0, 31);
      string originalName = sheetName;
      int counter = 1;
      while (xSSFWorkbook.getSheet(sheetName) != null) {
        sheetName = originalName + "_" + counter++;
      }
      ISheet sheet = xSSFWorkbook.createSheet(sheetName);
      int rowIndex = 0;
      Element totalTable = section.selectFirst("table.total-table");
      if (totalTable != null) {
        Elements totalRows = totalTable.select("tr");
        foreach (Element row in totalRows) {
          IRow excelRow = sheet.createRow(rowIndex++);
          Elements cols = row.select("td, th");
          for (int i = 0; i < cols.size(); i++) {
            ICell cell = excelRow.createCell(i);
            string value = ((Element)cols.get(i)).text();
            cell.setCellValue(value);
            if (row.select("th").size() > 0) cell.setCellStyle(headerStyle);
          }
        }
        rowIndex++;
      }
      Element mainTable = section.selectFirst("table.crcontentfille");
      if (mainTable != null) {
        Elements rows = mainTable.select("tr");
        if (rows.isEmpty() || mainTable.select("tbody tr").isEmpty()) {
          IRow row = sheet.createRow(rowIndex++);
          ICell cell = row.createCell(0);
          cell.setCellValue("Aucune donn\u00E9e disponible");
          cell.setCellStyle(infoStyle); continue;
        }
        foreach (Element row in rows) {
          IRow excelRow = sheet.createRow(rowIndex++);
          Elements cols = row.select("th, td");
          for (int i = 0; i < cols.size(); i++) {
            ICell cell = excelRow.createCell(i);
            string value = ((Element)cols.get(i)).text();
            try {
              double numericValue = JDouble.parseDouble(value.replace(",", "."));
              cell.setCellValue(numericValue);
            } catch (NumberFormatException e) {
              cell.setCellValue(value);
            }
            if (row.select("th").size() > 0) {
              cell.setCellStyle(headerStyle);
            }
          }
        }
        if (!rows.isEmpty()) {
          int colCount = rows.first().select("th, td").size();
          for (int i = 0; i < colCount; i++) {
            sheet.autoSizeColumn(i);
          }
        }
      }
    }
    { using FileOutputStream @out = new FileOutputStream(outputFilePath);
      xSSFWorkbook.write(@out);
    }
    xSSFWorkbook.close();
    Console.WriteLine("Export HTML \u2192 Excel r\u00E9ussi : " + outputFilePath);
  }
    }
}

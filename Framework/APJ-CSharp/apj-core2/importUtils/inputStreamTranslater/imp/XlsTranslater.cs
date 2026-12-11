using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using importUtils.inputStreamTranslater;
using NPOI.SS.UserModel;
using NPOI.HSSF.UserModel;
using NPOI.XSSF.UserModel;
using InputStreamTranslater = importUtils.inputStreamTranslater.InputStreamTranslater;
using BeanChamp = bean.Champ;

namespace importUtils.inputStreamTranslater.imp
{
    public class XlsTranslater : InputStreamTranslater
    {
  public virtual List<Dictionary<string, string>> translate(Stream inputStream, string[] fields, bool @bool) {
    try {
      IWorkbook book = WorkbookFactory.Create(inputStream);
      ISheet sheet = book.getSheetAt(0);
      int[] numCell = populate(fields);
      int beginIndex = 0;
      List<string> columnValues = getColumnValues(sheet.getRow(0));
      if (isEntete(columnValues, fields) != @bool) {
        if (@bool) {
          throw new Exception("Il n y a pas d ent\u00EAte");
        }
        throw new Exception("Il y a des/un ent\u00EAte(s)");
      }
      if (@bool) {
        numCell = getCorrespondance(columnValues, fields);
        beginIndex = 1;
      }
      int totalLigne = sheet.getLastRowNum();
      List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
      for (int i = beginIndex; i <= totalLigne; i++) {
        Dictionary<string, string> hash = translate(sheet.getRow(i), fields, numCell);
        list.add(hash);
      }
      return list;
    }
    catch (Exception e) {
      throw;
    }
  }
  protected internal virtual Dictionary<string, string> translate(IRow row, string[] fields, int[] numCell) {
    Dictionary<string, string> hash = new Dictionary<string, string>();
    for (int y = 0; y < fields.Length; y++) {
      if (row.getCell(numCell[y]) != null && row.getCell(numCell[y]).getCellType() != 3) {
        row.getCell(numCell[y]).setCellType(1);
        hash.put(fields[y], row.getCell(numCell[y]).getStringCellValue());
      }
      else if (row.getCell(numCell[y]) != null && row.getCell(numCell[y]).getCellType() == 3) {
        hash.put(fields[y], "");
      }
    }
    return hash;
  }
  protected internal virtual int[] populate(string[] fields) {
    int[] numCell = new int[fields.Length];
    for (int i = 0; i < fields.Length; i++) {
      numCell[i] = i;
    }
    return numCell;
  }
  protected internal virtual bool isEntete(List<string> columnValues, string[] fields) {
    foreach (string field in fields) {
      int check = columnValues.indexOf(field.toLowerCase());
      if (check != -1) {
        return true;
      }
    }
    return false;
  }
  protected internal virtual int[] getCorrespondance(List<string> columnValues, string[] fields) {
    int[] numCell = new int[fields.Length];
    for (int i = 0; i < fields.Length; i++) {
      numCell[i] = columnValues.indexOf(fields[i].toLowerCase());
      if (numCell[i] < 0) {
        throw new Exception("La colonne " + fields[i] + " n existe pas dans l excel");
      }
    }
    return numCell;
  }
  private List<string> getColumnValues(IRow row) {
    List<string> list = new List<string>();
    int column = 0;
    while (row != null && row.getCell(column) != null && row.getCell(column).getCellType() != 3) {
      row.getCell(column).setCellType(1);
      list.add(row.getCell(column).getStringCellValue().toLowerCase());
      column++;
    }
    return list;
  }
    }
}

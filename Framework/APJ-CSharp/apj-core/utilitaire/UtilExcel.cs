using System;
using System.Collections;
using System.IO;
using System.Reflection;
using bean;
using configuration;
using JavaCompat;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using reporting;

namespace utilitaire
{
    /// <summary>Apache POI remplace par NPOI (meme modele : XSSFWorkbook, XSSFSheet, XSSFRow, XSSFCell).</summary>
    public class UtilExcel
    {
        internal static XSSFRow row;
        internal static Properties prop = CynthiaConf.load();
        internal static string chemin = prop.getProperty("cdnPDF") + prop.getProperty("cdnDN") + "/";

        public static bool checkExist(string fileName)
        {
            JFile f = new JFile(chemin + fileName);
            if (f.exists()) return true;
            return false;
        }

        public int countRowExcel(string file)
        {
            FileStream fis = new FileStream(new JFile(chemin + file).getPath(), FileMode.Open, FileAccess.Read);
            XSSFWorkbook workbook = new XSSFWorkbook(fis);
            XSSFSheet spreadsheet = (XSSFSheet)workbook.GetSheetAt(0);
            IEnumerator rowIterator = spreadsheet.GetRowEnumerator();
            int a = 0;
            while (rowIterator.MoveNext())
            {
                row = (XSSFRow)rowIterator.Current;
                a++;
            }
            fis.Close();
            return a;
        }

        public static void createExcel(string nomfichier, string nomfeuille, string[] entete, ReportingCdn.Fonctionnalite fonctionnalite, IList donnee)
        {
            try
            {
                XSSFWorkbook workbook = new XSSFWorkbook();
                XSSFSheet spreadsheet = (XSSFSheet)workbook.CreateSheet(nomfeuille);
                FileStream @out = new FileStream(new JFile(ReportingCdn.cheminReport(fonctionnalite) + nomfichier).getPath(), FileMode.Create);
                spreadsheet = (XSSFSheet)workbook.GetSheetAt(0);
                int rowid = 0;
                row = (XSSFRow)spreadsheet.CreateRow(rowid++);
                int cellid = 0;
                int a = 0;
                while (a < entete.Length)
                {
                    XSSFCell xSSFCell = (XSSFCell)row.CreateCell(cellid++);
                    xSSFCell.SetCellValue(entete[a]);
                    a++;
                }
                for (int i = 0; i < donnee.Count; i++)
                {
                    FieldInfo[] fields = donnee[i].GetType().getDeclaredFields();
                    cellid = 0;
                    row = (XSSFRow)spreadsheet.CreateRow(rowid++);
                    for (int e = 0; e < fields.Length; e++)
                    {
                        object o = CGenUtil.getValeurFieldByMethod((ClassMAPTable)donnee[i], fields[e]);
                        XSSFCell xSSFCell = (XSSFCell)row.CreateCell(cellid++);
                        string typeName = fields[e].getType().getName();
                        if (typeName.equalsIgnoreCase("java.lang.String")) xSSFCell.SetCellValue((string)o);
                        if (typeName.equalsIgnoreCase("java.sql.Date") && o != null) xSSFCell.SetCellValue(((Date)o).ToDateTime());
                        if (typeName.equalsIgnoreCase("int")) xSSFCell.SetCellValue((int)o);
                        if (typeName.equalsIgnoreCase("double")) xSSFCell.SetCellValue((double)o);
                    }
                }
                workbook.Write(@out, false);
            }
            catch (System.IO.FileNotFoundException e)
            {
                e.printStackTrace();
                throw;
            }
        }

        public static void createexcel(string nomfichier, string nomfeuille, string[] entete, IList donnee)
        {
            createExcel(nomfichier, nomfeuille, entete, ReportingCdn.Fonctionnalite.DN, donnee);
        }

        public static void fromObjectToExcelFlexible(string outputPath, ClassMAPTable[] data)
        {
            if (data == null || data.Length == 0)
                return;
            FieldInfo[] fields = data[0].getFieldList();
            XSSFWorkbook xSSFWorkbook = new XSSFWorkbook();
            ISheet sheet = xSSFWorkbook.CreateSheet("Export");
            IRow headerRow = sheet.CreateRow(0);
            int col = 0;
            foreach (FieldInfo field in fields)
            {
                ICell cell = headerRow.CreateCell(col++);
                cell.SetCellValue(field.getName());
            }
            SimpleDateFormat sdf = new SimpleDateFormat("dd/MM/yyyy");
            int i;
            for (i = 0; i < data.Length; i++)
            {
                object obj = data[i];
                IRow row = sheet.CreateRow(i + 1);
                col = 0;
                foreach (FieldInfo field in fields)
                {
                    field.setAccessible(true);
                    object value = field.get(obj);
                    ICell cell = row.CreateCell(col++);
                    if (value == null)
                    {
                        cell.SetCellValue("");
                    }
                    else if (value is string)
                    {
                        cell.SetCellValue((string)value);
                    }
                    else if (JNumbers.isNumber(value))
                    {
                        cell.SetCellValue(JNumbers.doubleValue(value));
                    }
                    else if (value is JDate)
                    {
                        string formatted = sdf.format((JDate)value);
                        cell.SetCellValue(formatted);
                    }
                    else
                    {
                        cell.SetCellValue(JString.valueOf(value));
                    }
                }
            }
            for (i = 0; i < fields.Length; i++)
            {
                sheet.AutoSizeColumn(i);
            }
            using (FileStream @out = new FileStream(outputPath, FileMode.Create))
            {
                xSSFWorkbook.Write(@out, false);
            }
        }

        public bool deleteDirectory(JFile path)
        {
            bool resultat = true;
            if (path.exists())
            {
                JFile[] files = path.listFiles();
                for (int i = 0; i < files.Length; i++)
                {
                    if (files[i].isDirectory())
                    {
                        resultat &= deleteDirectory(files[i]);
                    }
                    else
                    {
                        resultat &= files[i].delete();
                    }
                }
            }
            return resultat;
        }

        public void addrowonexcel(string fichier, XSSFRow rowtoadd)
        {
            try
            {
                JFile file = new JFile(chemin + fichier);
                FileStream fIP = new FileStream(file.getPath(), FileMode.Open, FileAccess.Read);
                XSSFWorkbook workbook = new XSSFWorkbook(fIP);
                XSSFSheet spreadsheet = (XSSFSheet)workbook.GetSheetAt(0);
                IEnumerator rowIterator = spreadsheet.GetRowEnumerator();
                int id = 0;
                while (rowIterator.MoveNext())
                {
                    row = (XSSFRow)rowIterator.Current;
                    id++;
                }
                row = (XSSFRow)spreadsheet.CreateRow(id);
                int cellid = 0;
                foreach (ICell cell in rowtoadd.Cells)
                {
                    XSSFCell xSSFCell = (XSSFCell)row.CreateCell(cellid++);
                    // switch Java sans break : le cas 0 (numerique) continue dans le cas 1 (texte)
                    switch ((int)cell.CellType)
                    {
                        case 0:
                            xSSFCell.SetCellValue(cell.NumericCellValue);
                            goto case 1;
                        case 1:
                            xSSFCell.SetCellValue(cell.StringCellValue);
                            break;
                    }
                }
                FileStream @out = new FileStream(new JFile(chemin + fichier).getPath(), FileMode.Create);
                workbook.Write(@out, false);
            }
            catch (System.IO.FileNotFoundException e)
            {
                e.printStackTrace();
                throw;
            }
        }
    }
}

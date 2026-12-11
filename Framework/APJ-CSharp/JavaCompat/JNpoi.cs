using System;
using System.IO;
using NPOI.SS.UserModel;

namespace JavaCompat
{
    /// <summary>
    /// Methodes Apache POI (noms Java) sur les interfaces NPOI. Les types de cellule POI 3.x
    /// (0 numerique, 1 texte, 2 formule, 3 vide, 4 booleen, 5 erreur) ont les memes valeurs que CellType NPOI.
    /// </summary>
    public static class JNpoiExtensions
    {
        // ---- Workbook ----
        public static ISheet createSheet(this IWorkbook w) { return w.CreateSheet(); }
        public static ISheet createSheet(this IWorkbook w, string nom) { return w.CreateSheet(nom); }
        public static ISheet getSheetAt(this IWorkbook w, int i) { return w.GetSheetAt(i); }
        public static ISheet getSheet(this IWorkbook w, string nom) { return w.GetSheet(nom); }
        public static int getNumberOfSheets(this IWorkbook w) { return w.NumberOfSheets; }
        public static ICellStyle createCellStyle(this IWorkbook w) { return w.CreateCellStyle(); }
        public static IFont createFont(this IWorkbook w) { return w.CreateFont(); }
        public static IDataFormat createDataFormat(this IWorkbook w) { return w.CreateDataFormat(); }
        public static void write(this IWorkbook w, Stream s) { w.Write(s, true); }
        public static void close(this IWorkbook w) { w.Close(); }

        // ---- Sheet ----
        public static IRow createRow(this ISheet s, int i) { return s.CreateRow(i); }
        public static IRow getRow(this ISheet s, int i) { return s.GetRow(i); }
        public static int getLastRowNum(this ISheet s) { return s.LastRowNum; }
        public static int getFirstRowNum(this ISheet s) { return s.FirstRowNum; }
        public static int getPhysicalNumberOfRows(this ISheet s) { return s.PhysicalNumberOfRows; }
        public static void autoSizeColumn(this ISheet s, int c) { s.AutoSizeColumn(c); }
        public static void setColumnWidth(this ISheet s, int c, int largeur) { s.SetColumnWidth(c, largeur); }
        public static int addMergedRegion(this ISheet s, NPOI.SS.Util.CellRangeAddress r) { return s.AddMergedRegion(r); }
        public static string getSheetName(this ISheet s) { return s.SheetName; }

        // ---- Row ----
        public static ICell createCell(this IRow r, int i) { return r.CreateCell(i); }
        public static ICell getCell(this IRow r, int i) { return r.GetCell(i); }
        public static short getLastCellNum(this IRow r) { return r.LastCellNum; }
        public static short getFirstCellNum(this IRow r) { return r.FirstCellNum; }
        public static int getPhysicalNumberOfCells(this IRow r) { return r.PhysicalNumberOfCells; }
        public static int getRowNum(this IRow r) { return r.RowNum; }

        // ---- Cell ----
        public static void setCellValue(this ICell c, string v) { c.SetCellValue(v); }
        public static void setCellValue(this ICell c, double v) { c.SetCellValue(v); }
        public static void setCellValue(this ICell c, bool v) { c.SetCellValue(v); }
        public static void setCellValue(this ICell c, DateTime v) { c.SetCellValue(v); }
        public static void setCellValue(this ICell c, JDate v) { if (v == null) c.SetCellValue((string)null); else c.SetCellValue(v.ToDateTime()); }
        public static void setCellValue(this ICell c, IRichTextString v) { c.SetCellValue(v); }
        public static void setCellStyle(this ICell c, ICellStyle s) { c.CellStyle = s; }
        public static ICellStyle getCellStyle(this ICell c) { return c.CellStyle; }
        public static int getCellType(this ICell c) { return (int)c.CellType; }
        public static void setCellType(this ICell c, int type) { c.SetCellType((CellType)type); }
        public static void setCellType(this ICell c, CellType type) { c.SetCellType(type); }
        public static string getStringCellValue(this ICell c) { return c.StringCellValue; }
        public static double getNumericCellValue(this ICell c) { return c.NumericCellValue; }
        public static bool getBooleanCellValue(this ICell c) { return c.BooleanCellValue; }
        public static string getCellFormula(this ICell c) { return c.CellFormula; }
        public static int getColumnIndex(this ICell c) { return c.ColumnIndex; }
        public static int getRowIndex(this ICell c) { return c.RowIndex; }
        public static JDate getDateCellValue(this ICell c) { DateTime? d = c.DateCellValue; return d.HasValue ? new JDate(TimeZone.FromLocal(d.Value)) : null; }

        // ---- CellStyle ----
        public static void setFont(this ICellStyle s, IFont f) { s.SetFont(f); }
        public static void setBorderTop(this ICellStyle s, short b) { s.BorderTop = (BorderStyle)b; }
        public static void setBorderBottom(this ICellStyle s, short b) { s.BorderBottom = (BorderStyle)b; }
        public static void setBorderLeft(this ICellStyle s, short b) { s.BorderLeft = (BorderStyle)b; }
        public static void setBorderRight(this ICellStyle s, short b) { s.BorderRight = (BorderStyle)b; }
        public static void setBorderTop(this ICellStyle s, BorderStyle b) { s.BorderTop = b; }
        public static void setBorderBottom(this ICellStyle s, BorderStyle b) { s.BorderBottom = b; }
        public static void setBorderLeft(this ICellStyle s, BorderStyle b) { s.BorderLeft = b; }
        public static void setBorderRight(this ICellStyle s, BorderStyle b) { s.BorderRight = b; }
        public static void setAlignment(this ICellStyle s, short a) { s.Alignment = (HorizontalAlignment)a; }
        public static void setAlignment(this ICellStyle s, HorizontalAlignment a) { s.Alignment = a; }
        public static void setVerticalAlignment(this ICellStyle s, VerticalAlignment a) { s.VerticalAlignment = a; }
        public static void setWrapText(this ICellStyle s, bool b) { s.WrapText = b; }
        public static void setFillForegroundColor(this ICellStyle s, short c) { s.FillForegroundColor = c; }
        public static void setFillPattern(this ICellStyle s, FillPattern p) { s.FillPattern = p; }
        public static void setFillPattern(this ICellStyle s, short p) { s.FillPattern = (FillPattern)p; }
        public static void setDataFormat(this ICellStyle s, short f) { s.DataFormat = f; }

        // ---- Font ----
        /// <summary>POI 3 : setBoldweight(700) = gras.</summary>
        public static void setBoldweight(this IFont f, short poids) { f.IsBold = poids >= 700; }
        public static void setBold(this IFont f, bool b) { f.IsBold = b; }
        public static void setFontHeightInPoints(this IFont f, short h) { f.FontHeightInPoints = h; }
        public static void setFontName(this IFont f, string nom) { f.FontName = nom; }
        public static void setColor(this IFont f, short c) { f.Color = c; }
        public static void setItalic(this IFont f, bool b) { f.IsItalic = b; }

        // ---- DataFormat ----
        public static short getFormat(this IDataFormat d, string f) { return d.GetFormat(f); }
    }
}

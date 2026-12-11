using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using bean;
using JavaCompat;
using NPOI.SS.UserModel;
using user;

namespace utilitaire
{
    /// <summary>Apache POI remplace par NPOI (WorkbookFactory, ISheet, IRow, ICell).</summary>
    public class XlsImport
    {
        private static IWorkbook workbook;
        private static ISheet sheet;

        /// <summary>Cell.getDateCellValue() : java.util.Date (null si cellule vide).</summary>
        private static JDate getDateCellValue(ICell c)
        {
            DateTime? d = c.DateCellValue;
            return d.HasValue ? new JDate(JDate.MillisOf(d.Value)) : null;
        }

        public static void importerAvecId(string fileUrl, ClassMAPTable o)
        {
            Connection conn = null;
            try
            {
                conn = (new UtilDB()).GetConn();
                workbook = WorkbookFactory.Create(new JFile(fileUrl).getPath());
                sheet = workbook.GetSheetAt(0);
                int indice = 1;
                IRow row = sheet.GetRow(indice);
                while (row != null)
                {
                    int cellNumber = row.PhysicalNumberOfCells;
                    Champ[] listeChamps = ListeColonneTable.getFromListe(o, null);
                    if (cellNumber != listeChamps.Length - 1)
                    {
                        throw new Exception("erreur");
                    }
                    for (int co = 0; co < cellNumber; co++)
                    {
                        ICell c = row.GetCell(co);
                        if (listeChamps[co + 1].getTypeJava().equals("java.lang.String"))
                        {
                            string valeur = "";
                            try
                            {
                                valeur = c.StringCellValue;
                            }
                            catch (Exception)
                            {
                                try
                                {
                                    valeur = JString.valueOf((int)c.NumericCellValue);
                                }
                                catch (Exception)
                                {
                                    valeur = Utilitaire.format(getDateCellValue(c));
                                }
                            }
                            CGenUtil.setValChamp(o, listeChamps[co + 1].getNomClasse(), valeur);
                        }
                        else if (listeChamps[co + 1].getTypeJava().equals("int"))
                        {
                            CGenUtil.setValChamp(o, listeChamps[co + 1].getNomClasse(), (object)(int)c.NumericCellValue);
                        }
                        else if (listeChamps[co + 1].getTypeJava().equals("double"))
                        {
                            CGenUtil.setValChamp(o, listeChamps[co + 1].getNomClasse(), (object)c.NumericCellValue);
                        }
                        else if (listeChamps[co + 1].getTypeJava().equals("java.sql.Date"))
                        {
                            CGenUtil.setValChamp(o, listeChamps[co + 1].getNomClasse(), new Date(getDateCellValue(c).getTime()));
                        }
                    }
                    o.construirePK(conn);
                    o.insertToTable();
                    indice++;
                    row = sheet.GetRow(indice);
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur lors de l'import du fichier Excel");
            }
            finally
            {
                if (conn != null)
                {
                    conn.close();
                }
            }
        }

        public static void importerTous(string fileUrl, ClassMAPTable o)
        {
            try
            {
                workbook = WorkbookFactory.Create(new JFile(fileUrl).getPath());
                sheet = workbook.GetSheetAt(0);
                int indice = 1;
                IRow row = sheet.GetRow(indice);
                while (row != null)
                {
                    int cellNumber = row.PhysicalNumberOfCells;
                    Champ[] listeChamps = ListeColonneTable.getFromListe(o, null);
                    if (cellNumber != listeChamps.Length)
                    {
                        throw new Exception("erreur");
                    }
                    for (int co = 0; co < cellNumber; co++)
                    {
                        ICell c = row.GetCell(co);
                        if (listeChamps[co].getTypeJava().equals("java.lang.String"))
                        {
                            string valeur = "";
                            try
                            {
                                valeur = c.StringCellValue;
                            }
                            catch (Exception)
                            {
                                try
                                {
                                    valeur = JString.valueOf((int)c.NumericCellValue);
                                }
                                catch (Exception)
                                {
                                    valeur = Utilitaire.format(getDateCellValue(c));
                                }
                            }
                            CGenUtil.setValChamp(o, listeChamps[co].getNomClasse(), valeur);
                        }
                        else if (listeChamps[co].getTypeJava().equals("int"))
                        {
                            CGenUtil.setValChamp(o, listeChamps[co].getNomClasse(), (object)(int)c.NumericCellValue);
                        }
                        else if (listeChamps[co].getTypeJava().equals("double"))
                        {
                            CGenUtil.setValChamp(o, listeChamps[co].getNomClasse(), (object)c.NumericCellValue);
                        }
                        else if (listeChamps[co].getTypeJava().equals("java.sql.Date"))
                        {
                            CGenUtil.setValChamp(o, listeChamps[co].getNomClasse(), new Date(getDateCellValue(c).getTime()));
                        }
                    }
                    o.insertToTable();
                    indice++;
                    row = sheet.GetRow(indice);
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur lors de l'import du fichier Excel");
            }
        }

        public static void importerAvecId(string fileUrl, ClassMAPTable o, string sheetAt)
        {
            try
            {
                Connection conn = (new UtilDB()).GetConn();
                workbook = WorkbookFactory.Create(new JFile(fileUrl).getPath());
                sheet = workbook.GetSheet(sheetAt);
                int indice = 1;
                IRow row = sheet.GetRow(indice);
                while (row != null)
                {
                    int cellNumber = row.PhysicalNumberOfCells;
                    Champ[] listeChamps = ListeColonneTable.getFromListe(o, null);
                    if (cellNumber != listeChamps.Length - 1)
                    {
                        throw new Exception("erreur");
                    }
                    for (int co = 0; co < cellNumber; co++)
                    {
                        ICell c = row.GetCell(co);
                        if (listeChamps[co + 1].getTypeJava().equals("java.lang.String"))
                        {
                            string valeur = "";
                            try
                            {
                                valeur = c.StringCellValue;
                            }
                            catch (Exception)
                            {
                                try
                                {
                                    valeur = JString.valueOf((int)c.NumericCellValue);
                                }
                                catch (Exception)
                                {
                                    valeur = Utilitaire.format(getDateCellValue(c));
                                }
                            }
                            CGenUtil.setValChamp(o, listeChamps[co + 1].getNomClasse(), valeur);
                        }
                        else if (listeChamps[co + 1].getTypeJava().equals("int"))
                        {
                            CGenUtil.setValChamp(o, listeChamps[co + 1].getNomClasse(), (object)(int)c.NumericCellValue);
                        }
                        else if (listeChamps[co + 1].getTypeJava().equals("double"))
                        {
                            CGenUtil.setValChamp(o, listeChamps[co + 1].getNomClasse(), (object)c.NumericCellValue);
                        }
                        else if (listeChamps[co + 1].getTypeJava().equals("java.sql.Date"))
                        {
                            CGenUtil.setValChamp(o, listeChamps[co + 1].getNomClasse(), new Date(getDateCellValue(c).getTime()));
                        }
                    }
                    o.construirePK(conn);
                    o.insertToTable();
                    indice++;
                    row = sheet.GetRow(indice);
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur lors de l'import du fichier Excel");
            }
        }

        public static void importerTous(string fileUrl, ClassMAPTable o, string sheetAt)
        {
            try
            {
                workbook = WorkbookFactory.Create(new JFile(fileUrl).getPath());
                sheet = workbook.GetSheet(sheetAt);
                int indice = 1;
                IRow row = sheet.GetRow(indice);
                while (row != null)
                {
                    int cellNumber = row.PhysicalNumberOfCells;
                    Champ[] listeChamps = ListeColonneTable.getFromListe(o, null);
                    if (cellNumber != listeChamps.Length)
                    {
                        throw new Exception("erreur");
                    }
                    for (int co = 0; co < cellNumber; co++)
                    {
                        ICell c = row.GetCell(co);
                        if (listeChamps[co].getTypeJava().equals("java.lang.String"))
                        {
                            string valeur = "";
                            try
                            {
                                valeur = c.StringCellValue;
                            }
                            catch (Exception)
                            {
                                try
                                {
                                    valeur = JString.valueOf((int)c.NumericCellValue);
                                }
                                catch (Exception)
                                {
                                    valeur = Utilitaire.format(getDateCellValue(c));
                                }
                            }
                            CGenUtil.setValChamp(o, listeChamps[co].getNomClasse(), valeur);
                        }
                        else if (listeChamps[co].getTypeJava().equals("int"))
                        {
                            CGenUtil.setValChamp(o, listeChamps[co].getNomClasse(), (object)(int)c.NumericCellValue);
                        }
                        else if (listeChamps[co].getTypeJava().equals("double"))
                        {
                            CGenUtil.setValChamp(o, listeChamps[co].getNomClasse(), (object)c.NumericCellValue);
                        }
                        else if (listeChamps[co].getTypeJava().equals("java.sql.Date"))
                        {
                            CGenUtil.setValChamp(o, listeChamps[co].getNomClasse(), new Date(getDateCellValue(c).getTime()));
                        }
                    }
                    o.insertToTable();
                    indice++;
                    row = sheet.GetRow(indice);
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur lors de l'import du fichier Excel");
            }
        }

        private static bool isRowEmpty(IRow row)
        {
            if (row == null) return true;
            foreach (ICell cell in row)
            {
                if (cell != null)
                {
                    string value = (new DataFormatter()).FormatCellValue(cell).trim();
                    if (!value.isEmpty())
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public static ClassMAPTable[] toObjectFlexible(string fileUrl, ClassMAPTable o)
        {
            List<ClassMAPTable> ob = new List<ClassMAPTable>();
            FieldInfo[] fields = o.getFieldList();
            IWorkbook workbook = WorkbookFactory.Create(new JFile(fileUrl).getPath());
            ISheet sheet = workbook.GetSheetAt(0);
            IRow headerRow = sheet.GetRow(0);
            Dictionary<string, int?> columnIndexByFieldName = new Dictionary<string, int?>();
            for (int i = 0; i < headerRow.PhysicalNumberOfCells; i++)
            {
                ICell cell = headerRow.GetCell(i);
                if (cell != null)
                {
                    string header = cell.StringCellValue.trim();
                    columnIndexByFieldName.put(header.toLowerCase(), i);
                }
            }
            DataFormatter formatter = new DataFormatter();
            NumberFormat nf = NumberFormat.getInstance(Locale.FRANCE);
            for (int rowIndex = 1; rowIndex < sheet.LastRowNum; rowIndex++)
            {
                IRow row = sheet.GetRow(rowIndex);
                if (!isRowEmpty(row))
                {
                    ClassMAPTable obj = (ClassMAPTable)JClass.newInstance(o.GetType());
                    foreach (FieldInfo field in fields)
                    {
                        string fieldName = field.getName();
                        int? colIndex = columnIndexByFieldName.get(fieldName.toLowerCase());
                        if (colIndex != null)
                        {
                            ICell cell = row.GetCell(colIndex.Value);
                            if (cell != null)
                                try
                                {
                                    DataFormatter formatterr = new DataFormatter();
                                    string stringValue = formatterr.FormatCellValue(cell).trim();
                                    object finalValue = null;
                                    if (field.getType().Equals(typeof(string)))
                                    {
                                        finalValue = stringValue;
                                    }
                                    else if (field.getType().Equals(typeof(int)) || field.getType().Equals(typeof(int?)))
                                    {
                                        string cleaned = stringValue.replace(",", ".").replaceAll("[^0-9.-]", "").replace("-", "");
                                        finalValue = cleaned.isEmpty() ? null : (object)Integer.parseInt(cleaned.split("\\.")[0]);
                                    }
                                    else if (field.getType().Equals(typeof(double)) || field.getType().Equals(typeof(double?)))
                                    {
                                        string cleaned = stringValue.replace(",", ".").replaceAll("[^0-9.-]", "").replace("-", "");
                                        finalValue = cleaned.isEmpty() ? null : (object)JDouble.parseDouble(cleaned);
                                    }
                                    else if (field.getType().Equals(typeof(Date)))
                                    {
                                        if (!stringValue.isEmpty())
                                        {
                                            Date daty = Date.valueOf(stringValue);
                                            finalValue = daty;
                                        }
                                    }
                                    else
                                    {
                                        finalValue = stringValue;
                                    }
                                    if (finalValue != null)
                                    {
                                        CGenUtil.setValChamp(obj, field, finalValue);
                                    }
                                }
                                catch (Exception e)
                                {
                                    e.printStackTrace();
                                    throw new Exception("Error processing field: " + fieldName + " - " + e.getMessage());
                                }
                        }
                    }
                    ob.add(obj);
                }
            }
            return ob.toArray(new ClassMAPTable[0]);
        }

        public static ClassMAPTable[] toObject(string fileUrl, ClassMAPTable o)
        {
            ClassMAPTable[] rst = null;
            List<object> ob = new List<object>();
            Type c = JClass.forName(o.getClassName());
            FieldInfo[] champs = c.getDeclaredFields();
            workbook = WorkbookFactory.Create(new JFile(fileUrl).getPath());
            sheet = workbook.GetSheetAt(0);
            int indice = 1;
            IRow row = sheet.GetRow(indice);
            rst = new ClassMAPTable[sheet.PhysicalNumberOfRows - 1];
            int ind = 0;
            while (row != null)
            {
                object obj = c.newInstance();
                int cellNumber = row.PhysicalNumberOfCells;
                object value = null;
                if (cellNumber != champs.Length)
                {
                    throw new Exception("erreur import, colonnes non synchronisés");
                }
                for (int co = 0; co < champs.Length; co++)
                {
                    MethodInfo method = obj.GetType().getMethod("set" + Utilitaire.convertDebutMajuscule(champs[co].getName()), new Type[] { champs[co].getType() });
                    if (champs[co].getType().getName().contains("String"))
                    {
                        try
                        {
                            method.invoke(obj, new object[] { row.GetCell(co).StringCellValue });
                        }
                        catch (Exception)
                        {
                            try
                            {
                                method.invoke(obj, new object[] { JString.valueOf(row.GetCell(co).NumericCellValue) });
                            }
                            catch (Exception)
                            {
                                try
                                {
                                    method.invoke(obj, new object[] { JString.valueOf((int)row.GetCell(co).NumericCellValue) });
                                }
                                catch (Exception)
                                {
                                    method.invoke(obj, new object[] { JString.valueOf(getDateCellValue(row.GetCell(co))) });
                                }
                            }
                        }
                    }
                    else if (champs[co].getType().getName().contains("int"))
                    {
                        method.invoke(obj, new object[] { row.GetCell(co).NumericCellValue });
                    }
                    else if (champs[co].getType().getName().contains("double"))
                    {
                        method.invoke(obj, new object[] { row.GetCell(co).NumericCellValue });
                    }
                    else if (champs[co].getType().getName().contains("Date"))
                    {
                        method.invoke(obj, new object[] { new Date(getDateCellValue(row.GetCell(co)).getTime()) });
                    }
                }
                ob.add(obj);
                ind++;
                indice++;
                row = sheet.GetRow(indice);
            }
            // Java : (ClassMAPTable[]) ob.toArray() -- toArray() renvoie Object[], le cast echoue comme en Java
            rst = (ClassMAPTable[])(object)ob.toArray();
            return rst;
        }

        public static object[] toObject(Stream @is, ClassMAPTable o)
        {
            ClassMAPTable[] rst = null;
            List<object> ob = new List<object>();
            Type c = JClass.forName(o.getClassName());
            FieldInfo[] champs = c.getDeclaredFields();
            workbook = WorkbookFactory.Create(@is);
            sheet = workbook.GetSheetAt(0);
            int indice = 0;
            IRow row = sheet.GetRow(indice);
            rst = new ClassMAPTable[sheet.PhysicalNumberOfRows - 1];
            int ind = 0;
            while (row != null)
            {
                object obj = c.newInstance();
                int cellNumber = row.PhysicalNumberOfCells;
                object value = null;
                Console.WriteLine("CELL : " + cellNumber + " et CHAMPS : " + champs.Length);
                for (int co = 0; co < cellNumber; co++)
                {
                    MethodInfo method = obj.GetType().getMethod("set" + Utilitaire.convertDebutMajuscule(champs[co].getName()), new Type[] { champs[co].getType() });
                    Console.WriteLine("value : " + JString.valueOf(row.GetCell(co)));
                    if (champs[co].getType().getName().contains("String"))
                    {
                        try
                        {
                            method.invoke(obj, new object[] { row.GetCell(co).StringCellValue });
                        }
                        catch (Exception)
                        {
                            try
                            {
                                string stringToPut = JString.valueOf(row.GetCell(co).NumericCellValue);
                                if ((stringToPut.split(".")).Length > 1 && JDouble.valueOf(stringToPut.split(".")[1]) > 0.0D)
                                {
                                    method.invoke(obj, new object[] { JString.valueOf(row.GetCell(co).NumericCellValue) });
                                }
                                else
                                {
                                    method.invoke(obj, new object[] { JString.valueOf((int)row.GetCell(co).NumericCellValue) });
                                }
                            }
                            catch (Exception)
                            {
                                try
                                {
                                    method.invoke(obj, new object[] { JString.valueOf((int)row.GetCell(co).NumericCellValue) });
                                }
                                catch (Exception)
                                {
                                    method.invoke(obj, new object[] { JString.valueOf(getDateCellValue(row.GetCell(co))) });
                                }
                            }
                        }
                    }
                    else if (champs[co].getType().getName().contains("int"))
                    {
                        method.invoke(obj, new object[] { row.GetCell(co).NumericCellValue });
                    }
                    else if (champs[co].getType().getName().contains("double"))
                    {
                        try
                        {
                            if (row.GetCell(co).StringCellValue != null && !row.GetCell(co).StringCellValue.equals("") && row.GetCell(co).StringCellValue.contains("."))
                            {
                                string valeur = row.GetCell(co).StringCellValue;
                                if ("".equals(valeur))
                                {
                                    valeur = "0.0";
                                }
                                Console.WriteLine("valeur = " + valeur);
                                method.invoke(obj, new object[] { JDouble.valueOf(valeur) });
                            }
                        }
                        catch (Exception)
                        {
                            method.invoke(obj, new object[] { row.GetCell(co).NumericCellValue });
                        }
                    }
                    else if (champs[co].getType().getName().contains("Date"))
                    {
                        method.invoke(obj, new object[] { new Date(getDateCellValue(row.GetCell(co)).getTime()) });
                    }
                }
                ob.add(obj);
                ind++;
                indice++;
                row = sheet.GetRow(indice);
            }
            return ob.toArray();
        }

        public static object[] toObject(Stream @is, ClassMAPTable o, int ligneDebut)
        {
            ClassMAPTable[] rst = null;
            List<object> ob = new List<object>();
            Type c = JClass.forName(o.getClassName());
            FieldInfo[] champs = c.getDeclaredFields();
            workbook = WorkbookFactory.Create(@is);
            sheet = workbook.GetSheetAt(0);
            int indice = 0;
            IRow row = sheet.GetRow(indice);
            rst = new ClassMAPTable[sheet.PhysicalNumberOfRows - 1];
            int ind = 0;
            while (row != null)
            {
                object obj = c.newInstance();
                int cellNumber = row.PhysicalNumberOfCells;
                object value = null;
                if (cellNumber != champs.Length)
                {
                    throw new Exception("erreur import, colonnes non synchronisés");
                }
                for (int co = 0; co < champs.Length; co++)
                {
                    MethodInfo method = obj.GetType().getMethod("set" + Utilitaire.convertDebutMajuscule(champs[co].getName()), new Type[] { champs[co].getType() });
                    if (champs[co].getType().getName().contains("String"))
                    {
                        try
                        {
                            method.invoke(obj, new object[] { row.GetCell(co).StringCellValue });
                        }
                        catch (Exception)
                        {
                            try
                            {
                                method.invoke(obj, new object[] { JString.valueOf((int)row.GetCell(co).NumericCellValue) });
                            }
                            catch (Exception)
                            {
                                method.invoke(obj, new object[] { JString.valueOf(getDateCellValue(row.GetCell(co))) });
                            }
                        }
                    }
                    else if (champs[co].getType().getName().contains("nteger"))
                    {
                        method.invoke(obj, new object[] { row.GetCell(co).NumericCellValue });
                    }
                    else if (champs[co].getType().getName().contains("double"))
                    {
                        method.invoke(obj, new object[] { row.GetCell(co).NumericCellValue });
                    }
                    else if (champs[co].getType().getName().contains("Date"))
                    {
                        method.invoke(obj, new object[] { new Date(getDateCellValue(row.GetCell(co)).getTime()) });
                    }
                }
                ob.add(obj);
                ind++;
                indice++;
                row = sheet.GetRow(indice);
            }
            return ob.toArray();
        }

        public static ClassEtat[] importClassEtatUser(Stream @is, ClassEtat o)
        {
            ClassEtat[] rst = null;
            UserEJBBean u = new UserEJBBean();
            string user = u.getUser().getTuppleID();
            int etat = 1;
            List<ClassEtat> ob = new List<ClassEtat>();
            Type c = JClass.forName(o.getClassName());
            FieldInfo[] champs = c.getDeclaredFields();
            workbook = WorkbookFactory.Create(@is);
            sheet = workbook.GetSheetAt(0);
            int indice = 0;
            IRow row = sheet.GetRow(indice);
            rst = new ClassEtat[sheet.PhysicalNumberOfRows - 1];
            int ind = 0;
            while (row != null)
            {
                object obj = c.newInstance();
                int cellNumber = row.PhysicalNumberOfCells;
                object value = null;
                if (cellNumber != champs.Length || cellNumber + 2 != champs.Length)
                {
                    throw new Exception("erreur import, colonnes non synchronisés");
                }
                for (int co = 0; co < champs.Length; co++)
                {
                    if (champs[co].getName().compareToIgnoreCase("etat") != 0 && champs[co].getName().compareToIgnoreCase("iduser") != 0)
                    {
                        MethodInfo method = obj.GetType().getMethod("set" + Utilitaire.convertDebutMajuscule(champs[co].getName()), new Type[] { champs[co].getType() });
                        if (champs[co].getType().getName().contains("String"))
                        {
                            try
                            {
                                method.invoke(obj, new object[] { row.GetCell(co).StringCellValue });
                            }
                            catch (Exception)
                            {
                                try
                                {
                                    method.invoke(obj, new object[] { JString.valueOf((int)row.GetCell(co).NumericCellValue) });
                                }
                                catch (Exception)
                                {
                                    method.invoke(obj, new object[] { JString.valueOf(getDateCellValue(row.GetCell(co))) });
                                }
                            }
                        }
                        else if (champs[co].getType().getName().contains("Integer"))
                        {
                            method.invoke(obj, new object[] { row.GetCell(co).NumericCellValue });
                        }
                        else if (champs[co].getType().getName().contains("Double"))
                        {
                            method.invoke(obj, new object[] { row.GetCell(co).NumericCellValue });
                        }
                        else if (champs[co].getType().getName().contains("Date"))
                        {
                            method.invoke(obj, new object[] { new Date(getDateCellValue(row.GetCell(co)).getTime()) });
                        }
                    }
                }
                ClassEtat cEtat = (ClassEtat)obj;
                cEtat.setEtat(etat);
                cEtat.setIduser(user);
                ob.add(cEtat);
                ind++;
                indice++;
                row = sheet.GetRow(indice);
            }
            return rst;
        }

        public static object[] toObjectChamp(Stream @is, ClassMAPTable o)
        {
            ClassMAPTable[] rst = null;
            List<object> ob = new List<object>();
            Type c = JClass.forName(o.getClassName());
            workbook = WorkbookFactory.Create(@is);
            sheet = workbook.GetSheetAt(0);
            int indice = 1;
            IRow row = sheet.GetRow(indice);
            rst = new ClassMAPTable[sheet.PhysicalNumberOfRows - 1];
            int ind = 0;
            IRow tmp = sheet.GetRow(0);
            int dim = tmp.PhysicalNumberOfCells;
            string[] lsName = new string[dim];
            FieldInfo[] champs = new FieldInfo[dim];
            for (int i = 0; i < dim; i++)
            {
                Console.WriteLine("Champ ---->" + tmp.GetCell(i).StringCellValue);
                lsName[i] = tmp.GetCell(i).StringCellValue + "";
                champs[i] = c.getDeclaredField(tmp.GetCell(i).StringCellValue);
            }
            while (row != null)
            {
                Console.WriteLine("indice ------>" + indice);
                object obj = c.newInstance();
                object value = null;
                for (int co = 0; co < dim; co++)
                {
                    MethodInfo method = obj.GetType().getMethod("set" + Utilitaire.convertDebutMajuscule(champs[co].getName()), new Type[] { champs[co].getType() });
                    if (champs[co].getType().getName().contains("String"))
                    {
                        try
                        {
                            method.invoke(obj, new object[] { row.GetCell(co).StringCellValue });
                        }
                        catch (Exception)
                        {
                            try
                            {
                                method.invoke(obj, new object[] { JString.valueOf((int)row.GetCell(co).NumericCellValue) });
                            }
                            catch (Exception)
                            {
                                method.invoke(obj, new object[] { JString.valueOf(getDateCellValue(row.GetCell(co))) });
                            }
                        }
                    }
                    else if (champs[co].getType().getName().contains("nteger"))
                    {
                        method.invoke(obj, new object[] { row.GetCell(co).NumericCellValue });
                    }
                    else if (champs[co].getType().getName().contains("double"))
                    {
                        method.invoke(obj, new object[] { row.GetCell(co).NumericCellValue });
                    }
                    else if (champs[co].getType().getName().contains("Date"))
                    {
                        method.invoke(obj, new object[] { new Date(getDateCellValue(row.GetCell(co)).getTime()) });
                    }
                }
                ob.add(obj);
                ind++;
                indice++;
                row = sheet.GetRow(indice);
            }
            return ob.toArray();
        }

        public static object[] toObjectChampAnnonce(Stream @is, ClassMAPTable o)
        {
            ClassMAPTable[] rst = null;
            List<object> ob = new List<object>();
            Type c = JClass.forName(o.getClassName());
            workbook = WorkbookFactory.Create(@is);
            sheet = workbook.GetSheetAt(0);
            int indice = 1;
            IRow row = sheet.GetRow(indice);
            rst = new ClassMAPTable[sheet.PhysicalNumberOfRows - 1];
            int ind = 0;
            IRow tmp = sheet.GetRow(0);
            int dim = tmp.PhysicalNumberOfCells;
            string[] lsName = new string[dim];
            FieldInfo[] champs = new FieldInfo[dim];
            for (int i = 0; i < dim; i++)
            {
                lsName[i] = tmp.GetCell(i).StringCellValue + "";
                champs[i] = c.getDeclaredField(tmp.GetCell(i).StringCellValue);
            }
            while (row != null)
            {
                object obj = c.newInstance();
                object value = null;
                for (int co = 0; co < dim; co++)
                {
                    MethodInfo method = obj.GetType().getMethod("set" + Utilitaire.convertDebutMajuscule(champs[co].getName()), new Type[] { champs[co].getType() });
                    if (row.GetCell(co) != null && (int)row.GetCell(co).CellType != 3)
                    {
                        if (champs[co].getType().getName().contains("String"))
                        {
                            try
                            {
                                if (!row.GetCell(co).StringCellValue.isEmpty())
                                {
                                    method.invoke(obj, new object[] { row.GetCell(co).StringCellValue });
                                }
                                else
                                {
                                    Console.WriteLine(" stringgg : " + champs[co].getName());
                                }
                            }
                            catch (Exception)
                            {
                                try
                                {
                                    method.invoke(obj, new object[] { JString.valueOf((int)row.GetCell(co).NumericCellValue) });
                                }
                                catch (Exception)
                                {
                                    method.invoke(obj, new object[] { JString.valueOf(getDateCellValue(row.GetCell(co))) });
                                }
                            }
                        }
                        else if (champs[co].getType().getName().contains("nt"))
                        {
                            int val = 0;
                            if ((int)row.GetCell(co).CellType == 0) { val = (int)row.GetCell(co).NumericCellValue; }
                            else { val = Utilitaire.stringToInt(row.GetCell(co).StringCellValue); }
                            method.invoke(obj, new object[] { val });
                        }
                        else if (champs[co].getType().getName().contains("ouble"))
                        {
                            double val = 0.0D;
                            if ((int)row.GetCell(co).CellType == 0) { val = row.GetCell(co).NumericCellValue; }
                            else { val = Utilitaire.stringToDouble(row.GetCell(co).StringCellValue); }
                            method.invoke(obj, new object[] { val });
                        }
                        else if (champs[co].getType().getName().contains("ate"))
                        {
                            method.invoke(obj, new object[] { Utilitaire.stringDate(row.GetCell(co).StringCellValue) });
                        }
                    }
                }
                ob.add(obj);
                ind++;
                indice++;
                row = sheet.GetRow(indice);
            }
            return ob.toArray();
        }

        public static object[] toObject2(Stream @is, ClassMAPTable o)
        {
            ClassMAPTable[] rst = null;
            List<object> ob = new List<object>();
            Type c = JClass.forName(o.getClassName());
            FieldInfo[] champs = c.getDeclaredFields();
            workbook = WorkbookFactory.Create(@is);
            sheet = workbook.GetSheetAt(0);
            int indice = 0;
            IRow row = sheet.GetRow(indice);
            rst = new ClassMAPTable[sheet.PhysicalNumberOfRows - 1];
            int ind = 1;
            indice++;
            row = sheet.GetRow(indice);
            while (row != null)
            {
                object obj = c.newInstance();
                int cellNumber = row.PhysicalNumberOfCells;
                object value = null;
                int nbRowInvalid = 0; int co;
                for (co = 0; co < cellNumber; co++)
                {
                    if (row.GetCell(co) == null || (int)row.GetCell(co).CellType == 3 || row.GetCell(co).ToString().trim().compareTo("") == 0)
                    {
                        nbRowInvalid++;
                    }
                }
                if (nbRowInvalid >= cellNumber)
                {
                    break;
                }
                for (co = 0; co < champs.Length; co++)
                {
                    Console.WriteLine("------------------" + co);
                    MethodInfo method = obj.GetType().getMethod("set" + Utilitaire.convertDebutMajuscule(champs[co].getName()), new Type[] { champs[co].getType() });
                    if (champs[co].getType().getName().contains("String"))
                    {
                        try
                        {
                            method.invoke(obj, new object[] { row.GetCell(co, MissingCellPolicy.CREATE_NULL_AS_BLANK).StringCellValue });
                        }
                        catch (Exception)
                        {
                            try
                            {
                                string stringToPut = JString.valueOf(row.GetCell(co).NumericCellValue);
                                if ((stringToPut.split(".")).Length > 1 && JDouble.valueOf(stringToPut.split(".")[1]) > 0.0D)
                                {
                                    method.invoke(obj, new object[] { JString.valueOf(row.GetCell(co).NumericCellValue) });
                                }
                                else
                                {
                                    method.invoke(obj, new object[] { JString.valueOf((int)row.GetCell(co).NumericCellValue) });
                                }
                            }
                            catch (Exception)
                            {
                                try
                                {
                                    method.invoke(obj, new object[] { JString.valueOf((int)row.GetCell(co).NumericCellValue) });
                                }
                                catch (Exception)
                                {
                                    method.invoke(obj, new object[] { JString.valueOf(getDateCellValue(row.GetCell(co))) });
                                }
                            }
                        }
                    }
                    else if (champs[co].getType().getName().contains("int"))
                    {
                        string valeur = row.GetCell(co).ToString();
                        method.invoke(obj, new object[] { (int)JDouble.parseDouble(valeur) });
                    }
                    else if (champs[co].getType().getName().contains("double"))
                    {
                        try
                        {
                            if (row.GetCell(co).StringCellValue != null && !row.GetCell(co).StringCellValue.equals("") && row.GetCell(co).StringCellValue.contains("."))
                            {
                                string valeur = row.GetCell(co).StringCellValue;
                                if ("".equals(valeur)) valeur = "0.0";
                                Console.WriteLine("valeur = " + valeur);
                                method.invoke(obj, new object[] { JDouble.valueOf(valeur) });
                            }
                        }
                        catch (Exception)
                        {
                            method.invoke(obj, new object[] { row.GetCell(co).NumericCellValue });
                        }
                    }
                    else if (champs[co].getType().getName().contains("Date"))
                    {
                        SimpleDateFormat format = new SimpleDateFormat("dd/MM/yyyy");
                        if ((int)row.GetCell(co).CellType == 0)
                        {
                            format = new SimpleDateFormat("MM/dd/yy");
                        }
                        DataFormatter formatter = new DataFormatter();
                        string dateString = formatter.FormatCellValue(row.GetCell(co));
                        JDate parsed = format.parse(dateString);
                        Date sql = new Date(parsed.getTime());
                        method.invoke(obj, new object[] { sql });
                    }
                }
                ob.add(obj);
                ind++;
                indice++;
                row = sheet.GetRow(indice);
            }
            return ob.toArray();
        }

        public static object[] genToObject(Stream @is, ClassMAPTable o)
        {
            List<object> ob = new List<object>();
            Type c = JClass.forName(o.getClassName());
            FieldInfo[] champs = c.getDeclaredFields();
            workbook = WorkbookFactory.Create(@is);
            sheet = workbook.GetSheetAt(0);
            int indice = 1;
            IRow row = sheet.GetRow(indice);
            int ind = 0;
            while (row != null)
            {
                object obj = c.newInstance();
                int cellNumber = row.PhysicalNumberOfCells;
                object value = null;
                if (cellNumber != champs.Length)
                {
                    if (ind == 0)
                    {
                        throw new Exception("erreur import, colonnes non synchronises");
                    }
                    ind++;
                    indice++;
                    row = sheet.GetRow(indice);
                    continue;
                }
                for (int co = 0; co < champs.Length; co++)
                {
                    MethodInfo method = obj.GetType().getMethod("set" + Utilitaire.convertDebutMajuscule(champs[co].getName()), new Type[] { champs[co].getType() });
                    if (champs[co].getType().getSimpleName().contains("String"))
                    {
                        method.invoke(obj, new object[] { row.GetCell(co).StringCellValue });
                    }
                    else if (champs[co].getType().getSimpleName().compareToIgnoreCase("int") == 0)
                    {
                        method.invoke(obj, new object[] { (int)row.GetCell(co).NumericCellValue });
                    }
                    else if (champs[co].getType().getSimpleName().contains("double"))
                    {
                        method.invoke(obj, new object[] { row.GetCell(co).NumericCellValue });
                    }
                    else if (champs[co].getType().getSimpleName().contains("Date"))
                    {
                        method.invoke(obj, new object[] { new Date(getDateCellValue(row.GetCell(co)).getTime()) });
                    }
                }
                ob.add(obj);
                ind++;
                indice++;
                row = sheet.GetRow(indice);
            }
            Console.WriteLine("indice = " + indice);
            return ob.toArray();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Reflection;
using JavaCompat;
using NPOI.OpenXml4Net.OPC;
using NPOI.XWPF.UserModel;

namespace utilitaire
{
    /// <summary>Apache POI XWPF remplace par NPOI XWPF (meme modele objet).</summary>
    public class WordUtil
    {
        public void generateWordByTemplateTableTable(string docSource, object[] o, string docName, HttpServletResponse response)
        {
            XWPFDocument doc = new XWPFDocument(OPCPackage.Open(docSource));
            for (int i = 0; i < o.Length; i++)
            {
                generateWordByTemplateTable(doc, o[i]);
            }
            response.setContentType("text/plain");
            response.setContentType("application/ms-word");
            response.setHeader("Content-disposition", "attachment;fileName=" + docName + ".docx");
            ServletOutputStream servletOutputStream = response.getOutputStream();
            doc.Write(servletOutputStream);
            servletOutputStream.close();
        }

        public void generateWordByTemplate(XWPFDocument doc, object o, string docName)
        {
            string[] listColonne = Utilitaire.getNomColonne(o);
            string[] listColonneUpper = toUpperFirst(listColonne);
            foreach (XWPFParagraph p in doc.Paragraphs)
            {
                IList<XWPFRun> runs = p.Runs;
                if (runs != null)
                {
                    foreach (XWPFRun r in runs)
                    {
                        string text = r.GetText(0);
                        for (int i = 0; i < listColonne.Length; i++)
                        {
                            if (text.contains(listColonne[i]))
                            {
                                MethodInfo methodGet = getMethodObject(o, listColonneUpper[i], "get");
                                text = text.replace(listColonne[i], (string)JClass.invoke(methodGet, o, null));
                                r.SetText(text);
                            }
                        }
                    }
                }
            }
        }

        public void generateWordByTemplateTable(XWPFDocument doc, object o)
        {
            string[] listColonne = Utilitaire.getNomColonne(o);
            string[] listColonneUpper = toUpperFirst(listColonne);
            foreach (XWPFTable tbl in doc.Tables)
            {
                foreach (XWPFTableRow row in tbl.Rows)
                {
                    foreach (XWPFTableCell cell in row.GetTableCells())
                    {
                        foreach (XWPFParagraph p in cell.Paragraphs)
                        {
                            foreach (XWPFRun r in p.Runs)
                            {
                                string text = r.GetText(0);
                                for (int i = 0; i < listColonne.Length; i++)
                                {
                                    if (text.contains(listColonne[i]))
                                    {
                                        MethodInfo methodGet = getMethodObject(o, listColonneUpper[i], "get");
                                        text = text.replace(listColonne[i], JString.valueOf(JClass.invoke(methodGet, o, null)));
                                        r.SetText(text, 0);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public string[] toUpperFirst(string[] list)
        {
            string[] listUpper = new string[list.Length];
            for (int i = 0; i < list.Length; i++)
            {
                char[] separe = list[i].toCharArray();
                string up = list[i].toUpperCase();
                char[] upper = up.toCharArray();
                separe[0] = upper[0];
                listUpper[i] = new string(separe);
            }
            return listUpper;
        }

        public MethodInfo getMethodObject(object o, string attribut, string fonction)
        {
            try
            {
                MethodInfo[] listeMethods = o.GetType().getMethods();
                int nb = listeMethods.Length;
                for (int a = 0; a < nb; a++)
                {
                    if (listeMethods[a].getName().equals(fonction + attribut))
                    {
                        return listeMethods[a];
                    }
                }
                return null;
            }
            catch (Exception e)
            {
                throw new Exception("Erreur dans WordUtil getMethodObject :" + e.getMessage());
            }
        }
    }
}

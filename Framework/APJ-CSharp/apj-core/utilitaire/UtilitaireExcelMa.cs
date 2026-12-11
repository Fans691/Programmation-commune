using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using JavaCompat;

namespace utilitaire
{
    public class UtilitaireExcelMa
    {
        // caracteres speciaux retires des cellules (le .class contenait "Â°" / "Â¨" : encodage corrige)
        public static string[] caractereSpeciaux = new string[] { "°", "^", "¨" };

        public static string[] getAllStringBetween(string s, string start, string end)
        {
            try
            {
                List<string> ret = new List<string>();
                string[] ret1 = null;
                string pattern1 = start;
                string pattern2 = end;
                string text = s.trim();
                Console.WriteLine("avant____" + text);
                text = text.replace("\n", "").trim();
                text = text.replace("\t", "").trim();
                Regex p = JRegex.Get(Regex.Escape(pattern1) + "(.*?)" + Regex.Escape(pattern2));
                foreach (Match m in p.Matches(text))
                {
                    ret.add(m.Groups[1].Value);
                }
                ret1 = new string[ret.size()];
                for (int i = 0; i < ret.size(); i++)
                {
                    Console.WriteLine("ret.get(i) = " + (string)ret.get(i));
                    ret1[i] = ret.get(i);
                }
                return ret1;
            }
            catch (Exception exc)
            {
                exc.printStackTrace();
                return null;
            }
        }

        public static string convertirEnTete(string html, string aChercher)
        {
            html = html.substring(html.indexOf("<" + aChercher) + 1);
            string ret = html.substring(html.indexOf(">") + 1);
            ret = "<" + aChercher + ">" + ret.substring(0, ret.indexOf("</" + aChercher + ">")) + "</" + aChercher + ">";
            return ret;
        }

        public static List<string> getAllStringBetweenToArray(string s, string start, string end)
        {
            List<string> ret = new List<string>();
            string[] ret1 = null;
            string pattern1 = start;
            string pattern2 = end;
            string text = s.replace("\t", "").replace("\n", "");
            Regex p = JRegex.Get(Regex.Escape(pattern1) + "(.*?)" + Regex.Escape(pattern2));
            foreach (Match m in p.Matches(text))
            {
                ret.add(m.Groups[1].Value);
            }
            return ret;
        }

        public static List<IList> convertHTMLTableIntoArrayList(string html)
        {
            try
            {
                if (html == null || html.compareTo("") == 0)
                {
                    return null;
                }
                html = convertirEnTete(html, "table");
                List<string> ret = new List<string>();
                List<IList> retFinal = new List<IList>();
                string headerStr = "";
                if (html.contains("thead"))
                {
                    headerStr = convertirEnTete(html, "thead");
                    if (headerStr.contains("tr"))
                    {
                        headerStr = convertirEnTete(headerStr, "tr");
                    }
                    else
                    {
                        return retFinal;
                    }
                }
                else
                {
                    headerStr = "<tr>" + html.substring(html.indexOf("<tr"), html.indexOf("</tr>")) + "</tr>";
                }
                if (headerStr.length() > 0)
                {
                    ret.add(headerStr);
                }
                if (html.contains("tbody") || html.indexOf("tr") != html.lastIndexOf("tr"))
                {
                    if (html.contains("tbody"))
                    {
                        if (html.contains("thead"))
                        {
                            html = html.substring(html.indexOf("</thead>") + 8);
                        }
                        string tbody = convertirEnTete(html, "tbody");
                        while (tbody.indexOf("tr") != -1)
                        {
                            string tmp = convertirEnTete(tbody, "tr");
                            ret.add(tmp);
                            string tmpNouveau = tbody.substring(tbody.indexOf("</tr>") + 4);
                            tbody = tmpNouveau;
                        }
                    }
                    else
                    {
                        string tbody = convertirEnTete(html, "tbody");
                        tbody = html.substring(html.indexOf("</tr>") + 3);
                        while (tbody.indexOf("tr") != -1)
                        {
                            ret.add(convertirEnTete(tbody, "tr"));
                            tbody = tbody.substring(0, tbody.indexOf("</tr>"));
                        }
                    }
                }
                retFinal = convertTRToArray(ret);
                return retFinal;
            }
            catch (Exception exc)
            {
                exc.printStackTrace();
                return null;
            }
        }

        public static List<IList> convertTRToArray(List<string> tr)
        {
            try
            {
                List<IList> retFinal = new List<IList>();
                for (int i = 0; i < tr.size(); i++)
                {
                    string[] between = getAllStringBetween(tr.get(i), "<tr>", "</tr>");
                    string tmp = convertirEnTete(tr.get(i), "tr");
                    List<string> ret = new List<string>();
                    if (tmp.contains("<th"))
                    {
                        while (tmp.indexOf("th") != -1)
                        {
                            string tmp2 = convertirEnTete(tmp, "th");
                            foreach (string caractere in caractereSpeciaux)
                            {
                                if (caractere.length() > 1)
                                {
                                    tmp2 = Utilitaire.replaceChar(tmp2, JString.valueOf(caractere.charAt(1)), " ");
                                }
                            }
                            string valeur = getAllStringBetween(tmp2, "<th>", "</th>")[0];
                            if (valeur.length() > 0)
                            {
                                string[] temp = getAllStringBetween(valeur, ">", "</");
                                if (temp != null && temp.Length > 0)
                                {
                                    valeur = temp[0];
                                }
                            }
                            ret.add(valeur.replace("&nbsp;", " "));
                            string tmpNouveau = tmp.substring(tmp.indexOf("</th>") + 5);
                            tmp = tmpNouveau;
                        }
                    }
                    else
                    {
                        while (tmp.indexOf("<td") != -1)
                        {
                            string tmp2 = convertirEnTete(tmp, "td");
                            foreach (string caractere in caractereSpeciaux)
                            {
                                if (caractere.length() > 1)
                                {
                                    tmp2 = Utilitaire.replaceChar(tmp2, JString.valueOf(caractere.charAt(1)), " ");
                                }
                            }
                            byte[] utf8 = tmp2.getBytes("UTF-8");
                            // new String(bytes) : charset par defaut (UTF-8)
                            tmp2 = (Encoding.UTF8.GetString(utf8)).replace("\n", "").replace("\t", "");
                            if (!tmp2.endsWith("</td>"))
                            {
                                tmp2 = tmp2 + "</td>";
                            }
                            Console.WriteLine("tmp2 " + tmp2);
                            string valeur = getAllStringBetween(tmp2, "<td>", "</td>")[0];
                            if (valeur.length() > 0)
                            {
                                string[] temp = getAllStringBetween(valeur, ">", "</");
                                if (temp != null && temp.Length > 0)
                                {
                                    valeur = temp[0];
                                }
                            }
                            ret.add(valeur.replace("&nbsp;", " "));
                            string tmpNouveau = tmp.substring(tmp.indexOf("</td>") + 5);
                            tmp = tmpNouveau;
                        }
                    }
                    retFinal.add(ret);
                }
                return retFinal;
            }
            catch (Exception exc)
            {
                exc.printStackTrace();
                return null;
            }
        }
    }
}

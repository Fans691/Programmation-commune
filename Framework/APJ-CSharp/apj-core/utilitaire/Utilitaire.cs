using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using bean;
using configuration;
using JavaCompat;
using Calendar = JavaCompat.Calendar;
using GregorianCalendar = JavaCompat.GregorianCalendar;

namespace utilitaire
{
    public class Utilitaire : Parametre
    {
        private static readonly string FORMATTER_PATTERN = "dd/MM/yyyy";

        internal static readonly char[] listSeparator = new char[] { ' ', '-', '_', ',', '/', ';' };

        public static string genererChampReturnMultiple(string champRet, int numeroLigne)
        {
            string[] retTab = champRet.split(";");
            string retour = "";
            for (int i = 0; i < retTab.Length; i++)
            {
                retour = retour + retTab[i] + "_" + numeroLigne + ";";
            }
            return retour;
        }

        public static string heureCouranteHMSSansSeparateur()
        {
            Calendar a = Calendar.getInstance();
            string retour = null;
            retour = JString.valueOf(JString.valueOf(completerInt(2, a.get(11)))).concat("");
            retour = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(retour))))
                  .append(completerInt(2, a.get(12))).append("")));
            retour = JString.valueOf(JString.valueOf((new StringBuilder(
                    JString.valueOf(JString.valueOf(retour)))).append(completerInt(2, a.get(13)))));
            return retour;
        }

        public static int doubleToInt(string @string)
        {
            double d = JDouble.parseDouble(@string);
            int i = JCast.toInt(d);
            return i;
        }

        public static string[] formerTableauGroupe(string[] val)
        {
            string[] retour = null;
            List<string> r = new List<string>();
            for (int i = 0; i < val.Length; i++)
            {
                if (val[i] != null && val[i].compareToIgnoreCase("") != 0 && val[i].compareToIgnoreCase("-") != 0)
                {
                    r.add(val[i]);
                }
            }
            if (r.size() > 0)
            {
                retour = new string[r.size()];
                r.copyInto(retour);
            }
            return retour;
        }

        public static string getRangMoisLettre(int rangMois)
        {
            string[] r = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

            return r[rangMois - 1];
        }

        public static string findSeparator(string text)
        {
            string ret = " ";
            for (int i = 0; i < text.length(); i++)
            {
                if (isSeparator(text.charAt(i)))
                {
                    ret = text.charAt(i) + "";
                }
            }
            return ret;
        }

        public static bool isSeparator(char caractere)
        {
            for (int k = 0; k < listSeparator.Length; k++)
            {
                if (caractere == listSeparator[k])
                {
                    return true;
                }
            }
            return false;
        }

        public static int valeurCharEnChiffre(string caract)
        {
            string[] r = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", " ", "-", "\"" };

            for (int i = 0; i < r.Length; i++)
            {
                if (caract.compareToIgnoreCase(caract) == 0)
                {
                    return i + 1;
                }
            }
            return 30;
        }

        public static string getAnneeEnCours()
        {
            string daty = dateDuJour();
            string an = getAnnee(daty);
            return an;
        }

        public static string secondesToTime(int msecondes)
        {
            int secondes = 0;
            int minutes = 0;
            int heures = 0;

            secondes = msecondes % 60;
            msecondes /= 60;
            minutes = msecondes % 60;
            msecondes /= 60;
            heures = msecondes;
            return heures + ":" + minutes + ":" + secondes;
        }

        public static int timeToMillisecondes(string time)
        {
            int secondes = 0;
            int minutesMS = 0;
            int heuresMS = 0;

            int sec = 0;
            if (time != null || time.compareToIgnoreCase("") != 0)
            {
                string[] splt = time.split(":");
                if (splt.Length > 2)
                {
                    secondes = stringToInt(splt[2]);
                    minutesMS = stringToInt(splt[1]) * 60;
                    heuresMS = stringToInt(splt[0]) * 3600;
                }
                else
                {
                    minutesMS = stringToInt(splt[1]) * 60;
                    heuresMS = stringToInt(splt[0]) * 3600;
                }

                sec = secondes + minutesMS + heuresMS;
            }
            return sec;
        }

        public static int diffDeuxheures(string heuredebut, int seconde)
        {
            int result = 0;

            string[] debut = split(heuredebut, ":");

            int hmsd = stringToInt(debut[0]) * 3600;
            int mmsd = stringToInt(debut[1]) * 60;

            result = hmsd + mmsd + seconde;
            return result;
        }

        public static int diffDeuxheures(string heuredebut, string heurefin)
        {
            int result = 0;

            string[] debut = split(heuredebut, ":");
            string[] fin = split(heurefin, ":");
            int secondeDebut = 0;
            int secondeFin = 0;
            if (debut.Length > 2) secondeDebut = stringToInt(debut[2]);
            if (fin.Length > 2) secondeFin = stringToInt(fin[2]);

            int hmsd = stringToInt(debut[0]) * 3600;
            int mmsd = stringToInt(debut[1]) * 60;

            int hmsf = stringToInt(fin[0]) * 3600;
            int mmsf = stringToInt(fin[1]) * 60;

            result = hmsf + mmsf + secondeFin - hmsd + mmsd + secondeDebut;
            return result;
        }

        public static double dechiffrer(string caractere)
        {
            string var_car_act = "";

            double var_total = 0.0D;
            string temp = caractere.trim();
            int var_long = temp.length();

            for (int i = 0; i < var_long; i++)
            {
                var_car_act = temp.substring(i, i + 1);
                int var_val_act = valeurCharEnChiffre(var_car_act);
                int var_coeff = var_long - i;
                var_total += (var_coeff * var_val_act);
            }

            return var_total * var_long;
        }

        /// <summary>java.sql.Date -> java.util.Date</summary>
        public static JDate convertFromSQLDateToUtilDate(JDate sqlDate)
        {
            JDate javaDate = null;
            if (sqlDate != null)
            {
                javaDate = new JDate(sqlDate.getTime());
            }
            return javaDate;
        }

        public static string getLastDayOfDate(string daty)
        {
            string ret = "";
            try
            {
                Date dt = stringDate(daty);
                ret = getLastDayOfDate(dt);
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
            }
            return ret;
        }

        public static int getTrimestre(JDate d)
        {
            int month = d.getMonth();
            int reste = (month + 1) % 3;
            if (reste != 0)
            {
                return (month + 1) / 3 + 1;
            }
            if (reste == 0)
            {
                return (month + 1) / 3;
            }
            return 0;
        }

        public static string getDateFinAPartirTrimestre(int trimestre, int annee)
        {
            int mois = trimestre * 3;
            if (mois == 12)
            {
                return "31/" + mois + "/" + annee;
            }
            if (mois == 9)
            {
                return "30/" + mois + "/" + annee;
            }
            if (mois == 6)
            {
                return "30/" + mois + "/" + annee;
            }
            if (mois == 3)
            {
                return "31/" + mois + "/" + annee;
            }
            return "";
        }

        public static Date getLastDateInTrimestre(Date d)
        {
            if (d.after(stringDate("01/01/" + getAnnee(d))) && d.before(stringDate("31/03/" + getAnnee(d))))
            {
                d = stringDate("31/03/" + getAnnee(d));
            }
            if (d.after(stringDate("01/04/" + getAnnee(d))) && d.before(stringDate("30/06/" + getAnnee(d))))
            {
                d = stringDate("30/06/" + getAnnee(d));
            }
            if (d.after(stringDate("01/07/" + getAnnee(d))) && d.before(stringDate("30/09/" + getAnnee(d))))
            {
                d = stringDate("30/09/" + getAnnee(d));
            }
            if (d.after(stringDate("01/10/" + getAnnee(d))) && d.before(stringDate("31/12/" + getAnnee(d))))
            {
                d = stringDate("31/12/" + getAnnee(d));
            }
            return d;
        }

        public static string getTrimestreAnnee(JDate d, string separateur)
        {
            int trim = getTrimestre(d);
            int annee = getAnnee(d);
            return trim + separateur + annee;
        }

        public static string getLastDateInTrimestre(string trimAnnee, string separateur)
        {
            string[] g = split(trimAnnee, separateur);
            return getDateFinAPartirTrimestre(stringToInt(g[0]), stringToInt(g[1]));
        }

        public static string moisEtAnneeToDate2(int month, int year, string minOuMax)
        {
            Calendar calendar = Calendar.getInstance();
            calendar.set(year, month, 1);
            switch (minOuMax)
            {
                case "min":
                    calendar.set(5, calendar.getActualMinimum(5));
                    break;
                case "max":
                    calendar.set(5, calendar.getActualMaximum(5));
                    break;
            }
            JDate date = calendar.getTime();
            DateFormat DATE_FORMAT = new SimpleDateFormat("dd/MM/yyyy");
            return DATE_FORMAT.format(date);
        }

        public static int getLastJourInMonth(int year, int month, int day)
        {
            Calendar calendar = Calendar.getInstance();
            calendar.set(year, month, day);
            int maxDay = calendar.getActualMaximum(5);
            return maxDay;
        }

        public static int getLastJourInMonth(JDate d)
        {
            int year = d.getYear() + 1900;
            int month = d.getMonth();
            int day = d.getDate();
            return getLastJourInMonth(year, month, day);
        }

        public static int dayOfDate(JDate daty)
        {
            Calendar cal = Calendar.getInstance();
            cal.setTime(daty);
            int day = cal.get(7);

            return day;
        }

        public static string getJourDate(JDate daty)
        {
            Calendar cal = Calendar.getInstance();
            cal.setTime(daty);
            int day = cal.get(7);

            switch (day)
            {
                case 1:
                    return "Dimanche";
                case 2:
                    return "Lundi";
                case 3:
                    return "Mardi";
                case 4:
                    return "Mercredi";
                case 5:
                    return "Jeudi";
                case 6:
                    return "Vendredi";
                case 7:
                    return "Samedi";
            }
            return null;
        }

        public static string getLastDayOfDate(Date daty)
        {
            string ret = "";
            try
            {
                JDate dt = convertFromSQLDateToUtilDate(daty);

                Calendar calendar = Calendar.getInstance();
                calendar.setTime(dt);

                calendar.add(2, 1);
                calendar.set(5, 1);
                calendar.add(5, -1);
                JDate lastDayOfMonth = calendar.getTime();
                DateFormat sdf = new SimpleDateFormat("yyyy-MM-dd");

                return sdf.format(lastDayOfMonth);
            }
            catch (Exception ex)
            {
                ex.printStackTrace();

                return ret;
            }
        }

        public static Date getLastDayOfDateSQL(Date daty)
        {
            Date ret = null;
            try
            {
                JDate dt = convertFromSQLDateToUtilDate(daty);

                Calendar calendar = Calendar.getInstance();
                calendar.setTime(dt);

                calendar.add(2, 1);
                calendar.set(5, 1);
                calendar.add(5, -1);
                JDate lastDayOfMonth = calendar.getTime();
                ret = new Date(lastDayOfMonth.getTime());
                return ret;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();

                return ret;
            }
        }

        public static string decimalToHexa(double number)
        {
            int puissance = 1;
            string petit_hexa = "";

            while (number / Math.Pow(16.0D, puissance) >= 16.0D)
            {
                puissance++;
            }

            double nombre_dec1 = number;

            do
            {
                double temp = nombre_dec1 / Math.Pow(16.0D, puissance);
                string val_prov = JString.valueOf(temp);
                nombre_dec1 = number % Math.Pow(16.0D, puissance);

                if (val_prov.compareToIgnoreCase("10") == 0)
                {
                    val_prov = "A";
                }
                else if (val_prov.compareToIgnoreCase("11") == 0)
                {
                    val_prov = "B";
                }
                else if (val_prov.compareToIgnoreCase("12") == 0)
                {
                    val_prov = "C";
                }
                else if (val_prov.compareToIgnoreCase("13") == 0)
                {
                    val_prov = "D";
                }
                else if (val_prov.compareToIgnoreCase("14") == 0)
                {
                    val_prov = "E";
                }
                else
                {
                    val_prov = "F";
                }

                petit_hexa = petit_hexa + val_prov;
                --puissance;
            }
            while (puissance >= 0);

            return petit_hexa;
        }

        public static bool isStringNumeric(string str)
        {
            if (str == null || str.compareTo("") == 0)
            {
                return false;
            }
            NumberFormatInfo currentLocaleSymbols = Locale.Default.NumberFormat;
            char localeMinusSign = currentLocaleSymbols.NegativeSign[0];

            bool isDecimalSeparatorFound = false;
            char localeDecimalSeparator = currentLocaleSymbols.NumberDecimalSeparator[0];
            foreach (char c in str.substring(1).toCharArray())
            {
                if (!Character.isDigit(c))
                    if (c == localeDecimalSeparator && !isDecimalSeparatorFound && c != ' ')
                    {
                        isDecimalSeparatorFound = true;
                    }
                    else
                    {
                        return false;
                    }
            }
            return true;
        }

        public static string convertDatyFormtoRealDatyFormat(string daty)
        {
            if (daty == null || daty.compareToIgnoreCase("") == 0)
            {
                return "";
            }
            string[] tableau = new string[3];
            tableau = split(daty, "-");
            string result = "";
            if (tableau.Length == 3)
            {
                result = tableau[2] + "/" + tableau[1] + "/" + tableau[0];
            }
            return result;
        }

        public static string[] ajouterTableauString(string[] s1, string[] s2)
        {
            string[] retour = new string[s1.Length + s2.Length];
            int i = 0;
            for (i = 0; i < s1.Length; i++)
            {
                retour[i] = s1[i];
            }
            for (int j = 0; j < s2.Length; j++)
            {
                retour[i + j] = s2[j];
            }
            return retour;
        }

        public static string[] concatener(string[] t1, string[] t2)
        {
            int taille = t1.Length + t2.Length;
            string[] retour = new string[taille];
            for (int i = 0; i < t1.Length; i++)
            {
                retour[i] = t1[i];
            }
            for (int j = t1.Length; j < taille; j++)
            {
                retour[j] = t2[j - t1.Length];
            }
            return retour;
        }

        public static string getGenre(string sexe)
        {
            if (sexe.compareTo("1") == 0)
            {
                return "Femme";
            }
            if (sexe.compareTo("0") == 0)
            {
                return "Homme";
            }
            return null;
        }

        public static string champNull(string nul)
        {
            if (nul == null)
                return "";
            if (nul.compareToIgnoreCase("null") == 0)
                return "";
            if (nul.compareToIgnoreCase("") == 0)
            {
                return "";
            }
            return nul;
        }

        public static string enleverNonChiffre(string s)
        {
            string listevalide = "-0123456789.";
            char[] lc = listevalide.toCharArray();
            string ch = "";
            int l = s.length();

            for (int i = 0; i < l; i++)
            {
                char c = s.charAt(i);
                for (int j = 0; j < lc.Length; j++)
                {
                    if (c == lc[j])
                    {
                        ch = ch + c;
                    }
                }
            }
            return ch;
        }

        public static string enleverEspace(string s)
        {
            StringBuilder resultat = new StringBuilder();

            if (!s.equalsIgnoreCase("-") || !s.isEmpty())
            {
                for (int i = 0; i < s.length(); i++)
                {
                    char c = s.charAt(i);

                    if (!Character.isWhitespace(c) && !Character.isSpaceChar(c))
                    {
                        resultat.append(c);
                    }
                }
            }
            return resultat.toString();
        }

        public static string replaceChar(string s)
        {
            s = s.replace('*', '%');
            s = s.replace(',', '%');
            return s;
        }

        public static string replaceChar(string text, string toReplace, string substitute)
        {
            string ret = text.replace(toReplace.charAt(0), substitute.charAt(0));
            return ret;
        }

        public static string diffDeuxheures(string[] heured, string[] heuref)
        {
            int minutes, hours;
            string h, mn, result = "";

            if (stringToInt(heured[1]) > stringToInt(heuref[1]))
            {
                minutes = stringToInt(heured[1]) - stringToInt(heuref[1]);
                hours = stringToInt(heuref[0]) - stringToInt(heured[0]) - 1;
            }
            else
            {
                minutes = stringToInt(heuref[1]) - stringToInt(heured[1]);
                hours = stringToInt(heuref[0]) - stringToInt(heured[0]);
            }
            if (hours < 10)
            {
                h = "0" + hours;
            }
            else
            {
                h = "" + hours;
            }
            if (minutes < 10)
            {
                mn = "0" + minutes;
            }
            else
            {
                mn = "" + minutes;
            }
            result = "" + h + ":" + mn + "";
            return result;
        }

        public static string sommeHeures(string[] heure)
        {
            string result = "";
            int sommeh = 0;
            int sommemn = 0;

            string hours = "";
            string mn = "";
            for (int i = 0; i < heure.Length; i++)
            {
                string[] g = split(heure[i], ":");
                sommeh += stringToInt(g[0]);
                sommemn += stringToInt(g[1]);
            }
            int x = sommemn / 60;
            if (x > 0)
            {
                sommeh += x;
                sommemn %= 60;
            }
            if (sommeh < 10)
            {
                hours = "0" + sommeh;
            }
            else
            {
                hours = "" + sommeh;
            }
            if (sommemn < 10)
            {
                mn = "0" + sommemn;
            }
            else
            {
                mn = "" + sommemn;
            }
            result = "" + hours + ":" + mn + "";
            return result;
        }

        public static string getDebutAnnee(string annee)
        {
            return "01/01/" + annee;
        }

        public static string[] split(string mot, string sep)
        {
            StringTokenizer tokenizer = new StringTokenizer(mot, sep);
            List<string> v = new List<string>();
            while (tokenizer.hasMoreTokens())
            {
                v.add(tokenizer.nextToken());
            }
            string[] retour = new string[v.size()];
            v.copyInto(retour);
            return retour;
        }

        public static string getFinAnnee(string annee)
        {
            return "31/12/" + annee;
        }

        public static string[] getDebutFinAnnee()
        {
            Parametre.getParametre();
            string[] retour = new string[2];
            retour[0] = getDebutAnnee(JString.valueOf(getAneeEnCours()));
            retour[1] = getFinAnnee(JString.valueOf(getAneeEnCours()));
            return retour;
        }

        public static ClassMAPTable extraire(ClassMAPTable[] c, int numCol, string val)
        {
            try
            {
                for (int i = 0; i < c.Length; i++)
                {
                    string valeur = JString.valueOf(c[i].getValField(c[i].getFieldList()[numCol]));
                    if (valeur.compareToIgnoreCase(val) == 0)
                    {
                        return c[i];
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();

                return null;
            }
        }

        public static string[] remplacerNullParBlanc(string[] val, string remplacant)
        {
            for (int i = 0; i < val.Length; i++)
            {
                if (val[i] == null)
                {
                    val[i] = remplacant;
                }
            }
            return val;
        }

        public static ClassMAPTable extraire(List<ClassMAPTable> v, int numCol, string val)
        {
            try
            {
                for (int i = 0; i < v.size(); i++)
                {
                    ClassMAPTable c = v.elementAt(i);
                    string valeur = (string)c.getValField(c.getFieldList()[numCol]);
                    if (valeur.compareToIgnoreCase(val) == 0)
                    {
                        return c;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
            }
            return null;
        }

        public static ClassMAPTable extraireMultiple(List<ClassMAPTable> v, int numColVect, int[] numCol, string[] val)
        {
            try
            {
                for (int i = 0; i < v.size(); i++)
                {
                    ClassMAPTable c = v.elementAt(i);
                    int test = 1;
                    string[] valeurT = (string[])c.getValField(c.getFieldList()[numColVect]);
                    for (int j = 0; j < numCol.Length; j++)
                    {
                        string valeur = valeurT[j];
                        if (valeur.compareToIgnoreCase(val[j]) != 0)
                        {
                            test = 0;
                            break;
                        }
                    }
                    if (test == 1)
                    {
                        return c;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
            }
            return null;
        }

        public static int estIlDedans(ClassMAPTable[] c, int numCol, string val)
        {
            try
            {
                for (int i = 0; i < c.Length; i++)
                {
                    string valeur = (string)c[i].getValField(c[i].getFieldList()[numCol]);
                    if (valeur.compareToIgnoreCase(val) == 0)
                    {
                        return 1;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
            }
            return 0;
        }

        public static int estIlDedans(string test, string[] c)
        {
            try
            {
                if (c == null)
                {
                    return -1;
                }
                for (int i = 0; i < c.Length; i++)
                {
                    if (c[i].compareToIgnoreCase(test) == 0)
                    {
                        return i;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
            }
            return -1;
        }

        public static string convertDebutMajuscule(string autre)
        {
            char[] c = autre.toCharArray();
            c[0] = Character.toUpperCase(c[0]);
            return new string(c);
        }

        public static string[] getvalCol(string nomTable, string col)
        {
            UtilDB util = new UtilDB();
            Connection c = null;
            PreparedStatement cs = null;
            ResultSet rs = null;
            string[] retour = null;

            try
            {
                c = util.GetConn();
                cs = c.prepareStatement("select distinct(" + col + ") from " + nomTable);
                rs = cs.executeQuery();
                List<string> v = new List<string>();
                while (rs.next())
                {
                    v.add(rs.getString(1));
                }
                retour = new string[v.size()];
                v.copyInto(retour);
                return retour;
            }
            catch (SQLException e)
            {
                e.printStackTrace();
                return null;
            }
            finally
            {
                try
                {
                    if (c != null)
                    {
                        c.close();
                    }
                    if (cs != null)
                    {
                        cs.close();
                    }
                    if (rs != null)
                    {
                        rs.close();
                    }
                    util.close_connection();
                }
                catch (SQLException) { }
            }
        }

        public static int[] getBornePage(int page, object[] list)
        {
            int[] ret = new int[2];
            ret[0] = (page - 1) * Parametre.getNbParPage();
            if (ret[0] + Parametre.getNbParPage() - 1 < list.Length)
            {
                ret[1] = ret[0] + Parametre.getNbParPage();
            }
            else
            {
                ret[1] = list.Length;
            }
            return ret;
        }

        public static int[] getBornePage(string page, object[] list)
        {
            return getBornePage(stringToInt(page), list);
        }

        public static int calculNbPage(double tailleObjet)
        {
            int ret = 0;
            double d = tailleObjet;
            ret = JCast.toInt(d) / Parametre.getNbParPage();
            if (JCast.toInt(d) % Parametre.getNbParPage() > 0)
            {
                ret++;
            }
            return ret;
        }

        public static int calculNbPage(double tailleObjet, int nbParPage)
        {
            int ret = 0;
            int nb = Parametre.getNbParPage();
            if (nbParPage > 0)
            {
                nb = nbParPage;
            }
            double d = tailleObjet;
            ret = JCast.toInt(d) / nb;
            if (JCast.toInt(d) % nb > 0)
            {
                ret++;
            }
            return ret;
        }

        public static int calculInitial(int i, int pageSize)
        {
            int initial = 0;
            if (i == 1)
            {
                initial = 0;
            }
            else
            {
                initial = pageSize * (i - 1);
            }
            return initial;
        }

        public static int calculNbPage(object[] list)
        {
            return calculNbPage(list.Length);
        }

        public static double calculSomme(string[] val)
        {
            double retour = 0.0D;
            for (int i = 0; i < val.Length; i++)
            {
                retour += stringToDouble(val[i]);
            }
            return retour;
        }

        public static double calculSomme(double[] val)
        {
            double retour = 0.0D;
            for (int i = 0; i < val.Length; i++)
            {
                retour += val[i];
            }
            return retour;
        }

        public static int stringToInt(string s)
        {
            if (s == null) return 0;
            try
            {
                double ger = JDouble.parseDouble(s);
                return JCast.toInt(ger);
            }
            catch (NumberFormatException)
            {
                int j = 0;

                return j;
            }
        }

        public static string remplacerNull(string valNull)
        {
            if (valNull == null || valNull.compareToIgnoreCase("null") == 0)
            {
                return "";
            }
            return valNull;
        }

        public static string remplacerUnderscore(string mot)
        {
            string nouveau = new string(mot.toCharArray());
            nouveau.replace('_', '-');
            return nouveau;
        }

        public static string remplaceMot(string valeur, string mot1, string mot2)
        {
            StringBuilder result = new StringBuilder();
            int startIdx = 0;
            int idxOld = 0;
            while ((idxOld = valeur.indexOf(mot1, startIdx)) >= 0)
            {
                result.append(valeur.substring(startIdx, idxOld));
                result.append(mot2);
                startIdx = idxOld + mot1.length();
            }
            result.append(valeur.substring(startIdx));
            return result.toString();
        }

        public static int getRang(char[] liste, char c)
        {
            for (int i = 0; i < liste.Length; i++)
            {
                if (Character.toLowerCase(liste[i]) == Character.toLowerCase(c))
                {
                    return i;
                }
            }
            return -1;
        }

        public static string coderPwd(string entree)
        {
            char[] listeMot = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };

            char[] chiffre = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
            char[] retr = new char[entree.length() + 1];
            retr[0] = listeMot[entree.length() % 5];
            char[] entr = entree.toCharArray();
            for (int i = 0; i < entr.Length; i++)
            {
                int rL = getRang(listeMot, entr[i]);
                int rC = getRang(chiffre, entr[i]);
                if (rL > -1)
                {
                    retr[i + 1] = listeMot[listeMot.Length - rL - i];
                }
                else if (rC > -1)
                {
                    retr[i + 1] = chiffre[chiffre.Length + rC - i];
                }
                else
                {
                    retr[i + 1] = entr[i];
                }
            }
            return new string(retr);
        }

        public static string decode(string entree)
        {
            char[] listeMot = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };

            char[] chiffre = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
            return null;
        }

        public static string getDebutmot(string mot)
        {
            string retour = "";
            char[] motChar = new char[mot.length()];
            motChar = mot.toCharArray();
            retour = retour.concat(JString.valueOf(motChar[0]));
            int i = 0;

            while (i < mot.length())
            {
                if (motChar[i] == ' ')
                {
                    retour = retour.concat(JString.valueOf(motChar[i + 1]));
                    break;
                }
                i++;
            }
            return retour.toUpperCase();
        }

        public static string getDebutmot(string mot, int nombre)
        {
            if (mot == null)
            {
                return "";
            }

            if (nombre >= mot.length())
            {
                return mot.toUpperCase();
            }

            string retour = "";
            if (nombre <= 0)
            {
                return retour;
            }

            char[] motChar = new char[mot.length()];
            motChar = mot.toCharArray();

            for (int n = 0; n < nombre; n++)
            {
                if (motChar[n] == ' ')
                {
                    retour = retour;
                }
                else
                {
                    retour = retour.concat(JString.valueOf(motChar[n]));
                }
            }
            return retour.toUpperCase();
        }

        public static string getDebutMots(string mot)
        {
            string retour = "";
            if (mot.compareTo("-") == 0)
            {
                return "NON";
            }
            int multiple = 0;
            int indice = 3;
            if (mot.length() < 3)
            {
                indice = 2;
            }
            char[] motChar = new char[mot.length()];
            motChar = mot.toCharArray();
            int i;
            for (i = 0; i < mot.length(); i++)
            {
                if (motChar[i] == ' ')
                {
                    multiple = 1;
                    break;
                }
            }
            if (multiple == 1)
            {
                retour = getDebutmot(mot);
            }
            else
            {
                for (i = 0; i < indice; i++)
                {
                    retour = retour.concat(JString.valueOf(motChar[i]));
                }
            }
            return retour.toUpperCase();
        }

        public static double getPvente(int pu, int marge)
        {
            return pu * (1.0D + marge / 100.0D);
        }

        public static float stringToFloat(string s)
        {
            try
            {
                float ger = JFloat.parseFloat(s);
                float f = ger;
                return f;
            }
            catch (NumberFormatException)
            {
                float f1 = 0.0F;

                return f1;
            }
        }

        public static string[] getBorneDatyMoisAnnee(string mois, string an)
        {
            string[] retour = new string[2];
            GregorianCalendar eD = new GregorianCalendar();
            GregorianCalendar eD2 = new GregorianCalendar();
            string moisF = completerInt(2, mois);
            retour[0] = "01/" + moisF + "/" + an;
            Date daty1 = string_date("dd/MM/yyyy", retour[0]);
            eD.setTime(daty1);
            eD2.setTime(daty1);
            eD2.add(5, 26);
            while (true)
            {
                eD2.add(5, 1);
                if (eD.get(2) != eD2.get(2))
                {
                    eD2.add(5, -1);
                    retour[1] = JString.valueOf(JString.valueOf(completerInt(2, eD2.get(5)))).concat("/");
                    retour[1] = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(retour[1]))))
                          .append(completerInt(2, eD2.get(2) + 1)).append("/")));
                    retour[1] = JString.valueOf(retour[1]) + JString.valueOf(completerInt(4, eD2.get(1)));
                    return retour;
                }
            }
        }

        public static int getAneeEnCours()
        {
            Calendar a = Calendar.getInstance();
            return a.get(1);
        }

        public static int compterCar(string lettre, char c)
        {
            char[] mot = lettre.toCharArray();
            int nb = 0;
            for (int i = 0; i < mot.Length; i++)
            {
                if (mot[i] == c)
                {
                    nb++;
                }
            }
            return nb;
        }

        public static string[] split(string lettre, char sep)
        {
            List<string> v = new List<string>();
            char[] mot = lettre.toCharArray();
            char[] part = new char[mot.Length];
            int indicePart = 0;
            for (int i = 0; i < mot.Length; i++)
            {
                if (mot[i] == sep)
                {
                    indicePart = 0;
                    v.add(JString.valueOf(part).trim());
                    part = new char[mot.Length];
                }
                else
                {
                    part[indicePart] = mot[i];
                    indicePart++;
                }
                if (i == mot.Length - 1)
                {
                    v.add(JString.valueOf(part).trim());
                }
            }
            string[] retour = new string[v.size()];
            v.copyInto(retour);
            return retour;
        }

        public static bool estIlDedans(char[] liste, char car)
        {
            for (int i = 0; i < liste.Length; i++)
            {
                if (liste[i] == car)
                {
                    return true;
                }
            }
            return false;
        }

        public static string[] splitMultiple(string lettre)
        {
            return split(lettre, listSeparator);
        }

        public static string[] split(string lettre, char[] sep)
        {
            List<string> v = new List<string>();
            char[] mot = lettre.toCharArray();
            char[] part = new char[100];
            int indicePart = 0;
            for (int i = 0; i < mot.Length; i++)
            {
                if (estIlDedans(sep, mot[i]))
                {
                    indicePart = 0;
                    v.add(JString.valueOf(part).trim());
                    part = new char[100];
                }
                else
                {
                    part[indicePart] = mot[i];
                    indicePart++;
                }
                if (i == mot.Length - 1)
                {
                    v.add(JString.valueOf(part).trim());
                }
            }
            string[] retour = new string[v.size()];
            v.copyInto(retour);
            return retour;
        }

        public static string getAnnee(string daty)
        {
            return split(daty, "/")[2];
        }

        public static string getAnnee(string daty, string separateur)
        {
            return split(daty, separateur)[0];
        }

        public static int getAnnee(JDate daty)
        {
            GregorianCalendar eD = new GregorianCalendar();
            eD.setTime(daty);
            return eD.get(1);
        }

        public static int getMois(JDate daty)
        {
            GregorianCalendar eD = new GregorianCalendar();
            eD.setTime(daty);
            return eD.get(2) + 1;
        }

        public static string getMois(string daty)
        {
            return completerInt(2, split(daty, "/")[1]);
        }

        public static string getJour(string daty)
        {
            return completerInt(2, split(daty, "/")[0]);
        }

        public static int getMoisEnCours()
        {
            Calendar a = Calendar.getInstance();
            return a.get(2);
        }

        public static int getMoisEnCoursReel()
        {
            Calendar a = Calendar.getInstance();
            return a.get(2) + 1;
        }

        public static Timestamp transformer(Date d, string time)
        {
            string dateTimeString = d.ToString() + " " + time;
            SimpleDateFormat format = new SimpleDateFormat("yyyy-MM-dd HH:mm");
            JDate dt = format.parse(dateTimeString);
            return new Timestamp(dt.getTime());
        }

        public static double differenceEnHeure(Date d1, string time1, Date d2, string time2)
        {
            Timestamp ts1 = transformer(d1, time1);
            Timestamp ts2 = transformer(d2, time2);

            long diff = ts2.getTime() - ts1.getTime();

            double diffMinutes = (diff / 3600000L);
            return diffMinutes;
        }

        public static double differenceEnMinutes(Date d1, string time1, Date d2, string time2)
        {
            Timestamp ts1 = transformer(d1, time1);
            Timestamp ts2 = transformer(d2, time2);

            long diff = ts2.getTime() - ts1.getTime();

            double diffMinutes = (diff / 60000L);
            return diffMinutes;
        }

        public static int compareDaty(Date supe, Date infe)
        {
            GregorianCalendar eD = new GregorianCalendar();
            GregorianCalendar eD2 = new GregorianCalendar();
            Date sup = string_date("dd/MM/yyyy", formatterDaty(supe));
            Date inf = string_date("dd/MM/yyyy", formatterDaty(infe));
            eD.setTime(sup);
            eD2.setTime(inf);
            if (eD.getTime().getTime() > eD2.getTime().getTime())
            {
                return 1;
            }
            if (eD.getTime().getTime() < eD2.getTime().getTime())
            {
                return -1;
            }
            return 0;
        }

        public static int diffJourDaty(Date dMaxe, Date dMine)
        {
            GregorianCalendar eD = new GregorianCalendar();
            GregorianCalendar eD2 = new GregorianCalendar();
            Date dMax = string_date("dd/MM/yyyy", formatterDaty(dMaxe));
            Date dMin = string_date("dd/MM/yyyy", formatterDaty(dMine));
            eD.setTime(dMax);
            eD2.setTime(dMin);
            if (dMaxe.equals(dMine))
            {
                return 0;
            }
            double resultat = (eD.getTime().getTime() - eD2.getTime().getTime());
            BigDecimal result = new BigDecimal(JString.valueOf(eD.getTime().getTime() - eD2.getTime().getTime()));
            BigDecimal retour = result.divide(new BigDecimal(JString.valueOf(86400000)), 4);
            return 1 + retour.intValue();
        }

        public static int diffJourDaty2(Date dMaxe, Date dMine)
        {
            GregorianCalendar eD = new GregorianCalendar();
            GregorianCalendar eD2 = new GregorianCalendar();
            Date dMax = string_date("dd/MM/yyyy", formatterDaty(dMaxe));
            Date dMin = string_date("dd/MM/yyyy", formatterDaty(dMine));
            eD.setTime(dMax);
            eD2.setTime(dMin);
            if (dMaxe.equals(dMine))
            {
                return 1;
            }
            double resultat = (eD.getTime().getTime() - eD2.getTime().getTime());
            BigDecimal result = new BigDecimal(JString.valueOf(eD.getTime().getTime() - eD2.getTime().getTime()));
            BigDecimal retour = result.divide(new BigDecimal(JString.valueOf(86400000)), 4);
            return 1 + retour.intValue();
        }

        public static int diffMoisDaty(Date dMaxe, Date dMine)
        {
            int result = 0, diffAnnee = 0, yMax = 0, yMin = 0, mMax = 0, mMin = 0;
            if (dMaxe.getTime() < dMine.getTime())
            {
                Date temp = dMaxe;
                dMaxe = dMine;
                dMine = temp;
            }
            GregorianCalendar calMax = new GregorianCalendar();
            GregorianCalendar calMin = new GregorianCalendar();
            calMin.setTime(dMine);
            calMax.setTime(dMaxe);
            mMin = calMin.get(2);
            mMax = calMax.get(2);
            yMin = calMin.get(1);
            yMax = calMax.get(1);
            diffAnnee = yMax - yMin;
            if (mMax < mMin)
            {
                diffAnnee--;
                result = 12 - mMin - mMax;
            }
            else
            {
                result = mMax - mMin;
            }
            result += diffAnnee * 12;
            return result;
        }

        public static int diffJourDaty(string dMax, string dMin)
        {
            return diffJourDaty(string_date("dd/MM/yyyy", dMax), string_date("dd/MM/yyyy", dMin));
        }

        public static int diffMoisDaty(string dMax, string dMin)
        {
            return diffMoisDaty(string_date("dd/MM/yyyy", dMax), string_date("dd/MM/yyyy", dMin));
        }

        public static string replaceVirgule(string s)
        {
            s = s.replace(',', '.');
            return s;
        }

        public static string supprimerEspace(string s)
        {
            s = s.trim();
            return s;
        }

        public static string[] splitPeriode(string periode)
        {
            string[] ret = new string[2];
            ret[0] = periode.substring(0, 4);
            ret[1] = periode.substring(4);
            return ret;
        }

        public static string enleverEspaceDoubleBase(string montantBase)
        {
            string montant = "";
            for (int i = 0; i < montantBase.length(); i++)
            {
                char c = montantBase.charAt(i);
                int j = c;
                if (j != 160)
                {
                    montant = montant + c;
                }
            }
            return montant;
        }

        public static double stringToDouble(string s)
        {
            try
            {
                string ns = replaceVirgule(s);
                string nso = enleverNonChiffre(ns);
                double ger = JDouble.parseDouble(nso);
                double d = ger;
                return d;
            }
            catch (NumberFormatException)
            {
                double d1 = 0.0D;
                return d1;
            }
        }

        public static long stringToLong(string s)
        {
            try
            {
                long ger = Long.parseLong(s);
                long l = ger;
                return l;
            }
            catch (NumberFormatException ex)
            {
                ex.printStackTrace();
                long l1 = 0L;
                return l1;
            }
        }

        public static int[] findUniteDizaine(int nb)
        {
            try
            {
                int[] ret = new int[2];
                ret[0] = nb % 10;
                ret[1] = nb - ret[0];
                return ret;
            }
            catch (NumberFormatException ex)
            {
                ex.printStackTrace();
                return null;
            }
        }

        public static string formaterAr(string montant)
        {
            if (montant.contains("E"))
            {
                return formaterAr(JDouble.valueOf(montant));
            }
            return formaterAr(stringToDouble(montant));
        }

        public static string formaterAr(double montant, int minimumFractionDigit)
        {
            try
            {
                if (montant == 0.0D)
                {
                    return "0";
                }
                NumberFormat nf = NumberFormat.getInstance(Locale.FRENCH);
                nf.setMinimumFractionDigits(minimumFractionDigit);
                string s = nf.format(montant);
                string ret = s;
                return ret;
            }
            catch (Exception e)
            {
                e.printStackTrace();
                string s1 = null;
                return s1;
            }
        }

        public static string doubleWithoutExponential(double val)
        {
            string vals = JString.format("%.2f", new object[] { val });
            string[] temp = vals.split(",");
            if (temp.Length > 1 && temp[1].compareToIgnoreCase("00") == 0)
            {
                vals = temp[0];
            }
            else if (temp.Length > 1 && temp[1].endsWith("0"))
            {
                vals = temp[0] + "," + temp[1].substring(0, 1);
            }
            return replaceChar(vals, ",", ".");
        }

        public static string doubleWithoutExponential(double val, int decimals)
        {
            StringBuilder pattern = new StringBuilder("0");
            if (decimals > 0)
            {
                pattern.append(".");
                for (int i = 0; i < decimals; i++)
                {
                    pattern.append("#");
                }
            }
            DecimalFormatSymbols symbols = new DecimalFormatSymbols(Locale.US);
            DecimalFormat df = new DecimalFormat(pattern.toString(), symbols);
            return df.format(val);
        }

        public static string enleverExponentielleDouble(double montant)
        {
            string ret = "0";
            ret = (new DecimalFormat("#")).format(montant);
            return ret;
        }

        public static string formaterAr(double montant)
        {
            try
            {
                if (montant == 0.0D)
                {
                    return "0";
                }
                NumberFormat nf = NumberFormat.getInstance(Locale.FRENCH);
                nf.setMaximumFractionDigits(10);
                string s = nf.format(montant);
                return s;
            }
            catch (Exception e)
            {
                e.printStackTrace();
                return null;
            }
        }

        public static string formaterSansVirgule(double montant)
        {
            try
            {
                if (montant == 0.0D)
                {
                    return "0";
                }
                NumberFormat nf = NumberFormat.getInstance(Locale.FRENCH);
                nf.setMinimumFractionDigits(0);
                string s = nf.format(montant);
                return s;
            }
            catch (Exception e)
            {
                e.printStackTrace();
                string s1 = null;
                return s1;
            }
        }

        public static string formaterAr(long montant)
        {
            return formaterAr(JString.valueOf(montant));
        }

        public static string formatterDaty(string daty)
        {
            if (daty == null || daty.equalsIgnoreCase("null") || daty.isEmpty())
            {
                return "";
            }
            daty = daty.replace("T", " ");
            string[] parts = daty.split(" ");
            string dateOrigin = parts[0];
            if (dateOrigin.length() < 10)
            {
                return "";
            }
            string valiny = dateOrigin.substring(8, 10) + "/" + dateOrigin.substring(5, 7) + "/" + dateOrigin.substring(0, 4);
            if (parts.Length > 1)
            {
                string dateSupll = parts[1];
                if (dateSupll != null && !dateSupll.isEmpty() && dateSupll.length() >= 8)
                {
                    valiny = valiny + " " + dateSupll.substring(0, 2) + ":" + dateSupll.substring(3, 5) + ":" + dateSupll.substring(6, 8);
                }
            }
            return valiny;
        }

        public static string ajouterDate(string date, int second)
        {
            if (date == null || date.equalsIgnoreCase("null") || date.isEmpty())
            {
                return "";
            }
            try
            {
                bool hasTime = (date.trim().length() > 10);
                string pattern = hasTime ? "yyyy-MM-dd HH:mm:ss" : "yyyy-MM-dd";
                SimpleDateFormat sdf = new SimpleDateFormat(pattern);
                sdf.setLenient(false);
                JDate parsed = sdf.parse(date.trim());
                Date sqlDate = new Date(parsed.getTime());
                Date result = ajouterDate(sqlDate, second);
                if (!hasTime)
                {
                    SimpleDateFormat sdfTime = new SimpleDateFormat("HH:mm:ss");
                    string timePart = sdfTime.format(result);
                    if (!timePart.equals("00:00:00"))
                    {
                        return (new SimpleDateFormat("yyyy-MM-dd HH:mm:ss")).format(result);
                    }
                }
                return sdf.format(result);
            }
            catch (ParseException)
            {
                return "";
            }
        }

        public static Date ajouterDate(Date date, int second)
        {
            if (date == null)
            {
                return null;
            }
            long newTime = date.getTime() + second * 1000L;
            return new Date(newTime);
        }

        public static Date getDateRentreSemestre()
        {
            Connection c = null;
            UtilDB util = new UtilDB();
            Statement sta = null;
            ResultSet rs = null;
            Date max = null;
            try
            {
                c = util.GetConn();
                string param = "Select MAX(RENTRE) FROM RENTRESEMESTRE";
                sta = c.createStatement();
                rs = sta.executeQuery(param);
                rs.next();
                max = rs.getDate(1);
            }
            catch (SQLException e)
            {
                Console.WriteLine("getNbTuple : ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
            }
            finally
            {
                if (sta != null)
                {
                    sta.close();
                }
                if (rs != null)
                {
                    rs.close();
                }
                util.close_connection();
            }
            return max;
        }

        public static string getTomorowDate()
        {
            Calendar calendar = Calendar.getInstance();
            calendar.add(5, 1);
            return format(calendar.getTime());
        }

        public static string format(JDate date)
        {
            SimpleDateFormat fmt = new SimpleDateFormat("dd/MMM/yyyy");
            string dateFormatted = fmt.format(date);
            return dateFormatted;
        }

        public static double arrondir(double a, int apr)
        {
            try
            {
                NumberFormat nf = NumberFormat.getInstance(Locale.GERMAN);
                nf.setMaximumFractionDigits(apr);
                double retour = nf.parse(nf.format(a));
                double d1 = retour;
                return d1;
            }
            catch (Exception)
            {
                double d = 1.0D;
                return d;
            }
        }

        public static string arrondirValeur(string valeur)
        {
            if (valeur == null || valeur.isEmpty() || valeur.equalsIgnoreCase("-"))
            {
                return valeur;
            }
            if (valeur.contains("<BR>"))
            {
                string[] parties = valeur.split("<BR>");
                string resultat = "";
                for (int i = 0; i < parties.Length; i++)
                {
                    if (i > 0) resultat = resultat + "<BR>";
                    resultat = resultat + arrondirValeurSimple(parties[i]);
                }
                return resultat;
            }
            return arrondirValeurSimple(valeur);
        }

        private static string arrondirValeurSimple(string valeur)
        {
            if (valeur == null || valeur.isEmpty() || valeur.equalsIgnoreCase("-"))
            {
                return valeur;
            }
            double valeurDouble = stringToDouble(valeur);
            string valeurNettoyee = replaceVirgule(enleverEspaceDoubleBase(valeur.trim()));
            string valeurNettoyee2 = valeurNettoyee.replaceAll("\\s+", "");
            if (valeurDouble == 0.0D)
            {
                try
                {
                    double test = JDouble.parseDouble(valeurNettoyee2);
                    if (test == 0.0D)
                    {
                        return formaterAr(0.0D);
                    }
                }
                catch (NumberFormatException)
                {
                    return valeur;
                }
            }
            long valeurArrondie = JMath.round(valeurDouble);
            return formaterAr(valeurArrondie);
        }

        public static string formatterDaty(Date daty)
        {
            string retour = null;
            return formatterDaty(JString.valueOf(daty));
        }

        public static string formatterDatySql(Date daty)
        {
            string retour = null;
            return formatterDaty(JString.valueOf(daty));
        }

        public static Date ajoutJourDateOuvrable(Date aDate, int nbDay)
        {
            try
            {
                Date date = string_date("dd/MM/yyyy", ajoutJourDateStringOuvrable(aDate, nbDay));
                return date;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error string_date :".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                e.printStackTrace();
                Date date1 = null;
                return date1;
            }
        }

        public static string ajoutJourDateStringOuvrable(Date aDatee, int nbDay)
        {
            try
            {
                GregorianCalendar eD = new GregorianCalendar();
                Date aDate = string_date("dd/MM/yyyy", formatterDaty(aDatee));
                eD.setTime(aDate);
                int offset = 1;
                int offsetSunday = 1;
                int offsetSaturday = 2;
                if (nbDay < 0)
                {
                    offset = -1;
                    offsetSunday = -2;
                    offsetSaturday = -1;
                }
                for (int i = 1; i <= Math.Abs(nbDay); i++)
                {
                    eD.add(5, offset);
                    if (eD.get(7) == 7)
                    {
                        eD.add(5, offsetSaturday);
                    }
                    else if (eD.get(7) == 1)
                    {
                        eD.add(5, offsetSunday);
                    }
                }
                string retour = null;
                retour = JString.valueOf(JString.valueOf(completerInt(2, eD.get(5)))).concat("/");
                retour = JString.valueOf(retour) + JString.valueOf(completerInt(2, JString.valueOf(
                        JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(eD.get(2) + 1)))).append("/")))));
                retour = JString.valueOf(retour) + JString.valueOf(completerInt(4, eD.get(1)));
                string s1 = retour;
                return s1;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error string_date :".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                string s = null;
                return s;
            }
        }

        public static string ajoutMoisDateString(Date aDatee, int nbMois)
        {
            try
            {
                GregorianCalendar eD = new GregorianCalendar();
                GregorianCalendar eD2 = new GregorianCalendar();
                Date aDate = string_date("dd/MM/yyyy", formatterDaty(aDatee));
                eD.setTime(aDate);
                int offset = 1;
                int offsetSunday = 1;
                int offsetSaturday = 2;
                if (nbMois < 0)
                {
                    offset = -1;
                    offsetSunday = -2;
                    offsetSaturday = -1;
                }
                for (int i = 1; i <= Math.Abs(nbMois); i++)
                {
                    eD.add(2, offset);
                }
                eD2.setTime(eD.getTime());
                if (eD.get(2) == eD2.get(2) && testFinDuMois(aDate))
                    while (true)
                    {
                        eD2.add(5, 1);
                        if (eD.get(2) != eD2.get(2))
                        {
                            eD2.add(5, -1); break;
                        }
                    }
                string retour = null;
                retour = JString.valueOf(JString.valueOf(completerInt(2, eD2.get(5)))).concat("/");
                retour = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(retour))))
                      .append(completerInt(2, eD2.get(2) + 1)).append("/")));
                retour = JString.valueOf(retour) + JString.valueOf(completerInt(4, eD2.get(1)));
                string s1 = retour;
                return s1;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error string_date :".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                string s = null;
                return s;
            }
        }

        public static bool testFinDuMois(Date aDatee)
        {
            GregorianCalendar eD = new GregorianCalendar();
            Date aDate = string_date("dd/MM/yyyy", formatterDaty(aDatee));
            eD.setTime(aDate);
            GregorianCalendar eD2 = new GregorianCalendar();
            eD2.setTime(eD.getTime());
            eD2.add(5, 1);
            return (eD.get(2) != eD2.get(2));
        }

        public static double getMaxListeDouble(double[] liste)
        {
            double max = liste[0];
            for (int i = 1; i < liste.Length; i++)
            {
                if (liste[i] >= max)
                {
                    max = liste[i];
                }
            }
            return max;
        }

        public static string ajoutJourDateString(Date aDatee, int nbDay)
        {
            try
            {
                GregorianCalendar eD = new GregorianCalendar();
                Date aDate = string_date("dd/MM/yyyy", formatterDaty(aDatee));
                eD.setTime(aDate);
                int offset = 1;
                int offsetSunday = 1;
                int offsetSaturday = 2;
                if (nbDay < 0)
                {
                    offset = -1;
                    offsetSunday = -2;
                    offsetSaturday = -1;
                }
                for (int i = 1; i <= Math.Abs(nbDay); i++)
                {
                    eD.add(5, offset);
                }
                string retour = null;
                retour = JString.valueOf(JString.valueOf(completerInt(2, eD.get(5)))).concat("/");
                retour = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(retour))))
                      .append(completerInt(2, eD.get(2) + 1)).append("/")));
                retour = JString.valueOf(retour) + JString.valueOf(completerInt(4, eD.get(1)));
                string s1 = retour;
                return s1;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error ajoutJourDateString :".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                string s = null;
                return s;
            }
        }

        public static string soustraireJourDate(int nbDay)
        {
            try
            {
                Calendar cal = Calendar.getInstance();
                cal.add(5, -nbDay);
                return datetostring(cal.getTime());
            }
            catch (Exception e)
            {
                Console.WriteLine("Error ajoutJourDate :".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                string date1 = "";
                return date1;
            }
        }

        public static Date ajoutJourDate(Date aDate, int nbDay)
        {
            try
            {
                Date date = string_date("dd/MM/yyyy", ajoutJourDateString(aDate, nbDay));
                return date;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error ajoutJourDate :".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                Date date1 = null;
                return date1;
            }
        }

        public static Date ajoutMoisDate(Date aDate, int nbMois)
        {
            try
            {
                Date date = string_date("dd/MM/yyyy", ajoutMoisDateString(aDate, nbMois));
                return date;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error ajoutMoisDate :".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                Date date1 = null;
                return date1;
            }
        }

        public static Date ajoutJourDate(string daty, int jour)
        {
            try
            {
                Date date = ajoutJourDate(string_date("dd/MM/yyyy", daty), jour);
                return date;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error ajoutJourDate :".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                Date date1 = null;
                return date1;
            }
        }

        public static Date string_date(string patterne, string daty)
        {
            try
            {
                if (daty == null || daty.compareTo("") == 0)
                {
                    return null;
                }
                SimpleDateFormat formatter = new SimpleDateFormat(patterne);
                formatter.applyPattern(patterne);
                formatter.setTimeZone(JavaCompat.TimeZone.getTimeZone("EUROPE"));
                string annee = getAnnee(daty);
                int anneecours = getAneeEnCours();
                int siecl = anneecours / 100;
                if ((annee.toCharArray()).Length == 2)
                {
                    annee = JString.valueOf(siecl) + annee;
                }
                daty = getJour(daty) + "/" + getMois(daty) + "/" + annee;
                Date hiredate = new Date(formatter.parse(daty).getTime());
                Date date1 = hiredate;
                return date1;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error string_date wawawawa :" + e.getMessage());
                Date date = dateDuJourSql();
                return date;
            }
        }

        public static JDate stringToDate(string pattern, string daty)
        {
            try
            {
                SimpleDateFormat formatter = new SimpleDateFormat(pattern);
                JDate hiredate = formatter.parse(daty);
                JDate date1 = hiredate;
                return date1;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error stringTodate :".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                JDate date = null;
                return date;
            }
        }

        public int randomizer(int max)
        {
            int retour;
            for (retour = 0; retour <= 0; retour = r.Next(max)) ;
            return retour;
        }

        public string randomizer_daty(int annee)
        {
            int mois = r.Next(13);
            int jour = r.Next(31);
            string retour = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(jour))))
                  .append("/").append(mois).append("/").append(annee)));
            return retour;
        }

        public static int getNbTuple(string nomTable)
        {
            Connection c = null;
            UtilDB util = new UtilDB();
            try
            {
                c = util.GetConn();
                string param = "select count(*) from ".concat(JString.valueOf(JString.valueOf(nomTable)));
                Statement sta = c.createStatement();
                ResultSet rs = sta.executeQuery(param);
                rs.next();
                int i = rs.getInt(1);
                return i;
            }
            catch (SQLException e)
            {
                Console.WriteLine("getNbTuple : ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                int j = 0;
                return j;
            }
            finally
            {
                util.close_connection();
            }
        }

        public static int getNbEliminatoire(string nomTable, string critere, string apwhere)
        {
            Connection c = null;
            UtilDB util = new UtilDB();
            try
            {
                c = util.GetConn();
                string param = JString.valueOf(JString.valueOf((new StringBuilder("select count(")).append(critere)
                      .append(") from ").append(nomTable).append(" where ").append(apwhere)));
                Statement sta = c.createStatement();
                ResultSet rs = sta.executeQuery(param);
                rs.next();
                int i = rs.getInt(1);
                return i;
            }
            catch (SQLException e)
            {
                Console.WriteLine("getNbTuple : ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                int j = 0;
                return j;
            }
            finally
            {
                util.close_connection();
            }
        }

        public static int getMaxColonneFactFin(string daty)
        {
            UtilDB util = new UtilDB();
            Connection c = null;
            PreparedStatement cs = null;
            ResultSet rs = null;
            try
            {
                string an = getAnnee(daty);
                c = null;
                c = util.GetConn();
                cs = c.prepareStatement(
                    JString.valueOf(JString.valueOf((new StringBuilder("select * from  seqFact where daty<='31/12/"))
                        .append(an).append("' and daty>='01/01/").append(an).append("'"))));
                rs = cs.executeQuery();
                int i = 0;
                if (rs.next())
                {
                    i++;
                }
                if (i == 0)
                {
                    int k = 0;
                    return k;
                }
                int l = Integer.parseInt(rs.getString(1));
                return l;
            }
            catch (SQLException e)
            {
                Console.WriteLine("getMaxSeq : ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                int j = 0;
                return j;
            }
            finally
            {
                try
                {
                    if (c != null)
                    {
                        c.close();
                    }
                    if (cs != null)
                    {
                        cs.close();
                    }
                    if (rs != null)
                    {
                        rs.close();
                    }
                    util.close_connection();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL RechercheType "
                        .concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                }
            }
        }

        public static int getMaxSeqDirecte(string ns, Connection c)
        {
            Statement sta = null;
            ResultSet rs = null;
            try
            {
                sta = c.createStatement();
                sta.executeQuery("select " + ns + ".nextval from dual");
                rs = sta.getResultSet();
                rs.next();
                return rs.getInt(1);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (rs != null) rs.close();
                if (sta != null) sta.close();
            }
        }

        public static int getMaxSeq(string nomProcedure, Connection c)
        {
            CallableStatement cs = null;
            ResultSet rs = null;
            try
            {
                PropertiesLoader loader = PropertiesLoader.getInstance();
                Properties properties = loader.getProperties();
                if (properties.getProperty("apj.connection.driver") == null || properties.getProperty("apj.connection.driver").contains("oracle"))
                {
                    cs = c.prepareCall("select " + nomProcedure + " from dual");
                }
                else if (properties.getProperty("apj.connection.driver").contains("postgresql"))
                {
                    cs = c.prepareCall(JString.valueOf(JString.valueOf((new StringBuilder("select ")).append(nomProcedure).append("()"))));
                }
                rs = cs.executeQuery();
                rs.next();
                int i = rs.getInt(1);
                return i;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (rs != null)
                {
                    rs.close();
                }
                if (cs != null)
                {
                    cs.close();
                }
            }
        }

        public static int getMaxSeq(string nomProcedure)
        {
            UtilDB util = new UtilDB();
            Connection c = null;
            try
            {
                c = util.GetConn();
                return getMaxSeq(nomProcedure, c);
            }
            catch (Exception eu)
            {
                eu.printStackTrace();
            }
            finally
            {
                try
                {
                    if (c != null)
                    {
                        c.close();
                    }
                }
                catch (Exception e)
                {
                    e.printStackTrace();
                }
            }
            return 0;
        }

        public static int getMaxNum(string nomTable, string nomColonne, string where)
        {
            Connection c = null;
            UtilDB util = new UtilDB();
            Statement sta = null;
            ResultSet rs = null;
            try
            {
                c = util.GetConn();
                string param = "select max(" + nomColonne + ") from " + nomTable + " where " + where;
                sta = c.createStatement();
                rs = sta.executeQuery(param);
                int i = 0;
                if (rs.next())
                {
                    i = rs.getInt(1);
                }
                return i;
            }
            catch (SQLException e)
            {
                Console.WriteLine("getNbTuple : ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                int j = 0;
                return j;
            }
            finally
            {
                if (sta != null)
                {
                    sta.close();
                }
                if (rs != null)
                {
                    rs.close();
                }
                util.close_connection();
            }
        }

        public static int getMaxNum(string nomTable, string nomColonne)
        {
            Connection c = null;
            UtilDB util = new UtilDB();
            Statement sta = null;
            ResultSet rs = null;
            try
            {
                c = util.GetConn();
                string param = JString.valueOf(JString.valueOf((new StringBuilder("select max("))
                      .append(nomColonne).append(") from ").append(nomTable)));
                sta = c.createStatement();
                rs = sta.executeQuery(param);
                rs.next();
                int i = 1 + rs.getInt(1);
                return i;
            }
            catch (SQLException e)
            {
                Console.WriteLine("getNbTuple : ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                int j = 0;
                return j;
            }
            finally
            {
                if (sta != null)
                {
                    sta.close();
                }
                if (rs != null)
                {
                    rs.close();
                }
                util.close_connection();
            }
        }

        public static string getMaxColonne(string nomTable, string nomColonne, string nomCritere, string attributCritere)
        {
            Connection c = null;
            UtilDB util = new UtilDB();
            Statement sta = null;
            ResultSet rs = null;
            string max = "";
            try
            {
                c = util.GetConn();
                string param = JString.valueOf(
                    JString.valueOf((new StringBuilder("select max(")).append(nomColonne).append(") from ").append(nomTable)
                      .append(" where ").append(nomCritere).append("='").append(attributCritere).append("'")));
                sta = c.createStatement();
                rs = sta.executeQuery(param);
                rs.next();
                max = rs.getString(1);
            }
            catch (SQLException e)
            {
                Console.WriteLine("getNbTuple : ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
            }
            finally
            {
                if (sta != null)
                {
                    sta.close();
                }
                if (rs != null)
                {
                    rs.close();
                }
                util.close_connection();
            }
            return max;
        }

        public static string getMaxColonneMultiCritere(string nomTable, string nomColonne, string whereCritereContact)
        {
            Connection c = null;
            UtilDB util = new UtilDB();
            Statement sta = null;
            ResultSet rs = null;
            string max = "";
            try
            {
                c = util.GetConn();
                string param = JString.valueOf(JString.valueOf((new StringBuilder("select max(")).append(nomColonne)
                      .append(") from ").append(nomTable).append(whereCritereContact)));
                sta = c.createStatement();
                rs = sta.executeQuery(param);
                rs.next();
                max = rs.getString(1);
            }
            catch (SQLException e)
            {
                Console.WriteLine("getNbTuple : ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
            }
            finally
            {
                if (sta != null)
                {
                    sta.close();
                }
                if (rs != null)
                {
                    rs.close();
                }
                util.close_connection();
            }
            return max;
        }

        public static string updateColonne(string nomTable, string nomColonne, string critere, string val, string valCritere)
        {
            Connection c = null;
            UtilDB util = new UtilDB();
            Statement sta = null;
            int rs = 0;
            string max = "";
            try
            {
                c = util.GetConn();
                c.setAutoCommit(false);
                string param = JString.valueOf(JString.valueOf((new StringBuilder("update ")).append(nomTable).append(" set ")
                      .append(nomColonne).append("='").append(val).append("' where ").append(critere).append("='")
                      .append(valCritere).append("'")));
                sta = c.createStatement();
                rs = sta.executeUpdate(param);
                c.commit();
            }
            catch (SQLException e)
            {
                Console.WriteLine("getNbTuple : ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
            }
            finally
            {
                if (sta != null)
                {
                    sta.close();
                }
                if (c != null)
                {
                    c.close();
                }
            }
            return max;
        }

        public static int getSommeColonneMultiCritere(string nomTable, string nomColonne, string whereCritereContact)
        {
            Connection c = null;
            UtilDB util = new UtilDB();
            Statement sta = null;
            ResultSet rs = null;
            int sum = 0;
            try
            {
                c = util.GetConn();
                string param = JString.valueOf(JString.valueOf((new StringBuilder("select sum(")).append(nomColonne)
                      .append(") from ").append(nomTable).append(" where ").append(whereCritereContact)));
                sta = c.createStatement();
                rs = sta.executeQuery(param);
                rs.next();
                sum = rs.getInt(1);
            }
            catch (SQLException e)
            {
                Console.WriteLine("getNbTuple : ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
            }
            finally
            {
                if (sta != null)
                {
                    sta.close();
                }
                if (rs != null)
                {
                    rs.close();
                }
                util.close_connection();
            }
            return sum;
        }

        public static int getNombreJourMois(string mois, string an)
        {
            try
            {
                string datyInf = getBorneDatyMoisAnnee(mois, an)[0];
                string datySup = getBorneDatyMoisAnnee(mois, an)[1];
                int j = diffJourDaty(datySup, datyInf);
                return j;
            }
            catch (Exception e)
            {
                Console.WriteLine("getNombreJourMois : ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                int i = 0;
                return i;
            }
        }

        public static int getNombreJourMois(string daty)
        {
            try
            {
                string mois = getMois(daty);
                string an = getAnnee(daty);
                int j = getNombreJourMois(mois, an);
                return j;
            }
            catch (Exception e)
            {
                Console.WriteLine("getNombreJourMois : ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                int i = 0;
                return i;
            }
        }

        public static Date stringDate(string daty)
        {
            if (daty == null || daty.compareTo("") == 0)
            {
                return null;
            }
            Date sqlDate = null;
            try
            {
                SimpleDateFormat sdf = new SimpleDateFormat("dd/MM/yyyy");
                JDate date = sdf.parse(daty);
                sqlDate = new Date(date.getTime());
            }
            catch (Exception e)
            {
                Console.WriteLine("Error stringDate :" + e.getMessage());
            }
            return sqlDate;
        }

        public static string completerInt(int longuerChaine, int nombre)
        {
            string zero = null;
            zero = "";
            for (int i = 0; i < longuerChaine - JString.valueOf(nombre).length(); i++)
            {
                zero = JString.valueOf(JString.valueOf(zero)).concat("0");
            }
            return JString.valueOf(zero) + JString.valueOf(JString.valueOf(nombre));
        }

        public static string completerInt(int longuerChaine, string nombre2)
        {
            int nombre = stringToInt(nombre2);
            return completerInt(longuerChaine, nombre);
        }

        public static string heureCourante()
        {
            return new SimpleDateFormat("HH:mm:ss").format(new JDate());
        }

        public static string heureCouranteHMS()
        {
            return new SimpleDateFormat("HH:mm:ss").format(new JDate());
        }

        public static string heureCouranteHM()
        {
            Calendar a = Calendar.getInstance();
            string retour = null;
            retour = JString.valueOf(JString.valueOf(completerInt(2, a.get(11)))).concat(":");
            retour = JString.valueOf(JString.valueOf((new StringBuilder(
                    JString.valueOf(JString.valueOf(retour)))).append(completerInt(2, a.get(12)))));
            return retour;
        }

        public static string dateDuJour()
        {
            Calendar a = Calendar.getInstance();
            string retour = null;
            retour = JString.valueOf(JString.valueOf(completerInt(2, a.get(5)))).concat("/");
            retour = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(retour))))
                  .append(completerInt(2, a.get(2) + 1)).append("/")));
            retour = JString.valueOf(retour) + JString.valueOf(completerInt(4, a.get(1)));
            return retour;
        }

        public static Date dateDuJourSql()
        {
            return string_date("dd/MM/yyyy", dateDuJour());
        }

        public static string annulerZero(int nombre)
        {
            if (nombre == 0)
            {
                return " ";
            }
            return JString.valueOf(nombre);
        }

        public static List<object> intersecter(ClassMAPTable[] objet1, ClassMAPTable[] objet2)
        {
            List<object> retour = new List<object>();
            int dim1 = objet1.Length;
            int dim2 = objet2.Length;
            int nbEgaux = 0;
            for (int i = 0; i < dim1; i++)
            {
                string cle1 = objet1[i].getTuppleID();
                for (int j = 0; j < dim2; j++)
                {
                    string cle2 = objet2[j].getTuppleID();
                    if (cle1.compareTo(cle2) == 0)
                    {
                        retour.add(nbEgaux, objet2[j]);
                        nbEgaux++;
                    }
                }
            }
            return retour;
        }

        public static string[] intersectionIgnoreCasse(string[] tableau1, string[] tableau2)
        {
            if (tableau1 == null || tableau2 == null || tableau1.Length == 0 || tableau2.Length == 0)
            {
                return new string[0];
            }
            HashSet<string> set2 = new HashSet<string>(tableau2.Where(x => x != null).Select(x => x.toLowerCase()));
            return tableau1
              .Where(x => x != null)
              .Select(x => x.trim())
              .Distinct()
              .Where(element => set2.Contains(element.toLowerCase()))
              .ToArray();
        }

        public static List<object> intersecter(List<ClassMAPTable> objet1, List<ClassMAPTable> objet2)
        {
            List<object> retour = new List<object>();
            int dim1 = objet1.size();
            int dim2 = objet2.size();
            int nbEgaux = 0;
            for (int i = 0; i < dim1; i++)
            {
                ClassMAPTable temp = objet1.elementAt(i);
                string cle1 = temp.getTuppleID();
                for (int j = 0; j < dim2; j++)
                {
                    ClassMAPTable temp2 = objet2.elementAt(j);
                    string cle2 = temp2.getTuppleID();
                    if (cle1.compareTo(cle2) == 0)
                    {
                        retour.add(nbEgaux, temp2);
                        nbEgaux++;
                    }
                }
            }
            return retour;
        }

        public static bool intersecterIgnoreCase(string @ref, string valeur, ClassMAPTable[] objet1)
        {
            int dim1 = objet1.Length;
            int nbEgaux = 0;
            for (int i = 0; i < dim1; i++)
            {
                string cle1 = objet1[i].getTuppleID();
                if (@ref.compareTo(cle1) == 0)
                {
                    return true;
                }
            }
            return false;
        }

        public static bool intersecter(string @ref, ClassMAPTable[] objet1)
        {
            int dim1 = objet1.Length;
            int nbEgaux = 0;
            for (int i = 0; i < dim1; i++)
            {
                string cle1 = objet1[i].getTuppleID();
                if (@ref.compareTo(cle1) == 0)
                {
                    return true;
                }
            }
            return false;
        }

        public static bool intersecter(string @ref, List<ClassMAPTable> objet1)
        {
            int dim1 = objet1.size();
            int nbEgaux = 0;
            if (objet1 != null)
            {
                for (int i = 0; i < dim1; i++)
                {
                    ClassMAPTable temp = objet1.elementAt(i);
                    string cle1 = temp.getTuppleID();
                    if (@ref.compareTo(cle1) == 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static object[] toArray(System.Collections.IList v)
        {
            object[] retour = new object[v.Count];
            for (int i = 0; i < v.Count; i++)
            {
                retour[i] = v[i];
            }
            return retour;
        }

        public static string getRequest(string temp)
        {
            if (temp == null || temp.compareTo("") == 0)
            {
                return "";
            }
            return temp;
        }

        public static string getValeurNonNull(string temp)
        {
            if (temp == null || temp.compareTo("") == 0)
            {
                return "%";
            }
            return temp;
        }

        public static string makePK(int longPK, string indPk, string nomProcedureSequence)
        {
            int maxSeq = getMaxSeq(nomProcedureSequence);
            string nombre = completerInt(longPK, maxSeq);
            return JString.valueOf(indPk) + JString.valueOf(nombre);
        }

        public static string[] getNomColonne(object a)
        {
            string[] retour = null;
            FieldInfo[] f = a.GetType().getDeclaredFields();
            retour = new string[f.Length];
            for (int i = 0; i < f.Length; i++)
            {
                retour[i] = f[i].getName();
            }
            return retour;
        }

        public static string[] getNomColonne(object a, string typ)
        {
            string[] retour = null;
            FieldInfo[] f = JClass.getFields(a.GetType());
            List<string> v = new List<string>();
            for (int i = 0; i < f.Length; i++)
            {
                if (typ.compareToIgnoreCase("nombre") == 0 && (
                  f[i].getType().getName().compareToIgnoreCase("int") == 0 || f[i]
                  .getType().getName().compareToIgnoreCase("double") == 0 || f[i]
                  .getType().getName().compareToIgnoreCase("float") == 0 || f[i]
                  .getType().getName().compareToIgnoreCase("short") == 0))
                {
                    v.add(f[i].getName());
                }
                if (typ.compareToIgnoreCase("chaine") == 0 &&
                  f[i].getType().getName().compareToIgnoreCase("String") == 0)
                {
                    v.add(f[i].getName());
                }
            }
            retour = new string[v.size()];
            v.copyInto(retour);
            return retour;
        }

        public static string cryptWord(string mot)
        {
            int niveau = (int)JMath.round(JMath.random() * 10.0D);
            int sens = (int)JMath.round(JMath.random());
            if (niveau == 0)
            {
                niveau = -5;
            }
            return cryptWord(mot, niveau, sens);
        }

        public static string cryptWord(string mot, int niveauCrypt, int croissante)
        {
            if (croissante == 0)
            {
                return cryptWord(mot, niveauCrypt, true);
            }
            return cryptWord(mot, niveauCrypt, false);
        }

        public static string cryptWord(string mot, int niveauCrypt, bool croissante)
        {
            char[] ar = mot.toCharArray();
            char[] retour = new char[ar.Length];
            if (croissante)
            {
                for (int i = 0; i < ar.Length; i++)
                {
                    int k = Character.getNumericValue(ar[i]);
                    if (k < 36 - niveauCrypt)
                    {
                        retour[i] = Character.forDigit(k + niveauCrypt, 36);
                    }
                    else
                    {
                        retour[i] = ar[i];
                    }
                }
            }
            else
            {
                for (int i = 0; i < ar.Length; i++)
                {
                    int k = Character.getNumericValue(ar[i]);
                    if (k > niveauCrypt - 1)
                    {
                        retour[i] = Character.forDigit(k - niveauCrypt, 36);
                    }
                    else
                    {
                        retour[i] = ar[i];
                    }
                }
            }
            return new string(retour);
        }

        public static string unCryptWord(string mot, int niveauCrypt, bool croissante)
        {
            char[] ar = mot.toCharArray();
            char[] retour = new char[ar.Length];
            if (croissante)
            {
                for (int i = 0; i < ar.Length; i++)
                {
                    int k = Character.getNumericValue(ar[i]);
                    if (k < 36 - niveauCrypt)
                    {
                        retour[i] = Character.forDigit(k - niveauCrypt, 36);
                    }
                    else
                    {
                        retour[i] = ar[i];
                    }
                }
            }
            else
            {
                for (int i = 0; i < ar.Length; i++)
                {
                    int k = Character.getNumericValue(ar[i]);
                    if (k > niveauCrypt - 1)
                    {
                        retour[i] = Character.forDigit(k + niveauCrypt, 36);
                    }
                    else
                    {
                        retour[i] = ar[i];
                    }
                }
            }
            return new string(retour);
        }

        public static int[] transformerMoisAnnee(int mois, int annee)
        {
            int[] retour = new int[2];
            retour[1] = annee + mois / 12;
            retour[0] = mois % 12;
            if (retour[0] == 0)
            {
                retour[0] = 12;
                retour[1] = retour[1] - 1;
            }
            return retour;
        }

        public static string nbToMois(int nombre)
        {
            string mois = null;
            switch (nombre)
            {
                case 1: mois = "janvier"; return mois;
                case 2: mois = "fevrier"; return mois;
                case 3: mois = "mars"; return mois;
                case 4: mois = "avril"; return mois;
                case 5: mois = "mai"; return mois;
                case 6: mois = "juin"; return mois;
                case 7: mois = "juillet"; return mois;
                case 8: mois = "ao&ucirc;t"; return mois;
                case 9: mois = "septembre"; return mois;
                case 10: mois = "octobre"; return mois;
                case 11: mois = "novembre"; return mois;
                case 12: mois = "decembre"; return mois;
            }
            mois = null; return mois;
        }

        public static Date getDatePayementEcolage()
        {
            Connection c = null;
            UtilDB util = new UtilDB();
            Statement sta = null;
            ResultSet rs = null;
            Date max = null;
            try
            {
                c = util.GetConn();
                string param = "Select MAX(DATEFINPAYMENTECOLAGE2TRANCHE) FROM RENTRESEMESTRE";
                sta = c.createStatement();
                rs = sta.executeQuery(param);
                rs.next();
                max = rs.getDate(1);
            }
            catch (SQLException e)
            {
                Console.WriteLine("getNbTuple : ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
            }
            finally
            {
                if (sta != null)
                {
                    sta.close();
                }
                if (rs != null)
                {
                    rs.close();
                }
                util.close_connection();
            }
            return max;
        }

        /// <summary>datetostring(java.util.Date) et datetostring(java.sql.Date) : meme code en Java.</summary>
        public static string datetostring(JDate d)
        {
            string daty = null;
            SimpleDateFormat dateJava = new SimpleDateFormat("dd/MM/yyyy");
            daty = dateJava.format(d);
            return daty;
        }

        public static string datedujourlettre(string dat)
        {
            string jour = getJour(dat);
            string mois = convertDebutMajuscule(nbToMois(stringToInt(getMois(dat))));
            string annee = getAnnee(dat);
            string daty = jour + " " + mois + " " + annee;
            return daty;
        }

        public static string getIdByCb(string cb)
        {
            char[] dd = cb.toCharArray();
            char[] id = new char[9];
            int j = 8;
            for (int i = cb.length() - 1; i > cb.length() - 10; i--)
            {
                id[j] = dd[i];
                j--;
            }
            string idString = new string(id);
            return idString;
        }

        public static string getIdByCbEns(string cb)
        {
            return cb.substring(5, cb.length());
        }

        internal static Random r = new Random();

        public static string getAnneeParam(string param, string daty)
        {
            string annee = daty.split(param)[0];
            return annee;
        }

        public static string getJourParam(string param, string daty)
        {
            return completerInt(2, split(daty, param)[2]);
        }

        public static string getMoisParam(string param, string daty)
        {
            return completerInt(2, split(daty, param)[1]);
        }

        public static Date string_dateParam(string param, string patterne, string daty)
        {
            try
            {
                SimpleDateFormat formatter = new SimpleDateFormat(patterne);
                formatter.applyPattern(patterne);
                formatter.setTimeZone(JavaCompat.TimeZone.getTimeZone("EUROPE"));
                string annee = getAnneeParam(param, daty);
                int anneecours = getAneeEnCours();
                int siecl = anneecours / 100;
                if ((annee.toCharArray()).Length == 2)
                {
                    annee = JString.valueOf(siecl) + annee;
                }
                daty = getJourParam(param, daty) + "/" + getMoisParam(param, daty) + "/" + annee;
                Date hiredate = new Date(formatter.parse(daty).getTime());
                Date date1 = hiredate;
                return date1;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error string_date :".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                Date date = dateDuJourSql();
                return date;
            }
        }

        public static string verifNumerique(string s)
        {
            string res = s;
            res = res.replace(',', '.');
            string[] temp = split(res, ' ');
            res = "";
            for (int i = 0; i < temp.Length; i++)
            {
                res = res + temp[i];
            }
            try
            {
                JFloat.valueOf(res);
                return res;
            }
            catch (Exception)
            {
                return s;
            }
        }

        public static string cleanCsv(string s)
        {
            if (s == null)
            {
                return "";
            }
            s = s.replace('\r', ' ').replace('\n', ' ').replace('\t', ' ');
            s = s.trim();
            if (s.isEmpty() || s.equalsIgnoreCase("null"))
            {
                return "";
            }
            string res = verifNumerique(s);
            if (res == null || res.trim().isEmpty() || res.equalsIgnoreCase("null"))
            {
                return "";
            }
            res = res.replace('\r', ' ').replace('\n', ' ').replace('\t', ' ');
            res = res.trim().replaceAll(" +", " ");
            return res;
        }

        public static string getXmlTag(string[] libeEntete, string[] libelleAffiche, int j)
        {
            if (libeEntete != null && j < libeEntete.Length && libeEntete[j] != null && !libeEntete[j].trim().isEmpty())
            {
                return libeEntete[j].trim().replaceAll("\\s+", "_");
            }
            if (libelleAffiche != null && j < libelleAffiche.Length && libelleAffiche[j] != null && !libelleAffiche[j].trim().isEmpty())
            {
                return libelleAffiche[j].trim().replaceAll("\\s+", "_");
            }
            return "col_" + j;
        }

        public static string getXmlTag(string tag, int fallbackIndex)
        {
            if (tag != null && !tag.trim().isEmpty())
            {
                return tag.trim().replaceAll("\\s+", "_");
            }
            return "col_" + fallbackIndex;
        }

        public static string escapeXml(string s)
        {
            if (s == null || s.isEmpty())
            {
                return "";
            }
            StringBuilder sb = new StringBuilder(s.length() + 16);
            for (int i = 0; i < s.length(); i++)
            {
                char c = s.charAt(i);
                switch (c)
                {
                    case '&':
                        sb.append("&amp;");
                        break;
                    case '<':
                        sb.append("&lt;");
                        break;
                    case '>':
                        sb.append("&gt;");
                        break;
                    case '"':
                        sb.append("&quot;");
                        break;
                    case '\'':
                        sb.append("&apos;");
                        break;
                    default:
                        sb.append(c);
                        break;
                }
            }
            return sb.toString();
        }

        public static string cleanXmlValue(string s)
        {
            string clean = champNull(s);
            if (clean.isEmpty())
            {
                return "";
            }
            string num = verifNumerique(clean);
            return escapeXml(num);
        }

        /// <summary>Envoi multipart vers le CDN (Apache HttpClient remplace par System.Net.Http).</summary>
        public static void uploadFileToCdn(Stream f, string filename)
        {
            try
            {
                using (HttpClient defaultHttpClient = new HttpClient())
                {
                    Properties prop = CynthiaConf.load();
                    var httppost = new HttpRequestMessage(HttpMethod.Post, prop.getProperty("cdnUri"));
                    httppost.Version = new Version(1, 1);
                    var entity = new MultipartFormDataContent();
                    entity.Add(new StringContent(filename), "nom");
                    entity.Add(new StreamContent(f), "fichiers", filename);
                    httppost.Content = entity;
                    Console.WriteLine("EXECUTING REQUEST : " + httppost.Method + " " + httppost.RequestUri + " HTTP/1.1");
                    HttpResponseMessage response = defaultHttpClient.Send(httppost);
                    if (response.Content != null)
                    {
                        response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
            }
        }

        public static void deleteFileFromCdn(string filename)
        {
            try
            {
                using (HttpClient defaultHttpClient = new HttpClient())
                {
                    Properties prop = CynthiaConf.load();
                    var httppost = new HttpRequestMessage(HttpMethod.Post, prop.getProperty("cdnDeleteUri"));
                    httppost.Version = new Version(1, 1);
                    var entity = new MultipartFormDataContent();
                    entity.Add(new StringContent(filename), "filename");
                    httppost.Content = entity;
                    Console.WriteLine("EXECUTING REQUEST : " + httppost.Method + " " + httppost.RequestUri + " HTTP/1.1");
                    HttpResponseMessage response = defaultHttpClient.Send(httppost);
                    if (response.Content != null)
                    {
                        response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
            }
        }

        public static string getExtensionFichier(string nomfichier)
        {
            string text = nomfichier;
            string[] val = text.split("\\.");
            return val[val.Length - 1];
        }

        public static string testHeureValide(string heure)
        {
            if (heure.contains(":"))
            {
                return transformeHeure(heure);
            }
            if (heure.contains("H"))
            {
                string replace = heure.replace("H", ":");
                if (replace.contains("M"))
                {
                    replace = replace.replace("M", "");
                }
                return transformeHeure(replace);
            }
            if (heure.contains("h"))
            {
                string replace = heure.replace("h", ":");
                if (replace.contains("m"))
                {
                    replace = replace.replace("m", "");
                }
                return transformeHeure(replace.toString());
            }
            throw new Exception("Heure non valide.");
        }

        public static string transformeHeure(string heure)
        {
            string[] str = heure.split(":");
            if (str == null || str.Length < 2)
            {
                throw new Exception("Heure non valide.");
            }
            int hr = -1;
            int min = -1;
            try
            {
                hr = Integer.parseInt(str[0]);
                min = Integer.parseInt(str[1]);
            }
            catch (Exception)
            {
                throw new Exception("Heure non valide.");
            }
            if (hr >= 24 || hr < 0 || min < 0 || min >= 60)
            {
                throw new Exception("Heure non valide.");
            }
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i].length() < 2)
                {
                    str[i] = "0" + str[i];
                }
            }
            heure = str[0] + ":" + str[1];
            return heure;
        }

        public static string tabToString(string[] s, string quote, string virgule)
        {
            string res = "";
            try
            {
                if (s == null || s.Length == 0) return res;
                res = quote + s[0] + quote;
                for (int i = 1; i < s.Length; i++)
                {
                    res = res + virgule + quote + s[i] + quote;
                }
            }
            catch (NumberFormatException ex)
            {
                ex.printStackTrace();
            }
            return res;
        }

        public static string tabToString(ClassMAPTable[] s, string attr, string quote, string virg)
        {
            string res = quote + quote;
            try
            {
                if (s == null || s.Length == 0) return null;
                if (attr == null || attr.compareToIgnoreCase("") == 0) attr = s[0].getAttributIDName();
                object obj = CGenUtil.getValeurFieldByMethod(s[0], attr);
                if (obj != null) res = quote + JString.valueOf(obj) + quote;
                for (int i = 1; i < s.Length; i++)
                {
                    object objet = CGenUtil.getValeurFieldByMethod(s[i], attr);
                    if (objet != null)
                        res = res + virg + quote + JString.valueOf(objet) + quote;
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
            }
            return res;
        }

        public static string[] stringToTab(string text, string separateur)
        {
            string temps = text.trim();
            string[] ret = split(temps, separateur.charAt(0));
            return ret;
        }

        public static bool isPeriodString(string value, string toReplace)
        {
            bool ret = false;
            try
            {
                string tempp = replaceChar(value, toReplace, "1");
                int val = stringToInt(tempp.trim());
                if (val > 0)
                {
                    ret = true;
                }
            }
            catch (Exception ex)
            {
                ret = false;
                ex.printStackTrace();
            }
            return ret;
        }

        public static Date dateMax(Date d1, Date d2)
        {
            if (d1 == null && d2 == null)
            {
                return null;
            }
            if (d1 == null)
            {
                return d2;
            }
            if (d2 == null)
            {
                return d1;
            }
            return d1.after(d2) ? d1 : d2;
        }

        public static Date dateMin(Date d1, Date d2)
        {
            if (d1 == null && d2 == null)
            {
                return null;
            }
            if (d1 == null)
            {
                return d2;
            }
            if (d2 == null)
            {
                return d1;
            }
            return d1.before(d2) ? d1 : d2;
        }

        public static string dateMax(string d1, string d2)
        {
            Date retour = dateMax(stringDate(d1), stringDate(d2));
            return datetostring(retour);
        }

        public static string dateMin(string d1, string d2)
        {
            Date retour = dateMin(stringDate(d1), stringDate(d2));
            return datetostring(retour);
        }

        public static string splitAndMergeWithQuote(string str, string quote, string separatorInitial, string separatorFinal)
        {
            if (str == null || str.trim().isEmpty())
            {
                return "";
            }
            return string.Join(separatorFinal, str.split(separatorInitial).Select(v => quote + v + quote));
        }

        public static string[] getMailcc()
        {
            string[] retour = null;
            try
            {
                TypeObjet mail = new TypeObjet();
                mail.setNomTable("mailcc");
                TypeObjet[] tabMail = (TypeObjet[])CGenUtil.rechercher((ClassMAPTable)mail, null, null, "");
                if (tabMail.Length > 0)
                {
                    retour = new string[tabMail.Length];
                    for (int i = 0; i < tabMail.Length; i++)
                    {
                        retour[i] = tabMail[i].getVal();
                    }
                }
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw;
            }
            return retour;
        }

        public static string getHeureFromTimestamp(Timestamp heure)
        {
            string ora = completerInt(2, heure.getHours());
            string min = completerInt(2, heure.getMinutes());
            string sec = completerInt(2, heure.getSeconds());
            return ora + ":" + min + ":" + sec;
        }

        public static int getDiffYears(JDate first, JDate last)
        {
            Calendar a = getCalendar(first);
            Calendar b = getCalendar(last);
            int diff = b.get(1) - a.get(1);
            if (a.get(2) > b.get(2) || (a
              .get(2) == b.get(2) && a.get(5) > b.get(5)))
            {
                diff--;
            }
            return diff;
        }

        public static Calendar getCalendar(JDate date)
        {
            Calendar cal = Calendar.getInstance(Locale.US);
            cal.setTime(date);
            return cal;
        }

        public static string getAnneePeriode(string periode)
        {
            if (periode.length() != 6)
            {
                throw new Exception("Format periode invalide");
            }
            return periode.substring(0, 4);
        }

        public static string getMoisPeriode(string periode)
        {
            if (periode.length() != 6)
            {
                throw new Exception("Format periode invalide");
            }
            return periode.substring(4, 6);
        }

        public static string getPeriode(JDate daty)
        {
            int mois = getMois(daty);
            string periode = "";
            if (mois >= 1 && mois <= 3)
            {
                periode = periode + getAnnee(daty) + "01";
            }
            if (mois >= 4 && mois <= 6)
            {
                periode = periode + getAnnee(daty) + "02";
            }
            if (mois >= 7 && mois <= 9)
            {
                periode = periode + getAnnee(daty) + "03";
            }
            if (mois >= 10 && mois <= 12)
            {
                periode = periode + getAnnee(daty) + "04";
            }
            return periode;
        }

        public static string[] getMoisPeriode2(string periode)
        {
            string[] ret = new string[3];
            string trimestre = periode.substring(4);
            switch (trimestre)
            {
                case "01":
                    ret[0] = "01";
                    ret[1] = "02";
                    ret[2] = "03";
                    break;
                case "02":
                    ret[0] = "04";
                    ret[1] = "05";
                    ret[2] = "06";
                    break;
                case "03":
                    ret[0] = "07";
                    ret[1] = "08";
                    ret[2] = "09";
                    break;
                case "04":
                    ret[0] = "10";
                    ret[1] = "11";
                    ret[2] = "12";
                    break;
            }
            return ret;
        }

        public static int comparerHeure(string heureDebut, string heureFin)
        {
            testHeureValide(heureDebut);
            testHeureValide(heureFin);
            string[] HMDebut = heureDebut.split(":");
            string[] HMFin = heureFin.split(":");
            int h1 = Integer.valueOf(HMDebut[0]) * 3600 + 60 * Integer.valueOf(HMDebut[1]);
            int h2 = Integer.valueOf(HMFin[0]) * 3600 + 60 * Integer.valueOf(HMFin[1]);
            if (HMDebut.Length > 2) h1 += Integer.valueOf(HMDebut[2]);
            if (HMFin.Length > 2) h2 += Integer.valueOf(HMFin[2]);
            if (h1 < h2)
            {
                return 1;
            }
            if (h2 < h1)
            {
                return -1;
            }
            return 0;
        }

        public static int ajoutMoisPeriode(int periode, int diff)
        {
            string daty = "01/" + getMoisPeriode(JString.valueOf(periode)) + "/" + getAnneePeriode(JString.valueOf(periode));
            Date datySql = stringDate(daty);
            Date dt = ajoutMoisDate(datySql, diff);
            string annee = getAnnee(datetostring(dt));
            string mois = getMois(datetostring(dt));
            int retour = stringToInt(annee + mois);
            return retour;
        }

        public static string ajoutMoisPeriode(string periode, int diff)
        {
            int retour = ajoutMoisPeriode(stringToInt(periode), diff);
            return JString.valueOf(retour);
        }

        public static string incrementLettre(char[] lettreInit)
        {
            char[] lettre = lettreInit;
            for (int i = lettre.Length - 1; i >= 0; i--)
            {
                for (char j = 'a'; j <= 'z'; j = (char)(j + 1))
                {
                    if (lettre[i] == j && j == 'z')
                    {
                        lettre[i] = 'a';
                    }
                    else if (lettre[i] == j && j < 'z')
                    {
                        char tmp = j;
                        tmp = (char)(tmp + 1);
                        lettre[i] = tmp;
                        return new string(lettre);
                    }
                }
            }
            return null;
        }

        public static int calculeAge(Date naissance)
        {
            int age = getAneeEnCours() - getAnnee(naissance);
            Date temp = new Date(naissance.getYear(), naissance.getMonth(), naissance.getDay());
            temp.setYear(getAneeEnCours() - 1900);
            if (dateDuJourSql().compareTo(temp) < 0)
            {
                age--;
            }
            return age;
        }

        public static int calculeAge(string date)
        {
            return calculeAge(stringDate(date));
        }

        public static bool possedeDoublon(string[] input)
        {
            for (int i = 0; i < input.Length; i++)
            {
                for (int j = 0; j < input.Length; j++)
                {
                    if (input[i].equals(input[j]) && i != j)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static int calculeAge(Date naissance, Date parrapport)
        {
            int rapport = getAnnee(parrapport);
            int age = rapport - getAnnee(naissance);
            Date temp = new Date(naissance.getTime());
            temp.setYear(rapport - 1900);
            if (parrapport.compareTo(temp) < 0)
            {
                age--;
            }
            return age;
        }

        public static int getTrimestreByMois(int mois)
        {
            if (mois <= 3)
                return 1;
            if (mois > 3 && mois <= 6)
                return 2;
            if (mois > 6 && mois <= 9)
                return 3;
            if (mois > 9 && mois <= 12)
            {
                return 4;
            }
            return 0;
        }

        public static string[] enleverNulouVide(string[] array)
        {
            List<string> list = new List<string>();
            foreach (string s in array)
            {
                if (s != null && s.length() > 0)
                {
                    list.add(s);
                }
            }
            array = list.toArray(new string[list.size()]);
            return array;
        }

        public static int calculNbreJourOuvrable(string mois, string annee)
        {
            Date startDate = new Date(Integer.valueOf(annee) - 1900, Integer.valueOf(mois) - 1, 1);
            string dates = getLastDayOfDate("01/" + mois + "/" + annee);
            JDate endDate = stringToDate("yyyy-MM-dd", dates);
            Calendar startCal = Calendar.getInstance();
            startCal.setTime(startDate);
            Calendar endCal = Calendar.getInstance();
            endCal.setTime(endDate);
            int workDays = 0;
            if (startCal.getTimeInMillis() > endCal.getTimeInMillis())
            {
                startCal.setTime(endDate);
                endCal.setTime(startDate);
            }
            do
            {
                startCal.add(5, 1);
                if (startCal.get(7) == 7 || startCal
                  .get(7) == 1)
                    continue;
                workDays++;
            }
            while (startCal.getTimeInMillis() <= endCal.getTimeInMillis());
            return workDays;
        }

        public static Date getDateAvant(Date d, int ajout)
        {
            GregorianCalendar c = new GregorianCalendar(d.getYear() + 1900, d.getMonth(), d.getDate());
            c.set(5, c.get(5) + ajout);
            JDate dt = c.getTime();
            return new Date(dt.getTime());
        }

        public static Date[] convertIntervaleToListDate(Date dmin, Date dmax)
        {
            List<Date> v = new List<Date>();
            int i = 0;
            while (true)
            {
                Date d1 = getDateAvant(dmin, i);
                if (compareDaty(d1, dmax) != 0)
                {
                    v.add(d1);
                    i++; continue;
                }
                break;
            }
            v.add(dmax);
            Date[] res = new Date[v.size()];
            v.copyInto(res);
            return res;
        }

        public static int getEcheance(int mois)
        {
            int ret = 0;
            if (mois == 1 || mois == 4 || mois == 7 || mois == 10)
            {
                ret = 1;
            }
            else if (mois == 2 || mois == 5 || mois == 8 || mois == 11)
            {
                ret = 2;
            }
            else if (mois == 3 || mois == 6 || mois == 9 || mois == 12)
            {
                ret = 3;
            }
            return ret;
        }

        public static string dateEnFrancais(JDate date)
        {
            DateFormat format = DateFormat.getInstance();
            DateFormat format_fr = DateFormat.getDateInstance(0, Locale.FRENCH);
            return format_fr.format(date);
        }

        public static bool comparerObjet(object[] liste)
        {
            bool ret = true;
            for (int i = 0; i < liste.Length; i++)
            {
                if (!liste[0].Equals(liste[i]))
                {
                    ret = false;
                    break;
                }
            }
            return ret;
        }

        public static bool validerHeureMinute(string timeString)
        {
            if (timeString.length() != 5)
            {
                return false;
            }
            if (!timeString.substring(2, 3).equals(":"))
            {
                return false;
            }
            int hour = validateNumber(timeString.substring(0, 2));
            int minute = validateNumber(timeString.substring(3, 5));
            if (hour < 0 || hour >= 24)
            {
                return false;
            }
            if (minute < 0 || minute >= 60)
            {
                return false;
            }
            return true;
        }

        private static int validateNumber(string numberString)
        {
            try
            {
                int number = Integer.valueOf(numberString);
                return number;
            }
            catch (NumberFormatException)
            {
                return -1;
            }
        }

        public static int calculeAgeDate(Date naissance, Date dateRepere)
        {
            int age = getAneeEnCours() - getAnnee(naissance);
            Date temp = new Date(naissance.getYear(), naissance.getMonth(), naissance.getDay());
            temp.setYear(getAneeEnCours() - 1900);
            if (dateRepere.compareTo(temp) < 0)
            {
                age--;
            }
            return age;
        }

        public static double truncateDouble(double number, int numDigits)
        {
            double result = number;
            string arg = "" + JString.valueOf(number);
            int idx = arg.indexOf('.');
            if (idx != -1 &&
              arg.length() > idx + numDigits)
            {
                arg = arg.substring(0, idx + numDigits + 1);
                result = JDouble.parseDouble(arg);
            }
            return result;
        }

        public static double arrondirDecimalWithMode(double a, string pattern, RoundingMode mode)
        {
            DecimalFormat df = new DecimalFormat(pattern);
            df.setRoundingMode(mode);
            string format = df.format(a).replace(",", ".");
            return JDouble.valueOf(format);
        }

        public static string convertJour8hEnJourHeureMinute(double jour)
        {
            string result = "";
            if (jour > 0.0D)
            {
                int j_part_ent = (int)jour;
                result = j_part_ent + "j";
                double j_part_dec = jour - j_part_ent;
                double heure = j_part_dec * 8.0D;
                int h_part_ent = (int)heure;
                result = result + " " + h_part_ent + "h";
                double h_part_dec = heure - h_part_ent;
                double minute = h_part_dec * 60.0D;
                int m_part_ent = (int)minute;
                result = result + " " + m_part_ent + "min";
            }
            return result;
        }

        public static Timestamp convertStringToTimestampHour(string val, string separator)
        {
            string[] tab = val.split(separator);
            if (tab.Length < 3)
            {
                throw new Exception("Format heure invalide");
            }
            int hour = Integer.valueOf(tab[0]);
            int min = Integer.valueOf(tab[1]);
            int sec = Integer.valueOf(tab[2]);
            return new Timestamp(0, 0, 0, hour, min, sec, 0);
        }

        public static string getCurrentHeure()
        {
            Calendar cal = Calendar.getInstance();
            SimpleDateFormat sdf = new SimpleDateFormat("HH:mm:ss");
            string ret = sdf.format(cal.getTime()).toString();
            return ret;
        }

        public static bool testMemeMois(JDate d1, JDate d2)
        {
            return (getMois(d1) == getMois(d2) && getAnnee(d1) == getAnnee(d2));
        }

        public static string getDateSansSeparateur(string daty)
        {
            string jour = getJour(daty);
            string mois = getMois(daty);
            string annee = getAnnee(daty);
            return jour + mois + annee;
        }

        public static string getDateEnLettre(string daty)
        {
            string jour = getJour(daty);
            jour = ChiffreLettre.convertIntToString(Integer.valueOf(jour)).toUpperCase();
            string mois = nbToMois(Integer.valueOf(getMois(daty))).toUpperCase();
            string annee = getAnnee(daty);
            return jour + " " + mois + " " + annee;
        }

        public static bool isValidDate(string input, string format)
        {
            bool valid = false;
            try
            {
                if (!input.isEmpty())
                {
                    SimpleDateFormat dateFormat = new SimpleDateFormat(format);
                    JDate output = dateFormat.parse(input);
                    valid = dateFormat.format(output).equals(input);
                }
            }
            catch (Exception)
            {
                valid = false;
            }
            return valid;
        }

        public static string getHeureLettre(string heure)
        {
            string[] heuresplit = heure.split(":");
            if (heuresplit[0].compareToIgnoreCase("01") == 0 || heuresplit[0].compareToIgnoreCase("00") == 0)
            {
                heuresplit[0] = ChiffreLettre.convertIntToString(Integer.valueOf(heuresplit[0])).toUpperCase() + "E HEURE ";
            }
            else if (heuresplit[0].compareToIgnoreCase("21") == 0)
            {
                heuresplit[0] = ChiffreLettre.convertIntToString(Integer.valueOf(heuresplit[0])).toUpperCase() + "E HEURES ";
            }
            else
            {
                heuresplit[0] = ChiffreLettre.convertIntToString(Integer.valueOf(heuresplit[0])).toUpperCase() + " HEURES ";
            }
            if (heuresplit[1].compareToIgnoreCase("00") == 0)
            {
                heuresplit[1] = "";
            }
            else if (heuresplit[1].compareToIgnoreCase("01") == 0)
            {
                heuresplit[1] = "ET " + ChiffreLettre.convertIntToString(Integer.valueOf(heuresplit[1])).toUpperCase() + "E MINUTE";
            }
            else
            {
                heuresplit[1] = "ET " + ChiffreLettre.convertIntToString(Integer.valueOf(heuresplit[1])).toUpperCase() + " MINUTES";
            }
            return heuresplit[0] + heuresplit[1];
        }

        public static double arrondiInf(double k)
        {
            return arrondirDecimalWithMode(k, "#", RoundingMode.DOWN);
        }

        public static int arrondiSupEntier(double k)
        {
            return (int)Math.Ceiling(k);
        }

        public int getHeure(string heure)
        {
            if (heure == null || heure.isEmpty()) return 0;
            string[] heuresplit = heure.split(":");
            if (heuresplit.Length > 1) return stringToInt(heuresplit[0]);
            return 0;
        }

        public static JDate castString2Date(string dateString)
        {
            DateFormat formatter = new SimpleDateFormat("dd-MM-yyyy");
            JDate date = formatter.parse(dateString);
            return date;
        }

        public static long getDateDiff(JDate date1, JDate date2, TimeUnit timeUnit)
        {
            long diffInMillies = date2.getTime() - date1.getTime();
            return timeUnit.convert(diffInMillies, TimeUnit.MILLISECONDS);
        }

        public static JDate modifyDate(string inputDate)
        {
            JDate date = (new SimpleDateFormat("yyyy-MM-dd")).parse(inputDate);
            return date;
        }

        public static string splitDate(string date)
        {
            string[] split = date.split("/");
            return split[2] + "-" + split[1] + "-" + split[0];
        }

        public static List<string> getListDateBetween2Date(string date1, string date2)
        {
            List<string> result = new List<string>();
            JDate fromDate = modifyDate(splitDate(date1));
            JDate toDate = modifyDate(splitDate(date2));
            Calendar cal = Calendar.getInstance();
            cal.setTime(fromDate);
            result.add(date1);
            while (cal.getTime().before(toDate))
            {
                cal.add(5, 1);
                if (cal.get(7) != 7 && cal
                  .get(7) != 1)
                {
                    result.add((new SimpleDateFormat("dd/MM/yyyy")).format(cal.getTime()));
                }
            }
            return result;
        }

        public static string[] listJours()
        {
            return new string[] { "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi", "Dimanche" };
        }

        public static string champNullToTiret(string nul)
        {
            if (nul == null)
                return "-";
            if (nul.compareToIgnoreCase("null") == 0)
                return "-";
            if (nul.compareToIgnoreCase("") == 0)
            {
                return "-";
            }
            return nul;
        }

        public static string anneeSuivantDateDuJour()
        {
            string daty = dateDuJour();
            string[] split = daty.split("/");
            int anneeSuiv = Integer.parseInt(split[2]) + 1;
            string val = split[0] + "/" + split[1] + "/" + anneeSuiv;
            return val;
        }

        public static double convertirM3enLitre(string q)
        {
            if (q.contains("mc"))
            {
                string[] val = split(q, "mc");
                if (val.Length >= 1)
                {
                    return stringToDouble(val[0]) * 1000.0D;
                }
            }
            return stringToDouble(q);
        }

        public static string escapeSQLString(string s)
        {
            if (s == null)
            {
                return null;
            }
            StringBuilder escapedText = new StringBuilder();
            for (int i = 0; i < s.length(); i++)
            {
                char currentChar = s.charAt(i);
                switch (currentChar)
                {
                    case '\'':
                        escapedText.append("''");
                        break;
                    default:
                        escapedText.append(currentChar); break;
                }
            }
            return escapedText.toString();
        }

        public static string separateurMillier(string valeur)
        {
            return separateurMillier(' ', valeur);
        }

        public static string separateurMillier(char separateur, string valeur)
        {
            double val = 0.0D;
            // \p{Digit} Java = [0-9]
            if (valeur.matches("[0-9]+"))
            {
                val = JDouble.valueOf(valeur);
            }
            else
            {
                return valeur;
            }
            DecimalFormat format = new DecimalFormat("000,000");
            DecimalFormatSymbols s = format.getDecimalFormatSymbols();
            s.setGroupingSeparator(separateur);
            format.setDecimalFormatSymbols(s);
            return format.format(val);
        }

        public static int getDiffMoisPrecis(Date dateMax, Date dateMin)
        {
            try
            {
                int moisdifference = diffMoisDaty(dateMax, dateMin);
                Calendar cal = Calendar.getInstance();
                cal.setTime(dateMax);
                int dayMax = cal.get(5);
                cal.setTime(dateMin);
                int dayMin = cal.get(5);
                int jour = dayMax - dayMin;
                if (jour <= 0) { }
                return moisdifference;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static string splitClassName(string arg)
        {
            try
            {
                string[] res = arg.split("\\.");
                return res[res.Length - 1];
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<string> genererDatesEntre(string date1, string date2)
        {
            string[] jourFerie = new string[0];
            Date startdate = new Date(stringToDate("dd/MM/yyyy", date1).getTime());
            Date enddate = new Date(stringToDate("dd/MM/yyyy", date2).getTime());
            Calendar enddateone = Calendar.getInstance();
            enddateone.setTime(enddate);
            enddateone.add(5, 1);
            List<Date> jourFerieDate = new List<Date>();
            for (int i = 0; i < jourFerie.Length; i++)
            {
                jourFerieDate.add(new Date(stringToDate("dd/MM/yyyy", jourFerie[i]).getTime()));
            }
            List<Date> dates = new List<Date>();
            Calendar calendar = new GregorianCalendar();
            calendar.setTime(startdate);
            while (calendar.getTime().before(enddateone.getTime()))
            {
                JDate result = calendar.getTime();
                Date dateToAdd = new Date(result.getTime());
                if (dayOfDate(dateToAdd) != 1 && dayOfDate(dateToAdd) != 7 &&
                  !jourFerieDate.contains(dateToAdd))
                {
                    dates.add(dateToAdd);
                }
                calendar.add(5, 1);
            }
            List<string> listResult = new List<string>();
            for (int j = 0; j < dates.size(); j++)
            {
                listResult.add(formatterDaty(dates.get(j)));
            }
            return listResult;
        }

        public static string getAWhereIn(string[] val, string column)
        {
            string query = "";
            try
            {
                if (val.Length == 0)
                {
                    throw new Exception("La valeur de la selection multiple est vide.");
                }
                query = query + " AND " + column + " IN (";
                query = query + "'" + val[0] + "'";
                for (int i = 1; i < val.Length; i++)
                {
                    query = query + ",'" + val[i] + "'";
                }
                query = query + ") ";
            }
            catch (Exception)
            {
                throw;
            }
            return query;
        }

        public static string getAWhereIn(ClassMAPTable[] val, string column, string attributDansVal)
        {
            string query = "";
            try
            {
                if (val.Length == 0)
                {
                    throw new Exception("La valeur de la selection multiple est vide.");
                }
                query = query + " AND " + column + " IN (";
                query = query + "'" + JString.valueOf(CGenUtil.getValeurFieldByMethod(val[0], attributDansVal) ?? throw new NullReferenceException()) + "'";
                for (int i = 1; i < val.Length; i++)
                {
                    query = query + ",'" + JString.valueOf(CGenUtil.getValeurFieldByMethod(val[i], attributDansVal) ?? throw new NullReferenceException()) + "'";
                }
                query = query + ") ";
            }
            catch (Exception)
            {
                throw;
            }
            return query;
        }

        public static bool estJourOuvrable(Date daty)
        {
            bool result = false;
            if (dayOfDate(daty) != 1 && dayOfDate(daty) != 7)
            {
                result = true;
            }
            return result;
        }

        public static Date getDebutSemaine(Date d)
        {
            DateOnly aujourdHui = d.toLocalDate();
            // TemporalAdjusters.previousOrSame(DayOfWeek.MONDAY)
            int recul = ((int)aujourdHui.DayOfWeek + 6) % 7;
            DateOnly debutSemaine = aujourdHui.AddDays(-recul);
            return Date.valueOf(debutSemaine);
        }

        public static string getDebutSemaineString()
        {
            return formatterDaty(getDebutSemaine(dateDuJourSql()));
        }

        public static string getFinSemaineString()
        {
            return formatterDaty(ajoutJourDate(getDebutSemaine(dateDuJourSql()), 6));
        }

        public string getJourDeLaSemaineDate(string daty)
        {
            try
            {
                Date d = stringDate(daty);
                int jourdelasemaine = d.getDay();
                string result = "-";
                switch (jourdelasemaine)
                {
                    case 1:
                        result = "Lundi";
                        break;
                    case 2:
                        result = "Lundi";
                        break;
                    case 3:
                        result = "Lundi";
                        break;
                    case 4:
                        result = "Lundi";
                        break;
                    case 5:
                        result = "Lundi";
                        break;
                }
                return result;
            }
            catch (Exception exc)
            {
                exc.printStackTrace();
                throw;
            }
        }

        public static Date getDateAnneeProchaine(Date arg)
        {
            Date result = null;
            try
            {
                Calendar cal = Calendar.getInstance();
                cal.setTime(arg);
                int day = cal.get(5);
                int year = cal.get(1);
                int mois = getMoisEnCoursReel();
                string date_s = (day - 1) + "/" + mois + "/" + (year + 1);
                result = string_date("dd/MM/yyyy", date_s);
            }
            catch (Exception)
            {
                throw;
            }
            return result;
        }

        public static string formatDateRecherche(string date)
        {
            string result = "";
            if ((date.contains("/") & (stringDate(date) != null)))
            {
                string[] split = date.split("/");
                result = split[2] + "-" + split[1] + "-" + split[0];
                return result;
            }
            return date;
        }

        public static bool estNumerique(string lettreChiffre)
        {
            char[] lc = lettreChiffre.toCharArray();
            foreach (char c in lc)
            {
                if (!Character.isDigit(c))
                {
                    return false;
                }
            }
            return true;
        }

        public static Date lastDayOfMonth(Date daty)
        {
            Calendar c = Calendar.getInstance();
            c.setTime(daty);
            c.set(5, c.getActualMaximum(5));
            return new Date(c.getTimeInMillis());
        }

        public static string separerEnMillier(string nombre)
        {
            string s = "";
            char[] tab = nombre.toCharArray();
            int k = 1;
            for (int i = tab.Length - 1; i >= 0; i--)
            {
                char t = tab[i];
                s = JString.valueOf(t) + s;
                if (k == 3)
                {
                    s = " " + s;
                    k = 1;
                }
                else
                {
                    k++;
                }
            }
            return s;
        }

        public static int getNumeroPage(int indice, int n)
        {
            int k = 1;
            while (k > 0)
            {
                if (indice < k * n)
                {
                    return k + 1;
                }
                k++;
            }
            return 2;
        }

        public static int genererNouveauNumero(int indice, int n)
        {
            int k = 1;
            while (k > 0)
            {
                if (indice < k * n)
                {
                    return k * n + 2;
                }
                k++;
            }
            return 2;
        }

        public static string getParametreAnnee()
        {
            Connection conn = null;
            try
            {
                conn = (new UtilDB()).GetConn();
                TypeObjet o = new TypeObjet();
                o.setNomTable("configuration");
                TypeObjet[] list = (TypeObjet[])CGenUtil.rechercher((ClassMAPTable)o, null, null, conn, " AND ID = 'PRM00001'");
                if (list != null && list.Length != 0)
                {
                    return list[0].getVal();
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
            }
            finally
            {
                if (conn != null)
                {
                    try
                    {
                        conn.close();
                    }
                    catch (Exception e)
                    {
                        e.printStackTrace();
                    }
                }
            }
            return getAnneeEnCours();
        }

        public static int getMillenismeAnnee(string annee)
        {
            return stringToInt(annee.substring(2));
        }

        public static string[] formerTableauGroupe(string val1, string val2)
        {
            string[] retour = null;
            if ((val1 == null || val1.compareToIgnoreCase("") == 0 || val1.compareToIgnoreCase("-") == 0) && val2 != null && val2
              .compareToIgnoreCase("") != 0)
            {
                retour = new string[1];
                retour[0] = val2;
                return retour;
            }
            if ((val2 == null || val2.compareToIgnoreCase("") == 0) && val1 != null && val1
              .compareToIgnoreCase("") != 0)
            {
                retour = new string[1];
                retour[0] = val1;
                return retour;
            }
            if ((val2 == null || val2.compareToIgnoreCase("") == 0) && (val1 == null || val1
              .compareToIgnoreCase("") == 0))
            {
                return null;
            }
            retour = new string[2];
            retour[0] = val1;
            retour[1] = val2;
            return retour;
        }

        public static string TraitementMots(string mots)
        {
            string motsApres = "";
            int longueurMots = mots.length();
            int resteDivision = longueurMots % 4;
            int nbDivision = longueurMots / 4 + 1;
            for (int i = 0; i < nbDivision; i++)
            {
                if (resteDivision == 0 && i < nbDivision - 1)
                {
                    motsApres = (i == nbDivision - 2) ? (motsApres + "<div>" + mots.substring(i * 4, longueurMots) + "</div>") : (motsApres + "<div>" + mots.substring(i * 4, i * 4 + 4) + "-</div>");
                }
                if (resteDivision > 0)
                {
                    motsApres = (i == nbDivision - 1) ? (motsApres + "<div>" + mots.substring(i * 4, i * 4 + resteDivision) + "</div>") : (motsApres + "<div>" + mots.substring(i * 4, i * 4 + 4) + "-</div>");
                }
            }
            return motsApres;
        }

        public static string TraitementMotsVerticale(string mots)
        {
            string motsApres = "";
            int longueurMots = mots.length();
            int nbDivision = longueurMots / 4 + 1;
            for (int i = 0; i < nbDivision; i++)
            {
                motsApres = motsApres + motsApres + "<div>" + mots.substring(i, i + 1) + "</div>";
            }
            return motsApres;
        }

        public static double[] calculValeur(double na, double nc, double ma, double mc)
        {
            double[] coef = new double[2];
            while (true)
            {
                if (((na > ma) & (nc < mc)))
                {
                    nc += 0.01D;
                    na -= 0.01D; continue;
                }
                break;
            }
            coef[0] = na;
            coef[1] = nc;
            return coef;
        }

        public static string getValPourcentage(string valeur)
        {
            return null;
        }

        public static string remplacePourcentage(string valeur)
        {
            string retour = "";
            if (valeur == null)
            {
                return "";
            }
            char[] val = new char[valeur.length()];
            val = valeur.toCharArray();
            int taille = val.Length;
            if (valeur.compareToIgnoreCase("") == 0)
            {
                return "";
            }
            if (valeur.compareToIgnoreCase("%") == 0 || valeur == null)
            {
                return "%25";
            }
            retour = remplaceMot(valeur, "%", "%25");
            retour = remplaceMot(retour, " ", "%20");
            return retour;
        }

        public static string[] getBorneAnneeEnCours()
        {
            return null;
        }

        public static bool checkNumber(string requested)
        {
            bool numeric = true;
            try
            {
                double double_ = JDouble.parseDouble(requested);
            }
            catch (NumberFormatException)
            {
                numeric = false;
            }
            return numeric;
        }

        public static string getStringAC(string ac)
        {
            string finals = "";
            if (ac.indexOf("_") > 0)
            {
                string[] tab = ac.split("_");
                for (int i = 0; i < tab.Length - 1; i++)
                {
                    finals = finals + tab[i] + "_";
                }
            }
            return finals;
        }

        public static string completerIntFin(int longuerChaine, int nombre)
        {
            string zero = null;
            zero = "";
            for (int i = 0; i < longuerChaine - JString.valueOf(nombre).length(); i++)
            {
                zero = JString.valueOf(JString.valueOf(zero)).concat("0");
            }
            return JString.valueOf(JString.valueOf(nombre)) + JString.valueOf(zero);
        }

        public static string completerIntFin(int longuerChaine, string nombre2)
        {
            string zero = null;
            zero = "";
            for (int i = 0; i < longuerChaine - nombre2.length(); i++)
            {
                zero = JString.valueOf(JString.valueOf(zero)).concat("0");
            }
            return nombre2 + JString.valueOf(zero);
        }

        public static bool isNumeric(string strNum)
        {
            try
            {
                double d = JDouble.parseDouble(strNum);
            }
            catch (Exception nfe) when (nfe is NumberFormatException || nfe is NullReferenceException)
            {
                return false;
            }
            return true;
        }

        public static string escapeHtml(string value)
        {
            if (value == null) return "";
            return StringEscapeUtils.escapeHtml4(value).replace("'", "&#39;");
        }

        public static bool isChampNumerique(Champ c)
        {
            if (c == null) return false;
            string typeJava = c.getTypeJava();
            string typeSql = c.getTypeColonne();
            if (typeJava != null)
            {
                string t = typeJava.toLowerCase(Locale.ROOT);
                if (t.equals("int") || t.equals("short") || t.equals("byte") || t.contains("integer") || t.contains("double") || t
                  .contains("float") || t.contains("long") || t.contains("bigdecimal") || t.contains("number"))
                {
                    return true;
                }
            }
            if (typeSql != null && typeSql.equalsIgnoreCase("Number"))
            {
                return true;
            }
            return false;
        }

        public static bool isChampTexte(Champ c)
        {
            if (c == null) return false;
            string typeJava = c.getTypeJava();
            string typeSql = c.getTypeColonne();
            if (typeJava != null)
            {
                string t = typeJava.toLowerCase(Locale.ROOT);
                if (t.contains("date") || t.contains("time") || t.contains("calendar"))
                {
                    return false;
                }
            }
            if (typeSql != null)
            {
                string s = typeSql.toLowerCase(Locale.ROOT);
                if (s.contains("date") || s.contains("time") || s.contains("timestamp"))
                {
                    return false;
                }
            }
            if (isChampNumerique(c))
            {
                return false;
            }
            return true;
        }

        public static string[] transformerLangue(string[] mots, string lang)
        {
            ResourceBundle RB = ResourceBundle.getBundle("text", new CultureInfo(lang));
            string[] ret = new string[mots.Length];
            for (int i = 0; i < mots.Length; i++)
            {
                ret[i] = RB.getString(mots[i]);
            }
            return ret;
        }

        public static string completerIntFin(int longuerChaine, string nombre2, int nbr)
        {
            string rpad = "";
            for (int i = 0; i < longuerChaine - nombre2.length(); i++)
            {
                rpad = rpad.concat(JString.valueOf(nbr));
            }
            return nombre2 + JString.valueOf(rpad);
        }

        public static Date ajoutHeureDate(Date date, int nbheures)
        {
            Calendar calendar = Calendar.getInstance();
            calendar.setTime(date);
            calendar.add(11, nbheures);
            return new Date(calendar.getTime().getTime());
        }

        public static double string_to_double(string requested)
        {
            double res = 0.0D;
            if (requested == null || requested.equals(""))
            {
                throw new Exception("Au moin un champ est vide");
            }
            res = JDouble.valueOf(requested);
            return res;
        }

        public static int getJourDateNombre(Date daty)
        {
            Calendar cal = Calendar.getInstance();
            cal.setTime(daty);
            int day = cal.get(7);
            return day;
        }

        public static int getWeekOfMonthFromDate(Date date)
        {
            Calendar ca1 = Calendar.getInstance();
            ca1.set(getAnnee(date), getMois(date) - 1, date.getDate());
            ca1.setMinimalDaysInFirstWeek(1);
            int wk = ca1.get(4);
            return wk;
        }

        public static SortedDictionary<int, List<Date>> getListWeekWithDate(int mois, int annee)
        {
            SortedDictionary<int, List<Date>> liste = new SortedDictionary<int, List<Date>>();
            Date dateDebut = string_date("dd/MM/yyyy", "01/" + mois + "/" + annee);
            int lastDay = getLastDayOfDateSQL(dateDebut).getDate();
            Date tmp = new Date(dateDebut.getTime());
            for (int i = 1; i <= lastDay; i++)
            {
                int wk = getWeekOfMonthFromDate(tmp);
                if (!liste.containsKey(wk))
                {
                    liste.put(wk, new List<Date>());
                    ((List<Date>)liste.get(wk)).add(tmp);
                }
                else
                {
                    ((List<Date>)liste.get(wk)).add(tmp);
                }
                tmp = ajoutJourDate(tmp, 1);
            }
            return liste;
        }

        private static double roundConge(double value)
        {
            double result;
            if (value < 0.5D)
            {
                result = 0.0D;
            }
            else if (value >= 0.5D && value < 1.0D)
            {
                result = 0.5D;
            }
            else if (value >= 1.0D && value < 1.5D)
            {
                result = 1.0D;
            }
            else if (value >= 1.5D && value < 2.0D)
            {
                result = 1.5D;
            }
            else if (value >= 2.0D && value < 2.5D)
            {
                result = 2.0D;
            }
            else
            {
                result = 2.5D;
            }
            return result;
        }

        public static double calculerProrataCongeUp(Date daty)
        {
            double prorata = 0.0D;
            if (daty != null)
            {
                Calendar cal = Calendar.getInstance();
                cal.setTime(daty);
                int jour = cal.get(5);
                string lastDayString = getLastDayOfDate(daty);
                Date lastDay = stringDate(formatterDaty(lastDayString));
                cal.setTime(lastDay);
                int lastjour = cal.get(5);
                prorata = (lastjour - jour + 1) * 2.5D / lastjour;
            }
            return roundConge(prorata);
        }

        public static double calculerProrataCongeUp(Date daty1, Date daty2)
        {
            double prorata = 0.0D;
            if (daty1 != null && daty2 != null)
            {
                Calendar cal = Calendar.getInstance();
                cal.setTime(daty1);
                int jour = cal.get(5);
                cal.setTime(daty2);
                int lastjour = cal.get(5);
                prorata = (lastjour - jour + 1) * 2.5D / lastjour;
            }
            return roundConge(prorata);
        }

        public static double calculerProrataCongeDown(Date daty)
        {
            double prorata = 0.0D;
            if (daty != null)
            {
                Calendar cal = Calendar.getInstance();
                cal.setTime(daty);
                double jour = cal.get(5);
                string lastDayString = getLastDayOfDate(daty);
                Date lastDay = stringDate(formatterDaty(lastDayString));
                cal.setTime(lastDay);
                double lastjour = cal.get(5);
                prorata = jour * 2.5D / lastjour;
            }
            return roundConge(prorata);
        }

        public static bool isDouble(string arg)
        {
            try
            {
                JDouble.parseDouble(arg);
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }

        public static bool isNumber(string requested)
        {
            bool numeric = true;
            try
            {
                double double_ = JDouble.parseDouble(requested);
            }
            catch (NumberFormatException)
            {
                throw new Exception("Champ " + requested + " doit etre un nombre");
            }
            return numeric;
        }

        public static Date getDebutDuMoisByMoisAnnee(int mois, int annee)
        {
            return new Date(annee - 1900, mois - 1, 1);
        }

        public static Date getFinDuMoisByMoisAnnee(int mois, int annee)
        {
            return lastDayOfMonth(getDebutDuMoisByMoisAnnee(mois, annee));
        }

        public static Date getFinDuMoisByMoisAnnee(string mois, string annee)
        {
            return lastDayOfMonth(getDebutDuMoisByMoisAnnee(stringToInt(mois), stringToInt(annee)));
        }

        public static bool contientIgnoreCase(string valeurCible, string filtre)
        {
            string valCibleupper = valeurCible.toUpperCase();
            if (filtre == null || filtre.compareToIgnoreCase("%") == 0) return true;
            string filtreUpper = filtre.toUpperCase();
            if (filtreUpper.startsWith("%") && !filtreUpper.endsWith("%"))
            {
                filtreUpper.substring(1);
                if (valCibleupper.endsWith(filtre)) return true;
            }
            else if (!filtreUpper.startsWith("%") && filtreUpper.endsWith("%") == true)
            {
                filtreUpper.substring(0, filtreUpper.length());
                if (valCibleupper.startsWith(filtreUpper)) return true;
            }
            else if (filtreUpper.startsWith("%") == true && filtreUpper.endsWith("%") == true)
            {
                filtreUpper.substring(0, filtreUpper.length());
                filtreUpper.substring(1);
                if (valCibleupper.contains(filtreUpper)) return true;
            }
            else if (valCibleupper.compareToIgnoreCase(filtreUpper) == 0) { return true; }
            return false;
        }

        public static string stringToTab(string[] s, string quote, string virgule)
        {
            string res = "";
            try
            {
                res = quote + s[0] + quote;
                for (int i = 1; i < s.Length; i++)
                {
                    res = res + virgule + quote + s[i] + quote;
                }
            }
            catch (NumberFormatException ex)
            {
                ex.printStackTrace();
            }
            return res;
        }

        public static string getMaxId(string table)
        {
            string retour = "---";
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                Statement sta = c.createStatement();
                ResultSet res = sta.executeQuery("select max(id) from " + table);
                res.next();
                retour = res.getString(1);
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
            }
            finally
            {
                try
                {
                    c.close();
                }
                catch (SQLException ex)
                {
                    ex.printStackTrace();
                }
            }
            return retour;
        }

        public static Date stringDate(string daty, string format)
        {
            Date sqlDate = dateDuJourSql();
            try
            {
                SimpleDateFormat sdf = new SimpleDateFormat(format);
                JDate date = sdf.parse(daty);
                sqlDate = new Date(date.getTime());
            }
            catch (Exception e)
            {
                Console.WriteLine("Error stringDate :".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
            }
            return sqlDate;
        }

        public static List<Date> getDateInInterval(Date debut, Date fin, string type, int[] jours)
        {
            List<Date> result = new List<Date>();
            Calendar calendar = Calendar.getInstance();
            for (int i = 0; ; i++)
            {
                Date temp = addType(debut, type, i);
                for (int j = 0, k = 0; k < jours.Length; j++)
                {
                    Date temp1 = addDay(temp, j);
                    calendar.setTime(temp1);
                    if (fin.after(temp1) && calendar.get(7) == jours[k])
                    {
                        k++;
                        result.add(copyValue(temp1));
                    }
                    if (fin.before(temp1))
                        break;
                }
                if (fin.before(temp))
                    break;
            }
            return result;
        }

        public static Date copyValue(Date date)
        {
            return new Date(date.getTime());
        }

        public static Date addType(Date date, string type, int amount)
        {
            if (Constante.typeIntervalJour.compareToIgnoreCase(type) == 0)
            {
                return addDay(date, amount);
            }
            if (Constante.typeIntervalHebdo.compareToIgnoreCase(type) == 0)
            {
                return addWeek(date, amount);
            }
            if (Constante.typeIntervalbimensuel.compareToIgnoreCase(type) == 0)
            {
                return addWeek(date, 2 * amount);
            }
            if (Constante.typeIntervalMensuel.compareToIgnoreCase(type) == 0)
            {
                return addMonth(date, amount);
            }
            throw new Exception("Interval non valide !");
        }

        public static Date addDay(Date date, int amount)
        {
            Calendar calendar = Calendar.getInstance();
            calendar.setTime(date);
            calendar.add(5, amount);
            return new Date(calendar.getTime().getTime());
        }

        public static Date addMonth(Date date, int amount)
        {
            Calendar calendar = Calendar.getInstance();
            calendar.setTime(date);
            calendar.add(2, amount);
            return new Date(calendar.getTime().getTime());
        }

        public static Date addWeek(Date date, int amount)
        {
            return addDay(date, 7 * amount);
        }

        public static int[] stringToInt(string[] value)
        {
            int[] ret = new int[value.Length];
            for (int i = 0; i < value.Length; i++)
            {
                ret[i] = stringToInt(value[i]);
            }
            return ret;
        }

        public static bool isWeekEndSunday(Date date)
        {
            Calendar calendar = Calendar.getInstance();
            calendar.setTime(date);
            int dayOfWeek = calendar.get(7);
            return (1 == dayOfWeek);
        }

        public static List<Date> getIntervalleDateNonFerieParType(Date debut, Date fin, string type, string[] jours)
        {
            int[] joursint = stringToInt(jours);
            List<Date> dateinterval = getDateInInterval(debut, fin, type, joursint);
            List<Date> result = new List<Date>();
            int limit = dateinterval.size();
            Console.WriteLine("limit: " + limit);
            for (int i = 0; i < limit; i++)
            {
                Date temp = dateinterval.get(i);
                if (!isWeekEndSunday(temp))
                {
                    result.add(temp);
                }
            }
            return result;
        }

        public static Date stringToSqlDate(string pattern, string daty)
        {
            JDate dateUtil = stringToDate(pattern, daty);
            Date ret = new Date(dateUtil.getTime());
            return ret;
        }

        public static Date getDateDebutDuplication(Date datyinf, int jour)
        {
            while (true)
            {
                if (datyinf.getDay() == jour)
                {
                    return datyinf;
                }
                datyinf = ajoutJourDate(datyinf, 1);
            }
        }

        public static Date[] getListDateDebutDuplication(Date datyinf, int[] jours)
        {
            Date[] list = new Date[jours.Length];
            for (int i = 0; i < jours.Length; i++)
            {
                list[i] = getDateDebutDuplication(datyinf, jours[i]);
            }
            return list;
        }

        public static string incrementLastNumber(string id)
        {
            int underscoreIndex = id.lastIndexOf("_");
            if (underscoreIndex == -1)
            {
                return id;
            }
            string prefix = id.substring(0, underscoreIndex + 1);
            string numberPart = id.substring(underscoreIndex + 1);
            try
            {
                int number = Integer.parseInt(numberPart);
                return prefix + (number + 1);
            }
            catch (NumberFormatException)
            {
                return id;
            }
        }

        public static string formatterDatyPerso(JDate date, string pattern, CultureInfo locale)
        {
            if (date == null) return "";
            if (locale == null) locale = Locale.FRENCH;
            if (pattern == null || pattern.isEmpty()) pattern = "dd/MMM/yyyy";
            try
            {
                SimpleDateFormat fmt = new SimpleDateFormat(pattern, locale);
                string result = fmt.format(date);
                if (locale.Equals(Locale.ENGLISH))
                {
                    result = addEnglishDaySuffix(result, date, pattern);
                }
                return result;
            }
            catch (Exception)
            {
                return (new SimpleDateFormat("dd/MMM/yyyy", locale)).format(date);
            }
        }

        private static string addEnglishDaySuffix(string formattedDate, JDate date, string pattern)
        {
            if (!pattern.contains("d")) return formattedDate;
            int day = Integer.parseInt((new SimpleDateFormat("d")).format(date));
            string suffix = getEnglishDaySuffix(day);
            return formattedDate.replaceFirst("\\b" + day + "\\b", day + suffix);
        }

        private static string getEnglishDaySuffix(int day)
        {
            if (day >= 11 && day <= 13) return "th";
            switch (day % 10)
            {
                case 1:
                    return "st";
                case 2: return "nd";
                case 3: return "rd";
            }
            return "th";
        }

        public static int getPreviousIndex(string[] roles, string current)
        {
            int index = -1;
            for (int i = 0; i < roles.Length; i++)
            {
                if (roles[i].equalsIgnoreCase(current))
                {
                    index = i;
                    break;
                }
            }
            if (index > 0)
            {
                return index - 1;
            }
            return -1;
        }

        public static string getPreviousRole(string[] roles, string current)
        {
            int index = -1;
            for (int i = 0; i < roles.Length; i++)
            {
                if (roles[i].equalsIgnoreCase(current))
                {
                    index = i;
                    break;
                }
            }
            if (index > 0)
            {
                return roles[index - 1];
            }
            return null;
        }

        private static void estValide(string format, string valeur)
        {
            Regex p = JRegex.Get("^(?:" + format + ")\\z");
            if (!p.IsMatch(valeur))
            {
                throw new Exception("Heure non valide");
            }
        }

        public static string checkHeureFormat(string heure)
        {
            string heureValide = heure;
            if (heure != null && !heure.trim().isEmpty())
            {
                string[] timeSplit = heure.split(":");
                string formatHeure = "([01]?[0-9]|2[0-3])";
                string formatMinSec = "[0-5][0-9]";
                estValide(formatHeure, timeSplit[0]);
                estValide(formatMinSec, timeSplit[1]);
                if (timeSplit.Length > 2)
                {
                    estValide(formatMinSec, timeSplit[2]);
                }
                else
                {
                    if (!heure.endsWith(":"))
                    {
                        heureValide = heureValide + ":";
                    }
                    heureValide = heureValide + "00";
                }
            }
            return heureValide;
        }

        public static double parseNombreFrancais(string valeur)
        {
            if (valeur == null || valeur.trim().isEmpty())
            {
                return 0.0D;
            }
            valeur = valeur.replace(" ", "").replace(" ", "");
            valeur = valeur.replace(",", ".");
            return JDouble.parseDouble(valeur);
        }

        public static Dictionary<string, string[]> transformerEtiquetteToMapTotal(ValeurEtiquette[][] data)
        {
            Dictionary<string, string[]> map = new Dictionary<string, string[]>();
            try
            {
                ValeurEtiquette[][] val = data;
                for (int i = 0; i < val.Length; i++)
                {
                    string[] tabString = val[i][(val[i]).Length - 1].getValeur().split("<BR>");
                    for (int k = 0; k < tabString.Length; k++)
                    {
                        tabString[k] = tabString[k].replace(" ", "");
                    }
                    if (!val[i][0].getValeur().trim().isEmpty())
                    {
                        map.put(val[i][0].getValeur(), tabString);
                    }
                }
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw new Exception("Erreur lors de la transformation");
            }
            return map;
        }

        public static Dictionary<string, string[]> transformerEtiquetteToMapTotalMerge(ValeurEtiquette[][] data)
        {
            Dictionary<string, string[]> map = new Dictionary<string, string[]>();
            try
            {
                ValeurEtiquette[][] val = data;
                for (int i = 0; i < val.Length; i++)
                {
                    string[] tabString = val[i][(val[i]).Length - 1].getValeur().split("<BR>");
                    for (int k = 0; k < tabString.Length; k++)
                    {
                        tabString[k] = tabString[k].replace(" ", "");
                    }
                    if (!val[i][0].getValeur().trim().isEmpty())
                    {
                        string key = val[i][0].getValeur();
                        string[] nouveau = tabString;
                        if (map.containsKey(key))
                        {
                            Console.WriteLine("cle = " + key);
                            string[] ancien = map.get(key);
                            int taille = Math.Max(ancien.Length, nouveau.Length);
                            Console.WriteLine("taille = " + taille);
                            string[] fusion = new string[taille];
                            for (int l = 0; l < taille; l++)
                            {
                                double vAncien = 0.0D;
                                double vNouveau = 0.0D;
                                if (l < ancien.Length)
                                {
                                    try { vAncien = parseNombreFrancais(ancien[l]); } catch (Exception) { }
                                }
                                if (l < nouveau.Length)
                                {
                                    try { vNouveau = parseNombreFrancais(nouveau[l]); } catch (Exception) { }
                                }
                                double resultat = vAncien + vNouveau;
                                Console.WriteLine("ancien = " + JString.valueOf(vAncien));
                                Console.WriteLine("nouveau = " + JString.valueOf(vNouveau));
                                fusion[l] = JString.valueOf(resultat);
                            }
                            map.put(key, fusion);
                        }
                        else
                        {
                            map.put(key, nouveau);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw new Exception("Erreur lors de la transformation");
            }
            return map;
        }

        private static DateOnly LocalDateNow()
        {
            var now = new JDate().ToDateTime();
            return new DateOnly(now.Year, now.Month, now.Day);
        }

        public static Date getDebutMois()
        {
            DateOnly now = LocalDateNow();
            DateOnly debut = new DateOnly(now.Year, now.Month, 1);
            return Date.valueOf(debut);
        }

        public static string getDebutMoisString()
        {
            DateOnly now = LocalDateNow();
            DateOnly debut = new DateOnly(now.Year, now.Month, 1);
            return debut.ToString(FORMATTER_PATTERN, CultureInfo.InvariantCulture);
        }

        public static Date getFinMois()
        {
            DateOnly now = LocalDateNow();
            DateOnly fin = new DateOnly(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month));
            return Date.valueOf(fin);
        }

        public static string getFinMoisString()
        {
            DateOnly now = LocalDateNow();
            DateOnly fin = new DateOnly(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month));
            return fin.ToString(FORMATTER_PATTERN, CultureInfo.InvariantCulture);
        }

        public static Dictionary<string, string[]> transformerEtiquetteToMapLigne(ValeurEtiquette[][] data, bool total)
        {
            Dictionary<string, string[]> map = new Dictionary<string, string[]>();
            try
            {
                ValeurEtiquette[][] val = data;
                for (int i = 0; i < val.Length; i++)
                {
                    int ln = (val[i]).Length + (total ? 0 : -1);
                    string[] tabString = new string[(val[i]).Length + (total ? -1 : -2)];
                    for (int j = 1; j < ln; j++)
                    {
                        tabString[j - 1] = val[i][j].getValeur();
                        if (!val[i][0].getValeur().trim().isEmpty())
                        {
                            map.put(val[i][0].getValeur(), tabString);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw;
            }
            return map;
        }

        public static Dictionary<string, string[]> transformerEtiquetteToMapLigne(ValeurEtiquette[][] data)
        {
            return transformerEtiquetteToMapLigne(data, false);
        }

        public static string[] transformerEtiquetteToTab(ValeurEtiquette[][] data)
        {
            return transformerEtiquetteToTab(data, false);
        }

        public static string[] transformerEtiquetteToTab(ValeurEtiquette[][] data, bool total)
        {
            int ln = (data[0]).Length + (total ? -1 : -2);
            string[] tab = new string[ln];
            try
            {
                ValeurEtiquette[][] val = data;
                for (int i = 1; i < (val[0]).Length - 1; i++)
                {
                    string valeur = val[0][i].getValeur();
                    tab[i - 1] = valeur;
                }
                if (total)
                {
                    tab[ln - 1] = "Total";
                }
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw;
            }
            return tab;
        }

        public static string ajoutHeure(string heure, int aAjouterHeure, int aAjouterMin, int aAjouterSec)
        {
            int result = 0;
            string[] hms = split(heure, ":");
            int heureEnSec = stringToInt(hms[0]);
            int minEnSec = stringToInt(hms[1]);
            int seconde = 0;
            if (hms.Length > 2) seconde = stringToInt(hms[2]);
            int secondeFin = seconde + aAjouterSec;
            int minFin = minEnSec + aAjouterMin;
            int heureFin = aAjouterHeure + heureEnSec;
            minFin += secondeFin / 60;
            secondeFin %= 60;
            heureFin += minFin / 60;
            minFin %= 60;
            if (secondeFin < 0)
            {
                int minNeg = secondeFin / 60 + 1;
                minFin -= minNeg;
                secondeFin += 60 * minNeg;
            }
            if (minFin < 0)
            {
                int heureNeg = minFin / 60 + 1;
                heureFin -= heureNeg;
                minFin += 60 * heureNeg;
            }
            return completerInt(2, heureFin) + ":" + completerInt(2, minFin) + ":" + completerInt(2, secondeFin);
        }

        public static bool estTelephoneValide(string phone)
        {
            bool ret = true;
            string[] telephones = phone.split(";");
            if (telephones.Length == 0)
            {
                if (!phone.startsWith("0") || !estNumerique(phone.trim()) || phone.length() < 9)
                {
                    ret = false;
                }
            }
            else
            {
                foreach (string s in telephones)
                {
                    if (!s.startsWith("0") || !estNumerique(s.trim()) || s.length() < 9)
                    {
                        return false;
                    }
                }
            }
            return ret;
        }

        public static double modifPack(double quantiteparpack, double quantite)
        {
            double qte = arrondir(quantite / quantiteparpack, 0);
            qte *= quantiteparpack;
            return qte;
        }

        public static string strCheck(string str)
        {
            if (str == null)
            {
                str = "";
            }
            else
            {
                str = str.trim();
            }
            return str;
        }

        public static bool testHeureValideBool(string heure)
        {
            try
            {
                string result = testHeureValide(heure);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static double extraireChiffres(string str)
        {
            double resultats = 0.0D;
            Regex pattern = JRegex.Get("[0-9]+(?:[,.][0-9]+)?");
            StringBuilder chiffres = new StringBuilder();
            foreach (Match matcher in pattern.Matches(str))
            {
                chiffres.append(matcher.Value);
            }
            try
            {
                resultats = JDouble.parseDouble(chiffres.toString().replace(',', '.'));
            }
            catch (NumberFormatException e)
            {
                resultats = 0.0D;
                e.printStackTrace();
            }
            return resultats;
        }

        public static string testHeureValide2(string heure)
        {
            string replace = null;
            if (heure.contains(":"))
            {
                return transformeHeure(heure);
            }
            if (heure.contains("H"))
            {
                replace = heure.replace("H", ":");
                if (replace.contains("MIN"))
                {
                    replace = replace.replace("MIN", "");
                    return transformeHeure(replace);
                }
                if (replace.contains("MN"))
                {
                    replace = replace.replace("MN", "");
                    return transformeHeure(replace);
                }
                if (replace.contains("M"))
                {
                    replace = replace.replace("M", "");
                    return transformeHeure(replace);
                }
                if ((replace.split(":")).Length == 1)
                {
                    replace = replace + "00";
                }
                return transformeHeure(replace.toString());
            }
            if (heure.contains("h"))
            {
                replace = heure.replace("h", ":");
                if (replace.contains("min"))
                {
                    replace = replace.replace("min", "");
                    return transformeHeure(replace);
                }
                if (replace.contains("mn"))
                {
                    replace = replace.replace("mn", "");
                    return transformeHeure(replace);
                }
                if (replace.contains("m"))
                {
                    replace = replace.replace("m", "");
                    return transformeHeure(replace);
                }
                if ((replace.split(":")).Length == 1)
                {
                    replace = replace + "00";
                }
                return transformeHeure(replace.toString());
            }
            throw new Exception("Heure non valide.");
        }

        public static string replaceDateApresWhere(ClassMAPTable arg)
        {
            string result = "";
            FieldInfo[] fields = arg.getFieldList();
            foreach (FieldInfo column in fields)
            {
                column.setAccessible(true);
                if (column.getType().Equals(typeof(Date)))
                {
                    if (column.get(arg) != null)
                    {
                        result = result + " and " + column.getName() + " = '" + formatterDaty((Date)column.get(arg)) + "'";
                        column.set(arg, (object)null);
                    }
                }
                else if (column.getType().Equals(typeof(Time)) &&
                  column.get(arg) != null)
                {
                    result = result + " and " + column.getName() + " = '" + JString.valueOf(column.get(arg)) + "'";
                    column.set(arg, (object)null);
                }
            }
            return result;
        }

        public static string[] getMailcc(Connection c)
        {
            string[] retour = null;
            try
            {
                List<string> temp = new List<string>();
                TypeObjet mail = new TypeObjet();
                mail.setNomTable("mailcc");
                TypeObjet[] tabMail = (TypeObjet[])CGenUtil.rechercher((ClassMAPTable)mail, null, null, c, "");
                if (tabMail.Length > 0)
                {
                    int i;
                    for (i = 0; i < tabMail.Length; i++)
                    {
                        temp.add(tabMail[i].getVal());
                    }
                    retour = new string[temp.size()];
                    for (i = 0; i < temp.size(); i++)
                    {
                        retour[i] = temp.get(i);
                    }
                }
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw;
            }
            return retour;
        }

        public static string dateCheck(string date1)
        {
            if (date1 == null || date1.trim().isEmpty())
                date1 = dateDuJour();
            return date1;
        }

        public static string getMoisEnCoursReelString()
        {
            return completerInt(2, getMoisEnCoursReel());
        }
    }
}

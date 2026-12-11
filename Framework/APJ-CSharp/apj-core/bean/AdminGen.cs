using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JavaCompat;
using utilitaire;

namespace bean
{
    public class AdminGen
    {
        public static Dictionary<string, ClassMAPTable[]> toHashLinked(ClassMAPTable[] lo, string attrCle)
        {
            Dictionary<string, ClassMAPTable[]> result = new Dictionary<string, ClassMAPTable[]>();
            foreach (ClassMAPTable obj in lo)
            {
                string key = CGenUtil.getValeurInsert(obj, attrCle);
                result.putIfAbsent(key, new ClassMAPTable[0]);
                ClassMAPTable[] currentArray = result.get(key);
                ClassMAPTable[] newArray = new ClassMAPTable[currentArray.Length + 1];
                JSystem.arraycopy(currentArray, 0, newArray, 0, currentArray.Length);
                newArray[currentArray.Length] = obj;
                result.put(key, newArray);
            }
            return result;
        }

        public static Dictionary<string, double> getDataChart(ClassMAPTable[] data, string nomAttr, string nomColValeur)
        {
            Dictionary<string, double> dataChart = new Dictionary<string, double>();
            Dictionary<string, ClassMAPTable[]> hashe = toHashLinked(data, nomAttr);
            foreach (string key in hashe.keySet())
            {
                ClassMAPTable[] groupe = hashe.get(key);
                double somme = calculSommeDouble(groupe, nomColValeur);
                dataChart.put(key, somme);
            }
            return dataChart;
        }

        public static Dictionary<string, double> getDataChartAvecNombre(ClassMAPTable[] data, string nomAttr, string nomColValeur)
        {
            Dictionary<string, double> dataChart = new Dictionary<string, double>();
            Dictionary<string, ClassMAPTable[]> hashe = toHashLinked(data, nomAttr);
            foreach (string key in hashe.keySet())
            {
                ClassMAPTable[] groupe = hashe.get(key);
                double somme = 0.0D;
                if (nomColValeur != null && nomColValeur.compareTo("nombrepargroupe") == 0) { somme = groupe.Length; }
                else { somme = calculSommeDouble(groupe, nomColValeur); }
                dataChart.put(key, somme);
            }
            return dataChart;
        }

        public static Dictionary<string, double[]> getDataChartAvecNombre(ClassMAPTable[] data, string nomAttr, string[] nomColValeurListe)
        {
            if (nomColValeurListe == null) return null;
            Dictionary<string, double[]> dataChart = new Dictionary<string, double[]>();
            Dictionary<string, ClassMAPTable[]> hashe = toHashLinked(data, nomAttr);
            foreach (string key in hashe.keySet())
            {
                ClassMAPTable[] groupe = hashe.get(key);
                double[] somme = new double[nomColValeurListe.Length];
                for (int i = 0; i < nomColValeurListe.Length; i++)
                {
                    string nomColValeur = nomColValeurListe[i];
                    if (nomColValeur != null && nomColValeur.compareTo("nombrepargroupe") == 0)
                    { somme[i] = groupe.Length; }
                    else { somme[i] = calculSommeDouble(groupe, nomColValeur); }
                }
                dataChart.put(key, somme);
            }
            return dataChart;
        }

        public static Dictionary<string, string[]> getDataChartAvecNombreToString(ClassMAPTable[] data, string nomAttr, string[] nomColValeurListe)
        {
            Dictionary<string, double[]> mapDouble = getDataChartAvecNombre(data, nomAttr, nomColValeurListe);
            Dictionary<string, string[]> mapString = mapDouble.entrySet().ToDictionary(entry => entry.getKey(), entry => entry.getValue().Select(v => JString.valueOf(v)).ToArray());
            return mapString;
        }

        public static string[] getDistinct(ClassMAPTable[] liste, string attr)
        {
            List<string> ls = new List<string>();
            foreach (ClassMAPTable c in liste)
            {
                string valeur = (string)CGenUtil.getValeurFieldByMethod(c, attr);
                if (!ls.contains(valeur)) ls.add(valeur);
            }
            return ls.toArray(new string[ls.size()]);
        }

        public static ClassMAPTable[] copier(ClassMAPTable[] aCopier)
        {
            ClassMAPTable[] retour = new ClassMAPTable[aCopier.Length];
            for (int i = 0; i < aCopier.Length; i++)
            {
                retour[i].genererPKInterne();
            }
            return retour;
        }

        public static void copierToTable(ClassMAPTable[] aCopier)
        {
            for (int i = 0; i < aCopier.Length; i++)
            {
                aCopier[i].genererPKInterne();
                aCopier[i].insertToTableWithHisto("6");
            }
        }

        public static void setRangExequo(ClassMAPTable[] liste, string attrVal, string attrRang)
        {
            liste[0].setValChamp(attrRang, "1");
            int rangResultat = 1;
            int mitovy = 0;
            for (int i = 1; i < liste.Length; i++)
            {
                if (liste[i].getValInsert(attrVal).equals(liste[i - 1].getValInsert(attrVal)))
                {
                    mitovy++;
                }
                else
                {
                    rangResultat = rangResultat + mitovy + 1;
                    mitovy = 0;
                }
                liste[i].setValChamp(attrRang, JString.valueOf(rangResultat));
            }
        }

        public static void insertGroupe(ClassMAPTable[] a)
        {
            for (int i = 0; i < a.Length; i++)
            {
                a[i].insertToTableWithHisto("6");
            }
        }

        public static void updateGroupe(ClassMAPTable[] a)
        {
            for (int i = 0; i < a.Length; i++)
            {
                a[i].insertToTableWithHisto("6");
            }
        }

        public static ClassMAPTable[] findInList(ClassMAPTable[] liste, string[] attributET, string[] valET)
        {
            ClassMAPTable[] retour = null;
            if (liste.Length == 0)
            {
                return null;
            }
            List<ClassMAPTable> temp = new List<ClassMAPTable>();
            for (int i = 0; i < liste.Length; i++)
            {
                object[] valeurListe = new object[attributET.Length];
                int nbMitovy = 0;
                for (int iAtr = 0; iAtr < attributET.Length;)
                {
                    valeurListe[iAtr] = CGenUtil.getValeurFieldByMethod(liste[i], attributET[iAtr]);
                    if (JString.valueOf(valeurListe[iAtr] ?? throw new NullReferenceException()).compareTo(valET[iAtr]) == 0)
                    {
                        nbMitovy++;
                        iAtr++;
                    }
                }
                if (nbMitovy == attributET.Length)
                {
                    temp.add(liste[i]);
                }
            }
            retour = (ClassMAPTable[])Array.CreateInstance(((ClassMAPTable)liste[0].GetType().newInstance()).GetType(), temp.size());
            temp.copyInto(retour);
            return retour;
        }

        public static ClassMAPTable[] findAvecOrder(ClassMAPTable[] liste, string[] attributET, string[] valET)
        {
            ClassMAPTable[] retour = null;
            if (liste == null || liste.Length == 0)
            {
                return null;
            }
            List<ClassMAPTable> temp = new List<ClassMAPTable>();
            for (int i = 0; i < liste.Length; i++)
            {
                object[] valeurListe = new object[attributET.Length];
                int nbMitovy = 0;
                for (int iAtr = 0; iAtr < attributET.Length;)
                {
                    valeurListe[iAtr] = CGenUtil.getValeurFieldByMethod(liste[i], attributET[iAtr]);
                    if (valeurListe[iAtr] != null && valET[iAtr] != null && JString.valueOf(valeurListe[iAtr]).compareTo(valET[iAtr]) == 0)
                    {
                        nbMitovy++;
                        iAtr++;
                    }
                }
                if (nbMitovy == attributET.Length)
                {
                    temp.add(liste[i]);
                }
                else if (temp.size() > 0)
                {
                    break;
                }
            }
            retour = (ClassMAPTable[])Array.CreateInstance(((ClassMAPTable)liste[0].GetType().newInstance()).GetType(), temp.size());
            temp.copyInto(retour);
            return retour;
        }

        public static ClassMAPTable findUnique(ClassMAPTable[] liste, string[] attributET, string[] valET)
        {
            for (int i = 0; i < liste.Length; i++)
            {
                object[] valeurListe = new object[attributET.Length];
                int nbMitovy = 0;
                for (int iAtr = 0; iAtr < attributET.Length; iAtr++)
                {
                    valeurListe[iAtr] = CGenUtil.getValeurFieldByMethod(liste[i], attributET[iAtr]);
                    if (valeurListe[iAtr] != null)
                        if (JString.valueOf(valeurListe[iAtr]).compareTo(valET[iAtr]) == 0)
                        {
                            nbMitovy++;
                        }
                        else
                        {
                            break;
                        }
                }
                if (nbMitovy == attributET.Length)
                {
                    return liste[i];
                }
            }
            return null;
        }

        public static ClassMAPTable findUnique(List<ClassMAPTable> liste, string[] attributET, string[] valET)
        {
            for (int i = 0; i < liste.size(); i++)
            {
                object[] valeurListe = new object[attributET.Length];
                int nbMitovy = 0;
                for (int iAtr = 0; iAtr < attributET.Length; iAtr++)
                {
                    valeurListe[iAtr] = CGenUtil.getValeurFieldByMethod(liste.elementAt(i), attributET[iAtr]);
                    if (valeurListe[iAtr] != null)
                        if (JString.valueOf(valeurListe[iAtr]).compareTo(valET[iAtr]) == 0)
                        {
                            nbMitovy++;
                        }
                        else
                        {
                            break;
                        }
                }
                if (nbMitovy == attributET.Length)
                {
                    return liste.elementAt(i);
                }
            }
            return null;
        }

        public static Dictionary<string, ClassMAPTable[]> toHash(ClassMAPTable[] lo, string attrCle)
        {
            Dictionary<string, ClassMAPTable[]> result = new Dictionary<string, ClassMAPTable[]>();
            foreach (ClassMAPTable obj in lo)
            {
                string key = CGenUtil.getValeurInsert(obj, attrCle);
                result.putIfAbsent(key, new ClassMAPTable[0]);
                ClassMAPTable[] currentArray = result.get(key);
                ClassMAPTable[] newArray = new ClassMAPTable[currentArray.Length + 1];
                JSystem.arraycopy(currentArray, 0, newArray, 0, currentArray.Length);
                newArray[currentArray.Length] = obj;
                result.put(key, newArray);
            }
            return result;
        }

        public static ClassMAPTable[] fromExcel(string pathUrl, ClassMAPTable o)
        {
            return XlsImport.toObjectFlexible(pathUrl, o);
        }

        public static void toExcel(string pathUrl, ClassMAPTable[] o)
        {
            UtilExcel.fromObjectToExcelFlexible(pathUrl, o);
        }

        public static double[] findAvecSommeOrder(ClassMAPTable[] liste, string[] attributET, string[] valET, string[] asommer)
        {
            ClassMAPTable[] retour = null;
            if (liste == null || liste.Length == 0)
            {
                return null;
            }
            List<ClassMAPTable> temp = new List<ClassMAPTable>();
            double[] valiny = new double[asommer.Length];
            for (int i = 0; i < liste.Length; i++)
            {
                object[] valeurListe = new object[attributET.Length];
                int nbMitovy = 0;
                for (int iAtr = 0; iAtr < attributET.Length;)
                {
                    valeurListe[iAtr] = CGenUtil.getValeurFieldByMethod(liste[i], attributET[iAtr]);
                    if (valeurListe[iAtr] != null && JString.valueOf(valeurListe[iAtr]) != null && JString.valueOf(valeurListe[iAtr]).compareTo(valET[iAtr]) == 0)
                    {
                        nbMitovy++;
                        iAtr++;
                    }
                }
                if (nbMitovy == attributET.Length)
                {
                    for (int isom = 0; isom < asommer.Length; isom++)
                    {
                        valiny[isom] = valiny[isom] + JDouble.parseDouble(JString.valueOf(CGenUtil.getValeurFieldByMethod(liste[i], asommer[isom]) ?? throw new NullReferenceException()));
                    }
                    temp.add(liste[i]);
                }
                else if (temp.size() > 0)
                {
                    break;
                }
            }
            return valiny;
        }

        public static ClassMAPTable[] find(List<ClassMAPTable> liste, string[] attributET, string[] valET)
        {
            if (liste == null || liste.size() == 0) return null;
            List<object> temp = new List<object>();
            for (int i = 0; i < liste.size(); i++)
            {
                object[] valeurListe = new object[attributET.Length];
                int nbMitovy = 0;
                for (int iAtr = 0; iAtr < attributET.Length; iAtr++)
                {
                    valeurListe[iAtr] = CGenUtil.getValeurFieldByMethod(liste.elementAt(i), attributET[iAtr]);
                    if (valeurListe[iAtr] != null)
                        if (JString.valueOf(valeurListe[iAtr]).compareToIgnoreCase(valET[iAtr]) == 0)
                        {
                            nbMitovy++;
                        }
                        else
                        {
                            break;
                        }
                }
                if (nbMitovy == attributET.Length)
                {
                    temp.add(liste.elementAt(i));
                }
            }
            ClassMAPTable[] retour = (ClassMAPTable[])Array.CreateInstance(liste.elementAt(0).GetType().newInstance().GetType(), temp.size());
            temp.copyInto(retour);
            return retour;
        }

        public static ClassMAPTable findById(ClassMAPTable[] liste, string id)
        {
            if (liste == null || liste.Length == 0) return null;
            string[] colEt = { liste[0].getAttributIDName() };
            string[] valEt = { id };
            ClassMAPTable[] retour = find(liste, colEt, valEt);
            if (retour == null) return null;
            return retour[0];
        }

        public static ClassMAPTable[] find(ClassMAPTable[] liste, string[] attributET, string[] valET)
        {
            if (liste == null || liste.Length == 0) return null;
            List<ClassMAPTable> temp = new List<ClassMAPTable>();
            for (int i = 0; i < liste.Length; i++)
            {
                object[] valeurListe = new object[attributET.Length];
                int nbMitovy = 0;
                for (int iAtr = 0; iAtr < attributET.Length; iAtr++)
                {
                    valeurListe[iAtr] = CGenUtil.getValeurFieldByMethod(liste[i], attributET[iAtr]);
                    if (valeurListe[iAtr] != null)
                        if (JNumbers.isNumber(valeurListe[iAtr]))
                        {
                            double valgauche = JNumbers.doubleValue(valeurListe[iAtr]);
                            double valDroite = Utilitaire.string_to_double(valET[iAtr]);
                            if (valgauche == valDroite) nbMitovy++;
                        }
                        else if (JString.valueOf(valeurListe[iAtr]).compareTo(valET[iAtr]) == 0)
                        {
                            nbMitovy++;
                        }
                        else
                        {
                            break;
                        }
                }
                if (nbMitovy == attributET.Length)
                {
                    temp.add(liste[i]);
                }
            }
            if (temp.size() == 0) return null;
            ClassMAPTable[] retour = (ClassMAPTable[])Array.CreateInstance(((ClassMAPTable)liste[0].GetType().newInstance()).GetType(), temp.size());
            temp.copyInto(retour);
            return retour;
        }

        public static ClassMAPTable[] find(ClassMAPTable[] liste, string[] attributET, string[] valET, string[] colInt, string[] valInt)
        {
            if (liste == null || liste.Length == 0) return null;
            List<ClassMAPTable> temp = new List<ClassMAPTable>();
            for (int i = 0; i < liste.Length; i++)
            {
                int nbMitovy = 0;
                if (attributET != null)
                {
                    object[] valeurListe = new object[attributET.Length];
                    for (int iAtr = 0; iAtr < attributET.Length; iAtr++)
                    {
                        valeurListe[iAtr] = CGenUtil.getValeurFieldByMethod(liste[i], attributET[iAtr]);
                        if (valeurListe[iAtr] == null)
                        {
                            if (valET[iAtr] == null) nbMitovy++;
                        }
                        else if (JString.valueOf(valeurListe[iAtr]).compareTo(valET[iAtr]) == 0)
                        {
                            nbMitovy++;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                int nbMitovyInterv = 0;
                if (valInt != null)
                {
                    object[] valeurInterv = new object[colInt.Length];
                    for (int j = 0; j < colInt.Length; j++)
                    {
                        valeurInterv[j] = CGenUtil.getValeurFieldByMethod(liste[i], colInt[j]);
                        if (valeurInterv[j] != null)
                        {
                            if (JNumbers.isNumber(valeurInterv[j]))
                            {
                                if (JNumbers.doubleValue(valeurInterv[j]) >= Utilitaire.stringToDouble(valInt[2 * j]) && JNumbers.doubleValue(valeurInterv[j]) <= Utilitaire.stringToDouble(valInt[2 * j + 1])) { nbMitovyInterv++; }
                                else
                                { break; }
                            }
                            if (valeurInterv[j] is Date)
                            {
                                if (Utilitaire.compareDaty((Date)valeurInterv[j], Utilitaire.stringDate(valInt[2 * j])) >= 0 && Utilitaire.compareDaty((Date)valeurInterv[j], Utilitaire.stringDate(valInt[2 * j + 1])) <= 0) { nbMitovyInterv++; }
                                else { break; }
                            }
                        }
                    }
                }
                if ((attributET == null || nbMitovy == attributET.Length) && (colInt == null || nbMitovyInterv == colInt.Length))
                {
                    temp.add(liste[i]);
                }
            }
            ClassMAPTable[] retour = (ClassMAPTable[])Array.CreateInstance(((ClassMAPTable)liste[0].GetType().newInstance()).GetType(), temp.size());
            temp.copyInto(retour);
            return retour;
        }

        public static ResultatGroupe[] findGroupe(ClassMAPTable[] e, int numColGroupe, int numColSomme)
        {
            ResultatGroupe[] rg = null;
            List<ResultatGroupe> rTemp = new List<ResultatGroupe>();
            if (e.Length > 0)
            {
                object o = e[0].getValeur(numColSomme);
                double montD = (double)o;
                double mont = montD;
                rTemp.add(new ResultatGroupe((string)e[0].getValeur(numColGroupe), mont, 1.0D));
            }
            for (int i = 1; i < e.Length; i++)
            {
                // Vector<ResultatGroupe> passe comme Vector<ClassMAPTable> (effacement de type Java)
                ResultatGroupe et = (ResultatGroupe)Utilitaire.extraire(rTemp.Cast<ClassMAPTable>().ToList(), 0, (string)e[i].getValeur(numColGroupe));
                if (et == null)
                {
                    object o = e[i].getValeur(numColSomme);
                    double montD = (double)o;
                    double mont = montD;
                    rTemp.add(new ResultatGroupe((string)e[i].getValeur(numColGroupe), mont, 1.0D));
                }
                else
                {
                    object o = e[i].getValeur(numColSomme);
                    double montD = (double)o;
                    double mont = montD;
                    et.setSomme(et.getSomme() + mont);
                    et.setNombre(et.getNombre() + 1.0D);
                }
            }
            rg = new ResultatGroupe[rTemp.size()];
            rTemp.copyInto(rg);
            return rg;
        }

        public static ClassEtat[] findObjet(ClassEtat[] liste, string[] attributET, string[] valET)
        {
            ClassEtat[] retour = null;
            if (liste.Length == 0)
            {
                return null;
            }
            List<ClassEtat> temp = new List<ClassEtat>();
            for (int i = 0; i < liste.Length; i++)
            {
                object[] valeurListe = new object[attributET.Length];
                int nbMitovy = 0;
                for (int iAtr = 0; iAtr < attributET.Length; iAtr++)
                {
                    valeurListe[iAtr] = CGenUtil.getValeurFieldByMethod(liste[i], attributET[iAtr]);
                    if (valeurListe[iAtr] != null && JString.valueOf(valeurListe[iAtr]).compareToIgnoreCase(valET[iAtr]) == 0)
                    {
                        nbMitovy++;
                    }
                }
                if (nbMitovy == attributET.Length)
                {
                    temp.add(liste[i]);
                }
            }
            retour = (ClassEtat[])Array.CreateInstance(((ClassEtat)liste[0].GetType().newInstance()).GetType(), temp.size());
            temp.copyInto(retour);
            return retour;
        }

        public static bool testDedansIgnoreCase(ClassMAPTable[] e, int[] numColGroupe, int[] numColSomme)
        {
            return true;
        }

        public static bool estDedans(ClassMAPTable[] e, string[] nomChamps, string[] val)
        {
            if (nomChamps.Length != val.Length) throw new Exception("Longeur de champs et valeurs doivent etre egal");
            int equal = 0;
            for (int i = 0; i < e.Length; i++)
            {
                ClassMAPTable cm = e[i];
                for (int j = 0; j < nomChamps.Length; j++)
                {
                    string nomChamp = nomChamps[j];
                    string valChamp = val[j];
                    string valy = (string)CGenUtil.getValeurFieldByMethod(cm, nomChamp);
                    Console.WriteLine("invoked :" + valy);
                    Console.WriteLine("vallll " + valChamp);
                    if (valy.compareToIgnoreCase(valChamp) == 0)
                    {
                        equal++;
                    }
                }
            }
            if (equal == nomChamps.Length)
            {
                return true;
            }
            return false;
        }

        public static RgMultiple[] findGroupeMultiple(ClassMAPTable[] e, int[] numColGroupe, int[] numColSomme)
        {
            RgMultiple[] rg = null;
            List<RgMultiple> rTemp = new List<RgMultiple>();
            try
            {
                if (e.Length > 0)
                {
                    double[] montD = new double[numColSomme.Length];
                    for (int j = 0; j < numColSomme.Length; j++)
                    {
                        object o = e[0].getValeur(numColSomme[j]);
                        double temp = (double)o;
                        montD[j] = temp;
                    }
                    string[] colListe = new string[numColGroupe.Length];
                    for (int k = 0; k < numColGroupe.Length; k++)
                    {
                        colListe[k] = (string)e[0].getValeur(numColGroupe[k]);
                    }
                    rTemp.add(new RgMultiple(colListe, montD, 1));
                }
                for (int i = 1; i < e.Length; i++)
                {
                    string[] colVal = new string[numColGroupe.Length];
                    for (int k = 0; k < numColGroupe.Length; k++)
                    {
                        colVal[k] = (string)e[i].getValeur(numColGroupe[k]);
                    }
                    RgMultiple et = (RgMultiple)Utilitaire.extraireMultiple(rTemp.Cast<ClassMAPTable>().ToList(), 0, numColGroupe, colVal);
                    if (et == null)
                    {
                        double[] montD = new double[numColSomme.Length];
                        for (int ik = 0; ik < numColSomme.Length; ik++)
                        {
                            object o = e[i].getValeur(numColSomme[ik]);
                            double temp = (double)o;
                            montD[ik] = temp;
                        }
                        string[] colListe = new string[numColGroupe.Length];
                        for (int ij = 0; ij < numColGroupe.Length; ij++)
                        {
                            colListe[ij] = (string)e[i].getValeur(numColGroupe[ij]);
                        }
                        rTemp.add(new RgMultiple(colListe, montD, 1));
                    }
                    else
                    {
                        double[] montD = new double[numColSomme.Length];
                        for (int ik = 0; ik < numColSomme.Length; ik++)
                        {
                            object o = e[i].getValeur(numColSomme[ik]);
                            double temp = (double)o;
                            montD[ik] = temp + et.getSommeGroupe()[ik];
                        }
                        et.setSommeGroupe(montD);
                        et.setNombre(et.getNombre() + 1);
                    }
                }
                rg = new RgMultiple[rTemp.size()];
                rTemp.copyInto(rg);
                return rg;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                return null;
            }
        }

        public static double calculSommeDouble(ClassMAPTable[] c, int indice)
        {
            double somme = 0.0D;
            try
            {
                for (int i = 0; i < c.Length; i++)
                {
                    object o = c[i].getValeur(indice);
                    somme += JNumbers.doubleValue(o ?? throw new NullReferenceException());
                }
                double f = somme;
                return f;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                double f1 = 0.0D;
                return f1;
            }
        }

        public static double calculSommeDouble(ClassMAPTable[] c, string nomCol)
        {
            double somme = 0.0D;
            try
            {
                for (int i = 0; i < c.Length; i++)
                {
                    object o = CGenUtil.getValeurFieldByMethod(c[i], nomCol);
                    if (o is int)
                    {
                        somme += (double)(int)o;
                    }
                    else
                    {
                        somme += JDouble.parseDouble(JString.valueOf(o));
                    }
                }
                return JMath.round(somme * 100.0D) / 100.0D;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                return 0.0D;
            }
        }

        public static double calculSommeDouble(ClassMAPTable[] c, string nomCol, int indInf, int indFinal)
        {
            double somme = 0.0D;
            try
            {
                if (indFinal >= c.Length) indFinal = c.Length - 1;
                for (int i = indInf; i <= indFinal; i++)
                {
                    object o = CGenUtil.getValeurFieldByMethod(c[i], nomCol);
                    somme += JNumbers.doubleValue(o ?? throw new NullReferenceException());
                }
                double f = somme;
                return f;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                double f1 = 0.0D;
                return f1;
            }
        }

        public static double calculSommeDoubleSi(ClassMAPTable[] c, string nomCol, string nomColSi, object valeurSi)
        {
            double somme = 0.0D;
            try
            {
                for (int i = 0; i < c.Length; i++)
                {
                    object objSi = CGenUtil.getValeurFieldByMethod(c[i], nomColSi);
                    if (objSi != null && objSi.Equals(valeurSi))
                    {
                        object o = CGenUtil.getValeurFieldByMethod(c[i], nomCol);
                        somme += JNumbers.doubleValue(o ?? throw new NullReferenceException());
                    }
                }
                double f = somme;
                return f;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                double f1 = 0.0D;
                return f1;
            }
        }

        public static double[] calculSommeDouble(ClassMAPTable[] c, string[] indice)
        {
            double[] somme = new double[indice.Length];
            try
            {
                for (int i = 0; i < c.Length; i++)
                {
                    for (int j = 0; j < indice.Length; j++)
                    {
                        object o = CGenUtil.getValeurFieldByMethod(c[i], indice[j]);
                        somme[j] = somme[j] + JNumbers.doubleValue(o ?? throw new NullReferenceException());
                    }
                }
                return somme;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                return null;
            }
        }

        public static ClassMAPTable[] trier(ClassMAPTable[] liste, string[] nomCol, string[] colOrdre)
        {
            if (liste.Length == 0) return null;
            if (nomCol.Length != colOrdre.Length) throw new Exception("Taille de colonne de tri et de valeur differente");
            for (int k = 0; k < liste.Length - 1; k++)
            {
                for (int i = 0; i < liste.Length - 1; i++)
                {
                    for (int iCol = 0; iCol < nomCol.Length; iCol++)
                    {
                        int reponse = liste[i].compareTo(liste[i + 1], nomCol[iCol]);
                        if (reponse != 0)
                        {
                            if (reponse > 0 && (colOrdre[iCol] == null || colOrdre[iCol].compareToIgnoreCase("") == 0 || colOrdre[iCol].compareToIgnoreCase("ASC") == 0))
                            {
                                ClassMAPTable temp = liste[i];
                                liste[i] = liste[i + 1];
                                liste[i + 1] = temp;
                            }
                            if (reponse < 0 && colOrdre[iCol].compareToIgnoreCase("DESC") == 0)
                            {
                                ClassMAPTable temp = liste[i];
                                liste[i] = liste[i + 1];
                                liste[i + 1] = temp;
                            }
                        }
                    }
                }
            }
            return liste;
        }

        public static string calculSommeDoubleFormatte(ClassMAPTable[] c, int indice)
        {
            return Utilitaire.formaterAr(calculSommeDouble(c, indice));
        }

        public virtual Dictionary<string, double?> getValeurParColonne(ClassMAPTable[] liste, string nomCol, string nomColval)
        {
            Dictionary<string, double?> retour = new Dictionary<string, double?>();
            foreach (ClassMAPTable c in liste)
            {
                string cle = (string)CGenUtil.getValeurFieldByMethod(c, nomCol);
                double? val = (double?)CGenUtil.getValeurFieldByMethod(c, nomColval);
                retour.put(cle, val);
            }
            return retour;
        }

        public static float calculSomme(ClassMAPTable[] c, int indice)
        {
            float somme = 0.0F;
            try
            {
                for (int i = 0; i < c.Length; i++)
                {
                    double d = JDouble.parseDouble((string)c[i].getValeur(indice));
                    somme = (float)(somme + d);
                }
                float f = somme;
                return f;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                return 0.0F;
            }
        }

        public static object[] findCast(IList liste, string[] attributET, string[] valET)
        {
            ClassMAPTable[] listeTab = new ClassMAPTable[liste.Count];
            liste.CopyTo(listeTab, 0);
            return findCast(listeTab, attributET, valET);
        }

        public static object[] findCast(ClassMAPTable[] liste, string[] attributET, string[] valET)
        {
            List<ClassMAPTable> temp = new List<ClassMAPTable>();
            for (int i = 0; i < liste.Length; i++)
            {
                object[] valeurListe = new object[attributET.Length];
                int nbMitovy = 0;
                for (int iAtr = 0; iAtr < attributET.Length;)
                {
                    valeurListe[iAtr] = CGenUtil.getValeurFieldByMethod(liste[i], attributET[iAtr]);
                    if (JString.valueOf(valeurListe[iAtr] ?? throw new NullReferenceException()).compareTo(valET[iAtr]) == 0)
                    {
                        nbMitovy++;
                        iAtr++;
                    }
                }
                if (nbMitovy == attributET.Length)
                {
                    temp.add(liste[i]);
                }
            }
            object[] retour = (object[])Array.CreateInstance(((ClassMAPTable)liste[0].GetType().newInstance()).GetType(), temp.size());
            temp.copyInto(retour);
            return retour;
        }

        public static ClassMere fusionner(ClassMere cible, ClassMere[] hoFusion)
        {
            try
            {
                List<ClassFille> filles = new List<ClassFille>();
                filles.addAll(JCollections.asList(cible.getFille()));
                for (int i = 0; i < hoFusion.Length; i++)
                {
                    for (int j = 0; j < (hoFusion[i].getFille()).Length; j++)
                    {
                        filles.add(hoFusion[i].getFille()[j]);
                    }
                }
                cible.setFille(filles.toArray(new ClassFille[0]));
            }
            catch (Exception e)
            {
                e.printStackTrace();
            }
            return cible;
        }

        public static ClassMere[] fusionnerMultiple(ClassMere[] @object, string attr)
        {
            try
            {
                @object = (ClassMere[])trier((ClassMAPTable[])@object, new string[] { attr }, new string[] { "ASC" });
                List<ClassMere> meres = new List<ClassMere>();
                meres.add(@object[0]);
                int indice = 0;
                for (int i = 1; i < @object.Length; i++)
                {
                    string last = JString.valueOf(JClass.getDeclaredMethod(@object[i - 1].GetType(), "get" + Utilitaire.convertDebutMajuscule(attr)).invoke(@object[i - 1], new object[0]) ?? throw new NullReferenceException());
                    string temp = JString.valueOf(JClass.getDeclaredMethod(@object[i].GetType(), "get" + Utilitaire.convertDebutMajuscule(attr)).invoke(@object[i], new object[0]) ?? throw new NullReferenceException());
                    if (temp.equalsIgnoreCase(last))
                    {
                        ClassMere[] t = new ClassMere[1];
                        t[0] = @object[i];
                        ClassMere classMere = fusionner(meres.get(indice), t);
                    }
                    else
                    {
                        meres.add(@object[i]);
                        indice++;
                    }
                }
                return meres.toArray(new ClassMere[0]);
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw new Exception("Erreur lors du fusion multiple : " + e.getMessage());
            }
        }

        public static ClassMere[] scinder(ClassMere[] @object)
        {
            try
            {
                List<ClassMere> meres = new List<ClassMere>();
                for (int i = 0; i < @object.Length; i++)
                {
                    ClassFille[] tempfille = @object[i].getFille();
                    for (int j = 0; j < tempfille.Length; j++)
                    {
                        ClassMere me = (ClassMere)JClass.forName(@object[i].GetType().getName()).newInstance();
                        ClassFille[] tf = new ClassFille[1];
                        tf[0] = tempfille[j];
                        me.setFille(tf);
                        meres.add(me);
                    }
                }
                return meres.toArray(new ClassMere[0]);
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw new Exception("Erreur lors du scindage : " + e.getMessage());
            }
        }

        public static bool testExiste(ClassMAPTable[] liste, string[] attributET, string[] valET)
        {
            for (int i = 0; i < liste.Length; i++)
            {
                object[] valeurListe = new object[attributET.Length];
                int nbMitovy = 0;
                for (int iAtr = 0; iAtr < attributET.Length; iAtr++)
                {
                    valeurListe[iAtr] = CGenUtil.getValeurFieldByMethod(liste[i], attributET[iAtr]);
                    if (valeurListe[iAtr] != null)
                        if (JString.valueOf(valeurListe[iAtr]).compareTo(valET[iAtr]) == 0)
                        {
                            nbMitovy++;
                        }
                        else
                        {
                            break;
                        }
                }
                if (nbMitovy == attributET.Length)
                {
                    return true;
                }
            }
            return false;
        }

        public static ClassMAPTable getById(ClassMAPTable[] liste, string id)
        {
            if (liste == null || liste.Length == 0) return null;
            string[] col = { liste[0].getTuppleID() };
            string[] val = { id };
            ClassMAPTable[] retour = find(liste, col, val);
            if (retour != null) return retour[0];
            return null;
        }

        public static string[] grouperDistinctString(ClassMAPTable[] liste, string nomAttr)
        {
            List<string> listeValiny = new List<string>();
            foreach (ClassMAPTable iter in liste)
            {
                listeValiny.add((string)CGenUtil.getValeurFieldByMethod(iter, nomAttr));
            }
            listeValiny = listeValiny.Distinct().ToList();
            return listeValiny.toArray(new string[listeValiny.size()]);
        }

        public static int updateBatch(ClassMAPTable[] liste, Connection c)
        {
            Statement cmd = null;
            try
            {
                cmd = c.createStatement();
                foreach (ClassMAPTable obj in liste)
                {
                    string req = obj.getComandeUpdate(c);
                    cmd.addBatch(req);
                    string recSync = obj.genererHistoSync("UPDATE", req);
                    if (recSync != null && recSync.compareToIgnoreCase("") != 0) cmd.addBatch(recSync);
                }
                return (cmd.executeBatch()).Length;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (cmd != null) cmd.close();
            }
        }

        public static int insertBatch(ClassMAPTable[] liste, Connection c)
        {
            Statement cmd = null;
            try
            {
                cmd = c.createStatement();
                foreach (ClassMAPTable obj in liste)
                {
                    obj.construirePK(c);
                    string req = obj.getComandeInsert(c);
                    cmd.addBatch(req);
                    string recSync = obj.genererHistoSync("INSERT", req);
                    if (recSync != null && recSync.compareToIgnoreCase("") != 0) cmd.addBatch(recSync);
                }
                return (cmd.executeBatch()).Length;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (cmd != null) cmd.close();
            }
        }
    }
}

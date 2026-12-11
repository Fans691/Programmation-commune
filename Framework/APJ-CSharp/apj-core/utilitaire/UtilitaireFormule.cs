using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using bean;
using JavaCompat;
using mg.cnaps.configuration;

namespace utilitaire
{
    public class UtilitaireFormule
    {
        public static double eval(string expression, Dictionary<string, string> variables)
        {
            expression = expression.replace(",", ".");
            expression = expression.replace("[", "#{").replace("]", "}");
            return evalWithCurlyBrackets(expression, variables);
        }

        public static double evalWithCurlyBrackets(string expression, Dictionary<string, string> variables)
        {
            Evaluator expr = new Evaluator();
            expr.setVariables(variables);
            string evaluate = expr.evaluate(expression);
            return JDouble.parseDouble(evaluate);
        }

        public static bool isFormuleWithBrackets(string expression)
        {
            return (expression.contains("[") && expression.contains("]"));
        }

        public static string[] extractExpressionWithBrackets(string expression)
        {
            Regex p = JRegex.Get("\\[(.*?)\\]");
            List<string> toRet = new List<string>();
            int nb = 0;
            foreach (Match m in p.Matches(expression))
            {
                toRet.add(m.Groups[1].Value);
                nb++;
            }
            if (nb == 0)
            {
                throw new EvaluationException("Formula invalid, use Brackets []");
            }
            string[] ret = new string[toRet.size()];
            ret = toRet.toArray(ret);
            return ret;
        }

        public static List<string> getListeRubrique(string formule)
        {
            List<string> retour = null;
            try
            {
                retour = new List<string>();
                if (formule.contains("[") && formule.contains("]"))
                {
                    string temp = "";
                    bool encours = false;
                    for (int i = 0; i < formule.length(); i++)
                    {
                        if (formule.charAt(i) == '[' || encours)
                        {
                            if (formule.charAt(i + 1) == ']')
                            {
                                retour.add(temp);
                                temp = "";
                                encours = false;
                            }
                            else
                            {
                                encours = true;
                                temp = temp + formule.charAt(i + 1);
                            }
                        }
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

        public static string[] getListeRubriqueTab(string formule)
        {
            string[] retour = null;
            try
            {
                List<string> rep = getListeRubrique(formule);
                retour = new string[rep.size()];
                rep.toArray(retour);
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw;
            }
            return retour;
        }

        public static string remplacerRubriqueParChiffre(ClassMAPTable aCalc, string formule, ClassMAPTable[] lConfig)
        {
            if (formule == null || formule.compareToIgnoreCase("") == 0) return "";
            string retour = formule;
            string valeur = "";
            try
            {
                string[] listeRub = getListeRubriqueTab(formule);
                foreach (string rub in listeRub)
                {
                    valeur = rub;
                    string[] sousRub = rub.split("::");
                    if (sousRub.Length > 1)
                    {
                        if (sousRub[0].compareToIgnoreCase("Conf") == 0 || sousRub[0].compareToIgnoreCase("Configuration") == 0)
                        {
                            string[] splitPointPoint = sousRub[1].split("\\.\\.");
                            string[] attrFiltre = { "id" };
                            string[] attrValeur = { splitPointPoint[0] };
                            Configuration conf = (Configuration)AdminGen.findUnique(lConfig, attrFiltre, attrValeur);
                            if (conf == null) throw new Exception("Configuration inexistante");
                            valeur = JString.valueOf(CGenUtil.getValeurFieldByMethod((ClassMAPTable)conf, "valmin") ?? throw new NullReferenceException());
                            if (splitPointPoint.Length > 1 && splitPointPoint[1].compareToIgnoreCase("valmax") == 0) valeur = JString.valueOf(CGenUtil.getValeurFieldByMethod((ClassMAPTable)conf, "valmax") ?? throw new NullReferenceException());
                        }
                    }
                    else
                    {
                        object oval = CGenUtil.getValeurFieldByMethod(aCalc, rub);
                        if (oval != null && JNumbers.isNumber(oval))
                        {
                            valeur = JString.valueOf(oval);
                        }
                        else if (oval != null)
                        {
                            valeur = "'" + JString.valueOf(oval) + "'";
                        }
                    }
                    retour = retour.replace("[" + rub + "]", valeur);
                }
            }
            catch (NoSuchMethodException)
            {
                return valeur;
            }
            catch (Exception e)
            {
                e.printStackTrace();
                return valeur;
            }
            return retour;
        }
    }
}

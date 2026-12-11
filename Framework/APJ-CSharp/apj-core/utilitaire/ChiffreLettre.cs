using System.Text;
using JavaCompat;

namespace utilitaire
{
    public class ChiffreLettre
    {
        public static string convertIntToString(long intToString)
        {
            long valeur = intToString;
            string result = "";
            if (valeur < 0L)
            {
                result = "-";
                valeur = -1L * valeur;
            }
            if (valeur > 1000000000L)
            {
                long valeurSupMilliard = valeur / 1000000000L;
                result = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(result)))).append(" ").append(convertIntToString(valeurSupMilliard)).append(" milliard")));
                valeur -= valeurSupMilliard * 1000000000L;
            }
            if (valeur < 1000000000L && valeur > 1000000L)
            {
                int valeurMillion = (int)valeur / 1000000;
                result = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(result)))).append(" ").append(convertIntToString(valeurMillion)).append(" million(s)")));
                valeur -= (valeurMillion * 1000000);
            }
            if (valeur < 1000000L && valeur > 1000L)
            {
                int valeurMille = (int)valeur / 1000;
                if (valeurMille > 1)
                {
                    result = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(result)))).append(" ").append(convertIntToString(valeurMille)).append(" mille")));
                }
                else
                {
                    result = JString.valueOf(JString.valueOf(result)).concat(" mille");
                }
                valeur -= (valeurMille * 1000);
            }
            if (valeur < 1000L && valeur > 100L)
            {
                int valeurCent = (int)valeur / 100;
                if (valeurCent > 1)
                {
                    result = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(result)))).append(" ").append(convertIntToString(valeurCent)).append(" cent")));
                }
                else
                {
                    result = JString.valueOf(JString.valueOf(result)).concat(" cent");
                }
                valeur -= (valeurCent * 100);
            }
            if (valeur == 100L)
            {
                result = JString.valueOf(JString.valueOf(result)).concat(" cent ");
                valeur -= 100L;
            }
            if (valeur == 1000L)
            {
                result = JString.valueOf(JString.valueOf(result)).concat(" mille ");
                valeur -= 1000L;
            }
            if (valeur == 1000000L)
            {
                result = JString.valueOf(JString.valueOf(result)).concat(" un million ");
                valeur -= 1000000L;
            }
            if (valeur == 1000000000L)
            {
                result = JString.valueOf(JString.valueOf(result)).concat(" un milliard ");
                valeur -= 1000000000L;
            }
            switch ((int)valeur)
            {
                case 0:
                    if (result == "" || result == "-")
                    {
                        result = "zero";
                    }
                    return result.trim();
                case 1: result = JString.valueOf(JString.valueOf(result)).concat(" un"); return result.trim();
                case 2: result = JString.valueOf(JString.valueOf(result)).concat(" deux"); return result.trim();
                case 3: result = JString.valueOf(JString.valueOf(result)).concat(" trois"); return result.trim();
                case 4: result = JString.valueOf(JString.valueOf(result)).concat(" quatre"); return result.trim();
                case 5: result = JString.valueOf(JString.valueOf(result)).concat(" cinq"); return result.trim();
                case 6: result = JString.valueOf(JString.valueOf(result)).concat(" six"); return result.trim();
                case 7: result = JString.valueOf(JString.valueOf(result)).concat(" sept"); return result.trim();
                case 8: result = JString.valueOf(JString.valueOf(result)).concat(" huit"); return result.trim();
                case 9: result = JString.valueOf(JString.valueOf(result)).concat(" neuf"); return result.trim();
                case 10: result = JString.valueOf(JString.valueOf(result)).concat(" dix"); return result.trim();
                case 11: result = JString.valueOf(JString.valueOf(result)).concat(" onze"); return result.trim();
                case 12: result = JString.valueOf(JString.valueOf(result)).concat(" douze"); return result.trim();
                case 13: result = JString.valueOf(JString.valueOf(result)).concat(" treize"); return result.trim();
                case 14: result = JString.valueOf(JString.valueOf(result)).concat(" quatorze"); return result.trim();
                case 15: result = JString.valueOf(JString.valueOf(result)).concat(" quinze"); return result.trim();
                case 16: result = JString.valueOf(JString.valueOf(result)).concat(" seize"); return result.trim();
                case 17: result = JString.valueOf(JString.valueOf(result)).concat(" dix sept"); return result.trim();
                case 18: result = JString.valueOf(JString.valueOf(result)).concat(" dix huit"); return result.trim();
                case 19: result = JString.valueOf(JString.valueOf(result)).concat(" dix neuf"); return result.trim();
                case 20: result = JString.valueOf(JString.valueOf(result)).concat(" vingt"); return result.trim();
                case 30: result = JString.valueOf(JString.valueOf(result)).concat(" trente"); return result.trim();
                case 40: result = JString.valueOf(JString.valueOf(result)).concat(" quarante"); return result.trim();
                case 50: result = JString.valueOf(JString.valueOf(result)).concat(" cinquante"); return result.trim();
                case 60: result = JString.valueOf(JString.valueOf(result)).concat(" soixante"); return result.trim();
                case 70: result = JString.valueOf(JString.valueOf(result)).concat(" soixante dix"); return result.trim();
                case 80: result = JString.valueOf(JString.valueOf(result)).concat(" quatre vingts"); return result.trim();
                case 81: result = JString.valueOf(JString.valueOf(result)).concat(" quatre vingts un"); return result.trim();
                case 90: result = JString.valueOf(JString.valueOf(result)).concat(" quatre vingts-dix"); return result.trim();
                case 91: result = JString.valueOf(JString.valueOf(result)).concat(" quatre vingts onze"); return result.trim();
            }
            int valeurDizaine = (int)(valeur / 10L) * 10;
            int valeurUnite = (int)(valeur % 10L);
            if ((valeur > 16L && valeur < 20L) || (valeur > 70L && valeur < 80L) || (valeur > 90L && valeur < 100L))
            {
                valeurDizaine -= 10;
                valeurUnite += 10;
            }
            if (valeurDizaine == 0)
            {
                result = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(result)))).append(" ").append(convertIntToString(valeurUnite))));
            }
            else if (valeurUnite == 0)
            {
                result = JString.valueOf(JString.valueOf(result)).concat(" ");
            }
            else if (valeurUnite == 1)
            {
                result = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(result)))).append(" ").append(convertIntToString(valeurDizaine)).append(" et ").append(convertIntToString(valeurUnite))));
            }
            else
            {
                result = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(result)))).append(" ").append(convertIntToString(valeurDizaine)).append("-").append(convertIntToString(valeurUnite))));
            }
            return result.trim();
        }

        public static string convertRealToString(double intToString)
        {
            double valeurApresVirgule = intToString - (long)intToString;
            long valeurAvantVirgule = (long)(intToString - valeurApresVirgule);
            string result = "";
            double arr = Utilitaire.arrondir(valeurApresVirgule, 2);
            BigDecimal cent = new BigDecimal("100");
            BigDecimal apr = cent.multiply(new BigDecimal(JString.valueOf(arr)));
            long apres = apr.longValue();
            if (apres == 0L)
            {
                result = convertIntToString(valeurAvantVirgule);
            }
            else if (apres >= 10L)
            {
                result = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(convertIntToString(valeurAvantVirgule))))).append(" , ").append(convertIntToString(apres))));
            }
            else
            {
                result = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(convertIntToString(valeurAvantVirgule))))).append(", zero ").append(convertIntToString(apres))));
            }
            return result;
        }

        public static string[] convertRealToStringSepare(double intToString)
        {
            double valeurApresVirgule = intToString - (long)intToString;
            long valeurAvantVirgule = (long)(intToString - valeurApresVirgule);
            string[] result = new string[2];
            double arr = Utilitaire.arrondir(valeurApresVirgule, 2);
            BigDecimal cent = new BigDecimal("100");
            BigDecimal apr = cent.multiply(new BigDecimal(JString.valueOf(arr)));
            long apres = apr.longValue();
            if (apres == 0L)
            {
                result[0] = convertIntToString(valeurAvantVirgule);
                result[1] = "";
            }
            else if (apres >= 10L)
            {
                result[0] = convertIntToString(valeurAvantVirgule);
                result[1] = convertIntToString(apres);
            }
            else
            {
                result[0] = convertIntToString(valeurAvantVirgule);
                result[1] = "zero ".concat(JString.valueOf(JString.valueOf(convertIntToString(apres))));
            }
            return result;
        }

        public static string convertRealToStringDevise(double intToString, string devise)
        {
            double valeurApresVirgule = intToString - (long)intToString;
            long valeurAvantVirgule = (long)(intToString - valeurApresVirgule);
            string result = "";
            double arr = Utilitaire.arrondir(valeurApresVirgule, 2);
            BigDecimal cent = new BigDecimal("100");
            BigDecimal apr = cent.multiply(new BigDecimal(JString.valueOf(arr)));
            long apres = apr.longValue();
            if (apres == 0L)
            {
                result = convertIntToString(valeurAvantVirgule) + "  " + devise + "  ";
            }
            else if (apres >= 10L)
            {
                result = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(convertIntToString(valeurAvantVirgule))))).append("  " + devise + "  ").append(convertIntToString(apres))));
            }
            else
            {
                result = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(convertIntToString(valeurAvantVirgule))))).append("  " + devise + "  zero ").append(convertIntToString(apres))));
            }
            return result;
        }
    }
}

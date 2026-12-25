using System;
using System.Globalization;
using JavaCompat;
using CommuneApp.Web.Api;

namespace commerce
{
    // Petites fonctions communes aux ventes, achats, stock et caisses (using static commerce.Outils).
    public static class Outils
    {
        private static readonly NumberFormatInfo FORMAT = new NumberFormatInfo { NumberGroupSeparator = " ", NumberDecimalSeparator = "," };

        public static bool vide(string s) { return s == null || s.Trim().Length == 0; }

        // valeur placee entre apostrophes dans une condition SQL
        public static string sql(string s) { return s == null ? "" : s.Replace("'", "''"); }

        // nombre dans un message : 12 500 ; 2,5
        public static string nombre(double n) { return n.ToString("#,0.###", FORMAT); }

        // montant dans un message : 12 500 Ar
        public static string ariary(double n) { return nombre(n) + " Ar"; }

        // nombre en toutes lettres, au-dela du million des actes : « un million deux cent mille »
        public static string enLettres(long n) {
            if (n < 1000000) return acte.ActeDetail.enLettres((int) n);
            long groupe = n < 1000000000 ? 1000000 : 1000000000, nb = n / groupe, reste = n % groupe;
            return enLettres(nb) + (groupe == 1000000 ? " million" : " milliard") + (nb > 1 ? "s" : "") + (reste == 0 ? "" : " " + enLettres(reste));
        }

        // montant d'un document imprime (pages/commerce/document.ts) : parametre montant
        [ApiMethode]
        public static object montantEnLettres(Parametres p, string u, Connection c) { return enLettres((long) p.nombre("montant", 0)); }

        // ariary entiers (pas de centimes) ; decimal : pas d'erreur d'arrondi des nombres a virgule
        public static double arrondir(decimal montant) { return (double) Math.Round(montant, 0, MidpointRounding.AwayFromZero); }
    }
}

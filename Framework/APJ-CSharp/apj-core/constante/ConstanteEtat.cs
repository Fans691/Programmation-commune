using utilitaire;

namespace constante
{
    public class ConstanteEtat
    {
        public const int etatNotificationLue = 2;
        public const int etatNotificationNonLue = 1;
        private const int etatLivraison = 20;
        private const int etatPayer = 19;
        private const int etatAnnuler = 0;
        private const int etatCreer = 1;
        private const int etatCloture = 9;
        private const int etatRejeter = 10;
        private const int etatValider = 11;
        public const int etatProforma = 8;
        private const int etatInterviewe = 7;
        public const string ETAT_PAYE = "PAYE";
        public const string ETAT_NON_PAYE = "NON PAYE";
        public const string ETAT_LIVRE = "LIVRE";
        public const int paiePersonnelDebauche = 12;
        public const int paiePersonnelDeces = 13;
        public const int paiePersonnelDemission = 14;
        public const int paiePersonnelRenvoi = 15;
        public const int paiePersonnelRetraite = 16;
        public const int paiePersonnelSuspension = 17;
        public const int paieRubriqueCreer = 1;
        public const int paieRubriqueValider = 11;
        public const int paieRubriqueAnnuler = 0;
        private const int etatRejetSupOv = 10;
        public const int etatPlanifie = 17;

        public static string getSignificationSituationDroit(int situation)
        {
            if (situation == 28 || situation == 38 || situation == 48)
            {
                return "Suspension automatique";
            }
            if (situation == 11)
            {
                return "Situation ok";
            }
            if (situation == 8)
            {
                return "Suspendue";
            }
            if (situation == 9)
            {
                return "Bloquée";
            }
            if (situation == 18)
            {
                return "Rappel";
            }
            return "";
        }

        public static int getEtatCreer() { return 1; }
        public static int getEtatRejeter() { return 10; }
        public static int getEtatAnnuler() { return 0; }
        public static int getEtatCloture() { return 9; }
        public static int getEtatRejetSupOv() { return 10; }
        public static int getEtatValider() { return 11; }
        public static int getEtatInterviewe() { return 7; }

        public static string etatToChaine(string valeur)
        {
            int val = Utilitaire.stringToInt(valeur);
            if (val == getEtatAnnuler())
            {
                return "<b style='color:orange'>ANNUL&Eacute;(E)</b>";
            }
            if (val == getEtatCloture())
            {
                return "<b style='color:blue'>CLOTUR&Eacute;(E)</b>";
            }
            if (val >= getEtatValider())
            {
                return "<b style='color:green'>VIS&Eacute;(E)</b>";
            }
            if (val == getEtatRejeter())
            {
                return "<b style='color:red'>REJET&Eacute;(E)</b>";
            }
            if (val == getEtatCreer())
            {
                return "<b style='color:lightskyblue'>CR&Eacute;&Eacute;(E)</b>";
            }
            if (val == getEtatInterviewe())
            {
                return "<b style='color:lightskyblue'>INTERVIEW&Eacute;(E)</b>";
            }
            return "<b>AUTRE</b>";
        }

        public static int getEtatProforma() { return 8; }
        public static int getEtatNotificationLue() { return 2; }
        public static int getEtatNotificationNonLue() { return 1; }
        public static int getEtatPlanifie() { return 17; }
        public static int getEtatPayer() { return 19; }
    }
}

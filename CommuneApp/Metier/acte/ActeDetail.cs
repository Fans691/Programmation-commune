using System;
using JavaCompat;
using bean;
using utilitaire;
using CGenUtil = bean.CGenUtil;
using Personne = personne.Personne;

namespace acte
{
    // Base des details d'un acte (tables ACTE_NAISSANCE, ACTE_MARIAGE...) : cle = id_acte (-> ACTE_CIVIL.ID).
    // TYPE_ACTE.CLASSE_DETAIL indique la classe a utiliser pour un type d'acte.
    // Cycle de vie (ActeCivil.creer puis ActeCivil.validerObject) :
    //   preparer        : valeurs par defaut (peut completer l'acte : commune, acte lie...)
    //   controlerDetail : regles du type (a la creation ET a la validation)
    //   appliquer       : effets a la validation (personne, mouvements, mentions)
    public class ActeDetail : ClassMAPTable
    {
        private string id_acte;

        public virtual string getId_acte() { return id_acte; }
        public virtual void setId_acte(string id_acte) { this.id_acte = id_acte; }

        public virtual void preparer(ActeCivil acte, Connection c) { }

        public virtual void controlerDetail(ActeCivil acte, Connection c) { }

        public virtual void appliquer(ActeCivil acte, string u, Connection c) { }

        // apres la creation de l'acte et du detail (meme transaction) : actes rattaches a creer
        // (ActeCivil.creer avec setId_acte_principal), ex. demenagement de l'epoux qui rejoint l'autre au mariage
        public virtual void apresCreation(ActeCivil acte, string u, Connection c) { }

        // un acte de ce type peut-il concerner une personne decedee ? (copie, certification...)
        public virtual bool accepteTitulaireDecede() { return false; }

        // type d'acte determine par les donnees saisies (CODE), null = celui choisi ; appele a la creation,
        // avant le calcul du prix et de la commune (ex. demenagement : interne ou externe selon le logement d'arrivee)
        public virtual string codeTypeAdapte(ActeCivil acte, Connection c) { return null; }

        // demandeur mineur accepte (naissance : un parent mineur declare son enfant ; controle dans controlerDetail)
        public virtual bool accepteDemandeurMineur() { return false; }

        // Actes qui CREENT leur titulaire (naissance, arrivee) : champs de la personne saisis avec l'acte.
        // null = le titulaire est une personne existante choisie dans la liste.
        public virtual string[] champsNouvellePersonne() { return null; }

        public bool creeTitulaire() { return champsNouvellePersonne() != null; }

        // complete la personne creee avec les informations du detail (ex. date et lieu de naissance)
        public virtual void preparerNouvellePersonne(Personne p, ActeCivil acte, Connection c) { }

        // logement concerne par l'acte (fokontany de l'acte) ; null = logement du titulaire, sinon du demandeur
        public virtual string logementConcerne(ActeCivil acte, Connection c) { return null; }

        // commune qui delivre l'acte ; null = regle generale (commune de l'acte lie, sinon residence du titulaire puis du demandeur)
        public virtual string communeDelivrance(ActeCivil acte, Connection c) { return null; }

        // filtre SQL des titulaires possibles (liste de la saisie)
        public virtual string filtreTitulaire() { return " and date_deces is null"; }

        // commune de residence d'une personne (null si pas de logement)
        public static string communeDe(string idPersonne, Connection c) {
            if (vide(idPersonne)) return null;
            personne.PersonneLib[] p = (personne.PersonneLib[]) CGenUtil.rechercher(new personne.PersonneLib(), null, null, c, " and id = '" + idPersonne + "'");
            return p.Length == 0 || vide(p[0].getId_commune()) ? null : p[0].getId_commune();
        }

        // representation de l'acte : lignes { libelle, valeur } (fiche et impression)
        public virtual string[][] getLignes(Connection c) { return new string[0][]; }

        public override string getTuppleID() { return id_acte; }

        public override string getAttributIDName() { return "id_acte"; }

        // ---- redaction de l'acte (document officiel, page acte/inc/acte-document) ----

        // Corps de l'acte redige comme dans les registres de l'etat civil malgache (paragraphes, texte brut).
        // null = pas de redaction propre : le document affiche les lignes de getLignes.
        public virtual string[] redaction(ActeCivil acte, Connection c) { return null; }

        // « Nous, X, Officier de l'etat civil de la Commune de Y »
        protected static string nous(ActeCivil acte, Connection c) {
            commune.Commune com = ((commune.Commune[]) CGenUtil.rechercher(new commune.Commune(), null, null, c, " and id = '" + acte.getId_commune() + "'"))[0];
            return "Nous, " + (vide(com.getOfficier_etat_civil()) ? "" : com.getOfficier_etat_civil() + ", ")
                    + "Officier de l’état civil de la Commune " + com.getNom();
        }

        protected static bool feminin(Personne p) { return p != null && "F".Equals(p.getSexe()); }

        protected static string accord(Personne p, string masculin, string feminin_) { return feminin(p) ? feminin_ : masculin; }

        // NOM Prenom
        protected static string nomActe(Personne p) {
            return p == null ? "" : p.getNom().ToUpper() + (vide(p.getPrenom()) ? "" : " " + p.getPrenom());
        }

        // domicile d'une personne : « a <adresse>, fokontany <F>, Commune <C> »
        protected static string domicile(string idLogement, Connection c) {
            if (vide(idLogement)) return "sans domicile enregistré dans la commune";
            logement.LogementLib l = logement.LogementLib.charger(idLogement, c);
            return "à " + l.getAdresse() + ", fokontany " + l.getNom_fokontany() + ", Commune " + l.getNom_commune();
        }

        // identite complete : « RAKOTO Jean, ne le 12 mars 1990 a Antsirabe, cultivateur, domicilie a ... »
        protected static string identite(string idPersonne, Connection c) { return identite(idPersonne, true, c); }

        protected static string identite(string idPersonne, bool avecDomicile, Connection c) {
            if (vide(idPersonne)) return "";
            Personne p = Personne.charger(idPersonne, c);
            string s = nomActe(p);
            if (p.getDate_naissance() != null) s += ", " + accord(p, "né", "née") + " le " + dateCourte(p.getDate_naissance());
            if (!vide(p.getLieu_naissance())) s += " à " + p.getLieu_naissance();
            if (!vide(p.getProfession())) s += ", " + p.getProfession();
            if (!vide(p.getNumero_cin())) s += ", CIN n° " + p.getNumero_cin();
            if (avecDomicile && !p.estDecede()) s += ", " + accord(p, "domicilié", "domiciliée") + " " + domicile(p.getId_logement(), c);
            return s;
        }

        // filiation d'apres l'acte de naissance valide : « fils de X et de Y » (vide si inconnue)
        protected static string filiation(string idPersonne, Connection c) {
            ActeCivil[] n = actesNaissance(idPersonne, c);
            if (n.Length == 0) return "";
            ActeNaissance d = (ActeNaissance) n[0].chargerDetail(c);
            if (d == null) return "";
            Personne p = Personne.charger(idPersonne, c);
            return ActeNaissance.texteFiliation(p, d.getId_pere(), d.getId_mere(), false, c);
        }

        // signature des actes du registre
        protected static string clotureRegistre(ActeCivil acte, string comparants, Connection c) {
            return "Dressé le " + dateEnLettres(acte.getDate_acte()) + ", " + comparants
                    + ", lecture faite et l’acte présenté, a signé avec " + nous(acte, c) + ".";
        }

        // ---- nombres, dates et heures en toutes lettres (actes officiels) ----
        // utilitaire.ChiffreLettre (montants) ne suit pas l'orthographe des actes ("dix sept", "quatre vingts un").
        private static readonly string[] UNITES = { "zéro", "un", "deux", "trois", "quatre", "cinq", "six", "sept", "huit", "neuf", "dix",
                "onze", "douze", "treize", "quatorze", "quinze", "seize", "dix-sept", "dix-huit", "dix-neuf" };
        private static readonly string[] DIZAINES = { "", "", "vingt", "trente", "quarante", "cinquante", "soixante" };
        private static readonly string[] MOIS = { "janvier", "février", "mars", "avril", "mai", "juin", "juillet", "août",
                "septembre", "octobre", "novembre", "décembre" };

        public static string enLettres(int n) {
            if (n < 20) return UNITES[n];
            if (n < 100) {
                int d = n / 10, u = n % 10;
                if (d == 7) return u == 1 ? "soixante et onze" : "soixante-" + UNITES[10 + u];
                if (d == 8) return u == 0 ? "quatre-vingts" : "quatre-vingt-" + UNITES[u];
                if (d == 9) return "quatre-vingt-" + UNITES[10 + u];
                return u == 0 ? DIZAINES[d] : DIZAINES[d] + (u == 1 ? " et un" : "-" + UNITES[u]);
            }
            if (n < 1000) {
                int c = n / 100, r = n % 100;
                string cent = c == 1 ? "cent" : UNITES[c] + " cent" + (r == 0 ? "s" : "");
                return r == 0 ? cent : cent + " " + enLettres(r);
            }
            int m = n / 1000, reste = n % 1000;
            string mille = m == 1 ? "mille" : sansPluriel(enLettres(m)) + " mille";
            return reste == 0 ? mille : mille + " " + enLettres(reste);
        }

        private static string sansPluriel(string s) { return s.EndsWith("vingts") || s.EndsWith("cents") ? s.Substring(0, s.Length - 1) : s; }

        // « douze decembre deux mille vingt-six » (« premier » pour le 1er)
        public static string dateEnLettres(Date d) {
            if (d == null) return "";
            LocalDate l = d.toLocalDate();
            return (l.getDayOfMonth() == 1 ? "premier" : enLettres(l.getDayOfMonth())) + " " + MOIS[l.getMonthValue() - 1] + " " + enLettres(l.getYear());
        }

        // « 12 decembre 2026 »
        public static string dateCourte(Date d) {
            if (d == null) return "";
            LocalDate l = d.toLocalDate();
            return (l.getDayOfMonth() == 1 ? "1er" : "" + l.getDayOfMonth()) + " " + MOIS[l.getMonthValue() - 1] + " " + l.getYear();
        }

        // « quatorze heures trente » ; vide si l'heure n'est pas au format HH:MM
        public static string heureEnLettres(string hhmm) {
            if (vide(hhmm) || !hhmm.trim().matches("([01][0-9]|2[0-3]):[0-5][0-9]")) return "";
            int h = int.Parse(hhmm.trim().Substring(0, 2)), m = int.Parse(hhmm.trim().Substring(3, 2));
            string s = h == 0 ? "minuit" : h == 12 ? "midi" : h == 1 ? "une heure" : enLettres(h) + " heures";
            if (m == 0) return s;
            string min = enLettres(m);
            return s + " " + (min.EndsWith("un") ? min + "e" : min);
        }

        // ---- utilitaires communs aux details ----

        protected static bool vide(string s) { return s == null || s.trim().isEmpty(); }

        protected static string date(Date d) { return d == null ? "" : Utilitaire.datetostring(d); }

        protected static string nomPersonne(string id, Connection c) {
            if (vide(id)) return "";
            Personne p = Personne.charger(id, c);
            return p.getNom() + (vide(p.getPrenom()) ? "" : " " + p.getPrenom()) + " (" + p.getId() + ")";
        }

        protected static void controlerHeure(string heure, string quoi) {
            if (!vide(heure) && !heure.trim().matches("([01][0-9]|2[0-3]):[0-5][0-9]")) {
                throw new Exception("Heure " + quoi + " invalide : format HH:MM (ex. 14:30)");
            }
        }

        protected static void controlerPasFutur(Date d, string quoi) {
            if (d != null && d.toLocalDate().isAfter(LocalDate.now())) throw new Exception("La date " + quoi + " ne peut pas etre dans le futur");
        }

        // autre acte non annule du meme type pour le meme titulaire (doublon)
        protected static ActeCivil[] autresActes(ActeCivil acte, string code, string idPersonne, Connection c) {
            return (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c,
                    " and etat > 0 and id_titulaire = '" + idPersonne + "' and " + TypeActe.conditionCode(code)
                    + (vide(acte.getId()) ? "" : " and id <> '" + acte.getId() + "'"));
        }

        // actes de naissance valides d'une personne (pour les mentions marginales)
        protected static ActeCivil[] actesNaissance(string idPersonne, Connection c) {
            return (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c,
                    " and etat = 11 and id_titulaire = '" + idPersonne + "' and " + TypeActe.conditionCode("NAISSANCE"));
        }

        protected static void mentionSurNaissance(string idPersonne, ActeCivil origine, string texte, string u, Connection c) {
            foreach (ActeCivil n in actesNaissance(idPersonne, c)) {
                MentionMarginale.ajouter(n.getId(), origine.getId(), origine.getDate_acte(), texte, u, c);
            }
        }
    }
}

namespace utilitaire
{
    public class Constante
    {
        public static double RATIO = 25.0D;
        private static string idTypeLCRecette = "TLC00001";
        private static string idTypeLCDepense = "TLC00002";
        public static string idRoleDirecteur = "directeur";
        public static string idRoleUtilisateur = "utilisateur";
        public static string idRoleAdmin = "admin";
        public static string idRoleAdminFacture = "adminFacture";
        public static string idRoleAdminCompta = "compta";
        public static string idRoleDg = "dg";
        public static string idRoleSaisie = "saisie";
        public static string tableOpFfLc = "OpFfLc";
        private static string[] mois = new string[] { "Janvier", "Fevrier", "Mars", "Avril", "Mai", "Juin", "Juillet", "Aout", "Septembre", "Octobre", "Novembre", "Decembre" };
        private static string[] moisRang = new string[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" };
        private static string objetDepense = "depense";
        private static string objetRecette = "recette";
        private static string objetFacture = "facture";
        private static string objetFactureF = "factureF";
        private static string tableRecetteLC = "recettesLC";
        private static string tableFactureLC = "factureLigneCredit";
        private static string tableFactureFLC = "FactureFournisseurLC";
        private static string tableDepenseLC = "sortieFF";
        private static string idFournAuto = "clt1";
        private static string objFactureProf = "FactureProfFournisseur";
        private static string objetBc = "BC";
        private static string objetCDetailFactProf = "detFactProf";
        private static string objetDetailBC = "detBC";
        private static string objetDetailFactFourn = "detFactF";
        private static string dedFactProfFourn = "DedFACTUREProfFOURNISSEUR";
        private static string DetailLcCree = "0";
        private static string DetailLcValide = "1";
        private static string objetDedBc = "DedBc";
        private static string objetLcDetMvt = "LcDetailMvtCaisse";
        private static string objetLcDetDed = "LcDetailDed";
        private static string objetLcDetOp = "LcDetailop";
        private static string objetOpFf = "OPFACTUREFOURNISSEUR";
        private static string objetDed = "ded";
        private static string objetOp = "ORDONNERPAYEMENT";
        private static string objetLcDetail = "LcDetails";
        private static string tableDetailBC = "detailBC";
        private static string objetMvtCaisse = "mvtCaisse";
        private static string objectDetailFPF = "detailFPF";
        public static string objetFactureFournisseur = "FactureFournisseur";
        private static string opFactureFournisseur = "OPFACTUREFOURNISSEUR";
        private static string objetLigneCredit = "LigneCredit";
        private static string objetLigneCreditRecette = "LigneCreditRecette";
        private static string visaOp = "VISAORDREPAYEMENT";
        private static string visaOr = "VISAOR";
        public static string typeOpFacture = "facture";
        public static string typeOpNormale = "normale";
        public static string tableVisaOp = "VISAORDREPAYEMENT";
        public static string objetFactureClient = "FACTURECLIENT";
        public static string tableOrFcLc = "ORFCLC";
        public static string tableFactureCLC = "FactureClientLC";
        public static string factureClient = "FACTURECLIENT";
        public const string constanteTiersStock = "TIERS1";
        public const string constantePeriode = "T";
        public const string idDirectionTamatave = "DIR3";
        public const string idDirectionMarovintsy = "DIR00001";
        public const string idDirectionAntsirakambo = "DIR00002";
        public const string roleadminarticle = "adminarticle";
        public const string typeInventaire = "tpi1";
        public const string constanteEntreeStock = "MVT000002";
        public const string constanteSortieStock = "MVT000003";
        public const string constanteReintegrStock = "MVT000001";
        public const string conge = "CONGE";
        public const string mouvement = "MOUVEMENT";
        public const string depart = "DEPART";
        public const string deplacement = "DEPLACEMENT";
        public const string deces = "DECES";
        public const string etatCreer = "1";
        public const string DEFAULT_TYPE_MVT = "tpmvt2";
        public const string DEFAULT_TYPE_MVT_ENTREE = "tpmvt1";
        public static readonly double? IndiceNonAgri = 0.8681D;
        public static readonly double? HeureNonAgri = 173.33D;
        public static int COMPTA_COMPTE_GEN_MAX_CHAR = 13;
        public static int COMPTA_COMPTE_ANAL_MAX_CHAR = 17;
        public static string COMPTA_TYPE_COMPTE_GENERAL = "1";
        public static string COMPTA_TYPE_COMPTE_AUTRE = "2";
        public static string COMPTA_TYPE_COMPTE_ANALYTIQUE = "3";
        public static string iddevise = "Ar";
        public static string modepaiement = "pay1";
        public const string modePaiementEspece = "pay1";
        public static string adresseUniv = "Lot II B 220 Andoharanofotsy";
        public static string numeroUniv = "+261 33 03 300 32";
        public static string lienUniv = "www.ituniversity-mg.com<";
        public static string typeMvt = "1";
        public const string ID_ECOLE_AUTRE = "ECO000101";
        public const string ID_PAYS_DEFAULT = "PAYS1";
        public const string ID_OPTIONNE_DEFAULT = "all";
        public const string ID_OPTIONS_DEV = "OPT3";
        public const string ID_OPTIONS_DEV_LIB = "dev";
        public const string ID_PROM_16 = "PROMO000027";
        public const string DEFAULT_AGENCE = "ag006";
        public static string regul = "TP1";
        public static string typeDepenseRegul = "TD14";
        public static int userValideRegul = 18;
        public const string idEntite = "BE052";
        public const string DEFAULTTYPEECOLE = "TPE1";
        public static string OPTION_GENERAL_ITC = "OPTGEN03";
        public static string OPTIONNE_ITC = "itc";
        private static string idEntiteITU = "BE052";
        private static string idEntiteITC = "BE000423";
        private const string magasinDefaut = "STM000027";
        public const string magasinDistribution = "STM00001";
        public const string magasinDistributionPort = "STM000037";
        private const int seuilValue = 4;
        public const string journalVente = "8";
        public const string idEntiteAutres = "ent4";
        private static readonly string[] branches = new string[] { "MEDBRA0025", "MEDBRA005", "MEDBRA002", "MEDBRA006" };
        public static string familleEnfant = "enfant";
        public static int ageMineur = 21;
        public const string actionOrdonnance = "ACTEMP002";
        public const string actionPrescription = "ACTEMP001";
        public const string avoirNonPrise = "TYPEAV0002";
        public static string idRoleGestionnaire = "gestionnaire";
        public const string idAvoir = "AV01";
        public const string typeAvoir = "TYPEAV0001";
        public const int prioriteUrgent = 3;
        public static string idoperateurInfirmier = "PRESD0002";
        public static string idoperateurDoceteur = "PRESD0001";
        public const string financeTypeAnnulation = "3";
        public const string journalCaisseRecette = "5";
        public const string journalCaisseDepense = "4";
        public const string idMvtSortie = "tpmvt2";
        public const string idMvtEntree = "tpmvt1";
        public const string compteReversement = "7777777";
        public const string caisseReverser = "CAIS7777777";
        public static string idRoleInfirmiere = "infirmiere";
        public const int prioriteNormal = 1;
        public const string typeBesoinDefaut = "tpb2";
        public static string typeIntervalJour = "Journalier";
        public static string typeIntervalHebdo = "Hebdomadaire";
        public static string typeIntervalbimensuel = "Bi-mensuel";
        public static string typeIntervalMensuel = "Mensuel";

        public static string getCaisseReverser() { return "CAIS7777777"; }
        public static string[] getBranches() { return branches; }
        public static int getSeuilValue() { return 4; }
        public static int getUserValideRegul() { return userValideRegul; }
        public static string getTypeDepenseRegul() { return typeDepenseRegul; }
        public static double? getHeureNonAgri() { return HeureNonAgri; }
        public static double? getIndiceNonAgri() { return IndiceNonAgri; }
        public static string getIdTypeLCDepense() { return idTypeLCDepense; }
        public static string getDetailLcCree() { return DetailLcCree; }
        public static string getDetailLcValide() { return DetailLcValide; }
        public static string getIdTypeLCRecette() { return idTypeLCRecette; }
        public static string getIdRoleDirecteur() { return idRoleDirecteur; }
        public static string[] getMois() { return mois; }
        public static string[] getMoisRang() { return moisRang; }
        public static string getObjetDepense() { return objetDepense; }
        public static string getObjetRecette() { return objetRecette; }
        public static string getObjetFacture() { return objetFacture; }
        public static string getObjetFactureF() { return objetFactureF; }
        public static string getTableRecetteLC() { return tableRecetteLC; }
        public static string getTableFactureLC() { return tableFactureLC; }
        public static string getTableFactureFLC() { return tableFactureFLC; }
        public static string getTableDepenseLC() { return tableDepenseLC; }
        public static string getIdFournAuto() { return idFournAuto; }
        public static string getObjFactureProf() { return objFactureProf; }
        public static string getObjetBc() { return objetBc; }
        public static string getObjetCDetailFactProf() { return objetCDetailFactProf; }
        public static string getObjetDetailBC() { return objetDetailBC; }
        public static string getObjetDetailFactFourn() { return objetDetailFactFourn; }
        public static string getDedFactProfFourn() { return dedFactProfFourn; }
        public static void setObjetDedBc(string objetDedBce) { objetDedBc = objetDedBce; }
        public static string getObjetDedBc() { return objetDedBc; }
        public static void setObjetLcDetMvt(string objetLcDetMvte) { objetLcDetMvt = objetLcDetMvte; }
        public static string getObjetLcDetMvt() { return objetLcDetMvt; }
        public static string getObjetLcDetDed() { return objetLcDetDed; }
        public static string getObjetLcDetOp() { return objetLcDetOp; }
        public static string getObjetOpFf() { return objetOpFf; }
        public static string getObjetDed() { return objetDed; }
        public static string getObjetOp() { return objetOp; }
        public static string getObjetLcDetail() { return objetLcDetail; }
        public static string getTableDetailBC() { return tableDetailBC; }
        public static string getObjetMvtCaisse() { return objetMvtCaisse; }
        public static string getObjectDetailFPF() { return objectDetailFPF; }
        public static string getObjetFactureFournisseur() { return objetFactureFournisseur; }
        public static string getOpFactureFournisseur() { return opFactureFournisseur; }
        public static string getObjetLigneCredit() { return objetLigneCredit; }
        public static string getObjetLigneCreditRecette() { return objetLigneCreditRecette; }
        public static string getVisaOp() { return visaOp; }
        public static string getVisaOr() { return visaOr; }
        public static string getIdEntiteITU() { return idEntiteITU; }
        public static void setIdEntiteITU(string idEntiteITU) { Constante.idEntiteITU = idEntiteITU; }
        public static string getIdEntiteITC() { return idEntiteITC; }
        public static void setIdEntiteITC(string idEntiteITC) { Constante.idEntiteITC = idEntiteITC; }
        public static string getMagasinDefaut() { return "STM000027"; }
        public static string getIdEntiteAutres() { return "ent4"; }
    }
}

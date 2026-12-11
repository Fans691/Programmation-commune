using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using TypeObjet = bean.TypeObjet;
using BeanChamp = bean.Champ;

namespace mg.cnaps.commun
{
    public class Constante
    {
  private static string dr_siege = "DR42";
  private static string dr_abrev = "42";
  private static string id_classe = "CLS0016";
  public static string idtype_carte_prepaye = "1";
  public static string idtype_carte_postpaye = "2";
  public static string idtype_carte_fille = "3";
  public static string idtype_carte_mere = "4";
  public static string ovModePaiementCheque = "MP12";
  public static string ovModePaiementEspece = "MP1";
  public static string idJovenna = "1";
  public static string idLiquidite = "1";
  public static string idBesoinFormation = "FTD2";
  public static string idDemandeIndividuelle = "FTD2";
  public static string listeIdArticleVehicule = "'TP000056','TP000024','TP000034','TP000044'";
  public static string idEntretienVehiculeInterne = "0";
  public static string libelleEntretienVehiculeInterne = "Interne";
  public static string idEntretienVehiculeExterne = "1";
  public static string libelleEntretienVehiculeExterne = "Externe";
  public static string CODE_SERVICE_FORMATION = "6030";
  public static string CODE_SERVICE_FORMATION2 = "6050";
  public static string CODE_SERVICE_PERSONNEL = "6000";
  public static string CODE_SERVICE_PERSONNEL2 = "6010";
  public static string ID_TYPE_MOUVEMENT_VEHICULE_CNAPS = "TYM001";
  public static string ID_ETAT_VEHICULE_DISPONIBLE = "0";
  public static string ID_ETAT_VEHICULE_EN_MAINTENANCE = "1";
  public static string ID_ETAT_VEHICULE_EN_DEPLACEMENT = "2";
  public static string ID_ETAT_VEHICULE_VENDU = "3";
  public static string ID_ETAT_VEHICULE_NON_DISPONIBLE = "4";
  public static string ID_IMMO_CATEGORIE_MATERIEL_ROULANT = "CAT000010";
  public static int diffJourRelance = 9;
  public static double fraisLivraison = 3000.0D;
  public static string getId_classe() {
    return "CLS0016";
  }
  public static string getDr_abrev() {
    return "42";
  }
  public static string getDr_siege() {
    return "DR42";
  }
  public static string getIdJovenna() {
    return idJovenna;
  }
  public static void setIdJovenna(string aIdJovenna) {
    idJovenna = aIdJovenna;
  }
  public static TypeObjet[] getMoisTous() {
    TypeObjet[] mois = new TypeObjet[12];
    mois[0] = new TypeObjet("1", "Janvier", "");
    mois[1] = new TypeObjet("2", "Fevrier", "");
    mois[2] = new TypeObjet("3", "Mars", "");
    mois[3] = new TypeObjet("4", "Avril", "");
    mois[4] = new TypeObjet("5", "Mai", "");
    mois[5] = new TypeObjet("6", "Juin", "");
    mois[6] = new TypeObjet("7", "Juillet", "");
    mois[7] = new TypeObjet("8", "Aout", "");
    mois[8] = new TypeObjet("9", "Septembre", "");
    mois[9] = new TypeObjet("10", "Octobre", "");
    mois[10] = new TypeObjet("11", "Novembre", "");
    mois[11] = new TypeObjet("12", "Decembre", "");
    return mois;
  }
  public static double getFraisLivraison() {
    return 3000.0D;
  }
    }
}

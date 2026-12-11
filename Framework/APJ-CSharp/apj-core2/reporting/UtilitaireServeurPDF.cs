using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using historique;
using user;
using utilitaire;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using MapUtilisateur = historique.MapUtilisateur;
using UserEJB = user.UserEJB;
using UtilDB = utilitaire.UtilDB;
using Utilitaire = utilitaire.Utilitaire;
using BeanChamp = bean.Champ;

namespace reporting
{
    public class UtilitaireServeurPDF
    {
  public static bool testIfExist(string nom_objet, string idobjet, int etat) {
    ServeurPDF spdf = new ServeurPDF();
    ServeurPDF[] spdfs = (ServeurPDF[])CGenUtil.rechercher((ClassMAPTable)spdf, null, null, null, " AND NOM_OBJET ='" + nom_objet + "' AND IDOBJET = '" + idobjet + "' and etat=" + etat + "");
    if (spdfs.Length > 0) return true;
    return false;
  }
  public static bool testIfExist(string nom_objet, string idobjet) {
    ServeurPDF spdf = new ServeurPDF();
    ServeurPDF[] spdfs = (ServeurPDF[])CGenUtil.rechercher((ClassMAPTable)spdf, null, null, null, " AND NOM_OBJET ='" + nom_objet + "' AND IDOBJET = '" + idobjet + "'");
    if (spdfs.Length > 0) return true;
    return false;
  }
  public static void updateWhenNotAnneeEnCours(string nom_objet, int etat) {
    Connection c = (new UtilDB()).GetConn();
    try {
      ServeurPDF spdf = new ServeurPDF();
      ServeurPDF[] spdfs = (ServeurPDF[])CGenUtil.rechercher((ClassMAPTable)spdf, null, null, null, " AND NOM_OBJET ='" + nom_objet + "'");
      if (spdfs.Length > 0)
        return;  spdfs[0].setEtat(etat);
      spdfs[0].setNom_objet("");
      spdfs[0].setRemarque("0");
      spdfs[0].upDateToTable();
      c.commit();
    }
    catch (Exception e) {
      throw;
    } finally {
      if (c != null) c.close();
    }
  }
  public static bool checkEtatServeur(string fileName, ReportingCdn.Fonctionnalite fonctionnalite, ReportingUtils.ReportType typeFile, string id, int etat) {
    if (ReportingCdn.checkExistingFile(fonctionnalite, fileName + "-" + id + ReportingCdn.getExtension(typeFile)) && etat == getEtatServeur(fileName, id)) return true;
    return false;
  }
  public static int getEtatServeur(string nom_objet, string idobjet) {
    ServeurPDF spdf = new ServeurPDF();
    ServeurPDF[] spdfs = (ServeurPDF[])CGenUtil.rechercher((ClassMAPTable)spdf, null, null, null, " AND NOM_OBJET ='" + nom_objet + "' AND IDOBJET = '" + idobjet + "'");
    if (spdfs.Length > 0) spdf = spdfs[0];
    return spdf.getEtat();
  }
  public static void deleteFromServeur(string idobjet) {
    ServeurPDF spdf = new ServeurPDF();
    spdf.setIdobjet(idobjet);
    spdf.deleteToTable();
  }
  private static void updateEtatServeur(string nom_objet, string idobjet, int etat) {
    ServeurPDF spdf = new ServeurPDF();
    ServeurPDF[] spdfs = (ServeurPDF[])CGenUtil.rechercher((ClassMAPTable)spdf, null, null, null, " AND NOM_OBJET ='" + nom_objet + "' AND IDOBJET = '" + idobjet + "'");
    if (spdfs.Length > 0) spdf = spdfs[0];
    spdf.setEtat(etat);
    spdf.upDateToTable();
  }
  private static void updateEtatServeurWithRemarque(string nom_objet, string idobjet, int etat, string remarque) {
    ServeurPDF spdf = new ServeurPDF();
    ServeurPDF[] spdfs = (ServeurPDF[])CGenUtil.rechercher((ClassMAPTable)spdf, null, null, null, " AND NOM_OBJET ='" + nom_objet + "' AND IDOBJET = '" + idobjet + "'");
    if (spdfs.Length > 0) spdf = spdfs[0];
    spdf.setEtat(etat);
    spdf.setRemarque(remarque);
    spdf.upDateToTable();
  }
  public static int getNumerosequentiel(string nom_objet, string idObjet) {
    Connection c = null;
    try {
      c = (new UtilDB()).GetConn();
      c.setAutoCommit(false);
      int toReturn = getNumerosequentiel(c, nom_objet, idObjet);
      c.commit();
      return toReturn;
    }
    catch (Exception e) {
      throw;
    } finally {
      if (c != null) c.close();
    }
  }
  public static int getNumerosequentiel(Connection c, string nom_objet, string idObjet) {
    ServeurPDF spdf = new ServeurPDF();
    ServeurPDF[] spdfs = (ServeurPDF[])CGenUtil.rechercher((ClassMAPTable)spdf, null, null, null, " AND NOM_OBJET ='" + nom_objet + "' ORDER BY id DESC");
    if (spdfs.Length > 0 && spdfs[0].getIdobjet().Equals(idObjet)) {
      spdfs[0].updateToTable(c);
      return Integer.parseInt(spdfs[0].getRemarque());
    }
    spdf.construirePK(c);
    spdf.setNom_objet(nom_objet);
    spdf.setIdobjet(idObjet);
    if (spdfs.Length > 0) {
      spdf.setRemarque(JString.valueOf(Integer.parseInt(spdfs[0].getRemarque()) + 1));
      spdf.insertToTable(c);
      return Integer.parseInt(spdfs[0].getRemarque()) + 1;
    }
    spdf.setRemarque(JString.valueOf(1));
    spdf.insertToTable(c);
    return 1;
  }
  public static void updateServeurPDF(string nom_objet, string idObjet) {
    Connection c = null;
    try {
      c = (new UtilDB()).GetConn();
      c.setAutoCommit(false);
      ServeurPDF spdf = new ServeurPDF();
      ServeurPDF[] spdfs = (ServeurPDF[])CGenUtil.rechercher((ClassMAPTable)spdf, null, null, c, " AND nom_objet = '" + nom_objet + "' and idobjet='" + idObjet + "'");
      if (spdfs.Length == 0) throw new Exception("Exception lors de la generation du numero sequentiel");
      spdf = spdfs[0];
      spdf.setRemarque(JString.valueOf(Integer.parseInt(spdf.getRemarque()) + 1));
      spdf.updateToTable(c);
      c.commit();
    }
    catch (Exception e) {
      e.printStackTrace();
      throw;
    } finally {
      if (c != null) c.close();
    }
  }
  public static void insertHistoPDF(string nom_objet, string idObjet, int etat) {
    Connection c = null;
    try {
      c = (new UtilDB()).GetConn();
      c.setAutoCommit(false);
      if (testIfExist(nom_objet, idObjet, etat)) {
        updateEtatServeur(nom_objet, idObjet, etat);
        c.commit();
        return;
      }
      ServeurPDF spdf = new ServeurPDF();
      spdf.construirePK(c);
      spdf.setNom_objet(nom_objet);
      spdf.setIdobjet(idObjet);
      spdf.setEtat(etat);
      spdf.insertToTable(c);
      c.commit();
    }
    catch (Exception e) {
      e.printStackTrace();
      throw;
    } finally {
      if (c != null) c.close();
    }
  }
  public static void insertHistoPDFWithRemarque(string nom_objet, string idObjet, int etat, string remarque) {
    Connection c = null;
    try {
      c = (new UtilDB()).GetConn();
      c.setAutoCommit(false);
      if (testIfExist(nom_objet, idObjet, etat)) {
        updateEtatServeurWithRemarque(nom_objet, idObjet, etat, remarque);
        c.commit();
        return;
      }
      ServeurPDF spdf = new ServeurPDF();
      spdf.construirePK(c);
      spdf.setNom_objet(nom_objet);
      spdf.setIdobjet(idObjet);
      spdf.setEtat(etat);
      spdf.setRemarque(remarque);
      spdf.insertToTable(c);
      c.commit();
    }
    catch (Exception e) {
      e.printStackTrace();
      throw;
    } finally {
      if (c != null) c.close();
    }
  }
  public static void updateNumeroNotificationAt(string nom_objet, string idObjet) {
    Connection c = null;
    try {
      c = (new UtilDB()).GetConn();
      c.setAutoCommit(false);
      ServeurPDF spdf = new ServeurPDF();
      ServeurPDF[] spdfs = (ServeurPDF[])CGenUtil.rechercher((ClassMAPTable)spdf, null, null, null, " AND NOM_OBJET ='" + nom_objet + "'");
      if (spdfs.Length > 0) spdf = spdfs[0];
      spdf.setIdobjet(idObjet);
      spdf.setRemarque(JString.valueOf(Integer.parseInt(spdf.getRemarque()) + 1));
      spdf.upDateToTable();
      c.commit();
    }
    catch (Exception e) {
      e.printStackTrace();
      throw;
    } finally {
      if (c != null) c.close();
    }
  }
  public static bool testNullEtVide(string value) {
    if (value == null || value.equalsIgnoreCase("") || value.equalsIgnoreCase("null")) return false;
    return true;
  }
  public static string makeCritereStringWithTestNull(string attribut, string value, string critere) {
    if (!testNullEtVide(value)) return "";
    return " AND " + attribut.toUpperCase() + critere + "'" + value + "'";
  }
  public static string champNullZero(string valeur) {
    if (!testNullEtVide(valeur)) return "0";
    return valeur;
  }
  public static string remplirParZero(int nombre, int isany) {
    string nombreString = JString.valueOf(nombre);
    for (int i = nombreString.length(); i < isany; i++) {
      nombreString = "0" + nombreString;
    }
    return nombreString;
  }
  public static string getNumeroIdentificationPDF(UserEJB u, string nomObjet, string identification, Connection c) {
    bool test = false;
    try {
      if (c == null) {
        c = (new UtilDB()).GetConn();
        test = true;
      }
      string retour = "";
      MapUtilisateur pers = u.getUser();
      string initiale = pers.getTuppleID();
      if (initiale == null || initiale.isEmpty()) initiale = creerInitiale(pers.getNomuser(), "");
      retour = retour + getNumeroIdentificationPDF(nomObjet, c) + identification + initiale + "/" + Utilitaire.getAnneeEnCours();
      return retour;
    }
    catch (Exception e) {
      throw;
    } finally {
      if (test && c != null) c.close();
    }
  }
  public static string getNumeroIdentificationPDF(string nomObjet, Connection c) {
    ServeurPDF[] spdfs = (ServeurPDF[])CGenUtil.rechercher((ClassMAPTable)new ServeurPDF(), null, null, c, " AND NOM_OBJET ='" + nomObjet + "'");
    string numero = "";
    if (spdfs.Length > 0) {
      bool test = testWithUpdateNumeroChrono(nomObjet, spdfs[0].getEtat());
      updateNumeroNotificationAt(nomObjet, "");
      if (test) { numero = "1"; }
      else
      { numero = JString.valueOf(Integer.parseInt(spdfs[0].getRemarque()) + 1); }
    } else {
      insertHistoPDFWithRemarque(nomObjet, nomObjet, Utilitaire.getAneeEnCours() - 2000, "1");
      numero = "1";
    }
    return numero;
  }
  public static string creerInitiale(string nom, string prenom) {
    string ret = "";
    string[] n = Utilitaire.champNull(nom).split(" ");
    string[] p = Utilitaire.champNull(prenom).split(" ");
    if (n.Length > 0) {
      for (int i = 0; i < n.Length; i++) {
        if (n[i] != null && !n[i].isEmpty()) {
          ret = ret + n[i].charAt(0);
        }
      }
    }
    if (p.Length > 0) {
      for (int i = 0; i < p.Length; i++) {
        if (p[i] != null && !p[i].isEmpty()) {
          ret = ret + p[i].charAt(0);
        }
      }
    }
    return ret.toUpperCase();
  }
  public static bool testWithUpdateNumeroChrono(string nomObjet, int annee) {
    bool test = false;
    if (annee + 2000 == Utilitaire.getAneeEnCours()) { test = false; }
    else
    { updateWhenNotAnneeEnCours(nomObjet, annee);
      test = true; }
    return test;
  }
    }
}

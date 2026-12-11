using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using mg.spat;
using utilitaire;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using UploadPj = bean.UploadPj;
using AttacherFichier = mg.spat.AttacherFichier;
using UtilDB = utilitaire.UtilDB;
using BeanChamp = bean.Champ;

namespace service
{
    public class UploadService
    {
  public static AttacherFichier[] getUploadFile(string idmere) {
    Connection c = null;
    try {
      c = (new UtilDB()).GetConn();
      c.setAutoCommit(false);
      AttacherFichier criteriaConsultation = new AttacherFichier();
      AttacherFichier[] fichierConsultation = (AttacherFichier[])CGenUtil.rechercher((ClassMAPTable)criteriaConsultation, null, null, c, " and mere ='" + idmere + "'");
      return fichierConsultation;
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    } finally {
      if (c != null) {
        c.close();
      }
    }
  }
  public static void createUploadedPj(string iddossier, string iduser, Dictionary<string, string> listeVal, JIterator<KeyValuePair<object, object>> it, string nomtable, string nomprocedure, string mere) {
    Connection c = null;
    try {
      c = (new UtilDB()).GetConn();
      c.setAutoCommit(false);
      while (it.hasNext()) {
        KeyValuePair<object, object> item = it.next();
        string key = item.getKey().toString();
        string value = item.getValue().toString();
        string valI = value.substring(8, value.length());
        string libelle = listeVal.get("libelle" + valI);
        UploadPj fichier = new UploadPj(nomtable, nomprocedure, "FLE", libelle, key, mere);
        Console.WriteLine("FIHCIER ============= " + key);
        fichier.construirePK(c);
        fichier.insertToTableWithHisto(iduser, c);
      }
      c.commit();
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    } finally {
      if (c != null) {
        c.close();
      }
    }
  }
  public static void createUploadedPj(string iddossier, string iduser, Dictionary<string, string> listeVal, JIterator<KeyValuePair<object, object>> it, string nomtable, string nomprocedure, string mere, string Smapping, string id) {
    Connection c = null;
    try {
      c = (new UtilDB()).GetConn();
      c.setAutoCommit(false);
      while (it.hasNext()) {
        KeyValuePair<object, object> item = it.next();
        string key = item.getKey().toString();
        string value = item.getValue().toString();
        string valI = value.substring(8, value.length());
        string libelle = listeVal.get("libelle" + valI);
        UploadPj fichier = new UploadPj(nomtable, nomprocedure, "FLE", libelle, key, mere);
        fichier.construirePK(c);
        fichier.insertToTableWithHisto(iduser, c);
        ClassMAPTable mapping = (ClassMAPTable) (ClassMAPTable)JClass.forName(Smapping).newInstance();
        mapping.setTuppleId(id);
        mapping = mapping.getById(id, mapping.getNomTable(), c);
        mapping.setValChamp("image", iddossier + "/" + key);
        mapping.updateToTableWithHisto(iduser, c);
      }
      c.commit();
    } catch (Exception e) {
      e.printStackTrace();
      c.rollback();
      throw;
    } finally {
      if (c != null) {
        c.close();
      }
    }
  }
  public static UploadPj createUploadedPjRetour(string iddossier, string iduser, Dictionary<string, string> listeVal, JIterator<KeyValuePair<object, object>> it, string nomtable, string nomprocedure, string mere) {
    Connection c = null;
    try {
      c = (new UtilDB()).GetConn();
      c.setAutoCommit(false);
      UploadPj fichier = null;
      while (it.hasNext()) {
        KeyValuePair<object, object> item = it.next();
        string key = item.getKey().toString();
        string value = item.getValue().toString();
        string valI = value.substring(8, value.length());
        string libelle = listeVal.get("libelle" + valI);
        fichier = new UploadPj(nomtable, nomprocedure, "FLE", libelle, key, mere);
        fichier.construirePK(c);
        fichier.insertToTableWithHisto(iduser, c);
      }
      c.commit();
      return fichier;
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    } finally {
      if (c != null)
        c.close();
    }
  }
    }
}

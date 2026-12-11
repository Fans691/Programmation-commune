using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using utilitaire;
using UtilDB = utilitaire.UtilDB;
using BeanChamp = bean.Champ;

namespace qrcode.generator
{
    public class UtilitaireQrCode
    {
  public enum TypeQrCode
  {
    CRYPTE, SIMPLE
  }
  public virtual void insertQrCode(string id, string texte) {
    insertQrCode(id, texte, TypeQrCode.CRYPTE);
  }
  public virtual void insertQrCode(string id, string texte, TypeQrCode typeQrCode) {
    Connection connection = null;
    PreparedStatement statement = null;
    try {
      if (testIfExist(id)) { updateQrCode(id, texte, typeQrCode); }
      else
      { string qrcode = texte;
        if (typeQrCode.Equals(TypeQrCode.CRYPTE)) {
          GeneratorQrCode g = new GeneratorQrCode(qrcode);
          g.createImage(g.getQrcode() + "qrCodeAccuse.jpg");
          connection = (new UtilDB()).GetConn();
          connection.setAutoCommit(false);
          statement = connection.prepareStatement("INSERT INTO CNAPS_QR_CODE(ID, OBJET, QRCODE) VALUES(?, ?, ?)");
          JFile file = new JFile(g.getQrcode() + "qrCodeAccuse.jpg");
          FileInputStream fIn = new FileInputStream(file);
          statement.setString(1, id);
          statement.setString(2, texte);
          statement.setBlob(3, fIn);
          statement.executeQuery();
          connection.commit();
        } else {
          SimpleGenerator g = new SimpleGenerator(qrcode);
          g.createImage(g.getQrcode() + "qrCodeAccuse.jpg");
          connection = (new UtilDB()).GetConn();
          connection.setAutoCommit(false);
          statement = connection.prepareStatement("INSERT INTO CNAPS_QR_CODE(ID, OBJET, QRCODE) VALUES(?, ?, ?)");
          JFile file = new JFile(g.getQrcode() + "qrCodeAccuse.jpg");
          FileInputStream fIn = new FileInputStream(file);
          statement.setString(1, id);
          statement.setString(2, texte);
          statement.setBlob(3, fIn);
          statement.executeQuery();
          connection.commit();
        }
         }
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    } finally {
      if (connection != null) connection.close();
      if (statement != null) statement.close();
    }
  }
  private void updateQrCode(string id, string texte, TypeQrCode typeQrCode) {
    Connection connection = null;
    PreparedStatement statement = null;
    try {
      string qrcode = texte;
      if (typeQrCode.Equals(TypeQrCode.CRYPTE)) {
        GeneratorQrCode g = new GeneratorQrCode(qrcode);
        g.createImage(g.getQrcode() + "qrCodeAccuse.jpg");
        connection = (new UtilDB()).GetConn();
        connection.setAutoCommit(false);
        statement = connection.prepareStatement("UPDATE CNAPS_QR_CODE SET OBJET = ? , QRCODE = ? WHERE ID = ?");
        JFile file = new JFile(g.getQrcode() + "qrCodeAccuse.jpg");
        FileInputStream fIn = new FileInputStream(file);
        statement.setString(1, texte);
        statement.setBlob(2, fIn);
        statement.setString(3, id);
        statement.executeQuery();
        connection.commit();
      } else {
        SimpleGenerator g = new SimpleGenerator(qrcode);
        g.createImage(g.getQrcode() + "qrCodeAccuse.jpg");
        connection = (new UtilDB()).GetConn();
        connection.setAutoCommit(false);
        statement = connection.prepareStatement("UPDATE CNAPS_QR_CODE SET OBJET = ? , QRCODE = ? WHERE ID = ?");
        JFile file = new JFile(g.getQrcode() + "qrCodeAccuse.jpg");
        FileInputStream fIn = new FileInputStream(file);
        statement.setString(1, texte);
        statement.setBlob(2, fIn);
        statement.setString(3, id);
        statement.executeQuery();
        connection.commit();
      }
    }
    catch (Exception e) {
      e.printStackTrace();
      throw;
    } finally {
      if (connection != null) connection.close();
      if (statement != null) statement.close();
    }
  }
  public virtual bool testIfExist(string id) {
    Connection con = null;
    Statement s = null;
    ResultSet rs = null;
    try {
      con = (new UtilDB()).GetConn();
      string query = "SELECT QRCODE FROM CNAPS_QR_CODE WHERE ID = '" + id + "'";
      s = con.createStatement();
      rs = s.executeQuery(query);
      if (rs.next()) return true;
      return false;
    } catch (Exception ex) {
      ex.printStackTrace();
    } finally {
      if (rs != null) rs.close();
      if (s != null) s.close();
      if (con != null) con.close();
    }
    return false;
  }
  public virtual byte[] getByte(string id) {
    Connection con = null;
    try {
      con = (new UtilDB()).GetConn();
      byte[] res = null;
      string query = "SELECT QRCODE FROM CNAPS_QR_CODE WHERE ID = '" + id + "'";
      Statement s = con.createStatement();
      ResultSet rs = s.executeQuery(query);
      if (rs.next()) {
        Blob signatureBlob = rs.getBlob("QRCODE");
        res = signatureBlob.getBytes(1L, (int)signatureBlob.length());
      }
      s.close();
      return res;
    } catch (Exception ex) {
      ex.printStackTrace();
    } finally {
      if (con != null) {
        con.close();
      }
    }
    return null;
  }
    }
}

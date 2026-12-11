using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using config;
using utilisateur;
using utilitaire;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using Table = config.Table;
using Restriction = utilisateur.Restriction;
using UtilDB = utilitaire.UtilDB;
using BeanChamp = bean.Champ;

namespace modules
{
    public class GestionRole
    {
  public virtual int testRestriction(string idrole, string permission, string table, string direc, Connection c) {
    try {
      Restriction r = new Restriction();
      r.setTablename(table);
      string aw = " AND idaction='" + permission + "' and IDDIRECTION='" + direc + "'";
      Restriction[] res = (Restriction[])CGenUtil.rechercher((ClassMAPTable)r, null, null, c, aw);
      if (res != null && res.Length != 0) {
        return 1;
      }
      return 0;
    } catch (Exception ex) {
      throw ex;
    }
  }
  public virtual string[] getAllTAble(Connection con) {
    try {
      string req = "SELECT table_name FROM matable";
      Statement s = con.createStatement();
      ResultSet res = s.executeQuery(req);
      List<string> v = new List<string>();
      while (res.next()) {
        string st = res.getString(1);
        v.add(st);
      }
      string[] valin = new string[v.size()];
      v.copyInto((object[])valin);
      return valin;
    } catch (Exception e) {
      throw;
    }
  }
  public virtual void ajoutrestriction(string[] valtab, string idrole, string act, Connection c) {
    try {
      for (int i = 0; i < valtab.Length; i++) {
        Restriction r = new Restriction(idrole, act, valtab[i]);
        r.construirePK(c);
        r.insertToTableWithHisto("1060", c);
      }
    } catch (Exception ex) {
      ex.printStackTrace();
      throw ex;
    }
  }
  public virtual void ajoutrestriction(string[] valtab, string idrole, string act, string depart, Connection c) {
    try {
      for (int i = 0; i < valtab.Length; i++) {
        Restriction r = new Restriction(idrole, act, valtab[i], null, null, depart);
        r.construirePK(c);
        r.insertToTableWithHisto("1060", c);
      }
    } catch (Exception ex) {
      ex.printStackTrace();
      throw ex;
    }
  }
  public virtual void modifRestriction(string[] valtab, string idrole, string ajout, string modif, string suppr, string read, HttpServletRequest req, Connection c) {}
  public virtual void updateRestriction(string tab, string rest, string role, string act, HttpServletRequest req, Connection c) {
    try {
      Restriction r = new Restriction();
      r.setId(rest);
      r.deleteToTable();
      if (act != null) {
        r = new Restriction(role, act, tab);
        r.insertToTableWithHisto("UPDATE RESTRICTION");
      }
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
  }
  public virtual Table[] getListeTable(string role, string adr) {
    Connection con = null;
    try {
      con = (new UtilDB()).GetConn();
      string req = "SELECT * FROM matable where 1<2 and  table_name not in(select r.tablename from restriction r where r.idrole='" + role + "' and r.iddirection='" + adr + "')";
      Statement s = con.createStatement();
      ResultSet res = s.executeQuery(req);
      List<Table> v = new List<Table>();
      while (res.next()) {
        Table st = new Table();
        st.setTable_name(res.getString(1));
        v.add(st);
      }
      Table[] valin = new Table[v.size()];
      v.copyInto((object[])valin);
      return valin;
    } catch (SQLException e) {
      throw;
    } finally {
      if (con != null) con.close();
    }
  }
    }
}

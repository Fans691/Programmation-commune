using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using utilitaire;
using ClassMAPTable = bean.ClassMAPTable;
using UtilDB = utilitaire.UtilDB;
using BeanChamp = bean.Champ;

namespace config
{
    public class Table : ClassMAPTable
    {
  private string table_name;
  public Table() {
    setNomTable("table");
  }
  public Table(string name) {
    setNomTable("table");
    this.table_name = name;
  }
  public override string getTuppleID() {
    return null;
  }
  public override string getAttributIDName() {
    return null;
  }
  public virtual string getTable_name() {
    return this.table_name;
  }
  public virtual void setTable_name(string table_name) {
    this.table_name = table_name;
  }
  public virtual Table[] getListeTable(string role) {
    Connection con = (new UtilDB()).GetConn();
    try {
      string req = "SELECT * FROM matable where 1<2 and  table_name not in(select r.nomtable from restriction r where r.idrole='" + role + "')";
      Console.Write(req);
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
    } catch (Exception e) {
      throw;
    } finally {
      if (con != null)
        con.close();
    }
  }
  public virtual Table[] getListeTable(string role, string adr) {
    Connection con = (new UtilDB()).GetConn();
    try {
      string req = "SELECT * FROM matable where 1<2 and  table_name not in(select r.tablename from restriction r where r.idrole='" + role + "' and r.iddirection='" + adr + ")";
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
    } catch (Exception e) {
      throw;
    } finally {
      if (con != null) con.close();
    }
  }
    }
}

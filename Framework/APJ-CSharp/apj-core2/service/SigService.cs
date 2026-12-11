using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using ClassGeom = bean.ClassGeom;
using ClassMAPTable = bean.ClassMAPTable;
using BeanChamp = bean.Champ;

namespace service
{
    public class SigService
    {
  public virtual object avoirInstance(string className) {
    object o = null;
    try {
      Type clazz = JClass.forName(className);
      ConstructorInfo ctor = clazz.getConstructor(null);
      o = ctor.newInstance(null);
    } catch (Exception e) {
      throw;
    }
    return o;
  }
  public virtual string[] getFieldName(ClassMAPTable c) {
    string[] val = null;
    try {
      FieldInfo[] liste = c.getFieldList();
      if (liste != null) {
        val = new string[liste.Length];
        for (int i = 0; i < liste.Length; i++) {
          val[i] = liste[i].getName();
        }
      }
    } catch (Exception e) {
      throw;
    }
    return val;
  }
  public virtual ClassGeom[] callfunction(string functionName, string couche1, string couche2) {
    ClassGeom[] liste = null;
    try {
      Type @base = JClass.forName("bean.ClassGeom");
      Type clazz = JClass.forName(couche1);
      ConstructorInfo ctor = clazz.getConstructor(null);
      object @object = ctor.newInstance(null);
      Type clazz1 = JClass.forName(couche2);
      ConstructorInfo ctor1 = clazz1.getConstructor(null);
      object object1 = ctor1.newInstance(null);
      Type clazz2 = JClass.forName("java.lang.String");
      Type[] cArg = new Type[3];
      cArg[0] = @base;
      cArg[1] = @base;
      cArg[2] = clazz2;
      string aw = "";
      object[] liste11 = { @object, object1, aw };
      if (functionName.compareTo("around") == 0) {
        liste11 = new object[4];
        liste11[0] = @object;
        liste11[1] = object1;
        liste11[2] = "1";
        liste11[3] = aw;
        cArg = new Type[4];
        cArg[0] = @base;
        cArg[1] = @base;
        cArg[2] = clazz2;
        cArg[3] = JClass.forName("java.lang.String");
      }
      liste = (ClassGeom[])GetType().getMethod(functionName, cArg).invoke(this, liste11);
    } catch (Exception e) {
      throw;
    }
    return liste;
  }
  public virtual Dictionary<string, string> getFonction() {
    Dictionary<string, string> liste = new Dictionary<string, string>();
    liste.put("Autour de", "around");
    liste.put("Est disjoint de", "isDisjoint");
    liste.put("Intersecte", "intersect");
    liste.put("Contient", "contains");
    liste.put("Coupe", "cut");
    liste.put("Touche", "touch");
    return liste;
  }
  public virtual ClassGeom[] around(ClassGeom surround, ClassGeom center, string distance, string aw, HttpServletRequest request) {
    ClassGeom[] liste = null;
    try {
      string wr = "";
      FieldInfo[] critere = surround.getFieldList();
      for (int i = 0; i < critere.Length; i++) {
        object val = surround.getValField(critere[i]);
        if (val != null && request.getParameter(critere[i].getName()) != null) {
          if (val is int || val is double) {
            wr = wr + " and b." + critere[i].getName() + " = '" + val + "'";
          } else {
            wr = wr + " and b." + critere[i].getName() + " like '%" + val + "%'";
          }
        }
      }
      string requete = "SELECT a.*,ST_Distance(a.geom, b.geom)\nFROM " + surround.getNomTable() + " a\nLEFT JOIN " + center.getNomTable() + " b\nON ST_DWithin(a.geom, b.geom, " + distance + ")\nwhere ST_Distance(a.geom, b.geom)>0 " + wr + " " + aw;
      Console.WriteLine(requete);
      liste = (ClassGeom[])CGenUtil.rechercher((ClassMAPTable)surround, requete);
    } catch (Exception e) {
      throw;
    }
    return liste;
  }
  public virtual ClassGeom[] intersect(ClassGeom surround, ClassGeom center, string aw) {
    ClassGeom[] liste = null;
    try {
      string requete = "SELECT a.*,ST_Intersects(a.geom, b.geom)\nFROM " + surround.getNomTable() + " a\nLEFT JOIN " + center.getNomTable() + " b\nON ST_Intersects(a.geom, b.geom)\nwhere ST_Intersects(a.geom, b.geom) is not null " + aw;
      Console.WriteLine("requete=" + requete);
      liste = (ClassGeom[])CGenUtil.rechercher((ClassMAPTable)surround, requete);
    } catch (Exception e) {
      throw;
    }
    return liste;
  }
  public virtual ClassGeom[] isDisjoint(ClassGeom surround, ClassGeom center, string aw) {
    ClassGeom[] liste = null;
    try {
      string requete = "SELECT a.*,ST_Disjoint(a.geom, b.geom)\nFROM " + surround.getNomTable() + " a\nLEFT JOIN " + center.getNomTable() + " b\nON ST_Disjoint(a.geom, b.geom)\nwhere ST_Disjoint(a.geom, b.geom) is not null " + aw;
      liste = (ClassGeom[])CGenUtil.rechercher((ClassMAPTable)surround, requete);
      Console.WriteLine(requete);
    } catch (Exception e) {
      throw;
    }
    return liste;
  }
  public virtual ClassGeom[] contains(ClassGeom surround, ClassGeom center, string aw) {
    ClassGeom[] liste = null;
    try {
      string requete = "SELECT a.*,ST_Contains(a.geom, b.geom)\nFROM " + surround.getNomTable() + " a\nLEFT JOIN " + center.getNomTable() + " b\nON ST_Contains(a.geom, b.geom)\nwhere ST_Contains(a.geom, b.geom) is not null " + aw;
      Console.WriteLine(requete);
      liste = (ClassGeom[])CGenUtil.rechercher((ClassMAPTable)surround, requete);
    } catch (Exception e) {
      throw;
    }
    return liste;
  }
  public virtual ClassGeom[] cut(ClassGeom surround, ClassGeom center, string aw) {
    ClassGeom[] liste = null;
    try {
      string requete = "SELECT a.*,ST_Crosses(a.geom, b.geom)\nFROM " + surround.getNomTable() + " a\nLEFT JOIN " + center.getNomTable() + " b\nON ST_Crosses(a.geom, b.geom)\nwhere ST_Crosses(a.geom, b.geom) is not null " + aw;
      Console.WriteLine(requete);
      liste = (ClassGeom[])CGenUtil.rechercher((ClassMAPTable)surround, requete);
    } catch (Exception e) {
      throw;
    }
    return liste;
  }
  public virtual ClassGeom[] touch(ClassGeom surround, ClassGeom center, string aw) {
    ClassGeom[] liste = null;
    try {
      string requete = "SELECT a.*,ST_Touches(a.geom, b.geom)\nFROM " + surround.getNomTable() + " a\nLEFT JOIN " + center.getNomTable() + " b\nON ST_Touches(a.geom, b.geom)\nwhere ST_Touches(a.geom, b.geom) is not null " + aw;
      Console.WriteLine(requete);
      liste = (ClassGeom[])CGenUtil.rechercher((ClassMAPTable)surround, requete);
    } catch (Exception e) {
      throw;
    }
    return liste;
  }
  public virtual int getTypeGeom(ClassGeom geometry) {
    int val = 0;
    try {
      if (CGenUtil.getValeurFieldByMethod((ClassMAPTable)geometry, "geom") != null) {
        string value = CGenUtil.getValeurFieldByMethod((ClassMAPTable)geometry, "geom").toString();
        if (value.contains("POINT"))
          return 1;
        if (value.contains("POLYGON"))
          return 2;
        if (value.contains("LINESTRING"))
          return 3;
        if (value.contains("CIRCLE")) {
          return 4;
        }
      }
    } catch (Exception e) {
      throw;
    }
    return val;
  }
  public virtual Point[] getAllPoints(ClassGeom geometry) {
    Point[] liste = null; try {
      Polygon p; LineString l;
      int test = getTypeGeom(geometry);
      switch (test) {
        case 1:
          liste = new Point[1];
          liste[0] = new Point(CGenUtil.getValeurFieldByMethod((ClassMAPTable)geometry, "geom").toString());
          break;
        case 2:
          p = new Polygon(CGenUtil.getValeurFieldByMethod((ClassMAPTable)geometry, "geom").toString());
          liste = p.getRing(0).getPoints();
          break;
        case 3:
          l = new LineString(CGenUtil.getValeurFieldByMethod((ClassMAPTable)geometry, "geom").toString());
          liste = l.getPoints();
          break;
      }
    } catch (Exception e) {
      throw;
    }
    return liste;
  }
  public virtual int getTypeGeom(ClassGeom geometry, string champ) {
    int val = 0;
    try {
      if (CGenUtil.getValeurFieldByMethod((ClassMAPTable)geometry, champ) != null) {
        string value = CGenUtil.getValeurFieldByMethod((ClassMAPTable)geometry, champ).toString();
        if (value.contains("POINT"))
          return 1;
        if (value.contains("POLYGON"))
          return 2;
        if (value.contains("LINESTRING"))
          return 3;
        if (value.contains("CIRCLE")) {
          return 4;
        }
      }
    } catch (Exception e) {
      throw;
    }
    return val;
  }
  public virtual Point[] getAllPoints(ClassGeom geometry, string champ) {
    Point[] liste = null; try {
      Polygon p; LineString l;
      int test = getTypeGeom(geometry, champ);
      switch (test) {
        case 1:
          liste = new Point[1];
          liste[0] = new Point(CGenUtil.getValeurFieldByMethod((ClassMAPTable)geometry, champ).toString());
          break;
        case 2:
          p = new Polygon(CGenUtil.getValeurFieldByMethod((ClassMAPTable)geometry, champ).toString());
          liste = p.getRing(0).getPoints();
          break;
        case 3:
          l = new LineString(CGenUtil.getValeurFieldByMethod((ClassMAPTable)geometry, champ).toString());
          liste = l.getPoints();
          break;
      }
    } catch (Exception e) {
      throw;
    }
    return liste;
  }
    }
}

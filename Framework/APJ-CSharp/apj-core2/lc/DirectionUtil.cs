using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using GenUtil = bean.GenUtil;
using BeanChamp = bean.Champ;

namespace lc
{
    public class DirectionUtil : GenUtil
    {
  public DirectionUtil() : base("direction", "lc.Direction") {
  }
  public override object[] resultatGen(ResultSet rs) {
    try {
      int i = 0;
      Direction temp = null;
      List<Direction> vect = new List<Direction>();
      while (rs.next()) {
        temp = new Direction(rs.getString(1), rs.getString(2), rs.getString(3), rs.getDouble(4), rs.getString(5));
        vect.add(i, temp);
        i++;
      }
      Direction[] retour = new Direction[i];
      vect.copyInto((object[])retour);
      return (object[])retour;
    }
    catch (Exception s) {
      Console.WriteLine("Recherche Direction " + s.getMessage());
      return null;
    } finally {
      try {
        if (rs != null)
          rs.close();
      } catch (SQLException e) {
        Console.WriteLine("Erreur Fermeture SQL Direction " + e.getMessage());
      }
    }
  }
  public override object[] resultatLimit(int numBloc, ResultSet rs) {
    throw new UnsupportedOperationException("Method resultatLimit() not yet implemented.");
  }
    }
}

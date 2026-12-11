using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace files
{
    public sealed class Log
    {
  int numero = 0;
  public static void log(string s) {
    if (afficherTemoin == 1) {
      Console.WriteLine(" Log : ".concat(JString.valueOf(JString.valueOf(s))));
    }
  }
  public static void setLog(string log) {
    if (afficherTemoin != 1) {
      Console.WriteLine(" - ".concat(JString.valueOf(JString.valueOf(log))));
    }
  }
  public static void afficher() {
    afficherTemoin = 1;
  }
  public static void masquer() {
    afficherTemoin = 0;
  }
  public static void logFile(string s1) {}
  public static byte afficherTemoin = 1;
    }
}

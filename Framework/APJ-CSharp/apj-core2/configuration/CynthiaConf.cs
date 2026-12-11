using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace configuration
{
    public class CynthiaConf
    {
  public static Properties properties = new Properties();
  public static ClassLoader classLoader = JThread.currentThread().getContextClassLoader();
  public static Properties load() {
    try {
      if (properties.isEmpty())
        properties.load(classLoader.getResourceAsStream("apj.properties"));
      return properties;
    } catch (IOException ex) {
      Logger.getLogger(typeof(CynthiaConf).getName()).log(Level.SEVERE, (string)null, ex);
      return null;
    }
  }
    }
}

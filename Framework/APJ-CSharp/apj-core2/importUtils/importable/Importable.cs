using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace importUtils.importable
{
    public interface Importable
    {
  void buildSelf(Dictionary<string, string> paramHashMap, Connection paramConnection) ;
  string[] importedFields();
  Importable duplicate() ;
  bool withHeader();
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace importUtils.inputStreamTranslater
{
    public interface InputStreamTranslater
    {
  List<Dictionary<string, string>> translate(Stream paramInputStream, string[] paramArrayOfString, bool paramBoolean) ;
    }
}

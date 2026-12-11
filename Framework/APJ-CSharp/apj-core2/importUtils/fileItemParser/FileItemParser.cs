using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using importUtils.inputStreamTranslater;
using InputStreamTranslater = importUtils.inputStreamTranslater.InputStreamTranslater;
using BeanChamp = bean.Champ;

namespace importUtils.fileItemParser
{
    public class FileItemParser
    {
  private static Dictionary<string, InputStreamTranslater> CONTEXT = new Dictionary<string, InputStreamTranslater>(); static FileItemParser() {
    ISTtranslaterEnum[] map = ISTtranslaterEnum.values();
    foreach (ISTtranslaterEnum state in map) CONTEXT.put(state.type(), state.parser());
  }
  public virtual List<Dictionary<string, string>> parse(FileItem fileItem, string[] fields, bool @bool) {
    try {
      string fileName = fileItem.getName();
      Console.WriteLine("filename " + fileName);
      string extension = fileName.split("\\.")[(fileName.split("\\.")).Length - 1];
      Console.WriteLine("extension " + extension);
      InputStreamTranslater translater = CONTEXT.get(extension);
      return translater.translate(fileItem.getInputStream(), fields, @bool);
    }
    catch (Exception e) {
      throw;
    }
  }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using importUtils.fileItemParser;
using importUtils.importable;
using ClassMAPTable = bean.ClassMAPTable;
using FileItemParser = importUtils.fileItemParser.FileItemParser;
using Importable = importUtils.importable.Importable;
using BeanChamp = bean.Champ;

namespace importUtils
{
    public class Importer
    {
  public virtual void importFile(Importable importable, FileItem fileItem, string refUser, Connection connection) {
    try {
      FileItemParser parser = new FileItemParser();
      string[] fields = importable.importedFields();
      List<Dictionary<string, string>> list = parser.parse(fileItem, fields, importable.withHeader());
      for (int i = 0; i < list.size(); i++) {
        Importable imp = importable.duplicate();
        imp.buildSelf(list.get(i), connection);
        ClassMAPTable cmt = (ClassMAPTable)imp;
        cmt.createObject(refUser, connection);
      }
    } catch (Exception e) {
      throw;
    }
  }
    }
}

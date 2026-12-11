using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace reporting.mapping
{
    public class CRContentLib : CRContent
    {
  private string grapheLib;
  public CRContentLib() {
    setNomTable("CRCONTENTLIB");
  }
  public virtual string getGrapheLib() {
    return this.grapheLib;
  }
  public virtual void setGrapheLib(string grapheLib) {
    this.grapheLib = grapheLib;
  }
    }
}

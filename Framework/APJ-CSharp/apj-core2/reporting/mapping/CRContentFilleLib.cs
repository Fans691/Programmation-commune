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
    public class CRContentFilleLib : CRContentFille
    {
  private string colSommeLib;
  private string colDateLib;
  public CRContentFilleLib() {
    setNomTable("CRCONTENTFILLELIB");
  }
  public virtual string getColSommeLib() {
    return this.colSommeLib;
  }
  public virtual void setColSommeLib(string colSommeLib) {
    this.colSommeLib = colSommeLib;
  }
  public virtual string getColDateLib() {
    return this.colDateLib;
  }
  public virtual void setColDateLib(string colDateLib) {
    this.colDateLib = colDateLib;
  }
    }
}

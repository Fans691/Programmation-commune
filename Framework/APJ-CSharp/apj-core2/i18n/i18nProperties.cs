using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace i18n
{
    public class i18nProperties
    {
  private Locale locale;
  private ResourceBundle resourceBundle;
  public virtual Locale getLocale() {
    return this.locale;
  }
  public virtual void setLocale(string local) {}
  public virtual ResourceBundle getResourceBundle() {
    return this.resourceBundle;
  }
  public virtual void setResourceBundle(string resourceBundle) {
    ResourceBundle rB = ResourceBundle.getBundle(resourceBundle, getLocale());
    this.resourceBundle = rB;
  }
    }
}

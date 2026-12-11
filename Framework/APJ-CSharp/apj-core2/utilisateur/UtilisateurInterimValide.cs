using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace utilisateur
{
    public class UtilisateurInterimValide : UtilisateurInterim
    {
  private int rang;
  public UtilisateurInterimValide() {
    setNomTable("UTILISATEUR_INTERIM_VALIDE");
  }
  public virtual int getRang() {
    return this.rang;
  }
  public virtual void setRang(int rang) {
    this.rang = rang;
  }
    }
}

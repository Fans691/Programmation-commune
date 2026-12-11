using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace mg.cnaps.notification
{
    public class NotificationLibelleS : NotificationLibelle
    {
  private string sous_prestation_libelle;
  private string heure;
  public NotificationLibelleS() {
    setNomTable("NOTIFICATION_LIBELLE3");
  }
  public virtual string getSous_prestation_libelle() {
    return this.sous_prestation_libelle;
  }
  public virtual void setSous_prestation_libelle(string sous_prestation_libelle) {
    this.sous_prestation_libelle = sous_prestation_libelle;
  }
  public virtual string getHeure() {
    return this.heure;
  }
  public virtual void setHeure(string heure) {
    this.heure = heure;
  }
    }
}

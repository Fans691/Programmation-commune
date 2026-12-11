using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using TypeObjet = bean.TypeObjet;
using BeanChamp = bean.Champ;

namespace reporting.mapping
{
    public class MailRapport : TypeObjet
    {
  public MailRapport() {
    setNomTable("MAILRAPPORT");
  }
  public override void construirePK(Connection c) {
    preparePk("MR", "getseqMailRapport");
    setId(makePK(c));
  }
    }
}

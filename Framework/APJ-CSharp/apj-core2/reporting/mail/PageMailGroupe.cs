using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using reporting.utilitaire;
using utilitaire;
using UtilitaireCR = reporting.utilitaire.UtilitaireCR;
using UtilDB = utilitaire.UtilDB;
using BeanChamp = bean.Champ;

namespace reporting.mail
{
    public class PageMailGroupe
    {
  public virtual string genererPageMailGroupe(MailContentGroupe[] mailContentGroupes, int nature, Date daty, Connection c) {
    if (c == null) {
      c = (new UtilDB()).GetConn();
    }
    StringBuilder sb = new StringBuilder();
    sb.append(UtilitaireCR.pageGroupeEntete());
    for (int i = 0; i < mailContentGroupes.Length; i++) {
      sb.append(mailContentGroupes[i].genererMailContentGroupe(nature, daty, c));
    }
    sb.append(UtilitaireCR.basPage());
    return sb.toString();
  }
  public virtual string genererPageMailGroupeAWhere(MailContentGroupe[] mailContentGroupes, Connection c, string aWhere) {
    if (c == null) {
      c = (new UtilDB()).GetConn();
    }
    StringBuilder sb = new StringBuilder();
    sb.append(UtilitaireCR.pageGroupeEntete());
    for (int i = 0; i < mailContentGroupes.Length; i++) {
      sb.append(mailContentGroupes[i].genererMailContentGroupeAWhere(c, aWhere));
    }
    sb.append(UtilitaireCR.basPage());
    return sb.toString();
  }
    }
}

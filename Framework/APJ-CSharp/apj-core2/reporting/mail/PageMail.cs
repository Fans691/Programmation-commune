using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using reporting.mapping;
using reporting.utilitaire;
using utilitaire;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using CRContent = reporting.mapping.CRContent;
using UtilitaireCR = reporting.utilitaire.UtilitaireCR;
using UtilDB = utilitaire.UtilDB;
using BeanChamp = bean.Champ;

namespace reporting.mail
{
    public class PageMail
    {
  private string Objet;
  public virtual string getObjet() {
    return this.Objet;
  }
  public virtual void setObjet(string objet) {
    this.Objet = objet;
  }
  public virtual MailContent[] allMailContent(Connection c) {
    if (c == null) {
      c = (new UtilDB()).GetConn();
    }
    CRContent crContent = new CRContent();
    CRContent[] crContents = (CRContent[])CGenUtil.rechercher((ClassMAPTable)crContent, null, null, c, " order by ordre asc");
    MailContent[] mailContents = new MailContent[crContents.Length];
    for (int i = 0; i < crContents.Length; i++) {
      mailContents[i] = MailContent.transformerCRtoMail(crContents[i], c);
    }
    return mailContents;
  }
  public virtual string genererPageMail(int nature, Date daty, Connection c) {
    if (c == null) {
      c = (new UtilDB()).GetConn();
    }
    MailContent[] mailContents = allMailContent(c);
    string page = genererPageMail(mailContents, nature, daty, c);
    return page;
  }
  public virtual string genererPageMail(MailContent[] mailContents, int nature, Date daty, Connection c) {
    if (c == null) {
      c = (new UtilDB()).GetConn();
    }
    string page = UtilitaireCR.pageEntete();
    for (int i = 0; i < mailContents.Length; i++) {
      page = page + mailContents[i].genererMailContent(nature, daty, c);
    }
    page = page + UtilitaireCR.basPage();
    return page;
  }
  public virtual string genererPageMailAWhere(MailContent[] mailContents, Connection c, string aWhere) {
    if (c == null) {
      c = (new UtilDB()).GetConn();
    }
    string page = UtilitaireCR.pageEntete();
    for (int i = 0; i < mailContents.Length; i++) {
      page = page + mailContents[i].genererMailContent(c, aWhere);
    }
    page = page + UtilitaireCR.basPage();
    return page;
  }
    }
}

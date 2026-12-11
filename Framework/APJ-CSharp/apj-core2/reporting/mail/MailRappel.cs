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
using MailRappelTemplate = reporting.mapping.MailRappelTemplate;
using MailRappelTemplateParagraphe = reporting.mapping.MailRappelTemplateParagraphe;
using UtilitaireCR = reporting.utilitaire.UtilitaireCR;
using UtilDB = utilitaire.UtilDB;
using BeanChamp = bean.Champ;

namespace reporting.mail
{
    public class MailRappel
    {
  private string lienLogo;
  private string nom;
  private string titre;
  private string template;
  private string[] paragraphe;
  private string[] contacts;
  private Dictionary<string, object> data;
  public virtual string getLienLogo() {
    return this.lienLogo;
  }
  public virtual void setLienLogo(string lienLogo) {
    this.lienLogo = lienLogo;
  }
  public virtual string getNom() {
    return this.nom;
  }
  public virtual void setNom(string nom) {
    this.nom = nom;
  }
  public virtual string getTitre() {
    return this.titre;
  }
  public virtual void setTitre(string titre) {
    this.titre = titre;
  }
  public virtual string[] getParagraphe() {
    return this.paragraphe;
  }
  public virtual void setParagraphe(string[] paragraphe) {
    this.paragraphe = paragraphe;
  }
  public virtual string[] getContacts() {
    return this.contacts;
  }
  public virtual void setContacts(string[] contacts) {
    this.contacts = contacts;
  }
  public virtual string getTemplate() {
    return this.template;
  }
  public virtual void setTemplate(string template) {
    this.template = template;
  }
  public virtual Dictionary<string, object> getData() {
    return this.data;
  }
  public virtual void setData(Dictionary<string, object> data) {
    this.data = data;
  }
  public virtual void loadTemplate() {
    loadTemplate(getTemplate(), null);
  }
  public virtual void loadTemplate(string template) {
    loadTemplate(template, null);
  }
  public virtual void loadTemplate(string template, Connection c) {
    setTemplate(template);
    loadTemplate(c);
  }
  public virtual void loadTemplate(Connection c) {
    if (getTemplate() != null && !getTemplate().Equals("")) {
      if (c == null) {
        c = (new UtilDB()).GetConn();
      }
      string aWhere = " and id = '" + getTemplate() + "'";
      MailRappelTemplate[] mailRappelTemplates = (MailRappelTemplate[])CGenUtil.rechercher((ClassMAPTable)new MailRappelTemplate(), null, null, c, aWhere);
      if (mailRappelTemplates.Length == 0) {
        throw new Exception("Template introuvable");
      }
      setLienLogo(mailRappelTemplates[0].getLienLogo());
      setNom(mailRappelTemplates[0].getNom());
      setTitre(mailRappelTemplates[0].getTitre());
      string apresWhere = " and idMailRappelTemplate = '" + mailRappelTemplates[0].getId() + "' order by ordre";
      MailRappelTemplateParagraphe[] mailRappelTemplateParagraphes = (MailRappelTemplateParagraphe[])CGenUtil.rechercher((ClassMAPTable)new MailRappelTemplateParagraphe(), null, null, c, apresWhere);
      string[] paragraphes = new string[mailRappelTemplateParagraphes.Length];
      for (int i = 0; i < mailRappelTemplateParagraphes.Length; i++) {
        paragraphes[i] = mailRappelTemplateParagraphes[i].getParagraphe();
      }
      setParagraphe(paragraphes);
    }
  }
  public virtual string genererMailRappelTemplateHtml() {
    string mail = "";
    mail = mail + UtilitaireCR.pageRappelEntete();
    mail = mail + UtilitaireCR.pageRappelLogoTitre(getLienLogo(), getNom(), getTitre());
    mail = mail + UtilitaireCR.pageRappelCorpsMessage(getParagraphe(), getContacts());
    mail = mail + UtilitaireCR.pageRappelFooter();
    return mail;
  }
  public virtual string genererMailRappel() {
    string mail = genererMailRappelTemplateHtml();
    if (getData() != null) {
      mail = UtilitaireCR.bindDynamicData(mail, getData());
    }
    return mail;
  }
    }
}

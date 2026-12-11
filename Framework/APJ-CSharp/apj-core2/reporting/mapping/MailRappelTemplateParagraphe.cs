using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using ClassFille = bean.ClassFille;
using BeanChamp = bean.Champ;

namespace reporting.mapping
{
    public class MailRappelTemplateParagraphe : ClassFille
    {
  private string id;
  private string idMailRappelTemplate;
  private string paragraphe;
  private int ordre;
  public MailRappelTemplateParagraphe() {
    setNomTable("mailRappelTemplateParagraphe");
  }
  public virtual string getId() {
    return this.id;
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getIdMailRappelTemplate() {
    return this.idMailRappelTemplate;
  }
  public virtual void setIdMailRappelTemplate(string idMailRappelTemplate) {
    this.idMailRappelTemplate = idMailRappelTemplate;
  }
  public virtual string getParagraphe() {
    return this.paragraphe;
  }
  public virtual void setParagraphe(string paragraphe) {
    this.paragraphe = paragraphe;
  }
  public virtual int getOrdre() {
    return this.ordre;
  }
  public virtual void setOrdre(int ordre) {
    this.ordre = ordre;
  }
    }
}

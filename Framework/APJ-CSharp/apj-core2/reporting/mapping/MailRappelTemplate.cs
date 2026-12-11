using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using ClassMere = bean.ClassMere;
using BeanChamp = bean.Champ;

namespace reporting.mapping
{
    public class MailRappelTemplate : ClassMere
    {
  private string id;
  private string lienLogo;
  private string nom;
  private string titre;
  public MailRappelTemplate() {
    setNomTable("mailRappelTemplate");
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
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
    }
}

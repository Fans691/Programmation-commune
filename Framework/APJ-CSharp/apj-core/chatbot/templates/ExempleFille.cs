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

namespace chatbot.templates
{
    public class ExempleFille : ClassFille
    {
  string id;
  string idMere;
  string var2;
  public ExempleFille() {
    setNomTable("exemple_fille");
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public override string getNomClasseMere() {
    return "chatbot.templates.ExempleMere";
  }
  public override string getLiaisonMere() {
    return "idMere";
  }
  public override void construirePK(Connection c) {
    preparePk("EF", "getSeqExempleFille");
    setId(makePK(c));
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getIdMere() {
    return this.idMere;
  }
  public virtual void setIdMere(string idMere) {
    this.idMere = idMere;
  }
  public virtual string getVar2() {
    return this.var2;
  }
  public virtual void setVar2(string var2) {
    this.var2 = var2;
  }
    }
}

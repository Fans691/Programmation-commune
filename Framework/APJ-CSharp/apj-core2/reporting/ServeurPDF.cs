using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using ClassEtat = bean.ClassEtat;
using BeanChamp = bean.Champ;

namespace reporting
{
    public class ServeurPDF : ClassEtat
    {
  private string id;
  private string nom_objet;
  private string idobjet;
  private string remarque;
  public ServeurPDF() {
    setNomTable("SERVEUR_PDF_CNAPS");
  }
  public ServeurPDF(string id, string nom_objet, string idobjet) {
    setId(id);
    setNom_objet(nom_objet);
    setIdobjet(idobjet);
    setNomTable("SERVEUR_PDF_CNAPS");
  }
  public ServeurPDF(string nom_objet, string idobjet) {
    setNom_objet(nom_objet);
    setIdobjet(idobjet);
    setNomTable("SERVEUR_PDF_CNAPS");
  }
  public ServeurPDF(string id, string nom_objet, string idobjet, string remarque) {
    setId(id);
    setNom_objet(nom_objet);
    setIdobjet(idobjet);
    setRemarque(remarque);
    setNomTable("SERVEUR_PDF_CNAPS");
  }
  public virtual string getId() {
    return this.id;
  }
  public virtual void setId(string id) {
    this.id = id;
  }
  public virtual string getNom_objet() {
    return this.nom_objet;
  }
  public virtual void setNom_objet(string nom_objet) {
    this.nom_objet = nom_objet;
  }
  public virtual string getIdobjet() {
    return this.idobjet;
  }
  public virtual void setIdobjet(string idobjet) {
    this.idobjet = idobjet;
  }
  public virtual string getRemarque() {
    return this.remarque;
  }
  public virtual void setRemarque(string remarque) {
    this.remarque = remarque;
  }
  public override string getTuppleID() {
    return this.id;
  }
  public override string getAttributIDName() {
    return "id";
  }
  public override void construirePK(Connection c) {
    preparePk("PEX", "getSeqServeurPdfCnaps");
    setId(makePK(c));
  }
    }
}

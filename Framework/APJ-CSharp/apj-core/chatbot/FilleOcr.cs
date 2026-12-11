using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace chatbot
{
    public class FilleOcr
    {
  string idProduit;
  double qte;
  double pu;
  public virtual string getIdProduit() {
    return this.idProduit;
  }
  public virtual void setIdProduit(string idProduit) {
    this.idProduit = idProduit;
  }
  public virtual double getQte() {
    return this.qte;
  }
  public virtual void setQte(double qte) {
    this.qte = qte;
  }
  public virtual double getPu() {
    return this.pu;
  }
  public virtual void setPu(double pu) {
    this.pu = pu;
  }
    }
}

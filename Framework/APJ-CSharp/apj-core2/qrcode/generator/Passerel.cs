using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace qrcode.generator
{
    public class Passerel
    {
  private bool isCrypt = false;
  private string texte = "";
  private GeneratorQrCode g;
  private SimpleGenerator sg;
  public Passerel() {}
  public virtual string getTexte() {
    return this.texte;
  }
  public virtual void setTexte(string txt) {
    this.texte = txt;
  }
  public virtual bool getCrypt() {
    return this.isCrypt;
  }
  public virtual void setCrypt(bool crypt) {
    this.isCrypt = crypt;
  }
  public Passerel(string text, bool iscrypt) {
    this.texte = text;
    this.isCrypt = iscrypt;
  }
  public virtual BufferedImage Generate() {
    if (!this.texte.Equals("")) {
      if (!this.isCrypt) {
        this.sg = new SimpleGenerator(this.texte);
        return this.sg.createImages();
      }
      this.g = new GeneratorQrCode(this.texte);
      return this.g.createImages();
    }
    return null;
  }
    }
}

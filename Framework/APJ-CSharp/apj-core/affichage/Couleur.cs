using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using bean;
using constante;
using JavaCompat;
using user;
using utilitaire;
using BeanChamp = bean.Champ;

namespace affichage
{
    public class Couleur
    {
  private static int couleurMax = 255;
  private static int opaciteMax = 1;
  int r;
  int v;
  int b;
  double a = 1.0D;
  public Couleur(int r, int v, int b) {
    setR(r);
    setV(v);
    setB(b);
  }
  public Couleur(int r, int v, int b, double a) {
    setR(r);
    setV(v);
    setB(b);
    setA(a);
  }
  public virtual Couleur[] genererCouleur(int pas, int taille) {
    Couleur[] couleurs = new Couleur[taille];
    int[] rvb = new int[3];
    if (taille > 0)
      couleurs[0] = this;
    int max = 2;
    if (getR() > getV() && getR() > getB()) {
      max = 0;
    } else if (getV() > getB() && getV() > getB()) {
      max = 1;
    } else if (getB() > getV() && getB() > getR()) {
      max = 2;
    }
    rvb[0] = getR();
    rvb[1] = getV();
    rvb[2] = getB();
    for (int i = 1; i < taille; i++) {
      int temp = pas;
      int indice = max;
      for (rvb[indice] = rvb[indice] + temp; rvb[indice] + temp > 255; ) {
        rvb[indice] = rvb[indice] - 255 - 1;
        temp = 1;
        if (indice == 0) {
          indice = 2; continue;
        }
        indice--;
      }
      couleurs[i] = new Couleur(rvb[0], rvb[1], rvb[2]);
    }
    return couleurs;
  }
  public Couleur() {}
  public virtual int getR() {
    return this.r;
  }
  public virtual void setR(int r) {
    if (r < 0 || r > 255) {
      throw new Exception("Erreur : r invalide");
    }
    this.r = r;
  }
  public virtual int getV() {
    return this.v;
  }
  public virtual void setV(int v) {
    if (v < 0 || v > 255) {
      throw new Exception("Erreur : v invalide");
    }
    this.v = v;
  }
  public virtual int getB() {
    return this.b;
  }
  public virtual void setB(int b) {
    if (b < 0 || b > 255) {
      throw new Exception("Erreur : b invalide");
    }
    this.b = b;
  }
  public virtual double getA() {
    return this.a;
  }
  public virtual void addR(int pas) {
    int temp = this.r + pas;
    if (temp > 255) {
      this.r = 255;
      temp -= 255;
      addV(temp);
    } else if (temp == 510) {
      this.r = 0;
    } else {
      this.r = temp;
    }
  }
  public virtual void addV(int pas) {
    int temp = this.v + pas;
    if (temp > 255) {
      this.v = 255;
      temp -= 255;
      addB(temp);
    } else if (temp == 510) {
      this.v = 0;
    } else {
      this.v = temp;
    }
  }
  public virtual void addB(int pas) {
    int temp = this.b + pas;
    if (temp > 255 && temp < 510) {
      this.b = 255;
      temp -= 255;
      addR(temp);
    } else if (temp == 510) {
      this.b = 0;
    } else {
      this.b = temp;
    }
  }
  public virtual void setA(double a) {
    if (a < 0.0D || a > 1.0D) {
      throw new Exception("Erreur : a invalide");
    }
    this.a = a;
  }
  public virtual string getCouleur() {
    return JString.format("rgba(%s,%s,%s,%s)", new object[] { Integer.valueOf(this.r), Integer.valueOf(this.v), Integer.valueOf(this.b), JDouble.valueOf(this.a) });
  }
  public virtual void addRVB(int pas) {
    int tr = this.r, tv = this.v, tb = this.b;
    tr += pas;
    if (tr > 255) {
      tr = 255;
      tv += pas;
      if (tv > 255) {
        tv = 255;
        tb += pas;
        if (tb > 255) {
          tb = 255;
        }
      }
    }
    setR(tr);
    setV(tv);
    setB(tb);
  }
  public virtual void addAll(int pas) {
    int temp = this.r;
    temp += pas;
    if (temp > 255) {
      temp = 255;
    }
    setR(temp);
    temp = this.v;
    temp += pas;
    if (temp > 255) {
      temp = 255;
    }
    setV(temp);
    temp = this.b;
    temp += pas;
    if (temp > 255) {
      temp = 255;
    }
    setB(temp);
  }
  public virtual Couleur[] getCouleurs(int pas, int taille) {
    Couleur[] couleurs = new Couleur[taille];
    couleurs[0] = this;
    bool monter = true;
    int indice = 1;
    for (int i = 1; i < taille; i++) {
      couleurs[i] = new Couleur(couleurs[i - 1].getR(), couleurs[i - 1].getV(), couleurs[i - 1].getB());
      couleurs[i].addR(pas);
      if (couleurs[i].Equals(couleurs[i - 1])) {
        indice++;
        if (indice % 3 == 0) {
          couleurs[i].setR(0);
        }
        if (indice % 3 == 1) {
          couleurs[i].setV(0);
        }
        if (indice % 3 == 2) {
          couleurs[i].setB(0);
        }
      }
    }
    return couleurs;
  }
  public virtual bool equals(Couleur couleur) {
    bool verifier = false;
    if (this.r == couleur.r && this.v == couleur.v && this.b == couleur.b && this.a == couleur.a) {
      verifier = true;
    }
    return verifier;
  }
    }
}

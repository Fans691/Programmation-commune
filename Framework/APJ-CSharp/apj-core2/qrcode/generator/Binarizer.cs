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
    public class Binarizer
    {
  public int E;
  public Binarizer(int e) {
    this.E = e;
  }
  public virtual string toBin() {
    string Resultat = "";
    int i = 0;
    List<bool> res = new List<bool>();
    if (this.E == 1) {
      bool b = true;
      res.add(JBoolean.valueOf(b));
    }
    else if (this.E == 0) {
      bool b = false;
      res.add(JBoolean.valueOf(b));
    }  int q;
    while ((q = this.E / 2) != 0) {
      if (q != 1) {
        int r = this.E % 2;
        if (r == 1) {
          bool b = true;
          res.add(JBoolean.valueOf(b));
        } else {
          bool b = false;
          res.add(JBoolean.valueOf(b));
        }
        this.E = q;
        i++; continue;
      }
      if (q == 1) {
        int r = this.E % 2;
        if (r == 1) {
          bool b = true;
          res.add(JBoolean.valueOf(b));
        } else {
          bool b = false;
          res.add(JBoolean.valueOf(b));
        }
        bool bol = true;
        res.add(JBoolean.valueOf(bol));
        break;
      }
    }
    BitSet bt = new BitSet(res.size());
    int k = 0; int j;
    for (j = res.size() - 1; j >= 0; j--) {
      bt.set(j, ((bool)res.get(k)));
      k++;
    }
    for (j = 0; j < bt.length(); j++) {
      if (bt.get(j))
      { Resultat = Resultat + "1"; }
      else { Resultat = Resultat + "0"; }
    }
    return Resultat;
  }
    }
}

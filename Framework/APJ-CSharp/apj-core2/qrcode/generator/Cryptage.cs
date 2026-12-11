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
    public class Cryptage
    {
  public int M;
  public int E;
  public int N;
  public Cryptage(int m, int e, int n) {
    this.M = m;
    this.E = e;
    this.N = n;
  }
  public virtual int calculate() {
    int c = 1;
    string b = (new Binarizer(this.E)).toBin();
    int k = b.length();
    for (int i = 0; i < k; i++) {
      if (b.charAt(i) == '0') {
        c = puissance(c, 2) % this.N;
      } else {
        c = puissance(c, 2) * this.M % this.N;
      }
    }
    return c;
  }
  private int puissance(int x, int n) {
    int resPuis = 1;
    if (x == 0) return 0;
    if (n == 0) return 1;
    for (int i = 0; i < n; i++) {
      resPuis *= x;
    }
    return resPuis;
  }
    }
}

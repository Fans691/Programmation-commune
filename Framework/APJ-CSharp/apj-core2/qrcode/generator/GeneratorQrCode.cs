using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using configuration;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;
using CynthiaConf = configuration.CynthiaConf;
using BeanChamp = bean.Champ;

namespace qrcode.generator
{
    public class GeneratorQrCode : JPanel
    {
  private string text = "";
  private BufferedImage image;
  Properties prop = CynthiaConf.load();
  private string qrcode;
  // Java : initialiseur de champ (prop est initialise avant qrcode)
  private string initQrcode() { return this.qrcode = this.prop.getProperty("cdnQrCode"); }
  public virtual string getQrcode() {
    return this.qrcode;
  }
  public virtual void setQrcode(string qrcode) {
    this.qrcode = qrcode;
  }
  public GeneratorQrCode() { initQrcode();}
  public GeneratorQrCode(string text) {
    initQrcode();
    this.text = Cryptee(text);
    setSize(300, 300);
    try {
      this.image = ImageIO.read(new JFile(this.qrcode + "logo.jpg"));
    } catch (Exception ex) {
      ex.printStackTrace();
      throw new Exception(ex.getMessage());
    }
  }
  public virtual BitMatrix generationQR(string data, int size) {
    BitMatrix b = (new QRCodeWriter()).encode(data, BarcodeFormat.QR_CODE, size, size);
    return b;
  }
  public virtual string Cryptee(string txtClair) {
    string textCrypte = "";
    for (int i = 0; i < txtClair.length(); i++) {
      if (i == txtClair.length() - 1) {
        Cryptage s = new Cryptage(txtClair.charAt(i) - 65, 13, 899);
        textCrypte = textCrypte + "" + s.calculate();
      } else {
        Cryptage s = new Cryptage(txtClair.charAt(i) - 65, 13, 899);
        textCrypte = textCrypte + "" + s.calculate() + ",";
      }
    }
    return textCrypte;
  }
  public override void paint(Graphics g) {
    base.paint(g);
    BitMatrix bM = null;
    try {
      bM = generationQR(this.text, 300);
    } catch (WriterException e) {
      e.printStackTrace();
    }
    setBackground(Color.WHITE);
    g.setColor(Color.BLACK);
    for (int i = 0; i < bM.getWidth(); i++) {
      for (int j = 0; j < bM.getHeight(); j++) {
        if (bM.get(i, j)) {
          g.fillRect(j, i, 1, 1);
        }
      }
    }
  }
  public virtual void createImage(string path) {
    BufferedImage bi = new BufferedImage(getWidth(), getHeight(), 1);
    Graphics2D g = bi.createGraphics();
    paint(g);
    JFile outputfile = new JFile(path);
    try {
      ImageIO.write(bi, "png", outputfile);
    } catch (Exception e) {
      e.printStackTrace();
    }
  }
  public virtual BufferedImage createImages() {
    BufferedImage bi = new BufferedImage(getWidth(), getHeight(), 1);
    Graphics2D g = bi.createGraphics();
    paint(g);
    return bi;
  }
    }
}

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
    public class Graphe
    {
  ClassMAPTable[] donnees;
  string colAbs;
  string[] colsOrd;
  string typeGraphe = "bar"; string[] colsOrdLib; string idGraphe; Dictionary<string, double?>[] valeurs;
  string[] bgCouleurs;
  string nomColTri;
  string[] couleurs = new string[] { "#FFB3BA", "#FFDFBA", "#FFFFBA", "#BAFFC9", "#BAE1FF", "#E2C6FF", "#F8C8DC", "#F3E5AB", "#CCE2CB", "#D4F1F4", "#F7D1CD", "#E8E8A6", "#C6E2E9", "#D5CFE1", "#EAD5E6", "#FAE3D9", "#D6E2E9", "#E2F0CB", "#FDE2FF", "#D7E3FC", "#F6F0C4", "#C9E4DE", "#ECCBD9", "#D4BBDD", "#E3DFFD", "#F7F7F7", "#FFE5E5", "#FFF1E6", "#E8F6EF", "#E0F7FA" };
  public Graphe() {}
  public Graphe(ClassMAPTable[] donnees, string colAbs, string[] colsOrd, string[] colsOrdLib, string idGraphe, string nomColTri) {
    setColAbs(colAbs);
    setNomColTri(nomColTri);
    setDonnees(donnees);
    setColsOrd(colsOrd);
    setColsOrdLib(colsOrdLib);
    setIdGraphe(idGraphe);
    genererValeurs();
    genererCouleursRandom();
  }
  public Graphe(Dictionary<string, double?>[] donnees, string colAbs, string[] colsOrd, string[] colsOrdLib, string idGraphe, string nomColTri) {
    setColAbs(colAbs);
    setNomColTri(nomColTri);
    setValeurs(donnees);
    setColsOrd(colsOrd);
    setColsOrdLib(colsOrdLib);
    setIdGraphe(idGraphe);
  }
  public virtual string getHtml() {
    return "<script>\n  (function() {\n    const ctx = document.getElementById('" +
      getIdGraphe() + "');\n    new Chart(ctx, {\n      type: '" +
      getTypeGraphe() + "',\n      data: {\n        labels: " +
      getColsOrdJson() + ",\n        datasets: " +
      getGrapheDataJson() + "\n      },\n      options: {\n        responsive: true,\n        maintainAspectRatio: false\n      }\n    });\n  })();\n</script>\n";
  }
  public virtual string getHtml(string var) {
    string script = "<script>const " + var + " = document.getElementById('" + getIdGraphe() + "');\nnew Chart(" + var + ", {\n type: '" + getTypeGraphe() + "',\n  data: {\n  labels: " + getColsOrdJson() + ",\n  datasets: " + getGrapheDataJson() + "\n},\n";
    if (getTypeGraphe().equalsIgnoreCase("pie"))
    {
      script = script + "plugins: [{\n  afterDatasetsDraw: function(chart) {\n    if (chart.config.type === 'pie') {\n      const ctx = chart.ctx;\n      const data = chart.data.datasets[0].data;\n      const total = data.reduce((a, b) => a + b, 0);\n      chart.data.datasets.forEach((dataset, i) => {\n        const meta = chart.getDatasetMeta(i);\n        meta.data.forEach((element, index) => {\n          const value = dataset.data[index];\n          const percentage = ((value / total) * 100).toFixed(1);\n          const position = element.tooltipPosition();\n          ctx.save();\n          ctx.font = 'bold 14px Arial';\n          ctx.textAlign = 'center';\n          ctx.textBaseline = 'middle';\n          const text = percentage + '%';\n          ctx.strokeStyle = '#fff';\n          ctx.lineWidth = 3;\n          ctx.strokeText(text, position.x, position.y);\n          ctx.fillStyle = '#000';\n          ctx.fillText(text, position.x, position.y);\n          ctx.restore();\n        });\n      });\n    }\n  }\n}],\n";
    }
    script = script + "options: {\n responsive : true";
    if (getTypeGraphe().equalsIgnoreCase("pie")) {
      script = script + ",plugins: {\n  legend: { display: true }\n}";
    }
    else {
      script = script + ",plugins: {legend: { display: true }}";
    }
    script = script + "}\n});</script>\n";
    return script;
  }
  public virtual string getHtml(string var, bool estHorizontal) {
    bool cacherLegende = ((getColsOrd()).Length == 1 && getColsOrd()[0].isEmpty());
    string script = "<script>const " + var + " = document.getElementById('" + getIdGraphe() + "');\nnew Chart(" + var + ", {\n  type: '" + getTypeGraphe() + "',\n  data: {\n    labels: " + getColsOrdJson() + ",\n    datasets: " + getGrapheDataJson() + "\n  },\n  options: {\n    responsive: true" + (estHorizontal ? ",\n    indexAxis: 'y'" : "") + (cacherLegende ? ",\n    plugins: { legend: { display: false } }" : "") + "\n  }\n});</script>\n";
    return script;
  }
  public virtual string getGrapheDataJson() {
    Gson gson = new Gson();
    List<Dictionary<string, object>> datasets = new List<Dictionary<string, object>>();
    for (int i = 0; i < (getValeurs()).Length; i++) {
      Dictionary<string, object> dataset = new Dictionary<string, object>();
      dataset.put("label", getColOrdAff(i));
      Dictionary<string, double?> val = getValeurs()[i];
      dataset.put("data", val.values());
      if (getTypeGraphe().equalsIgnoreCase("line")) {
        string color = getCouleurs()[i % (getCouleurs()).Length];
        dataset.put("borderColor", color);
        dataset.put("backgroundColor", color);
        dataset.put("tension", JDouble.valueOf(0.1D));
        dataset.put("fill", JBoolean.valueOf(false));
      }
      else if (getTypeGraphe().equalsIgnoreCase("doughnut") || getTypeGraphe().equalsIgnoreCase("pie")) {
        List<string> colorList = new List<string>();
        int colorIndex = 0;
        for (int j = 0; j < val.size(); j++) {
          colorList.add(getCouleurs()[colorIndex % (getCouleurs()).Length]);
          colorIndex++;
        }
        dataset.put("backgroundColor", colorList);
      }
      else {
        dataset.put("backgroundColor", getCouleurs()[i % (getCouleurs()).Length]);
      }
      datasets.add(dataset);
    }
    return gson.toJson(datasets);
  }
  public virtual string getColOrdAff(int i) {
    if (getColsOrdLib() != null && (getColsOrdLib()).Length > 0) {
      return getColsOrdLib()[i];
    }
    return getColsOrd()[i];
  }
  public virtual string getColsOrdJson() {
    Gson gson = new Gson();
    HashSet<string> keys = new HashSet<string>(getValeurs()[0].keySet());
    return gson.toJson(keys);
  }
  public virtual void genererValeurs() {
    Dictionary<string, double?>[] arrayOfHashMap = new Dictionary<string, double?>[(getColsOrd()).Length];
    AdminGen gen = new AdminGen();
    for (int i = 0; i < (getColsOrd()).Length; i++) {
      string col = getColsOrd()[i];
      arrayOfHashMap[i] = gen.getValeurParColonne(getDonnees(), getColAbs(), col);
    }
    setValeurs(arrayOfHashMap);
  }
  public virtual void ajoutClicDroite(string texte, string page, bool estModal) {}
  public virtual void setClicGauche(string page, string id, bool estModal, HttpServletResponse res) {
    if (!estModal)
    {
      res.sendRedirect(page + "?id=" + id); }
  }
  public static string[] genererCouleur() {
    string[] couleurs = new string[2];
    int r = (int)(JMath.random() * 256.0D);
    int g = (int)(JMath.random() * 256.0D);
    int b = (int)(JMath.random() * 256.0D);
    couleurs[0] = JString.format(Locale.US, "rgba(%d,%d,%d,%.1f)", new object[] {
          Integer.valueOf(r), Integer.valueOf(g), Integer.valueOf(b), JDouble.valueOf(0.2D)
        });
    couleurs[1] = JString.format(Locale.US, "rgba(%d,%d,%d,%.1f)", new object[] {
          Integer.valueOf(r), Integer.valueOf(g), Integer.valueOf(b), JDouble.valueOf(1.0D)
        });
    return couleurs;
  }
  public virtual void genererCouleursRandom() {
    string[] couleurs = new string[this.colsOrd.Length];
    string[] bgCouleurs = new string[this.colsOrd.Length];
    for (int i = 0; i < couleurs.Length; i++) {
      string[] coul = genererCouleur();
      couleurs[i] = coul[0];
      bgCouleurs[i] = coul[1];
    }
    setCouleurs(couleurs);
    setBgCouleurs(bgCouleurs);
  }
  public virtual void genererCouleurs() {
    string[] couleurs = new string[this.colsOrd.Length];
    string[] bgCouleurs = new string[this.colsOrd.Length];
    string bg = "RGB(109, 70, 207,0.7)";
    string br = "RGB(109, 70, 207,1)";
    couleurs[0] = bg;
    bgCouleurs[0] = br;
    string bg2 = "RGBA(232, 151, 51,0.7)";
    string br2 = "RGBA(232, 151, 51,1)";
    couleurs[1] = bg2;
    bgCouleurs[1] = br2;
    string bg3 = "RGBA(0, 153, 106,0.7)";
    string br3 = "RGBA(0, 153, 106,1)";
    couleurs[2] = bg3;
    bgCouleurs[2] = br3;
    for (int i = 3; i < couleurs.Length; i++) {
      string[] coul = genererCouleur();
      couleurs[i] = coul[0];
      bgCouleurs[i] = coul[1];
    }
    setCouleurs(couleurs);
    setBgCouleurs(bgCouleurs);
  }
  public virtual ClassMAPTable[] getDonnees() {
    return this.donnees;
  }
  public virtual void setDonnees(ClassMAPTable[] donnees) {
    this.donnees = AdminGen.trier(donnees, new string[] { getNomColTri() }, new string[] { "asc" });
  }
  public virtual string getColAbs() {
    return this.colAbs;
  }
  public virtual void setColAbs(string colAbs) {
    this.colAbs = colAbs;
  }
  public virtual string[] getColsOrd() {
    return this.colsOrd;
  }
  public virtual void setColsOrd(string[] colsOrd) {
    this.colsOrd = colsOrd;
  }
  public virtual string[] getColsOrdLib() {
    return this.colsOrdLib;
  }
  public virtual void setColsOrdLib(string[] colsOrdLib) {
    this.colsOrdLib = colsOrdLib;
  }
  public virtual string getIdGraphe() {
    return this.idGraphe;
  }
  public virtual void setIdGraphe(string idGraphe) {
    this.idGraphe = idGraphe;
  }
  public virtual Dictionary<string, double?>[] getValeurs() {
    return this.valeurs;
  }
  public virtual void setValeurs(Dictionary<string, double?>[] valeurs) {
    this.valeurs = valeurs;
  }
  public virtual string getTypeGraphe() {
    return this.typeGraphe;
  }
  public virtual void setTypeGraphe(string typeGraphe) {
    this.typeGraphe = typeGraphe;
  }
  public virtual string[] getCouleurs() {
    return this.couleurs;
  }
  public virtual void setCouleurs(string[] couleurs) {
    this.couleurs = couleurs;
  }
  public virtual string[] getBgCouleurs() {
    return this.bgCouleurs;
  }
  public virtual void setBgCouleurs(string[] bgCouleurs) {
    this.bgCouleurs = bgCouleurs;
  }
  public virtual string getNomColTri() {
    return this.nomColTri;
  }
  public virtual void setNomColTri(string nomColTri) {
    this.nomColTri = nomColTri;
  }
    }
}

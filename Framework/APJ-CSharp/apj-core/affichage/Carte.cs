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
using service;

namespace affichage
{
    public class Carte
    {
  private ClassMAPTable[] data;
  private string libelleMarker = "id";
  private bool isCreate = false;
  private string legende;
  private string[] libelleMarkerlist;
  private string lien;
  public virtual bool isIsCreate() {
    return this.isCreate;
  }
  public virtual void setIsCreate(bool isCreate) {
    this.isCreate = isCreate;
  }
  public virtual string[] getLibelleMarkerlist() {
    return this.libelleMarkerlist;
  }
  public virtual void setLibelleMarkerlist(string[] libelleMarkerlist) {
    this.libelleMarkerlist = libelleMarkerlist;
  }
  public Carte() {}
  public Carte(ClassMAPTable[] data) {
    setData(data);
  }
  public Carte(ClassMAPTable[] data, string libelleMarker) {
    this.data = data;
    this.libelleMarker = libelleMarker;
  }
  public Carte(ClassMAPTable[] data, string libelleMarker, string[] libelleMarkerlist) {
    this.data = data;
    this.libelleMarker = libelleMarker;
    this.libelleMarkerlist = libelleMarkerlist;
  }
  public static Carte newInstance(ClassMAPTable[] data, string libelleMarker, string[] libelleMarkerlist) {
    try {
      string impl = JSystem.getProperty("carte.impl");
      if (impl != null && !impl.isEmpty()) {
        Type clazz = JClass.forName(impl);
        return (Carte)clazz
          .getConstructor(new Type[] { typeof(ClassMAPTable[]), typeof(string), typeof(string[])
            }).newInstance(new object[] { data, libelleMarker, libelleMarkerlist });
      }
    } catch (Exception e) {
      e.printStackTrace();
    }
    return new Carte(data, libelleMarker, libelleMarkerlist);
  }
  public virtual ClassMAPTable[] getData() {
    return this.data;
  }
  public virtual void setData(ClassMAPTable[] data) {
    this.data = data;
  }
  public virtual void addData(ClassMAPTable[] data2) {
    List<ClassMAPTable> taloha = new List<ClassMAPTable>();
    foreach (ClassMAPTable avant in this.data) {
      taloha.add(avant);
    }
    foreach (ClassMAPTable nouveau in data2) {
      taloha.add(nouveau);
    }
    this.data = (ClassMAPTable[])new ClassGeom[taloha.size()];
    for (int i = 0; i < taloha.size(); i++) {
      this.data[i] = taloha.get(i);
    }
  }
  public virtual string getLIbelleMarker() {
    return this.libelleMarker;
  }
  public virtual void setLibelleMarker(string libelle) {
    this.libelleMarker = libelle;
  }
  public virtual string getMarkers() {
    string retour = "";
    ClassMAPTable[] liste = this.data;
    try {
      if (liste != null && liste.Length > 0) {
        retour = retour + "<script>";
        for (int i = 0; i < liste.Length; i++)
        {
          retour = retour + "var marker=L.marker([" + CGenUtil.getValeurFieldByMethod(liste[i], "lattitude") + ", " + CGenUtil.getValeurFieldByMethod(liste[i], "longitude") + "]).addTo(map);\n        marker.bindPopup(\"<b>" + CGenUtil.getValeurFieldByMethod(liste[i], this.libelleMarker) + "</b>\");";
        }
        retour = retour + "</script>";
      }
    } catch (Exception e) {
      throw;
    }
    return retour;
  }
  public virtual string getMarkers2() {
    string retour = "";
    ClassMAPTable[] liste = this.data;
    try {
      if (liste != null && liste.Length > 0) {
        retour = retour + "<script>";
        Point p = null;
        for (int i = 0; i < liste.Length; i++) {
          p = new Point(CGenUtil.getValeurFieldByMethod(liste[i], "geom").toString());
          retour = retour + "var marker=L.marker([" + p.getX() + ", " + p.getY() + "]).addTo(map);\n        marker.bindPopup(\"<b>" + CGenUtil.getValeurFieldByMethod(liste[i], this.libelleMarker) + "</b>\");";
        }
        retour = retour + "</script>";
      }
    } catch (Exception e) {
      throw;
    }
    return retour;
  }
  public virtual string getCircles2() {
    string retour = "";
    ClassMAPTable[] liste = this.data;
    try {
      if (liste != null && liste.Length > 0) {
        retour = retour + "<script>";
        Point p = null;
        for (int i = 0; i < liste.Length; i++) {
          p = new Point(CGenUtil.getValeurFieldByMethod(liste[i], "geom").toString());
          retour = retour + "var circle = L.circle([" + p.getX() + ", " + p.getY() + "], {\n                color: 'red',\n                fillColor: '#f03',\n                fillOpacity: 1,\n                radius: 5\n        }).addTo(map);\n        circle.bindPopup(\"<b>" + CGenUtil.getValeurFieldByMethod(liste[i], this.libelleMarker) + "</b>\");";
        }
        retour = retour + "</script>";
      }
    } catch (Exception e) {
      throw;
    }
    return retour;
  }
  public virtual string getCircles() {
    string retour = "";
    ClassMAPTable[] liste = this.data;
    try {
      if (liste != null && liste.Length > 0) {
        retour = retour + "<script>";
        for (int i = 0; i < liste.Length; i++) {
          retour = retour + "var circle = L.circle([" + CGenUtil.getValeurFieldByMethod(liste[i], "lattitude") + ", " + CGenUtil.getValeurFieldByMethod(liste[i], "longitude") + "], {\n                color: 'red',\n                fillColor: '#f03',\n                fillOpacity: 1,\n                radius: 5\n        }).addTo(map);\n        circle.bindPopup(\" " + CGenUtil.getValeurFieldByMethod(liste[i], this.libelleMarker) + " \").openPopup();";
          if (this.libelleMarker != null) {
            retour = retour + "circle.bindPopup(\" " + CGenUtil.getValeurFieldByMethod(liste[i], this.libelleMarker) + " \").openPopup();";
          }
        }
        retour = retour + "</script>";
      }
    } catch (Exception e) {
      throw;
    }
    return retour;
  }
  public virtual string drawPolygon(Point[] liste, string legende) {
    string retour = "<script>";
    if (liste != null && liste.Length > 0) {
      retour = retour + "var polygon = L.polygon([";
      for (int i = 0; i < liste.Length; i++) {
        retour = retour + "[" + liste[i].getX() + "," + liste[i].getY() + "]";
        if (i != liste.Length - 1) {
          retour = retour + ",";
        }
      }
      retour = retour + "]).addTo(map);";
      retour = retour + "polygon.bindPopup(\" " + legende + " \").openPopup();";
    }
    retour = retour + "</script>";
    return retour;
  }
  public virtual string drawCircleMarker(Point[] liste, string legende, string couleur) {
    string retour = "";
    if (liste != null && liste.Length > 0) {
      retour = retour + "<script> var alavany=circle.length;";
      if (couleur == null || couleur.compareTo("") == 0) couleur = "red";
      for (int i = 0; i < liste.Length; i++) {
        retour = retour + "circle[alavany] = L.circle([" + liste[i].getX() + ", " + liste[i].getY() + "], {\n                color: '" + couleur + "',\n                fillColor: '" + couleur + "',\n                fillOpacity: 1,\n                radius: 5\n        }).addTo(map);\n        circle[alavany].bindPopup(\" " + legende + " \").openPopup();";
      }
      retour = retour + "</script>";
    }
    return retour;
  }
  public virtual string drawMarker(Point[] liste, string legende) {
    string retour = "";
    if (liste != null && liste.Length > 0) {
      retour = retour + "<script>var longueur=marker.length;";
      for (int i = 0; i < liste.Length; i++) {
        retour = retour + "var greenIcon = L.icon({\n    iconUrl: 'https://img.icons8.com/plasticine/344/bridge.png',\n    iconSize:     [20, 20] \n});";
        retour = retour + "marker[longueur]=L.marker([" + liste[i].getX() + ", " + liste[i].getY() + "], {icon: greenIcon}).addTo(map);";
        retour = retour + "marker[longueur].bindPopup(\" " + legende + " \").openPopup();";
      }
      retour = retour + "</script>";
    }
    return retour;
  }
  public virtual string drawImage(Point[] liste, string legende, string image) {
    string retour = "";
    if (liste != null && liste.Length > 0) {
      retour = retour + "<script>";
      for (int i = 0; i < liste.Length; i++) {
        retour = retour + "var greenIcon = L.icon({\n    iconUrl: '" + image + "',\n    iconSize:     [20, 20] \n});";
        retour = retour + "var marker=L.marker([" + liste[i].getX() + ", " + liste[i].getY() + "], {icon: greenIcon}).addTo(map);";
        retour = retour + "marker.bindPopup(\" " + legende + " \").openPopup();";
      }
      retour = retour + "</script>";
    }
    return retour;
  }
  public virtual string drawStyledPolyline(Point[] liste, string color) {
    string retour = "";
    if (liste != null && liste.Length > 0) {
      retour = "<script>var longueur1=polyline.length;polyline[longueur1] = L.polyline([";
      for (int i = 0; i < liste.Length; i++) {
        retour = retour + "[" + liste[i].getX() + "," + liste[i].getY() + "]";
        if (i != liste.Length - 1) {
          retour = retour + ",";
        }
      }
      retour = retour + "]).addTo(map);";
      if (color != null && color.compareTo("") != 0) {
        retour = retour + "polyline[longueur1].setStyle({\n    color: '" + color + "'\n});";
      }
      retour = retour + "</script>";
    }
    return retour;
  }
  public virtual string getCouleur(ClassGeom geom) {
    string color = "red";
    return color;
  }
  public virtual string showGeometry(bool circles, string color) {
    string retour = "";
    SigService sig = new SigService();
    ClassGeom[] liste = (ClassGeom[])this.data;
    string sousCat = null;
    string lienImage = null, coul = null;
    try {
      if (liste != null && liste.Length > 0) {
        Point[] p = null;
        int test = 0;
        for (int i = 0; i < liste.Length; i++) {
          p = sig.getAllPoints(liste[i]);
          if (p != null && p.Length > 0) {
            test = sig.getTypeGeom(liste[i]);
            string after = "";
            if (getLien() != null && !getLien().isEmpty())
              after = "<br/><center><a href='" + getLien() + "&" + liste[i].getAttributIDName() + "=" + liste[i].getTuppleID() + "'><i class='glyphicon glyphicon-info-sign'></i> Voir Fiche</a></center>";
            string markernom = "";
            if (this.libelleMarkerlist != null && this.libelleMarkerlist.Length != 0) {
              for (int j = 0; j < this.libelleMarkerlist.Length; j++) {
                string valeur = "" + CGenUtil.getValeurFieldByMethod((ClassMAPTable)liste[i], this.libelleMarkerlist[j]);
                if (valeur != null && valeur.compareToIgnoreCase("null") != 0) {
                  markernom = markernom + "" + valeur + "<br/>";
                }
              }
            } else {
              markernom = this.libelleMarker;
            }
            switch (test) {
              case 1:
                color = getCouleur(liste[i]);
                retour = retour + drawCircleMarker(p, markernom + after, color);
                break;
              case 2:
                retour = retour + drawPolygon(p, (string)CGenUtil.getValeurFieldByMethod((ClassMAPTable)liste[i], this.libelleMarker) + after);
                break;
              case 3:
                retour = retour + drawStyledPolyline(p, null);
                break;
            }
          }
        }
      }
    } catch (Exception e) {
      e.printStackTrace();
      throw;
    }
    return retour;
  }
  public virtual string showGeometry(bool circles, string color, string champ) {
    return "";
  }
  public virtual void createLegend(string legendeMarker, Dictionary<string, string> couleurNom) {
    this.legende = "<script>var legend = L.control({ position: \"bottomright\" });\n\t\t\tlegend.onAdd = function(mymap) {\n                       var div = L.DomUtil.create(\"div\", \"legend\");\n                       div.innerHTML += \"<h4>L&eacute;gendes</h4>\";\n";
    if (legendeMarker != null && legendeMarker.compareTo("") != 0)
      this.legende += "div.innerHTML += '<i class=\"icon\" style=\"background-image: url(https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.5.1/images/marker-icon.png);background-repeat: no-repeat;\"></i><span>" + legendeMarker + "</span><br>';\n";
    if (couleurNom != null && !couleurNom.isEmpty()) {
      foreach (KeyValuePair<string, string> mapentry in couleurNom.entrySet()) {
        if (mapentry.getKey().toString().startsWith("https") && !mapentry.getKey().toString().endsWith(" "))
          this.legende += "div.innerHTML += '<img src=" + mapentry.getKey() + "><span>" + mapentry.getValue() + "</span><br>';\n";
        if (mapentry.getKey().toString().startsWith("https") && mapentry.getKey().toString().endsWith(" ")) {
          string[] liste = mapentry.getKey().toString().split("!");
          this.legende += "div.innerHTML += '<img src=" + liste[0] + "><i style=\"background: " + liste[1] + ";\"></i><span>" + mapentry.getValue() + "</span><br>';\n";
        }  if (!mapentry.getKey().toString().startsWith("https") && !mapentry.getKey().toString().endsWith(" ")) {
          this.legende += "div.innerHTML += '<i style=\"background: " + mapentry.getKey() + ";\"></i><span>" + mapentry.getValue() + "</span><br>';\n";
        }
      }
    }
    this.legende += "return div;\n}\n\nlegend.addTo(map);</script>";
  }
  public virtual string getHtml() {
    string retour = ElementCarte.getElementBase();
    if (isIsCreate()) {
      return retour + ElementCarte.getElementCreate() + ElementCarte.getPosition;
    }
    return retour + this.legende + ElementCarte.printable;
  }
  public virtual string getLien() {
    return this.lien;
  }
  public virtual void setLien(string lien) {
    this.lien = lien;
  }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using utilitaire;
using ChiffreLettre = utilitaire.ChiffreLettre;
using Utilitaire = utilitaire.Utilitaire;
using BeanChamp = bean.Champ;

namespace web.servlet
{
    public class UtilitaireFormat
    {
  public static string generateEntete(string titre, string logo, string width, string height) {
    string htmlStringEntete = "<html><head><title></title></head><body>";
    htmlStringEntete = htmlStringEntete + "<table width='100%' border='0' cellpadding='0' cellspacing='0' style='margin-bottom:15px;'>";
    htmlStringEntete = htmlStringEntete + "<tr>";
    htmlStringEntete = htmlStringEntete + "<td width='25%' align='left' valign='middle'>";
    if (logo != null && !logo.trim().isEmpty() && (new JFile(logo)).exists()) {
      htmlStringEntete = htmlStringEntete + "<img width='" + width + "' height='" + height + "' src='" + logo + "'/>";
    }
    htmlStringEntete = htmlStringEntete + "</td>";
    htmlStringEntete = htmlStringEntete + "<td width='75%' align='center' valign='middle'>";
    if (titre != null && !titre.trim().isEmpty() && !"null".equalsIgnoreCase(titre.trim())) {
      htmlStringEntete = htmlStringEntete + "<h3><b>" + titre.trim() + "</b></h3>";
    }
    htmlStringEntete = htmlStringEntete + "</td>";
    htmlStringEntete = htmlStringEntete + "</tr>";
    htmlStringEntete = htmlStringEntete + "</table>";
    htmlStringEntete = htmlStringEntete + "<br/>";
    return htmlStringEntete;
  }
  public static string generateEntete(string titre, string logo) {
    return generateEntete(titre, logo, "124px", "42px");
  }
  public static string generateBasPage(int nombre, double montant) {
    string htmlStringBasPage = "<div align='left'><h5>Arr&ecirc;t&eacute; le nombre &agrave; " + Utilitaire.formaterSansVirgule(nombre) + "</h5>";
    if (montant > 0.0D) {
      htmlStringBasPage = htmlStringBasPage + "<h5>Arr&ecirc;t&eacute; le pr&eacute;sent &eacute;tat &agrave; la somme de " + ChiffreLettre.convertRealToString(montant) + " Ariary</h5>";
    }
    htmlStringBasPage = htmlStringBasPage + "</div>";
    return htmlStringBasPage;
  }
    }
}

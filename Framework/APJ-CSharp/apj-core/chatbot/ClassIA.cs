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
    public interface ClassIA
    {
  public string getNomTableIA() {
    return "";
  }
  public string getUrlSaisie() {
    return "";
  }
  public string getUrlListe() {
    return "";
  }
  public string getUrlAnalyse() {
    return "";
  }
  public ClassIA getClassSaisie() {
    return null;
  }
  public ClassIA getClassListe() {
    return null;
  }
  public ClassIA getClassAnalyse() {
    return null;
  }
  public string getSaisiePromptCompletion(Connection c) {
    return "";
  }
  static Type getCorrespondingClass(Type[] classes, string nomTable) {
    foreach (Type classIA in classes) {
      ClassIA instance = (ClassIA)classIA.newInstance();
      if (instance.getNomTableIA().Equals(nomTable)) {
        return (Type)instance.GetType();
      }
    }
    throw new Exception("Class linked to table " + nomTable + " not found");
  }
  static ClassIA getCorrespondingClass(Type[] classes, string nomTable, string type) {
    foreach (Type classIA in classes) {
      ClassIA instance = (ClassIA)classIA.newInstance();
      if (instance.getNomTableIA().Equals(nomTable)) {
        switch (type) {
          case "saisie":
            return instance.getClassSaisie();
          case "liste":
          case "lister":
            return instance.getClassListe();
          case "analyse":
            return instance.getClassAnalyse();
        }
      }
    }
    throw new Exception("Class linked to table " + nomTable + " not found");
  }
    }
}

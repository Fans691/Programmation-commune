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
    public class MereOcr
    {
  string daty;
  string idOrigine;
  string idMagasin;
  string designation;
  public static MereOcr extractOcr(string jsonResponse) {
    Gson gson = new Gson();
    JsonParser parser = new JsonParser();
    JsonArray array = parser.parse(jsonResponse).getAsJsonArray();
    foreach (JsonElement element in array) {
      JsonObject obj = element.getAsJsonObject();
      JsonObject content = obj.getAsJsonObject("content");
      JsonArray parts = content.getAsJsonArray("parts");
      foreach (JsonElement part in parts) {
        JsonObject partObj = part.getAsJsonObject();
        if (partObj.has("text")) {
          string text = partObj.get("text").getAsString();
          string json = extractJsonFromMarkdown(text);
          if (json == null) json = text;
          try {
            return (MereOcr)gson.fromJson(json, typeof(MereOcr));
          } catch (JsonSyntaxException e) {
            Console.Error.WriteLine("Invalid JSON: " + json);
            e.printStackTrace();
          }
        }
      }
    }
    throw new IllegalArgumentException("No valid JSON found in response.");
  }
  List<FilleOcr> details; string type; double montant; string beneficiaire; string typeDepense;
  private static string extractJsonFromMarkdown(string markdownText) {
    Pattern pattern = Pattern.compile("```json\\s*(\\{.*?})\\s*```", 32);
    Matcher matcher = pattern.matcher(markdownText);
    if (matcher.find()) {
      return matcher.group(1);
    }
    return null;
  }
  public virtual string getDaty() {
    return this.daty;
  }
  public virtual void setDaty(string daty) {
    this.daty = daty;
  }
  public virtual string getIdOrigine() {
    return this.idOrigine;
  }
  public virtual void setIdOrigine(string idOrigine) {
    this.idOrigine = idOrigine;
  }
  public virtual string getIdMagasin() {
    return this.idMagasin;
  }
  public virtual void setIdMagasin(string idMagasin) {
    this.idMagasin = idMagasin;
  }
  public virtual string getDesignation() {
    return this.designation;
  }
  public virtual void setDesignation(string designation) {
    this.designation = designation;
  }
  public virtual List<FilleOcr> getDetails() {
    return this.details;
  }
  public virtual void setDetails(List<FilleOcr> details) {
    this.details = details;
  }
  public virtual string getType() {
    return this.type;
  }
  public virtual void setType(string type) {
    this.type = type;
  }
  public virtual double getMontant() {
    return this.montant;
  }
  public virtual void setMontant(double montant) {
    this.montant = montant;
  }
  public virtual string getBeneficiaire() {
    return this.beneficiaire;
  }
  public virtual void setBeneficiaire(string beneficiaire) {
    this.beneficiaire = beneficiaire;
  }
  public virtual string getTypeDepense() {
    return this.typeDepense;
  }
  public virtual void setTypeDepense(string typeDepense) {
    this.typeDepense = typeDepense;
  }
    }
}

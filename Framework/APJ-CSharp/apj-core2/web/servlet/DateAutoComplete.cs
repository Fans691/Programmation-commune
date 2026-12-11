using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace web.servlet
{
    public class DateAutoComplete
    {
  private bool _isDate = false;
  private bool _isRange = false;
  private string startDate = null;
  private string endDate = null;
  private string keywords = " and ";
  public virtual DateAutoComplete parse(string valeurFiltre) {
    DateAutoComplete result = new DateAutoComplete();
    if (valeurFiltre == null || valeurFiltre.trim().isEmpty()) {
      return result;
    }
    string trimValeurFiltre = valeurFiltre.trim();
    if (trimValeurFiltre.toLowerCase().contains(this.keywords)) {
      string[] dateSplit = trimValeurFiltre.split("(?i)\\s+and\\s+");
      if (dateSplit.Length == 2) {
        string date1 = parseSingleDate(dateSplit[0].trim());
        string date2 = parseSingleDate(dateSplit[1].trim());
        if (date1 != null && date2 != null) {
          result.setDate(true);
          result.setRange(true);
          result.setStartDate(date1);
          result.setEndDate(date2);
        }
      }
    } else {
      string singleDate = parseSingleDate(trimValeurFiltre);
      if (singleDate != null) {
        result.setDate(true);
        result.setRange(false);
        result.setStartDate(singleDate);
      }
    }
    return result;
  }
  private string parseSingleDate(string dateStr) {
    if (dateStr == null || dateStr.trim().isEmpty()) {
      return null;
    }
    string trimmed = dateStr.trim();
    SimpleDateFormat inputFormat = null;
    SimpleDateFormat outputFormat = new SimpleDateFormat("yyyy-MM-dd");
    try {
      if (trimmed.matches("\\d{2}/\\d{2}/\\d{4}")) {
        inputFormat = new SimpleDateFormat("dd/MM/yyyy");
      }
      else if (trimmed.matches("\\d{4}-\\d{2}-\\d{2}")) {
        inputFormat = new SimpleDateFormat("yyyy-MM-dd");
      }
      if (inputFormat != null) {
        inputFormat.setLenient(false);
        JDate date = inputFormat.parse(trimmed);
        return outputFormat.format(date);
      }
    } catch (Exception e) {
      throw new Exception("Erreur de parse pour valeur de filtre inserer: " + trimmed);
    }
    return null;
  }
  public static bool isDateColumn(string columnName) {
    if (columnName == null) return false;
    string colName = columnName.toLowerCase();
    return (colName.contains("date") || colName
      .contains("daty") || colName
      .Equals("dt") || colName
      .endsWith("_dt") || colName
      .endsWith("_date") || colName
      .startsWith("date_"));
  }
  public virtual bool isDate() {
    return this._isDate;
  }
  public virtual void setDate(bool date) {
    this._isDate = date;
  }
  public virtual bool isRange() {
    return this._isRange;
  }
  public virtual void setRange(bool range) {
    this._isRange = range;
  }
  public virtual string getStartDate() {
    return this.startDate;
  }
  public virtual void setStartDate(string startDate) {
    this.startDate = startDate;
  }
  public virtual string getEndDate() {
    return this.endDate;
  }
  public virtual void setEndDate(string endDate) {
    this.endDate = endDate;
  }
  public virtual string getKeywords() {
    return this.keywords;
  }
  public virtual void setKeywords(string keywords) {
    this.keywords = keywords;
  }
    }
}

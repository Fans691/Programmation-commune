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
    public class Charts
    {
  private bool scaleShowGridLines = false;
  private int scaleGridLineWidth = 1;
  private string scaleGridLineColor = "rgba(0,0,0,.05)";
  private bool scaleShowHorizontalLines = true;
  private bool scaleShowVerticalLines = true;
  private int barValueSpacing = 5;
  private int barDatasetSpacing = 1;
  private bool responsive = true;
  private bool pointDot = false;
  private int pointDotRadius = 4;
  private string type = "barchart";
  private string lienOnClick;
  private string nomVariable;
  private string libelleOnClick;
  public virtual string getChartOption() {
    string option = null;
    if (this.type.equalsIgnoreCase("barchart")) {
      option = "var barChartOptions                  = {\n      //Boolean - Whether the scale should start at zero, or an order of magnitude down from the lowest value\n      scaleBeginAtZero        : true,\n      //Boolean - Whether grid lines are shown across the chart\n      scaleShowGridLines      : " + this.scaleShowGridLines + ",\n      //String - Colour of the grid lines\n      scaleGridLineColor      : '" + this.scaleGridLineColor + "',\n      //Number - Width of the grid lines\n      scaleGridLineWidth      : " + this.scaleGridLineWidth + ",\n      //Boolean - Whether to show horizontal lines (except X axis)\n      scaleShowHorizontalLines: " + this.scaleShowHorizontalLines + ",\n      //Boolean - Whether to show vertical lines (except Y axis)\n      scaleShowVerticalLines  : " + this.scaleGridLineWidth + ",\n      //Boolean - If there is a stroke on each bar\n      barShowStroke           : true,\n      //Number - Pixel width of the bar stroke\n      barStrokeWidth          : 2,\n      //Number - Spacing between each of the X value sets\n      barValueSpacing         : " + this.barValueSpacing + ",\n      //Number - Spacing between data sets within X values\n      barDatasetSpacing       : " + this.barDatasetSpacing + ",\n      //String - A legend template\n      //Boolean - whether to make the chart responsive\n      responsive              : " + this.responsive + ",\n" + onClickOptions() + "      maintainAspectRatio     : true\n    }\n\n    barChartOptions.datasetFill = false;\nlet chart = new Chart(chartCanvas,{type:'bar',\ndata:data,options:barChartOptions})";
    }
    else if (this.type.equalsIgnoreCase("areachart")) {
      option = "    var areaChartOptions = {\n      //Boolean - If we should show the scale at all\n      showScale               : true,\n      //Boolean - Whether grid lines are shown across the chart\n      scaleShowGridLines      :  " + this.scaleShowGridLines + ",\n      //String - Colour of the grid lines\n      scaleGridLineColor      : ' " + this.scaleGridLineColor + "',\n      //Number - Width of the grid lines\n      scaleGridLineWidth      :  " + this.scaleGridLineWidth + ",\n      //Boolean - Whether to show horizontal lines (except X axis)\n      scaleShowHorizontalLines:  " + this.scaleShowHorizontalLines + ",\n      //Boolean - Whether to show vertical lines (except Y axis)\n      scaleShowVerticalLines  :  " + this.scaleShowVerticalLines + ",\n      //Boolean - Whether the line is curved between points\n      bezierCurve             : true,\n      //Number - Tension of the bezier curve between points\n      bezierCurveTension      : 0.3,\n      //Boolean - Whether to show a dot for each point\n      pointDot                : " + this.pointDot + ",\n      //Number - Radius of each point dot in pixels\n      pointDotRadius          : " + this.pointDotRadius + ",\n      //Number - Pixel width of point dot stroke\n      pointDotStrokeWidth     : 1,\n      //Number - amount extra to add to the radius to cater for hit detection outside the drawn point\n      pointHitDetectionRadius : 20,\n      //Boolean - Whether to show a stroke for datasets\n      datasetStroke           : true,\n      //Number - Pixel width of dataset stroke\n      datasetStrokeWidth      : 2,\n      //Boolean - Whether to fill the dataset with a color\n      datasetFill             : true,\n      //String - A legend template\n      //Boolean - whether to maintain the starting aspect ratio or not when responsive, if set to false, will take up entire container\n      maintainAspectRatio     : true,\n}";
    }
    else if (this.type.equalsIgnoreCase("donutchart")) {
      option = " var pieOptions     = {\n      //Boolean - Whether we should show a stroke on each segment\n      segmentShowStroke    : true,\n      //String - The colour of each segment stroke\n      segmentStrokeColor   : '#fff',\n      //Number - The width of each segment stroke\n      segmentStrokeWidth   : 2,\n      //Number - The percentage of the chart that we cut out of the middle\n      percentageInnerCutout: 50, // This is 0 for Pie charts\n      //Number - Amount of animation steps\n      animationSteps       : 100,\n      //String - Animation easing effect\n      animationEasing      : 'easeOutBounce',\n      //Boolean - Whether we animate the rotation of the Doughnut\n      animateRotate        : true,\n      //Boolean - Whether we animate scaling the Doughnut from the centre\n      animateScale         : false,\n      //Boolean - whether to make the chart responsive to window resizing\n      responsive           : " + this.responsive + ",\n      // Boolean - whether to maintain the starting aspect ratio or not when responsive, if set to false, will take up entire container\n      maintainAspectRatio  : true,\n      //String - A legend template\n    }\n    //Create pie or douhnut chart\n    // You can switch between pie and douhnut using the method below.\n    chart.Doughnut(data, pieOptions)";
    }
    else if (this.type.equalsIgnoreCase("linechart")) {
      option = "    var areaChartOptions = {\n      //Boolean - If we should show the scale at all\n      showScale               : true,\n      //Boolean - Whether grid lines are shown across the chart\n      scaleShowGridLines      : " + this.scaleShowGridLines + ",\n      //String - Colour of the grid lines\n      scaleGridLineColor      : '" + this.scaleGridLineColor + "',\n      //Number - Width of the grid lines\n      scaleGridLineWidth      : " + this.scaleGridLineWidth + ",\n      //Boolean - Whether to show horizontal lines (except X axis)\n      scaleShowHorizontalLines: " + this.scaleShowHorizontalLines + ",\n      //Boolean - Whether to show vertical lines (except Y axis)\n      scaleShowVerticalLines  : " + this.scaleShowVerticalLines + ",\n      //Boolean - Whether the line is curved between points\n      bezierCurve             : true,\n      //Number - Tension of the bezier curve between points\n      bezierCurveTension      : 0.3,\n      //Boolean - Whether to show a dot for each point\n      pointDot                : " + this.pointDot + ",\n      //Number - Radius of each point dot in pixels\n      pointDotRadius          : " + this.pointDotRadius + ",\n      //Number - Pixel width of point dot stroke\n      pointDotStrokeWidth     : 1,\n      //Number - amount extra to add to the radius to cater for hit detection outside the drawn point\n      pointHitDetectionRadius : 20,\n      //Boolean - Whether to show a stroke for datasets\n      datasetStroke           : true,\n      //Number - Pixel width of dataset stroke\n      datasetStrokeWidth      : 2,\n      //Boolean - Whether to fill the dataset with a color\n      datasetFill             : false,\n      //String - A legend template\n      //Boolean - whether to maintain the starting aspect ratio or not when responsive, if set to false, will take up entire container\n      maintainAspectRatio     : true,\n      //Boolean - whether to make the chart responsive to window resizing\n      responsive              : " + this.responsive + "\n    }\n\n    //Create the line chart\n    chart.Line(data, areaChartOptions)";
    }
    else if (this.type.equalsIgnoreCase("piechart")) {
      option = " var pieOptions     = {\n      //Boolean - Whether we should show a stroke on each segment\n      segmentShowStroke    : true,\n      //String - The colour of each segment stroke\n      segmentStrokeColor   : '#fff',\n      //Number - The width of each segment stroke\n      segmentStrokeWidth   : 2,\n      //Number - The percentage of the chart that we cut out of the middle\n      percentageInnerCutout: 0, // This is 0 for Pie charts\n      //Number - Amount of animation steps\n      animationSteps       : 100,\n      //String - Animation easing effect\n      animationEasing      : 'easeOutBounce',\n      //Boolean - Whether we animate the rotation of the Doughnut\n      animateRotate        : true,\n      //Boolean - Whether we animate scaling the Doughnut from the centre\n      animateScale         : false,\n      //Boolean - whether to make the chart responsive to window resizing\n      responsive           : " + this.responsive + ",\n      // Boolean - whether to maintain the starting aspect ratio or not when responsive, if set to false, will take up entire container\n      maintainAspectRatio  : true,\n      //String - A legend template\n    }\n    //Create pie or douhnut chart\n    // You can switch between pie and douhnut using the method below.\n    pieOptions.datasetFill = false;\nlet chart = new Chart(chartCanvas,{type:'pie',\ndata:data,options:pieOptions})";
    }
    return option;
  }
  public static string getChartOption(string chart) {
    Charts charts = new Charts(chart);
    string option = charts.getChartOption();
    return option;
  }
  public static bool isCercle(string chart) {
    bool verifier = false;
    if (chart.equalsIgnoreCase("donutchart") || chart.equalsIgnoreCase("piechart")) {
      verifier = true;
    }
    return verifier;
  }
  public static bool verifierChart(string chart) {
    bool verifier = false;
    if (chart.equalsIgnoreCase("barchart") || chart.equalsIgnoreCase("areachart") || chart.equalsIgnoreCase("donutchart") || chart.equalsIgnoreCase("linechart") || chart.equalsIgnoreCase("piechart")) {
      verifier = true;
    }
    return verifier;
  }
  public Charts(string type) {
    setType(type);
  }
  public Charts() {}
  public virtual bool isScaleShowGridLines() {
    return this.scaleShowGridLines;
  }
  public virtual void setScaleShowGridLines(bool scaleShowGridLines) {
    this.scaleShowGridLines = scaleShowGridLines;
  }
  public virtual int getScaleGridLineWidth() {
    return this.scaleGridLineWidth;
  }
  public virtual void setScaleGridLineWidth(int scaleGridLineWidth) {
    this.scaleGridLineWidth = scaleGridLineWidth;
  }
  public virtual string getScaleGridLineColor() {
    return this.scaleGridLineColor;
  }
  public virtual void setScaleGridLineColor(string scaleGridLineColor) {
    this.scaleGridLineColor = scaleGridLineColor;
  }
  public virtual bool isScaleShowHorizontalLines() {
    return this.scaleShowHorizontalLines;
  }
  public virtual void setScaleShowHorizontalLines(bool scaleShowHorizontalLines) {
    this.scaleShowHorizontalLines = scaleShowHorizontalLines;
  }
  public virtual bool isScaleShowVerticalLines() {
    return this.scaleShowVerticalLines;
  }
  public virtual void setScaleShowVerticalLines(bool scaleShowVerticalLines) {
    this.scaleShowVerticalLines = scaleShowVerticalLines;
  }
  public virtual int getBarValueSpacing() {
    return this.barValueSpacing;
  }
  public virtual void setBarValueSpacing(int barValueSpacing) {
    this.barValueSpacing = barValueSpacing;
  }
  public virtual int getBarDatasetSpacing() {
    return this.barDatasetSpacing;
  }
  public virtual void setBarDatasetSpacing(int barDatasetSpacing) {
    this.barDatasetSpacing = barDatasetSpacing;
  }
  public virtual bool isResponsive() {
    return this.responsive;
  }
  private void setResponsive(bool responsive) {
    this.responsive = responsive;
  }
  public virtual bool isPointDot() {
    return this.pointDot;
  }
  public virtual void setPointDot(bool pointDot) {
    this.pointDot = pointDot;
  }
  public virtual int getPointDotRadius() {
    return this.pointDotRadius;
  }
  public virtual void setPointDotRadius(int pointDotRadius) {
    this.pointDotRadius = pointDotRadius;
  }
  public virtual string getType() {
    return this.type;
  }
  public virtual void setType(string type) {
    if (!verifierChart(type)) {
      throw new Exception("Chart invalide");
    }
    this.type = type;
  }
  public virtual string getLienOnClick() {
    return this.lienOnClick;
  }
  public virtual void setLienOnClick(string lienOnClick) {
    this.lienOnClick = lienOnClick;
  }
  public virtual string getNomVariable() {
    return this.nomVariable;
  }
  public virtual void setNomVariable(string nomVariable) {
    this.nomVariable = nomVariable;
  }
  public virtual string getLibelleOnClick() {
    return this.libelleOnClick;
  }
  public virtual void setLibelleOnClick(string libelleOnClick) {
    this.libelleOnClick = libelleOnClick;
  }
  public virtual string onClickOptions() {
    if (this.lienOnClick != null) {
      string option = "onClick: function(e) {\nvar bar = this.getElementAtEvent(e)[0];\nvar index = bar._index;\nwindow.location.href =`" + this.lienOnClick + "&" + this.libelleOnClick + "=${" + this.nomVariable + "[index]}`;},";
      return option;
    }
    return "";
  }
    }
}

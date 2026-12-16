/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 3-1-2012
 * Time: 12:51
 * 
 * Copyright: 2012 GPL - Bart Eversdijk 
 * MediaPort plugin - MicasaVerde (TM) Vera Controller 
 * E-mail: bart@eversdijk.com
 */
using System;
using System.Xml;

namespace VeraControl.Properties
{
  /// <summary>
  /// Description of DeviceGWeather.
  /// </summary>
  public class DeviceGWeather  : DeviceGeneric
  {
    private string _condition     = "-";
    private string _windCondition = "-";
    
    public DeviceGWeather(XmlNode xn, int verabox): base (xn, verabox) 
    {
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public override bool Update(XmlNode xn) 
    {
      _condition      =  _helper.GetAttrAsString(xn, "Condition",     _condition);  // Google Weather Plugin
      _condition      =  _helper.GetAttrAsString(xn, "condition",     _condition);  // World Weather plugin
      _windCondition  =  _helper.GetAttrAsString(xn, "WindCondition", _windCondition);
      _windCondition  =  _helper.GetAttrAsString(xn, "windcondition", _windCondition);
     
      bool ret =  base.Update(xn);
      category        = 102; // Override Vera's Cateogry with Speical ID code
      
      if (!_myVeraBox.status.IsCategoryFound(category))
      {   // create this category if it does not exists
         _myVeraBox.categories.Add(new DevCategories(category, "Weather"));
      }
      return ret;
    }
    
    public override string ToString()
    {
      return name + " [" + GetStatusText() + "]";
    }
    
    public override string GetStatusText()
    {
      return _condition.Replace("_", " ");
    }
  
    public override string GetExtraText()
    {
      return _windCondition;
    }
    
    public override string GetIconName()
    {
      return "location";
    }
  }
}

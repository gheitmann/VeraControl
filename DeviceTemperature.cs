/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 22-12-2011
 * Time: 17:52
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
  /// Description of DeviceTemperature.
  /// </summary>
  public class DeviceTemperature : DeviceGeneric
  {
    public  string _temperature =  "0";   // public thermostat class
    private bool   _metric      = true;
    
    public DeviceTemperature(XmlNode xn, int verabox, bool metric) : base (xn, verabox) 
    {
      _metric = metric;
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public override bool Update(XmlNode xn) 
    {
      _temperature  = _helper.GetAttrAsString(xn, "temperature", _temperature);
      return base.Update(xn);      
    }
    
    public override int level
    {
      get { return int.Parse(_temperature); }
    }
    
    public override int maxLevel
    {
      get { return (_metric ? 100 : 212); }
    }
    
    public override int minLevel
    {
      get { return (_metric ? -22 : -7); }
    }
    
    public override string ToString()
    {
      return name + " [" + GetStatusText() + "]";
    }

    public override string GetStatusText()
    {
      return _temperature + (_metric ? "°C" : "°F");
    }
  }
}

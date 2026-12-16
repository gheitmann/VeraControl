/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 3-1-2012
 * Time: 12:21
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
  /// Description of DevicePowerMeter.
  /// </summary>
  public class DevicePowerMeter : DeviceGeneric
  {
    private int    _level = 0;
    private string _kwh   = "";
    
    public DevicePowerMeter(XmlNode xn, int verabox) : base (xn, verabox) 
    {
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public override bool Update(XmlNode xn) 
    {
      _level  =  _helper.GetAttrAsInt   (xn, "watts", _level);
      _kwh    =  _helper.GetAttrAsString(xn, "kwh",   _kwh);
      return base.Update(xn);      
    }
    
    public string watts
    {
      get { return _level.ToString(); }
    }
    
    public override bool status
    {
      get { return (_level > 0); }
    }
    
    public override int level
    {
      get { return _level; }
    }
    
    public override int maxLevel
    {
      get { return 1000; }
    }
    
    public override string ToString()
    {
      return name + " [" + GetStatusText() + "]";
    }
    
    public override string GetExtraText()
    {
      return ((_kwh != "" && _kwh != "-") ? "Power usage " + _kwh + " kWh" : "");
    }
    
    public override string GetStatusText()
    {
      return level.ToString() + "W";
    }
  }
}

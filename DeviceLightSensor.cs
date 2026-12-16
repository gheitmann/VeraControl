/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 3-1-2012
 * Time: 12:09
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
  /// Description of DeviceLightSensor.
  /// </summary>
  public class DeviceLightSensor : DeviceGeneric
  {
    private int    _level = 0;
    
    public DeviceLightSensor(XmlNode xn, int verabox) : base (xn, verabox) 
    {
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public override bool Update(XmlNode xn) 
    {
      _level  = _helper.GetAttrAsInt(xn, "level", _level);
      _level  = _helper.GetAttrAsInt(xn, "light", _level);
      return base.Update(xn);      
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
      get { return 100; }
    }

    public override string ToString()
    {
      return name + " [" + GetStatusText() + "]";
    }
    
    public override string GetIconName()
    {
      return "Light_Sensor";
    }
    
    public override string GetStatusText()
    {
      return level.ToString() + "%";
    }
  }
}

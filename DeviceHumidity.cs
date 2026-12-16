/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 22-12-2011
 * Time: 17:47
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
  /// Description of DeviceHumidity.
  /// </summary>
  public class DeviceHumidity : DeviceGeneric
  {
    private int    _level = 0;
    
    public DeviceHumidity(XmlNode xn, int verabox) : base (xn, verabox) 
    {
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public override bool Update(XmlNode xn) 
    {
      _level  = _helper.GetAttrAsInt(xn, "humidity", _level);
      return base.Update(xn);      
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
      return name + " [" + level.ToString() + "%]";
    }
    
    public override string GetStatusText()
    {
      return level + "%";
    }
  }
}

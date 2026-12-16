/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 22-12-2011
 * Time: 17:36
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
  /// Description of DeviceDimmer.
  /// </summary>
  public class DeviceDimmer : DeviceGeneric
  {
    private int    _level  = 0;
    private string _watt   = "-";
    private string _kwh    = "-";
    
    public DeviceDimmer(XmlNode xn, int verabox): base (xn, verabox)
    {
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public override bool Update(XmlNode xn)
    {
      _level  = _helper.GetAttrAsInt   (xn, "level", _level);
      _watt   = _helper.GetAttrAsString(xn, "watts", _watt);
      _kwh    = _helper.GetAttrAsString(xn, "kwh",   _kwh);
      
      return base.Update(xn);
    }
    
    public string watts
    {
      get { return _watt; }
    }
    
    public override bool status
    {
      get { return (_level > 0); }
      set { level = (value ? maxLevel : minLevel); }
    }
    
    public override int level
    {
      get { return _level; }
      set
      {
        int newValue = value;
        if (newValue > maxLevel) {
          newValue = maxLevel;
        } else {
          if (newValue < minLevel) {  newValue = minLevel; }
        }
        if (id > 0) // Only send when a valid ID is found
        {
          ReportPendingRequest();
          // Do something with vera
          string cmd = "?id=lu_action&DeviceNum="+internalId.ToString() +
            "&serviceId=urn:upnp-org:serviceId:Dimming1&action=SetLoadLevelTarget" +
            "&newLoadlevelTarget=" + value;
          _myVeraBox.DoVeraCommandRequest(cmd, ReportRequestError);
        }
        _level = newValue;
      }
    }
    
    public override int maxLevel
    {
      get { return 100; }
    }
    
    public override string ToString()
    {
      return name + " [" + GetStatusText() + "]";
    }
    
    public override bool isControllable
    {
      get { return true; }
    }
    
    public override string GetIconName()
    {
      string leveltxt = "0";
      if (level >  0) { leveltxt = "25";  }
      if (level > 25) { leveltxt = "50";  }
      if (level > 50) { leveltxt = "75";  }
      if (level > 75) { leveltxt = "100"; }
      
      return "Dimmable_Light_" + leveltxt;
    }
    
    public override string GetExtraText()
    {
      return ((_kwh != "" && _kwh != "-") ? "Power usage " + _kwh + " kWh" : "");
    }
    
    public override string GetStatusText()
    {
      return (status ? level.ToString() + "%" : "Off");
    }
    
    public override string mode
    {
      get {
        string strmode = "Off";
        if (level >  0) { strmode = "25%";  }
        if (level > 25) { strmode = "50%";  }
        if (level > 50) { strmode = "75%";  }
        if (level > 75) { strmode = "On";   }
        return strmode;
      }
      set {
        switch (value)
        {
          case "Off":
            level = 0;
            break;
          case "25%":
            level = 25;
            break;
          case "50%":
            level = 50;
            break;
          case "75%":
            level = 75;
            break;
          case "On":
            level = 100;
            break;
        }
      }
    }
    
    public override string [] GetCommands()
    {
      return new string [] {"Off", "On", "25%", "75%", "50%"};
    }
  }
}

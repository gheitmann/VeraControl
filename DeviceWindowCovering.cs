/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 24-12-2011
 * Time: 23:56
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
  /// Description of DeviceWindowCovering.
  /// </summary>
  public class DeviceWindowCovering : DeviceDimmer
  {
    public DeviceWindowCovering(XmlNode xn, int verabox) : base (xn, verabox)
    {
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public override string GetIconName()
    {
      string leveltxt = "0";
      if (level >  0) { leveltxt = "25";  }
      if (level > 25) { leveltxt = "50";  }
      if (level > 50) { leveltxt = "75";  }
      if (level > 75) { leveltxt = "100"; }
      
      return "Window_Covering_" + leveltxt;
    }
    
    public override string GetStatusText()
    {
      return (status ? (level == 100 ? "Closed" : level.ToString() + "%") : "Opened");
    }
    
    public override string mode
    {
      get {
        string strmode = "Open";
        if (level >  0) { strmode = "25%";   }
        if (level > 25) { strmode = "50%";   }
        if (level > 50) { strmode = "75%";   }
        if (level > 75) { strmode = "Close"; }
        return strmode;
      }
      set {
        switch (value)
        {
          case "Open":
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
          case "Close":
            level = 100;
            break;
        }
      }
    }
    
    public override string [] GetCommands()
    {
      return new string [] {"Open", "Close", "25%", "75%", "50%"};
    }
  }
}

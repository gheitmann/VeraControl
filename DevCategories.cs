/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 22-12-2011
 * Time: 14:14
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
  /// Description of DevCategories.
  /// </summary>
  public class DevCategories
  {
    public DevCategories(XmlNode xn)
    {
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public DevCategories(int id)
    {
      _id = id;
    }
    
    public DevCategories(int id, string nm)
    {
      _id   = id;
      _name = nm;
    }
    
    private string     _name       = "Generic";
    private int        _id         = 0;
    public  VeraHelper _helper     = VeraHelper.Instance;

    
    public bool Update(XmlNode xn)
    {
      _name     = _helper.GetAttrAsString(xn, "name", _name);
      _id       = _helper.GetAttrAsInt   (xn, "id",   _id);
      return true;
    }
    
    public int id
    {
      get { return _id; }
    }
    
    public string name
    {
      get { return _name;  }
      set { _name = value; }
    }

    
    public string GetIconName()
    { //reference : http://wiki.micasaverde.com/index.php/Luup_UPNP_Files#Device_Categories
      switch (id)
      { 
        case 1: // Interface
          return "USB_UIRT";
          
        case 2: // Dimmer
          return "Dimmable_Light_100";
          
        case 3:  // Switch
          return "Binary_Light_100";
          
        case 4:  // Security Sensor
          return "Motion_Sensor_100";
          
        case 5: // Thermostat
          return "Thermostat";
          
        case 6:  // Web Cam
          return "Ip_Camera";
          
        case 7:
          return "Door_Lock_100";
          
        case 8: // Window covering
          return "Window_Covering";
          
        case 9:  // Remote control
        case 10: // Ir TX
          return "IR_Transmitter";

        case 12: // Generic Sensor
          return "generic_sensor";
          
        case 11: // Generic IO
        case 13: // Serial port
          return "Generic_IO";
          
        case 14: // Scene controller
          return "Scenes_active";
          
        case 15: // AV
          return "music_audio";
          
        case 16: // Humidity
          return "Humidity_Sensor";
          
        case 17: // Temperature
          return "Temperature_Sensor";
          
        case 18: // Light sensor
          return "Light_Sensor";
          
        case 19: // Z-wave
          return "Zwave";
          
        case 20: // Insteon
          return "Insteon";
          
        case 21:  // Power meter
          return "Power_Meter";
          
        case 101: // Special Sprinkler device not support by Vera's UI
          return "Sprinkler";
          
        case 102: // Special (Google) Weather device not support by Vera's UI
          return "location";  
        
        case 0:
        default:
          return "generic_sensor";
      }
    }
    
    public override string ToString()
    {
      return name;
    }
  }
}

/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 7-1-2012
 * Time: 12:07
 * 
 * Copyright: 2012 GPL - Bart Eversdijk 
 * MediaPort plugin - MicasaVerde (TM) Vera Controller 
 * E-mail: bart@eversdijk.com
 */
using System;
using System.Xml;
using System.Text;
using System.Web;
using System.IO;

namespace VeraControl.Properties
{
  public enum DevState
  {
      NONE = 0,
      PENDING,
      SUCCESS,
      ERROR,
      
      CONNECTION_ERROR, // not a Vera state: update request failed
      COMMAND_ERROR     // not a Vera state: command request failed
  }
  
  /// <summary>
  /// Description of VeraHelper.
  /// </summary>
  public class VeraHelper
  {
    public VeraHelper()
    {
    }
    
    private static volatile VeraHelper _instance;
    private static object  _syncRoot  = new Object();
    
    public static VeraHelper Instance
    {
      get
      {
        if (_instance == null)
        {
          lock (_syncRoot)
          {
            if (_instance == null)
            {
              _instance = new VeraHelper();
            }
          }
        }

        return _instance;
      }
    }
    
    public DevState ToDevState (int rawState)
    {  // not connected (-2), none (-1), pending (0,1,5,6), success(4), error (2,3)
      switch (rawState)
      {
        case -1:
          return DevState.NONE;
        case 0:
        case 1:
        case 5:
        case 6:
          return DevState.PENDING;
        case 4:
          return DevState.SUCCESS;
        case 2:
        case 3:
        default:
          return DevState.ERROR;
      }
    }
    
    public string GetStateImage(DevState state)
    {
      switch(state)
      {
        case DevState.NONE:
          return "";
          
        case DevState.PENDING:
          return @"Vera\state_pending.png";
          
        case DevState.SUCCESS:
          return @"Vera\state_success.png";
          
        case DevState.ERROR:
          return @"Vera\state_error.png";
                  
        case DevState.COMMAND_ERROR:
          return @"Vera\state_command_error.png";
          
        case DevState.CONNECTION_ERROR:
        default:
          return @"Vera\state_connection_error.png";
        
      }
    }
    
    public int GetAttrAsInt(XmlNode xn, string key, int def)
    {
      if (xn == null || xn.Attributes[key] == null)
      {
        return def;
      }
      return int.Parse(xn.Attributes[key].Value);
    }
    
    public bool GetAttrAsBool(XmlNode xn, string key, bool def)
    {
      if (xn == null || xn.Attributes[key] == null)
      {
        return def;
      }
      string value = xn.Attributes[key].Value.ToLower();
      return (value == "true" || value == "1" || value == "yes");
    }

    public string GetAttrAsString(XmlNode xn, string key, string def)
    {
      if (xn == null || xn.Attributes[key] == null)
      {
        return def;
      }
      
      // Vera send UTF8 strings in ASCII format convert them to real UTF8 strings.
      byte[] bytes = Encoding.Default.GetBytes(HttpUtility.UrlDecode(xn.Attributes[key].Value));
      return Encoding.UTF8.GetString(bytes);
    }
    
    public long GetSecondsSince1970()
    {
      return (DateTime.Now.Ticks / TimeSpan.TicksPerSecond);
    }
  }
}

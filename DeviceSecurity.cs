/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 22-12-2011
 * Time: 18:03
 * 
 * Copyright: 2012 GPL - Bart Eversdijk 
 * MediaPort plugin - MicasaVerde (TM) Vera Controller 
 * E-mail: bart@eversdijk.com
 */
using System;
using System.Xml;
using System.Collections.Generic;

namespace VeraControl.Properties
{
  /// <summary>
  /// Description of DeviceSecurity.
  /// </summary>
  public class DeviceSecurity : DeviceGeneric
  {
    private bool  _isTripped = false;
    private bool  _isArmed   = true;
    
    public DeviceSecurity(XmlNode xn, int verabox) : base (xn, verabox) 
    {
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public override bool Update(XmlNode xn) 
    {
      _isTripped  = _helper.GetAttrAsBool(xn, "tripped", _isTripped);
      _isArmed    = _helper.GetAttrAsBool(xn, "armed",   _isArmed);
      return base.Update(xn);      
    }
    
    public override bool status
    {
      get { return _isArmed; }
      set {   
          if (id > 0) // Only send when a valid ID is found
          {
            ReportPendingRequest();
            // Do something with vera
            string cmd = "?id=lu_action&DeviceNum=" + internalId.ToString() +
              "&serviceId=urn:micasaverde-com:serviceId:SecuritySensor1&action=SetArmed" +
              "&newArmedValue=" + (value ? "1" : "0");
            _myVeraBox.DoVeraCommandRequest(cmd, ReportRequestError);
          }
        }
    }
    
    public bool isTripped
    {
      get { return _isTripped; }
    }
    
    public override int level 
    {
      get { return (_isArmed ? 1 : 0); }
      set { status = (value > 0);      }
    }
    
    public override int maxLevel
    {
      get { return 1; }
    }

    public override bool isControllable
    {
      get { return true; }
    }

    public override string ToString()
    {
      return name + " [" + GetStatusText() + "]";
    }
    
    public override string GetIconName()
    {
      return "Motion_Sensor_" + (status ? (_isTripped ? "100" : "0") : "bypass");
    }
    
    public override string GetStatusText()
    {
      return (status ? ( isTripped ? "TRIPPED" : "standby") : "bypass");
    }

    public override string [] GetCommands()
    {
      return new string [] {"Bypass", "Arm"};
    }
  }
}

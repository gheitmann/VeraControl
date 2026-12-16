/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 22-12-2011
 * Time: 14:25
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
  /// Description of DeviceSwitch.
  /// </summary>
  public class DeviceSwitch : DeviceGeneric
  {
    private bool   _status = false;
    private string _watt   = "-";
    private string _kwh    = "-";
    
    public DeviceSwitch(XmlNode xn, int verabox) : base (xn, verabox)
    {
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public override bool Update(XmlNode xn)
    {
      _status  = _helper.GetAttrAsBool  (xn, "status", _status);
      _watt    = _helper.GetAttrAsString(xn, "watts",  _watt);
      _kwh     = _helper.GetAttrAsString(xn, "kwh",    _kwh);
      
      return base.Update(xn);
    }
    
    public string watts
    {
      get { return _watt; }
    }
    
    public override bool status
    {
      get { return _status; }
      set  {
        if (id > 0) // Only send when a valid ID is found
        {
          ReportPendingRequest();
          // Do something with vera
          string cmd = "?id=lu_action&DeviceNum=" + internalId.ToString() +
            "&serviceId=urn:upnp-org:serviceId:SwitchPower1&action=SetTarget" +
            "&newTargetValue="+(value ? "1" : "0");
          _myVeraBox.DoVeraCommandRequest(cmd, ReportRequestError);
        }
      }
    }
    
    public override int level
    {
      get { return (_status ? 1 : 0); }
      set { status = (value > 0);     }
    }
    
    public override int maxLevel
    {
      get { return 1; }
    }
    
    public override string ToString()
    {
      return name + " [" + GetStatusText()+ "]";
    }
    
    public override bool isControllable
    {
      get { return true; }
    }
    
    public override string GetIconName()
    {
      return "Binary_Light_" + (_status ? "100" : "0");
    }
    
    public override string GetExtraText()
    {
      return ((_kwh != "" && _kwh != "-") ? "Power usage " + _kwh + " kWh" : "");
    }
    
    public override string GetStatusText()
    {
      return (status ? "On" : "Off");
    }
  }
}

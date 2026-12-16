/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 25-12-2011
 * Time: 0:03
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
  /// Description of DeviceThermostat.
  /// </summary>
  public class DeviceThermostat : DeviceTemperature
  {
    private bool   _metric    = true;  
    private string _fanMode   =  "";
    private string _hvacState = "Off"; // "Off', "Idle", "Heating", "Cooling", "FanOnly", "PendingHeat", "PendingCool", "Vent"
    private string _mode      = "Off"; //  "Off', "InDeadBand", "HeatOn", "CoolOn", "AutoChangeOver", "AuxHeatOn", "EconomyHeatOn", "EmergencyHeatOn", 
                 // "AuxCoolOn", "EconomyCoolOn", "BuildingProtection", "EnergySavingsHeating", "EnergySavingsCooling"
    
    public DeviceThermostat(XmlNode xn, int verabox, bool metric) : base (xn, verabox, metric) 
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
      _fanMode      = _helper.GetAttrAsString(xn, "fanmode",     _fanMode);
      _hvacState    = _helper.GetAttrAsString(xn, "hvacstate",   _hvacState);
      _mode         = _helper.GetAttrAsString(xn, "mode",        _mode);
      return base.Update(xn);
    }
    
    public override bool status
    {
      get { return (mode != "Off"); }
      set { mode = (value ? "Auto" : "Off"); }
    }
    
    public override int level
    {
      get { return -1; }
    }
    
    public override string mode
    {
      get { return _mode; }
      set { 
          if (id > 0) // Only send when a valid ID is found
          {
            ReportPendingRequest();
            // Do something with vera
            string cmd = "?id=lu_action&DeviceNum=" + internalId.ToString( )+
              "&serviceId=urn:upnp-org:serviceId:HVAC_UserOperatingMode1&action=SetModeTarget" +
              "&NewModeTarget=" + (value == "Off" ? "Off" : (value == "Cool" ? "CoolOn" : (value == "Heat" ? "HeatOn" : "AutoChangeOver")));
            _myVeraBox.DoVeraCommandRequest(cmd, ReportRequestError);
          }
      }
    }
    
    public override string ToString()
    {
      return name + " [" + mode + "]";
    }
    
    public override bool isControllable
    {
      get { return true; }
    }
    
    public override int maxLevel
    {
      get { return -1; }
    }
    
    public override string GetStatusText()
    {
      return mode;
    }
    
    public override string GetExtraText()
    {
      return _hvacState + " - Fan : " + _fanMode + " - " + _temperature + (_metric ? "°C" : "°F") ;
    }
       
    public override string [] GetCommands()
    {
      return new string [] {"Off", "On", "Auto", "Heat", "Cool"};
    }
  }
}

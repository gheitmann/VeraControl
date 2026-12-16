/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 3-1-2012
 * Time: 16:26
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
  /// Description of DeviceSprinkler.
  /// </summary>
  public class DeviceSprinkler  : DeviceGeneric
  {
    private bool   _status         = false;
    private string _mode           = "-";
    private string _shortMode      = "-";
    private string _operationMode  = "-";
    private string _condition      = "-";
    
    public DeviceSprinkler(XmlNode xn, int verabox) : base (xn, verabox)
    {
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public override bool Update(XmlNode xn)
    {
      _status         = _helper.GetAttrAsBool  (xn, "status",        _status);
      _mode           = _helper.GetAttrAsString(xn, "Mode",          _mode);
      _shortMode      = _helper.GetAttrAsString(xn, "ShortMode",     _shortMode);
      _operationMode  = _helper.GetAttrAsString(xn, "OperationMode", _operationMode);
      _condition      = _helper.GetAttrAsString(xn, "Condition",     _condition);
      
      bool ret =  base.Update(xn);
      category        = 101; // Override Vera's Cateogry with Speical ID code

      if (!_myVeraBox.status.IsCategoryFound(category))
      {
        // create this category if it does not exists
        _myVeraBox.categories.Add(new DevCategories(category, "Sprinklers"));
      }

      return ret;
    }
    
    public override bool status
    {
      get { return _status; }
      set {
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

    public override string mode
    {
      get { return _mode; }
      set {
        if (id > 0) // Only send when a valid ID is found
        {
          ReportPendingRequest();
          // Do something with vera
          string cmd = "?id=lu_action&DeviceNum=" + internalId.ToString() +
            "&serviceId=urn:upnp-micasaverde-com:serviceId:Sprinkler1&action=" +
            (value == "Auto" ? "SetModeAuto" : (value == "Block" ? "SetModeBlock" : "SetModeManual"));
          _myVeraBox.DoVeraCommandRequest(cmd, ReportRequestError);
        }
      }
    }
    
    public override string ToString()
    {
      return name + " [" + _shortMode + "]";
    }
    
    public override bool isControllable
    {
      get { return true; }
    }
    
    public override int maxLevel
    {
      get { return 1; }
    }
    
    public override string GetStatusText()
    {
      return _operationMode.Replace("_", " ");
    }
    
    public override string GetExtraText()
    {
      return _condition;
    }

    public override string [] GetCommands()
    {
      return new string [] {"Off", "On", "Auto", "Block", "Manual"};
    }
  }
}

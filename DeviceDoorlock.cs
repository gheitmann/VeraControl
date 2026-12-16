/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 3-1-2012
 * Time: 11:51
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
  /// Description of DeviceDoorlock.
  /// </summary>
  public class DeviceDoorlock  : DeviceGeneric
  {
    private bool   _status = false;
    
    public DeviceDoorlock( XmlNode xn, int verabox ): base (xn, verabox) 
    {
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public override bool Update(XmlNode xn) 
    {
      _status  = _helper.GetAttrAsBool(xn, "status", _status);
      
      return base.Update(xn);      
    }
    
    public override bool status
    {
      get { return _status; }
      set { 
          if (id > 0) // Only send when a valid ID is found
          {
            ReportPendingRequest();
            // Do something with vera
            string cmd = "?id=lu_action&DeviceNum="+internalId.ToString()+
              "&serviceId=urn:micasaverde-com:serviceId:DoorLock1&action=SetTarget" +
              "&newTargetValue="+(value ? "1" : "0");
            _myVeraBox.DoVeraCommandRequest(cmd, ReportRequestError);
          }
      }
    }
    
    public override int level
    {
      get { return (_status ? 1 : 0); }
      set  
      { 
        status = (value > 0);
      }
    }
    
    public override int maxLevel
    {
      get { return 1; }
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
      return "Door_" + (_status ? "LOCKED" : "UNLOCKED");
    }
    
    public override string GetStatusText()
    {
      return (status ? "Locked" : "Unlocked");
    }
  }
}

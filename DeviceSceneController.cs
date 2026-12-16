/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 8-1-2012
 * Time: 0:15
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Xml;

namespace VeraControl.Properties
{
  /// <summary>
  /// Description of DeviceSceneController.
  /// </summary>
  public class DeviceSceneController: DeviceGeneric
  {
    private bool  _isTripped = false;
    
    public DeviceSceneController( XmlNode xn, int verabox ) : base (xn, verabox) 
    {
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public override bool Update(XmlNode xn) 
    {
      _isTripped  = _helper.GetAttrAsBool(xn, "status",  _isTripped);
      _isTripped  = _helper.GetAttrAsBool(xn, "tripped", _isTripped);
      return base.Update(xn);      
    }
    
    public override bool status
    {
      get { return _isTripped; }
    }
    
    public bool isTripped
    {
      get { return _isTripped; }
    }
    
    public override int level 
    {
      get { return (_isTripped ? 1 : 0); }
    }
    
    public override string ToString()
    {
      return name + " [" + GetStatusText() + "]";
    }
    
    public override string GetIconName()
    {
      return "Scenes" + (_isTripped ? "_active" : "");
    }
    
    public override string GetStatusText()
    {
      return (status ? "ACTIVE" : "standby");
    }

  }
}

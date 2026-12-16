/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 22-12-2011
 * Time: 13:50
 * 
 * Copyright: 2012 GPL - Bart Eversdijk
 * MediaPort plugin - MicasaVerde (TM) Vera Controller
 * E-mail: bart@eversdijk.com
 */
using System;
using System.Xml;
using VeraControl;

namespace VeraControl.Properties
{
  /// <summary>
  /// Description of Scene.
  /// </summary>
  public class Scene : BaseDevice
  {
    public Scene(XmlNode xn, int verabox) : base (xn, verabox)
    {
      _myVeraBox = VeraCommunication.Instance.boxes[verabox];
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    private bool   _active = false;
    
    public override bool Update(XmlNode xn)
    {
      _active = _helper.GetAttrAsBool(xn, "active",  _active);
      return base.Update(xn);
    }
    
    public override string GetIconName()
    {
      return "Scenes" + (IsActive() ? "_active":"");
    }
    
    public override string GetStatusText()
    {
      return (room == _myVeraBox.zeroId ? "" : _myVeraBox.status.GetRoomById(room).name);
    }
    
    public bool IsActive()
    {
      return _active;
    }

    public void Run()
    {
      if (id == 0)
      {
        _myVeraBox.status.system.ReportCommandError("Unknown scene");
        screenUpdateRequired = true;
        return;
      }
      ReportPendingRequest();
      string cmd = "?id=lu_action&serviceId=urn:micasaverde-com:serviceId:HomeAutomationGateway1&action=RunScene&SceneNum="+id;
      _myVeraBox.DoVeraCommandRequest(cmd, ReportRequestError);
    }
  }
}

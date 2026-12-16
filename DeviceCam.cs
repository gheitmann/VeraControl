/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 7-1-2012
 * Time: 21:42
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Xml;

namespace VeraControl.Properties
{
  /// <summary>
  /// Description of DeviceCam.
  /// </summary>
  public class DeviceCam : DeviceGeneric
  {  
    private string _ip           = "127.0.0.1";
    private string _url          = "/";
    private string _stream       = "";
    private string _videoUrl     = "";
    private int    _refreshRate  = 2;
    private string _user         = "";
    private string _pass         = "";
    
    public DeviceCam(XmlNode xn, int verabox): base (xn, verabox)
    {
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public override bool Update(XmlNode xn)
    {
      _ip       = _helper.GetAttrAsString(xn, "ip",        _ip);
      _url      = _helper.GetAttrAsString(xn, "url",       _url);
      _stream   = _helper.GetAttrAsString(xn, "streaming", _stream);
      _videoUrl = _helper.GetAttrAsString(xn, "videourls", _videoUrl);
      _user     = _helper.GetAttrAsString(xn, "username",  "");
      _pass     = _helper.GetAttrAsString(xn, "password",  "");
      
      return base.Update(xn);
    }
    
    private string passString
    {
      get {
        if (_user == "")
        {
          return "";
        }
        return _user + ":" + _pass + "@";
      }
    }
    
    public string imgUrl
    {
      get { return _myVeraBox.veraAddress + "/data_request?id=cam_image&parameters=get_video_frame&Device_Num=" + internalId.ToString() + "&rand=" + DateTime.Now.Ticks;
            // return "http://" + passString + m_sIp + "/" + m_sUrl.Replace("%2F", "/");
      }
    }
    
    public string streamUrl
    {
      get { return "http://" + passString + _ip + "/" + _stream.Replace("%2F", "/"); }
    }
    
    public int refreshRate
    {
      get { return _refreshRate; }
      set { _refreshRate = value; }
    }
    
    private bool HasRefreshDelayPassed(long lastcheck)
    {
      return ((_helper.GetSecondsSince1970() - refreshRate) > (lastcheck / TimeSpan.TicksPerSecond));
    }
    
    public override bool isControllable
    {
      get { return true; }
    }
    
    public override bool NewScreenUpdateWaitingAndClearFlag( )
    {
      // Invoking this method will clear the update ready flag -> so caller need to handle the update
      // A cam device requires an update every refreshRate seconds
      bool b = screenUpdateRequired || HasRefreshDelayPassed(DateTime.Now.Ticks);
      screenUpdateRequired = false;
      if (b)
      {
        lastUpdate = DateTime.Now.Ticks;
      }
      return b;
    }
    
    public override bool NewUpdateSince(long lTimePreviousCheck)
    {
      bool b = (lTimePreviousCheck <= lastUpdate) || HasRefreshDelayPassed(lastUpdate);
      if (b)
      {
        lastUpdate = DateTime.Now.Ticks;
      }
      return b;
    }
    
    private void Move(string direction)
    {
      if (id == 0)
      {
        _myVeraBox.status.system.ReportCommandError("Unknown device");
        screenUpdateRequired = true;
        return;
      }
      string cmd = "?id=lu_action&DeviceNum=" + internalId + "&serviceId=urn:micasaverde-com:serviceId:PanTiltZoom1&action=" + direction;
      _myVeraBox.DoVeraCommandRequest(cmd, ReportRequestError);
    }
    
    public override void MoveUp()
    {
      Move("MoveUp");
    }
    public override void MoveLeft()
    {
      Move("MoveLeft");
    }
    public override void MoveRight()
    {
      Move("MoveRight");
    }
    public override void MoveDown()
    {
      Move("MoveDown");
    }
    public override void ZoomIn()
    {
      Move("ZoomIn");
    }
    public override void ZoomOut()
    {
      Move("ZoomOut");
    }
  }
}

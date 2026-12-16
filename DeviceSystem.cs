/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 12-1-2012
 * Time: 10:32
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Xml;
// using VeraControl.Properties.Devstate;

namespace VeraControl.Properties
{
  /// <summary>
  /// Description of DeviceSystem.
  /// </summary>
  public class DeviceSystem
  {
    public DeviceSystem()
    {
    }
    
    public VeraHelper _helper               = VeraHelper.Instance;
    
    public  long     _lastUpdate            = 0;
    public  bool     _screenUpdateRequired  = false;
    private bool     _fullReload            = true;
    private string   _version               = "-";
    private string   _model                 = "";
    private bool     _zWaveHeal             = false;
    private bool     _metric                = true;
    private int      _serial                = -1;
    private string   _fwd1Server            = "-";
    private string   _fwd2Server            = "";
    private string   _loadTime              = "0";
    private string   _dataVersion           = "0";
    private string   _comment               = "";
    private DevState _dsVeraState           = DevState.NONE;
    
    
    public bool update(XmlNode xn)
    {
      _fullReload     = _helper.GetAttrAsBool  (xn, "full",          _fullReload);
      _version        = _helper.GetAttrAsString(xn, "version",        _version);
      _serial         = _helper.GetAttrAsInt   (xn, "serial_number", _serial);
      _model          = _helper.GetAttrAsString(xn, "model",         _model);
      _zWaveHeal      = _helper.GetAttrAsBool  (xn, "zwave_heal",    _zWaveHeal);
      _fwd1Server     = _helper.GetAttrAsString(xn, "fwd1",          _fwd1Server);
      _fwd2Server     = _helper.GetAttrAsString(xn, "fwd2",          _fwd2Server);
      _loadTime       = _helper.GetAttrAsString(xn, "loadtime",      _loadTime);
      
      // Set update flag
      string   tempDataversion = _helper.GetAttrAsString (xn, "dataversion",   _dataVersion);
      DevState tempVeraState   = _helper.ToDevState(_helper.GetAttrAsInt(xn, "state", -1));
      string   tempComment     = _helper.GetAttrAsString (xn, "comment",      "");
      
      if ((_dataVersion != tempDataversion) || _comment != tempComment || _dsVeraState != tempVeraState)
      {
        _screenUpdateRequired = true;
        _lastUpdate           = DateTime.Now.Ticks;
      }
      _dataVersion   = tempDataversion;
      _dsVeraState   = tempVeraState;
      _comment       = tempComment;
      
      _dsVeraState   = _helper.ToDevState(_helper.GetAttrAsInt(xn, "state", -1));
      _comment       = _helper.GetAttrAsString (xn, "comment",      "");
      _metric        = (_helper.GetAttrAsString(xn, "temperature", "C") == "C");
      
      return true;
    }
    
    public void ClearFullReloadFlag()
    {
      _fullReload = false;
    }
    
    public void SetFullReloadFlag()
    {
      _fullReload = true;
    }
    
    public bool FullReloadWaitingAndClearFlag()
    {
      // Invoking this method will clear the update ready flag -> so caller need to handle the update
      bool b = fullReload;
      ClearFullReloadFlag();
      return b;
    }
    public bool fullReload
    {
      get { return _fullReload; }
    }
    
    public string versionInfo
    {
      get { return _model + "  " + _version; }
    }
    
    public bool zWaveHeal
    {
      get { return _zWaveHeal; }
    }
    
    public int serialno
    {
      get { return _serial; }
    }

    public string fwd
    {
      get { return _fwd1Server; }
    }
    
    public string fwdBackup
    {
      get { return _fwd2Server; }
    }
    
    public string loadtime
    {
      get { return _loadTime; }
    }
  
    public string dataversion
    {
      get { return _dataVersion; }
    }

    public DevState state
    {
      get { return (serialno == -1 ? DevState.CONNECTION_ERROR :_dsVeraState); }
    }

    public string comment
    {
      get { return (serialno == -1 ? "Unable to connect" : _comment); }
    }
    
    public void ReportConnectionError(string errmsg)
    {
      _dsVeraState          = DevState.CONNECTION_ERROR;
      _comment              = errmsg;
      _screenUpdateRequired = true;
      _lastUpdate           = DateTime.Now.Ticks;
    }
    
    public void ReportCommandError(string errmsg)
    {
      _dsVeraState          = DevState.COMMAND_ERROR;
      _comment              = errmsg;
      _screenUpdateRequired = true;
      _lastUpdate           = DateTime.Now.Ticks;
    }
    
    public void ClearConnectionError()
    {
      _dsVeraState          = DevState.NONE;
      _comment              = "";
      _screenUpdateRequired = true;
      _lastUpdate           = DateTime.Now.Ticks;
    }
      
    public bool IsMetric()
    {
      return _metric;
    }
    
    public bool NewScreenUpdateWaitingAndClearFlag()
    {
      // Invoking this method will clear the update ready flag -> so caller need to handle the update
      bool b = _screenUpdateRequired;
      _screenUpdateRequired = false;
      return b;
    }
    
    public bool NewUpdateSince(float timePreviousCheck)
    {
      return (timePreviousCheck <= _lastUpdate);
    }
  }
}

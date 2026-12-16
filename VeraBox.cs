/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 10-2-2012
 * Time: 16:41
 * 
 * 
 * Copyright: 2012 GPL - Bart Eversdijk
 * MediaPort plugin - MicasaVerde (TM) Vera Controller
 * E-mail: bart@eversdijk.com
 */
using System;
using System.Net;
using System.IO;
using System.Threading;
using System.Collections.Generic;
using System.Xml;
using System.Linq;

namespace VeraControl.Properties
{
  public enum ConnectionType
  {
    RemoteOnly = -1,
    Auto = 0,
    LocalOnly = 1
  }
  
  public class VeraStatus
  {
    public DeviceSystem         system     = new DeviceSystem();
    public List<DeviceGeneric>  devices    = new List<DeviceGeneric>();
    public List<Scene>          scenes     = new List<Scene>();
    public List<Room>           rooms      = new List<Room>();
    public List<DevCategories>  categories = new List<DevCategories>();
    public List<Section>        sections   = new List<Section>();
    
    #region Vers get by id support functions

    public void ClearAllLists()
    {
      devices.Clear();
      scenes.Clear();
      rooms.Clear();
      categories.Clear();
      sections.Clear();
    }
    public Room GetRoomById(int id)
    {
      var room = from r in rooms where r.id == id select r;
      if (room.Count() > 0)
      {
        return room.First();
      }
      return new Room(null, 0);
    }
    
    public Section GetSectionById(int id)
    {
      var section = from s in sections where s.id == id select s;
      if (section.Count() > 0)
      {
        return section.First();
      }
      return new Section(null, 0);
    }
    
    public DeviceGeneric GetDeviceById(int id)
    {
      var device = from d in devices where d.id == id select d;
      if (device.Count() > 0)
      {
        return device.First();
      }
      return new DeviceGeneric(null, 0);
    }

    public Scene GetSceneById(int id)
    {
      var scene = from s in scenes where s.id == id select s;
      if (scene.Count() > 0)
      {
        return scene.First();
      }
      return new Scene(null, 0);
    }
    
    public DevCategories GetCategoryById(int id)
    {
      var cat = from c in categories where c.id == id select c;
      if (cat.Count() > 0)
      {
        return cat.First();
      }
      return new DevCategories(null);
    }
    
    public bool IsSectionFound(int id)
    {
      return ((from s in sections where s.id == id select s).Count() > 0);
    }
    
    public bool IsRoomFound(int id)
    {
      return ((from r in rooms where r.id == id select r).Count() > 0);
    }
    
    public bool IsDeviceFound(int id)
    {
      return ((from d in devices where d.id == id select d).Count() > 0);
    }

    public bool IsSceneFound(int id)
    {
      return ((from s in scenes where s.id == id select s).Count() > 0);
    }
    
    public bool IsCategoryFound(int id)
    {
      return ((from c in categories where c.id == id select c).Count() > 0);
    }
    #endregion
  }
  
  /// <summary>
  /// Description of VeraBox.
  /// </summary>
  public class VeraBox
  {
    private VeraHelper        _helper                        = VeraHelper.Instance;
    
    // Actual device information
    private VeraStatus        _status = new VeraStatus();
    
    // Config data
    public  int               _maxRefreshDelay;              // Maximun delay between 2 status updates in seconds
    public  int               _minRefreshDelay               = 1000;  // Minimun delay between 2 status updates in miliseconds
    private int               _myVeraId                      = 0;
    public  bool              _oldStyleConfig                = false; // Read config settings in 0.9.0.3 or previous style

    // Communication status/control
    private long              _lastUpdate                    = 0;
    private bool              _screenUpdateRequired          = false;  // Only true when a new update was received AND at least one device(staus) or scene was changed
    private bool              _lastUpdateFailed              = false;
    private string            _lastUpdateErrorMessage        = "";
    public  WebClient         _webUpdateClient               = new WebClient();
    public  WebClient         _webCommandClient              = new WebClient();
    private Action<string>    _webCommandClientErrorReporter = null;
    
    // Connection information
    private int               _serial                        = -1;
    private string            _ip                            = "";
    private string            _name                          = "";
    private string            _realLocalVeraAddress          = null;
    private string            _realRemoteVeraAddress         = null;
    private string            _discreteVeraAddress           = null;
    private ConnectionType    _connectionType                = ConnectionType.Auto;
    private bool              _fallBackConnection            = false;
    
    public VeraBox(int id, int maxRefresh, int minRefresh)
    {
      _myVeraId        = id;
      _maxRefreshDelay = maxRefresh;
      _minRefreshDelay = minRefresh;
      
      using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.MPSettings())
      {
        // Set DownloadStringCompleted handler
        _webUpdateClient.DownloadStringCompleted  += new DownloadStringCompletedEventHandler(OnCompletedUpdateStatusRequest);
        _webCommandClient.DownloadStringCompleted += new DownloadStringCompletedEventHandler(OnCompletedCommandRequest);
      }
    }
    
    public void DoVeraCommandRequest(string param, Action<string> errorReporter)
    {
      // If a request was pending just cancel the previous request (user is informed about the progress)
      string url = veraAddress + "/data_request" + param + "&time=" + DateTime.Now.Ticks;
      
      // Callback thus ASynchronised call (do NOT wait for response)
      try {
        _webCommandClientErrorReporter = errorReporter;
        _webCommandClient.CancelAsync();  // Cancel any current pending Async calls...
        _webCommandClient.DownloadStringAsync(new Uri(url));
        
      } catch( Exception e )
      {
        _webCommandClientErrorReporter = null;
        status.system.ReportCommandError(e.Message);
        setScreenUpdateRequired();
      }
    }
    
    public void OnCompletedCommandRequest(object sender, DownloadStringCompletedEventArgs e)
    {
      if (e.Cancelled)
      {
        // Communication cancel for some reason, no valid data to be expected
        if (_webCommandClientErrorReporter != null)
        {
          // Send error to dialog message handler
          _webCommandClientErrorReporter("Request was canceled");
        }
        else
        {
          // Show eror in MediaPortal Vera-main window
          status.system.ReportCommandError("Request was canceled");
        }
        setScreenUpdateRequired();
      }
      else if (e.Error != null)
      {
        // Handle error here
        if (_webCommandClientErrorReporter != null)
        {
          // Send error to dialog message handler
          _webCommandClientErrorReporter(e.Error.Message);
        }
        else
        {
          // Show eror in MediaPortal Vera-main window
          status.system.ReportCommandError(e.Error.Message);
        }
        setScreenUpdateRequired();
      }
      else
      {
        // Communication succes full -> no parse Vera response...
        if (!e.Result.ToUpper().Contains("<OK>OK</OK>") && !e.Result.ToUpper().Contains("<JOBID>"))
        {
          if (_webCommandClientErrorReporter != null)
          {
            // Send error to dialog message handler
            _webCommandClientErrorReporter(e.Result);
          }
          else
          {
            // Show eror in MediaPortal Vera-main window
            status.system.ReportCommandError(e.Result);
          }
          setScreenUpdateRequired();
        }
      }
      // Communication done clear error report handler
      _webCommandClientErrorReporter = null;
    }
    
    public void UpdateCurrentStatus()
    {
      /* Keep updating with webClient timeout 180 sec, even when last time did fail or connection was lost....*/
      if (!_webUpdateClient.IsBusy  && (!_lastUpdateFailed || (_lastUpdate + 30 < _helper.GetSecondsSince1970())))
      {
        string url = veraAddress + "/data_request" +
          "?id=lu_sdata&loadtime=" +  _status.system.loadtime +
          "&dataversion=" +           _status.system.dataversion +
          "&minimumdelay=" +          _minRefreshDelay +
          "&timeout=" +               _maxRefreshDelay +
          "&output_format=xml" +
          "&time=" +                  DateTime.Now.Ticks;
        
        // Callback thus ASynchronised call (do NOT wait for response)
        try {
          _webUpdateClient.CancelAsync();  // Cancel any current pending Async calls...
          _webUpdateClient.DownloadStringAsync(new Uri(url));
        } catch( Exception e )
        {
          _lastUpdateFailed = true;
          _lastUpdateErrorMessage = e.Message;
        }
        _lastUpdate = _helper.GetSecondsSince1970();
      }
    }
    
    public void OnCompletedUpdateStatusRequest(object sender, DownloadStringCompletedEventArgs e)
    {
      if (!e.Cancelled)
      {
        // Communication cancel for some reason, no valid data to be expected
        if (e.Error != null)
        {
          // Handle error here
          _lastUpdateFailed        = true;
          _lastUpdateErrorMessage  = e.Error.Message;
          setScreenUpdateRequired();
        }
        else
        {
          ParseUpdateInfo(e.Result);
          //          WebClient wc = new WebClient();
          //          if (_status.system.dataversion == "0")
          //          {
          //            ParseUpdateInfo( wc.DownloadString(@"C:\Users\Bart\Documents\SharpDevelop Projects\VeraControl\testdata\text.xml"));
          //          }
        }
      }
      
      // update timer again (took some time to get the data)
      _lastUpdate = _helper.GetSecondsSince1970();
    }
    
    public void ParseUpdateInfo(string veraresponse)
    {
      var xmlDoc = new XmlDocument();
      try {
        xmlDoc.LoadXml(veraresponse);
      } catch (Exception)
      {
        // Parser failed so incorrect data received (could be an interrupted data transfer)
        return;
      }
      // Parse header
      XmlNode rootnode  = xmlDoc.SelectSingleNode("/root");
      if (rootnode == null)
      {
        // Not a status update, just return
        return;
      }
      
      if (!_screenUpdateRequired)
      {
        // Clear flag, only when previous update was already handled (might be some new or remove devices/scenes to be displayed)
        _status.system.ClearFullReloadFlag();
      }
      if (_lastUpdateFailed)
      {
        _lastUpdateFailed     = false;
        setScreenUpdateRequired();
        _status.system.ClearConnectionError();
      }
      // Process system status first
      _status.system.update(rootnode);
      if (_status.system.fullReload)
      {
        // We have a full refresh -> Clear all lists (to get clear of removed devices/scenes/catgories/rooms/etc...)
        _status.ClearAllLists();
        
      }
      
      // Process Sections
      XmlNodeList xnList = xmlDoc.SelectNodes("/root/sections/section");
      foreach (XmlNode xn in xnList)
      {
        Section sc = _status.GetSectionById( makeId(xn.Attributes["id"].Value) );
        if (sc.id != 0)  {
          sc.Update(xn);
        } else {
          _status.sections.Add(new Section(xn, _myVeraId));
        }
      }
      
      // Process Rooms
      xnList = xmlDoc.SelectNodes("/root/rooms/room");
      foreach (XmlNode xn in xnList)
      {
        Room room = _status.GetRoomById( makeId(xn.Attributes["id"].Value) );
        if (room.id != 0) {
          room.Update(xn);
        } else {
          _status.rooms.Add(new Room(xn, _myVeraId));
        }
      }
      
      // Process Scenes
      xnList = xmlDoc.SelectNodes("/root/scenes/scene");
      // State update of Scenes are not reported done, so they have to be cleaned manualy
      // if a message is still valid and/or new message will be reported below
      foreach (Scene scene in _status.scenes)
      {
        scene.ClearCommState();
      }
      foreach (XmlNode xn in xnList)
      {
        Scene sc = _status.GetSceneById( makeId(xn.Attributes["id"].Value) );
        if (sc.id != 0)  {
          sc.Update(xn);
        } else {
          _status.scenes.Add(new Scene(xn, _myVeraId));
        }
      }
      
      // Process Categories - categories are general not Box specific
      xnList = xmlDoc.SelectNodes("/root/categories/categorie");
      foreach (XmlNode xn in xnList)
      {
        DevCategories cat = _status.GetCategoryById( int.Parse(xn.Attributes["id"].Value) );
        if (cat.id != 0) {
          cat.Update(xn);
        } else {
          _status.categories.Add(new DevCategories(xn));
        }
      }
      
      // TODO: Add non standard json devices; http://192.10.1.240:3480/data_request?id=user_data&output_format=xml
      // Dynamic create controls based on the supplied information
      
      // Process Devices
      xnList = xmlDoc.SelectNodes("/root/devices/device");
      foreach (XmlNode xn in xnList)
      {
        DeviceGeneric dev = _status.GetDeviceById( makeId(xn.Attributes["id"].Value) );
        if (dev.id != 0) {
          // update existing device
          dev.Update(xn);
        } else {
          _status.system.SetFullReloadFlag();
          
          // catids: http://wiki.micasaverde.com/index.php/Luup_UPNP_Files#Device_Categories
          switch (xn.Attributes["category"].Value)
          {
              //case "1":  // TODO: Implement interface device ?
              //  m_status.devices.Add(new DeviceInterface(xn));
              //  break;
              
            case "2":
              _status.devices.Add(new DeviceDimmer(xn, _myVeraId));
              break;
              
            case "3":
            case "11": // Generic IO
              _status.devices.Add(new DeviceSwitch(xn, _myVeraId));
              break;
              
            case "4":  // Generic Sensor
            case "12": // Motion Sensor
              _status.devices.Add(new DeviceSecurity(xn, _myVeraId));
              break;
              
            case "5":
              _status.devices.Add(new DeviceThermostat(xn, _myVeraId, _status.system.IsMetric()));
              break;
              
            case "6":
              _status.devices.Add(new DeviceCam(xn, _myVeraId));
              break;
              
            case "7":
              _status.devices.Add(new DeviceDoorlock(xn, _myVeraId));
              break;
              
            case "8":
              _status.devices.Add(new DeviceWindowCovering(xn, _myVeraId));
              break;
              
              //case "9":
              //  m_status.devices.Add(new DeviceRemoteControl(xn, veraId));
              //  break;
              
              //case "10":
              //  m_status.devices.Add(new DeviceIrTx(xn, veraId));
              //  break;
              
              //case "13":
              //  m_status.devices.Add(new DeviceSerialPort(xn, veraId));
              //  break
              
            case "14":
              _status.devices.Add(new DeviceSceneController(xn, _myVeraId));
              break;
              
              // case "15":
              //  m_status.devices.Add(new DeviceAV(xn, veraId));
              //  break;
              
            case "16":
              _status.devices.Add(new DeviceHumidity(xn, _myVeraId));
              break;
              
            case "17":
              _status.devices.Add(new DeviceTemperature(xn, _myVeraId, _status.system.IsMetric()));
              break;
              
            case "18":
              _status.devices.Add(new DeviceLightSensor(xn, _myVeraId));
              break;
              
              //case "19":
              //  m_status.devices.Add(new DeviceZwaveInt(xn, veraId));
              //  break
              //case "20":
              //  m_status.devices.Add(new DeviceInsteonInt(xn, veraId));
              //  break
              
            case "21":
              _status.devices.Add(new DevicePowerMeter(xn, _myVeraId));
              break;
              
            case "0":
            default:
              // Check for Google Weather Device
              if (xn.Attributes["WindCondition"] != null || xn.Attributes["windcondition"] != null)
              {
                _status.devices.Add(new DeviceGWeather(xn, _myVeraId));
                break;
              }
              // Check for Bart's sprinkler Device
              if (xn.Attributes["OperationMode"] != null)
              {
                _status.devices.Add(new DeviceSprinkler(xn, _myVeraId));
                break;
              }
              _status.devices.Add(new DeviceGeneric(xn, _myVeraId));
              break;
          }
        }
      }
    }
    
    public long SecondsSinceLastUpdate
    {
      get { return (_helper.GetSecondsSince1970() - _lastUpdate); }
    }

    public List<Scene> scenes
    {
      get { return _status.scenes; }
    }
    
    public List<DeviceGeneric> devices
    {
      get { return _status.devices; }
    }

    public List<Room> rooms
    {
      get { return _status.rooms; }
    }

    public List<DevCategories> categories
    {
      get { return _status.categories; }
    }
    
    public List<Section> sections
    {
      get { return _status.sections; }
    }
    
    public bool lastUpdateFailed
    {
      get { return _lastUpdateFailed; }
      set { _lastUpdateFailed = value; }
    }
    
    public string lastUpdateError
    {
      get { return _lastUpdateErrorMessage; }
    }
    
    public string name
    {
      get {
        if (_name == "" || _name == "-")
        {
          return (_connectionType == ConnectionType.RemoteOnly ? _serial.ToString() : _ip);
        }
        return _name;
      }
    }
    
    /// <summary>
    /// Invoking this method will clear the update ready flag -> so caller need to handle the screen update
    /// </summary>
    /// <returns>When true a screen update shall be preformed by the caller</returns>
    public bool NewScreenUpdateWaitingAndClearFlag()
    {
      bool b = _screenUpdateRequired;
      _screenUpdateRequired = false;
      return b;
    }
    
    public void setScreenUpdateRequired()
    {
      _screenUpdateRequired = true;
    }
    /// <summary>
    /// A request is currently being handled by Vera, this request takes at least _minRefreshDelay msecs, at most _maxRefreshDelay seconds and will be finished the moment Vera detects a change.
    /// As soon as this function returns false a new update request should be invoked (with UpdateCurrentStatus()), Vera will take care of the Refresh delays (by keeping open the http-connection)
    /// </summary>
    public bool updatePending
    {
      get { return _webUpdateClient.IsBusy; }
    }

    
    public VeraStatus status
    {
      get { return _status; }
    }
    
    public int myId
    {
      get { return _myVeraId; }
    }
    
    public int zeroId
    {
      get { return makeId(0); }
    }
    
    public int makeId(int id)
    {
      return (_myVeraId * VeraCommunication.IDMASK) + id;
    }
    
    public int makeId(string id)
    {
      return makeId(int.Parse(id));
    }
    
    public ConnectionType connectionType
    {
      get { return _connectionType; }
    }
    
    public bool inFallback
    {
      get { return (_connectionType == ConnectionType.Auto ? _fallBackConnection : true);   }
      set { _fallBackConnection = (_connectionType == ConnectionType.Auto ? value : false); }
    }
    
    public string discreteVeraAddress
    {
      get {
        if (_discreteVeraAddress == null)
        { // Accessing this variable will set the discrete value aswell
          string dum = veraAddress;
        }
        return (_fallBackConnection || _connectionType == ConnectionType.RemoteOnly ? _discreteVeraAddress : _realLocalVeraAddress);
      }
    }
    
    public string veraAddress
    {
      get {
        if (_realLocalVeraAddress == null && _realRemoteVeraAddress == null)
        {
          using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.MPSettings())
          {
            string id = "";
            if (!_oldStyleConfig)
            {
              id = "_" + myId.ToString("00");
            }
            _ip          = xmlreader.GetValueAsString("veracontroller", "ipaddress" + id,       "127.0.0.1");
            string port  = xmlreader.GetValueAsString("veracontroller", "portnumber" + id,      "3480");
            string user  = xmlreader.GetValueAsString("veracontroller", "miosusername" + id,    "");
            string pass  = xmlreader.GetValueAsString("veracontroller", "miospassword" + id,    "");
            _serial      = xmlreader.GetValueAsInt   ("veracontroller", "serialnumber" + id,    -1);
            _name        = xmlreader.GetValueAsString("veracontroller", "name" + id,            "");
            
            if (_oldStyleConfig)
            {
              _connectionType = (xmlreader.GetValueAsBool("veracontroller", "remoteConnected",  false) ? ConnectionType.RemoteOnly : ConnectionType.LocalOnly);
            }
            else
            {
              _connectionType  = (ConnectionType)xmlreader.GetValueAsInt("veracontroller", "connectiontype" + id, (int)ConnectionType.Auto);
              if (_connectionType == ConnectionType.Auto && (_serial < 99 || user == "" || pass == ""))
              {
                _connectionType = ConnectionType.LocalOnly;
              }
            }
            
            string fwd              = "fwd" + ((_serial % 1) == 1 ?  "1" : "2");
            _realLocalVeraAddress   = (_connectionType == ConnectionType.RemoteOnly) ? "" : "http://" + _ip + ":" + port;
            _realRemoteVeraAddress  = (_connectionType == ConnectionType.LocalOnly)  ? "" : "https://" + fwd + ".mios.com/" + user + "/" + pass + "/" + _serial.ToString();
            _discreteVeraAddress    = (_connectionType == ConnectionType.LocalOnly) ? _realLocalVeraAddress : fwd + ".mios.com/" + user + "/xxxxx/"  + _serial.ToString();
          }
        }
        else
        {
          // Check if we did receive a different serial number, than was stored by the config file
          if (!_oldStyleConfig && status.system.serialno != _serial && status.system.serialno != -1)
          {
            using (MediaPortal.Profile.Settings xmlWriter = new MediaPortal.Profile.MPSettings())
            {
              // Store new serial number....
              xmlWriter.SetValue("veracontroller", "serialnumber" + "_" + myId.ToString("00"), _serial.ToString());
            }
          }
        }
        
        return (_fallBackConnection || _connectionType == ConnectionType.RemoteOnly ? _realRemoteVeraAddress :_realLocalVeraAddress);
      }
    }
  }
}


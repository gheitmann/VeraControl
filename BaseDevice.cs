/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 17-1-2012
 * Time: 19:12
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
  /// Description of BaseDevice.
  /// </summary>
  public class BaseDevice
  {
    private long      _lastUpdate            = 0;
    private long      _lastPendingUpdate     = 0;
    private bool      _screenUpdateRequired  = false;
    private string    _name                  = "unknown device";
    private int       _id                    = 0;
    private int       _room                  = 0;
    
    // not connected (-2), none (-1), pending (0,1,5,6), success(4), error (2,3)
    private DevState  _dsState               = DevState.NONE;
    private string    _comment               = ""; // red(error), green(success) or blue(pending) - icon/text
    
    public VeraHelper _helper                = VeraHelper.Instance;
    public VeraBox    _myVeraBox             = null;
    
    public BaseDevice(XmlNode xn, int veraid)
    {
      _myVeraBox = VeraCommunication.Instance.boxes[veraid];
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    ///  <summary>
    /// Process Vera update information
    /// </summary>
    public virtual bool Update(XmlNode xn)
    {
      _name     = _helper.GetAttrAsString(xn, "name",     _name);
      _id       = _helper.GetAttrAsInt   (xn, "id",       _id);
      _room     = _helper.GetAttrAsInt   (xn, "room",     _room);
      _comment  = _helper.GetAttrAsString(xn, "comment",  _comment );
      _dsState  = _helper.ToDevState     (_helper.GetAttrAsInt(xn, "state", -1));
      
      if (_id == 0)
      {
        // void device no further processing needed
        return false;
      }
      
      if (room == _myVeraBox.zeroId || !_myVeraBox.status.IsRoomFound(room))
      {
        room = _myVeraBox.zeroId;
        if (!_myVeraBox.status.IsRoomFound(room))
        { // create dummy room to attach to
          _myVeraBox.rooms.Add(new Room(null, _myVeraBox.myId));
          _myVeraBox.rooms[_myVeraBox.rooms.Count - 1].section = _myVeraBox.rooms[0].section;
        }
      }
      
      // Set update flag
      screenUpdateRequired  = true;
      lastUpdate            = DateTime.Now.Ticks;
      return true;
    }
    
    public virtual string GetIconName()
    {
      return "";
    }
    
    public virtual string GetStatusText()
    {
      return "";
    }
    
    public int id
    {
      get
      {
        if (_myVeraBox == null)
        {
          return 0;
        }
        return (VeraCommunication.IDMASK * _myVeraBox.myId) + _id;
      }
    }
    
    public int internalId
    {
      get { return _id; }
    }
    
    ///  <summary>
    /// Unique id based on Vera's serial id, so wil also stand on vera config/id changes. Should be used when id is stored over MP session (like in config files)
    /// </summary>
    public long configChangeProofId
    {
      get
      {
        if (_myVeraBox == null)
        {
          return 0;
        }
        return (long)((long)VeraCommunication.IDMASK * (long)_myVeraBox.status.system.serialno) + (long)_id;
      }
    }
    
    public string name
    {
      get { return _name; }
    }

    public bool InRoom(int id)
    {
      return (room == id);
    }
    
    public int room
    {
      get {
        if (_myVeraBox == null)
        {
          return 0;
        }
        return _room  + (VeraCommunication.IDMASK * _myVeraBox.myId);
      }
      set
      {
        _room = value % VeraCommunication.IDMASK;
      }
    }
    
    public DevState commstate
    {
      get { return _dsState; }
    }
    
    public string comment
    {
      get { return (commstate != DevState.NONE ? _comment : ""); }
    }
    
    public bool screenUpdateRequired
    {
      get { return _screenUpdateRequired; }
      set {
        if (value)
        { // If at least one device report screen update required, Vera should take over this report
          _myVeraBox.setScreenUpdateRequired();
        }
        _screenUpdateRequired = value;
      }
    }
    
    public long lastUpdate
    {
      get { return _lastUpdate; }
      set { _lastUpdate = value; }
    }
    
    public void ReportPendingRequest()
    {
      _dsState              = DevState.PENDING;
      _comment              = "Sending command...";
      screenUpdateRequired  = true;
      lastUpdate            = DateTime.Now.Ticks;
      _lastPendingUpdate    = lastUpdate;
    }
    
    /// <summary>
    /// Callback function for Ansync Web Client call on to report errors...
    /// </summary>
    public void ReportRequestError(string message)
    {
      _dsState              = DevState.COMMAND_ERROR;
      _comment              = message;
      screenUpdateRequired  = true;
      lastUpdate            = DateTime.Now.Ticks;
    }
    
    public void ClearCommState()
    {
      if (_dsState != DevState.NONE)
      {
        _dsState             = DevState.NONE;
        screenUpdateRequired = true;
        lastUpdate           = DateTime.Now.Ticks;
      }
    }
    
    /// <summary>
    /// True when an update was processed after the give time stamp
    /// </summary>
    public virtual bool NewUpdateSince(long timePreviousCheck)
    {
      return (timePreviousCheck <= lastUpdate);
    }
    
    /// <summary>
    /// Invoking this method will clear the update ready flag -> so caller need to handle the screen update
    /// </summary>
    public virtual bool NewScreenUpdateWaitingAndClearFlag()
    {
      bool b = screenUpdateRequired;
      screenUpdateRequired = false;
      return b;
    }
    
    public override string ToString()
    {
      return name;
    }
  }
}

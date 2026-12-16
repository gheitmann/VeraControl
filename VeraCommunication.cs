/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 21-12-2011
 * Time: 22:26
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

namespace VeraControl.Properties
{
  public enum VeraSortStyle
  {
    NO = 0,
    ROOMS_ONLY_ASORT,
    ROOMS_ONLY_DSORT,
    GROUP_BOXES_ASORT,
    GROUP_BOXES_DSORT,
    
    LAST
  };
  
  public class SortItem
  {
    public SortItem(VeraSortStyle sort, string t, string s)
    {
      option    = sort;
      fulltext  = t;
      shorttext = s;
    }
    public VeraSortStyle option;
    public string        fulltext;
    public string        shorttext;
  }
  
  public enum VeraFilterStyle
  {
    NONE = 0,
    UNKNOWN_DEVICES,
    GENERIC_DEVICES,
    REMOTE_DEVICES,
    SCENE_CONTROLLERS,
    CONTROLABLE_ONLY,

    LAST
  };
  
  public class FilterItem
  {
    public FilterItem(VeraFilterStyle f, string t, string s)
    {
      option    = f;
      fulltext  = t;
      shorttext = s;
    }
    public VeraFilterStyle option;
    public string          fulltext;
    public string          shorttext;
  }
  
  
  /// <summary>
  /// Description of VeraCommunication.
  /// </summary>
  
  public sealed class VeraCommunication
  {
    private static volatile   VeraCommunication    _instance;
    private static object     _syncRoot            = new Object();
    private VeraHelper        _helper              = VeraHelper.Instance;
    
    // Config data
    private int               _numOfBoxes          = 1;
    public  VeraBox []        boxes;
    
    public const   int        IDMASK               = 0xFFFF;
    public const   int        ALL                  = Int32.MaxValue;
    
    // Action control table
    public long [] actionTriggerTable = new long[(int)Actiontrigger.LAST_ACTIONTRIGGER];
    
    public static VeraCommunication Instance
    {
      get
      {
        if (_instance == null)
        {
          lock (_syncRoot)
          {
            if (_instance == null)
            {
              _instance = new VeraCommunication();
              
              using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.MPSettings())
              {
                int maxRefreshDelay  = xmlreader.GetValueAsInt("veracontroller", "maxrefreshdelay", 60);
                _instance._numOfBoxes = xmlreader.GetValueAsInt("veracontroller", "NumOfBoxes",      -1);
                bool oldStyleConfig  = (_instance._numOfBoxes == -1);
                if (oldStyleConfig)
                {
                  _instance._numOfBoxes = 1;
                  _instance.boxes    = new VeraBox[1];
                  _instance.boxes[0] = new VeraBox(0, maxRefreshDelay, 1000);
                  _instance.boxes[0]._oldStyleConfig = true;
                }
                else
                {
                  _instance.boxes = new VeraBox[_instance._numOfBoxes];
                  for (int i = 0; i < _instance._numOfBoxes; i++)
                  {
                    _instance.boxes[i] = new VeraBox(i, maxRefreshDelay, 1000);
                  }
                }

                for (Actiontrigger i = 0; i < Actiontrigger.LAST_ACTIONTRIGGER; i++)
                {
                  _instance.actionTriggerTable[(int)i] = long.Parse(xmlreader.GetValueAsString("veracontroller", i.ToString(), "0"));
                }
              }
            }
          }
        }

        return _instance;
      }
    }
    
    private VeraCommunication()
    {
    }
    
    public bool IsVeraAlive(string ip, string port)
    {
      string response = RetrieveURL("http://" + ip + ":" + port + "/data_request?id=lu_alive&time=" + DateTime.Now.Ticks);
      return (response == "OK");
    }

    private string RetrieveURL(string url)
    {
      // No callback thus Synchronised call (wait for response)
      try {
        WebClient wc = new WebClient();
        wc.CancelAsync();  // Cancel any current pending Async calls...
        return wc.DownloadString(url);
      } catch( Exception )
      {
        return "ERROR";
      }
    }
    
    public int numOfBoxes
    {
      get { return _numOfBoxes; }
    }
    
    public int BoxId(long id)
    {
      return (int)(id / IDMASK);
    }
    
    public int DeviceId(long id)
    {
      return (int)(id % IDMASK);
    }
    
    public void UpdateStatusOfAllBoxes()
    {
      for (int i = 0; i < numOfBoxes; i++)
      {
        boxes[i].UpdateCurrentStatus();
      }
    }
    
    public bool IsABoxPendingUnpdate()
    {
      for (int i = 0; i < numOfBoxes; i++)
      {
        if (boxes[i].updatePending)
        {
          return true;
        }
      }
      return false;
    }
    
    public Room GetRoomById(int id)
    {
      if (BoxId(id) >= _instance.numOfBoxes)
      {
        return new Room(null, 0);
      }
      return boxes[BoxId(id)].status.GetRoomById(id);
    }
    
    public Section GetSectionById(int id)
    {
      if (BoxId(id) >= _instance.numOfBoxes)
      {
        return new Section(null, 0);
      }
      return boxes[BoxId(id)].status.GetSectionById(id);
    }
    
    public DeviceGeneric GetDeviceById(int id)
    {
      if (BoxId(id) >= _instance.numOfBoxes)
      {
        return new DeviceGeneric(null, 0);
      }
      return boxes[BoxId(id)].status.GetDeviceById(id);
    }

    public Scene GetSceneById(int id)
    {
      if (BoxId(id) >= _instance.numOfBoxes)
      {
        return new Scene(null, 0);
      }
      return boxes[BoxId(id)].status.GetSceneById(id);
    }
    
    public Scene GetSceneByConfigProofId(long id)
    {
      for (int i = 0; i < numOfBoxes; i++)
      {
        if (boxes[i].status.system.serialno == BoxId(id))
        {
          return boxes[i].status.GetSceneById(boxes[i].makeId((int)(id % IDMASK))) ;
        }
      }
      return new Scene(null, 0);
    }
    
    public DevCategories GetCategoryById(int id)
    {
      if (BoxId(id) >= _instance.numOfBoxes)
      {
        return new DevCategories(0);
      }
      return boxes[BoxId(id)].status.GetCategoryById(id);
    }
    
    public bool ContainsSectionThisCategoyy(int catid, int sectionid, VeraFilterStyle filter)
    {
      if (sectionid == ALL && filter == VeraFilterStyle.NONE)
      {
        return true;
      }
      foreach(DeviceGeneric dev in (sectionid == ALL ? devices : _instance.boxes[BoxId(sectionid)].devices))
      {
        if(dev.InCategory(catid) && IsRoomInSection(dev.room, sectionid) && dev.PassesFilter(filter))
        {
          return true;
        }
      }
      return false;
    }
    
    public bool IsSectionFound(int id)
    {
      if (BoxId(id) >= _instance.numOfBoxes)
      {
        return false;
      }
      return boxes[BoxId(id)].status.IsSectionFound(id);
    }
    
    public bool IsRoomFound(int id)
    {
      if (BoxId(id) >= _instance.numOfBoxes)
      {
        return false;
      }
      return boxes[BoxId(id)].status.IsRoomFound(id);
    }
    
    public bool IsDeviceFound(int id)
    {
      if (BoxId(id) >= _instance.numOfBoxes)
      {
        return false;
      }
      return boxes[BoxId(id)].status.IsDeviceFound(id);
    }

    public bool IsSceneFound(int id)
    {
      if (BoxId(id) >= _instance.numOfBoxes)
      {
        return false;
      }
      return boxes[BoxId(id)].status.IsSceneFound(id);
    }
    
    public bool IsCategoryFound(int id)
    {
      if (BoxId(id) >= _instance.numOfBoxes)
      {
        return false;
      }
      return boxes[BoxId(id)].status.IsCategoryFound(id);
    }
    
    public bool IsRoomInSection(int roomid, int sectionid)
    {
      if (sectionid == ALL)
      {
        return true;
      }
      Room room = GetRoomById(roomid);
      if (room == null)
      {
        return false;
      }
      return (room.section == sectionid);
    }
    
    public bool NewScreenUpdateWaitingAndClearFlag()
    {
      bool update = false;
      // Check all boxes to clear the update flag, i.s.o. exiting on the first hit
      foreach(VeraBox box in boxes)
      {
        update |= box.NewScreenUpdateWaitingAndClearFlag();
      }
      return update;
    }
    
    public bool NewScreenUpdateWaitingAndClearFlag(int veraId)
    {
      if (veraId == ALL)
      {
        return NewScreenUpdateWaitingAndClearFlag();
      }
      return boxes[veraId].NewScreenUpdateWaitingAndClearFlag();
    }
    
    
    public bool FullReloadWaitingAndClearFlag()
    {
      bool update = false;
      // Check all boxes to clear the update flag, i.s.o. exiting on the first hit
      foreach(VeraBox box in boxes)
      {
        update |= box.status.system.FullReloadWaitingAndClearFlag();
      }
      return update;
    }
    
    public bool FullReloadWaitingAndClearFlag(int veraId)
    {
      if (veraId == ALL)
      {
        return FullReloadWaitingAndClearFlag();
      }
      return boxes[veraId].status.system.FullReloadWaitingAndClearFlag();
    }
    
    public bool NewSystemUpdateWaitingAndClearFlag()
    {
      bool update = false;
      // Check all boxes to clear the update flag, i.s.o. exiting on the first hit
      foreach(VeraBox box in boxes)
      {
        update |= box.status.system.NewScreenUpdateWaitingAndClearFlag();
      }
      return update;
    }
    
    public bool NewSystemUpdateWaitingAndClearFlag(int veraId)
    {
      if (veraId == ALL)
      {
        return NewSystemUpdateWaitingAndClearFlag();
      }
      return boxes[veraId].status.system.NewScreenUpdateWaitingAndClearFlag();
    }
    
    
    public List<DeviceGeneric> devices
    {
      get {
        if (numOfBoxes == 1)
        {
          return boxes[0].devices;
        }
        List<DeviceGeneric> list = new List<DeviceGeneric>();
        for (int i = 0; i < numOfBoxes; i++)
        {
          foreach(DeviceGeneric device in boxes[i].devices)
          {
            list.Add(device);
          }
        }
        return list;
      }
    }
    
    public List<DeviceGeneric> GetSortedDevices(int boxnr, VeraSortStyle sortmode)
    {
      List<DeviceGeneric> devlist = new List<DeviceGeneric>();
      switch (sortmode)
      {
        case VeraSortStyle.NO:
        case VeraSortStyle.ROOMS_ONLY_ASORT:
        case VeraSortStyle.ROOMS_ONLY_DSORT:
        default:
          return (boxnr == ALL ? _instance.devices : _instance.boxes[boxnr].devices);

        case VeraSortStyle.GROUP_BOXES_ASORT:
        case VeraSortStyle.GROUP_BOXES_DSORT:
          devlist.AddRange(boxnr == ALL ? _instance.devices : _instance.boxes[boxnr].devices);
          devlist.Sort(new DeviceComparer());
          if (sortmode ==  VeraSortStyle.GROUP_BOXES_DSORT)
          {
            devlist.Reverse();
          }
          return devlist;
      }
    }
    
    public List<Room> rooms
    {
      get {
        if (numOfBoxes == 1)
        {
          return boxes[0].rooms;
        }
        List<Room> list = new List<Room>();
        for (int i = 0; i < numOfBoxes; i++)
        {
          foreach(Room room in boxes[i].rooms)
          {
            list.Add(room);
          }
        }
        return list;
      }
    }
    
    public List<Room> GetSortedRooms(int boxnr, VeraSortStyle sortmode)
    {
      switch (sortmode)
      {
        case VeraSortStyle.NO:
          return (boxnr == ALL ? _instance.rooms : _instance.boxes[boxnr].rooms);
          
        case VeraSortStyle.ROOMS_ONLY_ASORT:
        case VeraSortStyle.ROOMS_ONLY_DSORT:
        case VeraSortStyle.GROUP_BOXES_ASORT:
        case VeraSortStyle.GROUP_BOXES_DSORT:
          List<Room> roomlist = new List<Room>();
          roomlist.AddRange(boxnr == ALL ? _instance.rooms : _instance.boxes[boxnr].rooms);
          roomlist.Sort(new RoomComparer());
          if (sortmode ==  VeraSortStyle.ROOMS_ONLY_DSORT || sortmode == VeraSortStyle.GROUP_BOXES_DSORT)
          {
            roomlist.Reverse();
          }
          return roomlist;
      }
      return (boxnr == ALL ? _instance.rooms : _instance.boxes[boxnr].rooms);
    }
    
    public List<Section> sections
    {
      get {
        if (numOfBoxes == 1)
        {
          return boxes[0].sections;
        }
        List<Section> list = new List<Section>();
        for (int i = 0; i < numOfBoxes; i++)
        {
          foreach(Section section in boxes[i].sections)
          {
            list.Add(section);
          }
        }
        return list;
      }
    }
        
    public List<Section> GetSections(int boxnr)
    {
      if (boxnr == ALL)
      {
        return sections;
      }
      return _instance.boxes[boxnr].sections;
    }

    public List<Scene> scenes
    {
      get {
        if (numOfBoxes == 1)
        {
          return boxes[0].scenes;
        }
        
        List<Scene> list = new List<Scene>();
        for (int i = 0; i < numOfBoxes; i++)
        {
          foreach(Scene scene in boxes[i].scenes)
          {
            list.Add(scene);
          }
        }
        return list;
      }
    }
      
    public List<Scene> GetSortedScenes(int boxnr, VeraSortStyle sortmode)
    {
      List<Scene> scenelist = new List<Scene>();
      switch (sortmode)
      {
        case VeraSortStyle.NO:
        case VeraSortStyle.ROOMS_ONLY_ASORT:
        case VeraSortStyle.ROOMS_ONLY_DSORT:
        default:
          return (boxnr == ALL ? _instance.scenes : _instance.boxes[boxnr].scenes);
          
        case VeraSortStyle.GROUP_BOXES_ASORT:
        case VeraSortStyle.GROUP_BOXES_DSORT:
          scenelist.AddRange((boxnr == ALL ? _instance.scenes : _instance.boxes[boxnr].scenes));
          scenelist.Sort(new SceneComparer());
          if (sortmode ==  VeraSortStyle.GROUP_BOXES_DSORT)
          {
            scenelist.Reverse();
          }
          return scenelist;
      }
    }
    
    
    public List<DevCategories> categories
    {
      get {
        if (numOfBoxes == 1)
        {
          return boxes[0].categories;
        }
        
        List<DevCategories> list = new List<DevCategories>();
        for (int i = 0; i < numOfBoxes; i++)
        {
          foreach(DevCategories cat in boxes[i].categories)
          {
            bool found = false;
            foreach(DevCategories c in list)
            {
              if (c.id == cat.id)
              {
                found = true;
                break;
              }
            }
            if (!found)
            {
              list.Add(cat);
            }
          }
        }
        return list;
      }
    }
    
    public class SceneComparer: IComparer<Scene>
    {
      public int Compare(Scene x, Scene y)
      {
        if (x == null)
        {
          // If x is null and y is null, they're equal.
          // If x is null and y is not null, y is greater.
          return (y == null ? 0 : -1);
        }
        else
        {
          // If x is not null ... and y is null, x is greater.
          return (y == null ? 1 : x.name.CompareTo(y.name));
        }
      }
    }
    
    public class DeviceComparer: IComparer<DeviceGeneric>
    {
      public int Compare(DeviceGeneric x, DeviceGeneric y)
      {
        if (x == null)
        {
          // If x is null and y is null, they're equal.
          // If x is null and y is not null, y is greater.
          return (y == null ? 0 : -1);
        }
        else
        {
          // If x is not null ... and y is null, x is greater.
          return (y == null ? 1 : x.name.CompareTo(y.name));
        }
      }
    }
    
    public class RoomComparer: IComparer<Room>
    {
      public int Compare(Room x, Room y)
      {
        if (x == null)
        {
          // If x is null and y is null, they're equal.
          // If x is null and y is not null, y is greater.
          return (y == null ? 0 : -1);
        }
        else
        {
          // If x is not null ... and y is null, x is greater.
          return (y == null ? 1 : x.name.CompareTo(y.name));
        }
      }
    }
  }
}
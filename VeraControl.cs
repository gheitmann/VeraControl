/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 21-12-2011
 * Time: 21:20
 * 
 * Copyright: 2012 GPL - Bart Eversdijk
 * MediaPort plugin - MicasaVerde (TM) Vera Controller
 * E-mail: bart@eversdijk.com
 * 
 * icons where downloaded from: http://www.iconarchive.com/
 */
using System;
using System.Threading;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using MediaPortal;
using MediaPortal.Util;
using MediaPortal.GUI.Library;
using MediaPortal.Configuration;
using MediaPortal.GUI;
using MediaPortal.Dialogs;
using VeraControl.Properties;
using MediaPortal.Player;
using MediaPortal.GUI.VeraSetupForm;
using Action = MediaPortal.GUI.Library.Action;
using Player = MediaPortal.Player.g_Player;
using MediaType = MediaPortal.Player.g_Player.MediaType;
using System.Windows;

using MediaPortal.Common.Utils;
[assembly: CompatibleVersion("1.3.100.0","1.1.6.27644")]
[assembly: UsesSubsystem("MP.SkinEngine")]
[assembly: UsesSubsystem("MP.Config")]

namespace VeraControl
{
  public enum Actiontrigger
  {
    MUSIC_START_PLAYING = 0,
    MUSIC_PAUSED,
    MUSIC_PAUSE_RESUMED,
    MUSIC_STOPPED,
    
    VIDEO_START_PLAYING,
    VIDEO_PAUSED,
    VIDEO_PAUSE_RESUMED,
    VIDEO_STOPPED,
    
    TV_START_PLAYING,
    TV_PAUSED,
    TV_PAUSE_RESUMED,
    TV_STOPPED,
    
    RECORDING_START_PLAYING,
    RECORDING_PAUSED,
    RECORDING_PAUSE_RESUMED,
    RECORDING_STOPPED,
    
    RADIO_START_PLAYING,
    RADIO_PAUSED,
    RADIO_PAUSE_RESUMED,
    RADIO_STOPPED,
    
    UNKNOWN_START_PLAYING,
    UNKNOWN_PAUSED,
    UNKNOWN_PAUSE_RESUMED,
    UNKNOWN_STOPPED,
    
    MP_START_UP,
    MP_SHUTDOWN,
    MP_EXIT,
    
    NUMKEY_0,
    NUMKEY_1,
    NUMKEY_2,
    NUMKEY_3,
    NUMKEY_4,
    NUMKEY_5,
    NUMKEY_6,
    NUMKEY_7,
    NUMKEY_8,
    NUMKEY_9,
        
    LAST_ACTIONTRIGGER
  };
  
  
  /// <summary>
  /// Description of VeraControl.
  /// </summary>
  public class VeraControl : GUIInternalWindow, ISetupForm
  {
    [SkinControlAttribute(10)]  protected GUILabelControl         _title                  = null;
    [SkinControl(20)]           protected GUISpinButton           _sectionList            = null;
    [SkinControl(40)]           protected GUIListControl          _leftList               = null;
    [SkinControl(41)]           protected GUICoverFlow            _flowList               = null;
    [SkinControl(50)]           protected GUIListControl          _rightList              = null;
    
    [SkinControl(30)]           protected GUIImage                _systemStatusImage      = null;
    [SkinControlAttribute(31)]  protected GUILabelControl         _systemStatusText       = null;
    [SkinControl(32)]           protected GUIImage                _deviceStatusImage      = null;
    [SkinControlAttribute(33)]  protected GUILabelControl         _deviceStatusText       = null;
    
    [SkinControl(500)]          protected GUIButtonControl        _actionVeraSelectButton = null;
    [SkinControl(501)]          protected GUICheckButton          _actionTriggerButton    = null;
    [SkinControl(502)]          protected GUIButtonControl        _actionSceneEditButton  = null;
    [SkinControl(503)]          protected GUIButtonControl        _actionFilterButton     = null;
    [SkinControl(504)]          protected GUIButtonControl        _actionSortButton       = null;
    [SkinControl(505)]          protected GUICheckButton          _actionAutoRoomButton   = null;
    [SkinControl(506)]          protected GUIButtonControl        _actionViewButton       = null;
    
    
    const   int                 ALL                   = Int32.MaxValue;
    const   long                NO_SCENE_SELECTED     = long.MaxValue;
    
    private int                 _pluginID             = 1972;
    private VeraCommunication   _vera                 = VeraCommunication.Instance;
    
    private int                 _selectedCategory     = ALL;
    private int                 _selectedBox          = ALL;
    private int                 _selectedRoom         = ALL;
    private int                 _selectedSection      = ALL;
    public  Actiontrigger       _lastAction           = Actiontrigger.LAST_ACTIONTRIGGER;
    private VeraHelper          _helper               = new VeraHelper();
    private int                 _lastSelectedItemId   = 0;
    private long                _lastSystemStatusChg  = 0;
    private int                 _lastSystemStatusId   = 0;
    
	private int					_directSceneState	  = 0; // 1 = 1 star = pressed, 2 = 2 stars pressen '0' - '9' num key pressen --> waiting for # to confirm  
    public  bool                _enableSceneTrigger   = false;
    private bool                _autoSelectRoom       = true;
    private bool                _viewPerCategory      = false;
    private bool                _viewListStyle        = true;
    private bool                _devicesFlow          = false;
    private VeraSortStyle       _selectedSortOption   = VeraSortStyle.NO;
    private VeraFilterStyle     _selectedFilterOption = VeraFilterStyle.NONE;
    
    private bool         []     _lastUpdateFailed     = new bool[100];
    private string              _titleTxt             = "Selected: ";
    
    private SortItem []         _sortOptions          = new SortItem [] {
      new SortItem(VeraSortStyle.NO,                  "No Sorting, keep Vera's sorting", "No"),
      new SortItem(VeraSortStyle.ROOMS_ONLY_ASORT ,   "Sort rooms only (ascending)", "Rooms (A)"),
      new SortItem(VeraSortStyle.ROOMS_ONLY_DSORT ,   "Sort rooms only (descending)", "Rooms (D)"),
      new SortItem(VeraSortStyle.GROUP_BOXES_ASORT,   "Sort all (ascending)", "All (A)"),
      new SortItem(VeraSortStyle.GROUP_BOXES_DSORT,   "Sort all (descending)","All (D)")
    };
    
    private FilterItem []        _filterOptions       = new FilterItem [] {
      new FilterItem(VeraFilterStyle.NONE,               "No filtering show all devices", "None"),
      new FilterItem(VeraFilterStyle.UNKNOWN_DEVICES,    "Filter 'Unknown' devices (cat 0)",  "Unkown"),
      new FilterItem(VeraFilterStyle.GENERIC_DEVICES,    "Filter also 'Generic' devices (cat 0,1,11,12)", "Generic"),
      new FilterItem(VeraFilterStyle.REMOTE_DEVICES ,    "Filter also 'Remote' devices (cat 0,1,10,11,12,13,15,19,20)", "Remote"),
      new FilterItem(VeraFilterStyle.SCENE_CONTROLLERS,  "Filter also 'Scene controllers' (cat 0,1,10,11,12,13,14,15,19,20)", "Scene"),
      new FilterItem(VeraFilterStyle.CONTROLABLE_ONLY,   "Show controlable devices only (cat 2,3,4,5,6,7,8)", "!Controlable")
    };
    
    public VeraControl()
    {
      // TODO: remove this sleep
      // Thread.Sleep(5000);
    }

    #region ISetupForm Members

    public override string GetModuleName()
    {
      return "Vera Controller";
    }

    // Returns the name of the plugin which is shown in the plugin menu
    public string PluginName()
    {
      return "Vera Controller";
    }

    // Returns the description of the plugin is shown in the plugin menu
    public string Description()
    {
      return "Micasa Verde Vera controller, let Media Portal control your Z-wave devices";
    }

    // Returns the author of the plugin which is shown in the plugin menu
    public string Author()
    {
      return "Bart Eversdijk";
    }

    // show the setup dialog
    public void ShowPlugin()
    {
      VeraSetupForm verasetup = new VeraSetupForm();
      verasetup.ShowDialog();
    }

    // Indicates whether plugin can be enabled/disabled
    public bool CanEnable()
    {
      return true;
    }

    // Get Windows-ID
    public int GetWindowId()
    {
      // WindowID of windowplugin belonging to this setup
      // enter your own unique code
      return _pluginID;
    }

    // Indicates if plugin is enabled by default;
    public bool DefaultEnabled()
    {
      return true;
    }

    // indicates if a plugin has it's own setup screen
    public bool HasSetup()
    {
      return true;
    }

    /// <summary>
    /// If the plugin should have it's own button on the main menu of Mediaportal then it
    /// should return true to this method, otherwise if it should not be on home
    /// it should return false
    /// </summary>
    /// <param name="strButtonText">text the button should have</param>
    /// <param name="strButtonImage">image for the button, or empty for default</param>
    /// <param name="strButtonImageFocus">image for the button, or empty for default</param>
    /// <param name="strPictureImage">subpicture for the button or empty for none</param>
    /// <returns>true : plugin needs it's own button on home
    /// false : plugin does not need it's own button on home</returns>

    public bool GetHome(out string strButtonText, out string strButtonImage,  out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText       = PluginName();
      strButtonImage      = "hover_remote.png";
      strButtonImageFocus = "hover_remote.png";
      strPictureImage     = "hover_remote.png";
      return true;
    }

    // With GetID it will be an window-plugin / otherwise a process-plugin
    // Enter the id number here again
    public override int GetID
    {
      get { return _pluginID; }
    }

    #endregion

    public override bool Init()
    {
      _selectedRoom    = ALL;
      _selectedSection = ALL;
      

      using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.MPSettings())
      {
        _enableSceneTrigger   = xmlreader.GetValueAsBool("veracontroller", "enableSceneTrigger", false);
        _autoSelectRoom       = xmlreader.GetValueAsBool("veracontroller", "AutoSelectRoom",     true);
        _selectedSortOption   = (VeraSortStyle)  xmlreader.GetValueAsInt("veracontroller",       "Sort",    0);
        _selectedFilterOption = (VeraFilterStyle)xmlreader.GetValueAsInt("veracontroller",       "Filter",  0);
        _viewPerCategory      = xmlreader.GetValueAsBool("veracontroller", "ViewMode",           false);
        _viewListStyle        = xmlreader.GetValueAsBool("veracontroller", "ViewList",           true);
      }
      
      GUIWindowManager.OnNewAction += new OnActionHandler(OnNewAction);
      
      Player.PlayBackEnded   += new Player.EndedHandler(g_Player_PlayBackEnded);
      Player.PlayBackStarted += new Player.StartedHandler(g_Player_PlayBackStarted);
      Player.PlayBackStopped += new Player.StoppedHandler(g_Player_PlayBackStopped);
      
      // Handle MP start-up trigger - do this is a different Thread to not block MP-start up
      new Thread( () => {
                   _vera.UpdateStatusOfAllBoxes();
                   
                   // Run startup trigger if the first update off all boxes is completed
                   if (_enableSceneTrigger)
                   {
                     while (_vera.IsABoxPendingUnpdate())
                     {
                       Thread.Sleep(1000);
                     }
                     HandleActionTriggers(Actiontrigger.MP_START_UP);
                   }
                 }).Start();
      
      return Load(GUIGraphicsContext.Skin+@"\VeraControl.xml");
    }

    protected override void OnClicked(int controlId, GUIControl control, Action.ActionType actionType)
    {
      if (control == _rightList)
        OnRightlistCrtl(actionType);
      
      if (control == _leftList)
        OnLeftlistCrtl();

      if (control == _flowList)
      {
        if (_devicesFlow)
          OnRightlistCrtl(actionType);
        else
          OnLeftlistCrtl();
      }
      if (control == _sectionList)
        OnSectionList((GUISpinButton)control);
      
      // Action Menu
      if (control == _actionSceneEditButton)
        OnActionSceneEditButton((GUIButtonControl)control);
      
      if (control == _actionTriggerButton)
        OnActionTrigger((GUICheckButton)control);
      
      if(control == _actionVeraSelectButton)
      {
        if (_vera.numOfBoxes > 1)
        {
          OnActionSelectBoxButton((GUIButtonControl)control);
        }
      }
      
      if (control == _actionFilterButton)
        OnActionFilterButton((GUIButtonControl)control);
      
      if (control == _actionSortButton)
        OnActionSortButton((GUIButtonControl)control);
      
      if (control == _actionAutoRoomButton)
        OnActionAutoRoomButton((GUICheckButton)control);
      
      if (control == _actionViewButton)
        OnActionViewButton((GUIButtonControl)control);
      
      
      base.OnClicked (controlId, control, actionType);
    }
    
    #region Action Trigger Detection
    private void OnNewAction(Action action)
    {
      switch(action.wID)
      { // This switch is for debug purposes (set breakpoint on next switch to debug Actions add ignore mouse/key actions)
        case Action.ActionType.ACTION_MOUSE_CLICK:
        case Action.ActionType.ACTION_MOUSE_DOUBLECLICK:
        case Action.ActionType.ACTION_MOUSE_MOVE:
          return;
      }
      
      
      switch(action.wID)
      { 
      	
      	default:
      		break;
      }
      
      // Handle global action responders first (Scene triggers need to be handled also when we are not visible)
      switch(action.wID)
      {
        case Action.ActionType.ACTION_PAUSE:
          if (Player.Paused || Player.Playing) {
            if (Player.IsMusic) {
              HandleActionTriggers(Player.Paused ? Actiontrigger.MUSIC_PAUSED : Actiontrigger.MUSIC_PAUSE_RESUMED);
            } else if (Player.IsRadio) {
              HandleActionTriggers(Player.Paused ? Actiontrigger.RADIO_PAUSED : Actiontrigger.RADIO_PAUSE_RESUMED);
            } else if (Player.IsTVRecording) {
              HandleActionTriggers(Player.Paused ? Actiontrigger.RECORDING_PAUSED : Actiontrigger.RECORDING_PAUSE_RESUMED);
            } else if (Player.IsTV || Player.IsTimeShifting) {
              HandleActionTriggers(Player.Paused ? Actiontrigger.TV_PAUSED : Actiontrigger.TV_PAUSE_RESUMED);
            } else if (Player.IsVideo ) {
              HandleActionTriggers(Player.Paused ? Actiontrigger.VIDEO_PAUSED : Actiontrigger.VIDEO_PAUSE_RESUMED);
            } else {
              HandleActionTriggers(Player.Paused ? Actiontrigger.UNKNOWN_PAUSED : Actiontrigger.UNKNOWN_PAUSE_RESUMED);
            }
          }
          break;

        // Handle play button in pause mode
        case Action.ActionType.ACTION_PLAY:
        case Action.ActionType.ACTION_MUSIC_PLAY:  
          if (Player.IsMusic && _lastAction == Actiontrigger.MUSIC_PAUSED) {
            HandleActionTriggers(Actiontrigger.MUSIC_PAUSE_RESUMED);
          } else if (Player.IsRadio && _lastAction == Actiontrigger.RADIO_PAUSED) {
            HandleActionTriggers(Actiontrigger.RADIO_PAUSE_RESUMED);
          } else if (Player.IsTVRecording && _lastAction == Actiontrigger.RECORDING_PAUSED) {
            HandleActionTriggers(Actiontrigger.RECORDING_PAUSE_RESUMED);
          } else if ((Player.IsTV || Player.IsTimeShifting) && _lastAction == Actiontrigger.TV_PAUSED) {
            HandleActionTriggers(Actiontrigger.TV_PAUSE_RESUMED);
          } else if (Player.IsVideo  && _lastAction == Actiontrigger.VIDEO_PAUSED) {
            HandleActionTriggers(Actiontrigger.VIDEO_PAUSE_RESUMED);
          } else {
            if (_lastAction == Actiontrigger.UNKNOWN_PAUSED)
              HandleActionTriggers(Actiontrigger.UNKNOWN_PAUSE_RESUMED);
          }
          break;
          
        case Action.ActionType.ACTION_EXIT:
          HandleActionTriggers(Actiontrigger.MP_EXIT);
          break;

        case Action.ActionType.ACTION_HIBERNATE:
        case Action.ActionType.ACTION_POWER_OFF:
        case Action.ActionType.ACTION_REBOOT:
        case Action.ActionType.ACTION_SHUTDOWN:
        case Action.ActionType.ACTION_SUSPEND:
          HandleActionTriggers(Actiontrigger.MP_SHUTDOWN);
          break;
          
        // This case is for handling direct scene request  **<num>#	
        case Action.ActionType.ACTION_KEY_PRESSED:
      		// 1 = 1 star = pressed, 2 = 2 stars pressed, '0' - '9' num key pressed --> waiting for # to confirm  
      		if (action.m_key.KeyChar == '*' && _directSceneState <= 1)
      		{
      			this._directSceneState++;
      			      			
      			// TODO: prevent key-pressed action from begin handled further by MP
      			break;
      		}
      		
      		if (_directSceneState == 2 && action.m_key.KeyChar >= '0' && action.m_key.KeyChar <= '9')
      		{
      			// Store selected scene key number
      			this._directSceneState = action.m_key.KeyChar;
      			
      			// TODO: prevent key-pressed action from begin handled further by MP
      			break;
      		}
      		
      		if (_directSceneState >= '0' && _directSceneState <= '9' && action.m_key.KeyChar == '#')
      		{
      			#region Yes we have a go for Scene execution!
      			Log.Info("Action Key pressed run scene for key: " + this._directSceneState);	
      			switch (this._directSceneState)
      			{
		            case '0':
		              HandleActionTriggers(Actiontrigger.NUMKEY_0);
		              break;
		            
		            case '1':
		              HandleActionTriggers(Actiontrigger.NUMKEY_1);
		              break;
		            
		            case '2':
		              HandleActionTriggers(Actiontrigger.NUMKEY_2);
		              break;
		            
		            case '3':
		              HandleActionTriggers(Actiontrigger.NUMKEY_3);
		              break;
		            
		            case '4':
		              HandleActionTriggers(Actiontrigger.NUMKEY_4);
		              break;
		
		            case '5':
		              HandleActionTriggers(Actiontrigger.NUMKEY_5);
		              break;
		            
		            case '6':
		              HandleActionTriggers(Actiontrigger.NUMKEY_6);
		              break;
		            
		            case '7':
		              HandleActionTriggers(Actiontrigger.NUMKEY_7);
		              break;
		            
		            case '8':
		              HandleActionTriggers(Actiontrigger.NUMKEY_8);
		              break;
		            
		            case '9':
		              HandleActionTriggers(Actiontrigger.NUMKEY_9);
		             break;
      			}
      			#endregion
      			// TODO: prevent key-pressed action from begin handled further by MP
      		}
      		
      		// Reset direct scene state
      		_directSceneState = 0;
      		break;  
          
          // Resume ? how to determine (Plug in init?)
        default:
          break;
      }
      
      
      // Now handle 'local' actions (only respond when Vera Controller is visible)
      if (GUIWindowManager.ActiveWindow == GetWindowId())
      {
        switch(action.wID)
        {
          case Action.ActionType.ACTION_PREVIOUS_MENU:
            break;
            
          case Action.ActionType.ACTION_MOUSE_MOVE:
            break;
            
   		  // Handle menu info key            
          case Action.ActionType.ACTION_CONTEXT_MENU:
          case Action.ActionType.ACTION_SHOW_INFO:
            ShowInfoDialog();
            break;
            
          default:
            break;
        }
      }
    }
    
    private void g_Player_PlayBackEnded(Player.MediaType media,  string filename)
    {
      g_Player_PlayBackStopped(media, 0, filename);
    }
    
    private void g_Player_PlayBackStopped(Player.MediaType media, int stoptime, string filename)
    {
      switch(media)
      {
        case Player.MediaType.Music:
          HandleActionTriggers(Actiontrigger.MUSIC_STOPPED);
          break;
        case Player.MediaType.Radio:
          HandleActionTriggers(Actiontrigger.RADIO_STOPPED);
          break;
        case Player.MediaType.Recording:
          HandleActionTriggers(Actiontrigger.RECORDING_STOPPED);
          break;
        case Player.MediaType.TV:
          HandleActionTriggers(Actiontrigger.TV_STOPPED);
          break;
        case Player.MediaType.Video:
          HandleActionTriggers(Actiontrigger.VIDEO_STOPPED);
          break;
        case Player.MediaType.Unknown:
        default:
          HandleActionTriggers(Actiontrigger.UNKNOWN_STOPPED);
          break;
      }
    }
    
    private void g_Player_PlayBackStarted(Player.MediaType media, string filename)
    {
      switch(media)
      {
        case Player.MediaType.Music:
          if (_lastAction == Actiontrigger.MUSIC_PAUSED) {
            HandleActionTriggers(Actiontrigger.MUSIC_PAUSE_RESUMED);
          } else if (_lastAction != Actiontrigger.MUSIC_PAUSE_RESUMED) {
            TriggerStopPlayingMedia(Actiontrigger.MUSIC_START_PLAYING);
            HandleActionTriggers(Actiontrigger.MUSIC_START_PLAYING);
          }
          break;
        case Player.MediaType.Radio:
          if (_lastAction == Actiontrigger.RADIO_PAUSED) {
            HandleActionTriggers(Actiontrigger.RADIO_PAUSE_RESUMED);
          } else if (_lastAction != Actiontrigger.RADIO_PAUSE_RESUMED) {
            TriggerStopPlayingMedia(Actiontrigger.RADIO_START_PLAYING);
            HandleActionTriggers(Actiontrigger.RADIO_START_PLAYING);
          }
          break;
        case Player.MediaType.Recording:
          if (_lastAction == Actiontrigger.RECORDING_PAUSED) {
            HandleActionTriggers(Actiontrigger.RECORDING_PAUSE_RESUMED);
          } else if (_lastAction != Actiontrigger.RECORDING_PAUSE_RESUMED) {
            TriggerStopPlayingMedia(Actiontrigger.RECORDING_START_PLAYING);
            HandleActionTriggers(Actiontrigger.RECORDING_START_PLAYING);
          }
          break;
        case Player.MediaType.TV:
          if (_lastAction == Actiontrigger.TV_PAUSED) {
            HandleActionTriggers(Actiontrigger.TV_PAUSE_RESUMED);
          } else if (_lastAction != Actiontrigger.TV_PAUSE_RESUMED) {
            TriggerStopPlayingMedia(Actiontrigger.TV_START_PLAYING);
            HandleActionTriggers(Actiontrigger.TV_START_PLAYING);
          }
          break;
        case Player.MediaType.Video:
          if (_lastAction == Actiontrigger.VIDEO_PAUSED) {
            HandleActionTriggers(Actiontrigger.VIDEO_PAUSE_RESUMED);
          } else if (_lastAction != Actiontrigger.VIDEO_PAUSE_RESUMED) {
            TriggerStopPlayingMedia(Actiontrigger.TV_START_PLAYING);
            HandleActionTriggers(Actiontrigger.VIDEO_START_PLAYING);
          }
          break;
        case Player.MediaType.Unknown:
        default:
          if (_lastAction == Actiontrigger.UNKNOWN_PAUSED) {
            HandleActionTriggers(Actiontrigger.UNKNOWN_PAUSE_RESUMED);
          } else if (_lastAction != Actiontrigger.UNKNOWN_PAUSE_RESUMED) {
            TriggerStopPlayingMedia(Actiontrigger.UNKNOWN_START_PLAYING);
            HandleActionTriggers(Actiontrigger.UNKNOWN_START_PLAYING);
          }
          break;
      }
    }
    
    private void TriggerStopPlayingMedia(Actiontrigger newAction)
    {
      switch(_lastAction)
      {
        case Actiontrigger.MUSIC_START_PLAYING:
        case Actiontrigger.MUSIC_PAUSED:
        case Actiontrigger.MUSIC_PAUSE_RESUMED:
          if (newAction != Actiontrigger.MUSIC_START_PLAYING) {
            HandleActionTriggers(Actiontrigger.MUSIC_STOPPED);
          }
          break;
        case Actiontrigger.RADIO_START_PLAYING:
        case Actiontrigger.RADIO_PAUSED:
        case Actiontrigger.RADIO_PAUSE_RESUMED:
          if (newAction != Actiontrigger.RADIO_START_PLAYING) {
            HandleActionTriggers(Actiontrigger.RADIO_STOPPED);
          }
          break;
        case Actiontrigger.RECORDING_START_PLAYING:
        case Actiontrigger.RECORDING_PAUSED:
        case Actiontrigger.RECORDING_PAUSE_RESUMED:
          if (newAction != Actiontrigger.RECORDING_START_PLAYING) {
            HandleActionTriggers(Actiontrigger.RECORDING_STOPPED);
          }
          break;
        case Actiontrigger.TV_START_PLAYING:
        case Actiontrigger.TV_PAUSED:
        case Actiontrigger.TV_PAUSE_RESUMED:
          if (newAction != Actiontrigger.TV_START_PLAYING) {
            HandleActionTriggers(Actiontrigger.TV_STOPPED);
          }
          break;
        case Actiontrigger.VIDEO_START_PLAYING:
        case Actiontrigger.VIDEO_PAUSED:
        case Actiontrigger.VIDEO_PAUSE_RESUMED:
          if (newAction != Actiontrigger.VIDEO_START_PLAYING) {
            HandleActionTriggers(Actiontrigger.VIDEO_STOPPED);
          }
          break;
        case Actiontrigger.UNKNOWN_START_PLAYING:
        case Actiontrigger.UNKNOWN_PAUSED:
        case Actiontrigger.UNKNOWN_PAUSE_RESUMED:
          if (newAction != Actiontrigger.UNKNOWN_START_PLAYING) {
            HandleActionTriggers(Actiontrigger.UNKNOWN_STOPPED);
          }
          break;
      }
    }
    #endregion
    
    public void HandleActionTriggers(Actiontrigger action)
    {
      /*
       * Action handler:
       *  - start up -->  plugin init
       *  - shut down/hibernate --> Action: ACTION_SHUTDOWN
       *  - resume from hibernate ???
       *  - quit                  --> Action:  ACTION_EXIT
       * 
       * Music + Video + Radio + Recording + TV + Unknown
       *  - play   --> PLayer_started && media
       *  - pause  --> Action == Action.ActionType.ACTION_PAUSE && g_Player.Paused
       *  - stop   --> PLayer_started && media
       */
      
      if (_lastAction == action  || !_enableSceneTrigger)
      {
        // Never send the same action twice... || check if scene trigger is enabled
        return;
      }
      //Store last action - never send the same action twice...
      _lastAction = action;

      if ((_vera.actionTriggerTable[(int)action] > 0) && (_vera.actionTriggerTable[(int)action] < NO_SCENE_SELECTED))
      {
        Scene scene = _vera.GetSceneByConfigProofId(_vera.actionTriggerTable[(int)action]);
        if (scene.id > 0)
        {
          scene.Run();
        }
      }
    }
    
    public override void Render(float timePassed)
    {
      for (int veraid = 0; veraid < _vera.numOfBoxes; veraid++)
      {
        // Give a message to the user a update failed
        if (_vera.boxes[veraid].lastUpdateFailed)
        {
          if (!_lastUpdateFailed[veraid])
          {
            // If first time error try the fall back address
            if (_vera.boxes[veraid].inFallback)
            { // Show message only once!
              if (_vera.boxes[veraid].status.system.dataversion == "0")
              {   // Give message dialog on never connected...
                Thread noConnectionThread = new Thread((object myid) => { NoConnection((int)myid); });
                noConnectionThread.IsBackground = true;
                noConnectionThread.Start(veraid);
              } else {
                // Give an error message on screen
                _vera.boxes[veraid].status.system.ReportConnectionError(_vera.boxes[veraid].lastUpdateError);
              }
              _lastUpdateFailed[veraid] = true;
            }
            else
            {
              _vera.boxes[veraid].inFallback = true;
            }
          }
          else
          { // toogle between orginal address and fall back address
            _vera.boxes[veraid].inFallback = (_vera.boxes[veraid].inFallback == false);
          }
        }
        else
        {   // Reset failed flag again
          _lastUpdateFailed[veraid] = false;
        }
        
        // vera will only update when realy required
        _vera.boxes[veraid].UpdateCurrentStatus();
      }
      RefreshNow();
      
      // Auto update right side list (only valid when we see lists)
      if (_autoSelectRoom && _viewListStyle)
      {
        if ((!_viewPerCategory && _selectedRoom     != _leftList.SelectedListItem.ItemId) ||
            ( _viewPerCategory && _selectedCategory != _leftList.SelectedListItem.ItemId) )
        {
          OnLeftlistCrtl();
        }
      }
      base.Render(timePassed);
    }

    public List<GUIListItem> GetListItems()
    {
      if (_viewListStyle)
      {
        return _rightList.ListItems;
      }
      if (!_devicesFlow)
      {
        // No devices return empty list
        return new List<GUIListItem>();
      }
      
      List<GUIListItem> list = new List<GUIListItem>();
      for (int i = 0; i < _flowList.Count; i++)
      {
        list.Add(_flowList.GetCard(i));
      }
      return list;
    }
    
    public void RefreshNow()
    {
      int selectedItem  = 0;
      if ((_viewListStyle && _rightList.SelectedListItem != null) || (!_viewListStyle && _devicesFlow && _flowList.SelectedListItem != null))
      { // Prevent Eception in case we have an empty room
        selectedItem  = (_viewListStyle ? _rightList.SelectedListItem.ItemId : _flowList.SelectedListItem.ItemId);
      }
      else if (_lastSelectedItemId != 0)
      {
        // Clear message if we have an empty list for the first time
        SetDeviceStatus(DevState.NONE, "");
      }
      bool newSelectedItem = (selectedItem != _lastSelectedItemId) && (selectedItem != 0);
      _lastSelectedItemId  = selectedItem;
      
      if (_vera.NewScreenUpdateWaitingAndClearFlag() || newSelectedItem)
      {
        // if full reload has been found rebuild lists
        if (_vera.FullReloadWaitingAndClearFlag() ) 
        {
          FillLists(false);
        }
        else
        {
          // update device status
          foreach (GUIListItem item in GetListItems())
          {
            if (item.ItemId != ALL)
            {
              if (item.ItemId > 0)
              { // ItemId > 0 so we have a device
                DeviceGeneric dev = _vera.GetDeviceById(item.ItemId);
                if (dev.NewScreenUpdateWaitingAndClearFlag() || (newSelectedItem && _lastSelectedItemId == item.ItemId))
                {
                  FillinDeviceInfo(item, dev);
                }
              }
              else
              { // ItemId < 0 so we have a scene
                Scene scene = _vera.GetSceneById((item.ItemId * -1));
                if (scene.NewScreenUpdateWaitingAndClearFlag()  || (newSelectedItem && _lastSelectedItemId == item.ItemId))
                {
                  FillinSceneInfo(item, scene);
                }
              }
            }
          }
        }
        
        // Allways update system status (if multiple statuses are actice they need to scroll)
        SetSystemStatus();
      }
    }
    
    protected override void OnPageLoad()
    {
      if (_vera.numOfBoxes <= 1 ) { _selectedBox = ALL; }
      _actionVeraSelectButton.Label = "Box: " + (_selectedBox == ALL ? "All Veras" : _vera.boxes[_selectedBox].name);
      
      if (_selectedSection == 0)  { _selectedSection = ALL; }
      
      FillLists(true);
      
      // Disable Page control (for left list)
      _leftList.SetPageControlVisible( false );
      
      // Set Action toggle buttons
      _actionTriggerButton.Selected  = _enableSceneTrigger;
      _actionAutoRoomButton.Selected = _autoSelectRoom;
      _actionSortButton.Label        = "Sort: "   + _sortOptions[(int)_selectedSortOption].shorttext;
      _actionFilterButton.Label      = "Filter: " + _filterOptions[(int)_selectedFilterOption].shorttext;
      _actionViewButton.Label        = "View: "   + (_viewPerCategory ? "Category" : "Room") + (_viewListStyle ? " (list)" : " (flow)");
      
      // Set selected box information - get availabiliy information here (not earlier, on init() not all boxes did have the change to response)
      using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.MPSettings())
      {
        int box      = xmlreader.GetValueAsInt("veracontroller", "SelectedBox",     ALL);
        _selectedBox = ALL;
        if (_vera.numOfBoxes > 1)
        {
          // Try to find the selected box, if not found all boxes will be shown
          for (int i = 0; i < _vera.numOfBoxes; i++)
          {
            if (_vera.boxes[i].status.system.serialno == box)
            {
              _selectedBox = _vera.boxes[i].myId;
              break;
            }
          }
        }
        _actionVeraSelectButton.Label = "Box: " + (_selectedBox == ALL ? "All Veras" : _vera.boxes[_selectedBox].name);
      }
      
      SetSystemStatus();
      RefreshNow();
      
      base.OnPageLoad();
    }
    
    private void FillLists(bool updateSections)
    {
      if (updateSections)
      {
        ListSections();
      }
      if (_viewListStyle)
      {
        _rightList.Visibility                 = Visibility.Visible;
        _leftList.Visibility                  = Visibility.Visible;
        _flowList.Visibility                  = Visibility.Hidden;
        
        _sectionList.NavigateUp               = _leftList.GetID;
        _sectionList.NavigateDown             = _leftList.GetID;
        _sectionList.NavigateRight            = _rightList.GetID;
        
        _actionVeraSelectButton.NavigateRight = _leftList.GetID;
        _actionTriggerButton.NavigateRight    = _leftList.GetID;
        _actionSceneEditButton.NavigateRight  = _leftList.GetID;
        _actionFilterButton.NavigateRight     = _leftList.GetID;
        _actionSortButton.NavigateRight       = _leftList.GetID;
        _actionAutoRoomButton.NavigateRight   = _leftList.GetID;
        _actionViewButton.NavigateRight       = _leftList.GetID;
        
        if (_viewPerCategory)
        {
          ListCategories(_selectedCategory);
          if (_selectedCategory == ALL) {
            ListScenes(ALL, _selectedSection);
          } else {
            ListDevicesPerCategory(_selectedCategory);
          }
        }
        else
        {
          ListRooms(_selectedSection, _selectedRoom);
          if (_selectedRoom == ALL) {
            ListScenes(ALL, _selectedSection);
          } else {
            ListDevicesPerRoom(_selectedRoom);
          }
        }
      }
      else
      {
        _rightList.Visibility                 = Visibility.Hidden;
        _leftList.Visibility                  = Visibility.Hidden;
        _flowList.Visibility                  = Visibility.Visible;
        
        _sectionList.NavigateUp               = _flowList.GetID;
        _sectionList.NavigateDown             = _flowList.GetID;
        _sectionList.NavigateRight            = _flowList.GetID;
        
        _actionVeraSelectButton.NavigateRight = _flowList.GetID;
        _actionTriggerButton.NavigateRight    = _flowList.GetID;
        _actionSceneEditButton.NavigateRight  = _flowList.GetID;
        _actionFilterButton.NavigateRight     = _flowList.GetID;
        _actionSortButton.NavigateRight       = _flowList.GetID;
        _actionAutoRoomButton.NavigateRight   = _flowList.GetID;
        _actionViewButton.NavigateRight       = _flowList.GetID;
        
        if (_viewPerCategory)
        {
          if (_devicesFlow)
          {
            if (_selectedCategory == ALL)
            {
              ListScenes(ALL, _selectedSection);
            }
            else
            {
              ListDevicesPerCategory(_selectedCategory);
            }
          }
          else
          {
            ListCategories(_selectedCategory);
          }
        }
        else
        {
          if (_devicesFlow)
          {
            if (_selectedCategory == ALL)
            {
              ListScenes(ALL, _selectedSection);
            }
            else
            {
              ListDevicesPerRoom(_selectedCategory);
            }
          }
          else
          {
            ListRooms(_selectedSection, _selectedRoom);
          }
        }
      }
    }
    
    private void SetSystemStatus()
    {
      if (((_lastSystemStatusChg + 4) < _helper.GetSecondsSince1970()) || _vera.NewSystemUpdateWaitingAndClearFlag())
      {
        if (_vera.numOfBoxes != 1)
        {
          int i = 0;
          for (; i < _vera.numOfBoxes; i++)
          { // Search for updated message first
            if (_vera.boxes[i].NewScreenUpdateWaitingAndClearFlag() && _vera.boxes[i].status.system.state != DevState.NONE)
            {
              _lastSystemStatusId = i;
              break;
            }
          }
          if (i == _vera.numOfBoxes)
          { // No update search for the next active message
            for (int j = 1; j <= _vera.numOfBoxes; j++)
            {
              if (_vera.boxes[(_lastSystemStatusId + j) % _vera.numOfBoxes].status.system.state != DevState.NONE)
              {
                _lastSystemStatusId = (_lastSystemStatusId + j) % _vera.numOfBoxes;
                break;
              }
            }
          }
        }
        if (_vera.boxes[_lastSystemStatusId].status.system.state != DevState.NONE)   {
          _systemStatusImage.Dispose();
          _systemStatusImage.SetFileName(_helper.GetStateImage(_vera.boxes[_lastSystemStatusId].status.system.state));
          _systemStatusImage.KeepAspectRatio = true;
          _systemStatusImage.Visibility      = System.Windows.Visibility.Visible;
          _systemStatusImage.AllocResources();
          _lastSystemStatusChg               = _helper.GetSecondsSince1970();
          _systemStatusText.Label            = (_vera.numOfBoxes > 1 ? _vera.boxes[_lastSystemStatusId].name + " : " : "") + _vera.boxes[_lastSystemStatusId].status.system.comment;
        } else {
          _systemStatusImage.Visibility      = System.Windows.Visibility.Hidden;
          _lastSystemStatusChg               = (_helper.GetSecondsSince1970() - 4);
          _systemStatusText.Label            = "";
        }
      }
    }

    private void SetDeviceStatus(DevState state, string text)
    {
      if (state != DevState.NONE)   {
        _deviceStatusImage.Dispose();
        _deviceStatusImage.SetFileName(_helper.GetStateImage(state));
        _deviceStatusImage.KeepAspectRatio = true;
        _deviceStatusImage.Visibility      = System.Windows.Visibility.Visible;
        _deviceStatusImage.AllocResources();
      } else{
        _deviceStatusImage.Visibility = System.Windows.Visibility.Hidden;
      }
      _deviceStatusText.Label = text;
    }

    private void ListSections()
    {
      int iCnt = 1;
      int iSelected = 0;
      //GUIControl.ClearControl(GetID, _sectionList.GetID);
      _sectionList.ClearSpinLabels();
      _sectionList.AddSpinLabel("All", ALL);
      
      // Make sure we have the correct list
      foreach(Section sec in (_selectedBox == ALL ? _vera.sections : _vera.boxes[_selectedBox].sections))
      {
        _sectionList.AddSpinLabel(sec.longName, sec.id);
        iCnt++;
        if (_selectedSection == sec.id)
        {
          iSelected = iCnt;
        }
      }
      _sectionList.SpinValue = iSelected;
    }
    
    private void ListRooms(int showSection, int selectedRoom)
    {
      int cnt = 0;
      int selected = 0;
      // --- fill in left lisft with rooms and scene item
      GUIControl.ClearControl(GetID, (_viewListStyle ? _leftList.GetID : _flowList.GetID));
      GUIListItem sceneitem    = new GUIListItem("Scenes");
      sceneitem.ItemId         = ALL;

      sceneitem.IconImage      = "Vera\\Scenes.png";
      sceneitem.IconImageBig   = "Vera\\Scenes.png";
      sceneitem.ThumbnailImage = "Vera\\Scenes.png";
      
      Utils.SetDefaultIcons(sceneitem);
      if (_viewListStyle)
      {
        _leftList.Add(sceneitem);
      }
      else
      {
        sceneitem.IsFolder     = true;
        _flowList.Add(sceneitem);
      }
      foreach(Room room in _vera.GetSortedRooms(_selectedBox, _selectedSortOption))
      {
        if (showSection == ALL || room.section == showSection)
        {
          GUIListItem item    = new GUIListItem(room.name);

          string sectioname   = _vera.GetSectionById(room.section).name;
          item.Label2         = _vera.GetSectionById(room.section).name;
          item.ItemId         = room.id;
          if (_viewListStyle)
          {
            item.IconImage      = @"Vera\OpenList.png";
            item.IconImageBig   = @"Vera\OpenList.png";
            item.ThumbnailImage = @"Vera\OpenList.png";
            
            Utils.SetDefaultIcons(item);
            
            _leftList.Add(item);
          }
          else
          {
            item.IconImage      = @"Vera\room.png";
            item.IconImageBig   = @"Vera\room.png";
            item.ThumbnailImage = @"Vera\room.png";
            
            Utils.SetDefaultIcons(item);
            
            item.IsFolder       = true;
            if (sectioname != "")
            {
              item.Label = sectioname + ": " + room.name;
            }
            _flowList.Add(item);
          }
          cnt++;
          if (selectedRoom == room.id)
          {
            selected = cnt;
          }
        }
      }
      // Set Current Selected Item
      if (_viewListStyle)  {
        _leftList.SelectedListItemIndex = selected;
      } else {
        _flowList.SelectedListItemIndex = selected;
      }
    }
    
    private void ListCategories(int selectedCategory)
    {
      int cnt = 0;
      int selected = 0;
      // --- fill in left lisft with rooms and scene item
      GUIControl.ClearControl(GetID, (_viewListStyle ? _leftList.GetID : _flowList.GetID));
      
      GUIListItem sceneitem    = new GUIListItem("Scenes");
      sceneitem.ItemId         = ALL;

      sceneitem.IconImage      = "Vera\\Scenes.png";
      sceneitem.IconImageBig   = "Vera\\Scenes.png";
      sceneitem.ThumbnailImage = "Vera\\Scenes.png";
      
      Utils.SetDefaultIcons(sceneitem);
      if (_viewListStyle)
      {
        _leftList.Add(sceneitem);
      }
      else
      {
        sceneitem.IsFolder       = true;
        _flowList.Add(sceneitem);
      }
      foreach(DevCategories category in (_selectedBox == ALL ? _vera.categories : _vera.boxes[_selectedBox].categories))
      {
        if (_vera.ContainsSectionThisCategoyy(category.id, _selectedSection, _selectedFilterOption))
        {
          GUIListItem item    = new GUIListItem(category.name);
          item.ItemId         = category.id;
          item.IconImage      = @"Vera\" + category.GetIconName() + ".png";
          item.IconImageBig   = @"Vera\" + category.GetIconName() + ".png";
          item.ThumbnailImage = @"Vera\" + category.GetIconName() + ".png";
          
          Utils.SetDefaultIcons(item);
          if (_viewListStyle)
          {
            _leftList.Add(item);
          }
          else
          {
            item.IsFolder       = true;
            _flowList.Add(item);
          }
          cnt++;
          if (selectedCategory == category.id)
          {
            selected = cnt;
          }
        }
      }
      // Set Current Selected Item
      if (_viewListStyle)  {
        _leftList.SelectedListItemIndex = selected;
      } else {
        _flowList.SelectedListItemIndex = selected;
      }
    }
    
    private void ListScenes(int selectedRoom, int selectedSection)
    {
      GUIControl.ClearControl(GetID, (_viewListStyle ? _rightList.GetID : _flowList.GetID));
      
      if (!_viewListStyle)
      {
        // --- fill in flowlist a return icon
        GUIListItem backitem    = new GUIListItem("back");
        backitem.ItemId         = ALL;

        backitem.IconImage      = "Vera\\back.png";
        backitem.IconImageBig   = "Vera\\back.png";
        backitem.ThumbnailImage = "Vera\\back.png";
        
        Utils.SetDefaultIcons(backitem);
        backitem.IsFolder       = true;
        _flowList.Add(backitem);
      }
      
      foreach(Scene scene in _vera.GetSortedScenes(_selectedBox, _selectedSortOption))
      {
        if ((selectedRoom == ALL || scene.InRoom(selectedRoom)) && _vera.IsRoomInSection(scene.room, selectedSection))
        {
          GUIListItem item    = new GUIListItem(scene.name);
          FillinSceneInfo(item, scene);
          if (_viewListStyle) {
            _rightList.Add(item);
          } else {
            item.IsFolder = true;
            _flowList.Add(item);
          }
        }
      }
      GUIControl.FocusControl(GetID, _leftList.GetID);

      // Set Current Selected Item
      if (_viewListStyle) {
        _rightList.SelectedListItemIndex = 0;
      } else {
        _flowList.SelectedListItemIndex = 0;
      }
      _title.Label = _titleTxt + "Scenes";
    }
    
    private void FillinSceneInfo(GUIListItem item, Scene scene)
    {
      item.Label2         = (_vera.DeviceId(scene.room) == 0 ? "" : _vera.GetRoomById(scene.room).name);
      item.PinImage       = _helper.GetStateImage(scene.commstate);
      item.ItemId         = (scene.id * -1);
      item.IconImage      = "Vera\\" + scene.GetIconName() + ".png";
      item.IconImageBig   = "Vera\\" + scene.GetIconName() + ".png";
      item.ThumbnailImage = "Vera\\" + scene.GetIconName() + ".png";
      
      Utils.SetDefaultIcons(item);
      
      if (_lastSelectedItemId == (scene.id * -1))
      {
        SetDeviceStatus(scene.commstate, scene.comment);
      }
    }

    private void ListDevicesPerRoom(int selectedRoom)
    {
      // Start with the scenes (will also set the index and clear the list)
      ListScenes(selectedRoom, _selectedSection);
      
      foreach(DeviceGeneric dev in _vera.GetSortedDevices(_selectedBox, _selectedSortOption))
      {
        if ((selectedRoom == ALL || dev.InRoom(selectedRoom)) && dev.PassesFilter(_selectedFilterOption))
        {
          GUIListItem item = new GUIListItem(dev.name);
          FillinDeviceInfo(item, dev);
          if (_viewListStyle) {
            _rightList.Add(item);
          } else {
            item.IsFolder = true;
            _flowList.Add(item);
          }
        }
      }
      _title.Label = _titleTxt + _vera.GetRoomById(selectedRoom).name;
    }
    
    private void ListDevicesPerCategory(int selectedCategory)
    {
      GUIControl.ClearControl(GetID, (_viewListStyle ? _rightList.GetID : _flowList.GetID));
      
      if (!_viewListStyle)
      {
        // --- fill in flowlist a return icon
        GUIListItem backitem    = new GUIListItem("back");
        backitem.ItemId         = ALL;

        backitem.IconImage      = "Vera\\back.png";
        backitem.IconImageBig   = "Vera\\back.png";
        backitem.ThumbnailImage = "Vera\\back.png";
        
        Utils.SetDefaultIcons(backitem);
        backitem.IsFolder       = true;
        _flowList.Add(backitem);
      }
      
      foreach(DeviceGeneric dev in _vera.GetSortedDevices(_selectedBox, _selectedSortOption))
      {
        if (dev.InCategory(selectedCategory) && dev.PassesFilter(_selectedFilterOption))
        {
          if (_vera.IsRoomInSection(dev.room, _selectedSection))
          {
            GUIListItem item = new GUIListItem(dev.name);
            FillinDeviceInfo(item, dev);
            if (_viewListStyle) {
              _rightList.Add(item);
            } else {
              _flowList.Add(item);
            }
          }
        }
      }
      _title.Label = _titleTxt + _vera.GetCategoryById(selectedCategory).name;
    }
    
    private void FillinDeviceInfo(GUIListItem item, DeviceGeneric dev)
    {
      item.Label2         = dev.GetStatusText();
      item.PinImage       = _helper.GetStateImage(dev.commstate);
      item.IsPlayed       = !dev.isControllable;
      item.ItemId         = dev.id;
      item.IconImage      = "Vera\\" + dev.GetIconName() + ".png";
      item.IconImageBig   = "Vera\\" + dev.GetIconName() + ".png";
      item.ThumbnailImage = "Vera\\" + dev.GetIconName() + ".png";
      
      Utils.SetDefaultIcons(item);
      
      if (!_viewListStyle)
      {
        item.Label = dev.name + (dev.GetStatusText() != "" ? "  [" + dev.GetStatusText() +"]" : "");
        item.IsFolder = true;
      }
      
      if (_lastSelectedItemId == dev.id)
      {
        SetDeviceStatus(dev.commstate, dev.comment);
      }
    }
    
    private void OnLeftlistCrtl()
    {
      int id = (_viewListStyle ? _leftList.SelectedListItem.ItemId : _flowList.SelectedListItem.ItemId);
      
      _devicesFlow = true;
      if (_viewPerCategory)
      {
        _selectedCategory = id;
      }
      else
      {
        _selectedRoom = id;
      }
      
      if (id == ALL)
      {
        // Selected room is ALL_ROOMS which mean we need to have scenes in our list
        ListScenes(ALL, _selectedSection);
      }
      else
      { // Selected room != ALL_ROOMS which mean we need to have devices of a certain room in our list
        if (_viewPerCategory)
        {
          ListDevicesPerCategory(id);
        }
        else
        {
          ListDevicesPerRoom(id);
        }
      }
    }
    
    private void OnSectionList(GUISpinButton control)
    {
      if (control.SpinValue > 0)
      {
        _selectedSection = _vera.GetSections(_selectedBox)[control.SpinValue-1].id;;
      }
      else
      {
        _selectedSection = ALL;
      }
      if (_selectedSection == 0)
      {
        _selectedSection = ALL;
      }
      
      // Update room selection to (current selection might be lost with this section()
      _selectedRoom = ALL;
      
      // Update list to reflect new selection
      FillLists(false);
    }
    
    private void OnRightlistCrtl(Action.ActionType actionType)
    {
      int itemId = (_viewListStyle ? _rightList.SelectedListItem.ItemId : _flowList.SelectedListItem.ItemId);
      if (itemId == ALL)
      {
        _devicesFlow = false;
        FillLists(false);
        return;
      }
      if (itemId < 0)
      { // We have a scene as selected item (id <= 0)
        Scene scene = _vera.GetSceneById((itemId * -1));

        if (scene != null)
        {
          switch (actionType)
          {
            case Action.ActionType.ACTION_MUSIC_PLAY:
            case Action.ActionType.ACTION_PLAY:
              scene.Run();
              break;
              
            case Action.ActionType.ACTION_SELECT_ITEM:
              DialogSceneControl sceneDlg  = (DialogSceneControl)GUIWindowManager.GetWindow((int)1975);
              sceneDlg.ShowDialog("Scene control", scene);
              break;
          }
        }
      }
      else
      { // We have a device as selected item
        DeviceGeneric dev = _vera.GetDeviceById(itemId);
        
        switch (actionType)
        {
          case Action.ActionType.ACTION_NEXT_ITEM:
            dev.status = true;
            break;

          case Action.ActionType.ACTION_PREV_ITEM:
            dev.status = false;
            break;

          case Action.ActionType.ACTION_MUSIC_FORWARD:
          case Action.ActionType.ACTION_FORWARD:
            dev.IncreaseLevel();
            break;

          case Action.ActionType.ACTION_MUSIC_REWIND:
          case Action.ActionType.ACTION_REWIND:
            dev.DecreaseLevel();
            break;

          case Action.ActionType.ACTION_SELECT_ITEM:
            DialogDeviceControl deviceDlg = (DialogDeviceControl)GUIWindowManager.GetWindow((int)1973);
            deviceDlg.ShowDialog(_vera.GetRoomById(dev.room).name, dev);
            break;
        }
      }
    }
    
    private void OnActionTrigger(GUICheckButton control)
    {
      _enableSceneTrigger = control.Selected;
      
      using (MediaPortal.Profile.Settings xmlwritter = new MediaPortal.Profile.MPSettings())
      {
        xmlwritter.SetValueAsBool("veracontroller", "enableSceneTrigger", _enableSceneTrigger);
      }
    }

    private void OnActionSceneEditButton(GUIButtonControl control)
    {
      DialogActionTrigger dlg = (DialogActionTrigger)GUIWindowManager.GetWindow((int)1974);
      dlg.SetHeading("Assign Scenes to actions");
      dlg.DoModal(GUIWindowManager.ActiveWindow);
    }

    private void OnActionSelectBoxButton(GUIButtonControl control)
    {
      GUIDialogMenu dlgMenu = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
      if (dlgMenu != null)
      {
        dlgMenu.Reset();
        dlgMenu.SetHeading("Select a Vera Box to control");
        dlgMenu.Add("Control all Vera boxes");
        
        for (int i = 0; i < _vera.numOfBoxes; i++)
        {
          dlgMenu.Add(_vera.boxes[i].name);
        }
        dlgMenu.DoModal(GUIWindowManager.ActiveWindow);

        if (dlgMenu.SelectedLabel != -1)
        {
          // Something was selected
          _selectedBox =  (dlgMenu.SelectedId == 1 ? ALL : dlgMenu.SelectedId - 2);
          control.Label = "Box: " + (_selectedBox == ALL ? "All Veras" : _vera.boxes[_selectedBox].name);
          
          // Save selection
          using (MediaPortal.Profile.Settings xmlwritter = new MediaPortal.Profile.MPSettings())
          {
            xmlwritter.SetValue("veracontroller", "SelectedBox", (_selectedBox == ALL ? ALL.ToString() : _vera.boxes[_selectedBox].status.system.serialno.ToString()));
          }
          
          // Update lists to reflect choice
          _devicesFlow   = false;
          FillLists(true);
          RefreshNow();
        }
      }
    }
    
    private void OnActionFilterButton(GUIButtonControl control)
    {
      GUIDialogMenu dlgMenu = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
      if (dlgMenu != null)
      {
        dlgMenu.Reset();
        dlgMenu.SetHeading("Set device filter options");
        
        for (int i = 0; i < _filterOptions.Length; i++)
        {
          dlgMenu.Add(_filterOptions[i].fulltext);
        }
        dlgMenu.DoModal(GUIWindowManager.ActiveWindow);

        if (dlgMenu.SelectedLabel != -1)
        {
          // Something was selected
          _selectedFilterOption =  (_filterOptions[dlgMenu.SelectedId - 1].option);
          control.Label         = "Filter: " + _filterOptions[(int)_selectedFilterOption].shorttext;
          
          // Save selection
          using (MediaPortal.Profile.Settings xmlwritter = new MediaPortal.Profile.MPSettings())
          {
            xmlwritter.SetValue("veracontroller", "Filter", ((int)_selectedFilterOption).ToString());
          }
          
          // Update lists to reflect choice
          _devicesFlow  = false;
          FillLists(true);
          RefreshNow();
        }
      }
    }
    
    private void OnActionViewButton(GUIButtonControl control)
    {
      GUIDialogMenu dlgMenu = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
      if (dlgMenu != null)
      {
        dlgMenu.Reset();
        dlgMenu.SetHeading("Select viewing mode");
        
        dlgMenu.Add("View lists per room");
        dlgMenu.Add("View list per category");
        dlgMenu.Add("View flowstyle per room");
        dlgMenu.Add("View flowstyle per category");
        
        dlgMenu.DoModal(GUIWindowManager.ActiveWindow);

        if (dlgMenu.SelectedLabel != -1)
        {
          // Something was selected
          _viewPerCategory = (dlgMenu.SelectedId == 2) || (dlgMenu.SelectedId == 4);
          _viewListStyle   = (dlgMenu.SelectedId <= 2);
          control.Label    = "View: " + (_viewPerCategory ? "Category" : "Room") + (_viewListStyle ? " (list)" : " (flow)");
          
          // Save selection
          using (MediaPortal.Profile.Settings xmlwritter = new MediaPortal.Profile.MPSettings())
          {
            xmlwritter.SetValueAsBool("veracontroller", "ViewMode", _viewPerCategory);
            xmlwritter.SetValueAsBool("veracontroller", "ViewList", _viewListStyle);
          }
          // Update lists to reflect choice
          _selectedSection = ALL;
          _devicesFlow     = false;
        
          FillLists(true);
          RefreshNow();
        }
      }
    }
    
    private void OnActionSortButton(GUIButtonControl control)
    {
      GUIDialogMenu dlgMenu = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
      if (dlgMenu != null)
      {
        dlgMenu.Reset();
        dlgMenu.SetHeading("How to sort room, devices en scenes");
        
        for (int i = 0; i < _sortOptions.Length; i++)
        {
          dlgMenu.Add(_sortOptions[i].fulltext);
        }
        dlgMenu.DoModal(GUIWindowManager.ActiveWindow);

        if (dlgMenu.SelectedLabel != -1)
        {
          // Something was selected
          _selectedSortOption =  (_sortOptions[dlgMenu.SelectedId - 1].option);
          control.Label       = "Sort: " + _sortOptions[(int)_selectedSortOption].shorttext;
          
          // Save selection
          using (MediaPortal.Profile.Settings xmlwritter = new MediaPortal.Profile.MPSettings())
          {
            xmlwritter.SetValue("veracontroller", "Sort", ((int)_selectedSortOption).ToString());
          }
          // Update lists to reflect choice
          FillLists(true);
          RefreshNow();
        }
      }
    }
    
    private void OnActionAutoRoomButton(GUICheckButton control)
    {
      _autoSelectRoom = control.Selected;
      
      using (MediaPortal.Profile.Settings xmlwritter = new MediaPortal.Profile.MPSettings())
      {
        xmlwritter.SetValueAsBool("veracontroller", "AutoSelectRoom", _autoSelectRoom);
      }
    }
    
    private void ShowInfoDialog()
    {
      GUIDialogText dlg = (GUIDialogText)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_TEXT);
      if (dlg != null)
      {
        dlg.Reset();
        dlg.SetHeading("VeraBox - Help ");
        string sysinfo = "";
        for (int i = 0; i < _vera.numOfBoxes; i++)
        {
          sysinfo += "name   : " + _vera.boxes[i].name + "\n" +
            "version: " + _vera.boxes[i].status.system.versionInfo + "\n" +
            "addres : " + _vera.boxes[i].discreteVeraAddress + "\n" +
            "serial   : " + _vera.boxes[i].status.system.serialno + "\n" +
            "units    : " + (_vera.boxes[i].status.system.IsMetric() ? "metric" : "imperial") + "\n" +
            "fwd      : " + _vera.boxes[i].status.system.fwd + "   " + _vera.boxes[i].status.system.fwdBackup + "\n\n" +
            "comment  : " + (_vera.boxes[i].status.system.comment == "" ? "-": _vera.boxes[i].status.system.comment) + "\n";
        }
        
        dlg.SetText ( sysinfo +
                     "This plugin is to control your MicsaVerde Vera box from MediaPortal\n\n" +
                     "Use the MP configuration tool to:\n" +
                     "  - Set Vera's location (IP addres OR username/password)\n" +
                     "  - Move Vera Controller to your main menu with the 'In home' button\n\n" +
                     "When the 'Scene Triggers'-button is set active a setup button (left side) becomes visible, " +
                     "clicking the setup button will show the Scene triggers setup diaglog\n\n" +
                     "When navigating through the right side menu the following RC keys are available:\n" +
                     "  [Play] will run the selected scene\n" +
                     "  [Next]/[Prev] will switch off/on the selected device\n" +
                     "  [Fwd] / [Rwd] will decrease/increase the level of the selected device\n" +
                     "  [i]  show this info panel");
        dlg.DoModal(GUIWindowManager.ActiveWindow);
      }
    }

    private void NoConnection(int veraId)
    {
      // Called from the worker thread started in Render(): every GUI call
      // (dialog reset/LoadSkin, SetHeading, DoModal) has to run on the
      // MediaPortal main thread, otherwise MediaPortal loads the dialog skin on
      // the wrong thread and GUIDialogText.SetHeading throws a NullReference.
      if (Thread.CurrentThread.Name != "MPMain" && Thread.CurrentThread.Name != "Config Main")
      {
        // SendThreadCallbackAndWait blocks forever if the GUI message loop has stopped.
        // Marshal to the GUI thread with a bounded wait on our own completion signal.
        using (ManualResetEvent done = new ManualResetEvent(false))
        {
          GUIWindowManager.SendThreadCallback((p1, p2, o) =>
          {
            try { return NoConnectionOnMainThread(p1, p2, o); }
            finally
            {
              try { done.Set(); }
              catch (ObjectDisposedException) { }
            }
          }, 0, 0, veraId);
          if (!done.WaitOne(5000))
          {
            Log.Warn("VeraControl: NoConnection GUI callback timed out; GUI message loop may be stopped");
          }
        }
        return;
      }
      GUIDialogText dlg = (GUIDialogText)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_TEXT);
      if (dlg != null)
      {
        dlg.Reset();
        dlg.SetHeading("Error !!!");
        if (veraId < _vera.numOfBoxes)
        {
          dlg.SetText ("Vera Box '" + _vera.boxes[veraId].name + "' not found\n@ " + _vera.boxes[veraId].discreteVeraAddress +"\n" +
                       "Check the plug-in configuration.\n\nError message: \n" + _vera.boxes[veraId].lastUpdateError);
        }
        else
        {
          dlg.SetText ("Can not connect with Vera Box\n\nCheck the plug-in configuration.");
        }
        dlg.DoModal(GUIWindowManager.ActiveWindow);
      }
    }

    private int NoConnectionOnMainThread(int param1, int param2, object data)
    {
      NoConnection((int)data);
      return 0;
    }
  }
}

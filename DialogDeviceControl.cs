/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 24-12-2011
 * Time: 14:17
 * 
 * Copyright: 2012 GPL - Bart Eversdijk
 * MediaPort plugin - MicasaVerde (TM) Vera Controller
 * E-mail: bart@eversdijk.com
 */
using System;
using System.Windows;
using System.Threading;
using System.Collections;
using MediaPortal;
using MediaPortal.Util;
using MediaPortal.GUI.Library;
using MediaPortal.Dialogs;
using System.Collections.Generic;
using Alignment = MediaPortal.GUI.Library.GUIControl.Alignment;
using VAlignment = MediaPortal.GUI.Library.GUIControl.VAlignment;
using Action = MediaPortal.GUI.Library.Action;
using VeraControl.Properties;

namespace VeraControl
{
  /// <summary>
  /// Description of DialogDeviceControl.
  /// </summar`y>
  public class DialogDeviceControl : GUIDialogWindow
  {
    [SkinControl(2)] protected GUIButtonControl  _btnClose        = null;
    [SkinControl(4)] protected GUILabelControl   _lblHeading      = null;
    [SkinControl(5)] protected GUIImage          _imgLogo         = null;

    [SkinControlAttribute(6)] protected GUILabelControl _label1   = null;
    [SkinControlAttribute(7)] protected GUILabelControl _label2   = null;
    [SkinControlAttribute(8)] protected GUILabelControl _label3   = null;
    
    [SkinControl(10)] protected GUIButtonControl _btnLeft         = null;
    [SkinControl(11)] protected GUIButtonControl _btnRight        = null;
    [SkinControl(12)] protected GUIButtonControl _btnMode1        = null;
    [SkinControl(13)] protected GUIButtonControl _btnMode2        = null;
    [SkinControl(14)] protected GUIButtonControl _btnMode3        = null;
    [SkinControl(15)] protected GUISliderControl _slider          = null;
    
    [SkinControl(20)] protected GUIImage         _camImage1       = null;
    [SkinControl(21)] protected GUIImage         _camImage2       = null;
    [SkinControl(50)] protected GUIButtonControl _btnCamUp        = null;
    [SkinControl(51)] protected GUIButtonControl _btnCamLeft      = null;
    [SkinControl(52)] protected GUIButtonControl _btnCamRight     = null;
    [SkinControl(53)] protected GUIButtonControl _btnCamDown      = null;
    [SkinControl(55)] protected GUIButtonControl _btnCamZmMin     = null;
    [SkinControl(56)] protected GUIButtonControl _btnCamZmPlus    = null;
    [SkinControl(57)] protected GUILabelControl  _labelLoading    = null;
    
    
    [SkinControl(30)] protected GUIImage         _cmtImage        = null;
    [SkinControlAttribute(31)] protected GUILabelControl _comment = null;
    
    private VeraHelper    _helper             = new VeraHelper();
    private DeviceGeneric _myDev              = null;
    private long          _lastUpdate         = 0;
    private bool          _levelUpdatePending = false;
    private long          _lastLevelUpdate    = 0;
    private int           _desiredLevel       = 0;
    private bool          _keepUpdating       = false;
    private int           _camUpdateDelay     = 2;
    private Thread        _camUpdater         = null;
    
    public DialogDeviceControl()
    {
      GetID = (int)1973;
    }
    
    public override bool Init()
    {
      return Load(GUIGraphicsContext.Skin + @"\VeraDialogDeviceControl.xml");
    }
    
    public void ShowDialog(string headerText, DeviceGeneric dev)
    {
      Reset();
      //LoadSkin();
      AllocResources();
      InitControls();

      _lblHeading.Label = headerText;
      _myDev            = dev;
      
      //Clean up the old camUpdateThread (if not finished yet)
      if (_camUpdater != null)
      {
        if (_camUpdater.IsAlive)
        {
          _camUpdater.Abort();
        }
        _camUpdater = null;
      }
      
      if (!_myDev.isControllable)
      {
        _btnClose.SetNavigation(_btnClose.GetID, _btnClose.GetID, _btnClose.GetID, _btnClose.GetID);
      }
      
      UpdateStatus();
      
      if (_myDev.GetType() == typeof(DeviceCam))
      {
        _btnCamUp.Visibility     = System.Windows.Visibility.Visible;
        _btnCamLeft.Visibility   = System.Windows.Visibility.Visible;
        _btnCamRight.Visibility  = System.Windows.Visibility.Visible;
        _btnCamDown.Visibility   = System.Windows.Visibility.Visible;
        _btnCamZmMin.Visibility  = System.Windows.Visibility.Visible;
        _btnCamZmPlus.Visibility = System.Windows.Visibility.Visible;
        
        _btnClose.NavigateLeft   = _btnCamLeft.GetID;
        _btnClose.NavigateRight  = _btnCamRight.GetID;
        _btnClose.NavigateDown   = _btnCamUp.GetID;
        _btnClose.NavigateUp     = _btnCamZmPlus.GetID;
        
        _camUpdateDelay          = ((DeviceCam)dev).refreshRate;
        
        _imgLogo.Visibility      = System.Windows.Visibility.Hidden;
        StartCamImageUpdater(((DeviceCam)dev).imgUrl);
      }
      DoModal(GUIWindowManager.ActiveWindow);
    }
    
    public void UpdateStatus()
    {
      SetImage("Vera\\"+_myDev.GetIconName()+".png");
      
      SetComment(_helper.GetStateImage(_myDev.commstate), _myDev.comment);
      
      if (_myDev.isControllable)
      {
        if (_myDev.GetType() == typeof(DeviceSprinkler))
        { // Special Sprinkler device
          SetText(_myDev.name, _myDev.GetStatusText() + " - " + _myDev.mode, _myDev.GetExtraText() );
          SetActiveBut((_myDev.status ?  1 : 0), (_myDev.mode == "Auto" ? 0 : (_myDev.mode == "Block" ? 2 : 1) ));
        }
        else if (_myDev.GetType() == typeof(DeviceThermostat))
        { // Thermostat device
          SetText(_myDev.name, _myDev.GetStatusText(), _myDev.GetExtraText() );
          SetActiveBut((_myDev.status ?  1 : 0), (_myDev.mode == "Auto" ? 0 :
                                                  (_myDev.mode == "CoolOn" || _myDev.mode == "Cool" ? 1 :
                                                   (_myDev.mode == "HeatOn" || _myDev.mode == "Heat" ? 2 : 3) )));
        }
        else if (_myDev.GetType() == typeof(DeviceDimmer))
        { // Dimmer device
          SetText(_myDev.name, "Dim level: " + _myDev.GetStatusText(), _myDev.GetExtraText() );
          SetActiveBut((_myDev.mode == "Off" ? 0 : (_myDev.mode == "On"  ? 1 : 2)),
                       (_myDev.mode == "25%" ? 0 : (_myDev.mode == "50%" ? 1 : (_myDev.mode == "75%" ? 2 : 3) )));
        }
        else if (_myDev.GetType() == typeof(DeviceCam))
        { // WebCam device
          SetText(_myDev.name, _myDev.GetStatusText(), _myDev.GetExtraText());
        }
        else
        { // Rest of the devices
          SetText(_myDev.name, "", "");
          SetActiveBut(_myDev.status ?  1 : 0, -1);
        }
        
        // No slider or status buttons for a cam-device
        if (_myDev.GetType() != typeof(DeviceCam))
        {
          SetButtons(_myDev.GetCommands());
          if (!_levelUpdatePending)
          {
            SetSlider(_myDev.level, _myDev.maxLevel);
          }
        }
      }
      else
      {
        SetText(_myDev.name, _myDev.GetStatusText(), _myDev.GetExtraText());
      }
      
      // save last update ticks
      _lastUpdate = DateTime.Now.Ticks;
    }
    
    public override void PageDestroy()
    {
      if (_camUpdater != null)
      {
        // Tell the Cam Updater Thread to stop updating
        _keepUpdating = false;
      }
      base.PageDestroy();
    }
    
    protected override void OnClicked(int controlId, GUIControl control, Action.ActionType actionType)
    {
      if (control == _btnClose) {
        PageDestroy();
      } else {
        if (control == _btnLeft)  {
          _myDev.level = _myDev.minLevel;
        }
        if (control == _btnRight) {
          _myDev.level = _myDev.maxLevel;
        }
        if (control == _btnMode1) {
          _myDev.mode = _btnMode1.Label;
        }
        if (control == _btnMode2) {
          _myDev.mode = _btnMode2.Label;
        }
        if (control == _btnMode3) {
          _myDev.mode = _btnMode3.Label;
        }
        // Cam only commands
        if (control == _btnCamUp) {
          _myDev.MoveUp();
        }
        if (control == _btnCamLeft) {
          _myDev.MoveLeft();
        }
        if (control == _btnCamRight) {
          _myDev.MoveRight();
        }
        if (control == _btnCamDown) {
          _myDev.MoveDown();
        }
        if (control == _btnCamZmMin) {
          _myDev.ZoomOut();
        }
        if (control == _btnCamZmPlus) {
          _myDev.ZoomIn();
        }
        if (control == _slider) {
          // Do something with fast repeating level changes.... slow down communications
          _levelUpdatePending = true;
          _desiredLevel       = _slider.IntValue;
          SliderDebouncer();
        }
      }
      base.OnClicked(controlId, control, actionType);
    }
    
    public void SetButtons(string [] butTxt)
    {
      GUIButtonControl[] btns = new GUIButtonControl[] {_btnLeft, _btnRight, _btnMode1, _btnMode3, _btnMode2};
      for (int i = 0; i < btns.Length; i++)
      {
        if (butTxt.Length > i)  {
          btns[i].Label = butTxt[i];
          btns[i].Visibility =  System.Windows.Visibility.Visible;
        } else {
          btns[i].Visibility = System.Windows.Visibility.Hidden;
        }
      }
      
      if (butTxt.Length > 2)
      {
        _btnLeft.NavigateUp  = _btnMode1.GetID;
        _btnRight.NavigateUp = _btnMode2.GetID;
        
        if (butTxt.Length < 5)
        {
          // if only 2 buttons required, use right iso middle button
          _btnMode1.NavigateRight = _btnMode3.GetID;
          _btnMode3.NavigateLeft  = _btnMode1.GetID;
        }
      }
    }
    
    public void SliderDebouncer()
    {
      if (_lastLevelUpdate < DateTime.Now.Ticks)
      {   // If minimum update delay (2 sec) has been passed
        if (_levelUpdatePending && _myDev.level != _desiredLevel)
        {
          _myDev.level        = _desiredLevel;
          _slider.IntValue    = _desiredLevel;
          _lastLevelUpdate    = DateTime.Now.Ticks + (TimeSpan.TicksPerSecond * 2);
        }
        _levelUpdatePending = false;
      }
    }
    
    public void SetSlider(int val, int maxVal)
    {
      if ((val >= 0) && !_levelUpdatePending)
      {
        _slider.SetRange(0, maxVal);
        _slider.IntValue = val;
        _slider.Visibility = System.Windows.Visibility.Visible;
      }
    }
    
    public void SetText(string txt1, string txt2, string txt3)
    {
      _label1.Label = txt1;
      _label2.Label = txt2;
      _label3.Label = txt3;
    }
    
    public void SetActiveBut( int buttonNr, int modeNr )
    {
      if (buttonNr >= 0)
      {
        _btnLeft.TextColor         = (buttonNr == 0 ? 0xFFFFFF00 : 0xFFFFFFFF );
        _btnLeft.TextColorNoFocus  = (buttonNr == 0 ? 0x60FFFF00 : 0x60ffffff);
        
        _btnRight.TextColor        = (buttonNr == 1 ? 0xFFFFFF00 : 0xFFFFFFFF );
        _btnRight.TextColorNoFocus = (buttonNr == 1 ? 0x60FFFF00 : 0x60ffffff);
      }
      
      if (modeNr >= 0)
      {
        _btnMode1.TextColor        = (modeNr == 0 ? 0xFFFFFF00 : 0xFFFFFFFF );
        _btnMode1.TextColorNoFocus = (modeNr == 0 ? 0x60FFFF00 : 0x60ffffff);
        
        _btnMode2.TextColor        = (modeNr == 1 ? 0xFFFFFF00 : 0xFFFFFFFF );
        _btnMode2.TextColorNoFocus = (modeNr == 1 ? 0x60FFFF00 : 0x60ffffff);
        
        _btnMode3.TextColor        = (modeNr == 2 ? 0xFFFFFF00 : 0xFFFFFFFF );
        _btnMode3.TextColorNoFocus = (modeNr == 2 ? 0x60FFFF00 : 0x60ffffff);
      }
    }
    
    public int camUpdateDelay
    {
      get { return _camUpdateDelay;  }
      set { _camUpdateDelay = value; }
    }
    
    public void StartCamImageUpdater(string url)
    {
      _keepUpdating = true;
      _labelLoading.Visibility = System.Windows.Visibility.Visible;
      _camUpdater = new Thread (() =>
                                {
                                  // Swap images while refreshing, load one show the second, swap on image loaded
                                  // (otherwise we will have flikering images, this is also the trick MicacaVerde uses in their web app)
                                  while (_keepUpdating) // Stop the Thread when keepUpdating becomes false
                                  {
                                    _camImage1.Dispose();
                                    _camImage1.SetFileName(url+"&time="+DateTime.Now.Ticks);
                                    _camImage1.AllocResources();
                                    _camImage1.KeepAspectRatio = true;
                                    
                                    // Trick to wait until image actually is loaded, this may take some time and could cause image flickering
                                    // (not sure yet if this realy works)
                                    while (!_camImage1.Allocated && _keepUpdating)
                                    {
                                      Thread.Sleep(100);
                                    }
                                    _camImage1.Visibility    = System.Windows.Visibility.Visible;
                                    _camImage2.Visibility    = System.Windows.Visibility.Hidden;
                                    _labelLoading.Visibility = System.Windows.Visibility.Hidden;
                                    
                                    Thread.Sleep(_camUpdateDelay * 1000);
                                    if (!_keepUpdating)
                                    {
                                      break;
                                    }
                                    _camImage2.Dispose();
                                    _camImage2.SetFileName(url+"&time="+DateTime.Now.Ticks);
                                    _camImage2.AllocResources();
                                    _camImage2.KeepAspectRatio = true;
                                    
                                    while (!_camImage2.Allocated && _keepUpdating)
                                    {
                                      Thread.Sleep(100);
                                    }
                                    if (!_keepUpdating)
                                    {
                                      break;
                                    }
                                    _camImage2.Visibility    = System.Windows.Visibility.Visible;
                                    _camImage1.Visibility    = System.Windows.Visibility.Hidden;
                                    _labelLoading.Visibility = System.Windows.Visibility.Hidden;
                                    
                                    Thread.Sleep(_camUpdateDelay * 1000);
                                  }
                                });
      _camUpdater.Start();
    }
    
    public void SetImage(string filename)
    {
      _imgLogo.Dispose();
      _imgLogo.SetFileName(filename);
      _imgLogo.AllocResources();
      _imgLogo.KeepAspectRatio = true;
    }
    
    public void SetComment(string img, string txt)
    {
      if (img != "") {
        _cmtImage.Dispose();
        _cmtImage.SetFileName(img);
        _cmtImage.KeepAspectRatio = true;
        _cmtImage.Visibility = System.Windows.Visibility.Visible;
        _cmtImage.AllocResources();
      } else{
        _cmtImage.Visibility = System.Windows.Visibility.Hidden;
      }
      _comment.Label = txt;
    }
    
    public override void Render(float timePassed)
    {
      if (_myDev.NewUpdateSince(_lastUpdate))
      {
        UpdateStatus();
        SliderDebouncer();
      }
      base.Render(timePassed);
    }
  }
}

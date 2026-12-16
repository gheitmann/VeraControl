/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 30-12-2011
 * Time: 0:35
 * 
 * Copyright: 2012 GPL - Bart Eversdijk 
 * MediaPort plugin - MicasaVerde (TM) Vera Controller 
 * E-mail: bart@eversdijk.com
 */
using System;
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
  /// Description of DialogActionTrigger.
  /// </summary>
  public class DialogActionTrigger : GUIDialogWindow
  {
    [SkinControl(2)]           protected GUIButtonControl _btnClose      = null;
    [SkinControl(4)]           protected GUILabelControl  _lblHeading    = null;
    [SkinControl(100)]         protected GUIButtonControl _btnStore      = null;
    
    [SkinControlAttribute(20)] protected GUISpinButton  _spMusicStart    = null;
    [SkinControlAttribute(21)] protected GUISpinButton  _spMusicPause    = null;
    [SkinControlAttribute(22)] protected GUISpinButton  _spMusicResume   = null;
    [SkinControlAttribute(23)] protected GUISpinButton  _spMusicStop     = null;
  
    [SkinControlAttribute(25)] protected GUISpinButton  _spVideoStart    = null;
    [SkinControlAttribute(26)] protected GUISpinButton  _spVideoPause    = null;
    [SkinControlAttribute(27)] protected GUISpinButton  _spVideoResume   = null;
    [SkinControlAttribute(28)] protected GUISpinButton  _spVideoStop     = null;
  
    [SkinControlAttribute(30)] protected GUISpinButton  _spTVStart       = null;
    [SkinControlAttribute(31)] protected GUISpinButton  _spTVPause       = null;
    [SkinControlAttribute(32)] protected GUISpinButton  _spTVResume      = null;
    [SkinControlAttribute(33)] protected GUISpinButton  _spTVStop        = null;
      
    [SkinControlAttribute(35)] protected GUISpinButton  _spRecStart      = null;
    [SkinControlAttribute(36)] protected GUISpinButton  _spRecPause      = null;
    [SkinControlAttribute(37)] protected GUISpinButton  _spRecResume     = null;
    [SkinControlAttribute(38)] protected GUISpinButton  _spRecStop       = null;
      
    [SkinControlAttribute(40)] protected GUISpinButton  _spRadioStart    = null;
    [SkinControlAttribute(41)] protected GUISpinButton  _spRadioPause    = null;
    [SkinControlAttribute(42)] protected GUISpinButton  _spRadioResume   = null;
    [SkinControlAttribute(43)] protected GUISpinButton  _spRadioStop     = null;
      
    [SkinControlAttribute(45)] protected GUISpinButton  _spUnknownStart  = null;
    [SkinControlAttribute(46)] protected GUISpinButton  _spUnknownPause  = null;
    [SkinControlAttribute(47)] protected GUISpinButton  _spUnknownResume = null;
    [SkinControlAttribute(48)] protected GUISpinButton  _spUnknownStop   = null;
      
    [SkinControlAttribute(50)] protected GUISpinButton  _spMPStart       = null;
    [SkinControlAttribute(51)] protected GUISpinButton  _spMPSleep       = null;
    [SkinControlAttribute(52)] protected GUISpinButton  _spMPExit        = null;

    [SkinControlAttribute(60)] protected GUISpinButton  _spNumkey0       = null;
    [SkinControlAttribute(61)] protected GUISpinButton  _spNumkey1       = null;
    [SkinControlAttribute(62)] protected GUISpinButton  _spNumkey2       = null;
    [SkinControlAttribute(63)] protected GUISpinButton  _spNumkey3       = null;
    [SkinControlAttribute(64)] protected GUISpinButton  _spNumkey4       = null;
    [SkinControlAttribute(65)] protected GUISpinButton  _spNumkey5       = null;
    [SkinControlAttribute(66)] protected GUISpinButton  _spNumkey6       = null;
    [SkinControlAttribute(67)] protected GUISpinButton  _spNumkey7       = null;
    [SkinControlAttribute(68)] protected GUISpinButton  _spNumkey8       = null;
    [SkinControlAttribute(69)] protected GUISpinButton  _spNumkey9       = null;
       
    private VeraCommunication _vera = VeraCommunication.Instance;
      
    public DialogActionTrigger()
    {
      GetID = (int)1974;
    }
    
    public void SetHeading(string text)
    {
      //LoadSkin();
      AllocResources();
      InitControls();
      
      GUISpinButton[] spinList = new GUISpinButton[] {    
        _spMusicStart, _spMusicPause, _spMusicResume, _spMusicStop,
        _spVideoStart, _spVideoPause, _spVideoResume, _spVideoStop,
        _spTVStart, _spTVPause, _spTVResume, _spTVStop,
        _spRecStart, _spRecPause, _spRecResume, _spRecStop,
        _spRadioStart, _spRadioPause, _spRadioResume, _spRadioStop,
        _spUnknownStart, _spUnknownPause, _spUnknownResume, _spUnknownStop,
        _spMPStart, _spMPSleep, _spMPExit, 
        _spNumkey0, _spNumkey1, _spNumkey2, _spNumkey3, _spNumkey4,
        _spNumkey5, _spNumkey6, _spNumkey7, _spNumkey8, _spNumkey9
      };
      
      // (P)re load spin contor
      for (int i = 0; i < spinList.Length; i++)
      {
        InitSpinButtons(spinList[i], _vera.actionTriggerTable[i]);
      }  
      
      _lblHeading.Label = text;
    }
    
    public override bool Init()
    {
      return Load(GUIGraphicsContext.Skin + @"\VeraDialogActionTrigger.xml");
    }
    
    protected override void OnClicked(int controlId, GUIControl control, Action.ActionType actionType)
    {
      if (control == _btnStore)
      {  
        StoreSettings();
        PageDestroy();
      }
      // Back to the text button to switch from image view
      if (control == _btnClose)
      {
        PageDestroy();
      }
      base.OnClicked(controlId, control, actionType);
    }
    
    private void InitSpinButtons(GUISpinButton spin, long selectedScene)
    {
      GUIControl.ClearControl(GetID, spin.GetID);
      int iSceneIndex = 0;
      spin.AddSpinLabel("- none -", 0);
      
      for (int i = 0; i < _vera.scenes.Count; i++)
      {
        spin.AddSpinLabel(shortString(_vera.scenes[i].name), i + 1);
        if (_vera.scenes[i].configChangeProofId == selectedScene)
        {
          iSceneIndex = i + 1; // 0 is  - none -
        }
      }
      spin.SpinValue = iSceneIndex;
    }
      
    private string shortString(string str)
    {
      if (str.Length > 15)
      {
        return str.Substring(0, 14) + "..";
      }
      return str;
    }
    
    private void StoreSettings()
    {
      using (MediaPortal.Profile.Settings xmlwritter = new MediaPortal.Profile.MPSettings())
      {
        GUISpinButton[] spinList = new GUISpinButton[] { 
          _spMusicStart, _spMusicPause, _spMusicResume, _spMusicStop,
          _spVideoStart, _spVideoPause, _spVideoResume, _spVideoStop,
          _spTVStart, _spTVPause, _spTVResume, _spTVStop,
          _spRecStart, _spRecPause, _spRecResume, _spRecStop,
          _spRadioStart, _spRadioPause, _spRadioResume, _spRadioStop,
          _spUnknownStart, _spUnknownPause, _spUnknownResume, _spUnknownStop,
          _spMPStart, _spMPSleep, _spMPExit,
          _spNumkey0, _spNumkey1, _spNumkey2, _spNumkey3, _spNumkey4,
          _spNumkey5, _spNumkey6, _spNumkey7, _spNumkey8, _spNumkey9
        };
        for (int i = 0; i < spinList.Length; i++)
        {
          if (spinList[i].SpinValue == 0)  {
            _vera.actionTriggerTable[i] = 0;
          } else {
            _vera.actionTriggerTable[i] = _vera.scenes[spinList[i].SpinValue - 1].configChangeProofId;
          }
          xmlwritter.SetValue("veracontroller", ((Actiontrigger) i).ToString(), _vera.actionTriggerTable[i].ToString());
        }
      }
    }
  }
}

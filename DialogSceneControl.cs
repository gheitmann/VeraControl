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
using System.Collections;
using MediaPortal;
using MediaPortal.Util;
using MediaPortal.GUI.Library;
using MediaPortal.Dialogs;
using Alignment = MediaPortal.GUI.Library.GUIControl.Alignment;
using VAlignment = MediaPortal.GUI.Library.GUIControl.VAlignment;
using Action = MediaPortal.GUI.Library.Action;
using VeraControl.Properties;

namespace VeraControl
{
  /// <summary>
  /// Description of DialogDeviceControl.
  /// </summar`y>
  public class DialogSceneControl : GUIDialogWindow
  {
    [SkinControl(2)] protected GUIButtonControl          _btnClose    = null;
    [SkinControl(4)] protected GUILabelControl           _lblHeading  = null;
    [SkinControl(5)] protected GUIImage                  _imgLogo     = null;

    [SkinControlAttribute(6)] protected GUILabelControl  _label1      = null;
    
    [SkinControl(11)] protected GUIButtonControl         _btnRight    = null;
    
    [SkinControl(30)] protected GUIImage                 _cmtImage    = null;
    [SkinControlAttribute(31)] protected GUILabelControl _comment     = null;
    
    private VeraHelper  _helper     = new VeraHelper();
    private Scene       _myScene    = null;
    private long        _lastUpdate = 0;
    
    public DialogSceneControl()
    {
      GetID = (int)1975;
    }
    
    public override bool Init()
    {
      return Load(GUIGraphicsContext.Skin + @"\VeraDialogSceneControl.xml");
    }

    public void ShowDialog(string headerText, Scene scene)
    {
      Reset();
      //LoadSkin();
      AllocResources();
      InitControls();

      _lblHeading.Label = headerText;
      _myScene = scene;
      
      UpdateStatus();
      DoModal(GUIWindowManager.ActiveWindow);
    }
    
    public void UpdateStatus()
    {
      SetComment(_helper.GetStateImage(_myScene.commstate), _myScene.comment);
      
      _label1.Label = _myScene.name;
      
      _imgLogo.Dispose();
      _imgLogo.SetFileName(@"Vera\" + _myScene.GetIconName() + ".png");
      _imgLogo.AllocResources();
      _imgLogo.KeepAspectRatio = true;
      
      // save last update ticks
      _lastUpdate = DateTime.Now.Ticks;
    }
    
    protected override void OnClicked(int controlId, GUIControl control, Action.ActionType actionType)
    {
      if (control == _btnClose)
      {
        PageDestroy();
      }
      else if (control == _btnRight)
      {
        _myScene.Run();
      }
      base.OnClicked(controlId, control, actionType);
    }
    
    public void SetComment(string img, string txt)
    {
      if (img != "") {
        _cmtImage.Dispose();
        _cmtImage.SetFileName(img);
        _cmtImage.KeepAspectRatio  = true;
        _cmtImage.Visibility       = System.Windows.Visibility.Visible;
        _cmtImage.AllocResources();
      } else{
        _cmtImage.Visibility       = System.Windows.Visibility.Hidden;
      }
      _comment.Label = txt;
    }
    
    public override void Render(float timePassed)
    {
      if (_myScene.NewUpdateSince(_lastUpdate))
      {
        UpdateStatus();
      }
      base.Render(timePassed);
    }
  }
}

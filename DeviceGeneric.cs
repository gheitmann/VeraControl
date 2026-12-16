/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 22-12-2011
 * Time: 13:07
 * 
 * Copyright: 2012 GPL - Bart Eversdijk
 * MediaPort plugin - MicasaVerde (TM) Vera Controller
 * E-mail: bart@eversdijk.com
 */
using System;
using System.Xml;
using System.Collections;
using System.Collections.Generic;

namespace VeraControl.Properties
{
  /// <summary>
  /// Description of DeviceGeneric.
  /// </summary>
  public class DeviceGeneric : BaseDevice
  {
    private string _altId      = "";
    private int    _category   = 0;
    private int    _stepsize   = 0;
    
    public DeviceGeneric(XmlNode xn, int verabox): base (xn, verabox)
    {
      if (xn != null)
      {
        Update(xn);
        if (maxLevel > 0 && minLevel >= 0)
        {
          _stepsize = (int)Math.Max(1, Math.Round((decimal)((maxLevel - minLevel) / 10)));
        }
      }
    }
    
    public override bool Update(XmlNode xn)
    {
      _altId    = _helper.GetAttrAsString(xn, "altid",    _altId);
      _category = _helper.GetAttrAsInt   (xn, "category", _category);
      
      return base.Update(xn);
    }
    
    public bool PassesFilter(VeraFilterStyle filter)
    {
      switch (filter)
      {
        case VeraFilterStyle.UNKNOWN_DEVICES:
          return isControllable|| !new ArrayList(new int [] {0}).Contains(category);
          
        case VeraFilterStyle.GENERIC_DEVICES:
          return isControllable || !new ArrayList(new int [] {0,1,11,12}).Contains(category);
          
        case VeraFilterStyle.REMOTE_DEVICES:
          return isControllable || !new ArrayList(new int [] {0,1,10,11,12,13,15,19,20}).Contains(category);
          
        case VeraFilterStyle.SCENE_CONTROLLERS:
          return isControllable || !new ArrayList(new int [] {0,1,10,11,12,13,14,15,19,20}).Contains(category);
          
        case VeraFilterStyle.CONTROLABLE_ONLY:
          return isControllable;
        
        default:
        case VeraFilterStyle.NONE:
          return true;
      }
    }
    
    public string altid
    {
      get { return _altId;  }
    }
    
    public bool InCategory(int id)
    {
      return (category == id);
    }
    
    public int category
    {
      get { return _category; }
      set { _category = value; }
    }
    
    public virtual bool isControllable
    {
      get { return false; }
    }
    
    public virtual bool status
    {
      get { return false; }
      set { }
    }
    
    public virtual int level
    {
      get { return 0; }
      set { }
    }

    public virtual int stepSize
    {
      get { return _stepsize; }
      set { _stepsize = value; }
    }

    public virtual void IncreaseLevel()
    {
      if (stepSize > 0)
      {
        level += stepSize;
      }
    }

    public virtual void DecreaseLevel()
    {
      if (stepSize > 0)
      {
        level -= stepSize;
      }
    }
    
    public virtual string mode
    {
      get { return ""; }
      set { }
    }
    
    public virtual int maxLevel
    {
      get { return -1; }
      set { }
    }

    public virtual int minLevel
    {
      get { return 0; }
      set { }
    }
    
    public override string GetIconName()
    {
      return new DevCategories(category).GetIconName();
    }
    
    public override string GetStatusText()
    {
      return "";
    }
    
    public virtual string GetExtraText()
    {
      return "";
    }

    public virtual string [] GetCommands()
    {
      return new string [] {"Off", "On"};
    }
    
    // Overridables for Cam Device
    public virtual void MoveUp()
    {
      // do nothing
    }
    public virtual void MoveLeft()
    {
      // do nothing
    }
    public virtual void MoveRight()
    {
      // do nothing
    }
    public virtual void MoveDown()
    {
      // do nothing
    }
    public virtual void ZoomIn()
    {
      // do nothing
    }
    public virtual void ZoomOut()
    {
      // do nothing
    }
  }
}

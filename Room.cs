/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 22-12-2011
 * Time: 14:05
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
  /// Description of Room.
  /// </summary>
  public class Room
  {
    public Room(XmlNode xn, int veraid)
    {
      _myVeraBox  = VeraCommunication.Instance.boxes[veraid];
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public VeraHelper     _helper   = VeraHelper.Instance;
    public VeraBox        _myVeraBox;
    
    private string _name    = "unassigned";
    private int    _id      = 0;
    private int    _section = 0;
    
    public bool Update(XmlNode xn)
    {
      _name     = _helper.GetAttrAsString(xn, "name",    _name);
      _id       = _helper.GetAttrAsInt   (xn, "id",      _id);
      _section  = _helper.GetAttrAsInt   (xn, "section", _section);
      
      if (_id == 0)
      {
        // void room no further processing needed
        return true;
      }
      
      // Make sure room exists
      if (section == _myVeraBox.zeroId || !_myVeraBox.status.IsSectionFound(section))
      {
        section = _myVeraBox.zeroId;
        if (!_myVeraBox.status.IsSectionFound(section))
        {   // create dummy room to attach to
          _myVeraBox.sections.Add(new Section(null, _myVeraBox.myId));
        }
      }
      
      return true;
    }
    
    public int id
    {
      get 
      {
        if (_myVeraBox == null)
        {
          return 0;
        }
        return _id + (VeraCommunication.IDMASK * _myVeraBox.myId);
      }
    }
    
    public int internalId
    {
      get { return _id; }
    }
     
    public string name
    {
      get { return _name;  }
    }
    
    public int section
    {
      get 
      {
        if (_myVeraBox == null)
        {
          return 0;
        }
        return _section + (VeraCommunication.IDMASK * _myVeraBox.myId);
      }
      set 
      {
        _section = (value % VeraCommunication.IDMASK);
      }
    }
    
    public override string ToString()
    {
      return name;
    }
  }
}

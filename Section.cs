/*
 * Created by SharpDevelop.
 * User: Bart
 * Date: 23-12-2011
 * Time: 21:05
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
  /// Description of Section.
  /// </summary>
  public class Section
  {
    public Section(XmlNode xn, int verabox)
    {
      _myVeraBox = VeraCommunication.Instance.boxes[verabox];
      if (xn != null)
      {
        Update(xn);
      }
    }
    
    public VeraHelper _helper = VeraHelper.Instance;
    
    private string    _name       = "";
    private int       _id         = 0;
    public  VeraBox   _myVeraBox  = null;
    
    public bool Update(XmlNode xn)
    {
      _name     = _helper.GetAttrAsString(xn, "name", _name);
      _id       = _helper.GetAttrAsInt   (xn, "id",   _id);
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
        return (VeraCommunication.IDMASK * _myVeraBox.myId) + _id;
      }
    }
    
    public int _internalId
    {
      get { return _id; }
    }
    
    public string name
    {
      get 
      {
        if (_myVeraBox == null)
        {
          return (_name == "" ? "unknown section" : _name);
        }
        return (_name == "" ? _myVeraBox.name : _name);
      }
    }

    public string longName
    {
      get 
      {
        if (_myVeraBox == null)
        {
          return _name;
        }
        return ((_myVeraBox.name != "" && _myVeraBox.name != "-") ? _myVeraBox.name + " : " : "") + _name;
      }
    }
    
    public override string ToString()
    {
      return name;
    }
  }
}

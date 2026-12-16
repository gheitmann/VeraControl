#region Copyright (C) 2005-2011 Team MediaPortal

// Copyright (C) 2005-2011 Team MediaPortal
// http://www.team-mediaportal.com
// 
// MediaPortal is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 2 of the License, or
// (at your option) any later version.
// 
// MediaPortal is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with MediaPortal. If not, see <http://www.gnu.org/licenses/>.

#endregion

using System;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using MediaPortal;
using MediaPortal.GUI;
using MediaPortal.Configuration;
using MediaPortal.UserInterface.Controls;
using MediaPortal.Profile;
using VeraControl.Properties;
using System.Net;
using System.Web.Script;
using System.Web.Script.Serialization;

namespace MediaPortal.GUI.VeraSetupForm
{
  public class VeraConnectionInfo
  {
    public string          fullname           = "";
    public string          IPaddress          = "127.0.0.1";
    public string          portnumber         = "3480";
    public string          username           = "";
    public string          password           = "";
    public string          serial             = "-1";
    public string          name               = "";
    public ConnectionType  connectionType     = ConnectionType.Auto;
  }
  
  public partial class VeraSetupForm : MPConfigForm
  {
    const   int MAXNUMOFBOXES  = 99;
    const   string ERRTXTSERIALNUMBER = "Serial number must be a number (<1000000000) and be unique!";
    private int _numOfBoxes    = 0;
    private VeraConnectionInfo [] _connectionInfo = new VeraConnectionInfo[MAXNUMOFBOXES];
    private int _currentIndex  = -1;
    
    public VeraSetupForm()
    {
      InitializeComponent();
      LoadSettings();
    }

    protected void LoadSettings()
    {
      using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.MPSettings())
      {
        // Get global settings first
        _numOfBoxes                = xmlreader.GetValueAsInt("veracontroller",    "NumOfBoxes",          0);
        refreshdelay.Text          = xmlreader.GetValueAsString("veracontroller", "maxrefreshdelay",     "60");
        enableSceneTrigger.Checked = xmlreader.GetValueAsBool("veracontroller",   "enableSceneTrigger",  false);
        autoSelectRoom.Checked     = xmlreader.GetValueAsBool("veracontroller",   "AutoSelectRoom",      true);
        
        if (_numOfBoxes == 0)
        { // Use old style connecttion setting
          _connectionInfo[0] = new VeraConnectionInfo();
          _connectionInfo[0].IPaddress      = xmlreader.GetValueAsString("veracontroller", "ipaddress",          "127.0.0.1");
          _connectionInfo[0].portnumber     = xmlreader.GetValueAsString("veracontroller", "portnumber",         "3480");
          _connectionInfo[0].connectionType = (xmlreader.GetValueAsBool ("veracontroller", "remoteConnected",    false) ?
                                               VeraControl.Properties.ConnectionType.RemoteOnly : VeraControl.Properties.ConnectionType.Auto);
          _connectionInfo[0].username       = xmlreader.GetValueAsString("veracontroller", "miosusername",       "");
          _connectionInfo[0].password       = xmlreader.GetValueAsString("veracontroller", "miospassword",       "");
          _connectionInfo[0].serial         = xmlreader.GetValueAsString("veracontroller", "serialnumber",       "1");
          
          _numOfBoxes++;
          constructFullname(0);
          boxSelector.Items.Add(_connectionInfo[0].fullname);
        }
        else
        {
          for (int i = 0; i < _numOfBoxes; i++)
          {
            _connectionInfo[i] = new VeraConnectionInfo();
            string id = "_" + i.ToString("00");
            _connectionInfo[i].IPaddress      = xmlreader.GetValueAsString("veracontroller", "ipaddress" + id,         "127.0.0.1");
            _connectionInfo[i].portnumber     = xmlreader.GetValueAsString("veracontroller", "portnumber" + id,        "3480");
            
            _connectionInfo[i].connectionType = (ConnectionType)xmlreader.GetValueAsInt("veracontroller",   "connectiontype" + id,     (int)ConnectionType.Auto);
            
            _connectionInfo[i].username       = xmlreader.GetValueAsString("veracontroller", "miosusername" + id,      "");
            _connectionInfo[i].password       = xmlreader.GetValueAsString("veracontroller", "miospassword" + id,      "");
            _connectionInfo[i].serial         = xmlreader.GetValueAsString("veracontroller", "serialnumber" + id,      getUniqueSerial());
            _connectionInfo[i].name           = xmlreader.GetValueAsString("veracontroller", "name" + id,              "");
            
            constructFullname(i);
            boxSelector.Items.Add(_connectionInfo[i].fullname);
          }
        }
      }
      setSelectedIndex( 0 );
      updateTextboxVisibility(false);
    }
    
    private void constructFullname(int boxno)
    {
      if (boxno < _numOfBoxes)
      {
        _connectionInfo[boxno].fullname = "#" + (boxno + 1).ToString("00") + " : " + _connectionInfo[boxno].name + " @ ";
        if (_connectionInfo[boxno].connectionType == ConnectionType.RemoteOnly)
        {
          _connectionInfo[boxno].fullname += "/" + _connectionInfo[boxno].username + "/xxx/" + _connectionInfo[boxno].serial;
        }
        else
        {
          _connectionInfo[boxno].fullname += _connectionInfo[boxno].IPaddress + ":" + _connectionInfo[boxno].portnumber;
        }
      }
    }

    private string getUniqueSerial()
    {
      int i = 1;
      while (!isSerialUnique(-1, i.ToString()))
      {
        i++;
      }
      
      return i.ToString();
    }
    
    private bool isSerialUnique(int boxnr, string serial)
    {
      if (serial == "-1" && boxnr >= 0 && boxnr < _numOfBoxes)
      {
        // we have a new box create unique serial
        _connectionInfo[boxnr].serial = getUniqueSerial();
        return true;
      }
      
      try
      {
        int newSerial = int.Parse(serial);
        if (newSerial.ToString() != serial || newSerial <= 0 || newSerial > 999999999)
        {
          // Not a number
          return false;
        }
      }
      catch
      {
        return false;
      }
      try {
        for (int i = 0; i < _numOfBoxes; i++)
        {
          if (_connectionInfo[i].serial == serial && i != boxnr)
          {
            return false;
          }
        }
      }
      catch
      {
      }
      return true;
    }
    
    private void setSelectedIndex(int idx)
    {
      _currentIndex = idx;
      boxSelector.SelectedIndex = idx;
    }
    
    private void removeBox(int boxno)
    {
      // We can't delete a box that is not there and we can't delete the last box
      if (boxno < _numOfBoxes && _numOfBoxes > 1)
      {
        // Move boxes with higher number over the deleted one
        for (int i = boxno; i < (_numOfBoxes - 1); i++)
        {
          _connectionInfo[i] = _connectionInfo[i + 1];
          
          // Create new name with new number
          constructFullname(i);
          boxSelector.Items[i] = _connectionInfo[i].fullname;
        }
        _numOfBoxes--;
        constructFullname(_numOfBoxes);
        boxSelector.Items[_numOfBoxes] = _connectionInfo[_numOfBoxes].fullname;
        
        boxSelector.Items.RemoveAt(_numOfBoxes);
        setSelectedIndex(boxno > 0 ? boxno - 1 : 0);
        updateTextboxVisibility(false);
      }
    }

    private void addBox(VeraConnectionInfo newBox)
    {
      // Check if this is really a new box, otherwise override information
      for (int i = 0 ; i < _numOfBoxes; i++)
      {
        // valid Serial number are != "-1" && != "" && != "0" && are longer the 2 digits (these are created ones)
        bool serialAvailable = (_connectionInfo[i].serial != ""  && newBox.serial != ""  &&
                                _connectionInfo[i].serial != "0" && newBox.serial != "0" && newBox.serial != "-1" &&
                                _connectionInfo[i].serial.Length > 2);
        // If we have a serial number, it has to be unique
        if ((serialAvailable  && _connectionInfo[i].serial == newBox.serial) ||
            (!serialAvailable && (_connectionInfo[i].IPaddress == newBox.IPaddress && _connectionInfo[i].portnumber == newBox.portnumber))
           )
        {
          // We've found a duplicate override information
          _connectionInfo[i] = newBox;
          if (!isSerialUnique(i, newBox.serial))
          {
            _connectionInfo[i].serial = getUniqueSerial();
          }
          constructFullname(i);
          
          setSelectedIndex( i );
          boxSelector.Items[i] = _connectionInfo[i].fullname;
          return;  // No need to search further exit function here
        }
      }
      
      // No duplicate found thus add it as a new entry
      _connectionInfo[_numOfBoxes] = newBox;
      _numOfBoxes++;
      
      // Validate the new box record
      if (!isSerialUnique(_numOfBoxes - 1, newBox.serial))
      {
        _connectionInfo[_numOfBoxes - 1].serial = getUniqueSerial();
      }
      constructFullname(_numOfBoxes - 1);
      boxSelector.Items.Add(_connectionInfo[_numOfBoxes - 1].fullname);

      setSelectedIndex(_numOfBoxes - 1);
      updateTextboxVisibility(false);
    }
    
    private void SaveSettings()
    {
      using (MediaPortal.Profile.Settings xmlWriter = new MediaPortal.Profile.MPSettings())
      {
        xmlWriter.SetValue("veracontroller", "NumOfBoxes",               _numOfBoxes);
        xmlWriter.SetValue("veracontroller", "maxrefreshdelay",          refreshdelay.Text);
        xmlWriter.SetValueAsBool("veracontroller", "enableSceneTrigger", enableSceneTrigger.Checked);
        xmlWriter.SetValueAsBool("veracontroller", "AutoSelectRoom",     autoSelectRoom.Checked);
        
        for (int i = 0; i < _numOfBoxes; i++)
        {
          string id = "_" + i.ToString("00");
          
          xmlWriter.SetValue("veracontroller", "ipaddress" + id,         _connectionInfo[i].IPaddress);
          xmlWriter.SetValue("veracontroller", "portnumber" + id,        _connectionInfo[i].portnumber);
          xmlWriter.SetValue("veracontroller", "connectiontype" + id,    _connectionInfo[i].connectionType);
          xmlWriter.SetValue("veracontroller", "miosusername" + id,      _connectionInfo[i].username);
          xmlWriter.SetValue("veracontroller", "miospassword" + id,      _connectionInfo[i].password);
          xmlWriter.SetValue("veracontroller", "serialnumber" + id,      _connectionInfo[i].serial);
          xmlWriter.SetValue("veracontroller", "name" + id,              _connectionInfo[i].name);
        }
      }
    }
    
    
    void ButtonFindClick(object sender, System.EventArgs e)
    {
      ConnectionResponse.Text = "Looking up";
      ConnectionResponse.Update();
      
      try {
        WebClient webClient = new WebClient();
        
        Uri url = new Uri("http://sta1.mios.com/locator_json.php?username=" + Username.Text + "&time=" + DateTime.Now.Ticks);
        webClient.DownloadStringCompleted += new DownloadStringCompletedEventHandler(OnAsyncCompletedSearchArgs);
        webClient.DownloadStringAsync(url);
        
        int        cnt    = 0;
        VeraHelper helper = new VeraHelper();
        long       time   = helper.GetSecondsSince1970();
        while (webClient.IsBusy)
        {
          if (time != helper.GetSecondsSince1970())
          {
            cnt++;
            time = helper.GetSecondsSince1970();
            ConnectionResponse.Text = "Looking up" + new string('.', cnt % 10);
            ConnectionResponse.Update();
          }
        }
      }
      catch
      {
        ConnectionResponse.Text = "Bad response";
      }
    }
    
    
    void OnAsyncCompletedSearchArgs(Object sender, DownloadStringCompletedEventArgs e)
    {
      if (!e.Cancelled && e.Error == null)
      {
        VeraConnectionInfo [] newinfo = new VeraConnectionInfo[MAXNUMOFBOXES];
        int foundBoxes = 0;
        ConnectionResponse.Text = "";
        
        Hashtable response = (Hashtable)JSON.JsonDecode(e.Result);

        string message   = "";
        foreach (Hashtable unit in (ArrayList)response["units"])
        {
          newinfo[foundBoxes] = new VeraConnectionInfo();
          
          string userstxt = "\n    Available users : ";
          foreach (String username in (System.Collections.ArrayList)unit["users"])
          {
            if (newinfo[foundBoxes].username == "")
            {
              newinfo[foundBoxes].username = username;
            }
            userstxt += " '" + username + "' ";
          }
          newinfo[foundBoxes].name     = (string)unit["name"];
          newinfo[foundBoxes].serial   = (string)unit["serialNumber"];
          
          message += (foundBoxes + 1).ToString() + ") Name '" + (string)unit["name"] + "'";
          if ((string)unit["ipAddress"] != "")
          {
            newinfo[foundBoxes].connectionType = VeraControl.Properties.ConnectionType.Auto;
            newinfo[foundBoxes].IPaddress      = (string)unit["ipAddress"];
            newinfo[foundBoxes].portnumber     = "3480";
            
            message += " @ local addres: " + (string)unit["ipAddress"] + ":3480";
          }
          else
          {
            newinfo[foundBoxes].connectionType  = VeraControl.Properties.ConnectionType.RemoteOnly;
            newinfo[foundBoxes].IPaddress       = "";
            newinfo[foundBoxes].portnumber      = "";
            
            message += " @ remote addres: " + (string)unit["active_server"] + "/" + newinfo[foundBoxes].username + "/xxx/" + (string)unit["serialNumber"];
          }
          message += userstxt + "\n\n";
          
          foundBoxes++;
        }
        message += "\nA total of " + foundBoxes + " Vera box(es) found";
        
        MessageBoxButtons btns = MessageBoxButtons.OK;
        MessageBoxIcon icon = MessageBoxIcon.Information;
        if (Username.Text == "")
        {
          message += "\n\nProviding a valid MIOS Username might help you to find also remote Vera Boxes";
        }

        if (foundBoxes >= 1)
        {
          message += "\n\nShould this information being used as your settings?";
          btns = MessageBoxButtons.YesNo;
          icon = MessageBoxIcon.Question;
        }
        if (MessageBox.Show(message, "Found Vera boxes for user: " + Username.Text, btns, icon) == DialogResult.Yes)
        {
          for (int i = 0; i < foundBoxes; i++)
          {
            addBox(newinfo[i]);
          }
          updateTextboxVisibility(false);
        }
      }
      else
      {
        MessageBox.Show(e.Error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        ConnectionResponse.Text = "ERR: Time out";
      }
      
    }
    
    private void OnClickOKButton(object sender, EventArgs e)
    {
      SaveSettings();
      Close();
    }

    private void OnClickCancelButton(object sender, EventArgs e)
    {
      Close();
    }
    
    void OnClickCheckConnection(object sender, EventArgs e)
    {
      ConnectionResponse.Text = "testing";
      ConnectionResponse.Update();
      
      try {
        WebClient webClient = new WebClient();
        
        string baseaddres;
        
        if (radioRemote.Checked)
        {
          baseaddres = "https://fwd" + ((Int16.Parse(SerialNumber.Text) % 1) == 1 ?  "1" : "2") + ".mios.com/" + Username.Text + "/" + Password.Text + "/" + SerialNumber.Text;
        }
        else
        {
          baseaddres = "http://" + IPaddress.Text + ":" + portnumber.Text;
        }
        
        Uri url = new Uri(baseaddres + "/data_request?id=lu_alive&time=" + DateTime.Now.Ticks);
        webClient.DownloadStringCompleted += new DownloadStringCompletedEventHandler(OnAsyncCompletedEventArgs);
        webClient.DownloadStringAsync(url);
        
        int        cnt    = 0;
        VeraHelper helper = new VeraHelper();
        long       time   = helper.GetSecondsSince1970();
        while (webClient.IsBusy)
        {
          if (time != helper.GetSecondsSince1970())
          {
            cnt++;
            time = helper.GetSecondsSince1970();
            ConnectionResponse.Text = "testing" + new string('.', cnt % 10);
            ConnectionResponse.Update();
          }
        }
      }
      catch
      {
        ConnectionResponse.Text = "Bad response";
      }
    }
    
    void OnAsyncCompletedEventArgs(Object sender, DownloadStringCompletedEventArgs e)
    {
      if (!e.Cancelled && e.Error == null)
      {
        if ((string)e.Result == "OK")
        {
          ConnectionResponse.Text = "- Ok -";
        }
        else
        {
          ConnectionResponse.Text = "Error";
          if ((string)e.Result != "")
          {
            MessageBox.Show((string)e.Result, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
          }
          else
          {
            MessageBox.Show("mios.com returned an empty string\n\nTip: local boxes should be addressed local not remotely", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
          }
        }
      }
      else
      {
        ConnectionResponse.Text = "ERR: Time out";
      }
    }
    
    void AddButtonClick(object sender, EventArgs e)
    {
      addBox(new VeraConnectionInfo());
    }
    
    void RemoveButtonClick(object sender, EventArgs e)
    {
      removeBox(boxSelector.SelectedIndex);
    }
    
    void BoxSelectorSelectedIndexChanged(object sender, EventArgs e)
    {
      if (boxSelector.SelectedIndex == _currentIndex)
      {
        return;
      }
      if (isSerialUnique(_currentIndex, SerialNumber.Text))
      {
        _currentIndex = boxSelector.SelectedIndex;
        updateTextboxVisibility(false);
      }
      else
      {
        MessageBox.Show(ERRTXTSERIALNUMBER, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        boxSelector.SelectedIndex = _currentIndex;
      }
    }
    
    void UsernameTextChanged(object sender, EventArgs e)
    {
      _connectionInfo[boxSelector.SelectedIndex].username = Username.Text;
    }
    
    void PasswordTextChanged(object sender, EventArgs e)
    {
      _connectionInfo[boxSelector.SelectedIndex].password =  Password.Text;
    }
    
    void SerialNumberLeave(object sender, EventArgs e)
    {
      if ( SerialNumber.Text != "-1" && isSerialUnique(boxSelector.SelectedIndex, SerialNumber.Text))
      {
        _connectionInfo[boxSelector.SelectedIndex].serial =  SerialNumber.Text;
      }
      else
      {
        MessageBox.Show(ERRTXTSERIALNUMBER, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        SerialNumber.Text = _connectionInfo[boxSelector.SelectedIndex].serial;
      }
    }
    
    void IPaddressTextChanged(object sender, EventArgs e)
    {
      _connectionInfo[boxSelector.SelectedIndex].IPaddress = IPaddress.Text;
    }
    
    void PortnumberTextChanged(object sender, EventArgs e)
    {
      _connectionInfo[boxSelector.SelectedIndex].portnumber = portnumber.Text;
    }
  }
}
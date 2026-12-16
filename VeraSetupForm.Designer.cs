namespace MediaPortal.GUI.VeraSetupForm
{
  partial class VeraSetupForm
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }
    
    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.btnOK = new System.Windows.Forms.Button();
      this.btnCancel = new System.Windows.Forms.Button();
      this.labelIPaddress = new System.Windows.Forms.Label();
      this.IPaddress = new System.Windows.Forms.TextBox();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.textName = new System.Windows.Forms.TextBox();
      this.label2 = new System.Windows.Forms.Label();
      this.radioAutoConn = new System.Windows.Forms.RadioButton();
      this.groupBoxLocal = new System.Windows.Forms.GroupBox();
      this.labelPortNumber = new System.Windows.Forms.Label();
      this.portnumber = new System.Windows.Forms.TextBox();
      this.groupBoxRemote = new System.Windows.Forms.GroupBox();
      this.buttonFind = new System.Windows.Forms.Button();
      this.labelSerialNumber = new System.Windows.Forms.Label();
      this.SerialNumber = new System.Windows.Forms.TextBox();
      this.Username = new System.Windows.Forms.TextBox();
      this.labelPassword = new System.Windows.Forms.Label();
      this.Password = new System.Windows.Forms.TextBox();
      this.labelUsername = new System.Windows.Forms.Label();
      this.RemoveButton = new System.Windows.Forms.Button();
      this.AddButton = new System.Windows.Forms.Button();
      this.boxSelector = new System.Windows.Forms.ComboBox();
      this.radioRemote = new System.Windows.Forms.RadioButton();
      this.ConnectionResponse = new System.Windows.Forms.Label();
      this.CheckConnection = new System.Windows.Forms.Button();
      this.radioLocal = new System.Windows.Forms.RadioButton();
      this.refreshdelay = new System.Windows.Forms.TextBox();
      this.groupBox2 = new System.Windows.Forms.GroupBox();
      this.autoSelectRoom = new System.Windows.Forms.CheckBox();
      this.enableSceneTrigger = new System.Windows.Forms.CheckBox();
      this.label1 = new System.Windows.Forms.Label();
      this.groupBox1.SuspendLayout();
      this.groupBoxLocal.SuspendLayout();
      this.groupBoxRemote.SuspendLayout();
      this.groupBox2.SuspendLayout();
      this.SuspendLayout();
      // 
      // btnOK
      // 
      this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.btnOK.Location = new System.Drawing.Point(27, 503);
      this.btnOK.Name = "btnOK";
      this.btnOK.Size = new System.Drawing.Size(75, 21);
      this.btnOK.TabIndex = 12;
      this.btnOK.Text = "&OK";
      this.btnOK.UseVisualStyleBackColor = true;
      this.btnOK.Click += new System.EventHandler(this.OnClickOKButton);
      // 
      // btnCancel
      // 
      this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point(229, 503);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(75, 21);
      this.btnCancel.TabIndex = 13;
      this.btnCancel.Text = "&Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler(this.OnClickCancelButton);
      // 
      // labelIPaddress
      // 
      this.labelIPaddress.AutoSize = true;
      this.labelIPaddress.Location = new System.Drawing.Point(10, 26);
      this.labelIPaddress.Name = "labelIPaddress";
      this.labelIPaddress.Size = new System.Drawing.Size(86, 13);
      this.labelIPaddress.TabIndex = 3;
      this.labelIPaddress.Text = "Local IP address";
      // 
      // IPaddress
      // 
      this.IPaddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.IPaddress.BackColor = System.Drawing.Color.Cornsilk;
      this.IPaddress.Location = new System.Drawing.Point(113, 23);
      this.IPaddress.Name = "IPaddress";
      this.IPaddress.Size = new System.Drawing.Size(155, 20);
      this.IPaddress.TabIndex = 3;
      this.IPaddress.Text = "127.0.0.1";
      this.IPaddress.TextChanged += new System.EventHandler(this.IPaddressTextChanged);
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.textName);
      this.groupBox1.Controls.Add(this.label2);
      this.groupBox1.Controls.Add(this.radioAutoConn);
      this.groupBox1.Controls.Add(this.groupBoxLocal);
      this.groupBox1.Controls.Add(this.groupBoxRemote);
      this.groupBox1.Controls.Add(this.RemoveButton);
      this.groupBox1.Controls.Add(this.AddButton);
      this.groupBox1.Controls.Add(this.boxSelector);
      this.groupBox1.Controls.Add(this.radioRemote);
      this.groupBox1.Controls.Add(this.ConnectionResponse);
      this.groupBox1.Controls.Add(this.CheckConnection);
      this.groupBox1.Controls.Add(this.radioLocal);
      this.groupBox1.Location = new System.Drawing.Point(12, 12);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(311, 364);
      this.groupBox1.TabIndex = 5;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Vera Box -setting";
      // 
      // textName
      // 
      this.textName.AcceptsTab = true;
      this.textName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.textName.BackColor = System.Drawing.Color.Cornsilk;
      this.textName.Location = new System.Drawing.Point(127, 101);
      this.textName.Name = "textName";
      this.textName.Size = new System.Drawing.Size(152, 20);
      this.textName.TabIndex = 23;
      this.textName.WordWrap = false;
      this.textName.TextChanged += new System.EventHandler(this.TextNameTextChanged);
      // 
      // label2
      // 
      this.label2.Location = new System.Drawing.Point(25, 103);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(93, 19);
      this.label2.TabIndex = 22;
      this.label2.Text = "Name:";
      // 
      // radioAutoConn
      // 
      this.radioAutoConn.Checked = true;
      this.radioAutoConn.Location = new System.Drawing.Point(14, 72);
      this.radioAutoConn.Name = "radioAutoConn";
      this.radioAutoConn.Size = new System.Drawing.Size(108, 24);
      this.radioAutoConn.TabIndex = 21;
      this.radioAutoConn.TabStop = true;
      this.radioAutoConn.Text = "Automatic conn.";
      this.radioAutoConn.UseVisualStyleBackColor = true;
      this.radioAutoConn.CheckedChanged += new System.EventHandler(this.RadioAutoConnCheckedChanged);
      // 
      // groupBoxLocal
      // 
      this.groupBoxLocal.Controls.Add(this.labelPortNumber);
      this.groupBoxLocal.Controls.Add(this.labelIPaddress);
      this.groupBoxLocal.Controls.Add(this.IPaddress);
      this.groupBoxLocal.Controls.Add(this.portnumber);
      this.groupBoxLocal.Location = new System.Drawing.Point(14, 235);
      this.groupBoxLocal.Name = "groupBoxLocal";
      this.groupBoxLocal.Size = new System.Drawing.Size(281, 80);
      this.groupBoxLocal.TabIndex = 20;
      this.groupBoxLocal.TabStop = false;
      this.groupBoxLocal.Text = "Local Connection Settings";
      // 
      // labelPortNumber
      // 
      this.labelPortNumber.AutoSize = true;
      this.labelPortNumber.Location = new System.Drawing.Point(10, 48);
      this.labelPortNumber.Name = "labelPortNumber";
      this.labelPortNumber.Size = new System.Drawing.Size(64, 13);
      this.labelPortNumber.TabIndex = 5;
      this.labelPortNumber.Text = "Port number";
      // 
      // portnumber
      // 
      this.portnumber.AcceptsTab = true;
      this.portnumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.portnumber.BackColor = System.Drawing.Color.Cornsilk;
      this.portnumber.Location = new System.Drawing.Point(113, 48);
      this.portnumber.Name = "portnumber";
      this.portnumber.Size = new System.Drawing.Size(155, 20);
      this.portnumber.TabIndex = 4;
      this.portnumber.Text = "3480";
      this.portnumber.TextChanged += new System.EventHandler(this.PortnumberTextChanged);
      // 
      // groupBoxRemote
      // 
      this.groupBoxRemote.Controls.Add(this.buttonFind);
      this.groupBoxRemote.Controls.Add(this.labelSerialNumber);
      this.groupBoxRemote.Controls.Add(this.SerialNumber);
      this.groupBoxRemote.Controls.Add(this.Username);
      this.groupBoxRemote.Controls.Add(this.labelPassword);
      this.groupBoxRemote.Controls.Add(this.Password);
      this.groupBoxRemote.Controls.Add(this.labelUsername);
      this.groupBoxRemote.Location = new System.Drawing.Point(14, 125);
      this.groupBoxRemote.Name = "groupBoxRemote";
      this.groupBoxRemote.Size = new System.Drawing.Size(281, 105);
      this.groupBoxRemote.TabIndex = 19;
      this.groupBoxRemote.TabStop = false;
      this.groupBoxRemote.Text = "Remote Connection Settings";
      // 
      // buttonFind
      // 
      this.buttonFind.Location = new System.Drawing.Point(208, 18);
      this.buttonFind.Name = "buttonFind";
      this.buttonFind.Size = new System.Drawing.Size(57, 23);
      this.buttonFind.TabIndex = 2;
      this.buttonFind.Text = "Look up";
      this.buttonFind.UseVisualStyleBackColor = true;
      this.buttonFind.Click += new System.EventHandler(this.ButtonFindClick);
      // 
      // labelSerialNumber
      // 
      this.labelSerialNumber.AutoSize = true;
      this.labelSerialNumber.Location = new System.Drawing.Point(11, 76);
      this.labelSerialNumber.Name = "labelSerialNumber";
      this.labelSerialNumber.Size = new System.Drawing.Size(93, 13);
      this.labelSerialNumber.TabIndex = 9;
      this.labelSerialNumber.Text = "Serial no Vera box";
      // 
      // SerialNumber
      // 
      this.SerialNumber.AcceptsTab = true;
      this.SerialNumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.SerialNumber.BackColor = System.Drawing.Color.Cornsilk;
      this.SerialNumber.Enabled = false;
      this.SerialNumber.Location = new System.Drawing.Point(114, 73);
      this.SerialNumber.Name = "SerialNumber";
      this.SerialNumber.Size = new System.Drawing.Size(152, 20);
      this.SerialNumber.TabIndex = 7;
      this.SerialNumber.Text = "-1";
      this.SerialNumber.WordWrap = false;
      this.SerialNumber.Leave += new System.EventHandler(this.SerialNumberLeave);
      // 
      // Username
      // 
      this.Username.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.Username.BackColor = System.Drawing.Color.Cornsilk;
      this.Username.Location = new System.Drawing.Point(114, 21);
      this.Username.Name = "Username";
      this.Username.Size = new System.Drawing.Size(87, 20);
      this.Username.TabIndex = 5;
      this.Username.TextChanged += new System.EventHandler(this.UsernameTextChanged);
      // 
      // labelPassword
      // 
      this.labelPassword.AutoSize = true;
      this.labelPassword.Location = new System.Drawing.Point(11, 50);
      this.labelPassword.Name = "labelPassword";
      this.labelPassword.Size = new System.Drawing.Size(83, 13);
      this.labelPassword.TabIndex = 13;
      this.labelPassword.Text = "MIOS Password";
      // 
      // Password
      // 
      this.Password.AcceptsTab = true;
      this.Password.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.Password.BackColor = System.Drawing.Color.Cornsilk;
      this.Password.Location = new System.Drawing.Point(114, 47);
      this.Password.Name = "Password";
      this.Password.Size = new System.Drawing.Size(152, 20);
      this.Password.TabIndex = 6;
      this.Password.UseSystemPasswordChar = true;
      this.Password.TextChanged += new System.EventHandler(this.PasswordTextChanged);
      // 
      // labelUsername
      // 
      this.labelUsername.AutoSize = true;
      this.labelUsername.Location = new System.Drawing.Point(11, 24);
      this.labelUsername.Name = "labelUsername";
      this.labelUsername.Size = new System.Drawing.Size(85, 13);
      this.labelUsername.TabIndex = 15;
      this.labelUsername.Text = "MIOS Username";
      // 
      // RemoveButton
      // 
      this.RemoveButton.Location = new System.Drawing.Point(156, 47);
      this.RemoveButton.Name = "RemoveButton";
      this.RemoveButton.Size = new System.Drawing.Size(134, 23);
      this.RemoveButton.TabIndex = 18;
      this.RemoveButton.Text = "Remove This Vera Box";
      this.RemoveButton.UseVisualStyleBackColor = true;
      this.RemoveButton.Click += new System.EventHandler(this.RemoveButtonClick);
      // 
      // AddButton
      // 
      this.AddButton.Location = new System.Drawing.Point(14, 47);
      this.AddButton.Name = "AddButton";
      this.AddButton.Size = new System.Drawing.Size(135, 23);
      this.AddButton.TabIndex = 17;
      this.AddButton.Text = "Add Extra Vera Box";
      this.AddButton.UseVisualStyleBackColor = true;
      this.AddButton.Click += new System.EventHandler(this.AddButtonClick);
      // 
      // boxSelector
      // 
      this.boxSelector.FormattingEnabled = true;
      this.boxSelector.Location = new System.Drawing.Point(15, 20);
      this.boxSelector.Name = "boxSelector";
      this.boxSelector.Size = new System.Drawing.Size(274, 21);
      this.boxSelector.TabIndex = 16;
      this.boxSelector.SelectedIndexChanged += new System.EventHandler(this.BoxSelectorSelectedIndexChanged);
      // 
      // radioRemote
      // 
      this.radioRemote.Location = new System.Drawing.Point(213, 72);
      this.radioRemote.Name = "radioRemote";
      this.radioRemote.Size = new System.Drawing.Size(86, 24);
      this.radioRemote.TabIndex = 1;
      this.radioRemote.Text = "Remote only";
      this.radioRemote.UseVisualStyleBackColor = true;
      this.radioRemote.CheckedChanged += new System.EventHandler(this.RadioRemoteCheckedChanged);
      // 
      // ConnectionResponse
      // 
      this.ConnectionResponse.Location = new System.Drawing.Point(156, 328);
      this.ConnectionResponse.Name = "ConnectionResponse";
      this.ConnectionResponse.Size = new System.Drawing.Size(123, 19);
      this.ConnectionResponse.TabIndex = 7;
      // 
      // CheckConnection
      // 
      this.CheckConnection.Location = new System.Drawing.Point(14, 326);
      this.CheckConnection.Name = "CheckConnection";
      this.CheckConnection.Size = new System.Drawing.Size(135, 24);
      this.CheckConnection.TabIndex = 9;
      this.CheckConnection.Text = "Check Connection";
      this.CheckConnection.UseVisualStyleBackColor = true;
      this.CheckConnection.Click += new System.EventHandler(this.OnClickCheckConnection);
      // 
      // radioLocal
      // 
      this.radioLocal.Location = new System.Drawing.Point(128, 72);
      this.radioLocal.Name = "radioLocal";
      this.radioLocal.Size = new System.Drawing.Size(74, 24);
      this.radioLocal.TabIndex = 1;
      this.radioLocal.Text = "Local only";
      this.radioLocal.UseVisualStyleBackColor = true;
      this.radioLocal.CheckedChanged += new System.EventHandler(this.RadioLocalCheckedChanged);
      // 
      // refreshdelay
      // 
      this.refreshdelay.AcceptsTab = true;
      this.refreshdelay.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.refreshdelay.BackColor = System.Drawing.Color.Cornsilk;
      this.refreshdelay.Location = new System.Drawing.Point(206, 21);
      this.refreshdelay.Name = "refreshdelay";
      this.refreshdelay.Size = new System.Drawing.Size(83, 20);
      this.refreshdelay.TabIndex = 10;
      this.refreshdelay.Text = "60";
      // 
      // groupBox2
      // 
      this.groupBox2.Controls.Add(this.autoSelectRoom);
      this.groupBox2.Controls.Add(this.enableSceneTrigger);
      this.groupBox2.Controls.Add(this.refreshdelay);
      this.groupBox2.Controls.Add(this.label1);
      this.groupBox2.Location = new System.Drawing.Point(12, 382);
      this.groupBox2.Name = "groupBox2";
      this.groupBox2.Size = new System.Drawing.Size(311, 110);
      this.groupBox2.TabIndex = 8;
      this.groupBox2.TabStop = false;
      this.groupBox2.Text = "Plug in settings";
      // 
      // autoSelectRoom
      // 
      this.autoSelectRoom.Checked = true;
      this.autoSelectRoom.CheckState = System.Windows.Forms.CheckState.Checked;
      this.autoSelectRoom.Location = new System.Drawing.Point(20, 77);
      this.autoSelectRoom.Name = "autoSelectRoom";
      this.autoSelectRoom.Size = new System.Drawing.Size(270, 24);
      this.autoSelectRoom.TabIndex = 12;
      this.autoSelectRoom.Text = "Show devices in selected room immediately";
      this.autoSelectRoom.UseVisualStyleBackColor = true;
      // 
      // enableSceneTrigger
      // 
      this.enableSceneTrigger.Location = new System.Drawing.Point(20, 47);
      this.enableSceneTrigger.Name = "enableSceneTrigger";
      this.enableSceneTrigger.Size = new System.Drawing.Size(207, 24);
      this.enableSceneTrigger.TabIndex = 11;
      this.enableSceneTrigger.Text = "Enable scene triggers";
      this.enableSceneTrigger.UseVisualStyleBackColor = true;
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(17, 24);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(138, 13);
      this.label1.TabIndex = 7;
      this.label1.Text = "Max. refresh status delay (s)";
      // 
      // VeraSetupForm
      // 
      this.AcceptButton = this.btnOK;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnCancel;
      this.ClientSize = new System.Drawing.Size(332, 537);
      this.Controls.Add(this.groupBox2);
      this.Controls.Add(this.groupBox1);
      this.Controls.Add(this.btnCancel);
      this.Controls.Add(this.btnOK);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.Name = "VeraSetupForm";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = " Vera Controller - Setup";
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.groupBoxLocal.ResumeLayout(false);
      this.groupBoxLocal.PerformLayout();
      this.groupBoxRemote.ResumeLayout(false);
      this.groupBoxRemote.PerformLayout();
      this.groupBox2.ResumeLayout(false);
      this.groupBox2.PerformLayout();
      this.ResumeLayout(false);
    }
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox textName;
    private System.Windows.Forms.RadioButton radioAutoConn;
    private System.Windows.Forms.GroupBox groupBoxRemote;
    private System.Windows.Forms.GroupBox groupBoxLocal;
    private System.Windows.Forms.ComboBox boxSelector;
    private System.Windows.Forms.Button AddButton;
    private System.Windows.Forms.Button RemoveButton;
    private System.Windows.Forms.CheckBox autoSelectRoom;
    private System.Windows.Forms.Button buttonFind;
    private System.Windows.Forms.RadioButton radioLocal;
    private System.Windows.Forms.RadioButton radioRemote;
    private System.Windows.Forms.TextBox SerialNumber;
    private System.Windows.Forms.Label labelSerialNumber;
    private System.Windows.Forms.TextBox Password;
    private System.Windows.Forms.Label labelPassword;
    private System.Windows.Forms.TextBox Username;
    private System.Windows.Forms.Label labelUsername;
    private System.Windows.Forms.Label ConnectionResponse;
    private System.Windows.Forms.Button CheckConnection;
    private System.Windows.Forms.CheckBox enableSceneTrigger;
    private System.Windows.Forms.GroupBox groupBox2;
    private System.Windows.Forms.TextBox refreshdelay;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox portnumber;
    private System.Windows.Forms.Label labelPortNumber;
    private System.Windows.Forms.Button btnOK;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.TextBox IPaddress;
    private System.Windows.Forms.Label labelIPaddress;
    private System.Windows.Forms.GroupBox groupBox1;

    #endregion
    
    void updateTextboxVisibility(bool radioUpdate)
    {
      int i = 0;
      try {
        i = boxSelector.SelectedIndex;
        
        if (radioUpdate)
        {
          _connectionInfo[i].connectionType = (radioRemote.Checked ? VeraControl.Properties.ConnectionType.RemoteOnly :
                                               (radioLocal.Checked ? VeraControl.Properties.ConnectionType.LocalOnly : VeraControl.Properties.ConnectionType.Auto));
        }
        textName.Text             = _connectionInfo[i].name;
        IPaddress.Text            = _connectionInfo[i].IPaddress;
        portnumber.Text           = _connectionInfo[i].portnumber;
        radioRemote.Checked       = (_connectionInfo[i].connectionType == VeraControl.Properties.ConnectionType.RemoteOnly);
        radioLocal.Checked        = (_connectionInfo[i].connectionType == VeraControl.Properties.ConnectionType.LocalOnly);
        radioAutoConn.Checked     = (_connectionInfo[i].connectionType == VeraControl.Properties.ConnectionType.Auto);
        Username.Text             = _connectionInfo[i].username;
        Password.Text             = _connectionInfo[i].password;
        SerialNumber.Text         = _connectionInfo[i].serial;
        
        groupBoxLocal.Enabled     = (_connectionInfo[i].connectionType != VeraControl.Properties.ConnectionType.RemoteOnly);

        labelUsername.Enabled     = (_connectionInfo[i].connectionType != VeraControl.Properties.ConnectionType.LocalOnly);
        Username.Enabled          = (_connectionInfo[i].connectionType != VeraControl.Properties.ConnectionType.LocalOnly);
        labelPassword.Enabled     = (_connectionInfo[i].connectionType != VeraControl.Properties.ConnectionType.LocalOnly);
        Password.Enabled          = (_connectionInfo[i].connectionType != VeraControl.Properties.ConnectionType.LocalOnly);
        labelSerialNumber.Enabled = (_connectionInfo[i].connectionType != VeraControl.Properties.ConnectionType.LocalOnly);
        SerialNumber.Enabled      = (_connectionInfo[i].connectionType != VeraControl.Properties.ConnectionType.LocalOnly);
      }
      catch
      {  // Do nothing appearantly this list was not filled yet...
        System.Windows.Forms.MessageBox.Show("Invalid index " + i, "Error");
      }
    }
    
    void RadioRemoteCheckedChanged(object sender, System.EventArgs e)
    {
      updateTextboxVisibility(true);
    }
    
    void RadioLocalCheckedChanged(object sender, System.EventArgs e)
    {
      updateTextboxVisibility(true);
    }
    
    void RadioAutoConnCheckedChanged(object sender, System.EventArgs e)
    {
      updateTextboxVisibility(true);
    }
    
    void TextNameTextChanged(object sender, System.EventArgs e)
    {
      _connectionInfo[boxSelector.SelectedIndex].name = textName.Text;
      constructFullname(boxSelector.SelectedIndex);
      boxSelector.Items[boxSelector.SelectedIndex] = _connectionInfo[boxSelector.SelectedIndex].fullname;
    }
  }
}
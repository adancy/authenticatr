namespace Authenticatr.Admin {
    partial class AdvancedSettings {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.grpRADIUSSettings = new System.Windows.Forms.GroupBox();
            this.txtRADIUSSharedKey = new System.Windows.Forms.TextBox();
            this.lblRADIUSSharedKey = new System.Windows.Forms.Label();
            this.radRADIUSAnyIP = new System.Windows.Forms.RadioButton();
            this.radRADIUSLocalhost = new System.Windows.Forms.RadioButton();
            this.lblRADIUSPortNotes = new System.Windows.Forms.Label();
            this.numRADIUSPort = new System.Windows.Forms.NumericUpDown();
            this.lblRADIUSPort = new System.Windows.Forms.Label();
            this.grpWebAPISettings = new System.Windows.Forms.GroupBox();
            this.radWebAPIAll = new System.Windows.Forms.RadioButton();
            this.radWebAPILocalhost = new System.Windows.Forms.RadioButton();
            this.lblWebAPIPortDetails = new System.Windows.Forms.Label();
            this.numWebAPIPort = new System.Windows.Forms.NumericUpDown();
            this.lblWebAPIPort = new System.Windows.Forms.Label();
            this.cmdUpdate = new System.Windows.Forms.Button();
            this.cmdCancel = new System.Windows.Forms.Button();
            this.grpRADIUSProxy = new System.Windows.Forms.GroupBox();
            this.txtProxyRADIUSSharedKey = new System.Windows.Forms.TextBox();
            this.lblProxyRADIUSSharedKey = new System.Windows.Forms.Label();
            this.numProxyRADIUSPort = new System.Windows.Forms.NumericUpDown();
            this.lblProxyRADIUSPort = new System.Windows.Forms.Label();
            this.txtProxyRADIUSServer = new System.Windows.Forms.TextBox();
            this.lblProxyRADIUSServer = new System.Windows.Forms.Label();
            this.chkProxyUnmatchedRADIUS = new System.Windows.Forms.CheckBox();
            this.grpTOTPSettings = new System.Windows.Forms.GroupBox();
            this.numNoPermittedWindows = new System.Windows.Forms.NumericUpDown();
            this.lblNumberPermittedWindows = new System.Windows.Forms.Label();
            this.numRADIUSAccountingPort = new System.Windows.Forms.NumericUpDown();
            this.lblRADIUSAccountingPort = new System.Windows.Forms.Label();
            this.grpRADIUSSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRADIUSPort)).BeginInit();
            this.grpWebAPISettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numWebAPIPort)).BeginInit();
            this.grpRADIUSProxy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numProxyRADIUSPort)).BeginInit();
            this.grpTOTPSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNoPermittedWindows)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRADIUSAccountingPort)).BeginInit();
            this.SuspendLayout();
            // 
            // grpRADIUSSettings
            // 
            this.grpRADIUSSettings.Controls.Add(this.numRADIUSAccountingPort);
            this.grpRADIUSSettings.Controls.Add(this.lblRADIUSAccountingPort);
            this.grpRADIUSSettings.Controls.Add(this.txtRADIUSSharedKey);
            this.grpRADIUSSettings.Controls.Add(this.lblRADIUSSharedKey);
            this.grpRADIUSSettings.Controls.Add(this.radRADIUSAnyIP);
            this.grpRADIUSSettings.Controls.Add(this.radRADIUSLocalhost);
            this.grpRADIUSSettings.Controls.Add(this.lblRADIUSPortNotes);
            this.grpRADIUSSettings.Controls.Add(this.numRADIUSPort);
            this.grpRADIUSSettings.Controls.Add(this.lblRADIUSPort);
            this.grpRADIUSSettings.Location = new System.Drawing.Point(12, 12);
            this.grpRADIUSSettings.Name = "grpRADIUSSettings";
            this.grpRADIUSSettings.Size = new System.Drawing.Size(515, 134);
            this.grpRADIUSSettings.TabIndex = 0;
            this.grpRADIUSSettings.TabStop = false;
            this.grpRADIUSSettings.Text = "RADIUS Advanced Settings";
            // 
            // txtRADIUSSharedKey
            // 
            this.txtRADIUSSharedKey.Location = new System.Drawing.Point(400, 25);
            this.txtRADIUSSharedKey.Name = "txtRADIUSSharedKey";
            this.txtRADIUSSharedKey.Size = new System.Drawing.Size(109, 20);
            this.txtRADIUSSharedKey.TabIndex = 6;
            // 
            // lblRADIUSSharedKey
            // 
            this.lblRADIUSSharedKey.AutoSize = true;
            this.lblRADIUSSharedKey.Location = new System.Drawing.Point(332, 28);
            this.lblRADIUSSharedKey.Name = "lblRADIUSSharedKey";
            this.lblRADIUSSharedKey.Size = new System.Drawing.Size(62, 13);
            this.lblRADIUSSharedKey.TabIndex = 5;
            this.lblRADIUSSharedKey.Text = "Shared Key";
            // 
            // radRADIUSAnyIP
            // 
            this.radRADIUSAnyIP.AutoSize = true;
            this.radRADIUSAnyIP.Checked = true;
            this.radRADIUSAnyIP.Location = new System.Drawing.Point(174, 102);
            this.radRADIUSAnyIP.Name = "radRADIUSAnyIP";
            this.radRADIUSAnyIP.Size = new System.Drawing.Size(146, 17);
            this.radRADIUSAnyIP.TabIndex = 4;
            this.radRADIUSAnyIP.TabStop = true;
            this.radRADIUSAnyIP.Text = "Listen on any available IP";
            this.radRADIUSAnyIP.UseVisualStyleBackColor = true;
            // 
            // radRADIUSLocalhost
            // 
            this.radRADIUSLocalhost.AutoSize = true;
            this.radRADIUSLocalhost.Location = new System.Drawing.Point(18, 102);
            this.radRADIUSLocalhost.Name = "radRADIUSLocalhost";
            this.radRADIUSLocalhost.Size = new System.Drawing.Size(135, 17);
            this.radRADIUSLocalhost.TabIndex = 3;
            this.radRADIUSLocalhost.Text = "Listen on localhost only";
            this.radRADIUSLocalhost.UseVisualStyleBackColor = true;
            // 
            // lblRADIUSPortNotes
            // 
            this.lblRADIUSPortNotes.Location = new System.Drawing.Point(18, 58);
            this.lblRADIUSPortNotes.Name = "lblRADIUSPortNotes";
            this.lblRADIUSPortNotes.Size = new System.Drawing.Size(291, 31);
            this.lblRADIUSPortNotes.TabIndex = 2;
            this.lblRADIUSPortNotes.Text = "NB. We do not recommend changing the RADIUS port to anything other than 1812 or 1" +
    "645";
            // 
            // numRADIUSPort
            // 
            this.numRADIUSPort.Location = new System.Drawing.Point(86, 25);
            this.numRADIUSPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numRADIUSPort.Name = "numRADIUSPort";
            this.numRADIUSPort.Size = new System.Drawing.Size(84, 20);
            this.numRADIUSPort.TabIndex = 1;
            this.numRADIUSPort.Value = new decimal(new int[] {
            1645,
            0,
            0,
            0});
            this.numRADIUSPort.ValueChanged += new System.EventHandler(this.numRADIUSPort_ValueChanged);
            // 
            // lblRADIUSPort
            // 
            this.lblRADIUSPort.AutoSize = true;
            this.lblRADIUSPort.Location = new System.Drawing.Point(15, 27);
            this.lblRADIUSPort.Name = "lblRADIUSPort";
            this.lblRADIUSPort.Size = new System.Drawing.Size(70, 13);
            this.lblRADIUSPort.TabIndex = 0;
            this.lblRADIUSPort.Text = "RADIUS Port";
            // 
            // grpWebAPISettings
            // 
            this.grpWebAPISettings.Controls.Add(this.radWebAPIAll);
            this.grpWebAPISettings.Controls.Add(this.radWebAPILocalhost);
            this.grpWebAPISettings.Controls.Add(this.lblWebAPIPortDetails);
            this.grpWebAPISettings.Controls.Add(this.numWebAPIPort);
            this.grpWebAPISettings.Controls.Add(this.lblWebAPIPort);
            this.grpWebAPISettings.Location = new System.Drawing.Point(12, 261);
            this.grpWebAPISettings.Name = "grpWebAPISettings";
            this.grpWebAPISettings.Size = new System.Drawing.Size(515, 118);
            this.grpWebAPISettings.TabIndex = 1;
            this.grpWebAPISettings.TabStop = false;
            this.grpWebAPISettings.Text = "Web API Advanced Settings";
            // 
            // radWebAPIAll
            // 
            this.radWebAPIAll.AutoSize = true;
            this.radWebAPIAll.Checked = true;
            this.radWebAPIAll.Location = new System.Drawing.Point(174, 90);
            this.radWebAPIAll.Name = "radWebAPIAll";
            this.radWebAPIAll.Size = new System.Drawing.Size(146, 17);
            this.radWebAPIAll.TabIndex = 4;
            this.radWebAPIAll.TabStop = true;
            this.radWebAPIAll.Text = "Listen on any available IP";
            this.radWebAPIAll.UseVisualStyleBackColor = true;
            // 
            // radWebAPILocalhost
            // 
            this.radWebAPILocalhost.AutoSize = true;
            this.radWebAPILocalhost.Location = new System.Drawing.Point(18, 90);
            this.radWebAPILocalhost.Name = "radWebAPILocalhost";
            this.radWebAPILocalhost.Size = new System.Drawing.Size(135, 17);
            this.radWebAPILocalhost.TabIndex = 3;
            this.radWebAPILocalhost.Text = "Listen on localhost only";
            this.radWebAPILocalhost.UseVisualStyleBackColor = true;
            // 
            // lblWebAPIPortDetails
            // 
            this.lblWebAPIPortDetails.Location = new System.Drawing.Point(18, 56);
            this.lblWebAPIPortDetails.Name = "lblWebAPIPortDetails";
            this.lblWebAPIPortDetails.Size = new System.Drawing.Size(291, 31);
            this.lblWebAPIPortDetails.TabIndex = 2;
            this.lblWebAPIPortDetails.Text = "NB. The chosen port must not already be in use. If you are not running a webserve" +
    "r you may use ports 80 or 8080";
            // 
            // numWebAPIPort
            // 
            this.numWebAPIPort.Location = new System.Drawing.Point(114, 23);
            this.numWebAPIPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numWebAPIPort.Name = "numWebAPIPort";
            this.numWebAPIPort.Size = new System.Drawing.Size(84, 20);
            this.numWebAPIPort.TabIndex = 1;
            this.numWebAPIPort.Value = new decimal(new int[] {
            1888,
            0,
            0,
            0});
            this.numWebAPIPort.ValueChanged += new System.EventHandler(this.numWebAPIPort_ValueChanged);
            // 
            // lblWebAPIPort
            // 
            this.lblWebAPIPort.AutoSize = true;
            this.lblWebAPIPort.Location = new System.Drawing.Point(15, 25);
            this.lblWebAPIPort.Name = "lblWebAPIPort";
            this.lblWebAPIPort.Size = new System.Drawing.Size(72, 13);
            this.lblWebAPIPort.TabIndex = 0;
            this.lblWebAPIPort.Text = "Web API Port";
            // 
            // cmdUpdate
            // 
            this.cmdUpdate.Location = new System.Drawing.Point(171, 453);
            this.cmdUpdate.Name = "cmdUpdate";
            this.cmdUpdate.Size = new System.Drawing.Size(75, 23);
            this.cmdUpdate.TabIndex = 2;
            this.cmdUpdate.Text = "&Update";
            this.cmdUpdate.UseVisualStyleBackColor = true;
            this.cmdUpdate.Click += new System.EventHandler(this.cmdUpdate_Click);
            // 
            // cmdCancel
            // 
            this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdCancel.Location = new System.Drawing.Point(296, 453);
            this.cmdCancel.Name = "cmdCancel";
            this.cmdCancel.Size = new System.Drawing.Size(75, 23);
            this.cmdCancel.TabIndex = 3;
            this.cmdCancel.Text = "&Cancel";
            this.cmdCancel.UseVisualStyleBackColor = true;
            this.cmdCancel.Click += new System.EventHandler(this.cmdCancel_Click);
            // 
            // grpRADIUSProxy
            // 
            this.grpRADIUSProxy.Controls.Add(this.txtProxyRADIUSSharedKey);
            this.grpRADIUSProxy.Controls.Add(this.lblProxyRADIUSSharedKey);
            this.grpRADIUSProxy.Controls.Add(this.numProxyRADIUSPort);
            this.grpRADIUSProxy.Controls.Add(this.lblProxyRADIUSPort);
            this.grpRADIUSProxy.Controls.Add(this.txtProxyRADIUSServer);
            this.grpRADIUSProxy.Controls.Add(this.lblProxyRADIUSServer);
            this.grpRADIUSProxy.Controls.Add(this.chkProxyUnmatchedRADIUS);
            this.grpRADIUSProxy.Location = new System.Drawing.Point(12, 154);
            this.grpRADIUSProxy.Name = "grpRADIUSProxy";
            this.grpRADIUSProxy.Size = new System.Drawing.Size(514, 101);
            this.grpRADIUSProxy.TabIndex = 4;
            this.grpRADIUSProxy.TabStop = false;
            this.grpRADIUSProxy.Text = "RADIUS Proxy Advanced Settings";
            // 
            // txtProxyRADIUSSharedKey
            // 
            this.txtProxyRADIUSSharedKey.Location = new System.Drawing.Point(159, 75);
            this.txtProxyRADIUSSharedKey.Name = "txtProxyRADIUSSharedKey";
            this.txtProxyRADIUSSharedKey.Size = new System.Drawing.Size(136, 20);
            this.txtProxyRADIUSSharedKey.TabIndex = 8;
            // 
            // lblProxyRADIUSSharedKey
            // 
            this.lblProxyRADIUSSharedKey.AutoSize = true;
            this.lblProxyRADIUSSharedKey.Location = new System.Drawing.Point(18, 78);
            this.lblProxyRADIUSSharedKey.Name = "lblProxyRADIUSSharedKey";
            this.lblProxyRADIUSSharedKey.Size = new System.Drawing.Size(135, 13);
            this.lblProxyRADIUSSharedKey.TabIndex = 7;
            this.lblProxyRADIUSSharedKey.Text = "Proxy RADIUS Shared Key";
            // 
            // numProxyRADIUSPort
            // 
            this.numProxyRADIUSPort.Location = new System.Drawing.Point(297, 52);
            this.numProxyRADIUSPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numProxyRADIUSPort.Name = "numProxyRADIUSPort";
            this.numProxyRADIUSPort.Size = new System.Drawing.Size(84, 20);
            this.numProxyRADIUSPort.TabIndex = 4;
            this.numProxyRADIUSPort.Value = new decimal(new int[] {
            1645,
            0,
            0,
            0});
            // 
            // lblProxyRADIUSPort
            // 
            this.lblProxyRADIUSPort.AutoSize = true;
            this.lblProxyRADIUSPort.Location = new System.Drawing.Point(265, 55);
            this.lblProxyRADIUSPort.Name = "lblProxyRADIUSPort";
            this.lblProxyRADIUSPort.Size = new System.Drawing.Size(26, 13);
            this.lblProxyRADIUSPort.TabIndex = 3;
            this.lblProxyRADIUSPort.Text = "Port";
            // 
            // txtProxyRADIUSServer
            // 
            this.txtProxyRADIUSServer.Location = new System.Drawing.Point(159, 52);
            this.txtProxyRADIUSServer.Name = "txtProxyRADIUSServer";
            this.txtProxyRADIUSServer.Size = new System.Drawing.Size(100, 20);
            this.txtProxyRADIUSServer.TabIndex = 2;
            // 
            // lblProxyRADIUSServer
            // 
            this.lblProxyRADIUSServer.AutoSize = true;
            this.lblProxyRADIUSServer.Location = new System.Drawing.Point(18, 55);
            this.lblProxyRADIUSServer.Name = "lblProxyRADIUSServer";
            this.lblProxyRADIUSServer.Size = new System.Drawing.Size(111, 13);
            this.lblProxyRADIUSServer.TabIndex = 1;
            this.lblProxyRADIUSServer.Text = "Proxy RADIUS Server";
            // 
            // chkProxyUnmatchedRADIUS
            // 
            this.chkProxyUnmatchedRADIUS.AutoSize = true;
            this.chkProxyUnmatchedRADIUS.Location = new System.Drawing.Point(18, 25);
            this.chkProxyUnmatchedRADIUS.Name = "chkProxyUnmatchedRADIUS";
            this.chkProxyUnmatchedRADIUS.Size = new System.Drawing.Size(195, 17);
            this.chkProxyUnmatchedRADIUS.TabIndex = 0;
            this.chkProxyUnmatchedRADIUS.Text = "Proxy unmatched RADIUS requests";
            this.chkProxyUnmatchedRADIUS.UseVisualStyleBackColor = true;
            // 
            // grpTOTPSettings
            // 
            this.grpTOTPSettings.Controls.Add(this.numNoPermittedWindows);
            this.grpTOTPSettings.Controls.Add(this.lblNumberPermittedWindows);
            this.grpTOTPSettings.Location = new System.Drawing.Point(10, 385);
            this.grpTOTPSettings.Name = "grpTOTPSettings";
            this.grpTOTPSettings.Size = new System.Drawing.Size(516, 62);
            this.grpTOTPSettings.TabIndex = 5;
            this.grpTOTPSettings.TabStop = false;
            this.grpTOTPSettings.Text = "TOTP Settings";
            // 
            // numNoPermittedWindows
            // 
            this.numNoPermittedWindows.Location = new System.Drawing.Point(202, 22);
            this.numNoPermittedWindows.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numNoPermittedWindows.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numNoPermittedWindows.Name = "numNoPermittedWindows";
            this.numNoPermittedWindows.Size = new System.Drawing.Size(45, 20);
            this.numNoPermittedWindows.TabIndex = 3;
            this.numNoPermittedWindows.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblNumberPermittedWindows
            // 
            this.lblNumberPermittedWindows.AutoSize = true;
            this.lblNumberPermittedWindows.Location = new System.Drawing.Point(20, 24);
            this.lblNumberPermittedWindows.Name = "lblNumberPermittedWindows";
            this.lblNumberPermittedWindows.Size = new System.Drawing.Size(152, 13);
            this.lblNumberPermittedWindows.TabIndex = 2;
            this.lblNumberPermittedWindows.Text = "Number of permitted time steps";
            // 
            // numRADIUSAccountingPort
            // 
            this.numRADIUSAccountingPort.Location = new System.Drawing.Point(238, 25);
            this.numRADIUSAccountingPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numRADIUSAccountingPort.Name = "numRADIUSAccountingPort";
            this.numRADIUSAccountingPort.Size = new System.Drawing.Size(84, 20);
            this.numRADIUSAccountingPort.TabIndex = 8;
            this.numRADIUSAccountingPort.Value = new decimal(new int[] {
            1646,
            0,
            0,
            0});
            this.numRADIUSAccountingPort.ValueChanged += new System.EventHandler(this.numRADIUSAccountingPort_ValueChanged);
            // 
            // lblRADIUSAccountingPort
            // 
            this.lblRADIUSAccountingPort.AutoSize = true;
            this.lblRADIUSAccountingPort.Location = new System.Drawing.Point(176, 27);
            this.lblRADIUSAccountingPort.Name = "lblRADIUSAccountingPort";
            this.lblRADIUSAccountingPort.Size = new System.Drawing.Size(61, 13);
            this.lblRADIUSAccountingPort.TabIndex = 7;
            this.lblRADIUSAccountingPort.Text = "Accounting";
            // 
            // AdvancedSettings
            // 
            this.AcceptButton = this.cmdUpdate;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cmdCancel;
            this.ClientSize = new System.Drawing.Size(539, 490);
            this.Controls.Add(this.grpTOTPSettings);
            this.Controls.Add(this.grpRADIUSProxy);
            this.Controls.Add(this.cmdCancel);
            this.Controls.Add(this.cmdUpdate);
            this.Controls.Add(this.grpWebAPISettings);
            this.Controls.Add(this.grpRADIUSSettings);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AdvancedSettings";
            this.Text = "Advanced Settings";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AdvancedSettings_FormClosing);
            this.Load += new System.EventHandler(this.AdvancedSettings_Load);
            this.grpRADIUSSettings.ResumeLayout(false);
            this.grpRADIUSSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRADIUSPort)).EndInit();
            this.grpWebAPISettings.ResumeLayout(false);
            this.grpWebAPISettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numWebAPIPort)).EndInit();
            this.grpRADIUSProxy.ResumeLayout(false);
            this.grpRADIUSProxy.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numProxyRADIUSPort)).EndInit();
            this.grpTOTPSettings.ResumeLayout(false);
            this.grpTOTPSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNoPermittedWindows)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRADIUSAccountingPort)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpRADIUSSettings;
        private System.Windows.Forms.Label lblRADIUSPortNotes;
        private System.Windows.Forms.NumericUpDown numRADIUSPort;
        private System.Windows.Forms.Label lblRADIUSPort;
        private System.Windows.Forms.GroupBox grpWebAPISettings;
        private System.Windows.Forms.Label lblWebAPIPortDetails;
        private System.Windows.Forms.NumericUpDown numWebAPIPort;
        private System.Windows.Forms.Label lblWebAPIPort;
        private System.Windows.Forms.Button cmdUpdate;
        private System.Windows.Forms.Button cmdCancel;
        private System.Windows.Forms.RadioButton radWebAPIAll;
        private System.Windows.Forms.RadioButton radWebAPILocalhost;
        private System.Windows.Forms.RadioButton radRADIUSAnyIP;
        private System.Windows.Forms.RadioButton radRADIUSLocalhost;
        private System.Windows.Forms.TextBox txtRADIUSSharedKey;
        private System.Windows.Forms.Label lblRADIUSSharedKey;
        private System.Windows.Forms.GroupBox grpRADIUSProxy;
        private System.Windows.Forms.NumericUpDown numProxyRADIUSPort;
        private System.Windows.Forms.Label lblProxyRADIUSPort;
        private System.Windows.Forms.TextBox txtProxyRADIUSServer;
        private System.Windows.Forms.Label lblProxyRADIUSServer;
        private System.Windows.Forms.CheckBox chkProxyUnmatchedRADIUS;
        private System.Windows.Forms.TextBox txtProxyRADIUSSharedKey;
        private System.Windows.Forms.Label lblProxyRADIUSSharedKey;
        private System.Windows.Forms.GroupBox grpTOTPSettings;
        private System.Windows.Forms.NumericUpDown numNoPermittedWindows;
        private System.Windows.Forms.Label lblNumberPermittedWindows;
        private System.Windows.Forms.NumericUpDown numRADIUSAccountingPort;
        private System.Windows.Forms.Label lblRADIUSAccountingPort;
    }
}
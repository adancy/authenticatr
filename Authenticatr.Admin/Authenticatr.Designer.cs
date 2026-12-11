namespace Authenticatr.Admin {
    partial class Authenticatr {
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Authenticatr));
            this.grpStatus = new System.Windows.Forms.GroupBox();
            this.lblLicensingStatus = new System.Windows.Forms.Label();
            this.lblLicensingStatusHeader = new System.Windows.Forms.Label();
            this.lblSystemTimeStatus = new System.Windows.Forms.Label();
            this.lblSystemTimeStatusHeader = new System.Windows.Forms.Label();
            this.cmdStartStopService = new System.Windows.Forms.Button();
            this.lblServiceRunStatus = new System.Windows.Forms.Label();
            this.lblServiceInstallStatus = new System.Windows.Forms.Label();
            this.lblServiceRunStatusHeader = new System.Windows.Forms.Label();
            this.lblServiceInstalledHeader = new System.Windows.Forms.Label();
            this.grpUsers = new System.Windows.Forms.GroupBox();
            this.cmdExportUsers = new System.Windows.Forms.Button();
            this.cmdImportUsers = new System.Windows.Forms.Button();
            this.cmdEditUser = new System.Windows.Forms.Button();
            this.cmdRemoveUser = new System.Windows.Forms.Button();
            this.cmdAddUser = new System.Windows.Forms.Button();
            this.lstUsers = new System.Windows.Forms.ListView();
            this.lstUsersColHeaderUsername = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.imlUserIconsSmall = new System.Windows.Forms.ImageList(this.components);
            this.grpAuthenticatrSettings = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblLockReset = new System.Windows.Forms.Label();
            this.numLockReset = new System.Windows.Forms.NumericUpDown();
            this.lblLoginFailures = new System.Windows.Forms.Label();
            this.numFailures = new System.Windows.Forms.NumericUpDown();
            this.chkLockAfterFailures = new System.Windows.Forms.CheckBox();
            this.chkAPI = new System.Windows.Forms.CheckBox();
            this.cmdAdvanced = new System.Windows.Forms.Button();
            this.chkRADIUS = new System.Windows.Forms.CheckBox();
            this.chkLogSuccessful = new System.Windows.Forms.CheckBox();
            this.chkLogFailures = new System.Windows.Forms.CheckBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.slblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.grpStatus.SuspendLayout();
            this.grpUsers.SuspendLayout();
            this.grpAuthenticatrSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLockReset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFailures)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpStatus
            // 
            this.grpStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpStatus.Controls.Add(this.lblLicensingStatus);
            this.grpStatus.Controls.Add(this.lblLicensingStatusHeader);
            this.grpStatus.Controls.Add(this.lblSystemTimeStatus);
            this.grpStatus.Controls.Add(this.lblSystemTimeStatusHeader);
            this.grpStatus.Controls.Add(this.cmdStartStopService);
            this.grpStatus.Controls.Add(this.lblServiceRunStatus);
            this.grpStatus.Controls.Add(this.lblServiceInstallStatus);
            this.grpStatus.Controls.Add(this.lblServiceRunStatusHeader);
            this.grpStatus.Controls.Add(this.lblServiceInstalledHeader);
            this.grpStatus.Location = new System.Drawing.Point(13, 27);
            this.grpStatus.Name = "grpStatus";
            this.grpStatus.Size = new System.Drawing.Size(458, 115);
            this.grpStatus.TabIndex = 0;
            this.grpStatus.TabStop = false;
            this.grpStatus.Text = "Authenticatr Status";
            // 
            // lblLicensingStatus
            // 
            this.lblLicensingStatus.AutoSize = true;
            this.lblLicensingStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLicensingStatus.ForeColor = System.Drawing.Color.Red;
            this.lblLicensingStatus.Location = new System.Drawing.Point(195, 94);
            this.lblLicensingStatus.Name = "lblLicensingStatus";
            this.lblLicensingStatus.Size = new System.Drawing.Size(78, 15);
            this.lblLicensingStatus.TabIndex = 9;
            this.lblLicensingStatus.Text = "UNKNOWN";
            // 
            // lblLicensingStatusHeader
            // 
            this.lblLicensingStatusHeader.AutoSize = true;
            this.lblLicensingStatusHeader.Location = new System.Drawing.Point(17, 96);
            this.lblLicensingStatusHeader.Name = "lblLicensingStatusHeader";
            this.lblLicensingStatusHeader.Size = new System.Drawing.Size(145, 13);
            this.lblLicensingStatusHeader.TabIndex = 8;
            this.lblLicensingStatusHeader.Text = "Authenticatr Licensing Status";
            // 
            // lblSystemTimeStatus
            // 
            this.lblSystemTimeStatus.AutoSize = true;
            this.lblSystemTimeStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSystemTimeStatus.ForeColor = System.Drawing.Color.Red;
            this.lblSystemTimeStatus.Location = new System.Drawing.Point(195, 70);
            this.lblSystemTimeStatus.Name = "lblSystemTimeStatus";
            this.lblSystemTimeStatus.Size = new System.Drawing.Size(78, 15);
            this.lblSystemTimeStatus.TabIndex = 7;
            this.lblSystemTimeStatus.Text = "UNKNOWN";
            // 
            // lblSystemTimeStatusHeader
            // 
            this.lblSystemTimeStatusHeader.AutoSize = true;
            this.lblSystemTimeStatusHeader.Location = new System.Drawing.Point(17, 72);
            this.lblSystemTimeStatusHeader.Name = "lblSystemTimeStatusHeader";
            this.lblSystemTimeStatusHeader.Size = new System.Drawing.Size(127, 13);
            this.lblSystemTimeStatusHeader.TabIndex = 6;
            this.lblSystemTimeStatusHeader.Text = "System Time Sync Status";
            // 
            // cmdStartStopService
            // 
            this.cmdStartStopService.Enabled = false;
            this.cmdStartStopService.Location = new System.Drawing.Point(341, 40);
            this.cmdStartStopService.Name = "cmdStartStopService";
            this.cmdStartStopService.Size = new System.Drawing.Size(104, 23);
            this.cmdStartStopService.TabIndex = 5;
            this.cmdStartStopService.Text = "&Start";
            this.cmdStartStopService.UseVisualStyleBackColor = true;
            this.cmdStartStopService.Click += new System.EventHandler(this.cmdStartStopService_Click);
            // 
            // lblServiceRunStatus
            // 
            this.lblServiceRunStatus.AutoSize = true;
            this.lblServiceRunStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblServiceRunStatus.ForeColor = System.Drawing.Color.Red;
            this.lblServiceRunStatus.Location = new System.Drawing.Point(195, 44);
            this.lblServiceRunStatus.Name = "lblServiceRunStatus";
            this.lblServiceRunStatus.Size = new System.Drawing.Size(103, 15);
            this.lblServiceRunStatus.TabIndex = 3;
            this.lblServiceRunStatus.Text = "NOT RUNNING";
            // 
            // lblServiceInstallStatus
            // 
            this.lblServiceInstallStatus.AutoSize = true;
            this.lblServiceInstallStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblServiceInstallStatus.ForeColor = System.Drawing.Color.Red;
            this.lblServiceInstallStatus.Location = new System.Drawing.Point(195, 19);
            this.lblServiceInstallStatus.Name = "lblServiceInstallStatus";
            this.lblServiceInstallStatus.Size = new System.Drawing.Size(113, 15);
            this.lblServiceInstallStatus.TabIndex = 2;
            this.lblServiceInstallStatus.Text = "NOT INSTALLED";
            // 
            // lblServiceRunStatusHeader
            // 
            this.lblServiceRunStatusHeader.AutoSize = true;
            this.lblServiceRunStatusHeader.Location = new System.Drawing.Point(17, 46);
            this.lblServiceRunStatusHeader.Name = "lblServiceRunStatusHeader";
            this.lblServiceRunStatusHeader.Size = new System.Drawing.Size(162, 13);
            this.lblServiceRunStatusHeader.TabIndex = 1;
            this.lblServiceRunStatusHeader.Text = "Authenticatr Service Run Status:";
            // 
            // lblServiceInstalledHeader
            // 
            this.lblServiceInstalledHeader.AutoSize = true;
            this.lblServiceInstalledHeader.Location = new System.Drawing.Point(17, 21);
            this.lblServiceInstalledHeader.Name = "lblServiceInstalledHeader";
            this.lblServiceInstalledHeader.Size = new System.Drawing.Size(169, 13);
            this.lblServiceInstalledHeader.TabIndex = 0;
            this.lblServiceInstalledHeader.Text = "Authenticatr Service Install Status:";
            // 
            // grpUsers
            // 
            this.grpUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpUsers.Controls.Add(this.cmdExportUsers);
            this.grpUsers.Controls.Add(this.cmdImportUsers);
            this.grpUsers.Controls.Add(this.cmdEditUser);
            this.grpUsers.Controls.Add(this.cmdRemoveUser);
            this.grpUsers.Controls.Add(this.cmdAddUser);
            this.grpUsers.Controls.Add(this.lstUsers);
            this.grpUsers.Location = new System.Drawing.Point(13, 308);
            this.grpUsers.Name = "grpUsers";
            this.grpUsers.Size = new System.Drawing.Size(458, 201);
            this.grpUsers.TabIndex = 1;
            this.grpUsers.TabStop = false;
            this.grpUsers.Text = "Users";
            // 
            // cmdExportUsers
            // 
            this.cmdExportUsers.Location = new System.Drawing.Point(309, 164);
            this.cmdExportUsers.Name = "cmdExportUsers";
            this.cmdExportUsers.Size = new System.Drawing.Size(136, 28);
            this.cmdExportUsers.TabIndex = 5;
            this.cmdExportUsers.Text = "E&xport Users";
            this.cmdExportUsers.UseVisualStyleBackColor = true;
            this.cmdExportUsers.Click += new System.EventHandler(this.cmdExportUsers_Click);
            // 
            // cmdImportUsers
            // 
            this.cmdImportUsers.Location = new System.Drawing.Point(309, 130);
            this.cmdImportUsers.Name = "cmdImportUsers";
            this.cmdImportUsers.Size = new System.Drawing.Size(136, 28);
            this.cmdImportUsers.TabIndex = 4;
            this.cmdImportUsers.Text = "&Import Users";
            this.cmdImportUsers.UseVisualStyleBackColor = true;
            this.cmdImportUsers.Click += new System.EventHandler(this.cmdImportUsers_Click);
            // 
            // cmdEditUser
            // 
            this.cmdEditUser.Enabled = false;
            this.cmdEditUser.Location = new System.Drawing.Point(309, 53);
            this.cmdEditUser.Name = "cmdEditUser";
            this.cmdEditUser.Size = new System.Drawing.Size(136, 28);
            this.cmdEditUser.TabIndex = 3;
            this.cmdEditUser.Text = "&Edit User";
            this.cmdEditUser.UseVisualStyleBackColor = true;
            this.cmdEditUser.Click += new System.EventHandler(this.cmdEditUser_Click);
            // 
            // cmdRemoveUser
            // 
            this.cmdRemoveUser.Enabled = false;
            this.cmdRemoveUser.Location = new System.Drawing.Point(309, 87);
            this.cmdRemoveUser.Name = "cmdRemoveUser";
            this.cmdRemoveUser.Size = new System.Drawing.Size(136, 28);
            this.cmdRemoveUser.TabIndex = 2;
            this.cmdRemoveUser.Text = "&Remove User";
            this.cmdRemoveUser.UseVisualStyleBackColor = true;
            this.cmdRemoveUser.Click += new System.EventHandler(this.cmdRemoveUser_Click);
            // 
            // cmdAddUser
            // 
            this.cmdAddUser.Location = new System.Drawing.Point(309, 19);
            this.cmdAddUser.Name = "cmdAddUser";
            this.cmdAddUser.Size = new System.Drawing.Size(136, 28);
            this.cmdAddUser.TabIndex = 1;
            this.cmdAddUser.Text = "&Add User";
            this.cmdAddUser.UseVisualStyleBackColor = true;
            this.cmdAddUser.Click += new System.EventHandler(this.cmdAddUser_Click);
            // 
            // lstUsers
            // 
            this.lstUsers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lstUsersColHeaderUsername});
            this.lstUsers.LargeImageList = this.imlUserIconsSmall;
            this.lstUsers.Location = new System.Drawing.Point(6, 19);
            this.lstUsers.Name = "lstUsers";
            this.lstUsers.Size = new System.Drawing.Size(292, 173);
            this.lstUsers.TabIndex = 0;
            this.lstUsers.UseCompatibleStateImageBehavior = false;
            this.lstUsers.View = System.Windows.Forms.View.Tile;
            this.lstUsers.SelectedIndexChanged += new System.EventHandler(this.lstUsers_SelectedIndexChanged);
            this.lstUsers.DoubleClick += new System.EventHandler(this.lstUsers_DoubleClick);
            // 
            // lstUsersColHeaderUsername
            // 
            this.lstUsersColHeaderUsername.Text = "Username";
            this.lstUsersColHeaderUsername.Width = 165;
            // 
            // imlUserIconsSmall
            // 
            this.imlUserIconsSmall.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlUserIconsSmall.ImageStream")));
            this.imlUserIconsSmall.TransparentColor = System.Drawing.Color.Transparent;
            this.imlUserIconsSmall.Images.SetKeyName(0, "user-check-icon.png");
            this.imlUserIconsSmall.Images.SetKeyName(1, "user-delete-icon.png");
            // 
            // grpAuthenticatrSettings
            // 
            this.grpAuthenticatrSettings.Controls.Add(this.label1);
            this.grpAuthenticatrSettings.Controls.Add(this.lblLockReset);
            this.grpAuthenticatrSettings.Controls.Add(this.numLockReset);
            this.grpAuthenticatrSettings.Controls.Add(this.lblLoginFailures);
            this.grpAuthenticatrSettings.Controls.Add(this.numFailures);
            this.grpAuthenticatrSettings.Controls.Add(this.chkLockAfterFailures);
            this.grpAuthenticatrSettings.Controls.Add(this.chkAPI);
            this.grpAuthenticatrSettings.Controls.Add(this.cmdAdvanced);
            this.grpAuthenticatrSettings.Controls.Add(this.chkRADIUS);
            this.grpAuthenticatrSettings.Controls.Add(this.chkLogSuccessful);
            this.grpAuthenticatrSettings.Controls.Add(this.chkLogFailures);
            this.grpAuthenticatrSettings.Location = new System.Drawing.Point(13, 148);
            this.grpAuthenticatrSettings.Name = "grpAuthenticatrSettings";
            this.grpAuthenticatrSettings.Size = new System.Drawing.Size(458, 154);
            this.grpAuthenticatrSettings.TabIndex = 2;
            this.grpAuthenticatrSettings.TabStop = false;
            this.grpAuthenticatrSettings.Text = "Authenticatr Settings";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 129);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "Automatically reset locked user after";
            // 
            // lblLockReset
            // 
            this.lblLockReset.AutoSize = true;
            this.lblLockReset.Location = new System.Drawing.Point(254, 129);
            this.lblLockReset.Name = "lblLockReset";
            this.lblLockReset.Size = new System.Drawing.Size(187, 13);
            this.lblLockReset.TabIndex = 11;
            this.lblLockReset.Text = "minutes (0 = never automatically reset)";
            // 
            // numLockReset
            // 
            this.numLockReset.Location = new System.Drawing.Point(189, 127);
            this.numLockReset.Name = "numLockReset";
            this.numLockReset.Size = new System.Drawing.Size(59, 20);
            this.numLockReset.TabIndex = 10;
            this.numLockReset.ValueChanged += new System.EventHandler(this.numLockReset_ValueChanged);
            // 
            // lblLoginFailures
            // 
            this.lblLoginFailures.AutoSize = true;
            this.lblLoginFailures.Location = new System.Drawing.Point(216, 103);
            this.lblLoginFailures.Name = "lblLoginFailures";
            this.lblLoginFailures.Size = new System.Drawing.Size(65, 13);
            this.lblLoginFailures.TabIndex = 8;
            this.lblLoginFailures.Text = "login failures";
            // 
            // numFailures
            // 
            this.numFailures.Location = new System.Drawing.Point(173, 101);
            this.numFailures.Name = "numFailures";
            this.numFailures.Size = new System.Drawing.Size(37, 20);
            this.numFailures.TabIndex = 7;
            this.numFailures.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.numFailures.ValueChanged += new System.EventHandler(this.numFailures_ValueChanged);
            // 
            // chkLockAfterFailures
            // 
            this.chkLockAfterFailures.AutoSize = true;
            this.chkLockAfterFailures.Location = new System.Drawing.Point(7, 102);
            this.chkLockAfterFailures.Name = "chkLockAfterFailures";
            this.chkLockAfterFailures.Size = new System.Drawing.Size(167, 17);
            this.chkLockAfterFailures.TabIndex = 6;
            this.chkLockAfterFailures.Text = "Automatically lock a user after";
            this.chkLockAfterFailures.UseVisualStyleBackColor = true;
            this.chkLockAfterFailures.CheckedChanged += new System.EventHandler(this.chkLockAfterFailures_CheckedChanged);
            // 
            // chkAPI
            // 
            this.chkAPI.AutoSize = true;
            this.chkAPI.Location = new System.Drawing.Point(173, 77);
            this.chkAPI.Name = "chkAPI";
            this.chkAPI.Size = new System.Drawing.Size(113, 17);
            this.chkAPI.TabIndex = 5;
            this.chkAPI.Text = "Enable API Server";
            this.chkAPI.UseVisualStyleBackColor = true;
            this.chkAPI.CheckedChanged += new System.EventHandler(this.chkAPI_CheckedChanged);
            // 
            // cmdAdvanced
            // 
            this.cmdAdvanced.Enabled = false;
            this.cmdAdvanced.Location = new System.Drawing.Point(341, 43);
            this.cmdAdvanced.Name = "cmdAdvanced";
            this.cmdAdvanced.Size = new System.Drawing.Size(104, 42);
            this.cmdAdvanced.TabIndex = 3;
            this.cmdAdvanced.Text = "&Advanced Settings";
            this.cmdAdvanced.UseVisualStyleBackColor = true;
            this.cmdAdvanced.Click += new System.EventHandler(this.cmdAdvancedRADIUS_Click);
            // 
            // chkRADIUS
            // 
            this.chkRADIUS.AutoSize = true;
            this.chkRADIUS.Location = new System.Drawing.Point(7, 77);
            this.chkRADIUS.Name = "chkRADIUS";
            this.chkRADIUS.Size = new System.Drawing.Size(135, 17);
            this.chkRADIUS.TabIndex = 2;
            this.chkRADIUS.Text = "Enable RADIUS server";
            this.chkRADIUS.UseVisualStyleBackColor = true;
            this.chkRADIUS.CheckedChanged += new System.EventHandler(this.chkRADIUS_CheckedChanged);
            // 
            // chkLogSuccessful
            // 
            this.chkLogSuccessful.AutoSize = true;
            this.chkLogSuccessful.Location = new System.Drawing.Point(7, 52);
            this.chkLogSuccessful.Name = "chkLogSuccessful";
            this.chkLogSuccessful.Size = new System.Drawing.Size(292, 17);
            this.chkLogSuccessful.TabIndex = 1;
            this.chkLogSuccessful.Text = "Log successful authentication attempts to the Event Log";
            this.chkLogSuccessful.UseVisualStyleBackColor = true;
            this.chkLogSuccessful.CheckedChanged += new System.EventHandler(this.chkLogSuccessful_CheckedChanged);
            // 
            // chkLogFailures
            // 
            this.chkLogFailures.AutoSize = true;
            this.chkLogFailures.Location = new System.Drawing.Point(7, 27);
            this.chkLogFailures.Name = "chkLogFailures";
            this.chkLogFailures.Size = new System.Drawing.Size(267, 17);
            this.chkLogFailures.TabIndex = 0;
            this.chkLogFailures.Text = "Log failed authentication attempts to the Event Log";
            this.chkLogFailures.UseVisualStyleBackColor = true;
            this.chkLogFailures.CheckedChanged += new System.EventHandler(this.chkLogFailures_CheckedChanged);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.slblStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 512);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(483, 22);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "stripMain";
            // 
            // slblStatus
            // 
            this.slblStatus.Name = "slblStatus";
            this.slblStatus.Size = new System.Drawing.Size(63, 17);
            this.slblStatus.Text = "Version 0.1";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(483, 24);
            this.menuStrip1.TabIndex = 4;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "&Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(107, 22);
            this.aboutToolStripMenuItem.Text = "&About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // Authenticatr
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(483, 534);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.grpAuthenticatrSettings);
            this.Controls.Add(this.grpUsers);
            this.Controls.Add(this.grpStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Authenticatr";
            this.Text = "Authenticatr";
            this.Load += new System.EventHandler(this.Authenticatr_Load);
            this.grpStatus.ResumeLayout(false);
            this.grpStatus.PerformLayout();
            this.grpUsers.ResumeLayout(false);
            this.grpAuthenticatrSettings.ResumeLayout(false);
            this.grpAuthenticatrSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLockReset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFailures)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpStatus;
        private System.Windows.Forms.GroupBox grpUsers;
        private System.Windows.Forms.Button cmdRemoveUser;
        private System.Windows.Forms.Button cmdAddUser;
        private System.Windows.Forms.ListView lstUsers;
        private System.Windows.Forms.Button cmdEditUser;
        private System.Windows.Forms.ColumnHeader lstUsersColHeaderUsername;
        private System.Windows.Forms.Button cmdStartStopService;
        private System.Windows.Forms.Label lblServiceRunStatus;
        private System.Windows.Forms.Label lblServiceInstallStatus;
        private System.Windows.Forms.Label lblServiceRunStatusHeader;
        private System.Windows.Forms.Label lblServiceInstalledHeader;
        private System.Windows.Forms.GroupBox grpAuthenticatrSettings;
        private System.Windows.Forms.Button cmdAdvanced;
        private System.Windows.Forms.CheckBox chkRADIUS;
        private System.Windows.Forms.CheckBox chkLogSuccessful;
        private System.Windows.Forms.CheckBox chkLogFailures;
        private System.Windows.Forms.ImageList imlUserIconsSmall;
        private System.Windows.Forms.CheckBox chkAPI;
        private System.Windows.Forms.Label lblLoginFailures;
        private System.Windows.Forms.NumericUpDown numFailures;
        private System.Windows.Forms.CheckBox chkLockAfterFailures;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel slblStatus;
        private System.Windows.Forms.Label lblSystemTimeStatus;
        private System.Windows.Forms.Label lblSystemTimeStatusHeader;
        private System.Windows.Forms.Button cmdExportUsers;
        private System.Windows.Forms.Button cmdImportUsers;
        private System.Windows.Forms.Label lblLockReset;
        private System.Windows.Forms.NumericUpDown numLockReset;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.Label lblLicensingStatus;
        private System.Windows.Forms.Label lblLicensingStatusHeader;
    }
}


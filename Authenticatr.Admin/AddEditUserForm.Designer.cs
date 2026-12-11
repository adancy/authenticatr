namespace Authenticatr.Admin {
    partial class AddEditUserForm {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddEditUserForm));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabAddUserDetails = new System.Windows.Forms.TabPage();
            this.grpUserDetails = new System.Windows.Forms.GroupBox();
            this.txtEmailAddress = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.chkLocked = new System.Windows.Forms.CheckBox();
            this.cmdSave = new System.Windows.Forms.Button();
            this.txtPIN = new System.Windows.Forms.TextBox();
            this.lblPIN = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.tabAddUserOTPDetails = new System.Windows.Forms.TabPage();
            this.cmdSetKey = new System.Windows.Forms.Button();
            this.cmdResetKey = new System.Windows.Forms.Button();
            this.progSecsLeft = new System.Windows.Forms.ProgressBar();
            this.txtAuthKey = new System.Windows.Forms.TextBox();
            this.lblAuthKeyLabel = new System.Windows.Forms.Label();
            this.lblCurrentCode = new System.Windows.Forms.Label();
            this.lblOTPCode = new System.Windows.Forms.Label();
            this.picQRCode = new System.Windows.Forms.PictureBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tokensToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importTokenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportTokenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timerToken = new System.Windows.Forms.Timer(this.components);
            this.tabControl1.SuspendLayout();
            this.tabAddUserDetails.SuspendLayout();
            this.grpUserDetails.SuspendLayout();
            this.tabAddUserOTPDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQRCode)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabAddUserDetails);
            this.tabControl1.Controls.Add(this.tabAddUserOTPDetails);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(728, 357);
            this.tabControl1.TabIndex = 1;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabAddUserDetails
            // 
            this.tabAddUserDetails.Controls.Add(this.grpUserDetails);
            this.tabAddUserDetails.Location = new System.Drawing.Point(4, 25);
            this.tabAddUserDetails.Margin = new System.Windows.Forms.Padding(4);
            this.tabAddUserDetails.Name = "tabAddUserDetails";
            this.tabAddUserDetails.Padding = new System.Windows.Forms.Padding(4);
            this.tabAddUserDetails.Size = new System.Drawing.Size(720, 328);
            this.tabAddUserDetails.TabIndex = 0;
            this.tabAddUserDetails.Text = "User Details";
            this.tabAddUserDetails.UseVisualStyleBackColor = true;
            // 
            // grpUserDetails
            // 
            this.grpUserDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpUserDetails.Controls.Add(this.txtEmailAddress);
            this.grpUserDetails.Controls.Add(this.lblEmail);
            this.grpUserDetails.Controls.Add(this.chkLocked);
            this.grpUserDetails.Controls.Add(this.cmdSave);
            this.grpUserDetails.Controls.Add(this.txtPIN);
            this.grpUserDetails.Controls.Add(this.lblPIN);
            this.grpUserDetails.Controls.Add(this.txtUsername);
            this.grpUserDetails.Controls.Add(this.lblUsername);
            this.grpUserDetails.Location = new System.Drawing.Point(13, 7);
            this.grpUserDetails.Margin = new System.Windows.Forms.Padding(4);
            this.grpUserDetails.Name = "grpUserDetails";
            this.grpUserDetails.Padding = new System.Windows.Forms.Padding(4);
            this.grpUserDetails.Size = new System.Drawing.Size(534, 207);
            this.grpUserDetails.TabIndex = 1;
            this.grpUserDetails.TabStop = false;
            this.grpUserDetails.Text = "User Details";
            // 
            // txtEmailAddress
            // 
            this.txtEmailAddress.Location = new System.Drawing.Point(116, 103);
            this.txtEmailAddress.Margin = new System.Windows.Forms.Padding(4);
            this.txtEmailAddress.Name = "txtEmailAddress";
            this.txtEmailAddress.Size = new System.Drawing.Size(236, 22);
            this.txtEmailAddress.TabIndex = 7;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(9, 107);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(98, 16);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "Email Address:";
            // 
            // chkLocked
            // 
            this.chkLocked.AutoSize = true;
            this.chkLocked.Location = new System.Drawing.Point(13, 145);
            this.chkLocked.Margin = new System.Windows.Forms.Padding(4);
            this.chkLocked.Name = "chkLocked";
            this.chkLocked.Size = new System.Drawing.Size(165, 20);
            this.chkLocked.TabIndex = 5;
            this.chkLocked.Text = "User account is locked";
            this.chkLocked.UseVisualStyleBackColor = true;
            this.chkLocked.CheckedChanged += new System.EventHandler(this.chkLocked_CheckedChanged);
            // 
            // cmdSave
            // 
            this.cmdSave.Location = new System.Drawing.Point(351, 156);
            this.cmdSave.Margin = new System.Windows.Forms.Padding(4);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(157, 28);
            this.cmdSave.TabIndex = 4;
            this.cmdSave.Text = "&Save";
            this.cmdSave.UseVisualStyleBackColor = true;
            this.cmdSave.Click += new System.EventHandler(this.cmdGenerateOTP_Click);
            // 
            // txtPIN
            // 
            this.txtPIN.Location = new System.Drawing.Point(116, 71);
            this.txtPIN.Margin = new System.Windows.Forms.Padding(4);
            this.txtPIN.Name = "txtPIN";
            this.txtPIN.Size = new System.Drawing.Size(127, 22);
            this.txtPIN.TabIndex = 3;
            // 
            // lblPIN
            // 
            this.lblPIN.AutoSize = true;
            this.lblPIN.Location = new System.Drawing.Point(9, 75);
            this.lblPIN.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPIN.Name = "lblPIN";
            this.lblPIN.Size = new System.Drawing.Size(32, 16);
            this.lblPIN.TabIndex = 2;
            this.lblPIN.Text = "PIN:";
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(116, 39);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(4);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(236, 22);
            this.txtUsername.TabIndex = 1;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(9, 43);
            this.lblUsername.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(73, 16);
            this.lblUsername.TabIndex = 0;
            this.lblUsername.Text = "Username:";
            // 
            // tabAddUserOTPDetails
            // 
            this.tabAddUserOTPDetails.Controls.Add(this.cmdSetKey);
            this.tabAddUserOTPDetails.Controls.Add(this.cmdResetKey);
            this.tabAddUserOTPDetails.Controls.Add(this.progSecsLeft);
            this.tabAddUserOTPDetails.Controls.Add(this.txtAuthKey);
            this.tabAddUserOTPDetails.Controls.Add(this.lblAuthKeyLabel);
            this.tabAddUserOTPDetails.Controls.Add(this.lblCurrentCode);
            this.tabAddUserOTPDetails.Controls.Add(this.lblOTPCode);
            this.tabAddUserOTPDetails.Controls.Add(this.picQRCode);
            this.tabAddUserOTPDetails.Controls.Add(this.menuStrip1);
            this.tabAddUserOTPDetails.Location = new System.Drawing.Point(4, 25);
            this.tabAddUserOTPDetails.Margin = new System.Windows.Forms.Padding(4);
            this.tabAddUserOTPDetails.Name = "tabAddUserOTPDetails";
            this.tabAddUserOTPDetails.Padding = new System.Windows.Forms.Padding(4);
            this.tabAddUserOTPDetails.Size = new System.Drawing.Size(720, 328);
            this.tabAddUserOTPDetails.TabIndex = 1;
            this.tabAddUserOTPDetails.Text = "OTP Preferences";
            this.tabAddUserOTPDetails.UseVisualStyleBackColor = true;
            // 
            // cmdSetKey
            // 
            this.cmdSetKey.Location = new System.Drawing.Point(609, 283);
            this.cmdSetKey.Margin = new System.Windows.Forms.Padding(4);
            this.cmdSetKey.Name = "cmdSetKey";
            this.cmdSetKey.Size = new System.Drawing.Size(100, 28);
            this.cmdSetKey.TabIndex = 8;
            this.cmdSetKey.Text = "&Set Key";
            this.cmdSetKey.UseVisualStyleBackColor = true;
            this.cmdSetKey.Click += new System.EventHandler(this.cmdSetKey_Click);
            // 
            // cmdResetKey
            // 
            this.cmdResetKey.Location = new System.Drawing.Point(499, 283);
            this.cmdResetKey.Margin = new System.Windows.Forms.Padding(4);
            this.cmdResetKey.Name = "cmdResetKey";
            this.cmdResetKey.Size = new System.Drawing.Size(100, 28);
            this.cmdResetKey.TabIndex = 6;
            this.cmdResetKey.Text = "&Reset Key";
            this.cmdResetKey.UseVisualStyleBackColor = true;
            this.cmdResetKey.Click += new System.EventHandler(this.cmdResetKey_Click);
            // 
            // progSecsLeft
            // 
            this.progSecsLeft.Location = new System.Drawing.Point(309, 159);
            this.progSecsLeft.Margin = new System.Windows.Forms.Padding(4);
            this.progSecsLeft.Maximum = 30;
            this.progSecsLeft.Name = "progSecsLeft";
            this.progSecsLeft.Size = new System.Drawing.Size(177, 28);
            this.progSecsLeft.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progSecsLeft.TabIndex = 5;
            // 
            // txtAuthKey
            // 
            this.txtAuthKey.Location = new System.Drawing.Point(145, 285);
            this.txtAuthKey.Margin = new System.Windows.Forms.Padding(4);
            this.txtAuthKey.Name = "txtAuthKey";
            this.txtAuthKey.ReadOnly = true;
            this.txtAuthKey.Size = new System.Drawing.Size(340, 22);
            this.txtAuthKey.TabIndex = 4;
            // 
            // lblAuthKeyLabel
            // 
            this.lblAuthKeyLabel.AutoSize = true;
            this.lblAuthKeyLabel.Location = new System.Drawing.Point(15, 289);
            this.lblAuthKeyLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAuthKeyLabel.Name = "lblAuthKeyLabel";
            this.lblAuthKeyLabel.Size = new System.Drawing.Size(113, 16);
            this.lblAuthKeyLabel.TabIndex = 3;
            this.lblAuthKeyLabel.Text = "Authorisation Key:";
            // 
            // lblCurrentCode
            // 
            this.lblCurrentCode.AutoSize = true;
            this.lblCurrentCode.Location = new System.Drawing.Point(305, 43);
            this.lblCurrentCode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCurrentCode.Name = "lblCurrentCode";
            this.lblCurrentCode.Size = new System.Drawing.Size(88, 16);
            this.lblCurrentCode.TabIndex = 2;
            this.lblCurrentCode.Text = "Current Code:";
            // 
            // lblOTPCode
            // 
            this.lblOTPCode.AutoSize = true;
            this.lblOTPCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOTPCode.Location = new System.Drawing.Point(296, 82);
            this.lblOTPCode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOTPCode.Name = "lblOTPCode";
            this.lblOTPCode.Size = new System.Drawing.Size(158, 46);
            this.lblOTPCode.TabIndex = 1;
            this.lblOTPCode.Text = "000000";
            // 
            // picQRCode
            // 
            this.picQRCode.Location = new System.Drawing.Point(8, 31);
            this.picQRCode.Margin = new System.Windows.Forms.Padding(4);
            this.picQRCode.Name = "picQRCode";
            this.picQRCode.Size = new System.Drawing.Size(240, 240);
            this.picQRCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQRCode.TabIndex = 0;
            this.picQRCode.TabStop = false;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tokensToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(4, 4);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(712, 28);
            this.menuStrip1.TabIndex = 7;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // tokensToolStripMenuItem
            // 
            this.tokensToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.importTokenToolStripMenuItem,
            this.exportTokenToolStripMenuItem});
            this.tokensToolStripMenuItem.Name = "tokensToolStripMenuItem";
            this.tokensToolStripMenuItem.Size = new System.Drawing.Size(62, 24);
            this.tokensToolStripMenuItem.Text = "Token";
            // 
            // importTokenToolStripMenuItem
            // 
            this.importTokenToolStripMenuItem.Name = "importTokenToolStripMenuItem";
            this.importTokenToolStripMenuItem.Size = new System.Drawing.Size(180, 26);
            this.importTokenToolStripMenuItem.Text = "Import Token";
            // 
            // exportTokenToolStripMenuItem
            // 
            this.exportTokenToolStripMenuItem.Name = "exportTokenToolStripMenuItem";
            this.exportTokenToolStripMenuItem.Size = new System.Drawing.Size(180, 26);
            this.exportTokenToolStripMenuItem.Text = "Export Token";
            this.exportTokenToolStripMenuItem.Click += new System.EventHandler(this.exportTokenToolStripMenuItem_Click);
            // 
            // timerToken
            // 
            this.timerToken.Tick += new System.EventHandler(this.timerToken_Tick);
            // 
            // AddEditUserForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(728, 357);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "AddEditUserForm";
            this.Text = "Add User";
            this.Load += new System.EventHandler(this.AddUserForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabAddUserDetails.ResumeLayout(false);
            this.grpUserDetails.ResumeLayout(false);
            this.grpUserDetails.PerformLayout();
            this.tabAddUserOTPDetails.ResumeLayout(false);
            this.tabAddUserOTPDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQRCode)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabAddUserDetails;
        private System.Windows.Forms.GroupBox grpUserDetails;
        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.TextBox txtPIN;
        private System.Windows.Forms.Label lblPIN;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TabPage tabAddUserOTPDetails;
        private System.Windows.Forms.Label lblCurrentCode;
        private System.Windows.Forms.Label lblOTPCode;
        private System.Windows.Forms.PictureBox picQRCode;
        private System.Windows.Forms.Label lblAuthKeyLabel;
        private System.Windows.Forms.TextBox txtAuthKey;
        private System.Windows.Forms.Timer timerToken;
        private System.Windows.Forms.ProgressBar progSecsLeft;
        private System.Windows.Forms.CheckBox chkLocked;
        private System.Windows.Forms.TextBox txtEmailAddress;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Button cmdResetKey;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tokensToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importTokenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportTokenToolStripMenuItem;
        private System.Windows.Forms.Button cmdSetKey;
    }
}
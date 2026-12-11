namespace Authenticatr.Admin {
    partial class ShowUser {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ShowUser));
            this.timerToken = new System.Windows.Forms.Timer(this.components);
            this.progSecsLeft = new System.Windows.Forms.ProgressBar();
            this.txtAuthKey = new System.Windows.Forms.TextBox();
            this.lblAuthKeyLabel = new System.Windows.Forms.Label();
            this.lblCurrentCode = new System.Windows.Forms.Label();
            this.lblOTPCode = new System.Windows.Forms.Label();
            this.picQRCode = new System.Windows.Forms.PictureBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tokensToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportTokenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.picQRCode)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerToken
            // 
            this.timerToken.Tick += new System.EventHandler(this.timerToken_Tick);
            // 
            // progSecsLeft
            // 
            this.progSecsLeft.Location = new System.Drawing.Point(309, 190);
            this.progSecsLeft.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.progSecsLeft.Maximum = 30;
            this.progSecsLeft.Name = "progSecsLeft";
            this.progSecsLeft.Size = new System.Drawing.Size(177, 28);
            this.progSecsLeft.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progSecsLeft.TabIndex = 14;
            // 
            // txtAuthKey
            // 
            this.txtAuthKey.Location = new System.Drawing.Point(145, 293);
            this.txtAuthKey.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAuthKey.Name = "txtAuthKey";
            this.txtAuthKey.ReadOnly = true;
            this.txtAuthKey.Size = new System.Drawing.Size(340, 22);
            this.txtAuthKey.TabIndex = 13;
            // 
            // lblAuthKeyLabel
            // 
            this.lblAuthKeyLabel.AutoSize = true;
            this.lblAuthKeyLabel.Location = new System.Drawing.Point(15, 297);
            this.lblAuthKeyLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAuthKeyLabel.Name = "lblAuthKeyLabel";
            this.lblAuthKeyLabel.Size = new System.Drawing.Size(113, 16);
            this.lblAuthKeyLabel.TabIndex = 12;
            this.lblAuthKeyLabel.Text = "Authorisation Key:";
            // 
            // lblCurrentCode
            // 
            this.lblCurrentCode.AutoSize = true;
            this.lblCurrentCode.Location = new System.Drawing.Point(305, 74);
            this.lblCurrentCode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCurrentCode.Name = "lblCurrentCode";
            this.lblCurrentCode.Size = new System.Drawing.Size(88, 16);
            this.lblCurrentCode.TabIndex = 11;
            this.lblCurrentCode.Text = "Current Code:";
            // 
            // lblOTPCode
            // 
            this.lblOTPCode.AutoSize = true;
            this.lblOTPCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOTPCode.Location = new System.Drawing.Point(296, 113);
            this.lblOTPCode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOTPCode.Name = "lblOTPCode";
            this.lblOTPCode.Size = new System.Drawing.Size(158, 46);
            this.lblOTPCode.TabIndex = 10;
            this.lblOTPCode.Text = "000000";
            // 
            // picQRCode
            // 
            this.picQRCode.Location = new System.Drawing.Point(8, 62);
            this.picQRCode.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picQRCode.Name = "picQRCode";
            this.picQRCode.Size = new System.Drawing.Size(240, 222);
            this.picQRCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQRCode.TabIndex = 9;
            this.picQRCode.TabStop = false;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tokensToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(731, 28);
            this.menuStrip1.TabIndex = 16;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // tokensToolStripMenuItem
            // 
            this.tokensToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exportTokenToolStripMenuItem});
            this.tokensToolStripMenuItem.Name = "tokensToolStripMenuItem";
            this.tokensToolStripMenuItem.Size = new System.Drawing.Size(62, 24);
            this.tokensToolStripMenuItem.Text = "Token";
            // 
            // exportTokenToolStripMenuItem
            // 
            this.exportTokenToolStripMenuItem.Name = "exportTokenToolStripMenuItem";
            this.exportTokenToolStripMenuItem.Size = new System.Drawing.Size(178, 26);
            this.exportTokenToolStripMenuItem.Text = "Export Token";
            this.exportTokenToolStripMenuItem.Click += new System.EventHandler(this.exportTokenToolStripMenuItem_Click_1);
            // 
            // ShowUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(731, 350);
            this.Controls.Add(this.progSecsLeft);
            this.Controls.Add(this.txtAuthKey);
            this.Controls.Add(this.lblAuthKeyLabel);
            this.Controls.Add(this.lblCurrentCode);
            this.Controls.Add(this.lblOTPCode);
            this.Controls.Add(this.picQRCode);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ShowUser";
            this.Text = "Show User";
            this.Load += new System.EventHandler(this.AddUserForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picQRCode)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timerToken;
        private System.Windows.Forms.ProgressBar progSecsLeft;
        private System.Windows.Forms.TextBox txtAuthKey;
        private System.Windows.Forms.Label lblAuthKeyLabel;
        private System.Windows.Forms.Label lblCurrentCode;
        private System.Windows.Forms.Label lblOTPCode;
        private System.Windows.Forms.PictureBox picQRCode;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tokensToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportTokenToolStripMenuItem;
    }
}
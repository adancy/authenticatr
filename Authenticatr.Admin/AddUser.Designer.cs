namespace Authenticatr.Admin {
    partial class AddUser {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddUser));
            this.wizardAddUser = new AeroWizard.WizardControl();
            this.wizAddPageWelcome = new AeroWizard.WizardPage();
            this.lblIntro = new System.Windows.Forms.Label();
            this.clnkCreateNewUserImportToken = new Core.Controls.CommandLink();
            this.clnkCreateNewUserAndToken = new Core.Controls.CommandLink();
            this.wizAddPageNewUser = new AeroWizard.WizardPage();
            this.label1 = new System.Windows.Forms.Label();
            this.txtEmailAddress = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtPIN = new System.Windows.Forms.TextBox();
            this.lblPIN = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.wizAddPageImportToken = new AeroWizard.WizardPage();
            this.pnlImportToken = new System.Windows.Forms.Panel();
            this.clnkSpecifyTokenInformation = new Core.Controls.CommandLink();
            this.clnkImportTokenFromFile = new Core.Controls.CommandLink();
            this.label2 = new System.Windows.Forms.Label();
            this.wizAddSpecifyTokenValue = new AeroWizard.WizardPage();
            this.txtSecretKey = new System.Windows.Forms.TextBox();
            this.lblSecretKey = new System.Windows.Forms.Label();
            this.radSpecifyEnterSecretKeyHex = new System.Windows.Forms.RadioButton();
            this.radSpecifyEnterSecretKeyBase32 = new System.Windows.Forms.RadioButton();
            this.lblSpecifyToken = new System.Windows.Forms.Label();
            this.wizAddConfirmInformation = new AeroWizard.WizardPage();
            this.lblConfirmTokenSeedValue = new System.Windows.Forms.Label();
            this.lblConfirmTokenSeed = new System.Windows.Forms.Label();
            this.lblConfirmTokenState = new System.Windows.Forms.Label();
            this.lblConfirmPINValue = new System.Windows.Forms.Label();
            this.lblConfirmPIN = new System.Windows.Forms.Label();
            this.lblConfirmEmailValue = new System.Windows.Forms.Label();
            this.lblConfirmEmail = new System.Windows.Forms.Label();
            this.lblConfirmUsernameValue = new System.Windows.Forms.Label();
            this.lblConfirmUsername = new System.Windows.Forms.Label();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.glassExtenderProvider1 = new Microsoft.Win32.DesktopWindowManager.GlassExtenderProvider();
            this.errAddUser = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.wizardAddUser)).BeginInit();
            this.wizAddPageWelcome.SuspendLayout();
            this.wizAddPageNewUser.SuspendLayout();
            this.wizAddPageImportToken.SuspendLayout();
            this.pnlImportToken.SuspendLayout();
            this.wizAddSpecifyTokenValue.SuspendLayout();
            this.wizAddConfirmInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errAddUser)).BeginInit();
            this.SuspendLayout();
            // 
            // wizardAddUser
            // 
            this.wizardAddUser.BackColor = System.Drawing.Color.White;
            this.wizardAddUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.wizardAddUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.wizardAddUser.Location = new System.Drawing.Point(0, 0);
            this.wizardAddUser.Name = "wizardAddUser";
            this.wizardAddUser.Pages.Add(this.wizAddPageWelcome);
            this.wizardAddUser.Pages.Add(this.wizAddPageNewUser);
            this.wizardAddUser.Pages.Add(this.wizAddPageImportToken);
            this.wizardAddUser.Pages.Add(this.wizAddSpecifyTokenValue);
            this.wizardAddUser.Pages.Add(this.wizAddConfirmInformation);
            this.wizardAddUser.Size = new System.Drawing.Size(641, 442);
            this.wizardAddUser.TabIndex = 0;
            this.wizardAddUser.Text = "Add User";
            this.wizardAddUser.Title = "Add User";
            this.wizardAddUser.TitleIcon = ((System.Drawing.Icon)(resources.GetObject("wizardAddUser.TitleIcon")));
            // 
            // wizAddPageWelcome
            // 
            this.wizAddPageWelcome.AllowBack = false;
            this.wizAddPageWelcome.AllowNext = false;
            this.wizAddPageWelcome.Controls.Add(this.lblIntro);
            this.wizAddPageWelcome.Controls.Add(this.clnkCreateNewUserImportToken);
            this.wizAddPageWelcome.Controls.Add(this.clnkCreateNewUserAndToken);
            this.wizAddPageWelcome.Name = "wizAddPageWelcome";
            this.wizAddPageWelcome.ShowNext = false;
            this.wizAddPageWelcome.Size = new System.Drawing.Size(594, 288);
            this.wizAddPageWelcome.TabIndex = 0;
            this.wizAddPageWelcome.Text = "Add a new user";
            // 
            // lblIntro
            // 
            this.lblIntro.AutoSize = true;
            this.lblIntro.Location = new System.Drawing.Point(23, 20);
            this.lblIntro.Name = "lblIntro";
            this.lblIntro.Size = new System.Drawing.Size(475, 15);
            this.lblIntro.TabIndex = 3;
            this.lblIntro.Text = "Welcome to the Add new User wizard. Pleasec choose from one of the following opti" +
    "ons:";
            // 
            // clnkCreateNewUserImportToken
            // 
            this.clnkCreateNewUserImportToken.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.clnkCreateNewUserImportToken.Location = new System.Drawing.Point(23, 130);
            this.clnkCreateNewUserImportToken.Name = "clnkCreateNewUserImportToken";
            this.clnkCreateNewUserImportToken.Note = "Create a new user and import an existing token from a PSKC file for the new user";
            this.clnkCreateNewUserImportToken.Size = new System.Drawing.Size(463, 60);
            this.clnkCreateNewUserImportToken.TabIndex = 2;
            this.clnkCreateNewUserImportToken.Text = "Create new User and Import Token";
            this.clnkCreateNewUserImportToken.UseVisualStyleBackColor = true;
            this.clnkCreateNewUserImportToken.Click += new System.EventHandler(this.clnkCreateNewUserImportToken_Click);
            // 
            // clnkCreateNewUserAndToken
            // 
            this.clnkCreateNewUserAndToken.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.clnkCreateNewUserAndToken.Location = new System.Drawing.Point(23, 52);
            this.clnkCreateNewUserAndToken.Name = "clnkCreateNewUserAndToken";
            this.clnkCreateNewUserAndToken.Note = "Create a new user and assign a new token to the newly created user";
            this.clnkCreateNewUserAndToken.Size = new System.Drawing.Size(463, 60);
            this.clnkCreateNewUserAndToken.TabIndex = 0;
            this.clnkCreateNewUserAndToken.Text = "Create new User and Token";
            this.clnkCreateNewUserAndToken.UseVisualStyleBackColor = true;
            this.clnkCreateNewUserAndToken.Click += new System.EventHandler(this.clnkCreateNewUserAndToken_Click);
            // 
            // wizAddPageNewUser
            // 
            this.wizAddPageNewUser.Controls.Add(this.label1);
            this.wizAddPageNewUser.Controls.Add(this.txtEmailAddress);
            this.wizAddPageNewUser.Controls.Add(this.lblEmail);
            this.wizAddPageNewUser.Controls.Add(this.txtPIN);
            this.wizAddPageNewUser.Controls.Add(this.lblPIN);
            this.wizAddPageNewUser.Controls.Add(this.txtUsername);
            this.wizAddPageNewUser.Controls.Add(this.lblUsername);
            this.wizAddPageNewUser.Name = "wizAddPageNewUser";
            this.wizAddPageNewUser.Size = new System.Drawing.Size(594, 288);
            this.wizAddPageNewUser.TabIndex = 1;
            this.wizAddPageNewUser.Text = "User Information";
            this.wizAddPageNewUser.Commit += new System.EventHandler<AeroWizard.WizardPageConfirmEventArgs>(this.wizAddPageNewUser_Commit);
            this.wizAddPageNewUser.Initialize += new System.EventHandler<AeroWizard.WizardPageInitEventArgs>(this.wizAddPageNewUser_Initialize);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(346, 15);
            this.label1.TabIndex = 14;
            this.label1.Text = "Please fill in the information below about the new user to create:";
            // 
            // txtEmailAddress
            // 
            this.txtEmailAddress.Location = new System.Drawing.Point(119, 113);
            this.txtEmailAddress.Name = "txtEmailAddress";
            this.txtEmailAddress.Size = new System.Drawing.Size(178, 23);
            this.txtEmailAddress.TabIndex = 13;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(13, 116);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(84, 15);
            this.lblEmail.TabIndex = 12;
            this.lblEmail.Text = "Email Address:";
            // 
            // txtPIN
            // 
            this.txtPIN.Location = new System.Drawing.Point(119, 85);
            this.txtPIN.Name = "txtPIN";
            this.txtPIN.Size = new System.Drawing.Size(96, 23);
            this.txtPIN.TabIndex = 11;
            // 
            // lblPIN
            // 
            this.lblPIN.AutoSize = true;
            this.lblPIN.Location = new System.Drawing.Point(13, 88);
            this.lblPIN.Name = "lblPIN";
            this.lblPIN.Size = new System.Drawing.Size(29, 15);
            this.lblPIN.TabIndex = 10;
            this.lblPIN.Text = "PIN:";
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(119, 57);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(178, 23);
            this.txtUsername.TabIndex = 9;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(13, 60);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(63, 15);
            this.lblUsername.TabIndex = 8;
            this.lblUsername.Text = "Username:";
            // 
            // wizAddPageImportToken
            // 
            this.wizAddPageImportToken.Controls.Add(this.pnlImportToken);
            this.wizAddPageImportToken.Controls.Add(this.label2);
            this.wizAddPageImportToken.Name = "wizAddPageImportToken";
            this.wizAddPageImportToken.Size = new System.Drawing.Size(594, 288);
            this.wizAddPageImportToken.TabIndex = 2;
            this.wizAddPageImportToken.Text = "Import Token";
            // 
            // pnlImportToken
            // 
            this.pnlImportToken.Controls.Add(this.clnkSpecifyTokenInformation);
            this.pnlImportToken.Controls.Add(this.clnkImportTokenFromFile);
            this.pnlImportToken.Location = new System.Drawing.Point(3, 41);
            this.pnlImportToken.Name = "pnlImportToken";
            this.pnlImportToken.Size = new System.Drawing.Size(539, 200);
            this.pnlImportToken.TabIndex = 1;
            // 
            // clnkSpecifyTokenInformation
            // 
            this.clnkSpecifyTokenInformation.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.clnkSpecifyTokenInformation.Location = new System.Drawing.Point(17, 92);
            this.clnkSpecifyTokenInformation.Name = "clnkSpecifyTokenInformation";
            this.clnkSpecifyTokenInformation.Note = "Manually enter a token secret key or seed value";
            this.clnkSpecifyTokenInformation.Size = new System.Drawing.Size(470, 60);
            this.clnkSpecifyTokenInformation.TabIndex = 1;
            this.clnkSpecifyTokenInformation.Text = "Enter token information";
            this.clnkSpecifyTokenInformation.UseVisualStyleBackColor = true;
            this.clnkSpecifyTokenInformation.Click += new System.EventHandler(this.clnkSpecifyTokenInformation_Click);
            // 
            // clnkImportTokenFromFile
            // 
            this.clnkImportTokenFromFile.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.clnkImportTokenFromFile.Location = new System.Drawing.Point(17, 15);
            this.clnkImportTokenFromFile.Name = "clnkImportTokenFromFile";
            this.clnkImportTokenFromFile.Note = "Import an existing token saved in PSKC format from a file";
            this.clnkImportTokenFromFile.Size = new System.Drawing.Size(470, 60);
            this.clnkImportTokenFromFile.TabIndex = 0;
            this.clnkImportTokenFromFile.Text = "Import token from file";
            this.clnkImportTokenFromFile.UseVisualStyleBackColor = true;
            this.clnkImportTokenFromFile.Click += new System.EventHandler(this.clnkImportTokenFromFile_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(332, 15);
            this.label2.TabIndex = 0;
            this.label2.Text = "Please choose how you wish to import the token information:";
            // 
            // wizAddSpecifyTokenValue
            // 
            this.wizAddSpecifyTokenValue.Controls.Add(this.txtSecretKey);
            this.wizAddSpecifyTokenValue.Controls.Add(this.lblSecretKey);
            this.wizAddSpecifyTokenValue.Controls.Add(this.radSpecifyEnterSecretKeyHex);
            this.wizAddSpecifyTokenValue.Controls.Add(this.radSpecifyEnterSecretKeyBase32);
            this.wizAddSpecifyTokenValue.Controls.Add(this.lblSpecifyToken);
            this.wizAddSpecifyTokenValue.Name = "wizAddSpecifyTokenValue";
            this.wizAddSpecifyTokenValue.NextPage = this.wizAddConfirmInformation;
            this.wizAddSpecifyTokenValue.Size = new System.Drawing.Size(594, 288);
            this.wizAddSpecifyTokenValue.TabIndex = 4;
            this.wizAddSpecifyTokenValue.Text = "Specify token seed value";
            this.wizAddSpecifyTokenValue.Commit += new System.EventHandler<AeroWizard.WizardPageConfirmEventArgs>(this.wizAddSpecifyTokenValue_Commit);
            // 
            // txtSecretKey
            // 
            this.txtSecretKey.Location = new System.Drawing.Point(103, 47);
            this.txtSecretKey.Name = "txtSecretKey";
            this.txtSecretKey.Size = new System.Drawing.Size(300, 23);
            this.txtSecretKey.TabIndex = 4;
            // 
            // lblSecretKey
            // 
            this.lblSecretKey.AutoSize = true;
            this.lblSecretKey.Location = new System.Drawing.Point(33, 50);
            this.lblSecretKey.Name = "lblSecretKey";
            this.lblSecretKey.Size = new System.Drawing.Size(64, 15);
            this.lblSecretKey.TabIndex = 3;
            this.lblSecretKey.Text = "Secret Key:";
            // 
            // radSpecifyEnterSecretKeyHex
            // 
            this.radSpecifyEnterSecretKeyHex.AutoSize = true;
            this.radSpecifyEnterSecretKeyHex.Location = new System.Drawing.Point(209, 80);
            this.radSpecifyEnterSecretKeyHex.Name = "radSpecifyEnterSecretKeyHex";
            this.radSpecifyEnterSecretKeyHex.Size = new System.Drawing.Size(166, 19);
            this.radSpecifyEnterSecretKeyHex.TabIndex = 2;
            this.radSpecifyEnterSecretKeyHex.Text = "Hex (OATH Toolkit) format";
            this.radSpecifyEnterSecretKeyHex.UseVisualStyleBackColor = true;
            // 
            // radSpecifyEnterSecretKeyBase32
            // 
            this.radSpecifyEnterSecretKeyBase32.AutoSize = true;
            this.radSpecifyEnterSecretKeyBase32.Checked = true;
            this.radSpecifyEnterSecretKeyBase32.Location = new System.Drawing.Point(33, 80);
            this.radSpecifyEnterSecretKeyBase32.Name = "radSpecifyEnterSecretKeyBase32";
            this.radSpecifyEnterSecretKeyBase32.Size = new System.Drawing.Size(149, 19);
            this.radSpecifyEnterSecretKeyBase32.TabIndex = 1;
            this.radSpecifyEnterSecretKeyBase32.TabStop = true;
            this.radSpecifyEnterSecretKeyBase32.Text = "Base32 (Google) format";
            this.radSpecifyEnterSecretKeyBase32.UseVisualStyleBackColor = true;
            // 
            // lblSpecifyToken
            // 
            this.lblSpecifyToken.AutoSize = true;
            this.lblSpecifyToken.Location = new System.Drawing.Point(15, 15);
            this.lblSpecifyToken.Name = "lblSpecifyToken";
            this.lblSpecifyToken.Size = new System.Drawing.Size(301, 15);
            this.lblSpecifyToken.TabIndex = 0;
            this.lblSpecifyToken.Text = "Please enter the details for the token you wish to import";
            // 
            // wizAddConfirmInformation
            // 
            this.wizAddConfirmInformation.Controls.Add(this.lblConfirmTokenSeedValue);
            this.wizAddConfirmInformation.Controls.Add(this.lblConfirmTokenSeed);
            this.wizAddConfirmInformation.Controls.Add(this.lblConfirmTokenState);
            this.wizAddConfirmInformation.Controls.Add(this.lblConfirmPINValue);
            this.wizAddConfirmInformation.Controls.Add(this.lblConfirmPIN);
            this.wizAddConfirmInformation.Controls.Add(this.lblConfirmEmailValue);
            this.wizAddConfirmInformation.Controls.Add(this.lblConfirmEmail);
            this.wizAddConfirmInformation.Controls.Add(this.lblConfirmUsernameValue);
            this.wizAddConfirmInformation.Controls.Add(this.lblConfirmUsername);
            this.wizAddConfirmInformation.Controls.Add(this.lblConfirm);
            this.wizAddConfirmInformation.IsFinishPage = true;
            this.wizAddConfirmInformation.Name = "wizAddConfirmInformation";
            this.wizAddConfirmInformation.Size = new System.Drawing.Size(594, 288);
            this.wizAddConfirmInformation.TabIndex = 3;
            this.wizAddConfirmInformation.Text = "Confirm Information";
            this.wizAddConfirmInformation.Commit += new System.EventHandler<AeroWizard.WizardPageConfirmEventArgs>(this.wizAddConfirmInformation_Commit);
            this.wizAddConfirmInformation.Initialize += new System.EventHandler<AeroWizard.WizardPageInitEventArgs>(this.wizAddConfirmInformation_Initialize);
            // 
            // lblConfirmTokenSeedValue
            // 
            this.lblConfirmTokenSeedValue.AutoSize = true;
            this.lblConfirmTokenSeedValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmTokenSeedValue.Location = new System.Drawing.Point(117, 180);
            this.lblConfirmTokenSeedValue.Name = "lblConfirmTokenSeedValue";
            this.lblConfirmTokenSeedValue.Size = new System.Drawing.Size(25, 15);
            this.lblConfirmTokenSeedValue.TabIndex = 9;
            this.lblConfirmTokenSeedValue.Text = "n/a";
            // 
            // lblConfirmTokenSeed
            // 
            this.lblConfirmTokenSeed.AutoSize = true;
            this.lblConfirmTokenSeed.Location = new System.Drawing.Point(31, 180);
            this.lblConfirmTokenSeed.Name = "lblConfirmTokenSeed";
            this.lblConfirmTokenSeed.Size = new System.Drawing.Size(70, 15);
            this.lblConfirmTokenSeed.TabIndex = 8;
            this.lblConfirmTokenSeed.Text = "Token Seed:";
            // 
            // lblConfirmTokenState
            // 
            this.lblConfirmTokenState.AutoSize = true;
            this.lblConfirmTokenState.Location = new System.Drawing.Point(31, 151);
            this.lblConfirmTokenState.Name = "lblConfirmTokenState";
            this.lblConfirmTokenState.Size = new System.Drawing.Size(302, 15);
            this.lblConfirmTokenState.TabIndex = 7;
            this.lblConfirmTokenState.Text = "A new token will be initialized for the newly created user";
            // 
            // lblConfirmPINValue
            // 
            this.lblConfirmPINValue.AutoSize = true;
            this.lblConfirmPINValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmPINValue.Location = new System.Drawing.Point(117, 120);
            this.lblConfirmPINValue.Name = "lblConfirmPINValue";
            this.lblConfirmPINValue.Size = new System.Drawing.Size(25, 15);
            this.lblConfirmPINValue.TabIndex = 6;
            this.lblConfirmPINValue.Text = "n/a";
            // 
            // lblConfirmPIN
            // 
            this.lblConfirmPIN.AutoSize = true;
            this.lblConfirmPIN.Location = new System.Drawing.Point(31, 120);
            this.lblConfirmPIN.Name = "lblConfirmPIN";
            this.lblConfirmPIN.Size = new System.Drawing.Size(29, 15);
            this.lblConfirmPIN.TabIndex = 5;
            this.lblConfirmPIN.Text = "PIN:";
            // 
            // lblConfirmEmailValue
            // 
            this.lblConfirmEmailValue.AutoSize = true;
            this.lblConfirmEmailValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmEmailValue.Location = new System.Drawing.Point(117, 91);
            this.lblConfirmEmailValue.Name = "lblConfirmEmailValue";
            this.lblConfirmEmailValue.Size = new System.Drawing.Size(25, 15);
            this.lblConfirmEmailValue.TabIndex = 4;
            this.lblConfirmEmailValue.Text = "n/a";
            // 
            // lblConfirmEmail
            // 
            this.lblConfirmEmail.AutoSize = true;
            this.lblConfirmEmail.Location = new System.Drawing.Point(31, 91);
            this.lblConfirmEmail.Name = "lblConfirmEmail";
            this.lblConfirmEmail.Size = new System.Drawing.Size(84, 15);
            this.lblConfirmEmail.TabIndex = 3;
            this.lblConfirmEmail.Text = "Email Address:";
            // 
            // lblConfirmUsernameValue
            // 
            this.lblConfirmUsernameValue.AutoSize = true;
            this.lblConfirmUsernameValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmUsernameValue.Location = new System.Drawing.Point(117, 63);
            this.lblConfirmUsernameValue.Name = "lblConfirmUsernameValue";
            this.lblConfirmUsernameValue.Size = new System.Drawing.Size(25, 15);
            this.lblConfirmUsernameValue.TabIndex = 2;
            this.lblConfirmUsernameValue.Text = "n/a";
            // 
            // lblConfirmUsername
            // 
            this.lblConfirmUsername.AutoSize = true;
            this.lblConfirmUsername.Location = new System.Drawing.Point(31, 63);
            this.lblConfirmUsername.Name = "lblConfirmUsername";
            this.lblConfirmUsername.Size = new System.Drawing.Size(63, 15);
            this.lblConfirmUsername.TabIndex = 1;
            this.lblConfirmUsername.Text = "Username:";
            // 
            // lblConfirm
            // 
            this.lblConfirm.AutoSize = true;
            this.lblConfirm.Location = new System.Drawing.Point(14, 25);
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.Size = new System.Drawing.Size(447, 15);
            this.lblConfirm.TabIndex = 0;
            this.lblConfirm.Text = "Please review the information below and then click \'Confirm\' to create the new us" +
    "er";
            // 
            // errAddUser
            // 
            this.errAddUser.ContainerControl = this;
            // 
            // AddUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(641, 442);
            this.Controls.Add(this.wizardAddUser);
            this.glassExtenderProvider1.SetGlassMargins(this, new System.Windows.Forms.Padding(0));
            this.Name = "AddUser";
            this.Text = "AddUser";
            this.Load += new System.EventHandler(this.AddUser_Load);
            ((System.ComponentModel.ISupportInitialize)(this.wizardAddUser)).EndInit();
            this.wizAddPageWelcome.ResumeLayout(false);
            this.wizAddPageWelcome.PerformLayout();
            this.wizAddPageNewUser.ResumeLayout(false);
            this.wizAddPageNewUser.PerformLayout();
            this.wizAddPageImportToken.ResumeLayout(false);
            this.wizAddPageImportToken.PerformLayout();
            this.pnlImportToken.ResumeLayout(false);
            this.wizAddSpecifyTokenValue.ResumeLayout(false);
            this.wizAddSpecifyTokenValue.PerformLayout();
            this.wizAddConfirmInformation.ResumeLayout(false);
            this.wizAddConfirmInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errAddUser)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private AeroWizard.WizardControl wizardAddUser;
        private AeroWizard.WizardPage wizAddPageWelcome;
        private Microsoft.Win32.DesktopWindowManager.GlassExtenderProvider glassExtenderProvider1;
        private Core.Controls.CommandLink clnkCreateNewUserImportToken;
        private Core.Controls.CommandLink clnkCreateNewUserAndToken;
        private System.Windows.Forms.Label lblIntro;
        private AeroWizard.WizardPage wizAddPageNewUser;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtEmailAddress;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtPIN;
        private System.Windows.Forms.Label lblPIN;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblUsername;
        private AeroWizard.WizardPage wizAddPageImportToken;
        private System.Windows.Forms.Panel pnlImportToken;
        private Core.Controls.CommandLink clnkSpecifyTokenInformation;
        private Core.Controls.CommandLink clnkImportTokenFromFile;
        private System.Windows.Forms.Label label2;
        private AeroWizard.WizardPage wizAddConfirmInformation;
        private System.Windows.Forms.Label lblConfirmTokenSeedValue;
        private System.Windows.Forms.Label lblConfirmTokenSeed;
        private System.Windows.Forms.Label lblConfirmTokenState;
        private System.Windows.Forms.Label lblConfirmPINValue;
        private System.Windows.Forms.Label lblConfirmPIN;
        private System.Windows.Forms.Label lblConfirmEmailValue;
        private System.Windows.Forms.Label lblConfirmEmail;
        private System.Windows.Forms.Label lblConfirmUsernameValue;
        private System.Windows.Forms.Label lblConfirmUsername;
        private System.Windows.Forms.Label lblConfirm;
        private AeroWizard.WizardPage wizAddSpecifyTokenValue;
        private System.Windows.Forms.Label lblSpecifyToken;
        private System.Windows.Forms.TextBox txtSecretKey;
        private System.Windows.Forms.Label lblSecretKey;
        private System.Windows.Forms.RadioButton radSpecifyEnterSecretKeyHex;
        private System.Windows.Forms.RadioButton radSpecifyEnterSecretKeyBase32;
        private System.Windows.Forms.ErrorProvider errAddUser;

    }
}
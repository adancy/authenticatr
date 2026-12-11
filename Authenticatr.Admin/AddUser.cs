using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

using Authenticatr.Core.Controls;
using Authenticatr.Core.User;
using Authenticatr.Core.Util;
using Authenticatr.Core;

namespace Authenticatr.Admin {
    public partial class AddUser : Form {
        public AddUser() {
            InitializeComponent();
        }

        private void wizAddConfirmInformation_Initialize(object sender, AeroWizard.WizardPageInitEventArgs e) {
            SetConfirmPageValues();
        }

        protected bool _importToken = false;
        protected bool _importTokenFromFile = true;
        protected string _importPath = "";
        protected byte[] _seedValue;

        protected AuthenticatedUser mNewUser;
        public AuthenticatedUser NewUser {
            get { return mNewUser; }
        }

        private void SetConfirmPageValues() {
            lblConfirmUsernameValue.Text = txtUsername.Text;
            lblConfirmEmailValue.Text = txtEmailAddress.Text;
            lblConfirmPINValue.Text = txtPIN.Text;
            lblConfirmTokenSeedValue.Text = "n/a";
            if (_importToken) {
                if (_importTokenFromFile) {
                    lblConfirmTokenState.Text = "Token will be imported from selected PSKC file";
                    lblConfirmTokenSeedValue.Text = PSKCHelper.ByteArrayToBase32String(_seedValue);
                } else {
                    lblConfirmTokenState.Text = "Token will be generated as per specified seed value";
                    lblConfirmTokenSeedValue.Text = PSKCHelper.ByteArrayToBase32String(_seedValue);
                }
            } else {
                lblConfirmTokenState.Text = "A new token will be initialized for the newly created user";
            }
        }

        private void clnkCreateNewUserAndToken_Click(object sender, EventArgs e) {
            _importToken = false;
            wizardAddUser.NextPage(wizAddPageNewUser);
        }

        private void clnkCreateNewUserImportToken_Click(object sender, EventArgs e) {
            _importToken = true;
            wizardAddUser.NextPage(wizAddPageNewUser);
        }

        private void wizAddPageNewUser_Initialize(object sender, AeroWizard.WizardPageInitEventArgs e) {
            if (_importToken) {
                wizAddPageNewUser.NextPage = wizAddPageImportToken;
            } else {
                wizAddPageNewUser.NextPage = wizAddConfirmInformation;
            }
        }

        private void clnkImportTokenFromFile_Click(object sender, EventArgs e) {
            errAddUser.Clear();
            OpenFileDialog ofdTokenImport = new OpenFileDialog();
            ofdTokenImport.DefaultExt = ".pskc";
            ofdTokenImport.Filter = "Token files|*.pskc|All files|*.*";
            DialogResult res = ofdTokenImport.ShowDialog();
            if (res == DialogResult.OK) {
                if (File.Exists(ofdTokenImport.FileName)) {
                    _importPath = ofdTokenImport.FileName;
                    // Now import the token information
                    try {
                        KeyContainerType mKeyContainer = PSKCHelper.LoadPSKCContainerFromFile(ofdTokenImport.FileName);
                        string mPassword = "";
                        if (PSKCHelper.IsEncrypted(mKeyContainer)) {
                            mPassword = Prompt.ShowDialog("Please enter the password for the token file", "Encrypted token file");
                        }
                        AuthenticatedUser[] mUsers = PSKCHelper.LoadUsersFromContainer(mKeyContainer, mPassword);
                        if (mUsers != null && mUsers.Length > 0) {
                            _seedValue = mUsers[0].SecretKey;
                            wizardAddUser.NextPage(wizAddConfirmInformation);
                        }
                    } catch (InvalidOperationException) {
                        errAddUser.SetError(clnkImportTokenFromFile, "The chosen file does not contain a valid token in PSKC format");
                    }
                }
            }
        }

        private void clnkSpecifyTokenInformation_Click(object sender, EventArgs e) {
            wizardAddUser.NextPage(wizAddSpecifyTokenValue);
        }

        private void wizAddPageNewUser_Commit(object sender, AeroWizard.WizardPageConfirmEventArgs e) {
            bool hasErrors = false;
            errAddUser.Clear();
            // Validate form
            if (txtUsername.Text.Length == 0) {
                errAddUser.SetError(txtUsername, "You must specify a username for the new user");
                hasErrors = true;
            }
            if (txtPIN.Text != "" && txtPIN.Text.Length < 4) {
                errAddUser.SetError(txtPIN, "If you wish to use a PIN it must be at least 4 digits in length");
                hasErrors = true;
            }
            if (hasErrors)
                e.Cancel = true;
        }

        private void wizAddSpecifyTokenValue_Commit(object sender, AeroWizard.WizardPageConfirmEventArgs e) {
            bool hasErrors = false;
            errAddUser.Clear();
            if (txtSecretKey.Text.Length < 16) {
                errAddUser.SetError(txtSecretKey, "You must enter a valid secret key");
                hasErrors = true;
            }
            if (!hasErrors) {
                // Now try to validate the entered value
                if (radSpecifyEnterSecretKeyHex.Checked) {
                    // Is the entered key in hex format?
                    if (PSKCHelper.IsHexString(txtSecretKey.Text)) {
                        _seedValue = PSKCHelper.HexStringToByteArrayFastest(txtSecretKey.Text);
                    } else {
                        errAddUser.SetError(txtSecretKey, "The key you have entered is not a valid hex string");
                        hasErrors = true;
                    }
                } else {
                    if (PSKCHelper.IsBase32String(txtSecretKey.Text)) {
                        _seedValue = PSKCHelper.Base32StringToByteArray(txtSecretKey.Text);
                    } else {
                        errAddUser.SetError(txtSecretKey, "The key you have entered is not a valid Base32 string");
                        hasErrors = true;
                    }
                }
            }
            if (hasErrors)
                e.Cancel = true;
        }

        private void wizAddConfirmInformation_Commit(object sender, AeroWizard.WizardPageConfirmEventArgs e) {
            // Add new user
            AddNewUser();
        }

        private void AddNewUser() {
            int mPin = 0;
            int.TryParse(txtPIN.Text, out mPin);
            AuthenticatedUser mUser = new AuthenticatedUser(txtUsername.Text, mPin, _seedValue, AuthenticatedUser.STATUS_OK, "", DateTime.Now, DateHelper.MinValue, txtEmailAddress.Text, 0, 0, DateHelper.MinValue, 0);
            mNewUser = AuthenticatedUser.AddNewUser(mUser);
            LogHelper.WriteLogEntry("User " + mNewUser.Username + " created in admin console", System.Diagnostics.EventLogEntryType.Information);
        }

        private void AddUser_Load(object sender, EventArgs e) {
            InitForm();
        }

        private void InitForm() {
            _seedValue = OATHHelper.GetNewSeed();
        }
    }
}

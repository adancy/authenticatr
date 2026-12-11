using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using Authenticatr.Core.Util;
using Authenticatr.Core.User;
using Authenticatr.Core;

namespace Authenticatr.Admin {
    public partial class AddEditUserForm : Form {
        public AddEditUserForm() {
            InitializeComponent();
        }

        protected bool mUseTimer = false;

        protected bool mEdit = false;
        public bool EditForm {
            get { return mEdit; }
            set { mEdit = value; }
        }

        protected AuthenticatedUser mUser = null;
        public AuthenticatedUser User {
            get { return mUser; }
            set { mUser = value; }
        }

        protected byte[] mSeed;

        private void cmdGenerateOTP_Click(object sender, EventArgs e) {
            if (ValidUser()) {
                if (EditForm) {
                    // Update existing user
                    int mPin = 0;
                    int.TryParse(txtPIN.Text, out mPin);
                    mUser.Pin = mPin;
                    mUser.SecretKey = mSeed;
                    mUser.EmailAddress = txtEmailAddress.Text;
                    if (chkLocked.Checked) {
                        mUser.Status = AuthenticatedUser.STATUS_MANUALLYLOCKED;
                        LogHelper.WriteLogEntry("User " + mUser.Username + " manually locked in admin console", System.Diagnostics.EventLogEntryType.Information);
                    } else {
                        // If user was previously locked reset failed login attempts
                        if (mUser.Status == AuthenticatedUser.STATUS_AUTOLOCKED || mUser.Status == AuthenticatedUser.STATUS_MANUALLYLOCKED) {
                            mUser.NumFailures = 0;
                            // Log unlocking
                            LogHelper.WriteLogEntry("User " + mUser.Username + " unlocked in admin console", System.Diagnostics.EventLogEntryType.Information);
                        }
                        mUser.Status = 0;
                    }
                    User = AuthenticatedUser.UpdateUser(mUser);
                    LogHelper.WriteLogEntry("User " + mUser.Username + " details updated in admin console", System.Diagnostics.EventLogEntryType.Information);
                    // Show OTP details for newly created user
                    tabControl1.SelectTab(1);
                } else {
                    // Save new user to database
                    int mPin = 0;
                    int.TryParse(txtPIN.Text, out mPin);
                    mUser = new AuthenticatedUser(txtUsername.Text, mPin, mSeed, chkLocked.Checked ? -1 : 0, "", DateTime.Now, DateHelper.MinValue, txtEmailAddress.Text, 0, 0, DateHelper.MinValue, 0);
                    User = AuthenticatedUser.AddNewUser(mUser);
                    LogHelper.WriteLogEntry("User " + mUser.Username + " created in admin console", System.Diagnostics.EventLogEntryType.Information);
                    EditForm = true;
                    this.Text = "Edit User : " + User.Username;
                    txtUsername.ReadOnly = true;
                    // Show OTP details for newly created user
                    tabControl1.SelectTab(1);
                }
            } else {
                MessageBox.Show("You must enter a valid username", "Authenticatr - Add New User", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private bool ValidUser() {
            if (txtUsername.Text.Length > 0)
                return true;
            return false;
        }

        private void AddUserForm_Load(object sender, EventArgs e) {
            if (EditForm) {
                this.Text = "Edit User : " + User.Username;
                txtUsername.Text = User.Username;
                txtPIN.Text = User.Pin.ToString();
                txtEmailAddress.Text = User.EmailAddress;
                txtUsername.ReadOnly = true;
                mSeed = User.SecretKey;
                if (User.Status == 0)
                    chkLocked.Checked = false;
                else
                    chkLocked.Checked = true;
            } else {
                this.Text = "Add New User";
                txtUsername.ReadOnly = false;
                mSeed = OATHHelper.GetNewSeed();
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e) {
            if (tabControl1.SelectedIndex == 1 && mUser == null)
                tabControl1.SelectedIndex = 0;
            UpdateTabs();
        }

        private void UpdateTabs() {
            if (tabControl1.SelectedIndex == 1) {
                if (ValidUser()) {
                    mUseTimer = true;
                    timerToken.Enabled = true;
                    UpdateOtp();
                } else {
                    mUseTimer = false;
                    timerToken.Enabled = false;
                }
            }
        }

        private void timerToken_Tick(object sender, EventArgs e) {
            UpdateOtp();
        }

        private void UpdateOtp() {
            // Generate token
            int mSecondsLeft = 0;
            lblOTPCode.Text = OATHHelper.GetTokenValue(mSeed, out mSecondsLeft);
            Image img = OATHHelper.GenerateQRCode(User.Username, mSeed);
            txtAuthKey.Text = OATHHelper.GenerateOtpAuthKeyString(User.Username, mSeed);
            progSecsLeft.Value = mSecondsLeft;
            Bitmap bmp = new Bitmap(img);
            bmp.SetResolution(96, 96);
            picQRCode.Image = bmp;
            picQRCode.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void chkLocked_CheckedChanged(object sender, EventArgs e) {
            Font myFont = chkLocked.Font;
            if (chkLocked.Checked) {
                chkLocked.Font = new Font(myFont, FontStyle.Bold);
                chkLocked.ForeColor = Color.Red;
            } else {
                chkLocked.Font = new Font(myFont, FontStyle.Regular);
                chkLocked.ForeColor = Color.Black;
            }
        }

        private void cmdResetKey_Click(object sender, EventArgs e) {
            if (MessageBox.Show("Warning! Resetting the authentication key will invalidate the existing token. Any devices with the existing token installed will need to be updated with the new token. Are you sure you wish to continue?", "Reset Token", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes) {
                mSeed = OATHHelper.GetNewSeed();
                if (mUser != null) {
                    mUser.SecretKey = mSeed;
                    mUser = AuthenticatedUser.UpdateUser(mUser);
                    UpdateOtp();
                }
            }
        }

        private void exportTokenToolStripMenuItem_Click(object sender, EventArgs e) {
            OpenFileDialog ofdChoose = new OpenFileDialog();
            ofdChoose.FileName = "token.pskc";
            ofdChoose.Filter = "PSKC Containers|*.pskc|All files|*.*";
            ofdChoose.DefaultExt = "pskc";
            ofdChoose.CheckFileExists = false;
            DialogResult res = ofdChoose.ShowDialog();
            if (res == System.Windows.Forms.DialogResult.OK) {
                string mFilename = ofdChoose.FileName;
                MemoryStream mStream = new MemoryStream();
                OATHHelper.ExportToken(mUser.mUsername, mSeed, mStream);
                using (FileStream fs = new FileStream(mFilename, FileMode.Create)) {
                    mStream.WriteTo(fs);
                }
            }
        }

        private void cmdSetKey_Click(object sender, EventArgs e) {
            if (MessageBox.Show("Warning! Resetting the authentication key will invalidate the existing token. Any devices with the existing token installed will need to be updated with the new token. Are you sure you wish to continue?", "Reset Token", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes) {
                byte[] mSeed;
                string mSeedString = "";
                DialogResult res = InputDialog.ShowInputDialog(ref mSeedString);
                if (mSeedString.Length == 40) {
                    mSeed = PSKCHelper.HexStringToByteArrayFastest(mSeedString);
                    if (mUser != null) {
                        mUser.SecretKey = mSeed;
                        mUser = AuthenticatedUser.UpdateUser(mUser);
                        UpdateOtp();
                    }
                } else {
                    MessageBox.Show("Specified seed string is not valid. Please enter a 40 character hex representation of the 20 byte seed value you wish to set.", "Invalid Seed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

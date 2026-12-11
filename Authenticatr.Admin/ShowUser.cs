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
    public partial class ShowUser : Form {
        public ShowUser() {
            InitializeComponent();
        }

        protected bool mUseTimer = false;

        protected AuthenticatedUser mUser = null;
        public AuthenticatedUser User {
            get { return mUser; }
            set { mUser = value; }
        }

        protected byte[] mSeed;

        private void AddUserForm_Load(object sender, EventArgs e) {
            this.Text = "Edit User : " + User.Username;
            mSeed = User.SecretKey;
            if (IsValidUser()) {
                mUseTimer = true;
                timerToken.Enabled = true;
                UpdateOtp();
            }
        }

        protected bool IsValidUser() {
            if (User != null)
                return true;
            return false;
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
            picQRCode.Image = img;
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

        private void exportTokenToolStripMenuItem_Click_1(object sender, EventArgs e) {
            SaveFileDialog savPSKC = new SaveFileDialog();
            savPSKC.Filter = "Token files|*.pskc|All files|*.*";
            savPSKC.DefaultExt = ".pskc";
            savPSKC.AddExtension = true;
            DialogResult res = savPSKC.ShowDialog();
            if (res == System.Windows.Forms.DialogResult.OK && savPSKC.FileName != null) {
                AuthenticatedUser[] mUsers = new AuthenticatedUser[] { User };
                if (mUsers.Length > 0) {
                    string mPassword = Prompt.ShowDialog("Please enter the password you wish to use to encrypt the resulting token file", "Specify token file password");
                    PSKCHelper.SaveUsersToPSKC(mUsers, savPSKC.FileName, mPassword);
                }
            }

        }
    }
}

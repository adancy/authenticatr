using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Windows.Forms;

using Authenticatr.Core.Settings;
using Authenticatr.Core.Util;
using Authenticatr.Core.PSKC;
using Authenticatr.Core.User;
using OATHHelper = Authenticatr.Core.OATHHelper;
using License = Authenticatr.Core.Util.License;

namespace Authenticatr.Admin {
    public partial class Authenticatr : Form {
        public Authenticatr() {
            InitializeComponent();
        }

        private void LoadSettings() {
            chkLogFailures.Checked = Settings.Instance().LogFailure;
            chkLogSuccessful.Checked = Settings.Instance().LogSuccess;
            chkRADIUS.Checked = Settings.Instance().UseRadius;
            chkAPI.Checked = Settings.Instance().UseAPIServer;
            chkLockAfterFailures.Checked = Settings.Instance().LockAfterFailures;
            numFailures.Value = Settings.Instance().LockAfterFailuresNum;
        }

        private void LoadUsers() {
            lstUsers.Items.Clear();
            AuthenticatedUser[] mUsers = AuthenticatedUser.GetAllUsers();
            foreach (AuthenticatedUser mUser in mUsers) {
                ListViewItem lvi = lstUsers.Items.Add(mUser.Username);
                if (mUser.Status == 0) {
                    lvi.ImageIndex = 0;
                } else {
                    lvi.ImageIndex = 1;
                }
                lvi.Tag = mUser;
            }
            CheckLicensingState();
        }

        private void cmdAddUser_Click(object sender, EventArgs e) {
            //AddEditUserForm frm = new AddEditUserForm();
            //frm.ShowDialog();
            //LoadUsers();
            AddUser frm = new AddUser();
            frm.ShowDialog();
            AuthenticatedUser mNewUser = frm.NewUser;
            if (mNewUser != null) {
                LoadUsers();
                ShowUser showFrm = new ShowUser();
                showFrm.User = mNewUser;
                showFrm.ShowDialog();
                LoadUsers();
            }
        }

        private void Authenticatr_Load(object sender, EventArgs e) {
            slblStatus.Text = "Version " + Application.ProductVersion;
            LoadSettings();
            CheckLicensingState();
            LoadUsers();
            CheckFirewallStatus();
            CheckServiceStatus();
            CheckTimeStatus();
        }

        private void lstUsers_SelectedIndexChanged(object sender, EventArgs e) {
            if (lstUsers.SelectedItems.Count > 0) {
                cmdEditUser.Enabled = true;
                cmdRemoveUser.Enabled = true;
            } else {
                cmdEditUser.Enabled = false;
                cmdRemoveUser.Enabled = false;
            }
        }

        private void cmdEditUser_Click(object sender, EventArgs e) {
            AddEditUserForm frm = new AddEditUserForm();
            AuthenticatedUser mUser = (AuthenticatedUser)lstUsers.SelectedItems[0].Tag;
            frm.User = mUser;
            frm.EditForm = true;
            frm.ShowDialog();
            LoadUsers();
        }

        private void cmdRemoveUser_Click(object sender, EventArgs e) {
            if (MessageBox.Show("Are you sure you want to remove the selected user? The user will no longer be able to successfully authenticate if you do so.", "Authenticatr - Remove User", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
                if (lstUsers.SelectedItems != null && lstUsers.SelectedItems.Count > 0) {
                    if ((AuthenticatedUser)lstUsers.SelectedItems[0].Tag != null && (AuthenticatedUser)lstUsers.SelectedItems[0].Tag is AuthenticatedUser) {
                        AuthenticatedUser mUser = (AuthenticatedUser)lstUsers.SelectedItems[0].Tag;
                        AuthenticatedUser.RemoveUser(mUser);
                        LogHelper.WriteLogEntry("User " + mUser.Username + " deleted in admin console", System.Diagnostics.EventLogEntryType.Information);
                        LoadUsers();
                    }
                }
            }
        }

        private void lstUsers_DoubleClick(object sender, EventArgs e) {
            if (lstUsers.SelectedItems.Count > 0) {
                AddEditUserForm frm = new AddEditUserForm();
                //ShowUser frm = new ShowUser();
                AuthenticatedUser mUser = (AuthenticatedUser)lstUsers.SelectedItems[0].Tag;
                frm.User = mUser;
                frm.EditForm = true;
                frm.ShowDialog();
                LoadUsers();
            }
        }

        private void CheckServiceStatus() {
            if (IsServiceInstalled()) {
                lblServiceInstallStatus.Text = "SERVICE INSTALLED";
                lblServiceInstallStatus.ForeColor = Color.DarkGreen;
                if (IsServiceRunning()) {
                    lblServiceRunStatus.Text = "RUNNING";
                    lblServiceRunStatus.ForeColor = Color.DarkGreen;
                    cmdStartStopService.Text = "&Stop Service";
                    cmdStartStopService.Enabled = true;
                } else {
                    lblServiceRunStatus.Text = "NOT RUNNING";
                    lblServiceRunStatus.ForeColor = Color.Red;
                    cmdStartStopService.Text = "&Start Service";
                    cmdStartStopService.Enabled = true;
                }
            } else {
                lblServiceInstallStatus.Text = "NOT INSTALLED";
                lblServiceInstallStatus.ForeColor = Color.Red;
                cmdStartStopService.Text = "&Start Service";
                cmdStartStopService.Enabled = false;
            }
        }

        private void CheckFirewallStatus() {
            if (FirewallHelper.isFirewallEnabled()) {
                if (!FirewallHelper.isAppFound("Authenticatr")) {
                    if (MessageBox.Show("The Windows Firewall is active but you do not appear to have rules to allow Authenticatr traffic to pass through. Do you want Authenticatr to automatically add the appropriate firewall rules?", "Windows Firewall", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
                        try
                        {
                            string mServicePath = ServiceHelper.GetPathOfService("Authenticatr.Service");
                            if (mServicePath != null)
                            {
                                // Add application to firewall
                                FirewallHelper.AddApplication("Authenticatr", mServicePath);
                                // Add RADIUS Port
                                if (!FirewallHelper.isPortFound(Settings.Instance().RadiusPort))
                                {
                                    FirewallHelper.AddPort("Authenticatr RADIUS Port", Settings.Instance().RadiusPort, false);
                                }
                                // Add RADIUS Accounting Port
                                if (!FirewallHelper.isPortFound(Settings.Instance().RadiusAccountingPort))
                                {
                                    FirewallHelper.AddPort("Authenticatr RADIUS Accounting Port", Settings.Instance().RadiusAccountingPort, false);
                                }
                                // Add Web API Port
                                if (!FirewallHelper.isPortFound(Settings.Instance().WebAPIPort))
                                {
                                    FirewallHelper.AddPort("Authenticatr Web API Port", Settings.Instance().WebAPIPort, true);
                                }
                            }
                        } catch (Exception ex)
                        {
                            MessageBox.Show("There was a problem adding the firewall rules. You may need to manually add firewall rules for the RADIUS ports (usually UDP ports 1812 and 1813)", "Authenticatr - Windows Firewall", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void CheckLicensingState() {
            License mLicense = Settings.Instance().AuthenticatrLicense;
            switch (mLicense.LicenseState) {
                case ((int)License.LicenseStates.Missing):
                    // Set license banner
                    lblLicensingStatus.Text = "NO LICENSE FOUND";
                    lblLicensingStatus.ForeColor = Color.Red;
                    // Update licensed features
                    if (AuthenticatedUser.GetAllUsers().Length < mLicense.UserCount) {
                        cmdAddUser.Enabled = true;
                    } else {
                        cmdAddUser.Enabled = false;
                    }
                    chkAPI.Checked = false;
                    chkAPI.Enabled = false;
                    break;
                case ((int)License.LicenseStates.Invalid):
                    lblLicensingStatus.Text = "LICENSE INVALID";
                    lblLicensingStatus.ForeColor = Color.Red;
                    cmdAddUser.Enabled = false;
                    chkAPI.Checked = false;
                    chkAPI.Enabled = false;
                    break;
                case ((int)License.LicenseStates.Valid):
                    lblLicensingStatus.Text = "VALID - " + mLicense.UserCount.ToString() + " user(s)";
                    lblLicensingStatus.ForeColor = Color.Green;
                    if (AuthenticatedUser.GetAllUsers().Length > mLicense.UserCount) {
                        cmdAddUser.Enabled = false;
                    } else {
                        cmdAddUser.Enabled = true;
                    }
                    chkAPI.Enabled = true;
                    break;
            }
        }

        private void CheckTimeStatus() {
            BackgroundWorker workerTimeStatus = new BackgroundWorker();
            workerTimeStatus.DoWork += new DoWorkEventHandler(workerTimeStatus_DoWork);
            workerTimeStatus.RunWorkerAsync();
        }

        void workerTimeStatus_DoWork(object sender, DoWorkEventArgs e) {
            // Contact trusted NTP server to get the current time and compare with system time.

            // For now use current time -- FIXME
            DateTime mNTPTime = DateHelper.GetNetworkTime();

            DateTime mSystemTime = DateTime.UtcNow;

            TimeSpan tsDifference = mSystemTime.Subtract(mNTPTime);
            if (mNTPTime > new DateTime(1900, 1, 1)) {
                if (tsDifference.TotalSeconds < 10 && tsDifference.TotalSeconds > -10) {
                    lblSystemTimeStatus.Invoke((MethodInvoker)delegate { lblSystemTimeStatus.Text = "OK"; });
                    lblSystemTimeStatus.Invoke((MethodInvoker)delegate { lblSystemTimeStatus.ForeColor = Color.DarkGreen; });
                } else if (tsDifference.TotalSeconds < 60 && tsDifference.TotalSeconds > -60) {
                    lblSystemTimeStatus.Invoke((MethodInvoker)delegate { lblSystemTimeStatus.Text = "WARNING"; });
                    lblSystemTimeStatus.Invoke((MethodInvoker)delegate { lblSystemTimeStatus.ForeColor = Color.Yellow; });
                } else {
                    lblSystemTimeStatus.Invoke((MethodInvoker)delegate { lblSystemTimeStatus.Text = "CHECK SYSTEM TIME"; });
                    lblSystemTimeStatus.Invoke((MethodInvoker)delegate { lblSystemTimeStatus.ForeColor = Color.Red; });
                }
            } else {
                lblSystemTimeStatus.Invoke((MethodInvoker)delegate { lblSystemTimeStatus.Text = "NTP SERVER FAIL"; });
                lblSystemTimeStatus.Invoke((MethodInvoker)delegate { lblSystemTimeStatus.ForeColor = Color.Red; });
            }
        }

        private bool IsServiceInstalled() {
            ServiceController SC = new ServiceController("Authenticatr.Service");
            bool mServiceIsInstalled = false;
            try {
                SC.Refresh();
                // actually we need to try access ANY of service properties
                // at least once to trigger an exception
                // not neccessarily its name
                string ServiceName = SC.DisplayName;
                mServiceIsInstalled = true;
            } catch (InvalidOperationException) { }
            return mServiceIsInstalled;
        }

        private bool IsServiceRunning() {
            ServiceController SC = new ServiceController("Authenticatr.Service");
            bool mServiceRunning = false;
            try {
                SC.Refresh();
                // actually we need to try access ANY of service properties
                // at least once to trigger an exception
                // not neccessarily its name, then check the .Status property
                if ( SC.Status == ServiceControllerStatus.Running )
                    mServiceRunning = true;
            } catch (InvalidOperationException) { }
            return mServiceRunning;
        }

        private void cmdStartStopService_Click(object sender, EventArgs e) {
            ServiceController SC = new ServiceController("Authenticatr.Service");
            bool mServiceRunning = false;
            try {
                SC.Refresh();
                // actually we need to try access ANY of service properties
                // at least once to trigger an exception
                // not neccessarily its name, then check the .Status property
                if (SC.Status == ServiceControllerStatus.Running)
                    mServiceRunning = true;
                if (mServiceRunning) {
                    SC.Stop();
                    SC.WaitForStatus(ServiceControllerStatus.Stopped, new TimeSpan(0,0,3));
                } else {
                    SC.Start();
                    try {
                        SC.WaitForStatus(ServiceControllerStatus.Running, new TimeSpan(0, 0, 3));
                    } catch (System.ServiceProcess.TimeoutException) {
                        // Do nothing, something went wrong starting the service
                    }
                }
                CheckServiceStatus();
            } catch (InvalidOperationException) { }
        }

        private void chkRADIUS_CheckedChanged(object sender, EventArgs e) {
            if (chkRADIUS.Checked || chkAPI.Checked) {
                cmdAdvanced.Enabled = true;
            } else {
                cmdAdvanced.Enabled = false;
            }
            Settings.Instance().UseRadius = chkRADIUS.Checked;
        }

        private void chkLogFailures_CheckedChanged(object sender, EventArgs e) {
            Settings.Instance().LogFailure = chkLogFailures.Checked;
        }

        private void chkLogSuccessful_CheckedChanged(object sender, EventArgs e) {
            Settings.Instance().LogSuccess = chkLogSuccessful.Checked;
        }

        private void cmdAdvancedRADIUS_Click(object sender, EventArgs e) {
            AdvancedSettings frm = new AdvancedSettings();
            frm.ShowDialog();
            if (frm.SettingsUpdated) {
                // If service is running ask user if we should trigger a reload
                if (IsServiceRunning()) {
                    if (MessageBox.Show("Do you want the Authenticatr service to reload the new settings? If not then please remember the new settings will not take effect until the service has been restarted", "Reload Service Settings", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
                        SignalService((int)ServiceHelper.AuthenticatorServiceCommands.RefreshSettingsReloadService);
                    }
                }
            }
        }

        protected void SignalService( int mCommand ) {
            ServiceController SC = new ServiceController("Authenticatr.Service");
            try {
                SC.Refresh();
                SC.ExecuteCommand(mCommand);
            } catch (InvalidOperationException) {
            }
        }

        private void chkAPI_CheckedChanged(object sender, EventArgs e) {
            if (chkAPI.Checked || chkRADIUS.Checked) {
                cmdAdvanced.Enabled = true;
            } else {
                cmdAdvanced.Enabled = false;
            }
            Settings.Instance().UseAPIServer = chkAPI.Checked;
        }

        private void cmdImportUsers_Click(object sender, EventArgs e) {
            OpenFileDialog ofdPSKC = new OpenFileDialog();
            ofdPSKC.DefaultExt = "Token files|*.token|All files|*.*";
            ofdPSKC.ShowDialog();
            if (ofdPSKC.FileName != null && File.Exists(ofdPSKC.FileName)) {
                KeyContainerType mKeyContainer = PSKCHelper.LoadPSKCContainerFromFile(ofdPSKC.FileName);
                string mPassword = "";
                if (PSKCHelper.IsEncrypted(mKeyContainer)) {
                    mPassword = Prompt.ShowDialog("Please enter the password for the token file", "Encrypted token file");
                }
                AuthenticatedUser[] mUsers = PSKCHelper.LoadUsersFromContainer(mKeyContainer, mPassword);
            }
        }

        private void cmdExportUsers_Click(object sender, EventArgs e) {
            SaveFileDialog savPSKC = new SaveFileDialog();
            savPSKC.DefaultExt = "Token files|*.token|All files|*.*";
            savPSKC.AddExtension = true;
            savPSKC.ShowDialog();
            if (savPSKC.FileName != null) {
                List<AuthenticatedUser> lstAllUsers = new List<AuthenticatedUser>();
                foreach (ListViewItem lvi in lstUsers.Items) {
                    lstAllUsers.Add((AuthenticatedUser)lvi.Tag);
                }
                AuthenticatedUser[] mAllUsers = new AuthenticatedUser[lstAllUsers.Count];
                lstAllUsers.CopyTo(mAllUsers, 0);
                if (mAllUsers.Length > 0) {
                    string mPassword = Prompt.ShowDialog("Please enter the password you wish to use to encrypt the resulting token file", "Specify token file password");
                    PSKCHelper.SaveUsersToPSKC(mAllUsers, savPSKC.FileName, mPassword);
                }
            }
        }

        private void chkLockAfterFailures_CheckedChanged(object sender, EventArgs e) {
            Settings.Instance().LockAfterFailures = chkLockAfterFailures.Checked;
        }

        private void numFailures_ValueChanged(object sender, EventArgs e) {
            Settings.Instance().LockAfterFailuresNum = (int)numFailures.Value;
        }

        private void numLockReset_ValueChanged(object sender, EventArgs e) {
            Settings.Instance().LockResetMinutes = (int)numLockReset.Value;
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e) {
            About frm = new About();
            frm.ShowDialog();
        }
    }
}

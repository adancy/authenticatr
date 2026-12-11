using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using Authenticatr.Core.Settings;
using Authenticatr.Core.Util;

namespace Authenticatr.Admin {
    public partial class AdvancedSettings : Form {
        public AdvancedSettings() {
            InitializeComponent();
        }

        bool mRadiusPortChanged = false;
        bool mRadiusAccountingPortChanged = false;
        bool mWebAPIPortChanged = false;
        int mOldRadiusPort;
        int mOldRadiusAccountingPort;
        int mOldWebAPIPort;
        bool mOKToClose = false;
        bool mSettingsUpdated = false;

        public bool SettingsUpdated {
            get {
                return mSettingsUpdated;
            }
            set {
                mSettingsUpdated = value;
            }
        }

        private void cmdCancel_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void AdvancedSettings_FormClosing(object sender, FormClosingEventArgs e) {
            if (!mOKToClose) {
                if (MessageBox.Show("Are you sure you wish to cancel without saving any changes?", "Advanced Settings", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) {
                    e.Cancel = true;
                }
            }
        }

        private void AdvancedSettings_Load(object sender, EventArgs e) {
            LoadAdvancedSettings();
        }

        private void LoadAdvancedSettings() {
            numRADIUSPort.Value = Settings.Instance().RadiusPort;
            numRADIUSAccountingPort.Value = Settings.Instance().RadiusAccountingPort;
            if (Settings.Instance().RadiusIP != null) {
                switch (Settings.Instance().RadiusIP) {
                    case "127.0.0.1":
                        radRADIUSLocalhost.Checked = true;
                        break;
                    case "*":
                    default:
                        radRADIUSAnyIP.Checked = true;
                        break;
                }
            }
            numWebAPIPort.Value = Settings.Instance().WebAPIPort;
            if (Settings.Instance().WebAPIIP != null) {
                switch (Settings.Instance().WebAPIIP) {
                    case "127.0.0.1":
                        radWebAPILocalhost.Checked = true;
                        break;
                    case "*":
                    default:
                        radWebAPIAll.Checked = true;
                        break;
                }
            }
            if (Settings.Instance().RadiusSharedKey != null) {
                txtRADIUSSharedKey.Text = Settings.Instance().RadiusSharedKey;
            }

            chkProxyUnmatchedRADIUS.Checked = false;
            chkProxyUnmatchedRADIUS.Checked = true;
            if (Settings.Instance().ProxyRADIUSServer != null) {
                txtProxyRADIUSServer.Text = Settings.Instance().ProxyRADIUSServer;
            }
            numProxyRADIUSPort.Value = Settings.Instance().ProxyRADIUSPort;
            if (Settings.Instance().ProxyRADIUSServer != null) {
                txtProxyRADIUSSharedKey.Text = Settings.Instance().ProxyRADIUSSharedKey;
            }

            mOldRadiusPort = (int)numRADIUSPort.Value;
            mOldRadiusAccountingPort = (int)numRADIUSAccountingPort.Value;
            mOldWebAPIPort = (int)numWebAPIPort.Value;
        }

        private void cmdUpdate_Click(object sender, EventArgs e) {
            if (!ValidateRadiusSharedKey())
                return;
            SaveAdvancedSettings();
            mOKToClose = true;
            mSettingsUpdated = true;
            this.Close();
        }

        private bool ValidateRadiusSharedKey() {
            string mSecret = txtRADIUSSharedKey.Text;
            string mProblem = null;
            if (string.IsNullOrEmpty(mSecret)) {
                mProblem = "Enter a RADIUS shared secret. Your RADIUS clients must be configured with the same secret.";
            } else if (mSecret == Settings.LegacyDefaultRadiusSharedKey) {
                mProblem = "That is the old built-in default secret, which is published in the Authenticatr source code. Enter a different secret.";
            }
            if (mProblem == null)
                return true;

            MessageBox.Show(mProblem, "Advanced Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtRADIUSSharedKey.Focus();
            return false;
        }

        private void SaveAdvancedSettings() {
            // RADIUS config
            Settings.Instance().RadiusSharedKey = txtRADIUSSharedKey.Text;
            Settings.Instance().RadiusPort = (int)numRADIUSPort.Value;
            Settings.Instance().RadiusAccountingPort = (int)numRADIUSAccountingPort.Value;
            if (radRADIUSLocalhost.Checked) {
                Settings.Instance().RadiusIP = "127.0.0.1";
            } else {
                Settings.Instance().RadiusIP = "*";
            }

            // Web API config
            Settings.Instance().WebAPIPort = (int)numWebAPIPort.Value;
            if (radWebAPILocalhost.Checked) {
                Settings.Instance().WebAPIIP = "127.0.0.1";
            } else {
                Settings.Instance().WebAPIIP = "*";
            }

            // Proxy RADIUS config
            Settings.Instance().ProxyUnmatchedRADIUSRequests = chkProxyUnmatchedRADIUS.Checked;
            if (chkProxyUnmatchedRADIUS.Checked) {
                Settings.Instance().ProxyRADIUSServer = txtProxyRADIUSServer.Text;
                Settings.Instance().ProxyRADIUSPort = (int)numProxyRADIUSPort.Value;
                Settings.Instance().ProxyRADIUSSharedKey = txtProxyRADIUSSharedKey.Text;
            } else {
                Settings.Instance().ProxyRADIUSServer = "";
                Settings.Instance().ProxyRADIUSPort = 1645;
                Settings.Instance().ProxyRADIUSSharedKey = "";
            }

            if (mRadiusPortChanged || mRadiusAccountingPortChanged || mWebAPIPortChanged) {
                if (FirewallHelper.isFirewallEnabled()) {
                    if (MessageBox.Show("Warning - you have changed to a non-default port number which may conflict with your Windows Firewall settings. Do you want Authenticatr to try to automatically update Windows Firewall with the new port numbers?", "Update Windows Firewall", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
                        if (mOldRadiusPort != (int)numRADIUSPort.Value) {
                            FirewallHelper.UpdatePort(mOldRadiusPort, (int)numRADIUSPort.Value, "Authenticatr RADIUS Port", false);
                        }
                        if (mOldRadiusAccountingPort != (int)numRADIUSAccountingPort.Value) {
                            FirewallHelper.UpdatePort(mOldRadiusAccountingPort, (int)numRADIUSAccountingPort.Value, "Authenticatr RADIUS Accounting Port", false);
                        }
                        if (mOldWebAPIPort != (int)numWebAPIPort.Value) {
                            FirewallHelper.UpdatePort(mOldWebAPIPort, (int)numWebAPIPort.Value, "Authenticatr Web API Port", true);
                        }
                    }
                }
            }
        }

        private void numRADIUSPort_ValueChanged(object sender, EventArgs e) {
            mRadiusPortChanged = true;
        }

        private void numWebAPIPort_ValueChanged(object sender, EventArgs e) {
            mWebAPIPortChanged = true;
        }

        private void numRADIUSAccountingPort_ValueChanged(object sender, EventArgs e) {
            mRadiusAccountingPortChanged = true;
        }
    }
}

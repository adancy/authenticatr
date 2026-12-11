using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

using Authenticatr.Core.Settings;
using Authenticatr.Core.Util;
using License = Authenticatr.Core.Util.License;

namespace Authenticatr.Admin {
    static class Program {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args) {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length == 1 && args[0] == "INSTALLER") { Process.Start(Application.ExecutablePath); return; }
            //License mLicense = LicenseHelper.LoadLicense();
            License mLicense = new License("LICENSED USER", "", 9999, DateTime.Now, (int)License.LicenseStates.Valid, "");
            Settings.Instance().AuthenticatrLicense = mLicense;
            Application.Run(new Authenticatr());
        }
    }
}

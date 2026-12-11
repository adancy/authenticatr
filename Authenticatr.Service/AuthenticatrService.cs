using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;

using Topshelf;

using Authenticatr.Core.Radius;

using Authenticatr.Core.Settings;
using Authenticatr.Core.Util;
using Authenticatr.Core.User;
using Authenticatr.Service.Radius;
using License = Authenticatr.Core.Util.License;
using System.Management;

namespace Authenticatr.Service {
    public class AuthenticatrService {

        private Exception _asyncException;

        public AuthenticatrService() {
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);
        }

        protected bool isStarted = false;
        protected Thread mThread;
        protected ManualResetEvent _shutdownEvent = new ManualResetEvent(false);
        private RadiusProxy mRADIUSServer;
        private ApiServer mApiServer;
        private Timer timScheduled;
        private HostControl _hostControl;

        public bool Start(HostControl hostControl) {
            _hostControl = hostControl;

            mThread = new Thread(this.StartService);
            mThread.Start();

            return true;
        }

        public void StartService() {
            StartThings();
        }

        public bool Stop(HostControl hostControl) {
            StopThings();

            if (_asyncException != null)
                throw new InvalidOperationException("Unhandled exception in service", _asyncException);

            return true;
        }

        public void StopService() {
            if (this.mApiServer != null) {
                this.mApiServer.Stop();
            }
            if (this.mRADIUSServer != null) {
                this.mRADIUSServer.Stop();
            }
            mThread.Abort();
        }

        public void ReloadService() {
            StopThings();
            StartThings();
        }

        protected void StopThings() {
            // Stop existing threads
            StopService();
            if (timScheduled != null) {
                timScheduled.Dispose();
                timScheduled = null;
            }
            _shutdownEvent.Set();
            if (!mThread.Join(3000)) {
                mThread.Abort();
            }
        }

        protected void StartThings() {
            if (this.isStarted == true)
                return;

            bool mUseProxy = Settings.Instance().ProxyUnmatchedRADIUSRequests;

            // Check licensing state
            //License mLicense = LicenseHelper.LoadLicense();
            License mLicense = new License("LICENSED USER","", 9999, DateTime.Now, (int)License.LicenseStates.Valid, "");
            Settings.Instance().AuthenticatrLicense = mLicense;

            if (Settings.Instance().UseAPIServer) {
                string mAPIIP = Settings.Instance().WebAPIIP;
                int mAPIPort = Settings.Instance().WebAPIPort;
                mApiServer = new ApiServer();
                mApiServer.IP = mAPIIP;
                mApiServer.Port = mAPIPort;
                mApiServer.Start();
            }

            if (Settings.Instance().UseRadius) {

                string mAuthIPString = Settings.Instance().RadiusIP;
                IPAddress mAuthIP = null;
                if (mAuthIPString != "*") {
                    IPAddress.TryParse(mAuthIPString, out mAuthIP);
                }
                // Start RADIUS Server
                mRADIUSServer = new RadiusServer {
                    AcctPort = Settings.Instance().RadiusAccountingPort,
                    AuthPort = Settings.Instance().RadiusPort,
                    ListenAccountIp = IPAddress.Parse("127.0.0.1"),
                    ListenAuthIp = mAuthIP
                };
                mRADIUSServer.Start(true, false, mUseProxy);
            }

            // Start the timer
            timScheduled = new Timer(TimerCallback, null, 30000, 30000);

            while (!_shutdownEvent.WaitOne(0)) {
                Thread.Sleep(1000);
                DoScheduledWork();
            }
        }

        protected void AbortService() {
            _hostControl?.Stop();
        }

        protected void DoScheduledWork() {
            int mLockResetMinutes = Settings.Instance().LockResetMinutes;
            if (mLockResetMinutes > 0) {
                AuthenticatedUser[] mUsers = AuthenticatedUser.GetAllUsers();
                foreach (AuthenticatedUser mUser in mUsers) {
                    if (mUser.Status == AuthenticatedUser.STATUS_AUTOLOCKED && mUser.DateLocked < DateTime.Now.AddMinutes(0 - mLockResetMinutes)) {
                        mUser.UnlockUser();
                        LogHelper.WriteLogEntry("User auto-unlocked: " + mUser.Username, System.Diagnostics.EventLogEntryType.Information);
                    }
                }
            }
        }

        public void ReloadSettings( bool mRefreshService ) {
            Settings.Instance().LoadSettings();

            if (mRefreshService) {
                StopThings();

                StartThings();

                // Now start up again
            }
        }

        protected void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e) {
            Authenticatr.Core.Util.LogHelper.WriteLogEntry("Authenticatr Unhandled Exception: " + ((Exception)e.ExceptionObject).ToString(), System.Diagnostics.EventLogEntryType.Error);
            // Cache the exception and stop the service
            _asyncException = e.ExceptionObject as Exception;
            Stop(_hostControl);
        }

        private void TimerCallback(object state) {
            // Do any scheduled work
            DoScheduledWork();
        }

    }
}

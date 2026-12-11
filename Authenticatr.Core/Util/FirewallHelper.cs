using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Threading;
using NetFwTypeLib;
//using System.Windows.Forms;


namespace Authenticatr.Core.Util {

    public class FirewallHelper {

        protected static internal void OpenFirewall( string mAppName, string mAppPath, int mRADIUSPort, int mWebAPIPort ) {
            AddApplication(mAppName, mAppPath);
            AddPort("Authenticatr RADIUS Port", mRADIUSPort, true);
            AddPort("Authenticatr Web API Port", mWebAPIPort, false);
        }

        public static bool AddApplication(string mAppName, string mAppPath) {
            //mAppPath = mAppPath.Replace("\"","");
            //mAppPath = Path.GetFullPath(mAppPath);
            mAppPath = ServiceHelper.GetCleanServiceImagePath(mAppPath);
            bool mOK = false;
            INetFwAuthorizedApplications authApps = null;
            INetFwAuthorizedApplication authApp = null;
            INetFwProfile fwProfile = null;

            try {
                if (isAppFound(mAppName) == false) {
                    fwProfile = SetProfile();
                    authApps = fwProfile.AuthorizedApplications;
                    authApp = GetInstance("INetAuthApp") as INetFwAuthorizedApplication;
                    authApp.Name = mAppName;
                    authApp.ProcessImageFileName = mAppPath;
                    authApps.Add(authApp);
                    mOK = true;
                }
            } catch (Exception) { 
            } finally {
                if (authApps != null)
                    authApps = null;
                if (authApp != null)
                    authApp = null;
                if (fwProfile != null)
                    fwProfile = null;
            }
            return mOK;
        }

        public static bool AddPort(string mPortName, int mPortNumber, bool isTCP) {
            bool mOK = false;
            INetFwOpenPorts openPorts = null;
            INetFwOpenPort openPort = null;
            INetFwProfile fwProfile = null;

            try {
                if (isPortFound(mPortNumber) == false) {
                    fwProfile = SetProfile();
                    openPorts = fwProfile.GloballyOpenPorts;
                    openPort = GetInstance("INetOpenPort") as INetFwOpenPort;
                    openPort.Port = mPortNumber;
                    if (isTCP) {
                        openPort.Protocol = NET_FW_IP_PROTOCOL_.NET_FW_IP_PROTOCOL_TCP;
                    } else {
                        openPort.Protocol = NET_FW_IP_PROTOCOL_.NET_FW_IP_PROTOCOL_UDP;
                    }
                    openPort.Name = mPortName;
                    openPorts.Add(openPort);
                    mOK = true;
                }
            } catch (Exception) {
            } finally {

                if (openPorts != null)
                    openPorts = null;
                if (openPort != null)
                    openPort = null;
                if (fwProfile != null)
                    fwProfile = null;
            }
            return mOK;
        }

        public static bool RemoveApplication(string mAppName, string mAppPath) {
            bool mOK = false;
            INetFwAuthorizedApplications apps = null;
            INetFwProfile fwProfile = null;

            try {
                if (isAppFound(mAppName) == true) {
                    fwProfile = SetProfile();
                    apps = fwProfile.AuthorizedApplications;
                    apps.Remove(mAppPath);
                    mOK = true;
                }
            } catch (Exception) {
            } finally {
                if (apps != null)
                    apps = null;
                if (fwProfile != null)
                    fwProfile = null;
            }

            return mOK;
        }

        public static bool RemovePort(int mPortNumber, bool isTCP) {
            bool mOK = false;
            INetFwOpenPorts ports = null;
            INetFwProfile fwProfile = null;

            try {
                if (isPortFound(mPortNumber) == true) {
                    fwProfile = SetProfile();
                    ports = fwProfile.GloballyOpenPorts;
                    if (isTCP) {
                        ports.Remove(mPortNumber, NET_FW_IP_PROTOCOL_.NET_FW_IP_PROTOCOL_TCP);
                    } else {
                        ports.Remove(mPortNumber, NET_FW_IP_PROTOCOL_.NET_FW_IP_PROTOCOL_UDP);
                    }
                    mOK = true;
                }
            } catch (Exception) {
            } finally {
                if (ports != null)
                    ports = null;
                if (fwProfile != null)
                    fwProfile = null;
            }

            return mOK;
        }

        public static bool UpdatePort(int mOldPortNumber, int mNewPortNumber, string mPortName, bool isTCP) {
            bool mOK = false;
            if (isPortFound(mOldPortNumber)) {
                mOK = RemovePort(mOldPortNumber, isTCP);
            }
            if (mOK) {
                mOK = AddPort(mPortName, mNewPortNumber, isTCP);
            }
            return mOK;
        }

        protected static internal void CloseFirewall(string mAppName, string mAppPath, int mRADIUSPort, int mWebAPIPort) {
            RemoveApplication(mAppName, mAppPath);
            RemovePort(mRADIUSPort, false);
            RemovePort(mWebAPIPort, true);
        }

        public static bool isFirewallEnabled() {
            bool boolResult = false;
            Type progID = null;
            INetFwMgr firewall = null;
            INetFwAuthorizedApplications apps = null;
            INetFwAuthorizedApplication app = null;
            try {
                progID = Type.GetTypeFromProgID("HNetCfg.FwMgr");
                firewall = Activator.CreateInstance(progID) as INetFwMgr;
                if (firewall.LocalPolicy.CurrentProfile.FirewallEnabled) {
                    boolResult = true;
                }
            } catch (Exception) {
            } finally {
                if (progID != null)
                    progID = null;
                if (firewall != null)
                    firewall = null;
                if (apps != null)
                    apps = null;
                if (app != null)
                    app = null;
            }
            return boolResult;
        }

        public static bool isAppFound(string appName) {
            bool boolResult = false;
            Type progID = null;
            INetFwMgr firewall = null;
            INetFwAuthorizedApplications apps = null;
            INetFwAuthorizedApplication app = null;
            try {
                progID = Type.GetTypeFromProgID("HNetCfg.FwMgr");
                firewall = Activator.CreateInstance(progID) as INetFwMgr;
                if (firewall.LocalPolicy.CurrentProfile.FirewallEnabled) {
                    apps = firewall.LocalPolicy.CurrentProfile.AuthorizedApplications;
                    IEnumerator appEnumerate = apps.GetEnumerator();
                    while ((appEnumerate.MoveNext())) {
                        app = appEnumerate.Current as INetFwAuthorizedApplication;
                        if (app.Name == appName) {
                            boolResult = true;
                            break;
                        }
                    }
                }
            } catch (Exception) {
            } finally {
                if (progID != null)
                    progID = null;
                if (firewall != null)
                    firewall = null;
                if (apps != null)
                    apps = null;
                if (app != null)
                    app = null;
            }
            return boolResult;
        }

        public static bool isPortFound(int portNumber) {
            bool boolResult = false;
            INetFwOpenPorts ports = null;
            Type progID = null;
            INetFwMgr firewall = null;
            INetFwOpenPort currentPort = null;
            try {
                progID = Type.GetTypeFromProgID("HNetCfg.FwMgr");
                firewall = Activator.CreateInstance(progID) as INetFwMgr;
                ports = firewall.LocalPolicy.CurrentProfile.GloballyOpenPorts;
                IEnumerator portEnumerate = ports.GetEnumerator();
                while ((portEnumerate.MoveNext())) {
                    currentPort = portEnumerate.Current as INetFwOpenPort;
                    if (currentPort.Port == portNumber) {
                        boolResult = true;
                        break;
                    }
                }
            } catch (Exception) {
            } finally {
                if (ports != null)
                    ports = null;
                if (progID != null)
                    progID = null;
                if (firewall != null)
                    firewall = null;
                if (currentPort != null)
                    currentPort = null;
            }
            return boolResult;
        }

        protected static internal INetFwProfile SetProfile() {
            INetFwMgr fwMgr = null;
            INetFwPolicy fwPolicy = null;
            INetFwProfile fwProfile;
            try {
                fwMgr = GetInstance("INetFwMgr") as INetFwMgr;
                fwPolicy = fwMgr.LocalPolicy;
                fwProfile = fwPolicy.CurrentProfile;
                return fwProfile;
            } catch (Exception) {
            } finally {
                if (fwMgr != null)
                    fwMgr = null;
                if (fwPolicy != null)
                    fwPolicy = null;
            }
            return null;
        }

        protected static internal object GetInstance(string typeName) {
            Type tpResult = null;
            switch (typeName) {
                case "INetFwMgr":
                    tpResult = Type.GetTypeFromCLSID(new Guid("{304CE942-6E39-40D8-943A-B913C40C9CD4}"));
                    return Activator.CreateInstance(tpResult);
                case "INetAuthApp":
                    tpResult = Type.GetTypeFromCLSID(new Guid("{EC9846B3-2762-4A6B-A214-6ACB603462D2}"));
                    return Activator.CreateInstance(tpResult);
                case "INetOpenPort":
                    tpResult = Type.GetTypeFromCLSID(new Guid("{0CA545C6-37AD-4A6C-BF92-9F7610067EF5}"));
                    return Activator.CreateInstance(tpResult);
                default:
                    return null;
            }
        }

    }
}
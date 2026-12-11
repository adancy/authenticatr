using System;
using System.Data.SqlClient;
using System.Net;

using Authenticatr.Core.Radius;

using Authenticatr.Core.Settings;
using Authenticatr.Core.User;
using Authenticatr.Core.Util;
using Authenticatr.Core;

namespace Authenticatr.Service.Radius {
    public class RadiusServer : RadiusProxy {
        public override string GetSharedSecret(IPEndPoint client) {
            return Settings.Instance().RadiusSharedKey;
        }

        public override RadiusPacket AccessRequestReceived(AccessRequest accessRequest, IPEndPoint client) {
            try {
                string ip = GetIP(accessRequest);
                RadiusPacket answer;

                // Get the username and password from the request packet
                string mUsername = accessRequest.UserName;
                string mPassword = accessRequest.Password;

                string mCodeToCheck = "";

                // Default reject
                answer = new RadiusPacket(RadiusPacket.AccessReject, accessRequest.Identifier);

                // Find the user
                AuthenticatedUser mUser = AuthenticatedUser.GetUser(mUsername);
                if (mUser != null) {
                    bool mContinue = true;
                    // Is the user suspended?
                    if (mUser.Status == -1) {
                        answer = new RadiusPacket(RadiusPacket.AccessReject, accessRequest.Identifier);
                        mContinue = false;
                        if (Settings.Instance().LogFailure) {
                            LogHelper.WriteLogEntry("Access request rejected for user " + mUsername + " - user status is suspended", System.Diagnostics.EventLogEntryType.FailureAudit);
                        }
                    } else {
                        // Does the user have a PIN?
                        if (mUser.Pin > 0) {
                            // Does the Radius password contain the PIN? If so, get the remaining portion of the password as this will be the OATH code
                            if (mPassword.IndexOf(mUser.Pin.ToString()) > -1) {
                                mCodeToCheck = mPassword.Substring(mPassword.IndexOf(mUser.Pin.ToString()) + mUser.Pin.ToString().Length);
                            } else {
                                // Failed - no PIN or PIN doesn't match
                                mContinue = false;
                                mUser.FailUser();
                                answer = new RadiusPacket(RadiusPacket.AccessReject, accessRequest.Identifier);
                                if (Settings.Instance().LogFailure) {
                                    LogHelper.WriteLogEntry("Access request failed for user " + mUsername + " - invalid PIN", System.Diagnostics.EventLogEntryType.FailureAudit);
                                }
                            }
                        } else {
                            mCodeToCheck = mPassword;
                        }

                        if (mContinue) {
                            bool mOK = OATHHelper.CheckToken(mCodeToCheck, mUser.SecretKey);
                            if (mOK) {
                                // Token is OK, but have we seen it before (possible replay attack)?
                                if (mCodeToCheck == mUser.LastToken) {
                                    // POTENTIAL REPLAY ATTACK - deny
                                    mContinue = false;
                                    mUser.FailUser();
                                    answer = new RadiusPacket(RadiusPacket.AccessReject, accessRequest.Identifier);
                                    if (Settings.Instance().LogFailure) {
                                        LogHelper.WriteLogEntry("Access request rejected for user " + mUsername + " - TOTP token seen before (possible replay attack)", System.Diagnostics.EventLogEntryType.FailureAudit);
                                    }
                                } else {
                                    answer = new RadiusPacket(RadiusPacket.AccessAccept, accessRequest.Identifier);
                                    if (Settings.Instance().LogSuccess) {
                                        LogHelper.WriteLogEntry("Access request succeeded for user " + mUsername, System.Diagnostics.EventLogEntryType.SuccessAudit);
                                    }
                                    // Update user object
                                    mUser.LoginUser(mCodeToCheck, DateTime.Now);
                                }
                            } else {
                                mContinue = false;
                                mUser.FailUser();
                                answer = new RadiusPacket(RadiusPacket.AccessReject, accessRequest.Identifier);
                                if (Settings.Instance().LogFailure) {
                                    LogHelper.WriteLogEntry("Access request rejected for user " + mUsername + " - invalid TOTP token", System.Diagnostics.EventLogEntryType.FailureAudit);
                                }
                            }
                        }
                    }

                }

                answer.CopyProxyState(accessRequest);
                return answer;
            } catch (Exception ex) {
                if (Settings.Instance().LogFailure)
                {
                    LogHelper.WriteLogEntry("Access request failed due to error - " + ex.Message, System.Diagnostics.EventLogEntryType.FailureAudit);
                }
                return new RadiusPacket(RadiusPacket.AccessReject, accessRequest.Identifier);
            }
        }

        public override string GetUserPassword(string userName) {
            throw new NotImplementedException();
        }

        public override RadiusEndpoint GetProxyServer( RadiusPacket packet, RadiusEndpoint client ) {
		    // always proxy if enabled in settings
            if (Settings.Instance().ProxyUnmatchedRADIUSRequests) {
                // Check packet is an access request
                if (typeof(AccessRequest).IsInstanceOfType(packet)) {
                // Find user
                    string mUsername = ((AccessRequest)packet).UserName;
                    AuthenticatedUser mUser = AuthenticatedUser.GetUser(mUsername);
                    if (mUser != null) {
                        // Found user, return null to skip proxying
                        return null;
                    }
                }

                IPAddress mProxyIP = IPAddress.Any;
                string mProxyAddress = Settings.Instance().ProxyRADIUSServer;
                IPAddress.TryParse(mProxyAddress, out mProxyIP);
                int mProxyPort = Settings.Instance().ProxyRADIUSPort;
                string mProxySecret = Settings.Instance().ProxyRADIUSSharedKey;
                return new RadiusEndpoint(new IPEndPoint(mProxyIP, mProxyPort), mProxySecret);
            }
            return null;
        }

        protected string GetIP(AccessRequest accessRequest) {
            foreach (RadiusAttribute attr in accessRequest.Attributes) {
                if (attr.Type == RadiusAttributeType.CallingStationId) {
                    return attr.Value;
                }
            }
            return null;
        }
    }
}
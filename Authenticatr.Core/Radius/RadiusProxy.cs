using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

using Authenticatr.Core.Settings;
using Authenticatr.Core.Util;

namespace Authenticatr.Core.Radius {
    /// <summary>
    /// Minimal RADIUS server/proxy implementation (RFC 2865 Access-Request handling, plus
    /// forwarding of unmatched requests to an upstream RADIUS server), replacing the previously
    /// used TinyRadius.Net.Proxy.RadiusProxy base class (TinyRadius.Net is no longer available
    /// as a supported NuGet package).
    /// </summary>
    public abstract class RadiusProxy {
        public int AuthPort { get; set; }
        public int AcctPort { get; set; }
        public int ProxyPort { get; set; } = 1814;
        public IPAddress ListenAuthIp { get; set; }
        public IPAddress ListenAccountIp { get; set; }
        public IPAddress ListenProxyIp { get; set; }

        private UdpClient mAuthClient;
        private UdpClient mAcctClient;
        private UdpClient mProxyClient;
        private Thread mAuthThread;
        private Thread mAcctThread;
        private Thread mProxyThread;
        private volatile bool mRunning;

        // Maps a Proxy-State token to the pending proxied connection, so the answer coming back
        // on the proxy socket can be matched up and forwarded back to the original client.
        private readonly Dictionary<string, ProxyConnection> mProxyConnections = new Dictionary<string, ProxyConnection>();
        private int mProxyIndex;
        private readonly object mProxyLock = new object();

        /// <summary>
        /// Returns the shared secret to use when validating/signing packets from the given client.
        /// </summary>
        public abstract string GetSharedSecret(IPEndPoint client);

        /// <summary>
        /// Handles an incoming Access-Request packet and returns the response packet
        /// (Access-Accept or Access-Reject).
        /// </summary>
        public abstract RadiusPacket AccessRequestReceived(AccessRequest accessRequest, IPEndPoint client);

        /// <summary>
        /// Returns the plaintext password for a user, used for some authentication schemes. Not
        /// required for PAP based Access-Requests handled by this application.
        /// </summary>
        public abstract string GetUserPassword(string userName);

        /// <summary>
        /// Returns the endpoint to proxy an unmatched request to, or null to not proxy it.
        /// </summary>
        public abstract RadiusEndpoint GetProxyServer(RadiusPacket packet, RadiusEndpoint client);

        public void Start(bool listenAuth, bool listenAcct, bool listenProxy) {
            mRunning = true;

            if (listenAuth) {
                IPAddress mAuthIp = ListenAuthIp ?? IPAddress.Any;
                mAuthClient = new UdpClient(new IPEndPoint(mAuthIp, AuthPort));
                mAuthThread = new Thread(() => ListenLoop(mAuthClient, AuthPort));
                mAuthThread.IsBackground = true;
                mAuthThread.Start();
            }

            if (listenAcct) {
                IPAddress mAcctIp = ListenAccountIp ?? IPAddress.Any;
                mAcctClient = new UdpClient(new IPEndPoint(mAcctIp, AcctPort));
                mAcctThread = new Thread(() => ListenLoop(mAcctClient, AcctPort));
                mAcctThread.IsBackground = true;
                mAcctThread.Start();
            }

            if (listenProxy) {
                IPAddress mProxyIp = ListenProxyIp ?? IPAddress.Any;
                mProxyClient = new UdpClient(new IPEndPoint(mProxyIp, ProxyPort));
                mProxyThread = new Thread(() => ListenLoop(mProxyClient, ProxyPort));
                mProxyThread.IsBackground = true;
                mProxyThread.Start();
            }
        }

        public void Stop() {
            mRunning = false;

            try { mAuthClient?.Close(); } catch (Exception) { }
            try { mAcctClient?.Close(); } catch (Exception) { }
            try { mProxyClient?.Close(); } catch (Exception) { }

            mAuthClient = null;
            mAcctClient = null;
            mProxyClient = null;
        }

        private void ListenLoop(UdpClient client, int localPort) {
            while (mRunning) {
                IPEndPoint mRemote = new IPEndPoint(IPAddress.Any, 0);
                byte[] mData;
                try {
                    mData = client.Receive(ref mRemote);
                } catch (Exception) {
                    // Socket closed or otherwise failed - exit loop if we're shutting down
                    if (!mRunning) break;
                    continue;
                }

                try {
                    HandlePacket(mData, mRemote, client, localPort);
                } catch (Exception) {
                    // Ignore malformed packets / handler errors so the listener keeps running
                }
            }
        }

        private void HandlePacket(byte[] data, IPEndPoint remote, UdpClient client, int localPort) {
            // Packets arriving on the proxy port are answers from an upstream RADIUS server
            // to a request we previously forwarded - match them up and relay back to the
            // original client.
            if (localPort == ProxyPort) {
                ProxyAnswerReceived(data, remote);
                return;
            }

            string mSharedSecret = GetSharedSecret(remote);
            RadiusPacket mPacket = RadiusPacket.Parse(data, data.Length, mSharedSecret);

            AccessRequest mAccessRequest = mPacket as AccessRequest;
            if (mAccessRequest == null) {
                return;
            }

            // Reject Access-Requests that carry a Message-Authenticator attribute (RFC 2869
            // section 5.14) which fails to validate against the shared secret - this indicates
            // tampering, or a shared-secret mismatch, and is the key mitigation for Blast-RADIUS
            // (CVE-2024-3596). Requests that don't carry a Message-Authenticator at all are still
            // accepted (with a warning logged) for compatibility with legacy NAS/test clients that
            // predate RFC 2869 and never send one - such requests remain exactly as vulnerable to
            // Blast-RADIUS as they always were, since no cryptographic improvement is possible
            // without the attribute, but this matches behaviour prior to the mitigation being added.
            if (!mAccessRequest.HasValidMessageAuthenticator) {
                if (Settings.Settings.Instance().LogFailure) {
                    LogHelper.WriteLogEntry("Access request rejected from " + remote + " - invalid Message-Authenticator attribute (possible tampering or shared secret mismatch)", System.Diagnostics.EventLogEntryType.FailureAudit);
                }
                return;
            }

            if (!mAccessRequest.HasMessageAuthenticator && Settings.Settings.Instance().LogFailure) {
                LogHelper.WriteLogEntry("Access request from " + remote + " accepted without a Message-Authenticator attribute - this client is not protected against Blast-RADIUS (CVE-2024-3596). Consider upgrading the NAS/client to send one.", System.Diagnostics.EventLogEntryType.Warning);
            }

            RadiusEndpoint mClientEndpoint = new RadiusEndpoint(remote, mSharedSecret);
            RadiusEndpoint mServerEndpoint = GetProxyServer(mAccessRequest, mClientEndpoint);

            if (mServerEndpoint != null) {
                ProxyRequest(mAccessRequest, mClientEndpoint, mServerEndpoint, localPort);
                return;
            }

            RadiusPacket mResponse = AccessRequestReceived(mAccessRequest, remote);
            if (mResponse != null) {
                byte[] mResponseBytes = mResponse.ToBytes(mSharedSecret, mAccessRequest.Authenticator);
                client.Send(mResponseBytes, mResponseBytes.Length, remote);
            }
        }

        /// <summary>
        /// Forwards an unmatched request to the given upstream RADIUS server, tagging it with a
        /// Proxy-State attribute so the eventual answer can be routed back to the original client.
        /// </summary>
        private void ProxyRequest(AccessRequest request, RadiusEndpoint client, RadiusEndpoint server, int originalPort) {
            string mToken;
            lock (mProxyLock) {
                mProxyIndex++;
                mToken = mProxyIndex.ToString();
                mProxyConnections[mToken] = new ProxyConnection(server, client, request, originalPort);
            }

            RadiusPacket mForwarded = new RadiusPacket(request.Type, request.Identifier);
            mForwarded.Attributes.AddRange(request.Attributes);
            mForwarded.Attributes.Add(new RadiusAttribute(RadiusAttributeType.ProxyState, Encoding.UTF8.GetBytes(mToken)));
            mForwarded.Authenticator = request.Authenticator;

            byte[] mBytes = mForwarded.ToBytes(server.SharedSecret, request.Authenticator);
            mProxyClient.Send(mBytes, mBytes.Length, server.EndPoint);
        }

        /// <summary>
        /// Called when an answer to a previously proxied request arrives on the proxy port -
        /// relays the answer back to the original client on the port the original request
        /// arrived on (auth or acct).
        /// </summary>
        private void ProxyAnswerReceived(byte[] data, IPEndPoint remote) {
            // Parse without a known shared secret first, just to pull out attributes -
            // the Proxy-State attribute is plaintext and not part of the password encryption.
            RadiusPacket mAnswer;
            try {
                mAnswer = RadiusPacket.Parse(data, data.Length, string.Empty);
            } catch (Exception) {
                return;
            }

            RadiusAttribute mProxyStateAttr = mAnswer.GetAttribute(RadiusAttributeType.ProxyState);
            if (mProxyStateAttr == null) {
                return;
            }

            string mToken = Encoding.UTF8.GetString(mProxyStateAttr.RawValue);

            ProxyConnection mConnection;
            lock (mProxyLock) {
                if (!mProxyConnections.TryGetValue(mToken, out mConnection)) {
                    return;
                }
                mProxyConnections.Remove(mToken);
            }

            // Strip our own Proxy-State attribute before forwarding back to the client
            mAnswer.Attributes.RemoveAll(a => a.Type == RadiusAttributeType.ProxyState);

            byte[] mBytes = mAnswer.ToBytes(mConnection.Client.SharedSecret, mConnection.Request.Authenticator);

            UdpClient mSocket = mConnection.OriginalPort == AuthPort ? mAuthClient : mAcctClient;
            mSocket?.Send(mBytes, mBytes.Length, mConnection.Client.EndPoint);
        }

        private class ProxyConnection {
            public RadiusEndpoint Server { get; }
            public RadiusEndpoint Client { get; }
            public RadiusPacket Request { get; }
            public int OriginalPort { get; }

            public ProxyConnection(RadiusEndpoint server, RadiusEndpoint client, RadiusPacket request, int originalPort) {
                Server = server;
                Client = client;
                Request = request;
                OriginalPort = originalPort;
            }
        }
    }
}

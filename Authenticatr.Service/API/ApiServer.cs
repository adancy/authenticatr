using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

using Authenticatr.Core;
using Authenticatr.Core.User;
using Authenticatr.Core.Util;
using Authenticatr.Core.Settings;

namespace Authenticatr.Service {
    public class ApiServer {

        protected HttpListener mListener;
        public event delReceiveWebRequest ReceiveWebRequest;

        public ApiServer() {}

        public void Start() {
            if (this.mListener == null)
                this.mListener = new HttpListener();

            // Start HTTP listener
            this.mListener.Prefixes.Add("http://" + IP + ":" + Port.ToString() + "/");
            try {
                this.mListener.Start();
                IAsyncResult result = this.mListener.BeginGetContext(new AsyncCallback(WebRequestCallback), this.mListener);
            } catch (HttpListenerException he) {
                LogHelper.WriteLogEntry("Unable to start API web service: " + he.ToString(), System.Diagnostics.EventLogEntryType.Error);
            }

        }

        protected string mIP = "*";
        public string IP {
            get { return mIP; }
            set { mIP = value; }
        }

        protected int mPort = 1888;
        public int Port {
            get { return mPort; }
            set { mPort = value; }
        }

        public void Stop() {
            if (this.mListener != null) {
                this.mListener.Close();
                this.mListener = null;
            }
        }

        /// <summary>
        /// Handle the actual web request
        /// </summary>
        /// <param name="Context"></param>
        protected virtual void ProcessRequest(HttpListenerContext Context) {
            HttpListenerRequest request = Context.Request;

            bool mOK = false;
            string mData = ParseRequest(request);
            if (mData != null) {
                string[] mVariables = mData.Split('&');
                Dictionary<string, string> mFormData = new Dictionary<string, string>();
                foreach (string mVariable in mVariables) {
                    if (mVariable != null) {
                        string[] mItemData = mVariable.Split('=');
                        if (mItemData.Length == 2) {
                            mFormData.Add(mItemData[0], mItemData[1]);
                        }
                    }
                }

                string mUsername = "";
                string mSaltedValue = "";

                if (mFormData.ContainsKey("user"))
                    mUsername = mFormData["user"];
                if (mFormData.ContainsKey("pass"))
                    mSaltedValue = mFormData["pass"].ToUpper();

                AuthenticatedUser mUser = AuthenticatedUser.GetUser(mUsername);
                if (mUser != null) {
                    byte[] mSeed = mUser.SecretKey;
                    string mPin = mUser.Pin.ToString();
                    string mToken = "";
                    mOK = OATHHelper.CheckSaltedToken(mUser.Username + mPin, mSaltedValue, mSeed, out mToken);
                    if (mOK) {
                        if (Settings.Instance().LogSuccess) {
                            LogHelper.WriteLogEntry("Access request via API succeeded for user " + mUser.Username, System.Diagnostics.EventLogEntryType.SuccessAudit);
                        }
                        // Update user entry
                        mUser.LoginUser(mToken, DateTime.Now);
                    } else {
                        mUser.FailUser();
                        if (Settings.Instance().LogFailure) {
                            LogHelper.WriteLogEntry("Access request via API failed for user " + mUser.Username, System.Diagnostics.EventLogEntryType.FailureAudit);
                        }
                    }
                }
            }


            string mResponseString = "";
            if (mOK) {
                mResponseString = "OK";
            } else {
                mResponseString = "FAIL";
            }

            HttpListenerResponse response = Context.Response;
            // Construct a response. 
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(mResponseString);
            // Get a response stream and write the response to it.
            response.ContentLength64 = buffer.Length;
            System.IO.Stream output = response.OutputStream;
            output.Write(buffer, 0, buffer.Length);
            // You must close the output stream.
            output.Close();
        }

        protected void WebRequestCallback(IAsyncResult result) {

            if (this.mListener == null)
                return;

            // Get out the context object
            HttpListenerContext context = this.mListener.EndGetContext(result);

            // *** Immediately set up the next context
            this.mListener.BeginGetContext(new AsyncCallback(WebRequestCallback), this.mListener);

            if (this.ReceiveWebRequest != null)
                this.ReceiveWebRequest(context);

            this.ProcessRequest(context);
        }

        public static string ParseRequest(HttpListenerRequest request) {
            if (!request.HasEntityBody) {
                return null;
            }
            using (System.IO.Stream body = request.InputStream) // here we have data
  {
                using (System.IO.StreamReader reader = new System.IO.StreamReader(body, request.ContentEncoding)) {
                    return reader.ReadToEnd();
                }
            }
        }

    }

    public delegate void delReceiveWebRequest(HttpListenerContext Context);
}

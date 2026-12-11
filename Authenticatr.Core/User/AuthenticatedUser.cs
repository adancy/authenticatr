using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

using Authenticatr.Core.Util;

namespace Authenticatr.Core.User {
    public class AuthenticatedUser {
        public static string QUERY_GETUSER = "select user, seed, userstatus, pin, datecreated, datelastloggedin, lasttoken, emailaddress, numfailures, flags, datelocked, drift from users where user = @user";
        public static string QUERY_INSERTUSER = "insert into users (user,seed,userstatus,pin,datecreated,datelastloggedin,lasttoken,emailaddress,numfailures,flags,datelocked,drift) values (@user,@seed,@userstatus,@pin,@datecreated,@datelastloggedin,@lasttoken,@emailaddress,@numfailures,@flags,@datelocked,@drift)";
        public static string QUERY_GETALLUSERS = "select user, seed, userstatus, pin, datecreated, datelastloggedin, lasttoken, emailaddress, numfailures, flags, datelocked, drift from users";
        public static string QUERY_DELETEUSER = "delete from users where user = @user";
        public static string QUERY_UPDATEUSER = "update users set user = @user, seed = @seed, userstatus = @userstatus, pin = @pin, datelastloggedin = @datelastloggedin, lasttoken = @lasttoken, emailaddress = @emailaddress, numfailures = @numfailures, flags = @flags, datelocked = @datelocked, drift = @drift where user = @user";


        public AuthenticatedUser() { }
        public AuthenticatedUser( string _username, int _pin, byte[] _seed, int _userstatus, string _lastToken, DateTime _dateCreated, DateTime _dateLastLoggedIn, string _email, int _numFailures, int _flags, DateTime _dateLocked, int _drift ) { 
            mUsername = _username;
            mPin = _pin;
            mSecretKey = _seed;
            mStatus = _userstatus;
            mLastToken = _lastToken;
            mDateCreated = _dateCreated;
            mDateLastLoggedIn = _dateLastLoggedIn;
            mEmail = _email;
            mNumFailures = _numFailures;
            mFlags = _flags;
            mDateLocked = _dateLocked;
            mDrift = _drift;
        }

        public static int STATUS_OK = 0;
        public static int STATUS_AUTOLOCKED = -1;
        public static int STATUS_MANUALLYLOCKED = -2;

        public string mUsername;
        public string Username {
            get { return mUsername; }
            set { mUsername = value; }
        }

        public int mStatus;
        public int Status {
            get { return mStatus; }
            set { mStatus = value; }
        }

        public DateTime mDateCreated;
        public DateTime DateCreated {
            get { return mDateCreated; }
            set { mDateCreated = value; }
        }

        public DateTime mDateLastLoggedIn;
        public DateTime DateLastLoggedIn {
            get { return mDateLastLoggedIn; }
            set { mDateLastLoggedIn = value; }
        }

        public string mEmail;
        public string EmailAddress {
            get { return mEmail; }
            set { mEmail = value; }
        }

        public byte[] mSecretKey;
        public byte[] SecretKey {
            get { return mSecretKey; }
            set { mSecretKey = value; }
        }

        public int mNumFailures;
        public int NumFailures {
            get { return mNumFailures; }
            set { mNumFailures = value; }
        }

        public int mFlags;
        public int Flags {
            get { return mFlags; }
            set { mFlags = value; }
        }

        public string SecretKeyString {
            get {
                try{
                    return Convert.ToBase64String(mSecretKey);
                } catch ( Exception ) {
                    return "";
                }
            }
        }

        public int mPin;
        public int Pin {
            get { return mPin; }
            set { mPin = value; }
        }

        public string mLastToken;
        public string LastToken {
            get { return mLastToken; }
            set { mLastToken = value; }
        }

        public DateTime mDateLocked;
        public DateTime DateLocked {
            get { return mDateLocked; }
            set { mDateLocked = value; }
        }

        public int mDrift;
        public int Drift {
            get { return mDrift; }
            set { mDrift = value; }
        }

        public void LoginUser(string mLastTokenPassed, DateTime mLoginDate) {
            LastToken = mLastTokenPassed;
            DateLastLoggedIn = mLoginDate;
            NumFailures = 0;
            UpdateUser(this);
        }

        public void FailUser() {
            NumFailures++;
            if (NumFailures >= Settings.Settings.Instance().LockAfterFailuresNum) {
                Status = STATUS_AUTOLOCKED;
                DateLocked = DateTime.Now;
                LogHelper.WriteLogEntry("User locked due to too many failed login attempts: " + mUsername, System.Diagnostics.EventLogEntryType.FailureAudit);
                //NumFailures = 0;
            }
            UpdateUser(this);
        }

        public void UnlockUser() {
            Status = AuthenticatedUser.STATUS_OK;
            DateLocked = DateHelper.MinValue;
            UpdateUser(this);
        }


        public static AuthenticatedUser GetUser(string mUsername) {
            SqliteParameter[] mParams = new SqliteParameter[] {
                new SqliteParameter("@user", mUsername)
            };
            Dictionary<int,string[]> mResults = Util.SqliteHelper.QuickQuery(Settings.Settings.Instance().DatabasePath, QUERY_GETUSER, true, mParams);
            if (mResults.Count == 1) {
                string[] mFields = (string[])mResults[0];
                AuthenticatedUser mUser = new AuthenticatedUser();
                mUser.Username = mFields[0];
                mUser.SecretKey = Convert.FromBase64String(mFields[1]);
                mUser.Status = int.Parse(mFields[2]);
                int mPin = 0;
                int.TryParse(mFields[3], out mPin);
                mUser.Pin = mPin;
                DateTime mDateCreated = DateHelper.MinValue;
                DateTime.TryParse(mFields[4], out mDateCreated);
                mUser.DateCreated = mDateCreated;
                DateTime mDateLastLoggedIn = DateHelper.MinValue;
                DateTime.TryParse(mFields[5], out mDateLastLoggedIn);
                mUser.DateLastLoggedIn = mDateLastLoggedIn;
                mUser.LastToken = mFields[6].ToString();
                mUser.EmailAddress = mFields[7].ToString();
                int mNumFailures = 3;
                int.TryParse(mFields[8], out mNumFailures);
                mUser.NumFailures = mNumFailures;
                int mFlags = 3;
                int.TryParse(mFields[9], out mFlags);
                mUser.Flags = mFlags;
                DateTime mDateLocked = DateHelper.MinValue;
                DateTime.TryParse(mFields[10], out mDateLocked);
                mUser.DateLocked = mDateLocked;
                int mDrift = 0;
                int.TryParse(mFields[11], out mDrift);
                mUser.Drift = mDrift;
                return mUser;
            }
            return null;
        }

        public static AuthenticatedUser[] GetAllUsers() {
            ArrayList users = new ArrayList();
            Dictionary<int, string[]> mResults = Util.SqliteHelper.QuickQuery(Settings.Settings.Instance().DatabasePath, QUERY_GETALLUSERS);
            foreach( string[] mResult in mResults.Values ) {
                AuthenticatedUser mUser = new AuthenticatedUser();
                mUser.Username = mResult[0];
                mUser.SecretKey = Convert.FromBase64String(mResult[1]);
                mUser.Status = int.Parse(mResult[2]);
                int mPin = 0;
                int.TryParse(mResult[3], out mPin);
                mUser.Pin = mPin;
                DateTime mDateCreated = DateHelper.MinValue;
                DateTime.TryParse(mResult[4], out mDateCreated);
                mUser.DateCreated = mDateCreated;
                DateTime mDateLastLoggedIn = DateHelper.MinValue;
                DateTime.TryParse(mResult[5], out mDateLastLoggedIn);
                mUser.DateLastLoggedIn = mDateLastLoggedIn;
                mUser.LastToken = mResult[6].ToString();
                mUser.EmailAddress = mResult[7].ToString();
                int mNumFailures = 3;
                int.TryParse(mResult[8], out mNumFailures);
                mUser.NumFailures = mNumFailures;
                int mFlags = 3;
                int.TryParse(mResult[9], out mFlags);
                mUser.Flags = mFlags;
                DateTime mDateLocked = DateHelper.MinValue;
                DateTime.TryParse(mResult[10], out mDateLocked);
                mUser.DateLocked = mDateLocked;
                int mDrift = 0;
                int.TryParse(mResult[11], out mDrift);
                mUser.Drift = mDrift;
                users.Add(mUser);
            }
            AuthenticatedUser[] mUsers = new AuthenticatedUser[users.Count];
            users.CopyTo( mUsers, 0 );
            return mUsers;
        }

        public static AuthenticatedUser UpdateUser(AuthenticatedUser mUser ) {
            string mQuery = QUERY_UPDATEUSER;

            SqliteParameter[] mParams = new SqliteParameter[] {
                new SqliteParameter("@user", mUser.Username),
                new SqliteParameter("@seed", mUser.SecretKeyString),
                new SqliteParameter("@userstatus", mUser.Status),
                new SqliteParameter("@pin", mUser.Pin),
                new SqliteParameter("@datelastloggedin", mUser.DateLastLoggedIn),
                new SqliteParameter("@lasttoken", mUser.LastToken),
                new SqliteParameter("@emailaddress", mUser.EmailAddress),
                new SqliteParameter("@numfailures", mUser.NumFailures),
                new SqliteParameter("@flags", mUser.Flags),
                new SqliteParameter("@datelocked", mUser.DateLocked),
                new SqliteParameter("@drift", mUser.Drift)
            };

            SqliteHelper.QuickSql(Settings.Settings.Instance().DatabasePath, mQuery, mParams);
            return mUser;
        }

        public static AuthenticatedUser AddNewUser( AuthenticatedUser mUser ) {
            string mQuery = AuthenticatedUser.QUERY_INSERTUSER;

            SqliteParameter[] mParams = new SqliteParameter[] {
                new SqliteParameter("@user", mUser.Username),
                new SqliteParameter("@seed", mUser.SecretKeyString),
                new SqliteParameter("@userstatus", mUser.Status),
                new SqliteParameter("@pin", mUser.Pin),
                new SqliteParameter("@datecreated", DateTime.Now),
                new SqliteParameter("@datelastloggedin", mUser.DateLastLoggedIn),
                new SqliteParameter("@lasttoken", mUser.LastToken),
                new SqliteParameter("@emailaddress", mUser.EmailAddress),
                new SqliteParameter("@numfailures", mUser.NumFailures),
                new SqliteParameter("@flags", mUser.Flags),
                new SqliteParameter("@datelocked", mUser.DateLocked),
                new SqliteParameter("@drift", mUser.Drift)
            };

            SqliteHelper.QuickSql(Settings.Settings.Instance().DatabasePath, mQuery, mParams);
            return mUser;
        }

        public static void RemoveUser(AuthenticatedUser mUser) {
            string mQuery = AuthenticatedUser.QUERY_DELETEUSER;
            SqliteParameter[] mParams = new SqliteParameter[] {
                new SqliteParameter("@user", mUser.Username)
            };
            SqliteHelper.QuickSql(Settings.Settings.Instance().DatabasePath, mQuery, mParams);
        }


    }
}

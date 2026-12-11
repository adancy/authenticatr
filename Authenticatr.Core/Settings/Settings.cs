using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Microsoft.Win32;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Threading;

using Authenticatr.Core.Util;

namespace Authenticatr.Core.Settings {
    public class Settings {

        protected static Settings mInstance;
        public Settings() { }

        protected const string CURRENT_SETTINGS_VERSION = "3.0";

        public static Settings Instance() {
            if (mInstance == null) {
                mInstance = new Settings();
                mInstance.EnsureDatabase();
                mInstance.LoadSettings();
            }
            return mInstance;
        }

        protected static string SETTINGS_SELECTALL_QUERY = "SELECT settings_key, settings_value from settings";
        protected static string SETTINGS_SELECT_QUERY = "SELECT settings_key, settings_value from settings where settings_key = '[key]'";
        protected static string SETTINGS_INSERT_QUERY = "INSERT INTO settings (settings_key, settings_value) VALUES ('[key]', '[value]')";
        protected static string SETTINGS_UPDATE_QUERY = "UPDATE settings SET settings_value = '[value]' where settings_key = '[key]'";
        protected static string VERSION_SELECT_QUERY = "SELECT version from conf";

        protected Dictionary<string, object> mSettingsData;
        public Dictionary<string, object> SettingsData {
            get { return mSettingsData; }
            set { mSettingsData = value; }
        }

        /// <summary>
        /// The database lives in %ProgramData%\Lothian Productions\Authenticatr, next to its key.
        /// </summary>
        public string DatabasePath {
            get { return Path.Combine(DbKeyStore.DataDirectory, "authenticatr.db"); }
        }

        /// <summary>
        /// Where earlier versions kept the database: next to the service executable (found
        /// through the service's registry entry), or next to this assembly. Only used to find
        /// a database to migrate.
        /// </summary>
        protected string mDatabasePath = null;
        public string LegacyDatabasePath {
            get {
                if (mDatabasePath != null) {
                    return mDatabasePath;
                } else {
                    mDatabasePath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + Path.DirectorySeparatorChar + "authenticatr.db";
                    try {
                        RegistryKey services = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services");
                        if (services != null) {
                            string pathtoexecutable = services.OpenSubKey("Authenticatr.Service").GetValue("ImagePath").ToString();
                            if (pathtoexecutable.StartsWith("\"")) {
                                pathtoexecutable = pathtoexecutable.Substring(1, pathtoexecutable.Length - 2);
                            }
                            mDatabasePath = Path.Combine(Path.GetDirectoryName(pathtoexecutable), "authenticatr.db");
                        }
                    } catch (Exception) {
                        mDatabasePath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + Path.DirectorySeparatorChar + "authenticatr.db";
                    }
                }
                return mDatabasePath;
            }
        }

        protected byte[] Derive(string mInput, int mInput2, string mInput3) {
            byte[] mInput4 = Encoding.ASCII.GetBytes(mInput3);
            Rfc2898DeriveBytes derive = new Rfc2898DeriveBytes(mInput, mInput4, mInput2);
            return derive.GetBytes(20);
        }

        /// <summary>
        /// The database key, unique to this machine. Created on first run (see DbKeyStore).
        /// </summary>
        protected string mDBPassword = null;
        public string DBPassword {
            get {
                if (mDBPassword == null)
                    EnsureDatabase();
                return mDBPassword;
            }
        }

        /// <summary>
        /// Creates the database and key on first run, or migrates a database from an
        /// earlier version, then loads the key.
        /// </summary>
        public void EnsureDatabase() {
            if (mDBPassword == null)
                mDBPassword = DatabaseInitializer.EnsureDatabase(DatabasePath, LegacyDatabasePath);
        }

        #region DB Settings Properties

        protected int Default_VerificationPrevious = 1;
        public int VerificationPrevious {
            get { return GetSettingInt("VerificationPrevious", Default_VerificationPrevious); }
            set { SetSetting("VerificationPrevious",value); }
        }

        protected int Default_VerificationNext = 1;
        public int VerificationNext {
            get { return GetSettingInt("VerificationNext", Default_VerificationNext); }
            set { SetSetting("VerificationNext",value); }
        }

        protected bool Default_UseRadius = true;
        public bool UseRadius {
            get { return GetSettingBool("UseRadius", Default_UseRadius); }
            set { SetSetting("UseRadius",value); }
        }

        protected bool Default_UseAPIServer = false;
        public bool UseAPIServer {
            get { return GetSettingBool("UseAPIServer", Default_UseAPIServer); }
            set { SetSetting("UseAPIServer", value); }
        }

        protected int Default_RadiusPort = 1645;
        public int RadiusPort {
            get { return GetSettingInt("RadiusPort", Default_RadiusPort); }
            set { SetSetting("RadiusPort",value); }
        }

        protected int Default_RadiusAccountingPort = 1646;
        public int RadiusAccountingPort {
            get { return GetSettingInt("RadiusAccountingPort", Default_RadiusAccountingPort); }
            set { SetSetting("RadiusAccountingPort", value); }
        }

        protected string Default_RadiusIP = "*";
        public string RadiusIP {
            get { return GetSetting("RadiusIP", Default_RadiusIP); }
            set { SetSetting("RadiusIP", value); }
        }

        protected int Default_WebAPIPort = 1888;
        public int WebAPIPort {
            get { return GetSettingInt("WebAPIPort", Default_WebAPIPort); }
            set { SetSetting("WebAPIPort", value); }
        }

        protected string Default_WebAPIIP = "*";
        public string WebAPIIP {
            get { return GetSetting("WebAPIIP", Default_WebAPIIP); }
            set { SetSetting("WebAPIIP", value); }
        }

        protected bool Default_LogFailure = true;
        public bool LogFailure {
            get { return GetSettingBool("LogFailure", Default_LogFailure); }
            set { SetSetting("LogFailure",value); }
        }

        protected bool Default_LogSuccess = false;
        public bool LogSuccess {
            get { return GetSettingBool("LogSuccess", Default_LogSuccess); }
            set { SetSetting("LogSuccess",value); }
        }

        /// <summary>
        /// The RADIUS shared secret every earlier version used by default. It is public, so any
        /// installation still using it is given a new random secret (see EnsureRadiusSharedKey).
        /// </summary>
        public const string LegacyDefaultRadiusSharedKey = "Authent!catr0TP";

        // Only returned before EnsureRadiusSharedKey has run; after that a real secret is always stored.
        protected string Default_RadiusSharedKey = "";
        public string RadiusSharedKey {
            get { return GetSetting("RadiusSharedKey", Default_RadiusSharedKey); }
            set { SetSetting("RadiusSharedKey",value); }
        }

        protected bool Default_LockAfterFailures = true;
        public bool LockAfterFailures {
            get { return GetSettingBool("LockAfterFailures", Default_LockAfterFailures); }
            set { SetSetting("LockAfterFailures",value); }
        }

        protected int Default_LockAfterFailuresNum = 5;
        public int LockAfterFailuresNum {
            get { return GetSettingInt("LockAfterFailuresNum", Default_LockAfterFailuresNum); }
            set { SetSetting("LockAfterFailuresNum",value); }
        }

        protected int Default_LockResetMinutes = 60;
        public int LockResetMinutes {
            get { return GetSettingInt("LockResetMinutes", Default_LockResetMinutes); }
            set { SetSetting("LockResetMinutes", value); }
        }

        protected bool Default_ProxyUnmatchedRADIUSRequests = false;
        public bool ProxyUnmatchedRADIUSRequests {
            get { return GetSettingBool("ProxyUnmatchedRADIUSRequests", Default_ProxyUnmatchedRADIUSRequests); }
            set { SetSetting("ProxyUnmatchedRADIUSRequests", value); }
        }

        protected string Default_ProxyRADIUSServer = "";
        public string ProxyRADIUSServer {
            get {
                return GetSetting("ProxyRADIUSServer", Default_ProxyRADIUSServer);
            }
            set {
                SetSetting("ProxyRADIUSServer", value);
            }
        }

        protected int Default_ProxyRADIUSPort = 1645;
        public int ProxyRADIUSPort {
            get {
                return GetSettingInt("ProxyRADIUSPort", Default_ProxyRADIUSPort);
            }
            set {
                SetSetting("ProxyRADIUSPort", value);
            }
        }

        protected string Default_ProxyRADIUSSharedKey = "";
        public string ProxyRADIUSSharedKey {
            get {
                return GetSetting("ProxyRADIUSSharedKey", Default_ProxyRADIUSSharedKey);
            }
            set {
                SetSetting("ProxyRADIUSSharedKey", value);
            }
        }

        protected int Default_DatabaseVersion = 0;
        public int DatabaseVersion {
            get { return GetSettingInt("Version", Default_DatabaseVersion); }
            set { SetSetting("Version", value); }
        }
        #endregion

        #region License
        protected License _license;
        public License AuthenticatrLicense {
            get { return _license; }
            set { _license = value; }
        }
        #endregion

        protected string GetSetting(string mKey, string mDefaultValue) {
            if (SettingsData.ContainsKey(mKey))
                return SettingsData[mKey].ToString();
            else
                return mDefaultValue;
        }

        protected int GetSettingInt(string mKey, int mDefaultValue) {
            if (SettingsData.ContainsKey(mKey)) {
                int mValue = 0;
                int.TryParse(SettingsData[mKey].ToString(), out mValue);
                return mValue;
            } else {
                return mDefaultValue;
            }
        }

        protected bool GetSettingBool(string mKey, bool mDefaultValue) {
            if (SettingsData.ContainsKey(mKey)) {
                bool mValue = false;
                bool.TryParse(SettingsData[mKey].ToString(), out mValue);
                return mValue;
            } else {
                return mDefaultValue;
            }
        }

        protected void SetSetting(string mKey, object mValue) {
            if (SettingsData.ContainsKey(mKey)) {
                SettingsData[mKey] = mValue;
            } else {
                SettingsData.Add(mKey, mValue);
            }
            SaveSetting(mKey, mValue);
        }

        protected void SaveSettings() {
            foreach (string mKey in SettingsData.Keys) {
                // Does row exist - if so update, otherwise insert
                Dictionary<int, string[]> mResults = SqliteHelper.QuickQuery(DatabasePath, SETTINGS_SELECT_QUERY.Replace("[key]", mKey));
                if (mResults != null && mResults.Count > 0) {
                    // Update
                    SqliteHelper.QuickSql(DatabasePath, SETTINGS_UPDATE_QUERY.Replace("[key]", mKey).Replace("[value]", SqliteHelper.EscapeSqlString(SettingsData[mKey].ToString())));
                } else {
                    // Insert
                    SqliteHelper.QuickSql(DatabasePath, SETTINGS_INSERT_QUERY.Replace("[key]", mKey).Replace("[value]", SqliteHelper.EscapeSqlString(SettingsData[mKey].ToString())));
                }
            }
        }

        protected void SaveSetting(string mKey, object mValue ) {
            // Does row exist - if so update, otherwise insert
            Dictionary<int, string[]> mResults = SqliteHelper.QuickQuery(DatabasePath, SETTINGS_SELECT_QUERY.Replace("[key]", mKey));
            if (mResults != null && mResults.Count > 0) {
                // Update
                SqliteHelper.QuickSql(DatabasePath, SETTINGS_UPDATE_QUERY.Replace("[key]", mKey).Replace("[value]", SqliteHelper.EscapeSqlString(mValue.ToString())));
            } else {
                // Insert
                SqliteHelper.QuickSql(DatabasePath, SETTINGS_INSERT_QUERY.Replace("[key]", mKey).Replace("[value]", SqliteHelper.EscapeSqlString(mValue.ToString())));
            }
        }

        public void LoadSettings() {
            CheckDBUpgrade();
            SettingsData = new Dictionary<string, object>();
            Dictionary<int, string[]> mResults = SqliteHelper.QuickQuery(DatabasePath, SETTINGS_SELECTALL_QUERY);
            if (mResults != null) {
                foreach (string[] mRow in mResults.Values) {
                    string mKey = mRow[0];
                    string mValue = mRow[1];
                    SettingsData.Add(mKey, mValue);
                }
            }
            EnsureRadiusSharedKey();
        }

        /// <summary>
        /// Gives this installation its own random RADIUS shared secret if none is stored yet
        /// (first run), or if the old public default is still in use. RADIUS clients must be
        /// configured with the secret shown in Advanced Settings.
        /// </summary>
        protected void EnsureRadiusSharedKey() {
            if (!NeedsNewRadiusSharedKey(SettingsData.ContainsKey("RadiusSharedKey") ? SettingsData["RadiusSharedKey"].ToString() : null))
                return;

            using (Mutex mLock = DbKeyStore.AcquireLock()) {
                try {
                    // The service or Admin app may have just set it; check the database again.
                    Dictionary<int, string[]> mResults = SqliteHelper.QuickQuery(DatabasePath, SETTINGS_SELECT_QUERY.Replace("[key]", "RadiusSharedKey"));
                    string mStored = (mResults != null && mResults.Count > 0) ? mResults[0][1] : null;
                    if (!NeedsNewRadiusSharedKey(mStored)) {
                        SettingsData["RadiusSharedKey"] = mStored;
                        return;
                    }

                    bool mReplacingLegacyDefault = mStored == LegacyDefaultRadiusSharedKey;
                    SetSetting("RadiusSharedKey", GenerateRadiusSharedKey());

                    if (mReplacingLegacyDefault) {
                        TryLog("Authenticatr replaced the RADIUS shared secret, which was still the old built-in default " +
                               "(publicly known), with a new random secret. Update your RADIUS clients with the new secret " +
                               "from Advanced Settings in the Authenticatr Admin app.", EventLogEntryType.Warning);
                    } else {
                        TryLog("Authenticatr generated a random RADIUS shared secret for this installation. Configure your " +
                               "RADIUS clients with the secret shown in Advanced Settings in the Authenticatr Admin app.",
                               EventLogEntryType.Information);
                    }
                } finally {
                    mLock.ReleaseMutex();
                }
            }
        }

        protected static bool NeedsNewRadiusSharedKey(string mSecret) {
            return string.IsNullOrEmpty(mSecret) || mSecret == LegacyDefaultRadiusSharedKey;
        }

        // Letters and digits only, without look-alikes (0/O, 1/l/I), so the secret is easy to
        // copy by hand and accepted by RADIUS clients that restrict special characters.
        private const string RadiusSecretAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789";
        private const int RadiusSecretLength = 32;

        /// <summary>A random 32-character RADIUS shared secret (about 186 bits).</summary>
        public static string GenerateRadiusSharedKey() {
            StringBuilder mSecret = new StringBuilder(RadiusSecretLength);
            byte[] mByte = new byte[1];
            // Reject bytes above the largest multiple of the alphabet size, so every character is equally likely.
            int mLimit = 256 - (256 % RadiusSecretAlphabet.Length);
            using (RandomNumberGenerator mRng = RandomNumberGenerator.Create()) {
                while (mSecret.Length < RadiusSecretLength) {
                    mRng.GetBytes(mByte);
                    if (mByte[0] < mLimit)
                        mSecret.Append(RadiusSecretAlphabet[mByte[0] % RadiusSecretAlphabet.Length]);
                }
            }
            return mSecret.ToString();
        }

        private static void TryLog(string mMessage, EventLogEntryType mType) {
            try {
                LogHelper.WriteLogEntry(mMessage, mType);
            } catch (Exception) {
                // Logging must never stop settings from loading.
            }
        }

        public void CheckDBUpgrade() {
            Dictionary<int, string[]> mResults = SqliteHelper.QuickQuery(DatabasePath, VERSION_SELECT_QUERY);
            if (mResults != null) {
                string mVersion = "";
                foreach (string[] mRow in mResults.Values) {
                    mVersion = mRow[0];
                }
                if (mVersion != "") {
                    bool mUpdated = false;
                    // Upgrade database
                    switch (mVersion) {
                        case "0.2":
                            // Add datelocked column to user table
                            SqliteHelper.QuickSql(DatabasePath, "ALTER TABLE users ADD COLUMN datelocked TEXT");
                            SqliteHelper.QuickSql(DatabasePath, "ALTER TABLE users ADD COLUMN drift INT");
                            mUpdated = true;
                            break;
                    }
                    if ( mUpdated ) {
                        // Update version string to latest
                        SqliteHelper.QuickSql(DatabasePath, "UPDATE conf SET version = '" + CURRENT_SETTINGS_VERSION + "'");
                    }
                }
            }
        }

    }
}

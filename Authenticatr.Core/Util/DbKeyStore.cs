using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;

namespace Authenticatr.Core.Util {
    /// <summary>
    /// Holds the per-machine key used to encrypt the Authenticatr database.
    ///
    /// The key is 32 random bytes (64 hex characters), generated the first time it is needed.
    /// It is encrypted with DPAPI (machine scope), so the key file is useless on any other
    /// machine, and stored in a folder that only SYSTEM and Administrators can open. The
    /// service (LocalSystem) and the Admin app (always elevated) can both read it; ordinary
    /// users cannot.
    ///
    /// If db.key is lost, the database cannot be decrypted. Back it up together with the
    /// database, or use the Admin app's PSKC export.
    /// </summary>
    public static class DbKeyStore {

        private const string MutexName = @"Global\Authenticatr.Database";
        private const int KeySizeBytes = 32;
        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("Authenticatr.DbKey.v1");

        /// <summary>%ProgramData%\Lothian Productions\Authenticatr</summary>
        public static string DataDirectory {
            get {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    "Lothian Productions", "Authenticatr");
            }
        }

        public static string KeyFilePath {
            get { return Path.Combine(DataDirectory, "db.key"); }
        }

        public static bool KeyExists {
            get { return File.Exists(KeyFilePath); }
        }

        /// <summary>
        /// Creates the data folder if needed and (re)applies its permissions: SYSTEM and
        /// Administrators get full control, inheritance from ProgramData is turned off so
        /// that Users lose their default read access.
        /// </summary>
        public static void EnsureSecureDirectory() {
            DirectorySecurity mSecurity = new DirectorySecurity();
            mSecurity.SetAccessRuleProtection(true, false);
            foreach (WellKnownSidType mSidType in new[] { WellKnownSidType.LocalSystemSid, WellKnownSidType.BuiltinAdministratorsSid }) {
                mSecurity.AddAccessRule(new FileSystemAccessRule(
                    new SecurityIdentifier(mSidType, null),
                    FileSystemRights.FullControl,
                    InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
                    PropagationFlags.None,
                    AccessControlType.Allow));
            }

            if (!Directory.Exists(DataDirectory)) {
                Directory.CreateDirectory(DataDirectory, mSecurity);
            } else {
                new DirectoryInfo(DataDirectory).SetAccessControl(mSecurity);
            }
        }

        /// <summary>
        /// Makes a file inside the data folder take its permissions from the folder,
        /// removing any explicit permissions it brought with it (for example after a move).
        /// </summary>
        public static void ApplyInheritedPermissions(string mPath) {
            FileSecurity mSecurity = new FileSecurity();
            mSecurity.SetAccessRuleProtection(false, false);
            File.SetAccessControl(mPath, mSecurity);
        }

        /// <summary>Reads and decrypts the existing key.</summary>
        public static string GetKey() {
            byte[] mProtected = File.ReadAllBytes(KeyFilePath);
            byte[] mKey;
            try {
                mKey = ProtectedData.Unprotect(mProtected, Entropy, DataProtectionScope.LocalMachine);
            } catch (CryptographicException e) {
                throw new InvalidOperationException(
                    "The Authenticatr database key at " + KeyFilePath + " could not be decrypted. " +
                    "Key files only work on the machine that created them.", e);
            }
            return Encoding.ASCII.GetString(mKey);
        }

        /// <summary>Generates a new random key and saves it. Fails if a key already exists.</summary>
        public static string CreateKey() {
            if (KeyExists)
                throw new InvalidOperationException("A database key already exists at " + KeyFilePath + ".");

            byte[] mRaw = new byte[KeySizeBytes];
            using (RandomNumberGenerator mRng = RandomNumberGenerator.Create()) {
                mRng.GetBytes(mRaw);
            }
            string mKey = BitConverter.ToString(mRaw).Replace("-", "");
            Array.Clear(mRaw, 0, mRaw.Length);

            byte[] mProtected = ProtectedData.Protect(Encoding.ASCII.GetBytes(mKey), Entropy, DataProtectionScope.LocalMachine);
            string mTemp = KeyFilePath + ".tmp";
            File.WriteAllBytes(mTemp, mProtected);
            File.Move(mTemp, KeyFilePath);
            return mKey;
        }

        /// <summary>
        /// A machine-wide lock so the service and the Admin app never create a key or
        /// database at the same time. Both run as SYSTEM or an administrator, so the
        /// mutex grants full access to those two groups only.
        /// </summary>
        public static Mutex AcquireLock() {
            MutexSecurity mSecurity = new MutexSecurity();
            foreach (WellKnownSidType mSidType in new[] { WellKnownSidType.LocalSystemSid, WellKnownSidType.BuiltinAdministratorsSid }) {
                mSecurity.AddAccessRule(new MutexAccessRule(
                    new SecurityIdentifier(mSidType, null), MutexRights.FullControl, AccessControlType.Allow));
            }

            bool mCreated;
            Mutex mMutex = new Mutex(false, MutexName, out mCreated, mSecurity);
            try {
                if (!mMutex.WaitOne(TimeSpan.FromMinutes(2))) {
                    mMutex.Dispose();
                    throw new TimeoutException("Timed out waiting for another Authenticatr process to finish setting up the database.");
                }
            } catch (AbandonedMutexException) {
                // The other process exited while holding the lock; we now own it, carry on.
            }
            return mMutex;
        }
    }
}

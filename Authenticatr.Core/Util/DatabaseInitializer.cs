using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Microsoft.Data.Sqlite;

namespace Authenticatr.Core.Util {
    /// <summary>
    /// Makes sure the encrypted database and its per-machine key exist before anything
    /// reads settings or users. Runs once per process, from Settings.Instance().
    ///
    ///  - Database and key both present: nothing to do.
    ///  - Database present, key missing: stops with an error (never overwrites the database).
    ///  - Database missing, older database found next to the program: migrates it to the
    ///    data folder and re-encrypts it with this machine's key.
    ///  - Nothing found: creates a new, empty database encrypted with this machine's key.
    /// </summary>
    public static class DatabaseInitializer {

        /// <summary>
        /// The key every earlier version used for every installation. It is public, so it is
        /// only used to open an old database once, during migration, before re-keying it.
        /// </summary>
        internal const string LegacyDbPassword = "MOgInxXK9ZX7LcMrJXjG57A8UHEm6G3h";

        /// <summary>Matches the schema of the database previously shipped with the installer.</summary>
        private const string SchemaVersion = "0.3";

        private static readonly string[] SchemaSql = {
            "CREATE TABLE settings (settings_key TEXT, settings_value TEXT)",
            "CREATE TABLE conf (version TEXT)",
            "CREATE TABLE users (numfailures NUMERIC, flags NUMERIC, emailaddress TEXT, lasttoken TEXT, " +
                "datelastloggedin TEXT, datecreated TEXT, user TEXT, seed TEXT, userstatus NUMERIC, pin TEXT, " +
                "datelocked TEXT, drift NUMERIC)",
            "INSERT INTO conf (version) VALUES ('" + SchemaVersion + "')"
        };

        /// <summary>
        /// Ensures the database exists and returns its key.
        /// </summary>
        /// <param name="mDatabasePath">Where the database should live (in the data folder).</param>
        /// <param name="mLegacyDatabasePath">Where earlier versions kept it, or null.</param>
        public static string EnsureDatabase(string mDatabasePath, string mLegacyDatabasePath) {
            using (Mutex mLock = DbKeyStore.AcquireLock()) {
                try {
                    DbKeyStore.EnsureSecureDirectory();

                    bool mDatabaseExists = File.Exists(mDatabasePath);
                    bool mKeyExists = DbKeyStore.KeyExists;

                    if (mDatabaseExists && mKeyExists)
                        return DbKeyStore.GetKey();

                    if (mDatabaseExists)
                        throw new InvalidOperationException(
                            "The Authenticatr database " + mDatabasePath + " exists, but its key file " +
                            DbKeyStore.KeyFilePath + " is missing, so the database cannot be opened. " +
                            "Restore db.key from a backup taken on this machine. If no backup exists, " +
                            "remove the database to start again; every user will need to be enrolled again.");

                    // A key with no database is left over from an interrupted first run; reuse it.
                    string mKey = mKeyExists ? DbKeyStore.GetKey() : DbKeyStore.CreateKey();

                    if (!string.IsNullOrEmpty(mLegacyDatabasePath)
                        && File.Exists(mLegacyDatabasePath)
                        && !SamePath(mLegacyDatabasePath, mDatabasePath)) {
                        MigrateLegacyDatabase(mLegacyDatabasePath, mDatabasePath, mKey);
                    } else {
                        CreateDatabase(mDatabasePath, mKey);
                    }
                    return mKey;
                } finally {
                    mLock.ReleaseMutex();
                }
            }
        }

        private static void CreateDatabase(string mDatabasePath, string mKey) {
            string mTemp = mDatabasePath + ".creating";
            DeleteIfExists(mTemp);

            using (SqliteConnection mConnection = Open(mTemp, mKey, SqliteOpenMode.ReadWriteCreate)) {
                using (SqliteTransaction mTransaction = mConnection.BeginTransaction()) {
                    foreach (string mSql in SchemaSql) {
                        using (SqliteCommand mCommand = mConnection.CreateCommand()) {
                            mCommand.Transaction = mTransaction;
                            mCommand.CommandText = mSql;
                            mCommand.ExecuteNonQuery();
                        }
                    }
                    mTransaction.Commit();
                }
            }

            VerifyOpens(mTemp, mKey);
            File.Move(mTemp, mDatabasePath);
            DbKeyStore.ApplyInheritedPermissions(mDatabasePath);
        }

        private static void MigrateLegacyDatabase(string mLegacyPath, string mDatabasePath, string mKey) {
            // Work on a copy, so the original is untouched unless every step succeeds.
            string mTemp = mDatabasePath + ".migrating";
            DeleteIfExists(mTemp);
            DeleteIfExists(mTemp + "-journal");
            File.Copy(mLegacyPath, mTemp);
            if (File.Exists(mLegacyPath + "-journal"))
                File.Copy(mLegacyPath + "-journal", mTemp + "-journal");

            try {
                using (SqliteConnection mConnection = Open(mTemp, LegacyDbPassword, SqliteOpenMode.ReadWrite)) {
                    CountTables(mConnection);
                    using (SqliteCommand mCommand = mConnection.CreateCommand()) {
                        mCommand.CommandText = "PRAGMA rekey = '" + SqliteHelper.EscapeSqlString(mKey) + "';";
                        mCommand.ExecuteNonQuery();
                    }
                }
            } catch (SqliteException e) {
                DeleteIfExists(mTemp);
                DeleteIfExists(mTemp + "-journal");
                throw new InvalidOperationException(
                    "The existing Authenticatr database at " + mLegacyPath + " could not be opened for migration. " +
                    "It has been left unchanged.", e);
            }

            VerifyOpens(mTemp, mKey);
            DeleteIfExists(mTemp + "-journal");
            File.Move(mTemp, mDatabasePath);
            DbKeyStore.ApplyInheritedPermissions(mDatabasePath);

            // The old copy is still encrypted with the public legacy key, so remove it.
            string mMessage = "Authenticatr moved its database from " + mLegacyPath + " to " + mDatabasePath +
                              " and re-encrypted it with a key unique to this machine.";
            try {
                File.Delete(mLegacyPath);
            } catch (Exception e) {
                mMessage += " The old copy could not be deleted (" + e.Message + "); delete it manually, " +
                            "because it is protected only by a publicly known key.";
            }
            TryLog(mMessage, EventLogEntryType.Information);
        }

        private static SqliteConnection Open(string mPath, string mPassword, SqliteOpenMode mMode) {
            SqliteConnectionStringBuilder mBuilder = new SqliteConnectionStringBuilder {
                DataSource = mPath,
                Mode = mMode,
                Password = mPassword,
                // No pooling, so the file is really closed and can be moved afterwards.
                Pooling = false
            };
            SqliteConnection mConnection = new SqliteConnection(mBuilder.ToString());
            mConnection.Open();
            return mConnection;
        }

        private static void VerifyOpens(string mPath, string mKey) {
            using (SqliteConnection mConnection = Open(mPath, mKey, SqliteOpenMode.ReadOnly)) {
                if (CountTables(mConnection) == 0)
                    throw new InvalidOperationException("The new Authenticatr database at " + mPath + " is empty.");
            }
        }

        // SQLCipher only checks the key when the file is first read, so this doubles as a key check.
        private static long CountTables(SqliteConnection mConnection) {
            using (SqliteCommand mCommand = mConnection.CreateCommand()) {
                mCommand.CommandText = "SELECT count(*) FROM sqlite_master";
                return (long)mCommand.ExecuteScalar();
            }
        }

        private static bool SamePath(string mA, string mB) {
            return string.Equals(Path.GetFullPath(mA), Path.GetFullPath(mB), StringComparison.OrdinalIgnoreCase);
        }

        private static void DeleteIfExists(string mPath) {
            if (File.Exists(mPath))
                File.Delete(mPath);
        }

        private static void TryLog(string mMessage, EventLogEntryType mType) {
            try {
                LogHelper.WriteLogEntry(mMessage, mType);
            } catch (Exception) {
                // Logging must never stop the database from opening.
            }
        }
    }
}

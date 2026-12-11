using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Reflection;
using System.Text;
using Microsoft.Data.Sqlite;

namespace Authenticatr.Core.Util {
    public static class SqliteHelper {

        public static bool TableExists(String db, String table) {
            if (table.Length == 0)
                return false;
            var records = QuickQuery(db, "select name from sqlite_master where name like '" + table + "'", false);
            /*#if DEBUG
                        if(records.Count == 0)
                            Console.WriteLine("Warning: Table '{0}' not found in {1}", table, db);
            #endif*/
            return records.Count == 1;
        }

        public static String GetTableName(String query) {
            var index = query.ToLower().IndexOf(" from ");
            if (index < 0)
                return "";

            var tableName = query.Substring(index + 6).Split(' ')[0].Split(',')[0];
            return tableName;
        }

        public static Dictionary<int, String[]> QuickQuery(String db, String query, bool checkTableExistence = true) {
            return QuickQuery(db, query, checkTableExistence, null);
        }

        /// <summary>
        /// Re-encrypts the database with a new key. Opens it with <paramref name="oldPassword"/>.
        /// </summary>
        public static void ChangePassword(String db, string oldPassword, string newPassword)
        {
            if (string.IsNullOrEmpty(newPassword))
                throw new ArgumentException("The new database password must not be empty.", nameof(newPassword));

            SqliteConnectionStringBuilder mSqliteConnectionStringBuilder = new SqliteConnectionStringBuilder
            {
                DataSource = db,
                Mode = SqliteOpenMode.ReadWrite,
                Password = oldPassword,
                Pooling = false
            };
            using (SqliteConnection connection = new SqliteConnection(mSqliteConnectionStringBuilder.ToString()))
            {
                try
                {
                    connection.Open();
                    using (var command = connection.CreateCommand())
                    {
                        // PRAGMA statements do not support SQL parameters, so escape the value instead.
                        command.CommandText = "PRAGMA rekey = '" + EscapeSqlString(newPassword) + "';";
                        command.ExecuteNonQuery();
                    }
                } catch (SqliteException e)
                {
                    throw new UnderlyingSqliteException("An underlying SQL exception occurred whilst changing the database password", e);
                }
            }
            // Pooled connections still hold the old key; make sure none are reused.
            SqliteConnection.ClearAllPools();
        }

        /// <summary>Escapes a value for use inside a single-quoted SQL string literal.</summary>
        public static string EscapeSqlString(string value)
        {
            return value == null ? null : value.Replace("'", "''");
        }


        public static Dictionary<int, String[]> QuickQuery(String db, String query, bool checkTableExistence, SqliteParameter[] mParams ) {
            Dictionary<int, String[]> records = new Dictionary<int, String[]>();
            /*#if DEBUG
                        Console.WriteLine("{0}", query);
            #endif*/
            var tableName = GetTableName(query);
            /*
            if(tableName != "sqlite_master")
                Console.WriteLine("Checking {0}s...", tableName);
            */

            if (checkTableExistence && !TableExists(db, tableName))
                throw new UnderlyingSqliteException(String.Format("Table '{0}' not found in {1}", tableName, db));

            int row = 0;

            SqliteConnectionStringBuilder mSqliteConnectionStringBuilder = new SqliteConnectionStringBuilder
            {
                DataSource = db,
                Mode = SqliteOpenMode.ReadWriteCreate,
                Password = Settings.Settings.Instance().DBPassword
            };
            string mSqliteConnectionString = mSqliteConnectionStringBuilder.ToString();
            using (SqliteConnection connection = new SqliteConnection(mSqliteConnectionString))            
            {
                try {
                    connection.Open();
                } catch (Exception e) {
                    if (e.GetType().Name == "SQLiteException")
                        throw new UnderlyingSqliteException("An underlying SQL exception occurred whilst opening", e);
                    throw;
                }

                IDbCommand command = connection.CreateCommand();
                command.CommandText = query;
                command.Parameters.Clear();
                if (mParams != null) {
                    foreach (SqliteParameter parameter in mParams) {
                        command.Parameters.Add(parameter);
                    }
                }
                try {
                    using (IDataReader reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            List<String> fields = new List<String>();

                            for (int i = 0; i < reader.FieldCount; i++)
                                try {
                                    if (reader.IsDBNull(i)) {
                                        fields.Add("");
                                        continue;
                                    }

                                    var typeName = reader.GetDataTypeName(i);
                                    if (typeName == "BLOB") {
                                        Byte[] data = (Byte[])reader.GetValue(i);
                                        if (data.Length == 0)
                                            fields.Add("");
                                        else {
                                            var enc = System.Text.Encoding.ASCII;
                                            fields.Add(enc.GetString(data));
                                        }
                                    } else
                                        fields.Add(reader.GetValue(i).ToString());
                                } catch (FormatException) {
                                    try {
                                        // FIXME ugly hack. 4.0 stores ZCREATIONDATE TIMESTAMP as Int32 somehow. Is this a SQLite Win32 library issue?
                                        fields.Add(reader.GetInt32(i).ToString());
                                    } catch (InvalidCastException) {
                                        if (reader.GetDataTypeName(i) == "TIMESTAMP") {
                                            // Something SQLite client thinks TIMESTAMP is actually a broken date, and is completely unreadable.
                                            // This seems to happen when the TIMESTAMP value is non-integer. Odd!

                                            // Except for WhatsApp!
                                            if (reader.GetName(i) == "ZMESSAGEDATE") {
                                                fields.Add(reader.GetFloat(i).ToString());
                                            } else {
                                                fields.Add("0");
                                            }
                                        } else
                                            throw;
                                    }
                                }

                            records.Add(row++, fields.ToArray());
                        }
                    }
                } catch (Exception e) {
                    if (e.GetType().Name == "SQLiteException")
                        throw new UnderlyingSqliteException("An underlying SQL exception occurred", e);
                    throw;
                }

                connection.Close();
            }

            return records;
        }

        public static void QuickSql(String db, String query ) {
            QuickSql(db, query, null);
        }

        public static void QuickSql(String db, String query, SqliteParameter[] parameters) {
            SqliteConnectionStringBuilder mSqliteConnectionStringBuilder = new SqliteConnectionStringBuilder
            {
                DataSource = db,
                Mode = SqliteOpenMode.ReadWriteCreate,
                Password = Settings.Settings.Instance().DBPassword
            };
            string mSqliteConnectionString = mSqliteConnectionStringBuilder.ToString();
            using (SqliteConnection connection = new SqliteConnection(mSqliteConnectionString))
            {
                try {
                    connection.Open();
                } catch (Exception e) {
                    if (e.GetType().Name == "SQLiteException")
                        throw new UnderlyingSqliteException("An underlying SQL exception occurred whilst opening", e);
                    throw;
                }

                IDbCommand command = connection.CreateCommand();
                command.CommandText = query;
                command.Parameters.Clear();
                if (parameters != null) {
                    foreach (SqliteParameter parameter in parameters) {
                        command.Parameters.Add(parameter);
                    }
                }
                try {
                    command.ExecuteNonQuery();
                } catch (Exception e) {
                    if (e.GetType().Name == "SQLiteException")
                        throw new UnderlyingSqliteException("An underlying SQL exception occurred", e);
                    throw;
                }

                connection.Close();
            }
        }

        public static void WriteCsvItem(StringBuilder builder, TimeSpan span) {
            var h = (int)span.TotalHours;
            var m = (int)span.TotalMinutes % 60;
            var s = (int)span.TotalSeconds % 3600;
            builder.Append(String.Format("\"{0}h {1:d2}m {2:d2}s\",", h, m, s));
        }

        public static void WriteCsvItem(StringBuilder builder, bool flag) {
            builder.Append(flag ? "Yes," : "No,");
        }

        public static void WriteCsvItem(StringBuilder builder, DateTime date) {
            builder.Append(date.ToLocalTime().ToString("u").TrimEnd('Z') + ",");
        }

        public static void WriteCsvItem(StringBuilder builder, String item) {
            if (item == null || item.Length == 0)
                builder.Append(',');
            else
                if (item.IndexOfAny(new char[] { ',', '"', '\n', '\r' }) < 0)
                    builder.Append(item + ",");
                else
                    builder.Append("\"").Append(NoNull(item).Replace("\"", "\"\"")).Append("\",");
        }

		public static String NoNull( Object obj ) {
			if( obj == null )
				return "";
			
			String result = obj.ToString();

			if( result == null )
				return "";

			return result;
		}

        public static DateTime ParseDate(String appleDate) {
            try {
                var secondsFromMillenium = Decimal.Parse(appleDate, System.Globalization.NumberStyles.Float);
                bool start2001 = secondsFromMillenium < 500000000;
                DateTime mill = new DateTime(start2001 ? 2001 : 1970, 1, 1, 0, 0, 0);
                return mill.AddSeconds((double)secondsFromMillenium);
            } catch (Exception) {
                return DateHelper.MinValue;
            }
        }
    }
}

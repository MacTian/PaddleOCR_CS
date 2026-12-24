using CV_app.Core;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;

namespace CV_app
{
    public class ZDatabase : IDisposable
    {
        private static volatile ZDatabase zDatabase;
        private static readonly object locker = new object();
        private readonly object sync = new object();
        private readonly SqliteConnection connection;

        private ZDatabase()
            : this(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "app.cfg"))
        {
        }

        internal ZDatabase(string databasePath)
        {
            connection = new SqliteConnection(
                "Data Source=" + databasePath + ";Pooling=False");
            connection.Open();
            EnsureSchema();
        }

        public static ZDatabase Instance()
        {
            if (zDatabase == null)
            {
                lock (locker)
                {
                    if (zDatabase == null)
                        zDatabase = new ZDatabase();
                }
            }

            return zDatabase;
        }

        public void Dispose()
        {
            connection.Dispose();
        }

        public ConcurrentDictionary<string, T> GetParams<T>(string tableName)
            where T : ParamBase, new()
        {
            EnsureValidIdentifier(tableName);
            var parameters = new ConcurrentDictionary<string, T>(
                StringComparer.OrdinalIgnoreCase);

            lock (sync)
            {
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "SELECT id,name,ename,value,setting,note,type FROM "
                        + SqlIdentifier.Quote(tableName);

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var parameter = new T
                            {
                                id = reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                                name = reader.IsDBNull(1) ? "" : reader.GetString(1),
                                ename = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                setting = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                note = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                type = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                tablename = tableName,
                                PersistValue = delegate(string table, string id, string value)
                                {
                                    UpdateValueById(table, id, value);
                                }
                            };

                            parameter.LoadValue(
                                reader.IsDBNull(3) ? "" : reader.GetString(3));
                            parameters[parameter.ename] = parameter;
                        }
                    }
                }
            }

            return parameters;
        }

        public bool UpdateValueById(string tablename, string id, string value)
        {
            EnsureValidIdentifier(tablename);
            int parameterId;
            if (!int.TryParse(id, out parameterId))
                throw new ArgumentException("参数 ID 不合法。", "id");

            lock (sync)
            {
                try
                {
                    using (SqliteCommand command = connection.CreateCommand())
                    {
                        command.CommandText =
                            "UPDATE " + SqlIdentifier.Quote(tablename)
                            + " SET value = @value WHERE id = @id;";
                        command.Parameters.AddWithValue("@value", value ?? "");
                        command.Parameters.AddWithValue("@id", parameterId);

                        if (command.ExecuteNonQuery() == 0)
                        {
                            throw new InvalidOperationException(
                                "没有找到要保存的参数，ID=" + parameterId);
                        }
                    }
                }
                catch (SqliteException ex)
                {
                    throw new InvalidOperationException("保存参数失败。", ex);
                }
            }

            return true;
        }

        public int EnsureParameter(
            string key,
            string value,
            string type = "",
            string note = "",
            string setting = "")
        {
            EnsureValidIdentifier(key);

            lock (sync)
            {
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "INSERT INTO app_ccd(name,ename,value,setting,note,type) "
                        + "SELECT @name,@ename,@value,@setting,@note,@type "
                        + "WHERE NOT EXISTS "
                        + "(SELECT 1 FROM app_ccd WHERE ename=@ename);";
                    command.Parameters.AddWithValue("@name", key);
                    command.Parameters.AddWithValue("@ename", key);
                    command.Parameters.AddWithValue("@value", value ?? "");
                    command.Parameters.AddWithValue("@setting", setting ?? "");
                    command.Parameters.AddWithValue("@note", note ?? "");
                    command.Parameters.AddWithValue("@type", type ?? "");
                    command.ExecuteNonQuery();
                }

                if (!string.IsNullOrEmpty(setting))
                {
                    using (SqliteCommand command = connection.CreateCommand())
                    {
                        command.CommandText =
                            "UPDATE app_ccd SET setting=@setting "
                            + "WHERE ename=@ename AND (setting IS NULL OR setting='');";
                        command.Parameters.AddWithValue("@setting", setting);
                        command.Parameters.AddWithValue("@ename", key);
                        command.ExecuteNonQuery();
                    }
                }

                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "SELECT id FROM app_ccd WHERE ename=@ename LIMIT 1;";
                    command.Parameters.AddWithValue("@ename", key);
                    object result = command.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                        throw new InvalidOperationException("参数创建失败：" + key);
                    return Convert.ToInt32(result);
                }
            }
        }

        private void EnsureSchema()
        {
            lock (sync)
            {
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "CREATE TABLE IF NOT EXISTS app_ccd ("
                        + "id INTEGER PRIMARY KEY AUTOINCREMENT,"
                        + "name TEXT NOT NULL,"
                        + "ename TEXT NOT NULL,"
                        + "value TEXT NOT NULL,"
                        + "setting TEXT,"
                        + "note TEXT,"
                        + "type TEXT);";
                    command.ExecuteNonQuery();
                }
            }

            foreach (KeyValuePair<string, string> item in
                AppParameterDefaults.CreateDictionary())
            {
                EnsureParameter(
                    item.Key,
                    item.Value,
                    GetParameterType(item.Key),
                    "",
                    GetParameterSetting(item.Key));
            }
        }

        private static string GetParameterSetting(string key)
        {
            if (key == "imagesave")
                return "null,ng,all";
            return "";
        }

        private static string GetParameterType(string key)
        {
            if (key == "engserver"
                || key == "output"
                || key == "imageprocess"
                || key == "readqr"
                || key == "binary"
                || key == "binaryinverse")
            {
                return "bool";
            }

            if (key == "imagespath")
                return "path";
            if (key == "imagesave")
                return "list";
            if (key.EndsWith("path", StringComparison.OrdinalIgnoreCase)
                || key.EndsWith("proto", StringComparison.OrdinalIgnoreCase)
                || key.EndsWith("model", StringComparison.OrdinalIgnoreCase))
            {
                return "file";
            }

            return "";
        }

        private static void EnsureValidIdentifier(string value)
        {
            if (!SqlIdentifier.IsValid(value))
                throw new ArgumentException("数据库标识符不合法：" + value, "value");
        }
    }
}

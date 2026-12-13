using System;
using System.Data.SqlClient;
using System.IO;
using App.DAL.Infrastructure;

namespace App.BLL.Managers
{
    public sealed class DatabaseConnectionInfo
    {
        public string Server { get; set; }
        public string Database { get; set; }
        public string Version { get; set; }
    }

    public class DatabaseMaintenanceManager
    {
        public DatabaseConnectionInfo TestConnection()
        {
            using (SqlConnection connection = DbConnectionFactory.Create())
            {
                connection.Open();
                return new DatabaseConnectionInfo
                {
                    Server = connection.DataSource,
                    Database = connection.Database,
                    Version = connection.ServerVersion
                };
            }
        }

        public string CreateBackup(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder))
                throw new InvalidOperationException("Select a backup folder.");
            Directory.CreateDirectory(folder);

            using (SqlConnection connection = DbConnectionFactory.Create())
            {
                connection.Open();
                string database = connection.Database;
                if (string.IsNullOrWhiteSpace(database) || database.Equals("master", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("The application database could not be identified.");

                string path = Path.Combine(folder, database + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak");
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandTimeout = 0;
                    command.CommandText = "BACKUP DATABASE " + Quote(database) + " TO DISK=@path WITH COPY_ONLY, INIT, CHECKSUM";
                    command.Parameters.AddWithValue("@path", path);
                    command.ExecuteNonQuery();
                }
                return path;
            }
        }

        public void RestoreBackup(string backupFile)
        {
            if (string.IsNullOrWhiteSpace(backupFile) || !File.Exists(backupFile))
                throw new InvalidOperationException("Select an existing .bak backup file.");

            SqlConnectionStringBuilder builder;
            using (SqlConnection application = DbConnectionFactory.Create())
                builder = new SqlConnectionStringBuilder(application.ConnectionString);
            string database = builder.InitialCatalog;
            if (string.IsNullOrWhiteSpace(database) || database.Equals("master", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("The application database could not be identified.");

            builder.InitialCatalog = "master";
            using (SqlConnection connection = new SqlConnection(builder.ConnectionString))
            {
                connection.Open();
                try
                {
                    Execute(connection, "ALTER DATABASE " + Quote(database) + " SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
                    using (SqlCommand restore = connection.CreateCommand())
                    {
                        restore.CommandTimeout = 0;
                        restore.CommandText = "RESTORE DATABASE " + Quote(database) + " FROM DISK=@path WITH REPLACE";
                        restore.Parameters.AddWithValue("@path", backupFile);
                        restore.ExecuteNonQuery();
                    }
                }
                finally
                {
                    try { Execute(connection, "ALTER DATABASE " + Quote(database) + " SET MULTI_USER"); }
                    catch { }
                }
            }
        }

        private static void Execute(SqlConnection connection, string sql)
        {
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.CommandTimeout = 0;
                command.ExecuteNonQuery();
            }
        }

        private static string Quote(string identifier)
        {
            return "[" + identifier.Replace("]", "]]" ) + "]";
        }
    }
}

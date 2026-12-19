using System;
using System.Data.SqlClient;
using System.IO;
using System.Globalization;
using System.Linq;
using App.DAL.Infrastructure;

namespace App.BLL.Managers
{
    // Define database connection info.
    public sealed class DatabaseConnectionInfo
    {
        // Keep the required values and services.
        public string Server { get; set; }
        public string Database { get; set; }
        public string Version { get; set; }
    }

    // Manage database maintenance operations.
    public class DatabaseMaintenanceManager
    {
        // Test connection.
        public DatabaseConnectionInfo TestConnection()
        {
            // Use a database connection.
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

        // Create backup.
        public string CreateBackup(string folder)
        {
            // Check for missing input.
            if (string.IsNullOrWhiteSpace(folder))
                throw new InvalidOperationException("Select a backup folder.");
            Directory.CreateDirectory(folder);

            // Use a database connection.
            using (SqlConnection connection = DbConnectionFactory.Create())
            {
                connection.Open();
                string database = connection.Database;
                // Check for missing input.
                if (string.IsNullOrWhiteSpace(database) || database.Equals("master", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("The application database could not be identified.");

                bool local = IsLocalDb(connection.DataSource);
                string path = Path.Combine(folder, database + "_" +
                    DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + ".bak");
                if (local)
                {
                    path = Path.GetFullPath(path);
                    // Never overwrite an existing local recovery file.
                    if (File.Exists(path))
                        throw new InvalidOperationException("A backup already exists for this timestamp. Try again in a second.");
                }
                // Prepare the database command.
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandTimeout = 0;
                    command.CommandText = "BACKUP DATABASE " + Quote(database) + " TO DISK=@path WITH COPY_ONLY, INIT, CHECKSUM";
                    command.Parameters.AddWithValue("@path", path);
                    command.ExecuteNonQuery();
                }
                // CHECKSUM during creation is not the same as checking the saved file.
                // Remote servers may store DISK paths on a different machine.
                if (local)
                    VerifyFullBackup(connection, path, database);
                return path;
            }
        }

        // Discover the configured LocalDB database without opening a connection.
        public string GetLocalBackupDatabaseName()
        {
            using (SqlConnection connection = DbConnectionFactory.Create())
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connection.ConnectionString);
                return IsLocalDb(builder.DataSource) && IsApplicationDatabase(builder.InitialCatalog)
                    ? builder.InitialCatalog : null;
            }
        }

        private static bool IsLocalDb(string server)
        {
            return !string.IsNullOrWhiteSpace(server) &&
                server.StartsWith(@"(localdb)\", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsApplicationDatabase(string database)
        {
            return !string.IsNullOrWhiteSpace(database) &&
                !database.Equals("master", StringComparison.OrdinalIgnoreCase);
        }

        // Only process the current database's timestamped, regular backup files.
        public static bool IsManagedBackup(FileInfo file, string database)
        {
            if (file == null || !IsApplicationDatabase(database) || !file.Exists ||
                (file.Attributes & FileAttributes.ReparsePoint) != 0 ||
                !file.Extension.Equals(".bak", StringComparison.OrdinalIgnoreCase))
                return false;

            string prefix = database + "_";
            if (!file.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return false;
            string timestamp = Path.GetFileNameWithoutExtension(file.Name).Substring(prefix.Length);
            DateTime parsed;
            return DateTime.TryParseExact(timestamp, "yyyyMMdd_HHmmss", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out parsed);
        }

        private static FileInfo LatestManagedBackup(DirectoryInfo directory, string database)
        {
            return directory.GetFiles("*.bak")
                .Where(file => IsManagedBackup(file, database))
                .OrderByDescending(file => file.LastWriteTimeUtc)
                .ThenByDescending(file => file.Name, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault();
        }

        // Reject network folders and redirected/symlinked paths for deletion.
        private static DirectoryInfo GetSafeLocalFolder(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder))
                throw new InvalidOperationException("Select a local backup folder.");
            DirectoryInfo directory = new DirectoryInfo(Path.GetFullPath(folder));
            if (!directory.Exists)
                throw new DirectoryNotFoundException("The selected backup folder no longer exists.");
            string root = directory.Root.FullName;
            if (root.StartsWith(@"\\", StringComparison.Ordinal))
                throw new InvalidOperationException("Deletion is only allowed in a local backup folder.");
            DriveType drive = new DriveInfo(root).DriveType;
            if (drive != DriveType.Fixed && drive != DriveType.Removable)
                throw new InvalidOperationException("Deletion is only allowed on a local fixed or removable drive.");
            for (DirectoryInfo current = directory; current != null; current = current.Parent)
                if ((current.Attributes & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidOperationException("Deletion is not allowed through redirected or linked folders.");
            return directory;
        }

        private static FileInfo CheckSelectedBackup(DirectoryInfo directory, string fileName,
            string database, long expectedLength, DateTime expectedLastWriteUtc)
        {
            if (string.IsNullOrWhiteSpace(fileName) || Path.GetFileName(fileName) != fileName)
                throw new InvalidOperationException("Select a backup file from the listed folder.");
            FileInfo target = new FileInfo(Path.Combine(directory.FullName, fileName));
            if (!IsManagedBackup(target, database) || target.Length != expectedLength ||
                target.LastWriteTimeUtc != expectedLastWriteUtc)
                throw new InvalidOperationException("The selected backup is missing, changed, or not managed by this database. Refresh the list.");
            return target;
        }

        // Check that a file contains exactly one full backup of the current database.
        private static void VerifyBackupHeader(SqlConnection connection, string path, string database)
        {
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandTimeout = 0;
                command.CommandText = "RESTORE HEADERONLY FROM DISK=@path";
                command.Parameters.AddWithValue("@path", path);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read() ||
                        !string.Equals(Convert.ToString(reader["DatabaseName"]), database, StringComparison.OrdinalIgnoreCase) ||
                        Convert.ToInt32(reader["BackupType"]) != 1 ||
                        Convert.ToInt32(reader["Position"]) != 1 || reader.Read())
                        throw new InvalidOperationException("The file is not a single full backup of the current database: " + path);
                }
            }
        }

        private static void VerifyFullBackup(SqlConnection connection, string path, string database)
        {
            VerifyBackupHeader(connection, path, database);
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandTimeout = 0;
                command.CommandText = "RESTORE VERIFYONLY FROM DISK=@path WITH FILE = 1, CHECKSUM, STOP_ON_ERROR";
                command.Parameters.AddWithValue("@path", path);
                command.ExecuteNonQuery();
            }
        }

        // Delete only an older, explicitly selected file. No database restore occurs.
        public void DeleteLocalBackup(string folder, string fileName, long expectedLength,
            DateTime expectedLastWriteUtc)
        {
            SqlConnectionStringBuilder builder;
            using (SqlConnection application = DbConnectionFactory.Create())
                builder = new SqlConnectionStringBuilder(application.ConnectionString);
            string database = builder.InitialCatalog;
            if (!IsLocalDb(builder.DataSource) || !IsApplicationDatabase(database))
                throw new InvalidOperationException("Local backup deletion is available only for a configured LocalDB database.");

            DirectoryInfo directory = GetSafeLocalFolder(folder);
            FileInfo target = CheckSelectedBackup(directory, fileName, database, expectedLength, expectedLastWriteUtc);
            FileInfo latest = LatestManagedBackup(directory, database);
            if (latest == null || string.Equals(latest.FullName, target.FullName, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Keep the newest backup. Create and verify a new backup before deleting this file.");

            long latestLength = latest.Length;
            DateTime latestWriteUtc = latest.LastWriteTimeUtc;
            // Read backup metadata and validate the retained copy without restoring data.
            builder.InitialCatalog = "master";
            using (SqlConnection connection = new SqlConnection(builder.ConnectionString))
            {
                connection.Open();
                VerifyBackupHeader(connection, target.FullName, database);
                VerifyFullBackup(connection, latest.FullName, database);
            }

            // Recheck both files and directory after verification, before deleting.
            directory = GetSafeLocalFolder(folder);
            target = CheckSelectedBackup(directory, fileName, database, expectedLength, expectedLastWriteUtc);
            FileInfo retained = LatestManagedBackup(directory, database);
            if (retained == null || !string.Equals(retained.FullName, latest.FullName, StringComparison.OrdinalIgnoreCase) ||
                retained.Length != latestLength || retained.LastWriteTimeUtc != latestWriteUtc ||
                string.Equals(retained.FullName, target.FullName, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("The newest backup changed during verification. Refresh the list and try again.");

            File.Delete(target.FullName);
            if (File.Exists(target.FullName))
                throw new IOException("The selected backup could not be removed.");
        }

        // Restore backup.
        public void RestoreBackup(string backupFile)
        {
            // Check for missing input.
            if (string.IsNullOrWhiteSpace(backupFile) || !File.Exists(backupFile))
                throw new InvalidOperationException("Select an existing .bak backup file.");

            SqlConnectionStringBuilder builder;
            // Use a database connection.
            using (SqlConnection application = DbConnectionFactory.Create())
                builder = new SqlConnectionStringBuilder(application.ConnectionString);
            string database = builder.InitialCatalog;
            // Check for missing input.
            if (string.IsNullOrWhiteSpace(database) || database.Equals("master", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("The application database could not be identified.");

            builder.InitialCatalog = "master";
            // Use a database connection.
            using (SqlConnection connection = new SqlConnection(builder.ConnectionString))
            {
                connection.Open();
                // Run the operation and handle any error.
                try
                {
                    Execute(connection, "ALTER DATABASE " + Quote(database) + " SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
                    // Prepare the database command.
                    using (SqlCommand restore = connection.CreateCommand())
                    {
                        restore.CommandTimeout = 0;
                        restore.CommandText = "RESTORE DATABASE " + Quote(database) + " FROM DISK=@path WITH REPLACE";
                        restore.Parameters.AddWithValue("@path", backupFile);
                        restore.ExecuteNonQuery();
                    }
                }
                // Clean up after the operation.
                finally
                {
                    // Run the operation and handle any error.
                    try
                    {
                        Execute(connection, "ALTER DATABASE " + Quote(database) + " SET MULTI_USER");
                    }
                    // Handle the error.
                    catch
                    {
                    }
                }
            }
        }

        // Run the database command.
        private static void Execute(SqlConnection connection, string sql)
        {
            // Prepare the database command.
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.CommandTimeout = 0;
                command.ExecuteNonQuery();
            }
        }

        // Handle quote.
        private static string Quote(string identifier)
        {
            return "[" + identifier.Replace("]", "]]" ) + "]";
        }
    }
}

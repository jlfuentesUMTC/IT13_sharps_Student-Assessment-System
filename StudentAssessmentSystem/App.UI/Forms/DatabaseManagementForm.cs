using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.BLL.Managers;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class DatabaseManagementForm : PageForm
    {
        private readonly Label connectionState = new Label();
        private readonly Label serverLabel = UiFactory.Label("Server: Not verified");
        private readonly Label databaseLabel = UiFactory.Label("Database: Not verified");
        private readonly Label versionLabel = UiFactory.Label(string.Empty, false, Theme.Muted);
        private readonly TextBox backupPath = UiFactory.TextBox(
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "AssessmentBackups"), 260);
        private readonly TextBox restorePath = UiFactory.TextBox(string.Empty, 260);
        private readonly ProgressBar progress = new ProgressBar { Width = 260, Style = ProgressBarStyle.Blocks };
        private readonly DataGridView history = UiFactory.Grid(new[] { "Date", "File Name", "Size", "Location" });

        public DatabaseManagementForm()
        {
            SetHeader("SQL Server Maintenance", "Verify database connectivity, create .bak backups, and restore archived snapshots.");
            UiHelper.Pill(connectionState, "Not tested", PillKind.Neutral);

            Control connection = UiFactory.Stack(
                connectionState,
                serverLabel,
                databaseLabel,
                versionLabel,
                UiFactory.Button("Test Connection", ButtonKind.Secondary, delegate { TestConnection(true); }));

            Control backup = UiFactory.Stack(
                UiFactory.Field("Backup folder", backupPath),
                UiFactory.Button("Browse", ButtonKind.Secondary, delegate { BrowseBackupFolder(); }),
                progress,
                UiFactory.Button("Create Backup (.bak)", ButtonKind.Primary, delegate { CreateBackup(); }));

            Control restore = UiFactory.Stack(
                UiFactory.Field("Backup file", restorePath),
                UiFactory.Button("Browse", ButtonKind.Secondary, delegate { BrowseRestoreFile(); }),
                UiFactory.Label("Restoring replaces all current data. Create and verify a backup first.", true, Theme.DangerText),
                UiFactory.Button("Restore", ButtonKind.Danger, delegate { RestoreBackup(); }));

            TableLayoutPanel cards = new TableLayoutPanel { ColumnCount = 3, RowCount = 1, Height = 310 };
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            cards.Controls.Add(UiFactory.Card("Connection Status", connection, 290), 0, 0);
            cards.Controls.Add(UiFactory.Card("Backup", backup, 290), 1, 0);
            cards.Controls.Add(UiFactory.Card("Restore", restore, 290), 2, 0);
            AddBody(cards);

            history.ReadOnly = true;
            history.AllowUserToAddRows = false;
            history.AllowUserToDeleteRows = false;
            history.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddBody(UiFactory.Card("Local Backup Files", history, 300));
            Load += delegate { TestConnection(false); RefreshHistory(); };
        }

        private void TestConnection(bool showSuccess)
        {
            try
            {
                DatabaseConnectionInfo info = AppServices.DatabaseMaintenance.TestConnection();
                UiHelper.Pill(connectionState, "Connected", PillKind.Success);
                serverLabel.Text = "Server: " + info.Server;
                databaseLabel.Text = "Database: " + info.Database;
                versionLabel.Text = "SQL Server " + info.Version;
                if (showSuccess) ShowInfo("Database connection verified successfully.");
            }
            catch (Exception ex)
            {
                UiHelper.Pill(connectionState, "Unavailable", PillKind.Danger);
                serverLabel.Text = "Server: Connection failed";
                databaseLabel.Text = "Database: Not available";
                versionLabel.Text = ex.Message;
                if (showSuccess) ShowError("Unable to connect to the database.\n\n" + ex.Message);
            }
        }

        private void BrowseBackupFolder()
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    backupPath.Text = dialog.SelectedPath;
                    RefreshHistory();
                }
        }

        private void BrowseRestoreFile()
        {
            using (OpenFileDialog dialog = new OpenFileDialog { Filter = "SQL backup (*.bak)|*.bak", CheckFileExists = true })
                if (dialog.ShowDialog(this) == DialogResult.OK) restorePath.Text = dialog.FileName;
        }

        private void CreateBackup()
        {
            RunMaintenance(delegate
            {
                string path = AppServices.DatabaseMaintenance.CreateBackup(backupPath.Text.Trim());
                RefreshHistory();
                ShowInfo("Backup created and verified by SQL Server.\n\n" + path);
            });
        }

        private void RestoreBackup()
        {
            if (!Confirm("Restore the selected backup? All current database data will be replaced and active sessions will be disconnected.")) return;
            RunMaintenance(delegate
            {
                AppServices.DatabaseMaintenance.RestoreBackup(restorePath.Text.Trim());
                TestConnection(false);
                ShowInfo("Database restored successfully.");
            });
        }

        private void RunMaintenance(Action action)
        {
            try
            {
                UseWaitCursor = true;
                progress.Style = ProgressBarStyle.Marquee;
                action();
            }
            catch (Exception ex)
            {
                ShowError("Database maintenance could not be completed.\n\n" + ex.Message +
                    "\n\nRemote SQL hosts may restrict BACKUP and RESTORE permissions or server file paths.");
            }
            finally
            {
                progress.Style = ProgressBarStyle.Blocks;
                UseWaitCursor = false;
            }
        }

        private void RefreshHistory()
        {
            history.Rows.Clear();
            string folder = backupPath.Text.Trim();
            if (!Directory.Exists(folder)) return;
            foreach (FileInfo file in new DirectoryInfo(folder).GetFiles("*.bak").OrderByDescending(f => f.LastWriteTime).Take(50))
                history.Rows.Add(file.LastWriteTime.ToString("MMM dd, yyyy h:mm tt"), file.Name,
                    (file.Length / 1024d / 1024d).ToString("0.0") + " MB", file.DirectoryName);
        }
    }
}

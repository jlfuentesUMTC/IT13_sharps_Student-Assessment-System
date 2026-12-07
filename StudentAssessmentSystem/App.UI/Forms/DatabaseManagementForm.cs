using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class DatabaseManagementForm : PageForm
    {
        public DatabaseManagementForm()
        {
            SetHeader("SQL Server Maintenance", "Verify database connectivity, create .bak backups, and restore archived snapshots.");
            Label connected = new Label(); UiHelper.Pill(connected, "Connected", PillKind.Success);
            Control connection = UiFactory.Stack(connected, UiFactory.Label("Server: .\\SQLEXPRESS"), UiFactory.Label("Database: AssessmentDB"), UiFactory.Button("Test Connection"));
            TextBox backupPath = UiFactory.TextBox("C:\\AssessmentBackups", 260); ProgressBar progress = new ProgressBar { Width = 260 };
            Control backup = UiFactory.Stack(UiFactory.Field("Backup folder", backupPath), UiFactory.Button("Browse", ButtonKind.Secondary, delegate
            { using (FolderBrowserDialog d = new FolderBrowserDialog()) if (d.ShowDialog(this) == DialogResult.OK) backupPath.Text = d.SelectedPath; }), progress, UiFactory.Button("Create Backup (.bak)", ButtonKind.Primary));
            TextBox restorePath = UiFactory.TextBox("", 260);
            Control restore = UiFactory.Stack(UiFactory.Field("Backup file", restorePath), UiFactory.Button("Browse", ButtonKind.Secondary, delegate
            { using (OpenFileDialog d = new OpenFileDialog { Filter = "SQL backup (*.bak)|*.bak" }) if (d.ShowDialog(this) == DialogResult.OK) restorePath.Text = d.FileName; }),
                UiFactory.Label("Restoring will replace all current data.", true, Theme.DangerText), UiFactory.Button("Restore", ButtonKind.Danger, delegate
                { if (Confirm("Restore this backup and replace current data?")) SampleAction("Database restored"); }));
            TableLayoutPanel cards = new TableLayoutPanel { ColumnCount = 3, RowCount = 1, Height = 290 };
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F)); cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F)); cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            cards.Controls.Add(UiFactory.Card("Connection Status", connection, 270), 0, 0); cards.Controls.Add(UiFactory.Card("Backup", backup, 270), 1, 0); cards.Controls.Add(UiFactory.Card("Restore", restore, 270), 2, 0); AddBody(cards);
            DataGridView history = UiFactory.Grid(new[] { "Date", "File Name", "Size", "Created By" },
                new object[] { "Nov 25, 2026 8:30 PM", "AssessmentDB_20261125_2030.bak", "48.4 MB", "Carlo Reyes" },
                new object[] { "Nov 18, 2026 8:30 PM", "AssessmentDB_20261118_2030.bak", "45.1 MB", "Carlo Reyes" },
                new object[] { "Nov 11, 2026 8:30 PM", "AssessmentDB_20261111_2030.bak", "42.8 MB", "Carlo Reyes" },
                new object[] { "Nov 04, 2026 8:30 PM", "AssessmentDB_20261104_2030.bak", "39.2 MB", "Carlo Reyes" });
            AddBody(UiFactory.Card("Backup History", history, 300));
        }
    }
}

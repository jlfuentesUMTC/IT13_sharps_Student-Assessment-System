using System;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.BLL.Managers;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the database management screen.
    public class DatabaseManagementForm : PageForm
    {
        // Keep the controls and form state.
        private readonly Label connectionState = new Label();
        private readonly Label serverLabel = UiFactory.Label("Server: Not verified");
        private readonly Label databaseLabel = UiFactory.Label("Database: Not verified");
        private readonly Label versionLabel = UiFactory.Label(string.Empty, false, Theme.Muted);
        private readonly TextBox backupPath = UiFactory.TextBox(
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "AssessmentBackups"), 260);
        private readonly TextBox restorePath = UiFactory.TextBox(string.Empty, 260);
        private readonly ProgressBar progress = new ProgressBar { Width = 260, Style = ProgressBarStyle.Blocks };
        private readonly DataGridView history = UiFactory.Grid(new[] { "Date", "File Name", "Size", "Location", "Status" });
        private readonly Button deleteBackupButton;
        private string listedFolder;

        // Set up the database management.
        public DatabaseManagementForm()
        {
            SetHeader("SQL Server Maintenance", "Verify database connectivity, create .bak backups, and restore archived snapshots.");
            // The shared auto-sizing flow can expand beyond the scroll viewport.
            // Use a fixed-width canvas for this page; only its height may grow.
            Control header = contentFlow.Controls[0];
            contentFlow.Controls.Remove(header);
            bodyPanel.Controls.Remove(contentFlow);
            contentFlow.Dispose();
            Panel canvas = new Panel { AutoScroll = false, AutoSize = false,
                BackColor = Theme.Background, Margin = Padding.Empty,
                Anchor = AnchorStyles.Top | AnchorStyles.Left };
            header.Dock = DockStyle.None;
            header.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            canvas.Controls.Add(header);
            UiHelper.Pill(connectionState, "Not tested", PillKind.Neutral);

            UiHelper.StyleEditor(backupPath);
            UiHelper.StyleEditor(restorePath);
            Panel connection = MaintenanceStack(
                connectionState,
                serverLabel,
                databaseLabel,
                versionLabel,
                UiFactory.Button("Test Connection", ButtonKind.Secondary, delegate
                {
                    TestConnection(true);
                }));

            Panel backup = MaintenanceStack(
                UiFactory.Label("Backup folder", true),
                backupPath,
                UiFactory.Button("Browse", ButtonKind.Secondary, delegate
                {
                    BrowseBackupFolder();
                }),
                progress,
                UiFactory.Button("Create Backup (.bak)", ButtonKind.Primary, delegate
                {
                    CreateBackup();
                }));

            Panel restore = MaintenanceStack(
                UiFactory.Label("Backup file", true),
                restorePath,
                UiFactory.Button("Browse", ButtonKind.Secondary, delegate
                {
                    BrowseRestoreFile();
                }),
                UiFactory.Label("Restoring replaces all current data. Create and verify a backup first.", true, Theme.DangerText),
                UiFactory.Button("Restore", ButtonKind.Danger, delegate
                {
                    RestoreBackup();
                }));

            Panel cards = new Panel { Height = 310, Margin = new Padding(0, 0, 0, 16),
                BackColor = Theme.Background, AutoScroll = false };
            Control[] boxes = { UiFactory.Card("Connection Status", connection, 290),
                UiFactory.Card("Backup", backup, 290), UiFactory.Card("Restore", restore, 290) };
            Panel[] contents = { connection, backup, restore };
            // Process each box.
            foreach (Control box in boxes)
            {
                box.Dock = DockStyle.None;
                box.Margin = Padding.Empty;
                cards.Controls.Add(box);
            }

            // Keep three columns on wide windows; on smaller windows use two
            // columns with a full-width last card, or a single vertical column.
            // Reuse the original controls and handlers at every size.
            bool arranging = false;
            Action arrange = delegate
            {
                if (arranging || cards.ClientSize.Width <= 0)
                    return;
                arranging = true;
                cards.SuspendLayout();
                // Run the operation and handle any error.
                try
                {
                    int gap = LogicalPixels(16);
                    int minWidth = LogicalPixels(315);
                    int width = cards.ClientSize.Width;
                    int columns = width >= 3 * minWidth + 2 * gap ? 3 :
                    width >= 2 * minWidth + gap ? 2 : 1;
                    int y = 0;
                    // Process the items in order.
                    for (int first = 0; first < boxes.Length; first += columns)
                    {
                        int count = Math.Min(columns, boxes.Length - first);
                        int total = Math.Max(count, width - (count - 1) * gap);
                        int rowHeight = 0;
                        int x = 0;
                        // Process the items in order.
                        for (int offset = 0; offset < count; offset++)
                        {
                            int i = first + offset;
                            int w = total / count + (offset < total % count ? 1 : 0);
                            Control box = boxes[i];
                            box.Width = w;
                            int inner = Math.Max(1, w - box.Padding.Horizontal);
                            int contentHeight = FitMaintenanceContent(contents[i], inner);
                            int titleHeight = 0;
                            // Process each child.
                            foreach (Control child in box.Controls)
                                if (child != contents[i])
                                    titleHeight += child.Height;
                            rowHeight = Math.Max(rowHeight, box.Padding.Vertical + titleHeight + contentHeight + LogicalPixels(6));
                        }
                        // Process the items in order.
                        for (int offset = 0; offset < count; offset++)
                        {
                            int i = first + offset;
                            int w = total / count + (offset < total % count ? 1 : 0);
                            boxes[i].SetBounds(x, y, w, rowHeight);
                            x += w + gap;
                        }
                        y += rowHeight + gap;
                    }
                    int targetHeight = Math.Max(1, y - gap);
                    if (cards.Height != targetHeight)
                        cards.Height = targetHeight;
                }
                // Clean up after the operation.
                finally
                {
                    cards.ResumeLayout(true);
                    arranging = false;
                }
            };

            history.ReadOnly = true;
            history.AllowUserToAddRows = false;
            history.AllowUserToDeleteRows = false;
            history.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            history.ScrollBars = ScrollBars.Vertical;
            history.AllowUserToResizeColumns = false;
            history.ShowCellToolTips = true;
            history.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            history.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            history.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            history.Columns[0].FillWeight = 100F;
            history.Columns[1].FillWeight = 135F;
            history.Columns[2].FillWeight = 55F;
            history.Columns[3].FillWeight = 180F;
            history.Columns[4].FillWeight = 85F;
            history.MultiSelect = false;
            history.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // Process each column.
            foreach (DataGridViewColumn column in history.Columns)
                column.MinimumWidth = LogicalPixels(36);
            deleteBackupButton = UiFactory.Button("Delete Selected", ButtonKind.Danger, delegate
            {
                DeleteSelectedBackup();
            });
            deleteBackupButton.Enabled = false;

            FlowLayoutPanel backupActions = UiFactory.Row(
                UiFactory.Button("Open Folder", ButtonKind.Secondary, delegate { OpenBackupFolder(); }),
                UiFactory.Button("Refresh", ButtonKind.Secondary, delegate { RefreshHistory(true); }),
                deleteBackupButton);
            history.SelectionChanged += delegate { UpdateDeleteButton(); };
            backupPath.TextChanged += delegate
            {
                // Do not let a selection from another folder remain actionable.
                listedFolder = null;
                history.Rows.Clear();
                UpdateDeleteButton();
            };
            Control historyCard = UiFactory.Card("Local Backup Files",
                UiFactory.GridStack(backupActions, history), 300);
            // Process each section.
            foreach (Control section in new[] { cards, historyCard })
            {
                section.Dock = DockStyle.None;
                section.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                canvas.Controls.Add(section);
            }

            // Avoid the shared FlowLayoutPanel's preferred-size feedback loop.
            // Reserve a scrollbar gutter even before vertical overflow appears.
            // Each card row ends at the same right edge, and the grid fills its card.
            bool layingOutPage = false;
            Action layoutPage = delegate
            {
                if (layingOutPage || IsDisposed || bodyPanel.ClientSize.Width <= 0 ||
                    bodyPanel.ClientSize.Height <= 0)
                    return;
                layingOutPage = true;
                bodyPanel.SuspendLayout();
                canvas.SuspendLayout();
                // Run the operation and handle any error.
                try
                {
                    int viewportWidth = bodyPanel.ClientSize.Width;
                    int viewportHeight = bodyPanel.ClientSize.Height;
                    int gutter = bodyPanel.VerticalScroll.Visible ? 0 :
                    SystemInformation.VerticalScrollBarWidth;
                    int width = Math.Max(1, viewportWidth - gutter - 1);
                    int inset = Math.Min(LogicalPixels(24), Math.Max(0, (width - 1) / 4));
                    int gap = LogicalPixels(16);
                    int innerWidth = Math.Max(1, width - 2 * inset);

                    header.SetBounds(inset, inset, innerWidth, header.Height);
                    cards.SetBounds(inset, header.Bottom + gap, innerWidth, cards.Height);
                    arrange();
                    int historyTop = cards.Bottom + gap;
                    int historyHeight = Math.Max(LogicalPixels(300),
                        viewportHeight - historyTop - inset);
                    historyCard.SetBounds(inset, historyTop, innerWidth, historyHeight);
                    int height = historyCard.Bottom + inset;
                    // Set size without resetting the user's current vertical scroll offset.
                    canvas.Size = new Size(width, height);
                    bodyPanel.AutoScrollMinSize = new Size(0, height);
                }
                // Clean up after the operation.
                finally
                {
                    canvas.ResumeLayout(true);
                    bodyPanel.ResumeLayout(true);
                    layingOutPage = false;
                }
            };

            bodyPanel.Controls.Add(canvas);
            // Handle the body panel client size changed event.
            bodyPanel.ClientSizeChanged += delegate
            {
                layoutPage();
            };
            // Handle the visible changed event.
            VisibleChanged += delegate
            {
                layoutPage();
            };
            // Process each content.
            foreach (Panel content in contents)
                // Process each child.
                foreach (Control child in content.Controls)
                    if (child is Label)
                        // Handle the child text changed event.
                        child.TextChanged += delegate
                        {
                            layoutPage();
                        };
            // Handle the load event.
            Load += delegate
            {
                layoutPage();
                TestConnection(false);
                RefreshHistory();
                layoutPage();
            };
            layoutPage();
        }

        // This page is responsive even below the shared 760-pixel content minimum.
        protected override int MinimumContentWidth
        {
            get
            {
                return 1;
            }
        }

        // Handle logical pixels.
        private int LogicalPixels(int value)
        {
            return Math.Max(1, (int)Math.Round(value * DeviceDpi / 96.0));
        }

        // Handle maintenance stack.
        private static Panel MaintenanceStack(params Control[] controls)
        {
            Panel panel = new Panel { AutoScroll = false, BackColor = Theme.Surface,
                Margin = Padding.Empty };
            // Process each control.
            foreach (Control control in controls)
            {
                control.Dock = DockStyle.None;
                control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                if (control is Button)
                    control.AutoSize = false;
                panel.Controls.Add(control);
            }
            return panel;
        }

        // Handle fit maintenance content.
        private int FitMaintenanceContent(Panel panel, int width)
        {
            int y = LogicalPixels(8);
            int gap = LogicalPixels(8);
            // Process each child.
            foreach (Control child in panel.Controls)
            {
                int height;
                int childWidth = width;
                Label label = child as Label;
                if (label != null)
                {
                    label.UseMnemonic = false;
                    if (label == connectionState)
                    {
                        label.MaximumSize = new Size(width, 0);
                        childWidth = Math.Min(width, label.PreferredSize.Width);
                        height = label.PreferredSize.Height;
                    }
                    else
                    {
                        label.AutoSize = false;
                        Size measured = TextRenderer.MeasureText(
                            string.IsNullOrEmpty(label.Text) ? " " : label.Text,
                            label.Font, new Size(width, 100000),
                            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl);
                        height = Math.Max(label.Font.Height, measured.Height) + LogicalPixels(3);
                    }
                }
                else if (child is Button)
                {
                    height = Math.Max(LogicalPixels(34), child.PreferredSize.Height);
                }
                else if (child is TextBox)
                {
                    height = Math.Max(LogicalPixels(28), ((TextBox)child).PreferredHeight);
                }
                else
                {
                    height = Math.Max(LogicalPixels(18), child.Height);
                }
                child.SetBounds(0, y, Math.Max(1, childWidth), height);
                y += child.Height + gap;
            }
            return y;
        }

        // Test connection.
        private void TestConnection(bool showSuccess)
        {
            // Run the operation and handle any error.
            try
            {
                DatabaseConnectionInfo info = AppServices.DatabaseMaintenance.TestConnection();
                UiHelper.Pill(connectionState, "Connected", PillKind.Success);
                serverLabel.Text = "Server: " + info.Server;
                databaseLabel.Text = "Database: " + info.Database;
                versionLabel.Text = "SQL Server " + info.Version;
                if (showSuccess)
                    ShowInfo("Database connection verified successfully.");
            }
            // Handle the error.
            catch (Exception ex)
            {
                UiHelper.Pill(connectionState, "Unavailable", PillKind.Danger);
                serverLabel.Text = "Server: Connection failed";
                databaseLabel.Text = "Database: Not available";
                versionLabel.Text = ex.Message;
                if (showSuccess)
                    ShowError("Unable to connect to the database.\n\n" + ex.Message);
            }
        }

        // Handle browse backup folder.
        private void BrowseBackupFolder()
        {
            // Use the dialog.
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
                // Continue after confirmation.
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    backupPath.Text = dialog.SelectedPath;
                    RefreshHistory(true);
                }
        }

        // Handle browse restore file.
        private void BrowseRestoreFile()
        {
            // Use the dialog.
            using (OpenFileDialog dialog = new OpenFileDialog { Filter = "SQL backup (*.bak)|*.bak", CheckFileExists = true })
                // Continue after confirmation.
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    restorePath.Text = dialog.FileName;
        }

        // Create backup.
        private void CreateBackup()
        {
            RunMaintenance(delegate
            {
                try
                {
                    string path = AppServices.DatabaseMaintenance.CreateBackup(backupPath.Text.Trim());
                    string message = AppServices.DatabaseMaintenance.GetLocalBackupDatabaseName() != null
                        ? "Backup created and verified by SQL Server."
                        : "Backup created by SQL Server.";
                    RefreshHistory();
                    ShowInfo(message + "\n\n" + path);
                }
                catch
                {
                    RefreshHistory();
                    throw;
                }
            });
        }

        // Restore backup.
        private void RestoreBackup()
        {
            if (!Confirm("Restore the selected backup? All current database data will be replaced and active sessions will be disconnected."))
                return;
            RunMaintenance(delegate
            {
                AppServices.DatabaseMaintenance.RestoreBackup(restorePath.Text.Trim());
                TestConnection(false);
                ShowInfo("Database restored successfully.");
            });
        }

        // Run maintenance.
        private void RunMaintenance(Action action)
        {
            // Run the operation and handle any error.
            try
            {
                UseWaitCursor = true;
                progress.Style = ProgressBarStyle.Marquee;
                action();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Database maintenance could not be completed.\n\n" + ex.Message +
                    "\n\nRemote SQL hosts may restrict BACKUP and RESTORE permissions or server file paths.");
            }
            // Clean up after the operation.
            finally
            {
                progress.Style = ProgressBarStyle.Blocks;
                UseWaitCursor = false;
            }
        }

        // Allow only a signed-in administrator to delete an older managed file.
        private bool CanDeleteSelected()
        {
            return AppSession.Instance.UserId > 0 && AppSession.Instance.Role == UserRole.Admin &&
                !string.IsNullOrEmpty(listedFolder) && history.SelectedRows.Count == 1 &&
                history.SelectedRows[0].Tag is FileInfo &&
                string.Equals(Convert.ToString(history.SelectedRows[0].Cells[4].Value), "Older", StringComparison.Ordinal);
        }

        private void UpdateDeleteButton()
        {
            deleteBackupButton.Enabled = CanDeleteSelected();
        }

        private void OpenBackupFolder()
        {
            try
            {
                string folder = backupPath.Text.Trim();
                if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
                    throw new DirectoryNotFoundException("Select an existing backup folder.");
                Process.Start(new ProcessStartInfo(Path.GetFullPath(folder)) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ShowError("Unable to open the backup folder.\n\n" + ex.Message);
            }
        }

        private void DeleteSelectedBackup()
        {
            if (!CanDeleteSelected())
                return;

            FileInfo selected = (FileInfo)history.SelectedRows[0].Tag;
            string folder = listedFolder;
            try
            {
                long length = selected.Length;
                DateTime lastWriteUtc = selected.LastWriteTimeUtc;
                if (MessageBox.Show(this,
                    "Permanently delete this backup file?\n\n" + selected.FullName +
                    "\n\nThe newest backup will be retained and verified before this file is removed. " +
                    "This action cannot be undone.",
                    "Delete Backup", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    return;

                if (!CanDeleteSelected() || !string.Equals(folder, listedFolder, StringComparison.OrdinalIgnoreCase) ||
                    !ReferenceEquals(selected, history.SelectedRows[0].Tag))
                    return;
                UseWaitCursor = true;
                AppServices.DatabaseMaintenance.DeleteLocalBackup(folder, selected.Name, length, lastWriteUtc);
                if (string.Equals(restorePath.Text.Trim(), selected.FullName, StringComparison.OrdinalIgnoreCase))
                    restorePath.Clear();
                RefreshHistory();
                ShowInfo("Backup deleted successfully.\n\n" + selected.Name);
            }
            catch (Exception ex)
            {
                RefreshHistory();
                ShowError("Backup could not be deleted.\n\n" + ex.Message);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        // List the currently selected folder; protect the newest managed backup.
        private void RefreshHistory(bool showErrors = false)
        {
            listedFolder = null;
            history.Rows.Clear();
            try
            {
                string folder = backupPath.Text.Trim();
                if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
                {
                    if (showErrors)
                        ShowError("Select an existing backup folder.");
                    return;
                }
                folder = Path.GetFullPath(folder);
                string database = AppServices.DatabaseMaintenance.GetLocalBackupDatabaseName();
                FileInfo[] files = new DirectoryInfo(folder).GetFiles("*.bak")
                    .Where(file => file.Extension.Equals(".bak", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(file => file.LastWriteTimeUtc)
                    .ThenByDescending(file => file.Name, StringComparer.OrdinalIgnoreCase).ToArray();
                FileInfo latest = files.FirstOrDefault(file => DatabaseMaintenanceManager.IsManagedBackup(file, database));
                foreach (FileInfo file in files.Take(50))
                {
                    bool managed = DatabaseMaintenanceManager.IsManagedBackup(file, database);
                    string status = !managed ? "Read-only" :
                        ReferenceEquals(file, latest) ? "Latest (protected)" : "Older";
                    int row = history.Rows.Add(file.LastWriteTime.ToString("MMM dd, yyyy h:mm tt"), file.Name,
                        (file.Length / 1024d / 1024d).ToString("0.0") + " MB", file.DirectoryName, status);
                    history.Rows[row].Tag = file;
                    history.Rows[row].Cells[1].ToolTipText = file.Name;
                    history.Rows[row].Cells[3].ToolTipText = file.DirectoryName;
                    history.Rows[row].Cells[4].ToolTipText = status == "Latest (protected)"
                        ? "Create a newer backup before removing this recovery copy."
                        : status == "Read-only" ? "Not a managed LocalDB backup for the current database."
                        : "The retained newest backup must pass SQL Server verification before deletion.";
                }
                listedFolder = folder;
            }
            catch (Exception ex)
            {
                history.Rows.Clear();
                if (showErrors)
                    ShowError("Unable to read local backup files.\n\n" + ex.Message);
            }
            finally
            {
                history.ClearSelection();
                UpdateDeleteButton();
            }
        }
    }
}

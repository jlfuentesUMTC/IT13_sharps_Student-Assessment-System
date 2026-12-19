using System;
using System.Drawing;
using System.Windows.Forms;
using App.BLL.Managers;
using App.Models.Users;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the user edit dialog.
    public class UserEditDialog : BaseForm
    {
        // Keep the controls and form state.
        private readonly TextBox username = UiFactory.TextBox("", 310);
        private readonly TextBox last = UiFactory.TextBox("", 310);
        private readonly TextBox first = UiFactory.TextBox("", 310);
        private readonly TextBox middle = UiFactory.TextBox("", 90);
        private readonly Label legacy = UiFactory.Label("", false, Theme.Muted);
        private readonly TextBox password = UiFactory.TextBox("", 310);
        private readonly ComboBox role = UiFactory.Combo("Admin", "Teacher", "Student");
        private readonly Label identifierLabel = UiFactory.Label("Username", true);
        private readonly Label identifierHint = UiFactory.Label("", false, Theme.Muted);
        private readonly CheckBox showPassword = new CheckBox { Text = "Show password", AutoSize = true };
        private readonly CheckBox active = new CheckBox { Text = "Active account", Checked = true, AutoSize = true };
        private readonly Label error = UiFactory.Label("", true, Theme.DangerText);
        private readonly int userId;

        public User Edited { get; private set; }
        public string NewPassword
        {
            get
            {
                return password.Text;
            }
        }

        // Set up the user edit.
        public UserEditDialog(User user)
        {
            userId = user == null ? 0 : user.UserId;
            Text = user == null ? "Add User" : "Edit User";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(585, 480);
            MinimumSize = new Size(500, 420);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            MinimizeBox = false;
            password.UseSystemPasswordChar = true;
            password.AccessibleName = user == null ? "Password" : "New password";
            // Handle the show password checked changed event.
            showPassword.CheckedChanged += delegate
            {
                password.UseSystemPasswordChar = !showPassword.Checked;
            };
            last.MaxLength = 50;
            first.MaxLength = 50;
            middle.MaxLength = 1;
            middle.CharacterCasing = CharacterCasing.Upper;
            username.MaxLength = 50;
            bool reservedStudentId = user != null && user.RoleName == "Student" &&
                System.Text.RegularExpressions.Regex.IsMatch(user.Username ?? "", @"^[0-9]{4}-([0-9]{5}|[0-9]{10})$");
            username.ReadOnly = userId == 0 || reservedStudentId;
            username.TabStop = !username.ReadOnly;
            if (reservedStudentId)
                identifierLabel.Text = "ID Number";

            Panel scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20),
                BackColor = Theme.Surface };
            TableLayoutPanel fields = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, RowCount = 0,
                GrowStyle = TableLayoutPanelGrowStyle.AddRows, Margin = Padding.Empty, BackColor = Theme.Surface };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            AddField(fields, UiFactory.Label("Role", true), role);
            AddField(fields, UiFactory.Label("Last Name", true), last);
            AddField(fields, UiFactory.Label("First Name", true), first);
            AddField(fields, UiFactory.Label("Middle Initial (optional)", true), middle);
            AddFullRow(fields, legacy);
            AddField(fields, identifierLabel, username);
            AddFullRow(fields, identifierHint);
            AddField(fields, UiFactory.Label(user == null ? "Password" : "New password (optional)", true), password);
            AddFullRow(fields, showPassword);
            AddFullRow(fields, active);
            AddFullRow(fields, error);

            FlowLayoutPanel actions = UiFactory.Row(
                UiFactory.Button("Cancel", ButtonKind.Secondary, delegate
                {
                    DialogResult = DialogResult.Cancel;
                }),
                UiFactory.Button("Save", ButtonKind.Primary, delegate
                {
                    Accept();
                }));
            actions.Dock = DockStyle.Bottom;
            actions.AutoSize = true;
            actions.Padding = new Padding(20, 10, 12, 12);
            actions.FlowDirection = FlowDirection.RightToLeft;
            actions.BackColor = Theme.Background;
            scroll.Controls.Add(fields);
            Controls.Add(scroll);
            Controls.Add(actions);
            // Handle the scroll client size changed event.
            scroll.ClientSizeChanged += delegate
            {
                int width = Math.Max(1, scroll.ClientSize.Width - scroll.Padding.Horizontal - 4);
                legacy.MaximumSize = identifierHint.MaximumSize = error.MaximumSize = new Size(width, 0);
            };
            legacy.MaximumSize = identifierHint.MaximumSize = error.MaximumSize = new Size(520, 0);
            if (user != null)
            {
                username.Text = user.Username;
                last.Text = user.LastName ?? "";
                first.Text = user.FirstName ?? "";
                middle.Text = user.MiddleInitial ?? "";
                // Check for missing input.
                if (string.IsNullOrWhiteSpace(last.Text) || string.IsNullOrWhiteSpace(first.Text))
                    legacy.Text = "Existing name: " + user.FullName + ". Please confirm its components.";
                role.SelectedItem = user.RoleName;
                active.Checked = user.IsActive;
                // Check for missing input.
                if (user.RoleName == "Student" && !string.IsNullOrWhiteSpace(user.StudentNumber))
                    identifierHint.Text = "Student sign-in ID: " + user.StudentNumber;
                else if (reservedStudentId)
                    identifierHint.Text = "Reserved ID. Link this account in Student Information before sign-in.";
            }
            legacy.Visible = !string.IsNullOrEmpty(legacy.Text);
            // Handle the role selected index changed event.
            role.SelectedIndexChanged += delegate
            {
                RefreshIdentifier();
            };
            // Handle the first text changed event.
            first.TextChanged += delegate
            {
                RefreshIdentifier();
            };
            // Handle the last text changed event.
            last.TextChanged += delegate
            {
                RefreshIdentifier();
            };
            RefreshIdentifier();
        }

        // Add field.
        private static void AddField(TableLayoutPanel table, Label label, Control editor)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            label.Anchor = AnchorStyles.Left;
            label.Margin = new Padding(0, 6, 8, 8);
            label.MaximumSize = new Size(175, 0);
            UiHelper.StyleEditor(editor);
            editor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            editor.Margin = new Padding(0, 6, 0, 8);
            table.Controls.Add(label, 0, row);
            table.Controls.Add(editor, 1, row);
        }

        // Add full row.
        private static void AddFullRow(TableLayoutPanel table, Control control)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            control.Anchor = AnchorStyles.Left;
            control.Margin = new Padding(0, 2, 0, 6);
            table.Controls.Add(control, 0, row);
            table.SetColumnSpan(control, 2);
        }

        // Refresh IDentifier.
        private void RefreshIdentifier()
        {
            // Edit mode preserves the original account credentials. Auto-generation
            // applies only to newly-created users.
            if (userId != 0)
            {
                identifierHint.Visible = !string.IsNullOrEmpty(identifierHint.Text);
                return;
            }
            bool student = Convert.ToString(role.SelectedItem) == "Student";
            identifierLabel.Text = student ? "ID Number" : "Username";
            username.AccessibleName = identifierLabel.Text;
            identifierHint.Visible = true;
            if (student)
            {
                username.Text = DateTime.UtcNow.AddHours(8).Year.ToString() + "-#####";
                identifierHint.Text = "Next available five-digit ID assigned upon saving. Link the account in Student Information.";
            }
            else
            {
                // Run the operation and handle any error.
                try
                {
                    username.Text = UserManager.StaffUsername(first.Text, last.Text);
                }
                // Handle the error.
                catch (InvalidOperationException)
                {
                    username.Clear();
                }
                identifierHint.Text = "Automatically generated from first and last name. Duplicate names get a numeric suffix.";
            }
        }

        // Accept the data.
        private void Accept()
        {
            error.Text = "";
            // Run the operation and handle any error.
            try
            {
                // Check for missing input.
                if (userId != 0 && string.IsNullOrWhiteSpace(username.Text))
                    throw new InvalidOperationException("Username is required.");
                string display = PersonName.Format(first.Text, last.Text, middle.Text);
                // Check for missing input.
                if (userId == 0 && string.IsNullOrWhiteSpace(password.Text))
                    throw new InvalidOperationException("Password is required for a new user.");
                string selectedRole = Convert.ToString(role.SelectedItem);
                Edited = UserFactory.Create(selectedRole);
                Edited.UserId = userId;
                Edited.Username = userId != 0 ? username.Text.Trim() : selectedRole == "Student"
                    ? string.Empty : UserManager.StaffUsername(first.Text, last.Text);
                Edited.LastName = last.Text.Trim();
                Edited.FirstName = first.Text.Trim();
                Edited.MiddleInitial = PersonName.NormalizeInitial(middle.Text);
                Edited.FullName = display;
                Edited.IsActive = active.Checked;
                DialogResult = DialogResult.OK;
            }
            // Handle the error.
            catch (InvalidOperationException ex)
            {
                error.Text = ex.Message;
            }
        }
    }
}

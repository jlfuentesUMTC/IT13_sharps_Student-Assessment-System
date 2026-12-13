using System;
using System.Windows.Forms;
using App.Models.Users;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class UserEditDialog : BaseForm
    {
        private readonly TextBox username = UiFactory.TextBox("", 280);
        private readonly TextBox fullName = UiFactory.TextBox("", 280);
        private readonly TextBox password = UiFactory.TextBox("", 280);
        private readonly ComboBox role = UiFactory.Combo("Admin", "Teacher", "Student");
        private readonly CheckBox active = new CheckBox { Text = "Active account", Checked = true, AutoSize = true };
        private readonly Label error = UiFactory.Label("", true, Theme.DangerText);
        private readonly int userId;

        public User Edited { get; private set; }
        public string NewPassword { get { return password.Text; } }

        public UserEditDialog(User user)
        {
            Text = user == null ? "Add User" : "Edit User";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new System.Drawing.Size(400, 430);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            password.UseSystemPasswordChar = true;
            Controls.Add(UiFactory.Stack(UiFactory.Field("Username", username), UiFactory.Field("Full name", fullName),
                UiFactory.Field(user == null ? "Password" : "New password (optional)", password),
                UiFactory.Field("Role", role), active, error,
                UiFactory.Row(UiFactory.Button("Cancel", ButtonKind.Secondary, delegate { DialogResult = DialogResult.Cancel; }),
                    UiFactory.Button("Save", ButtonKind.Primary, delegate { Accept(); }))));
            Controls[0].Dock = DockStyle.Fill; Controls[0].Padding = new Padding(24);
            if (user != null)
            {
                userId = user.UserId; username.Text = user.Username; fullName.Text = user.FullName;
                role.SelectedItem = user.RoleName; active.Checked = user.IsActive;
            }
        }

        private void Accept()
        {
            error.Text = "";
            if (string.IsNullOrWhiteSpace(username.Text) || string.IsNullOrWhiteSpace(fullName.Text))
            { error.Text = "Username and full name are required."; return; }
            if (userId == 0 && string.IsNullOrWhiteSpace(password.Text))
            { error.Text = "Password is required for a new user."; return; }
            Edited = UserFactory.Create(Convert.ToString(role.SelectedItem));
            Edited.UserId = userId; Edited.Username = username.Text.Trim(); Edited.FullName = fullName.Text.Trim(); Edited.IsActive = active.Checked;
            DialogResult = DialogResult.OK;
        }
    }
}

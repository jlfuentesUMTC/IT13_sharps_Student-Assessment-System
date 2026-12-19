using System;
using System.Drawing;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the change password screen.
    public class ChangePasswordForm : BaseForm
    {
        // Set up the change password.
        public ChangePasswordForm()
        {
            Text = "Change Password";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(420, 380);
            TextBox current = UiFactory.TextBox();
            current.UseSystemPasswordChar = true;
            TextBox next = UiFactory.TextBox();
            next.UseSystemPasswordChar = true;
            TextBox confirm = UiFactory.TextBox();
            confirm.UseSystemPasswordChar = true;
            Label error = UiFactory.Label(string.Empty, true, Theme.DangerText);
            Button cancel = UiFactory.Button("Cancel", ButtonKind.Secondary, delegate
            {
                Close();
            });
            Button save = UiFactory.Button("Save Password", ButtonKind.Primary, delegate
            {
                error.Text = string.Empty;
                if (next.Text.Length < 8)
                    error.Text = "New password must be at least 8 characters.";
                else if (next.Text != confirm.Text)
                    error.Text = "New password and confirmation do not match.";
                else
                {
                    // Run the operation and handle any error.
                    try
                    {
                        AppServices.Users.ChangePassword(
                            AppSession.Instance.UserId,
                            AppSession.Instance.Username,
                            current.Text,
                            next.Text);
                        ShowInfo("Password changed successfully.");
                        Close();
                    }
                    // Handle the error.
                    catch (System.Exception ex)
                    {
                        error.Text = ex.Message;
                    }
                }
            });
            FlowLayoutPanel stack = UiFactory.Stack(UiFactory.Label("Change Password", true),
                UiFactory.Label("Use at least 8 characters for your new password.", false, Theme.Muted),
                UiFactory.Field("Current password", current), UiFactory.Field("New password", next),
                UiFactory.Field("Confirm new password", confirm), error, UiFactory.Row(cancel, save));
            stack.Padding = new Padding(28);
            stack.Dock = DockStyle.Fill;
            Controls.Add(stack);
        }
    }
}

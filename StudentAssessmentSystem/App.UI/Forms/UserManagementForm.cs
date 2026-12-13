using System;
using System.Collections.Generic;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Users;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class UserManagementForm : PageForm
    {
        private readonly DataGridView users = UiFactory.Grid(new[] { "Username", "Full Name", "Role", "Status", "Last Login" });
        private List<User> records = new List<User>();
        public UserManagementForm()
        {
            SetHeader("User Accounts", "Manage Admin, Teacher, and Student login accounts for UM Tagum College.");
            Control list = UiFactory.Stack(UiFactory.Row(
                UiFactory.Button("Add User", ButtonKind.Primary, delegate { EditUser(null); }),
                UiFactory.Button("Edit", ButtonKind.Secondary, delegate { EditSelected(); }),
                UiFactory.Button("Deactivate", ButtonKind.Danger, delegate { DeactivateSelected(); })), users);
            AddBody(UiFactory.Card("Users", list, 500));
            users.CellDoubleClick += delegate { EditSelected(); };
            Load += delegate { LoadUsers(); };
        }

        private void LoadUsers()
        {
            try
            {
                records = AppServices.Users.GetAll(); users.Rows.Clear();
                foreach (User user in records)
                {
                    int row = users.Rows.Add(user.Username, user.FullName, user.RoleName,
                        user.IsActive ? "Active" : "Inactive", user.LastLogin.HasValue ? user.LastLogin.Value.ToString("g") : "Never");
                    users.Rows[row].Tag = user.UserId;
                }
            }
            catch (Exception ex) { ShowError("Unable to load users.\n\n" + ex.Message); }
        }

        private User SelectedUser()
        {
            if (users.CurrentRow == null || users.CurrentRow.Tag == null) return null;
            return records.Find(u => u.UserId == Convert.ToInt32(users.CurrentRow.Tag));
        }

        private void EditSelected() { User user = SelectedUser(); if (user == null) { ShowError("Select a user."); return; } EditUser(user); }
        private void EditUser(User user)
        {
            using (var dialog = new UserEditDialog(user))
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    try { AppServices.Users.Save(dialog.Edited, dialog.NewPassword); ShowInfo("User saved."); LoadUsers(); }
                    catch (Exception ex) { ShowError("Unable to save user.\n\n" + ex.Message); }
        }

        private void DeactivateSelected()
        {
            User user = SelectedUser(); if (user == null) { ShowError("Select a user."); return; }
            if (!Confirm("Deactivate " + user.Username + "?")) return;
            try { AppServices.Users.Deactivate(user.UserId); ShowInfo("User deactivated."); LoadUsers(); }
            catch (Exception ex) { ShowError("Unable to deactivate user.\n\n" + ex.Message); }
        }
    }
}

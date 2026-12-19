using System;
using System.Collections.Generic;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Users;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the user management screen.
    public class UserManagementForm : PageForm
    {
        // Keep the controls and form state.
        private readonly DataGridView users = UiFactory.Grid(new[] { "Username / ID Number", "Full Name", "Role", "Status", "Last Login" });
        private readonly TextBox search = UiFactory.TextBox("", 220);
        private readonly ComboBox roleFilter = UiFactory.Combo("All roles", "Admin", "Teacher", "Student");
        private readonly ComboBox statusFilter = UiFactory.Combo("All statuses", "Active", "Inactive");
        private List<User> records = new List<User>();

        // Set up the user management.
        public UserManagementForm()
        {
            users.Columns[0].FillWeight = 130F;
            users.Columns[1].FillWeight = 145F;
            users.Columns[2].FillWeight = 80F;
            users.Columns[3].FillWeight = 75F;
            users.Columns[4].FillWeight = 125F;
            search.AccessibleName = "Search users by name, username or student ID";
            roleFilter.AccessibleName = "Filter by role";
            statusFilter.AccessibleName = "Filter by status";
            roleFilter.Width = 125;
            statusFilter.Width = 125;
            SetHeader("User Accounts", "Manage Admin, Teacher, and Student login accounts for UM Tagum College.");
            Control list = UiFactory.GridStack(
                UiFactory.Row(UiFactory.Label("Search"), search, UiFactory.Label("Role"), roleFilter,
                UiFactory.Label("Status"), statusFilter,
                UiFactory.Button("Clear", ButtonKind.Secondary, delegate
                {
                    search.Clear();
                    roleFilter.SelectedIndex = 0;
                    statusFilter.SelectedIndex = 0;
                })),
                UiFactory.Row(
                UiFactory.Button("Add User", ButtonKind.Primary, delegate
                {
                    EditUser(null);
                }),
                UiFactory.Button("Edit", ButtonKind.Secondary, delegate
                {
                    EditSelected();
                }),
                UiFactory.Button("Deactivate", ButtonKind.Danger, delegate
                {
                    DeactivateSelected();
                })), users);
            AddBody(UiFactory.Card("Users", list, 500));
            // Handle the search text changed event.
            search.TextChanged += delegate
            {
                FillGrid();
            };
            // Handle the role filter selected index changed event.
            roleFilter.SelectedIndexChanged += delegate
            {
                FillGrid();
            };
            // Handle the status filter selected index changed event.
            statusFilter.SelectedIndexChanged += delegate
            {
                FillGrid();
            };
            // Handle the users cell double click event.
            users.CellDoubleClick += delegate
            {
                EditSelected();
            };
            // Handle the load event.
            Load += delegate
            {
                LoadUsers();
            };
        }

        // Load users.
        private void LoadUsers()
        {
            // Run the operation and handle any error.
            try
            {
                records = AppServices.Users.GetAll();
                FillGrid();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to load users.\n\n" + ex.Message);
            }
        }

        // Handle matches.
        private static bool Matches(string text, string query)
        {
            return (text ?? string.Empty).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // Fill the table with matching records.
        private void FillGrid()
        {
            string query = search.Text.Trim();
            string selectedRole = Convert.ToString(roleFilter.SelectedItem);
            string selectedStatus = Convert.ToString(statusFilter.SelectedItem);
            User previous = SelectedUser();
            users.Rows.Clear();
            // Process each user.
            foreach (User user in records)
            {
                // Check the user role.
                if (roleFilter.SelectedIndex > 0 && user.RoleName != selectedRole)
                    continue;
                string status = user.IsActive ? "Active" : "Inactive";
                if (statusFilter.SelectedIndex > 0 && status != selectedStatus)
                    continue;
                if (!Matches(user.Username, query) && !Matches(user.FullName, query) &&
                    !Matches(user.StudentNumber, query))
                    continue;
                string identifier = user.RoleName == "Student" && !string.IsNullOrWhiteSpace(user.StudentNumber)
                    ? user.StudentNumber : user.Username;
                int row = users.Rows.Add(identifier, user.FullName, user.RoleName, status,
                    user.LastLogin.HasValue ? user.LastLogin.Value.ToString("g") : "Never");
                users.Rows[row].Tag = user.UserId;
                if (previous != null && previous.UserId == user.UserId)
                    users.CurrentCell = users.Rows[row].Cells[0];
            }
        }

        // Handle selected user.
        private User SelectedUser()
        {
            if (users.CurrentRow == null || users.CurrentRow.Tag == null)
                return null;
            return records.Find(u => u.UserId == Convert.ToInt32(users.CurrentRow.Tag));
        }

        // Edit the selected record.
        private void EditSelected()
        {
            User user = SelectedUser();
            // Handle a missing user.
            if (user == null)
            {
                ShowError("Select a user.");
                return;
            }
            EditUser(user);
        }

        // Edit user.
        private void EditUser(User user)
        {
            // Use the dialog.
            using (var dialog = new UserEditDialog(user))
                // Continue after confirmation.
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    // Run the operation and handle any error.
                    try
                    {
                        AppServices.Users.Save(dialog.Edited, dialog.NewPassword);
                        string message = "User saved.";
                        // Handle a missing user.
                        if (user == null)
                            message += dialog.Edited.RoleName == "Student"
                            ? "\nID Number: " + dialog.Edited.Username +
                            "\nLink this account in Student Information before student sign-in."
                            : "\nUsername: " + dialog.Edited.Username;
                        ShowInfo(message);
                        LoadUsers();
                    }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to save user.\n\n" + ex.Message);
            }
        }

        // Deactivate selected.
        private void DeactivateSelected()
        {
            User user = SelectedUser();
            // Handle a missing user.
            if (user == null)
            {
                ShowError("Select a user.");
                return;
            }
            if (!Confirm("Deactivate " + user.Username + "?"))
                return;
            // Run the operation and handle any error.
            try
            {
                AppServices.Users.Deactivate(user.UserId);
                ShowInfo("User deactivated.");
                LoadUsers();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to deactivate user.\n\n" + ex.Message);
            }
        }
    }
}

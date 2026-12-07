using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class UserManagementForm : PageForm
    {
        public UserManagementForm()
        {
            SetHeader("User Accounts", "Manage Admin, Teacher, and Student login accounts for UM Tagum College.");
            DataGridView users = UiFactory.Grid(new[] { "Username", "Full Name", "Role", "Status", "Last Login", "Actions" },
                new object[] { "carlo.reyes", "Carlo Reyes", "Admin", "Active", "Today 10:18 AM", "Edit" },
                new object[] { "andrea.santos", "Ms. Andrea Santos", "Teacher", "Active", "Today 10:42 AM", "Edit" },
                new object[] { "2026-01452", "Miguel Torres", "Student", "Active", "Today 10:43 AM", "Edit" },
                new object[] { "2026-01488", "Patricia Abad", "Student", "Active", "Yesterday", "Edit" },
                new object[] { "rafael.dizon", "Rafael Dizon", "Teacher", "Inactive", "Nov 10, 2026", "Edit" });
            Control list = UiFactory.Stack(UiFactory.Row(UiFactory.TextBox("Search users...", 220), UiFactory.Combo("All Roles", "Admin", "Teacher", "Student"),
                UiFactory.Combo("All Status", "Active", "Inactive")), UiFactory.Row(UiFactory.Button("Add User", ButtonKind.Primary), UiFactory.Button("Edit"),
                UiFactory.Button("Deactivate", ButtonKind.Danger), UiFactory.Button("Reset Password")), users);
            CheckBox active = new CheckBox { Text = "Active account", Checked = true, AutoSize = true };
            Control editor = UiFactory.Stack(UiFactory.Field("Username", UiFactory.TextBox("carlo.reyes")), UiFactory.Field("Full name", UiFactory.TextBox("Carlo Reyes")),
                UiFactory.Field("Role", UiFactory.Combo("Admin", "Teacher", "Student")), active,
                UiFactory.Row(UiFactory.Button("Cancel"), UiFactory.Button("Save User", ButtonKind.Primary)));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Users", list), UiFactory.Card("Edit User", editor), 70F, 480));
        }
    }
}

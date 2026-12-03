using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class AdminDashboardForm : PageForm
    {
        public AdminDashboardForm()
        {
            SetHeader("System Overview", "UM Tagum College - UM Visayan Campus");
            AddBody(UiFactory.Stats(
                UiFactory.Stat("Total Users", "128", "3 admins, 9 teachers, 116 students"),
                UiFactory.Stat("Teachers", "9"), UiFactory.Stat("Students", "116"),
                UiFactory.Stat("Active Sections", "12")));

            DataGridView recent = UiFactory.Grid(new[] { "Time", "User", "Action" },
                new object[] { "10:42 AM", "andrea.santos", "Published Midterm Exam" },
                new object[] { "10:18 AM", "carlo.reyes", "Updated academic term" },
                new object[] { "09:56 AM", "2026-01452", "Submitted Quiz 3" },
                new object[] { "09:21 AM", "liza.villanueva", "Added 5 questions" },
                new object[] { "08:47 AM", "system", "Database backup completed" });
            Control term = UiFactory.Stack(UiFactory.Label("1st Semester, AY 2026-2027", true),
                UiFactory.Label("Aug 11, 2026 - Dec 19, 2026", false, Theme.Muted),
                UiFactory.NavButton("Change Term", "AcademicTermManagementForm"),
                UiFactory.Label("Database Status", true), UiFactory.Label("Connected", true, Theme.SuccessText),
                UiFactory.Label("Last backup: Nov 25, 2026 8:30 PM", false, Theme.Muted),
                UiFactory.NavButton("Back Up Now", "DatabaseManagementForm"));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Recent Activity", recent), UiFactory.Card("Current Academic Term", term), 66F, 300));
            AddBody(UiFactory.Card("Quick Shortcuts", UiFactory.Row(
                UiFactory.NavButton("User Management", "UserManagementForm"),
                UiFactory.NavButton("Academic Terms", "AcademicTermManagementForm"),
                UiFactory.NavButton("Subjects", "SubjectManagementForm"),
                UiFactory.NavButton("Sections", "SectionManagementForm"),
                UiFactory.NavButton("System Configuration", "SystemConfigurationForm")), 100));
        }
    }
}

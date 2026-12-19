using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.Models.Tests;
using App.Models.Users;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the admin dashboard screen.
    public class AdminDashboardForm : PageForm
    {
        // Keep the controls and form state.
        private readonly Panel statsPanel = new Panel { Height = 110, Dock = DockStyle.Top };
        private readonly DataGridView recent = UiFactory.Grid(new[] { "Updated", "Assessment", "Type", "Status" });
        private readonly Label termName = UiFactory.Label("No current academic term", true);
        private readonly Label termDates = UiFactory.Label("Configure an academic term to continue.", false, Theme.Muted);
        private readonly Label databaseStatus = UiFactory.Label("Checking...", true, Theme.Muted);
        private readonly Label verifiedAt = UiFactory.Label(string.Empty, false, Theme.Muted);

        // Set up the admin dashboard.
        public AdminDashboardForm()
        {
            SetHeader("System Overview", "UM Tagum College - UM Visayan Campus");
            AddBody(statsPanel);

            recent.ReadOnly = true;
            recent.AllowUserToAddRows = false;
            recent.AllowUserToDeleteRows = false;
            recent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Control term = UiFactory.Stack(
                termName,
                termDates,
                UiFactory.NavButton("Change Term", "AcademicTermManagementForm"),
                UiFactory.Label("Database Status", true),
                databaseStatus,
                verifiedAt,
                UiFactory.NavButton("Database Management", "DatabaseManagementForm"));

            AddBody(UiFactory.TwoColumns(
                UiFactory.Card("Recently Updated Assessments", recent),
                UiFactory.Card("Current Academic Term", term),
                66F,
                320));

            AddBody(UiFactory.Card("Quick Shortcuts", UiFactory.Row(
                UiFactory.NavButton("User Management", "UserManagementForm"),
                UiFactory.NavButton("Academic Terms", "AcademicTermManagementForm"),
                UiFactory.NavButton("Subjects", "SubjectManagementForm"),
                UiFactory.NavButton("Sections", "SectionManagementForm"),
                UiFactory.NavButton("System Configuration", "SystemConfigurationForm")), 132));

            // Handle the load event.
            Load += delegate
            {
                LoadDashboard();
            };
        }

        // Load the dashboard data.
        private void LoadDashboard()
        {
            // Run the operation and handle any error.
            try
            {
                List<User> users = AppServices.Users.GetAll();
                List<Section> sections = AppServices.Academic.GetSections();
                List<AcademicTerm> terms = AppServices.Academic.GetTerms();
                List<Test> tests = AppServices.Tests.GetAll();
                List<User> activeUsers = users.Where(u => u.IsActive).ToList();
                int admins = activeUsers.Count(u => u.RoleName == "Admin");
                int teachers = activeUsers.Count(u => u.RoleName == "Teacher");
                int students = activeUsers.Count(u => u.RoleName == "Student");
                AcademicTerm current = terms.FirstOrDefault(t => t.IsCurrent);
                int activeSections = current == null ? sections.Count : sections.Count(s => s.TermId == current.TermId);

                Control cards = UiFactory.Stats(
                    UiFactory.Stat("Active Users", activeUsers.Count.ToString(), admins + " admins, " + teachers + " teachers, " + students + " students"),
                    UiFactory.Stat("Teachers", teachers.ToString()),
                    UiFactory.Stat("Students", students.ToString()),
                    UiFactory.Stat("Active Sections", activeSections.ToString(), current == null ? "All configured terms" : current.Name));
                cards.Dock = DockStyle.Fill;
                statsPanel.Controls.Clear();
                statsPanel.Controls.Add(cards);

                recent.Rows.Clear();
                // Process each test.
                foreach (Test test in tests.OrderByDescending(t => t.UpdatedAt).Take(8))
                    recent.Rows.Add(test.UpdatedAt.ToString("MMM dd, yyyy h:mm tt"), test.Title, test.TestType, test.Status);

                // Handle a missing current.
                if (current == null)
                {
                    termName.Text = "No current academic term";
                    termDates.Text = "Use Academic Terms to select the current term.";
                }
                else
                {
                    termName.Text = current.Name + ", " + current.AcademicYear;
                    termDates.Text = current.StartDate.ToString("MMM dd, yyyy") + " - " + current.EndDate.ToString("MMM dd, yyyy");
                }

                databaseStatus.Text = "Connected";
                databaseStatus.ForeColor = Theme.SuccessText;
                verifiedAt.Text = "Verified: " + DateTime.Now.ToString("MMM dd, yyyy h:mm tt");
            }
            // Handle the error.
            catch (Exception ex)
            {
                databaseStatus.Text = "Unavailable";
                databaseStatus.ForeColor = Theme.DangerText;
                verifiedAt.Text = "The dashboard could not verify the database connection.";
                ShowError("Unable to load the system overview.\n\n" + ex.Message);
            }
        }
    }
}

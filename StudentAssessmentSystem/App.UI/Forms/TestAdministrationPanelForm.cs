using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Tests;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class TestAdministrationPanelForm : PageForm
    {
        private readonly ComboBox sessionCombo = UiFactory.Combo();
        private readonly Label statusLabel = new Label();
        private readonly Label sessionTitle = UiFactory.Label("Select a scheduled session", true);
        private readonly Label scheduleLabel = UiFactory.Label(string.Empty);
        private readonly Label totalsLabel = UiFactory.Label(string.Empty, false, Theme.Muted);
        private readonly DataGridView roster = UiFactory.Grid(new[] { "Student No.", "Name", "Status", "Progress", "Submitted At" });
        private readonly Button startButton;
        private readonly Button closeButton;

        public TestAdministrationPanelForm()
        {
            startButton = UiFactory.Button("Start Test", ButtonKind.Primary, delegate { SetStatus("Open"); });
            closeButton = UiFactory.Button("Close Test", ButtonKind.Danger, delegate
            {
                if (Confirm("Close this test session? Students who have not submitted will no longer be able to start it.")) SetStatus("Closed");
            });

            SetHeader("Test Administration", "Monitor scheduled assessment sessions using saved database results.", sessionCombo);
            UiHelper.Pill(statusLabel, "No session", PillKind.Neutral);
            Control header = UiFactory.Stack(
                UiFactory.Row(sessionTitle, statusLabel),
                scheduleLabel,
                totalsLabel,
                UiFactory.Row(startButton, closeButton,
                    UiFactory.Button("Refresh", ButtonKind.Secondary, delegate { LoadSession(); })));
            AddBody(UiFactory.Card("Live Session", header, 210));

            roster.ReadOnly = true;
            roster.AllowUserToAddRows = false;
            roster.AllowUserToDeleteRows = false;
            roster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddBody(UiFactory.Card("Student Roster", roster, 410));

            sessionCombo.SelectedIndexChanged += delegate { LoadSession(); };
            Load += delegate { LoadSessions(); };
        }

        private void LoadSessions()
        {
            try
            {
                int owner = AppSession.Instance.Role == UserRole.Admin ? 0 : AppSession.Instance.UserId;
                List<TestScheduleSummary> sessions = AppServices.Tests.GetSchedulesForCreator(owner);
                sessionCombo.Items.Clear();
                foreach (TestScheduleSummary session in sessions) sessionCombo.Items.Add(session);
                if (sessionCombo.Items.Count > 0) sessionCombo.SelectedIndex = 0;
                else ClearSession("No scheduled assessment sessions were found.");
            }
            catch (Exception ex) { ShowError("Unable to load test sessions.\n\n" + ex.Message); }
        }

        private TestScheduleSummary SelectedSession()
        {
            return sessionCombo.SelectedItem as TestScheduleSummary;
        }

        private void LoadSession()
        {
            TestScheduleSummary session = SelectedSession();
            if (session == null) { ClearSession("Select a scheduled session."); return; }
            try
            {
                List<TestSessionStudent> students = AppServices.Tests.GetSessionStudents(session.InstanceId);
                sessionTitle.Text = session.Title + " - " + session.SectionName;
                PillKind kind = session.Status == "Open" ? PillKind.Success : session.Status == "Closed" ? PillKind.Danger : PillKind.Neutral;
                UiHelper.Pill(statusLabel, session.Status, kind);
                scheduleLabel.Text = "Schedule: " + session.StartTime.ToString("MMM dd, yyyy h:mm tt") + " - " + session.EndTime.ToString("MMM dd, yyyy h:mm tt");
                int submitted = students.Count(s => s.Status == "Submitted");
                totalsLabel.Text = "Students: " + students.Count + "  |  Not Started: " + (students.Count - submitted) + "  |  Submitted: " + submitted;
                roster.Rows.Clear();
                foreach (TestSessionStudent student in students)
                    roster.Rows.Add(student.StudentNumber, student.StudentName, student.Status,
                        student.AnsweredItems + " / " + student.TotalItems,
                        student.SubmittedAt.HasValue ? student.SubmittedAt.Value.ToString("MMM dd, yyyy h:mm tt") : "-");
                startButton.Enabled = session.Status != "Open" && session.Status != "Closed";
                closeButton.Enabled = session.Status != "Closed";
            }
            catch (Exception ex) { ShowError("Unable to load the session roster.\n\n" + ex.Message); }
        }

        private void SetStatus(string status)
        {
            TestScheduleSummary session = SelectedSession();
            if (session == null) { ShowError("Select a scheduled session first."); return; }
            try
            {
                AppServices.Tests.SetInstanceStatus(session.InstanceId, status);
                LoadSessions();
                ShowInfo("Test session is now " + status + ".");
            }
            catch (Exception ex) { ShowError("Unable to update the test session.\n\n" + ex.Message); }
        }

        private void ClearSession(string message)
        {
            sessionTitle.Text = message;
            UiHelper.Pill(statusLabel, "No session", PillKind.Neutral);
            scheduleLabel.Text = string.Empty;
            totalsLabel.Text = string.Empty;
            roster.Rows.Clear();
            startButton.Enabled = false;
            closeButton.Enabled = false;
        }
    }
}

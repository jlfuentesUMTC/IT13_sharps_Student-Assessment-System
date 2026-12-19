using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Results;
using App.Models.Academic;
using App.Models.Tests;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the teacher dashboard screen.
    public class TeacherDashboardForm : PageForm
    {
        // Keep the controls and form state.
        private readonly DataGridView assigned = UiFactory.Grid(new[] { "Section", "Subject", "Academic Term", "Enrolled" });
        private readonly Panel stats = new Panel { Height = 110, Dock = DockStyle.Top };
        private readonly DataGridView upcoming = UiFactory.Grid(new[] { "Title", "Section", "Schedule", "Status" });
        private readonly DataGridView results = UiFactory.Grid(new[] { "Test", "Submissions", "Average" });
        private readonly FlowLayoutPanel alerts = UiFactory.Stack();

        // Set up the teacher dashboard.
        public TeacherDashboardForm()
        {
            SetHeader("Teacher Dashboard", "Live assessment activity and performance overview.",
                UiFactory.NavButton("Create Test", "TestCreationWizardForm", ButtonKind.Primary),
                UiFactory.Button("Refresh", ButtonKind.Secondary, delegate { LoadDashboard(); }));
            AddBody(stats);
            AddBody(UiFactory.Card("My Assigned Sections", assigned, 200));
            AddBody(UiFactory.Card("Upcoming Tests", UiFactory.GridStack(upcoming, UiFactory.NavButton("View All Tests", "TestListForm")), 300));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Recent Results", UiFactory.GridStack(results, UiFactory.NavButton("View Results", "TestResultsForm"))),
                UiFactory.Card("Item Analysis Alerts", UiFactory.Stack(alerts, UiFactory.NavButton("View Item Analysis", "ItemAnalysisViewerForm"))), 63F, 320));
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
                int userId = AppSession.Instance.UserId;
                List<Section> assignedSections = AppServices.Academic.GetSections();
                assigned.Rows.Clear();
                foreach (Section section in assignedSections)
                    assigned.Rows.Add(section.SectionName, section.SubjectName, section.TermName, section.StudentCount);
                List<Test> tests = AppServices.Tests.GetAll();
                List<TestScheduleSummary> schedules = AppServices.Tests.GetSchedulesForCreator(userId);
                List<MultipleChoiceQuestion> questions = AppServices.Questions.GetAll();

                upcoming.Rows.Clear();
                // Process each schedule.
                foreach (TestScheduleSummary schedule in schedules.Where(s => s.EndTime >= DateTime.Now).OrderBy(s => s.StartTime).Take(8))
                    upcoming.Rows.Add(schedule.Title, schedule.SectionName,
                    schedule.StartTime.ToString("MMM dd, yyyy h:mm tt"), schedule.Status);

                results.Rows.Clear();
                alerts.Controls.Clear();
                var allResults = new List<TestResult>();
                int flagged = 0;
                // Process each test.
                foreach (Test test in tests)
                {
                    List<TestResult> testResults = AppServices.ClassPerformance.GetResults(test.TestId, null);
                    allResults.AddRange(testResults);
                    if (testResults.Count > 0)
                        results.Rows.Add(test.Title, testResults.Count,
                        testResults.Average(r => r.Percentage).ToString("0.##") + "%");

                    ItemAnalysisResult analysis = AppServices.ItemAnalysis.Analyze(test.TestId, null);
                    flagged += analysis.FlaggedCount;
                    // Process each item.
                    foreach (ItemStatistic item in analysis.Items.Where(i => i.Flag != "").Take(2))
                        alerts.Controls.Add(UiFactory.Label(test.Title + " - Item " + item.ItemNumber +
                        " - " + item.Flag + " (D=" + item.Discrimination.ToString("0.000") + ")",
                        false, item.Flag == "Discard" ? Theme.DangerText : Theme.WarningText));
                }

                double average = allResults.Count == 0 ? 0 : allResults.Average(r => r.Percentage);
                int active = schedules.Count(s => s.Status == "Open" && s.StartTime <= DateTime.Now && s.EndTime > DateTime.Now);
                int drafts = tests.Count(t => t.Status == "Draft");
                int recent = allResults.Count(r => r.SubmittedAt >= DateTime.Now.AddDays(-7));
                Control cards = UiFactory.Stats(UiFactory.Stat("Active Tests", active.ToString(), drafts + " draft(s)"),
                    UiFactory.Stat("Questions in Bank", questions.Count.ToString()),
                    UiFactory.Stat("Average Score", average.ToString("0.##") + "%", recent + " submission(s) this week"),
                    UiFactory.Stat("Flagged Items", flagged.ToString(), "Review recommended", Theme.DangerText));
                cards.Dock = DockStyle.Fill;
                stats.Controls.Clear();
                stats.Controls.Add(cards);
                if (alerts.Controls.Count == 0)
                    alerts.Controls.Add(UiFactory.Label(assignedSections.Count == 0 ? "No sections assigned. Contact the administrator." : "No flagged items in completed responses.", false, Theme.Muted));
            }
            // Handle the error.
            catch (Exception ex)
            {
                assigned.Rows.Clear();
                upcoming.Rows.Clear();
                results.Rows.Clear();
                alerts.Controls.Clear();
                stats.Controls.Clear();
                ShowError("Unable to load teacher dashboard.\n\n" + ex.Message);
            }
        }
    }
}

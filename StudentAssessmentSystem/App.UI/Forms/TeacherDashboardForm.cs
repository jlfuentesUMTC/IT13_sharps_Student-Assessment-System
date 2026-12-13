using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Results;
using App.Models.Tests;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class TeacherDashboardForm : PageForm
    {
        private readonly Panel stats = new Panel { Height = 110, Dock = DockStyle.Top };
        private readonly DataGridView upcoming = UiFactory.Grid(new[] { "Title", "Section", "Schedule", "Status" });
        private readonly DataGridView results = UiFactory.Grid(new[] { "Test", "Submissions", "Average" });
        private readonly FlowLayoutPanel alerts = UiFactory.Stack();
        public TeacherDashboardForm()
        {
            SetHeader("Teacher Dashboard", "Live assessment activity and performance overview.",
                UiFactory.NavButton("Create Test", "TestCreationWizardForm", ButtonKind.Primary));
            AddBody(stats);
            AddBody(UiFactory.Card("Upcoming Tests", UiFactory.Stack(upcoming, UiFactory.NavButton("View All Tests", "TestListForm")), 280));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Recent Results", UiFactory.Stack(results, UiFactory.NavButton("View Results", "TestResultsForm"))),
                UiFactory.Card("Item Analysis Alerts", UiFactory.Stack(alerts, UiFactory.NavButton("View Item Analysis", "ItemAnalysisViewerForm"))), 63F, 300));
            Load += delegate { LoadDashboard(); };
        }

        private void LoadDashboard()
        {
            try
            {
                int userId = AppSession.Instance.UserId;
                List<Test> tests = AppServices.Tests.GetAll().Where(t => t.CreatedBy == userId).ToList();
                List<TestScheduleSummary> schedules = AppServices.Tests.GetSchedulesForCreator(userId);
                List<MultipleChoiceQuestion> questions = AppServices.Questions.GetAll().Where(q => q.CreatedBy == userId).ToList();

                upcoming.Rows.Clear();
                foreach (TestScheduleSummary schedule in schedules.Where(s => s.EndTime >= DateTime.Now).OrderBy(s => s.StartTime).Take(8))
                    upcoming.Rows.Add(schedule.Title, schedule.SectionName,
                        schedule.StartTime.ToString("MMM dd, yyyy h:mm tt"), schedule.Status);

                results.Rows.Clear(); alerts.Controls.Clear();
                var allResults = new List<TestResult>();
                int flagged = 0;
                foreach (Test test in tests)
                {
                    List<TestResult> testResults = AppServices.ClassPerformance.GetResults(test.TestId, null);
                    allResults.AddRange(testResults);
                    if (testResults.Count > 0)
                        results.Rows.Add(test.Title, testResults.Count,
                            testResults.Average(r => r.Percentage).ToString("0.##") + "%");

                    ItemAnalysisResult analysis = AppServices.ItemAnalysis.Analyze(test.TestId, null);
                    flagged += analysis.FlaggedCount;
                    foreach (ItemStatistic item in analysis.Items.Where(i => i.Flag != "").Take(2))
                        alerts.Controls.Add(UiFactory.Label(test.Title + " - Item " + item.ItemNumber +
                            " - " + item.Flag + " (D=" + item.Discrimination.ToString("0.000") + ")",
                            false, item.Flag == "Discard" ? Theme.DangerText : Theme.WarningText));
                }

                double average = allResults.Count == 0 ? 0 : allResults.Average(r => r.Percentage);
                int active = schedules.Count(s => s.StartTime <= DateTime.Now && s.EndTime > DateTime.Now);
                int drafts = tests.Count(t => t.Status == "Draft");
                int recent = allResults.Count(r => r.SubmittedAt >= DateTime.Now.AddDays(-7));
                Control cards = UiFactory.Stats(UiFactory.Stat("Active Tests", active.ToString(), drafts + " draft(s)"),
                    UiFactory.Stat("Questions in Bank", questions.Count.ToString()),
                    UiFactory.Stat("Average Score", average.ToString("0.##") + "%", recent + " submission(s) this week"),
                    UiFactory.Stat("Flagged Items", flagged.ToString(), "Review recommended", Theme.DangerText));
                cards.Dock = DockStyle.Fill; stats.Controls.Clear(); stats.Controls.Add(cards);
                if (alerts.Controls.Count == 0) alerts.Controls.Add(UiFactory.Label("No flagged items in completed responses.", false, Theme.Muted));
            }
            catch (Exception ex) { ShowError("Unable to load teacher dashboard.\n\n" + ex.Message); }
        }
    }
}

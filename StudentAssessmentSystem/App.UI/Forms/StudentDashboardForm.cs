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
    public class StudentDashboardForm : PageForm
    {
        private readonly DataGridView tests = UiFactory.Grid(new[] { "Test", "Status", "Schedule", "Action" });
        private readonly DataGridView scores = UiFactory.Grid(new[] { "Test", "Score", "Percentage", "Grade", "Status" });
        private readonly Panel stats = new Panel { Height = 110, Dock = DockStyle.Top };
        public StudentDashboardForm()
        {
            SetHeader("Welcome, " + AppSession.Instance.FullName + "!", "Your assigned assessments and latest results.");
            AddBody(UiFactory.Card("Upcoming Assigned Tests", UiFactory.Stack(tests,
                UiFactory.NavButton("View All Available Tests", "AvailableTestsForm", ButtonKind.Primary)), 280));
            AddBody(stats);
            AddBody(UiFactory.Card("Recent Scores", UiFactory.Stack(scores,
                UiFactory.NavButton("View Full History", "PerformanceHistoryForm")), 290));
            Load += delegate { LoadDashboard(); };
        }

        private void LoadDashboard()
        {
            if (!AppSession.Instance.StudentId.HasValue) return;
            try
            {
                int studentId = AppSession.Instance.StudentId.Value;
                List<AvailableTest> available = AppServices.Tests.GetAvailableTests(studentId);
                List<TestResult> results = AppServices.Scoring.GetStudentResults(studentId);
                tests.Rows.Clear();
                foreach (AvailableTest test in available.Take(5))
                {
                    string status = AppServices.Tests.GetAvailabilityStatus(test);
                    tests.Rows.Add(test.Title, status, test.StartTime.ToString("MMM dd, yyyy h:mm tt"),
                        status == "Open" ? "Start" : status == "Completed" ? "View" : "-");
                }
                scores.Rows.Clear();
                foreach (TestResult result in results.Take(5))
                    scores.Rows.Add(result.TestTitle, result.RawScore.ToString("0.##") + " / " + result.TotalPoints.ToString("0.##"),
                        result.Percentage.ToString("0.##") + "%", result.LetterGrade, result.Passed ? "Passed" : "Failed");

                double average = results.Count == 0 ? 0 : results.Average(r => r.Percentage);
                double passRate = results.Count == 0 ? 0 : results.Count(r => r.Passed) * 100.0 / results.Count;
                Control cards = UiFactory.Stats(UiFactory.Stat("Average", average.ToString("0.##") + "%"),
                    UiFactory.Stat("Tests Taken", results.Count.ToString()),
                    UiFactory.Stat("Pass Rate", passRate.ToString("0.##") + "%", "Based on submitted tests", Theme.SuccessText));
                cards.Dock = DockStyle.Fill; stats.Controls.Clear(); stats.Controls.Add(cards);
            }
            catch (Exception ex) { ShowError("Unable to load dashboard.\n\n" + ex.Message); }
        }
    }
}

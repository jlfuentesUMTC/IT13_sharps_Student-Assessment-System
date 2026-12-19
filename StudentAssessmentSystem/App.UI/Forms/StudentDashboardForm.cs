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
    // Show the student dashboard screen.
    public class StudentDashboardForm : PageForm
    {
        // Keep the controls and form state.
        private readonly DataGridView tests = UiFactory.Grid(new[] { "Test", "Status", "Schedule", "Action" });
        private readonly DataGridView scores = UiFactory.Grid(new[] { "Test", "Score", "Percentage", "Grade", "Status" });
        private readonly Panel stats = new Panel { Height = 110, Dock = DockStyle.Top };

        // Set up the student dashboard.
        public StudentDashboardForm()
        {
            SetHeader("Welcome, " + AppSession.Instance.FullName + "!", "Your assigned assessments and latest results.");
            AddBody(UiFactory.Card("Upcoming Assigned Tests", UiFactory.GridStack(tests,
                UiFactory.NavButton("View All Available Tests", "AvailableTestsForm", ButtonKind.Primary)), 300));
            AddBody(stats);
            AddBody(UiFactory.Card("Recent Scores", UiFactory.GridStack(scores,
                UiFactory.NavButton("View Full History", "PerformanceHistoryForm")), 310));
            // Handle the load event.
            Load += delegate
            {
                LoadDashboard();
            };
        }

        // Load the dashboard data.
        private void LoadDashboard()
        {
            if (!AppSession.Instance.StudentId.HasValue)
                return;
            // Run the operation and handle any error.
            try
            {
                int studentId = AppSession.Instance.StudentId.Value;
                List<AvailableTest> available = AppServices.Tests.GetAvailableTests(studentId);
                List<TestResult> results = AppServices.Scoring.GetStudentResults(studentId);
                tests.Rows.Clear();
                // Process each test.
                foreach (AvailableTest test in available.Take(5))
                {
                    string status = AppServices.Tests.GetAvailabilityStatus(test);
                    tests.Rows.Add(test.Title, status, test.StartTime.ToString("MMM dd, yyyy h:mm tt"),
                        status == "Open" ? "Start" : status == "Completed" ? "View" : "-");
                }
                scores.Rows.Clear();
                // Process each result.
                foreach (TestResult result in results.Take(5))
                    scores.Rows.Add(result.TestTitle, result.RawScore.ToString("0.##") + " / " + result.TotalPoints.ToString("0.##"),
                    result.Percentage.ToString("0.##") + "%", result.LetterGrade, result.Passed ? "Passed" : "Failed");

                double average = results.Count == 0 ? 0 : results.Average(r => r.Percentage);
                double passRate = results.Count == 0 ? 0 : results.Count(r => r.Passed) * 100.0 / results.Count;
                Control cards = UiFactory.Stats(UiFactory.Stat("Average", average.ToString("0.##") + "%"),
                    UiFactory.Stat("Tests Taken", results.Count.ToString()),
                    UiFactory.Stat("Pass Rate", passRate.ToString("0.##") + "%", "Based on submitted tests", Theme.SuccessText));
                cards.Dock = DockStyle.Fill;
                stats.Controls.Clear();
                stats.Controls.Add(cards);
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to load dashboard.\n\n" + ex.Message);
            }
        }
    }
}

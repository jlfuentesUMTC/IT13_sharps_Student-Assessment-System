using System.Drawing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using App.BLL.Infrastructure;
using App.Models.Results;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class PerformanceHistoryForm : PageForm
    {
        private readonly Panel stats = new Panel { Height = 110, Dock = DockStyle.Top };
        private readonly Chart trend = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
        private readonly FlowLayoutPanel topics = UiFactory.Stack();
        private readonly DataGridView tests = UiFactory.Grid(new[] { "Test Title", "Subject", "Type", "Date Taken", "Raw Score", "Percentage", "Grade", "Status" });

        public PerformanceHistoryForm()
        {
            SetHeader("My Performance History", "Scores and topic mastery from submitted assessments.",
                UiFactory.NavButton("View Progress Report", "ReportViewerForm"));
            AddBody(stats);
            trend.ChartAreas.Add(new ChartArea("Trend"));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Score Trend", trend), UiFactory.Card("Strengths and Weaknesses by Topic", topics), 62F, 340));
            AddBody(UiFactory.Card("Past Tests", tests, 330));
            Load += delegate { LoadHistory(); };
        }

        private void LoadHistory()
        {
            if (!AppSession.Instance.StudentId.HasValue) return;
            try
            {
                int studentId = AppSession.Instance.StudentId.Value;
                List<TestResult> results = AppServices.Scoring.GetStudentResults(studentId)
                    .OrderBy(r => r.SubmittedAt).ToList();
                List<TopicPerformance> topicResults = AppServices.Scoring.GetTopicPerformance(studentId);

                trend.Series.Clear();
                var scores = new Series("Score") { ChartType = SeriesChartType.Line, BorderWidth = 3,
                    Color = Theme.Primary, IsValueShownAsLabel = true };
                foreach (TestResult result in results) scores.Points.AddXY(result.TestTitle, result.Percentage);
                trend.Series.Add(scores);

                topics.Controls.Clear();
                foreach (TopicPerformance topic in topicResults)
                {
                    int value = Math.Max(0, Math.Min(100, Convert.ToInt32(Math.Round(topic.Percentage))));
                    AddTopic(topics, topic.TopicName, value, value >= 80 ? "Strength" : value >= 75 ? "Proficient" : "Needs Work");
                }

                tests.Rows.Clear();
                foreach (TestResult result in results.OrderByDescending(r => r.SubmittedAt))
                    tests.Rows.Add(result.TestTitle, result.SubjectCode, result.TestType,
                        result.SubmittedAt.ToString("MMM dd, yyyy"), result.RawScore.ToString("0.##") + " / " + result.TotalPoints.ToString("0.##"),
                        result.Percentage.ToString("0.##") + "%", result.LetterGrade, result.Passed ? "Passed" : "Failed");

                double average = results.Count == 0 ? 0 : results.Average(r => r.Percentage);
                TestResult best = results.OrderByDescending(r => r.Percentage).FirstOrDefault();
                Control cards = UiFactory.Stats(UiFactory.Stat("Tests Taken", results.Count.ToString()),
                    UiFactory.Stat("Average", average.ToString("0.##") + "%"),
                    UiFactory.Stat("Best Score", best == null ? "-" : best.Percentage.ToString("0.##") + "%",
                        best == null ? "No results" : best.TestTitle, Theme.SuccessText));
                cards.Dock = DockStyle.Fill; stats.Controls.Clear(); stats.Controls.Add(cards);
            }
            catch (Exception ex) { ShowError("Unable to load performance history.\n\n" + ex.Message); }
        }

        private void AddTopic(FlowLayoutPanel panel, string name, int value, string state)
        {
            ProgressBar progress = new ProgressBar { Width = 190, Height = 18, Value = value };
            panel.Controls.Add(UiFactory.Row(UiFactory.Label(name, true), progress, UiFactory.Label(value + "%", true), UiFactory.Label(state, false, state == "Needs Work" ? Theme.DangerText : Theme.SuccessText)));
        }
    }
}

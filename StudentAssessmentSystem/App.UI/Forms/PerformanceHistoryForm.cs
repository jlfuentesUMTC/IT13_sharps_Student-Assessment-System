using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class PerformanceHistoryForm : PageForm
    {
        public PerformanceHistoryForm()
        {
            SetHeader("My Performance History", "Student No. 2026-01452 - BSIT 1-A - IT 13 - Computer Programming 2 (C#)",
                UiFactory.NavButton("View Progress Report", "ReportViewerForm"));
            AddBody(UiFactory.Stats(UiFactory.Stat("Tests Taken", "6"), UiFactory.Stat("Average", "81.5%", "Grade C - Above 75% passing"),
                UiFactory.Stat("Best Score", "94%", "Quiz 2 - Variables and Data Types", Theme.SuccessText)));
            Chart trend = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
            trend.ChartAreas.Add(new ChartArea("Trend"));
            Series score = new Series("Score") { ChartType = SeriesChartType.Line, BorderWidth = 3, Color = Theme.Primary, IsValueShownAsLabel = true };
            string[] names = { "Pre-Test", "Quiz 1", "Lab 1", "Quiz 2", "Prelim", "Midterm" }; int[] values = { 72, 78, 74, 94, 89, 82 };
            for (int i = 0; i < values.Length; i++) score.Points.AddXY(names[i], values[i]);
            Series passing = new Series("Passing 75%") { ChartType = SeriesChartType.Line, BorderDashStyle = ChartDashStyle.Dash, Color = Theme.WarningText };
            for (int i = 0; i < values.Length; i++) passing.Points.AddXY(names[i], 75); trend.Series.Add(score); trend.Series.Add(passing);
            FlowLayoutPanel topics = UiFactory.Stack();
            AddTopic(topics, "Variables & Data Types", 92, "Strength"); AddTopic(topics, "Control Structures", 86, "Strength");
            AddTopic(topics, "Methods & Parameters", 80, "Proficient"); AddTopic(topics, "Loops & Iteration", 68, "Needs Work");
            AddTopic(topics, "Arrays & Indexing", 71, "Needs Work");
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Score Trend", trend), UiFactory.Card("Strengths and Weaknesses by Topic", topics), 62F, 340));
            DataGridView tests = UiFactory.Grid(new[] { "Test Title", "Subject", "Type", "Date Taken", "Raw Score", "Percentage", "Grade", "Status" },
                new object[] { "Midterm Exam - Control Structures", "IT 13", "Exam", "Nov 27, 2026", "41 / 50", "82%", "C", "Passed" },
                new object[] { "Prelim Exam - C# Basics", "IT 13", "Exam", "Nov 06, 2026", "44 / 50", "89%", "B", "Passed" },
                new object[] { "Quiz 2 - Variables and Data Types", "IT 13", "Quiz", "Oct 18, 2026", "28 / 30", "94%", "A", "Passed" },
                new object[] { "Lab Assessment 1 - Loops", "IT 13", "Quiz", "Oct 04, 2026", "22 / 30", "74%", "F", "Failed" });
            AddBody(UiFactory.Card("Past Tests (6)", tests, 330));
        }

        private void AddTopic(FlowLayoutPanel panel, string name, int value, string state)
        {
            ProgressBar progress = new ProgressBar { Width = 190, Height = 18, Value = value };
            panel.Controls.Add(UiFactory.Row(UiFactory.Label(name, true), progress, UiFactory.Label(value + "%", true), UiFactory.Label(state, false, state == "Needs Work" ? Theme.DangerText : Theme.SuccessText)));
        }
    }
}

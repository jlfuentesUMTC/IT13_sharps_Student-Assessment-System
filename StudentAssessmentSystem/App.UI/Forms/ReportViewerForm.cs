using System.Drawing;
using System.Windows.Forms;
using App.UI.Controls;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class ReportViewerForm : PageForm
    {
        public ReportViewerForm()
        {
            Text = "Reports";
            Controls.Clear();
            Panel parameters = new Panel { Dock = DockStyle.Left, Width = 270, BackColor = Color.White, Padding = new Padding(18) };
            ComboBox reportType = UiFactory.Combo();
            if (AppSession.Instance.Role == UserRole.Student)
                reportType.Items.AddRange(new object[] { "Individual Score Report", "Detailed Answer Sheet", "Performance by Topic", "Progress Report" });
            else reportType.Items.AddRange(new object[] { "Class Performance Summary", "Item Analysis Report", "Test Quality Report" });
            reportType.SelectedIndex = 0;
            Control parameterStack = UiFactory.Stack(UiFactory.Label("Report Parameters", true), UiFactory.Label("Choose filters and generate a preview.", false, Theme.Muted),
                UiFactory.Field("Report type", reportType), UiFactory.Field("Term", UiFactory.Combo("1st Semester, AY 2026-2027")),
                UiFactory.Field("Subject", UiFactory.Combo("IT 13 - Computer Programming 2")), UiFactory.Field("Section", UiFactory.Combo("BSIT 1-A", "BSIT 1-B", "BSIT 1-C")),
                UiFactory.Field("Test", UiFactory.Combo("Midterm Exam - Control Structures")), UiFactory.Button("Generate", ButtonKind.Primary));
            parameters.Controls.Add(parameterStack);
            Panel right = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background, Padding = new Padding(18) };
            FlowLayoutPanel toolbar = UiFactory.Row(UiFactory.Button("Print"), UiFactory.Button("Export PDF"), UiFactory.Button("Export CSV"),
                UiFactory.Button("-"), UiFactory.Label("100%", true), UiFactory.Button("+")); toolbar.Dock = DockStyle.Top; toolbar.Height = 42;
            Panel preview = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(30) };
            CardPanel paper = new CardPanel { Width = 760, Height = 900, Padding = new Padding(36), BackColor = Color.White };
            Control report = AppSession.Instance.Role == UserRole.Student ? BuildStudentReport() : BuildTeacherReport(); report.Dock = DockStyle.Fill; paper.Controls.Add(report);
            preview.Controls.Add(paper);
            preview.Resize += delegate { paper.Left = System.Math.Max(10, (preview.ClientSize.Width - paper.Width) / 2); };
            right.Controls.Add(preview); right.Controls.Add(toolbar);
            Controls.Add(right); Controls.Add(parameters);
        }

        private Control BuildTeacherReport()
        {
            DataGridView grid = UiFactory.Grid(new[] { "Item", "P Index", "Difficulty", "D Index", "Recommendation" },
                new object[] { "Item 1", "0.82", "Easy", "0.333", "Retain (Good)" }, new object[] { "Item 2", "0.64", "Average", "0.481", "Retain (Very Good)" },
                new object[] { "Item 5", "0.70", "Average", "0.259", "Revise (Marginal)" }, new object[] { "Item 12", "0.18", "Difficult", "0.080", "Discard (Poor)" },
                new object[] { "Item 19", "0.86", "Easy", "0.140", "Discard (Poor)" });
            grid.Height = 280; grid.Dock = DockStyle.Top;
            return UiFactory.Stack(UiFactory.Label("UM Tagum College - UM Visayan Campus", true),
                UiFactory.Label("Tagum City, Davao del Norte - College of Computing Education"), UiFactory.Label("Generated Date: Nov 27, 2026", false, Theme.Muted),
                UiFactory.Label("ITEM ANALYSIS REPORT", true), UiFactory.Row(UiFactory.Label("Easy Items 9", true), UiFactory.Label("Average Items 24", true),
                    UiFactory.Label("Difficult Items 7", true), UiFactory.Label("Flagged Items 4", true, Theme.DangerText)), grid,
                UiFactory.Label("Item Discrimination Summary (40 Items)", true), UiFactory.Label("Very Good (>= 0.40): 22   Good (0.30-0.39): 14   Marginal: 1   Poor: 3"),
                UiFactory.Label("Prepared by: Ms. Andrea Santos (Instructor)                         Page 1 of 2", false, Theme.Muted));
        }

        private Control BuildStudentReport()
        {
            Label passed = new Label(); UiHelper.Pill(passed, "Passed", PillKind.Success);
            DataGridView grid = UiFactory.Grid(new[] { "Topic / Competency", "Items", "Score", "Mastery %" },
                new object[] { "if / else-if Statements", 12, "14 of 15", "93%" }, new object[] { "switch Statements", 8, "8 of 10", "80%" },
                new object[] { "Boolean & Logical Operators", 10, "10 of 12", "83%" }, new object[] { "Nested Control Structures", 10, "9 of 13", "69%" });
            grid.Height = 260; grid.Dock = DockStyle.Top;
            return UiFactory.Stack(UiFactory.Label("UM Tagum College - UM Visayan Campus", true),
                UiFactory.Label("Tagum City, Davao del Norte - College of Computing Education"), UiFactory.Label("Generated Date: Nov 27, 2026", false, Theme.Muted),
                UiFactory.Row(UiFactory.Label("INDIVIDUAL SCORE REPORT", true), passed),
                UiFactory.Label("Student: Miguel Torres   No.: 2026-01452   Section: BSIT 1-A"),
                UiFactory.Label("Raw Score 41/50   Percentage 82%   Letter Grade C   Passing Score 75%", true), grid,
                UiFactory.Label("Instructor: Ms. Andrea Santos                                      Page 1 of 1", false, Theme.Muted));
        }
    }
}

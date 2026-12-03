using System.IO;
using System.Text;
using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class TestResultsForm : PageForm
    {
        private readonly DataGridView scoresGrid;
        public TestResultsForm()
        {
            scoresGrid = UiFactory.Grid(new[] { "Student No.", "Name", "Raw Score", "Percentage", "Letter Grade", "Status", "Submitted At" },
                new object[] { "2026-01452", "Miguel Torres", "41 / 50", "82%", "C", "Passed", "10:42 AM" },
                new object[] { "2026-01451", "Clarisse Mendoza", "48 / 50", "96%", "A", "Passed", "10:39 AM" },
                new object[] { "2026-01450", "Joshua Aquino", "37 / 50", "74%", "F", "Failed", "10:41 AM" },
                new object[] { "2026-01448", "Patricia Abad", "42 / 50", "84%", "C", "Passed", "10:44 AM" },
                new object[] { "2026-01447", "Kevin Alcantara", "35 / 50", "70%", "F", "Failed", "10:36 AM" },
                new object[] { "2026-01446", "Denise Bautista", "45 / 50", "90%", "A", "Passed", "10:40 AM" },
                new object[] { "2026-01445", "Marco Castillo", "39 / 50", "78%", "D", "Passed", "10:43 AM" },
                new object[] { "2026-01444", "Bea Del Rosario", "24 / 50", "48%", "F", "Failed", "10:35 AM" });
            SetHeader("Test Results", "IT 13 - Computer Programming 2 (C#) - Passing Score: 75%",
                UiFactory.Button("Export", ButtonKind.Secondary, delegate { ExportCsv(); }),
                UiFactory.NavButton("View Item Analysis", "ItemAnalysisViewerForm", ButtonKind.Primary));
            AddBody(UiFactory.Card("Filters", UiFactory.Row(UiFactory.Combo("Midterm Exam - Control Structures"), UiFactory.Combo("BSIT 1-A", "BSIT 1-B", "BSIT 1-C"),
                UiFactory.Label("40 items - 50 total points - 60 min", true)), 100));
            AddBody(UiFactory.Stats(UiFactory.Stat("Submitted", "42"), UiFactory.Stat("Average", "78.4%"),
                UiFactory.Stat("Highest", "96%", "Top score", Theme.SuccessText), UiFactory.Stat("Lowest", "48%", "Needs intervention", Theme.DangerText),
                UiFactory.Stat("Pass Rate", "71%", "30 Passed - 12 Failed")));
            AddBody(UiFactory.Card("Student Scores - BSIT 1-A", UiFactory.Stack(scoresGrid,
                UiFactory.Label("Grading Scale: A (90-100), B (85-89), C (80-84), D (75-79), F (<75)", false, Theme.Muted),
                UiFactory.Row(UiFactory.Button("Previous"), UiFactory.Button("Next"))), 470));
        }

        private void ExportCsv()
        {
            using (SaveFileDialog dialog = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = "test-results.csv" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                StringBuilder csv = new StringBuilder();
                for (int c = 0; c < scoresGrid.Columns.Count; c++) csv.Append((c > 0 ? "," : "") + "\"" + scoresGrid.Columns[c].HeaderText + "\"");
                csv.AppendLine();
                foreach (DataGridViewRow row in scoresGrid.Rows)
                {
                    for (int c = 0; c < scoresGrid.Columns.Count; c++) csv.Append((c > 0 ? "," : "") + "\"" + System.Convert.ToString(row.Cells[c].Value).Replace("\"", "\"\"") + "\"");
                    csv.AppendLine();
                }
                File.WriteAllText(dialog.FileName, csv.ToString()); ShowInfo("Results exported successfully.");
            }
        }
    }
}

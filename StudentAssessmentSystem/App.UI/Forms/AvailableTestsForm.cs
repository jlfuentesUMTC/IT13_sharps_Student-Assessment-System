using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class AvailableTestsForm : PageForm
    {
        public AvailableTestsForm()
        {
            SetHeader("Assigned Tests - BSIT 1-A", "Student No. 2026-01452 - IT 13 - Computer Programming 2 (C#)");
            DataGridView grid = UiFactory.Grid(new[] { "Title", "Subject", "Type", "Schedule", "Duration", "Status", "Action" },
                new object[] { "Midterm Exam - Control Structures", "IT 13", "Exam", "Nov 27, 2026 10:00 AM", "60 min", "Open", "Start" },
                new object[] { "Quiz 3 - Loops", "IT 13", "Quiz", "Nov 30, 2026 1:30 PM", "30 min", "Upcoming", "-" },
                new object[] { "Quiz 2 - Variables and Data Types", "IT 13", "Quiz", "Oct 18, 2026 10:00 AM", "30 min", "Completed", "View Result" },
                new object[] { "Diagnostic Test - Pre-Course", "IT 13", "Diagnostic", "Aug 18, 2026 9:00 AM", "45 min", "Missed", "-" });
            grid.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex < 0) return;
                string status = System.Convert.ToString(grid.Rows[e.RowIndex].Cells[5].Value);
                MainForm.Current.ShowPage(status == "Completed" ? "ResultSummaryForm" : "TestInstructionsForm");
            };
            AddBody(UiFactory.Card("Available Tests", UiFactory.Stack(
                UiFactory.Row(UiFactory.Combo("All Status", "Open", "Upcoming", "Completed", "Missed"), UiFactory.Label("Double-click an Open test to begin.")), grid), 430));
        }
    }
}

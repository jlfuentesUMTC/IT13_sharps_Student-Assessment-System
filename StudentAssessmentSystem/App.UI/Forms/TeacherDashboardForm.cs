using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class TeacherDashboardForm : PageForm
    {
        public TeacherDashboardForm()
        {
            SetHeader("IT 13 - Computer Programming 2 (C#)", "Assigned Sections: BSIT 1-A (42), BSIT 1-B (24), BSIT 1-C (34)",
                UiFactory.NavButton("Create Test", "TestCreationWizardForm", ButtonKind.Primary));
            AddBody(UiFactory.Stats(UiFactory.Stat("Active Tests", "3"), UiFactory.Stat("Questions in Bank", "214"),
                UiFactory.Stat("Average Score", "78.4%"), UiFactory.Stat("Flagged Items", "4", "Review recommended", Theme.DangerText)));
            DataGridView upcoming = UiFactory.Grid(new[] { "Title", "Section", "Schedule", "Status" },
                new object[] { "Midterm Exam - Control Structures", "BSIT 1-A", "Nov 27, 10:00 AM", "Open" },
                new object[] { "Quiz 3 - Loops", "BSIT 1-B", "Nov 30, 1:30 PM", "Scheduled" },
                new object[] { "Lab Assessment", "BSIT 1-C", "Dec 02, 9:00 AM", "Draft" });
            AddBody(UiFactory.Card("Upcoming Tests", UiFactory.Stack(upcoming, UiFactory.NavButton("View All Tests", "TestListForm")), 280));
            DataGridView results = UiFactory.Grid(new[] { "Test", "Section", "Submitted", "Average" },
                new object[] { "Midterm Exam", "BSIT 1-A", "42 / 42", "78.4%" },
                new object[] { "Quiz 2", "BSIT 1-B", "24 / 24", "81.2%" },
                new object[] { "Diagnostic Test", "BSIT 1-C", "32 / 34", "72.6%" });
            Control alerts = UiFactory.Stack(UiFactory.Label("Item 12 - D = 0.08 - Discard (Poor)", false, Theme.DangerText),
                UiFactory.Label("Item 5 - D = 0.259 - Revise (Marginal)", false, Theme.WarningText),
                UiFactory.Label("Item 19 - D = 0.14 - Discard (Poor)", false, Theme.DangerText),
                UiFactory.NavButton("View Item Analysis", "ItemAnalysisViewerForm"));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Recent Results", UiFactory.Stack(results, UiFactory.NavButton("View Results", "TestResultsForm"))),
                UiFactory.Card("Item Analysis Alerts", alerts), 63F, 300));
        }
    }
}

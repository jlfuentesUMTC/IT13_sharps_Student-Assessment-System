using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class TestListForm : PageForm
    {
        public TestListForm()
        {
            SetHeader("Tests & Assessments", "Create, duplicate, and assign tests to BSIT sections.");
            FlowLayoutPanel filters = UiFactory.Row(UiFactory.Combo("All Subjects", "IT 13"),
                UiFactory.Combo("All Types", "Quiz", "Exam", "Diagnostic", "Practice"),
                UiFactory.Combo("All Status", "Draft", "Scheduled", "Open", "Closed"));
            FlowLayoutPanel actions = UiFactory.Row(UiFactory.NavButton("Create Test", "TestCreationWizardForm", ButtonKind.Primary),
                UiFactory.Button("Edit"), UiFactory.Button("Duplicate"), UiFactory.Button("Delete", ButtonKind.Danger),
                UiFactory.NavButton("Assign", "TestAssignmentSettingsForm"));
            DataGridView grid = UiFactory.Grid(new[] { "Title", "Type", "Items", "Total Points", "Time Limit", "Status", "Last Modified" },
                new object[] { "Midterm Exam - Control Structures", "Exam", 40, 50, "60 min", "Open", "Nov 26, 2026" },
                new object[] { "Quiz 3 - Loops", "Quiz", 20, 20, "30 min", "Scheduled", "Nov 25, 2026" },
                new object[] { "Diagnostic Test - OOP Basics", "Diagnostic", 25, 25, "45 min", "Draft", "Nov 22, 2026" },
                new object[] { "Quiz 2 - Variables and Data Types", "Quiz", 20, 20, "30 min", "Closed", "Oct 18, 2026" });
            AddBody(UiFactory.Card("Assessment List", UiFactory.Stack(filters, actions, grid), 470));
        }
    }
}

using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class TestAdministrationPanelForm : PageForm
    {
        public TestAdministrationPanelForm()
        {
            SetHeader("Test Administration", "Monitor the live assessment session.");
            Label open = new Label(); UiHelper.Pill(open, "Open", PillKind.Success);
            Control header = UiFactory.Stack(UiFactory.Row(UiFactory.Label("Midterm Exam - Control Structures", true), open),
                UiFactory.Label("Section: BSIT 1-A (42 students) - Overall Time Remaining: 00:34:18", true),
                UiFactory.Label("Not Started 6  |  In Progress 20  |  Submitted 16", false, Theme.Muted),
                UiFactory.Row(UiFactory.Button("Start Test", ButtonKind.Primary), UiFactory.Button("Close Test", ButtonKind.Danger, delegate
                { if (Confirm("Close this test for all students?")) SampleAction("Test closed"); })));
            AddBody(UiFactory.Card("Live Session", header, 190));
            DataGridView roster = UiFactory.Grid(new[] { "Student No.", "Name", "Status", "Progress", "Time Remaining", "Submitted At" },
                new object[] { "2026-01452", "Torres, Miguel", "Submitted", "40 / 40", "-", "10:42 AM" },
                new object[] { "2026-01451", "Mendoza, Clarisse", "In Progress", "28 / 40", "00:34:18", "-" },
                new object[] { "2026-01450", "Aquino, Joshua", "Auto-Submitted", "34 / 40", "-", "10:38 AM" },
                new object[] { "2026-01448", "Abad, Patricia", "Not Started", "0 / 40", "60:00", "-" });
            AddBody(UiFactory.Card("Student Roster (BSIT 1-A)", UiFactory.Stack(UiFactory.Row(UiFactory.Button("Refresh")), roster), 390));
        }
    }
}

using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class TeacherAssignmentForm : PageForm
    {
        public TeacherAssignmentForm()
        {
            SetHeader("Assign Teachers to Sections", "Select a teacher and section, then click Assign or Unassign.", UiFactory.Combo("1st Semester, AY 2026-2027"), UiFactory.Combo("IT 13"));
            DataGridView teachers = UiFactory.Grid(new[] { "Name", "Department", "Assigned Sections" },
                new object[] { "Ms. Andrea Santos", "IT Department", 3 }, new object[] { "Engr. Paolo Bautista", "IT Department", 2 }, new object[] { "Prof. Liza Villanueva", "CS Department", 2 });
            DataGridView sections = UiFactory.Grid(new[] { "Section", "Subject", "Assigned Teacher" },
                new object[] { "BSIT 1-A", "IT 13", "Ms. Andrea Santos" }, new object[] { "BSIT 1-B", "IT 13", "Ms. Andrea Santos" }, new object[] { "BSIT 1-C", "IT 13", "Ms. Andrea Santos" });
            Control middle = UiFactory.Stack(UiFactory.Button("Assign ->", ButtonKind.Primary), UiFactory.Button("<- Unassign"));
            TableLayoutPanel assignment = new TableLayoutPanel { ColumnCount = 3, RowCount = 1, Height = 330 };
            assignment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44)); assignment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12)); assignment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));
            assignment.Controls.Add(UiFactory.Card("Teachers", teachers), 0, 0); assignment.Controls.Add(middle, 1, 0); assignment.Controls.Add(UiFactory.Card("Sections", sections), 2, 0); AddBody(assignment);
            AddBody(UiFactory.Card("Current Assignments Summary", UiFactory.Row(
                UiFactory.Label("BSIT 1-A (42 students)\nMs. Andrea Santos\nAssigned", true), UiFactory.Label("BSIT 1-B (24 students)\nMs. Andrea Santos\nAssigned", true),
                UiFactory.Label("BSIT 1-C (34 students)\nMs. Andrea Santos\nAssigned", true)), 130));
        }
    }
}

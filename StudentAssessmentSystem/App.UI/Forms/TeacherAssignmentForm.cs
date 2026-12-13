using System.Windows.Forms;
using App.UI.Controls;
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

            teachers.ScrollBars = ScrollBars.Both;
            teachers.Columns[0].FillWeight = 44;
            teachers.Columns[1].FillWeight = 34;
            teachers.Columns[2].FillWeight = 22;
            sections.ScrollBars = ScrollBars.Both;
            sections.Columns[0].FillWeight = 28;
            sections.Columns[1].FillWeight = 22;
            sections.Columns[2].FillWeight = 50;

            Button assignButton = UiFactory.Button("Assign ->", ButtonKind.Primary);
            Button unassignButton = UiFactory.Button("<- Unassign");
            assignButton.AutoSize = false;
            unassignButton.AutoSize = false;
            assignButton.Dock = DockStyle.Fill;
            unassignButton.Dock = DockStyle.Fill;
            assignButton.Margin = new Padding(8, 0, 8, 8);
            unassignButton.Margin = new Padding(8, 0, 8, 0);

            TableLayoutPanel middle = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 4,
                Dock = DockStyle.Fill,
                Margin = new Padding(8, 0, 8, 0),
                Padding = Padding.Empty
            };
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            middle.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            middle.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            middle.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            middle.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            middle.Controls.Add(assignButton, 0, 1);
            middle.Controls.Add(unassignButton, 0, 2);

            CardPanel teachersCard = UiFactory.Card("Teachers", teachers);
            CardPanel sectionsCard = UiFactory.Card("Sections", sections);
            teachersCard.Dock = DockStyle.Fill;
            sectionsCard.Dock = DockStyle.Fill;
            teachersCard.Margin = new Padding(0, 0, 8, 0);
            sectionsCard.Margin = new Padding(8, 0, 0, 0);

            TableLayoutPanel assignment = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 1,
                Height = 390,
                Margin = new Padding(0, 0, 0, 16),
                Padding = Padding.Empty
            };
            assignment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42.5F));
            assignment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            assignment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42.5F));
            assignment.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            assignment.Controls.Add(teachersCard, 0, 0);
            assignment.Controls.Add(middle, 1, 0);
            assignment.Controls.Add(sectionsCard, 2, 0);
            AddBody(assignment);
            AddBody(UiFactory.Card("Current Assignments Summary", UiFactory.Row(
                UiFactory.Label("BSIT 1-A (42 students)\nMs. Andrea Santos\nAssigned", true), UiFactory.Label("BSIT 1-B (24 students)\nMs. Andrea Santos\nAssigned", true),
                UiFactory.Label("BSIT 1-C (34 students)\nMs. Andrea Santos\nAssigned", true)), 130));
        }
    }
}

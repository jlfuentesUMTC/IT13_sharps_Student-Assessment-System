using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class SectionManagementForm : PageForm
    {
        private readonly ListBox available = new ListBox();
        private readonly ListBox enrolled = new ListBox();
        private readonly Label count = new Label();
        public SectionManagementForm()
        {
            SetHeader("Sections & Enrollment", "Select a section to manage enrolled students.", UiFactory.Combo("IT 13"), UiFactory.Combo("1st Semester, AY 2026-2027"));
            DataGridView sections = UiFactory.Grid(new[] { "Section", "Subject", "Teacher", "Enrolled" },
                new object[] { "BSIT 1-A", "IT 13", "Ms. Andrea Santos", 42 }, new object[] { "BSIT 1-B", "IT 13", "Ms. Andrea Santos", 24 },
                new object[] { "BSIT 1-C", "IT 13", "Ms. Andrea Santos", 34 });
            Control left = UiFactory.Stack(UiFactory.Button("Add Section", ButtonKind.Primary), sections);
            available.Items.AddRange(new object[] { "2026-01501 - Alcantara, Kevin", "2026-01504 - Bautista, Denise", "2026-01509 - Castillo, Marco", "2026-01512 - Del Rosario, Bea", "2026-01518 - Evangelista, Ryan" });
            enrolled.Items.AddRange(new object[] { "2026-01452 - Torres, Miguel", "2026-01451 - Mendoza, Clarisse", "2026-01450 - Aquino, Joshua", "2026-01448 - Abad, Patricia" });
            available.Width = 220; available.Height = 220; enrolled.Width = 220; enrolled.Height = 220;
            UiHelper.Pill(count, "42 Enrolled", PillKind.Info);
            Control middle = UiFactory.Stack(UiFactory.Button("Add ->", ButtonKind.Primary, delegate { MoveStudent(available, enrolled); }),
                UiFactory.Button("<- Remove", ButtonKind.Secondary, delegate { MoveStudent(enrolled, available); }));
            TableLayoutPanel enrollment = new TableLayoutPanel { ColumnCount = 3, RowCount = 1, Dock = DockStyle.Fill };
            enrollment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43)); enrollment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14)); enrollment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43));
            enrollment.Controls.Add(UiFactory.Stack(UiFactory.Label("Available Students", true), UiFactory.TextBox("Search...", 200), available), 0, 0);
            enrollment.Controls.Add(middle, 1, 0); enrollment.Controls.Add(UiFactory.Stack(UiFactory.Row(UiFactory.Label("Enrolled Students", true), count), UiFactory.TextBox("Search...", 200), enrolled), 2, 0);
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Sections", left), UiFactory.Card("Enrollment: BSIT 1-A", enrollment), 38F, 430));
        }

        private void MoveStudent(ListBox from, ListBox to)
        {
            if (from.SelectedItem == null) return; object item = from.SelectedItem; from.Items.Remove(item); to.Items.Add(item);
            count.Text = (38 + enrolled.Items.Count) + " Enrolled";
        }
    }
}

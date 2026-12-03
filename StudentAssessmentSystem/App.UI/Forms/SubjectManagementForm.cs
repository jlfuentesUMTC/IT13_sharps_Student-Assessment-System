using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class SubjectManagementForm : PageForm
    {
        public SubjectManagementForm()
        {
            SetHeader("Subjects & Courses", "Manage course catalog entries and unit credits.");
            DataGridView subjects = UiFactory.Grid(new[] { "Subject Code", "Title", "Description", "Units" },
                new object[] { "IT 13", "Computer Programming 2 (C#)", "Intermediate programming and assessment", 3 },
                new object[] { "IT 11", "Computer Programming 1", "Programming fundamentals", 3 },
                new object[] { "IT 12", "Data Structures and Algorithms", "Core structures and algorithms", 3 });
            Control list = UiFactory.Stack(UiFactory.Row(UiFactory.TextBox("Search subjects...", 220), UiFactory.Button("Add", ButtonKind.Primary), UiFactory.Button("Edit"), UiFactory.Button("Delete", ButtonKind.Danger)), subjects);
            NumericUpDown units = new NumericUpDown { Minimum = 1, Maximum = 6, Value = 3 };
            Control editor = UiFactory.Stack(UiFactory.Field("Subject code", UiFactory.TextBox("IT 13")), UiFactory.Field("Title", UiFactory.TextBox("Computer Programming 2 (C#)")),
                UiFactory.Field("Description", UiFactory.TextBox("Intermediate programming and assessment", 260, true)), UiFactory.Field("Units", units),
                UiFactory.Row(UiFactory.Button("Cancel"), UiFactory.Button("Save", ButtonKind.Primary)));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Course Catalog", list), UiFactory.Card("Subject Details", editor), 66F, 420));
        }
    }
}

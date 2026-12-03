using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class StudentInformationForm : PageForm
    {
        public StudentInformationForm()
        {
            SetHeader("Student Directory", "Maintain student records, contact information, and linked user accounts.");
            DataGridView students = UiFactory.Grid(new[] { "Student No.", "Last Name", "First Name", "Section", "Email", "Contact No.", "Linked Account" },
                new object[] { "2026-01452", "Torres", "Miguel", "BSIT 1-A", "miguel.torres@umindanao.edu.ph", "0917-123-4567", "2026-01452" },
                new object[] { "2026-01451", "Mendoza", "Clarisse", "BSIT 1-A", "clarisse.mendoza@umindanao.edu.ph", "0917-222-1122", "2026-01451" },
                new object[] { "2026-01450", "Aquino", "Joshua", "BSIT 1-A", "joshua.aquino@umindanao.edu.ph", "0917-333-2233", "2026-01450" },
                new object[] { "2026-01448", "Abad", "Patricia", "BSIT 1-A", "patricia.abad@umindanao.edu.ph", "0917-444-3344", "2026-01448" });
            Control list = UiFactory.Stack(UiFactory.Row(UiFactory.TextBox("Search students...", 220), UiFactory.Combo("All Sections", "BSIT 1-A", "BSIT 1-B", "BSIT 1-C"),
                UiFactory.Button("Add", ButtonKind.Primary), UiFactory.Button("Edit")), students);
            Control editor = UiFactory.Stack(UiFactory.Field("Student number", UiFactory.TextBox("2026-01452")),
                UiFactory.Row(UiFactory.Field("First name", UiFactory.TextBox("Miguel", 130)), UiFactory.Field("Middle name", UiFactory.TextBox("", 130))),
                UiFactory.Field("Last name", UiFactory.TextBox("Torres")), UiFactory.Field("Email", UiFactory.TextBox("miguel.torres@umindanao.edu.ph")),
                UiFactory.Field("Contact no.", UiFactory.TextBox("0917-123-4567")), UiFactory.Field("Address", UiFactory.TextBox("Tagum City", 260, true)),
                UiFactory.Field("Linked account", UiFactory.Combo("2026-01452", "None")), UiFactory.Row(UiFactory.Button("Cancel"), UiFactory.Button("Save", ButtonKind.Primary)));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Students", list), UiFactory.Card("Student Details", editor), 68F, 540));
        }
    }
}

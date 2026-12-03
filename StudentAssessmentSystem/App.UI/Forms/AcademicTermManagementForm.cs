using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class AcademicTermManagementForm : PageForm
    {
        public AcademicTermManagementForm()
        {
            SetHeader("Academic Terms", "Define semester schedules and set the active term for UM Tagum College.");
            DataGridView terms = UiFactory.Grid(new[] { "Term Name", "Academic Year", "Start Date", "End Date", "Status" },
                new object[] { "1st Semester", "AY 2026-2027", "Aug 11, 2026", "Dec 19, 2026", "Current" },
                new object[] { "2nd Semester", "AY 2026-2027", "Jan 11, 2027", "May 22, 2027", "Upcoming" },
                new object[] { "Summer Term", "AY 2025-2026", "Jun 01, 2026", "Jul 24, 2026", "Ended" });
            Control list = UiFactory.Stack(UiFactory.Row(UiFactory.Button("Add", ButtonKind.Primary), UiFactory.Button("Edit"), UiFactory.Button("Set as Current")), terms);
            Control editor = UiFactory.Stack(UiFactory.Field("Term name", UiFactory.TextBox("1st Semester")), UiFactory.Field("Academic year", UiFactory.TextBox("AY 2026-2027")),
                UiFactory.Field("Start date", new DateTimePicker()), UiFactory.Field("End date", new DateTimePicker()),
                UiFactory.Row(UiFactory.Button("Cancel"), UiFactory.Button("Save", ButtonKind.Primary)));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Term List", list), UiFactory.Card("Edit Term", editor), 67F, 400));
        }
    }
}

using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class TestAssignmentSettingsForm : PageForm
    {
        public override string NavKey { get { return "TestListForm"; } }
        public TestAssignmentSettingsForm()
        {
            SetHeader("Assign Test", "Choose sections, schedule, and delivery settings.");
            Label ready = new Label(); UiHelper.Pill(ready, "Ready to Assign", PillKind.Success);
            AddBody(UiFactory.Card("Midterm Exam - Control Structures", UiFactory.Stack(
                UiFactory.Label("IT 13 - Computer Programming 2 (C#) - Exam - 40 items - 50 points - 60 minutes", false, Theme.Muted), ready), 105));
            CheckedListBox sections = new CheckedListBox { Height = 120, Dock = DockStyle.Fill };
            sections.Items.AddRange(new object[] { "BSIT 1-A (42 students)", "BSIT 1-B (24 students)", "BSIT 1-C (34 students)" });
            sections.SetItemChecked(0, true);
            DateTimePicker start = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "MM/dd/yyyy, hh:mm tt", Width = 220 };
            DateTimePicker end = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "MM/dd/yyyy, hh:mm tt", Width = 220 };
            Control schedule = UiFactory.Stack(UiFactory.Field("Start", start), UiFactory.Field("End", end));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Sections", sections, 220), UiFactory.Card("Schedule", schedule, 220), 55F, 240));
            Control settings = UiFactory.Stack(new CheckBox { Text = "Randomize questions", Checked = true, AutoSize = true },
                new CheckBox { Text = "Randomize choices", Checked = true, AutoSize = true },
                new CheckBox { Text = "Show correct answers after submission", AutoSize = true },
                new CheckBox { Text = "Allow answer review", Checked = true, AutoSize = true });
            AddBody(UiFactory.Card("Test Settings", settings, 180));
            AddBody(UiFactory.Row(UiFactory.NavButton("Cancel", "TestListForm"), UiFactory.Button("Assign Test", ButtonKind.Primary, delegate
            { ShowInfo("Test assigned (sample)." ); MainForm.Current.ShowPage("TestListForm"); })));
        }
    }
}

using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class TestInstructionsForm : PageForm
    {
        public override string NavKey { get { return "AvailableTestsForm"; } }

        public TestInstructionsForm()
        {
            SetHeader("Test Instructions", "Review all instructions before beginning.");
            Label warning = UiFactory.Label("The timer starts when you click Begin Test. The test submits automatically when time expires.", true, Theme.WarningText);
            warning.BackColor = Theme.WarningBack; warning.Padding = new Padding(10);
            CheckBox read = new CheckBox { Text = "I have read the instructions.", AutoSize = true, Font = Theme.Bold };
            Button begin = UiFactory.Button("Begin Test", ButtonKind.Primary, delegate { MainForm.Current.ShowDialogByName("TestTakingForm"); });
            begin.Enabled = false; read.CheckedChanged += delegate { begin.Enabled = read.Checked; };
            Control details = UiFactory.Stack(UiFactory.Label("Midterm Exam - Control Structures", true),
                UiFactory.Label("IT 13 - Computer Programming 2 (C#) - Instructor: Ms. Andrea Santos", false, Theme.Muted),
                UiFactory.Row(UiFactory.Label("Items: 40", true), UiFactory.Label("Time Limit: 60 minutes", true),
                    UiFactory.Label("Passing Score: 75%", true), UiFactory.Label("Total Points: 50", true)),
                UiFactory.Label("Instructions", true), UiFactory.Label("Choose the best answer for every question. You may move between questions before submitting."),
                warning, read, UiFactory.Row(UiFactory.NavButton("Back", "AvailableTestsForm"), begin));
            AddBody(UiFactory.Card("Before You Begin", details, 370));
        }
    }
}

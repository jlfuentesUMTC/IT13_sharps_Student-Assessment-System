using System;
using System.Drawing;
using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class TestCreationWizardForm : PageForm
    {
        public override string NavKey { get { return "TestListForm"; } }
        private readonly Panel[] steps = new Panel[4];
        private readonly Label[] stepLabels = new Label[4];
        private readonly Button backButton;
        private readonly Button nextButton;
        private int step = 1;

        public TestCreationWizardForm()
        {
            SetHeader("Create Test", "Build an assessment in four guided steps.");
            FlowLayoutPanel stepBar = UiFactory.Row();
            string[] names = { "1  Test Details", "2  Select Questions", "3  Points and Totals", "4  Review and Save" };
            for (int i = 0; i < 4; i++) { stepLabels[i] = UiFactory.Label(names[i], true); stepLabels[i].Padding = new Padding(10); stepBar.Controls.Add(stepLabels[i]); }
            AddBody(stepBar);
            Panel host = new Panel { Height = 450, BackColor = Color.White };
            for (int i = 0; i < 4; i++) { steps[i] = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) }; host.Controls.Add(steps[i]); }
            BuildSteps(); AddBody(host);
            backButton = UiFactory.Button("Back", ButtonKind.Secondary, delegate { ShowStep(step - 1); });
            nextButton = UiFactory.Button("Next", ButtonKind.Primary, delegate
            {
                if (step == 4) { ShowInfo("Test saved (sample)." ); MainForm.Current.ShowPage("TestListForm"); }
                else ShowStep(step + 1);
            });
            AddBody(UiFactory.Row(UiFactory.NavButton("Cancel", "TestListForm"), backButton, nextButton));
            ShowStep(1);
        }

        private void BuildSteps()
        {
            steps[0].Controls.Add(UiFactory.Stack(UiFactory.Field("Title", UiFactory.TextBox("Midterm Exam - Control Structures", 420)),
                UiFactory.Field("Description", UiFactory.TextBox("Assesses conditional and selection statements.", 520, true)),
                UiFactory.Row(UiFactory.Field("Subject", UiFactory.Combo("IT 13 - Computer Programming 2")), UiFactory.Field("Test type", UiFactory.Combo("Exam", "Quiz", "Diagnostic", "Practice"))),
                UiFactory.Row(UiFactory.Field("Time limit (minutes)", new NumericUpDown { Value = 60, Maximum = 240 }), UiFactory.Field("Passing score (%)", new NumericUpDown { Value = 75, Maximum = 100 })),
                UiFactory.Field("Instructions", UiFactory.TextBox("Choose the best answer for every question.", 520, true))));
            DataGridView selectGrid = UiFactory.Grid(new[] { "Select", "ID", "Question", "Topic", "Difficulty", "Cognitive Level", "Points" },
                new object[] { true, "Q-001", "Which type stores whole numbers?", "Variables", "Easy", "Remember", 1 },
                new object[] { true, "Q-005", "Trace the switch output.", "Control Structures", "Average", "Apply", 1 },
                new object[] { true, "Q-012", "Trace the nested loop.", "Loops", "Difficult", "Analyze", 2 });
            steps[1].Controls.Add(UiFactory.Stack(UiFactory.Row(UiFactory.TextBox("Search...", 200), UiFactory.Combo("All Topics"), UiFactory.Combo("All Difficulties"), UiFactory.Combo("All Cognitive Levels"), UiFactory.Button("Clear Filters")),
                UiFactory.Row(UiFactory.Label("40 questions selected", true), UiFactory.Button("Select All on Page")), selectGrid));
            DataGridView pointsGrid = UiFactory.Grid(new[] { "No.", "Question", "Topic", "Difficulty", "Points" },
                new object[] { 1, "Which type stores whole numbers?", "Variables", "Easy", 1 },
                new object[] { 2, "Trace the switch output.", "Control Structures", "Average", 1 },
                new object[] { 3, "Trace the nested loop.", "Loops", "Difficult", 2 });
            pointsGrid.ReadOnly = false;
            steps[2].Controls.Add(UiFactory.Stack(UiFactory.Label("Number of Items: 40  |  Total Points: 50", true), pointsGrid));
            DataGridView review = UiFactory.Grid(new[] { "No.", "Question", "Topic", "Difficulty", "Points" },
                new object[] { 1, "Which type stores whole numbers?", "Variables", "Easy", 1 },
                new object[] { 2, "Trace the switch output.", "Control Structures", "Average", 1 },
                new object[] { 3, "Trace the nested loop.", "Loops", "Difficult", 2 });
            steps[3].Controls.Add(UiFactory.Stack(UiFactory.Row(UiFactory.Label("Test Details: Midterm Exam - Control Structures", true),
                UiFactory.Label("Totals: 40 items / 50 points", true), UiFactory.Label("Difficulty Mix: Easy 12 / Average 20 / Difficult 8", true)), review));
        }

        private void ShowStep(int value)
        {
            if (value < 1 || value > 4) return; step = value;
            for (int i = 0; i < 4; i++)
            {
                steps[i].Visible = i == step - 1;
                stepLabels[i].ForeColor = i <= step - 1 ? Theme.Primary : Theme.Muted;
                stepLabels[i].BackColor = i == step - 1 ? Theme.PrimaryLight : Theme.Background;
            }
            steps[step - 1].BringToFront();
            if (backButton != null) backButton.Enabled = step > 1;
            if (nextButton != null) nextButton.Text = step == 4 ? "Save Test" : "Next";
        }
    }
}

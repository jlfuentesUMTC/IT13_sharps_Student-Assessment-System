using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.Models.Tests;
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
        private readonly TextBox titleBox = UiFactory.TextBox("", 420);
        private readonly TextBox descriptionBox = UiFactory.TextBox("", 520, true);
        private readonly TextBox instructionsBox = UiFactory.TextBox("Choose the best answer for every question.", 520, true);
        private readonly ComboBox subjectBox = UiFactory.Combo();
        private readonly ComboBox typeBox = UiFactory.Combo("Exam", "Quiz", "Diagnostic", "Practice");
        private readonly NumericUpDown minutesBox = new NumericUpDown { Value = 60, Maximum = 240, Minimum = 1 };
        private readonly NumericUpDown passingBox = new NumericUpDown { Value = 75, Maximum = 100 };
        private readonly DataGridView questionGrid = UiFactory.Grid(new[] { "Question", "Topic", "Difficulty", "Cognitive Level", "Points" });
        private List<MultipleChoiceQuestion> questions = new List<MultipleChoiceQuestion>();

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
                if (step == 4) SaveTest();
                else ShowStep(step + 1);
            });
            AddBody(UiFactory.Row(UiFactory.NavButton("Cancel", "TestListForm"), backButton, nextButton));
            ShowStep(1);
            Load += delegate { LoadData(); };
        }

        private void BuildSteps()
        {
            steps[0].Controls.Add(UiFactory.Stack(UiFactory.Field("Title", titleBox), UiFactory.Field("Description", descriptionBox),
                UiFactory.Row(UiFactory.Field("Subject", subjectBox), UiFactory.Field("Test type", typeBox)),
                UiFactory.Row(UiFactory.Field("Time limit (minutes)", minutesBox), UiFactory.Field("Passing score (%)", passingBox)),
                UiFactory.Field("Instructions", instructionsBox)));
            questionGrid.ReadOnly = false;
            questionGrid.Columns.Insert(0, new DataGridViewCheckBoxColumn { HeaderText = "Select", Name = "Selected", FillWeight = 18 });
            steps[1].Controls.Add(UiFactory.Stack(UiFactory.Row(UiFactory.TextBox("Search...", 200), UiFactory.Combo("All Topics"), UiFactory.Combo("All Difficulties"), UiFactory.Combo("All Cognitive Levels"), UiFactory.Button("Clear Filters")),
                UiFactory.Row(UiFactory.Label("Select one or more questions", true)), questionGrid));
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

        private void LoadData()
        {
            try
            {
                passingBox.Value = System.Math.Max(passingBox.Minimum,
                    System.Math.Min(passingBox.Maximum,
                        Convert.ToDecimal(AppServices.Configuration.GetSettings().PassingScore)));
                foreach (LookupItem subject in AppServices.Tests.GetSubjects()) subjectBox.Items.Add(subject);
                if (subjectBox.Items.Count > 0) subjectBox.SelectedIndex = 0;
                questions = AppServices.Questions.GetAll();
                foreach (MultipleChoiceQuestion question in questions)
                {
                    int row = questionGrid.Rows.Add(false, question.QuestionText, question.TopicName, question.Difficulty, question.CognitiveLevel, question.Points);
                    questionGrid.Rows[row].Tag = question.QuestionId;
                }
            }
            catch (Exception ex) { ShowError("Unable to load wizard data.\n\n" + ex.Message); }
        }

        private void SaveTest()
        {
            try
            {
                var ids = new List<int>();
                foreach (DataGridViewRow row in questionGrid.Rows)
                    if (Convert.ToBoolean(row.Cells[0].Value)) ids.Add(Convert.ToInt32(row.Tag));
                var test = new Test { SubjectId = subjectBox.SelectedItem == null ? 0 : ((LookupItem)subjectBox.SelectedItem).Id,
                    Title = titleBox.Text.Trim(), Description = descriptionBox.Text.Trim(), TestType = Convert.ToString(typeBox.SelectedItem),
                    DurationMinutes = Convert.ToInt32(minutesBox.Value), PassingScore = Convert.ToDouble(passingBox.Value),
                    Instructions = instructionsBox.Text.Trim(), Status = "Draft" };
                AppServices.Tests.Save(test, ids, AppSession.Instance.UserId);
                ShowInfo("Test saved as Draft."); MainForm.Current.ShowPage("TestListForm");
            }
            catch (Exception ex) { ShowError("Unable to save the test.\n\n" + ex.Message); }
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

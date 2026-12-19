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
    // Show the test creation wizard screen.
    public class TestCreationWizardForm : PageForm
    {
        public override string NavKey
        {
            get
            {
                return "TestListForm";
            }
        }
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
        private readonly DataGridView questionGrid = UiFactory.Grid(new[] { "Question", "Subject / Topic", "Difficulty", "Cognitive Level", "Points" });
        private readonly DataGridView pointsGrid = UiFactory.Grid(new[] { "No.", "Question", "Subject / Topic", "Difficulty", "Points" });
        private readonly DataGridView reviewGrid = UiFactory.Grid(new[] { "No.", "Question", "Subject / Topic", "Difficulty", "Points" });
        private readonly Label selectionLabel = UiFactory.Label("0 questions selected", true);
        private readonly Label totalsLabel = UiFactory.Label("No questions selected.", true);
        private bool bulkSelecting;
        private readonly Label reviewDetails = UiFactory.Label(string.Empty, true);
        private readonly TextBox searchBox = UiFactory.TextBox(string.Empty, 200);
        private readonly ComboBox topicFilter = UiFactory.Combo("All Topics");
        private readonly ComboBox difficultyFilter = UiFactory.Combo("All Difficulties", "Easy", "Average", "Difficult");
        private readonly ComboBox cognitiveFilter = UiFactory.Combo("All Cognitive Levels", "Remember", "Understand", "Apply", "Analyze", "Evaluate", "Create");
        private List<MultipleChoiceQuestion> questions = new List<MultipleChoiceQuestion>();

        // Set up the test creation wizard.
        public TestCreationWizardForm()
        {
            SetHeader("Create Test", "Build an assessment in four guided steps.");
            FlowLayoutPanel stepBar = UiFactory.Row();
            string[] names = { "1  Test Details", "2  Select Questions", "3  Points and Totals", "4  Review and Save" };
            // Process the items in order.
            for (int i = 0; i < 4; i++)
            {
                stepLabels[i] = UiFactory.Label(names[i], true);
                stepLabels[i].Padding = new Padding(10);
                stepBar.Controls.Add(stepLabels[i]);
            }
            AddBody(stepBar);
            Panel host = new Panel { Height = 450, BackColor = Color.White };
            // Process the items in order.
            for (int i = 0; i < 4; i++)
            {
                steps[i] = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
                host.Controls.Add(steps[i]);
            }
            BuildSteps();
            AddBody(host);
            backButton = UiFactory.Button("Back", ButtonKind.Secondary, delegate
            {
                ShowStep(step - 1);
            });
            nextButton = UiFactory.Button("Next", ButtonKind.Primary, delegate
            {
                if (step == 4)
                    SaveTest();
                else
                {
                    if (step == 2)
                    {
                        CommitQuestionSelection();
                        if (SelectedQuestions().Count == 0)
                        {
                            ShowError("Select at least one question for this subject.");
                            return;
                        }
                    }
                    ShowStep(step + 1);
                }
            });
            AddBody(UiFactory.Row(UiFactory.NavButton("Cancel", "TestListForm"), backButton, nextButton));
            ShowStep(1);
            // Handle the load event.
            Load += delegate
            {
                LoadData();
            };
        }

        // Build steps.
        private void BuildSteps()
        {
            steps[0].Controls.Add(UiFactory.Stack(UiFactory.Field("Title", titleBox), UiFactory.Field("Description", descriptionBox),
                UiFactory.Row(UiFactory.Field("Subject", subjectBox), UiFactory.Field("Test type", typeBox)),
                UiFactory.Row(UiFactory.Field("Time limit (minutes)", minutesBox), UiFactory.Field("Passing score (%)", passingBox)),
                UiFactory.Field("Instructions", instructionsBox)));
            // The normal grid factory is read-only; make only the checkbox
            // editable and give it a reliable visible click/keyboard target.
            questionGrid.ReadOnly = false;
            // Process each column.
            foreach (DataGridViewColumn column in questionGrid.Columns)
                column.ReadOnly = true;
            var selectionColumn = new DataGridViewCheckBoxColumn
            {
                HeaderText = "Select", Name = "Selected", ReadOnly = false,
                ThreeState = false, TrueValue = true, FalseValue = false,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 82, MinimumWidth = 72
            };
            selectionColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            selectionColumn.DefaultCellStyle.Padding = Padding.Empty;
            selectionColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            questionGrid.Columns.Insert(0, selectionColumn);
            selectionColumn.ReadOnly = false;
            questionGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            questionGrid.EditMode = DataGridViewEditMode.EditOnEnter;
            // Handle the question grid current cell dirty state changed event.
            questionGrid.CurrentCellDirtyStateChanged += delegate
            {
                if (questionGrid.IsCurrentCellDirty && questionGrid.CurrentCell is DataGridViewCheckBoxCell)
                    questionGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            // Handle the question grid cell value changed event.
            questionGrid.CellValueChanged += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (!bulkSelecting && e.RowIndex >= 0 && e.ColumnIndex == selectionColumn.Index)
                    UpdateSelectionCount();
            };

            steps[1].Controls.Add(UiFactory.GridStack(UiFactory.Row(searchBox, topicFilter, difficultyFilter, cognitiveFilter,
                UiFactory.Button("Clear Filters", ButtonKind.Secondary, delegate
                {
                    ClearFilters();
                })),
                UiFactory.Row(selectionLabel,
                UiFactory.Button("Select Visible", ButtonKind.Secondary, delegate
                {
                    SetVisibleSelection(true);
                }),
                UiFactory.Button("Clear Selection", ButtonKind.Secondary, delegate
                {
                    SetVisibleSelection(false);
                })), questionGrid));
            pointsGrid.ReadOnly = true;
            reviewGrid.ReadOnly = true;
            steps[2].Controls.Add(UiFactory.GridStack(totalsLabel, pointsGrid));
            steps[3].Controls.Add(UiFactory.GridStack(reviewDetails, reviewGrid));

            // Handle the search box text changed event.
            searchBox.TextChanged += delegate
            {
                ApplyFilters();
            };
            // Handle the topic filter selected index changed event.
            topicFilter.SelectedIndexChanged += delegate
            {
                ApplyFilters();
            };
            // Handle the difficulty filter selected index changed event.
            difficultyFilter.SelectedIndexChanged += delegate
            {
                ApplyFilters();
            };
            // Handle the cognitive filter selected index changed event.
            cognitiveFilter.SelectedIndexChanged += delegate
            {
                ApplyFilters();
            };
            // Handle the subject box selected index changed event.
            subjectBox.SelectedIndexChanged += delegate
            {
                CommitQuestionSelection();
                LookupItem selected = subjectBox.SelectedItem as LookupItem;
                bulkSelecting = true;
                // Run the operation and handle any error.
                try
                {
                    // Process each row.
                    foreach (DataGridViewRow row in questionGrid.Rows)
                    {
                        if (row.IsNewRow || row.Tag == null)
                            continue;
                        MultipleChoiceQuestion question = questions.FirstOrDefault(q => q.QuestionId == Convert.ToInt32(row.Tag));
                        if (selected == null || question == null || question.SubjectId != selected.Id)
                            row.Cells["Selected"].Value = false;
                    }
                }
                // Clean up after the operation.
                finally
                {
                    bulkSelecting = false;
                }
                topicFilter.SelectedIndex = 0;
                ApplyFilters();
            };
        }

        // Load data.
        private void LoadData()
        {
            // Run the operation and handle any error.
            try
            {
                passingBox.Value = System.Math.Max(passingBox.Minimum,
                    System.Math.Min(passingBox.Maximum,
                    Convert.ToDecimal(AppServices.Configuration.GetSettings().PassingScore)));
                // Process each subject.
                foreach (LookupItem subject in AppServices.Tests.GetSubjects())
                    subjectBox.Items.Add(subject);
                if (subjectBox.Items.Count > 0)
                    subjectBox.SelectedIndex = 0;
                questions = AppServices.Questions.GetAll();
                // Process each topic.
                foreach (string topic in questions.Select(q => q.TopicName).Distinct().OrderBy(t => t))
                    topicFilter.Items.Add(topic);
                // Process each question.
                foreach (MultipleChoiceQuestion question in questions)
                {
                    int row = questionGrid.Rows.Add(false, question.QuestionText, question.TopicName, question.Difficulty, question.CognitiveLevel, question.Points);
                    questionGrid.Rows[row].Tag = question.QuestionId;
                }
                ApplyFilters();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to load wizard data.\n\n" + ex.Message);
            }
        }

        // Save test.
        private void SaveTest()
        {
            // Run the operation and handle any error.
            try
            {
                CommitQuestionSelection();
                List<int> ids = SelectedQuestions().Select(q => q.QuestionId).ToList();
                var test = new Test { SubjectId = subjectBox.SelectedItem == null ? 0 : ((LookupItem)subjectBox.SelectedItem).Id,
                    Title = titleBox.Text.Trim(), Description = descriptionBox.Text.Trim(), TestType = Convert.ToString(typeBox.SelectedItem),
                    DurationMinutes = Convert.ToInt32(minutesBox.Value), PassingScore = Convert.ToDouble(passingBox.Value),
                    Instructions = instructionsBox.Text.Trim(), Status = "Draft" };
                AppServices.Tests.Save(test, ids, AppSession.Instance.UserId);
                ShowInfo("Test saved as Draft.");
                MainForm.Current.ShowPage("TestListForm");
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to save the test.\n\n" + ex.Message);
            }
        }

        // Show step.
        private void ShowStep(int value)
        {
            if (value < 1 || value > 4)
                return;
            step = value;
            if (value >= 3)
                RefreshSelectionPreview();
            // Process the items in order.
            for (int i = 0; i < 4; i++)
            {
                steps[i].Visible = i == step - 1;
                stepLabels[i].ForeColor = i <= step - 1 ? Theme.Primary : Theme.Muted;
                stepLabels[i].BackColor = i == step - 1 ? Theme.PrimaryLight : Theme.Background;
            }
            steps[step - 1].BringToFront();
            if (backButton != null)
                backButton.Enabled = step > 1;
            if (nextButton != null)
                nextButton.Text = step == 4 ? "Save Test" : "Next";
        }

        // Clear filters.
        private void ClearFilters()
        {
            searchBox.Clear();
            topicFilter.SelectedIndex = 0;
            difficultyFilter.SelectedIndex = 0;
            cognitiveFilter.SelectedIndex = 0;
            ApplyFilters();
        }

        // Apply filters.
        private void ApplyFilters()
        {
            if (questionGrid.Rows.Count == 0)
            {
                UpdateSelectionCount();
                return;
            }
            CommitQuestionSelection();
            LookupItem subject = subjectBox.SelectedItem as LookupItem;
            string search = searchBox.Text.Trim();
            string topic = Convert.ToString(topicFilter.SelectedItem);
            string difficulty = Convert.ToString(difficultyFilter.SelectedItem);
            string cognitive = Convert.ToString(cognitiveFilter.SelectedItem);
            questionGrid.CurrentCell = null;
            // Process each row.
            foreach (DataGridViewRow row in questionGrid.Rows)
            {
                if (row.IsNewRow || row.Tag == null)
                    continue;
                MultipleChoiceQuestion question = questions.FirstOrDefault(q => q.QuestionId == Convert.ToInt32(row.Tag));
                row.Visible = question != null &&
                    subject != null && question.SubjectId == subject.Id &&
                    (string.IsNullOrWhiteSpace(search) || question.QuestionText.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) &&
                    (topic == "All Topics" || question.TopicName == topic) &&
                    (difficulty == "All Difficulties" || question.Difficulty == difficulty) &&
                    (cognitive == "All Cognitive Levels" || question.CognitiveLevel == cognitive);
            }
            UpdateSelectionCount();
        }

        // Handle commit question selection.
        private void CommitQuestionSelection()
        {
            if (questionGrid.IsCurrentCellDirty && questionGrid.CurrentCell is DataGridViewCheckBoxCell)
                questionGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            questionGrid.EndEdit();
        }

        // Update selection count.
        private void UpdateSelectionCount()
        {
            selectionLabel.Text = SelectedQuestions().Count + " question(s) selected";
        }

        // Select the currently visible rows, or clear all selected rows,
        // including those hidden by a filter. No filter resets existing checks.
        private void SetVisibleSelection(bool selected)
        {
            CommitQuestionSelection();
            LookupItem subject = subjectBox.SelectedItem as LookupItem;
            bulkSelecting = true;
            // Run the operation and handle any error.
            try
            {
                // Process each row.
                foreach (DataGridViewRow row in questionGrid.Rows)
                {
                    if (row.IsNewRow || row.Tag == null)
                        continue;
                    if (!selected)
                        row.Cells["Selected"].Value = false;
                    else if (row.Visible && subject != null)
                    {
                        MultipleChoiceQuestion question = questions.FirstOrDefault(q => q.QuestionId == Convert.ToInt32(row.Tag));
                        if (question != null && question.SubjectId == subject.Id)
                            row.Cells["Selected"].Value = true;
                    }
                }
            }
            // Clean up after the operation.
            finally
            {
                bulkSelecting = false;
            }
            UpdateSelectionCount();
        }

        // Handle selected questions.
        private List<MultipleChoiceQuestion> SelectedQuestions()
        {
            var selected = new List<MultipleChoiceQuestion>();
            LookupItem subject = subjectBox.SelectedItem as LookupItem;
            // Handle a missing subject.
            if (subject == null)
                return selected;
            // Process each row.
            foreach (DataGridViewRow row in questionGrid.Rows)
            {
                if (row.IsNewRow || row.Tag == null || !Convert.ToBoolean(row.Cells["Selected"].Value))
                    continue;
                MultipleChoiceQuestion question = questions.FirstOrDefault(q => q.QuestionId == Convert.ToInt32(row.Tag));
                if (question != null && question.SubjectId == subject.Id)
                    selected.Add(question);
            }
            return selected;
        }

        // Refresh selection preview.
        private void RefreshSelectionPreview()
        {
            CommitQuestionSelection();
            List<MultipleChoiceQuestion> selected = SelectedQuestions();
            pointsGrid.Rows.Clear();
            reviewGrid.Rows.Clear();
            int number = 1;
            // Process each question.
            foreach (MultipleChoiceQuestion question in selected)
            {
                object[] values = { number++, question.QuestionText, question.TopicName, question.Difficulty, question.Points };
                pointsGrid.Rows.Add(values);
                reviewGrid.Rows.Add(values);
            }
            totalsLabel.Text = "Number of Items: " + selected.Count + "  |  Total Points: " + selected.Sum(q => q.Points).ToString("0.##");
            reviewDetails.Text = "Test: " + (string.IsNullOrWhiteSpace(titleBox.Text) ? "Untitled" : titleBox.Text.Trim()) +
                "  |  Type: " + Convert.ToString(typeBox.SelectedItem) +
                "  |  Duration: " + minutesBox.Value + " minutes  |  Passing: " + passingBox.Value + "%";
        }
    }
}

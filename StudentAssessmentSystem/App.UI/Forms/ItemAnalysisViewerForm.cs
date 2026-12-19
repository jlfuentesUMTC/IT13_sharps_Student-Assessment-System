using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.Models.Results;
using App.Models.Tests;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the item analysis viewer screen.
    public class ItemAnalysisViewerForm : PageForm
    {
        // Keep the controls and form state.
        private readonly Panel lowSamplePanel = new Panel();
        private readonly Label responseLabel = new Label();

        private readonly Label groupLabel;
        private readonly Label warningLabel;

        private readonly ComboBox testComboBox;
        private readonly ComboBox sectionComboBox;
        private readonly ComboBox subjectComboBox;

        private readonly DataGridView itemsGrid;
        private readonly DataGridView choicesGrid;

        private readonly Control statsContainer;
        private readonly Control itemsCard;
        private readonly Control distractorCard;

        private readonly Series series;

        private ItemAnalysisResult currentResult;
        private bool loading;

        // Set up the item analysis viewer.
        public ItemAnalysisViewerForm()
        {
            SetHeader(
                "Item Analysis Viewer",
                "Difficulty Index (P), Discrimination Index (D), and Distractor Effectiveness",
                UiFactory.NavButton(
                "Export Report",
                "ReportViewerForm"));

            // Analysis filters
            subjectComboBox = UiFactory.Combo("All Subjects");
            testComboBox = UiFactory.Combo("Select Assessment");
            sectionComboBox = UiFactory.Combo("All Sections");

            responseLabel.AutoSize = true;
            responseLabel.Font = Theme.Bold;
            responseLabel.Margin = new Padding(8);

            groupLabel = UiFactory.Label(
                "Top and bottom 27%",
                false,
                Theme.Muted);

            AddBody(UiFactory.Card(
                "Analysis Filters",
                UiFactory.Row(
                subjectComboBox,
                testComboBox,
                sectionComboBox,
                responseLabel,
                groupLabel),
                100));

            // Low-sample warning
            lowSamplePanel.Height = 58;
            lowSamplePanel.BackColor = Theme.WarningBack;
            lowSamplePanel.Padding = new Padding(12);

            warningLabel = UiFactory.Label(
                "",
                true,
                Theme.WarningText);

            warningLabel.Dock = DockStyle.Left;

            Button switchButton = UiFactory.Button(
                "Switch to All Sections",
                ButtonKind.Secondary,
                delegate
                {
                    if (sectionComboBox.Items.Count > 0)
                        sectionComboBox.SelectedIndex = 0;
                });

            switchButton.Dock = DockStyle.Right;

            lowSamplePanel.Controls.Add(switchButton);
            lowSamplePanel.Controls.Add(warningLabel);

            AddBody(lowSamplePanel);

            // Statistical cards
            statsContainer = new Panel
            {
                Height = 110,
                Dock = DockStyle.Top
            };

            AddBody(statsContainer);

            // Item statistics grid
            itemsGrid = UiFactory.Grid(new[]
            {
                "Item",
                "P",
                "Level",
                "D",
                "Interpretation",
                "Flag"
            });

            itemsGrid.AllowUserToAddRows = false;
            itemsGrid.MultiSelect = false;
            itemsGrid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            // Handle the items grid row pre paint event.
            itemsGrid.RowPrePaint += delegate (
                object sender,
                DataGridViewRowPrePaintEventArgs e)
            {
                DataGridViewRow row =
                    itemsGrid.Rows[e.RowIndex];

                string flag =
                    Convert.ToString(row.Cells[5].Value);

                if (flag == "Revise")
                {
                    row.DefaultCellStyle.BackColor =
                        Theme.WarningBack;
                }
                else if (flag == "Discard")
                {
                    row.DefaultCellStyle.BackColor =
                        Theme.DangerBack;
                }
                else
                {
                    row.DefaultCellStyle.BackColor =
                        Color.Empty;
                }
            };

            itemsCard = UiFactory.Card(
                "Item Statistics",
                itemsGrid,
                340);

            AddBody(itemsCard);

            // Distractor analysis chart
            Chart chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            chart.ChartAreas.Add(
                new ChartArea("Choices"));

            series = new Series("Responses")
            {
                ChartType = SeriesChartType.Bar,
                Color = Theme.Primary
            };

            chart.Series.Add(series);
            UiHelper.StyleChart(chart);

            choicesGrid = UiFactory.Grid(new[]
            {
                "Choice",
                "Total",
                "Upper",
                "Lower"
            });

            choicesGrid.AllowUserToAddRows = false;

            SplitContainer distractor = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 130
            };

            distractor.Panel1.Controls.Add(chart);
            distractor.Panel2.Controls.Add(choicesGrid);

            // Existing interpretation rules
            Control rules = UiFactory.Stack(
                UiFactory.Label(
                "Difficulty Index (P = Correct / Total)",
                true),

                UiFactory.Label(
                "P > 0.75 Easy\n" +
                "0.25-0.75 Average\n" +
                "P < 0.25 Difficult"),

                UiFactory.Label(
                "Discrimination Index (D = Upper 27% - Lower 27%)",
                true),

                UiFactory.Label(
                "D >= 0.40 Very Good\n" +
                "0.30-0.39 Good\n" +
                "0.20-0.29 Marginal (Revise)\n" +
                "D < 0.20 Poor (Discard)"));

            distractorCard = UiFactory.Card(
                "Distractor Analysis",
                distractor);

            AddBody(UiFactory.TwoColumns(
                distractorCard,
                UiFactory.Card(
                "Interpretation Rules",
                rules),
                65F,
                370));

            // Events
            subjectComboBox.SelectedIndexChanged += delegate
            {
                if (!loading)
                    LoadTests();
            };

            // Handle the test combo box selected index changed event.
            testComboBox.SelectedIndexChanged += delegate
            {
                if (!loading)
                    LoadSections();
            };

            // Handle the section combo box selected index changed event.
            sectionComboBox.SelectedIndexChanged += delegate
            {
                if (!loading)
                    LoadItems();
            };

            // Handle the items grid selection changed event.
            itemsGrid.SelectionChanged += delegate
            {
                if (!loading)
                    LoadSelectedItem();
            };

            // Initial state
            ClearAnalysis();

            // Load database assessments
            LoadSubjects();
        }

        // Load subjects.
        private void LoadSubjects()
        {
            loading = true;
            // Run the operation and handle any error.
            try
            {
                subjectComboBox.Items.Clear();
                subjectComboBox.Items.Add("All Subjects");
                // Process each subject.
                foreach (LookupItem subject in AppServices.Tests.GetSubjects())
                    subjectComboBox.Items.Add(subject);
                subjectComboBox.SelectedIndex = 0;
            }
            // Handle the error.
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load subjects.\n\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // Clean up after the operation.
            finally
            {
                loading = false;
            }
            LoadTests();
        }

        // Get test ID.
        private int? GetTestId()
        {
            Test test =
                testComboBox.SelectedItem as Test;

            return test == null
                ? (int?)null
                : test.TestId;
        }

        // Get section ID.
        private int? GetSectionId()
        {
            Section section =
                sectionComboBox.SelectedItem as Section;

            return section == null
                ? (int?)null
                : section.SectionId;
        }

        // Load tests.
        private void LoadTests()
        {
            loading = true;

            // Run the operation and handle any error.
            try
            {
                testComboBox.DataSource = null;
                testComboBox.Items.Clear();

                testComboBox.DisplayMember = "Title";
                testComboBox.ValueMember = "TestId";

                LookupItem subject = subjectComboBox.SelectedItem as LookupItem;
                testComboBox.DataSource = AppServices.Tests.GetAll()
                    .Where(t => subject == null || t.SubjectId == subject.Id)
                    .ToList();
            }
            // Handle the error.
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load assessments.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            // Clean up after the operation.
            finally
            {
                loading = false;
            }

            LoadSections();
        }

        // Load sections.
        private void LoadSections()
        {
            loading = true;

            // Run the operation and handle any error.
            try
            {
                sectionComboBox.DataSource = null;
                sectionComboBox.Items.Clear();

                sectionComboBox.DisplayMember =
                    "SectionName";

                sectionComboBox.Items.Add(
                    "All Sections");

                int? testId = GetTestId();

                if (testId.HasValue)
                {
                    foreach (Section section in
                        AppServices.Tests.GetSections(
                        testId.Value))
                    {
                        sectionComboBox.Items.Add(section);
                    }
                }

                sectionComboBox.SelectedIndex = 0;
            }
            // Handle the error.
            catch (Exception ex)
            {
                sectionComboBox.Items.Clear();

                ClearAnalysis();

                MessageBox.Show(
                    "Unable to load sections.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
            // Clean up after the operation.
            finally
            {
                loading = false;
            }

            LoadItems();
        }

        // Load items.
        private void LoadItems()
        {
            int? testId = GetTestId();

            loading = true;

            // Run the operation and handle any error.
            try
            {
                ClearAnalysis();

                if (!testId.HasValue)
                    return;

                currentResult =
                    AppServices.ItemAnalysis.Analyze(
                    testId.Value,
                    GetSectionId());

                responseLabel.Text =
                    currentResult.StudentCount +
                    " responses";

                groupLabel.Text =
                    "Top and bottom 27% (" +
                    currentResult.GroupSize +
                    " students each)";

                warningLabel.Text =
                    "Only " +
                    currentResult.StudentCount +
                    " responses. Item analysis needs " +
                    "at least 30 responses for reliable results.";

                lowSamplePanel.Visible =
                    !currentResult.IsReliable;

                UpdateStats(
                    currentResult.EasyCount,
                    currentResult.AverageCount,
                    currentResult.DifficultCount,
                    currentResult.FlaggedCount);

                foreach (ItemStatistic item
                    in currentResult.Items)
                {
                    int index = itemsGrid.Rows.Add(
                        "Item " + item.ItemNumber,
                        item.Difficulty.ToString("0.00"),
                        item.DifficultyLevel,
                        item.Discrimination.ToString("0.000"),
                        item.Interpretation,
                        string.IsNullOrEmpty(item.Flag)
                        ? "-"
                        : item.Flag);

                    itemsGrid.Rows[index].Tag =
                        item.QuestionId;
                }

                UpdateCardTitle(
                    itemsCard,
                    "Item Statistics",
                    "Item Statistics (" +
                    currentResult.Items.Count +
                    " Items)");

                choicesGrid.Columns[2].HeaderText =
                    "Upper (" +
                    currentResult.GroupSize + ")";

                choicesGrid.Columns[3].HeaderText =
                    "Lower (" +
                    currentResult.GroupSize + ")";

                if (itemsGrid.Rows.Count > 0)
                {
                    itemsGrid.ClearSelection();

                    itemsGrid.CurrentCell =
                        itemsGrid.Rows[0].Cells[0];

                    itemsGrid.Rows[0].Selected = true;
                }
            }
            // Handle the error.
            catch (Exception ex)
            {
                ClearAnalysis();

                MessageBox.Show(
                    "Unable to load item analysis.\n\n" +
                    ex.Message,
                    "Analysis Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            // Clean up after the operation.
            finally
            {
                loading = false;
            }

            LoadSelectedItem();
        }

        // Load selected item.
        private void LoadSelectedItem()
        {
            series.Points.Clear();
            choicesGrid.Rows.Clear();

            UpdateCardTitle(
                distractorCard,
                "Distractor Analysis",
                "Distractor Analysis");

            if (itemsGrid.CurrentRow == null ||
                currentResult == null)
                return;

            if (!(itemsGrid.CurrentRow.Tag is int))
                return;

            int? testId = GetTestId();

            if (!testId.HasValue)
                return;

            int questionId =
                (int)itemsGrid.CurrentRow.Tag;

            // Run the operation and handle any error.
            try
            {
                var choices =
                    AppServices.ItemAnalysis.AnalyzeChoices(
                    testId.Value,
                    GetSectionId(),
                    questionId);

                // Process each choice.
                foreach (ChoiceStatistic choice in choices)
                {
                    string label = choice.Letter;

                    if (choice.IsCorrect)
                        label += " (Correct)";

                    int pointIndex =
                        series.Points.AddXY(
                        label,
                        choice.Total);

                    series.Points[pointIndex].Color =
                        Theme.Primary;

                    choicesGrid.Rows.Add(
                        label,
                        choice.Total,
                        choice.Upper,
                        choice.Lower);
                }

                string itemName = Convert.ToString(
                    itemsGrid.CurrentRow.Cells[0].Value);

                UpdateCardTitle(
                    distractorCard,
                    "Distractor Analysis",
                    "Distractor Analysis - " + itemName);
            }
            // Handle the error.
            catch (Exception ex)
            {
                series.Points.Clear();
                choicesGrid.Rows.Clear();

                MessageBox.Show(
                    "Unable to load distractor analysis.\n\n" +
                    ex.Message,
                    "Analysis Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Update stats.
        private void UpdateStats(
            int easy,
            int average,
            int difficult,
            int flagged)
        {
            // Repeat while the condition is true.
            while (statsContainer.Controls.Count > 0)
            {
                statsContainer.Controls[0].Dispose();
            }

            Control stats = UiFactory.Stats(
                UiFactory.Stat(
                "Easy (P > 0.75)",
                easy.ToString()),

                UiFactory.Stat(
                "Average (0.25-0.75)",
                average.ToString()),

                UiFactory.Stat(
                "Difficult (P < 0.25)",
                difficult.ToString()),

                UiFactory.Stat(
                "Flagged (D < 0.30)",
                flagged.ToString(),
                "Review required",
                Theme.DangerText));

            stats.Dock = DockStyle.Fill;

            statsContainer.Controls.Add(stats);
        }

        // Clear analysis.
        private void ClearAnalysis()
        {
            currentResult = null;

            itemsGrid.Rows.Clear();
            choicesGrid.Rows.Clear();
            series.Points.Clear();

            responseLabel.Text = "0 responses";
            groupLabel.Text = "Top and bottom 27%";

            lowSamplePanel.Visible = false;

            choicesGrid.Columns[2].HeaderText = "Upper";
            choicesGrid.Columns[3].HeaderText = "Lower";

            UpdateStats(0, 0, 0, 0);

            UpdateCardTitle(
                itemsCard,
                "Item Statistics",
                "Item Statistics (0 Items)");

            UpdateCardTitle(
                distractorCard,
                "Distractor Analysis",
                "Distractor Analysis");
        }

        // Update card title.
        private void UpdateCardTitle(
            Control parent,
            string prefix,
            string title)
        {
            // Process each control.
            foreach (Control control in parent.Controls)
            {
                Label label = control as Label;

                if (label != null &&
                    label.Text.StartsWith(prefix))
                {
                    label.Text = title;
                    return;
                }

                if (control.HasChildren)
                {
                    UpdateCardTitle(
                        control,
                        prefix,
                        title);
                }
            }
        }
    }
}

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
    // Show the class performance screen.
    public class ClassPerformanceForm : PageForm
    {
        // Keep the controls and form state.
        private readonly ComboBox testCombo;
        private readonly ComboBox sectionCombo;

        private readonly Panel statsContainer;

        private readonly DataGridView percentilesGrid;
        private readonly DataGridView topGrid;
        private readonly DataGridView interventionGrid;
        private readonly DataGridView difficultGrid;
        private readonly DataGridView easyGrid;

        private readonly Control histogramCard;
        private readonly Control interventionCard;

        private readonly Series bars;

        private bool loading;

        // Set up the class performance.
        public ClassPerformanceForm()
        {
            testCombo = UiFactory.Combo("Select Assessment");
            sectionCombo = UiFactory.Combo("All Sections");

            SetHeader(
                "Class Performance Analytics",
                "Score distribution, percentiles, and intervention targets",
                testCombo,
                sectionCombo);

            // Statistical summary
            statsContainer = new Panel
            {
                Height = 110,
                Dock = DockStyle.Top
            };

            AddBody(statsContainer);

            // Score distribution chart
            Chart histogram = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            ChartArea area = new ChartArea("Distribution");

            area.AxisX.Interval = 1;
            area.AxisY.Minimum = 0;
            area.AxisY.Title = "Students";
            area.AxisX.Title = "Score Range (%)";
            area.AxisX.MajorGrid.Enabled = false;

            histogram.ChartAreas.Add(area);

            bars = new Series("Students")
            {
                ChartType = SeriesChartType.Column,
                Color = Theme.Primary,
                IsValueShownAsLabel = true
            };

            histogram.Series.Add(bars);
            UiHelper.StyleChart(histogram);

            // Percentile rankings
            percentilesGrid = CreateGrid(
                "Percentile",
                "Score",
                "Grade");

            histogramCard = UiFactory.Card(
                "Score Distribution",
                histogram);

            AddBody(UiFactory.TwoColumns(
                histogramCard,
                UiFactory.Card(
                "Percentile Ranks",
                percentilesGrid),
                62F,
                330));

            // Top performers
            topGrid = CreateGrid(
                "Rank",
                "Student Name",
                "Score");

            // Students needing intervention
            interventionGrid = CreateGrid(
                "Student Name",
                "Weakest Topic",
                "Score");

            interventionCard = UiFactory.Card(
                "Students Needing Intervention",
                interventionGrid);

            AddBody(UiFactory.TwoColumns(
                UiFactory.Card(
                "Top Performers (Top 5)",
                topGrid),
                interventionCard,
                50F,
                300));

            // Most difficult questions
            difficultGrid = CreateGrid(
                "Item",
                "Topic",
                "Correct % (P)");

            // Least difficult questions
            easyGrid = CreateGrid(
                "Item",
                "Topic",
                "Correct % (P)");

            AddBody(UiFactory.TwoColumns(
                UiFactory.Card(
                "Most Difficult Questions",
                difficultGrid),
                UiFactory.Card(
                "Least Difficult Questions",
                easyGrid),
                50F,
                250));

            // Filter events
            testCombo.SelectedIndexChanged += delegate
            {
                if (!loading)
                    LoadSections();
            };

            // Handle the section combo selected index changed event.
            sectionCombo.SelectedIndexChanged += delegate
            {
                if (!loading)
                    LoadPerformance();
            };

            ClearPerformance();
            LoadTests();
        }

        // Create grid.
        private DataGridView CreateGrid(
            params string[] columns)
        {
            DataGridView grid = UiFactory.Grid(columns);

            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.Dock = DockStyle.Fill;

            return grid;
        }

        // Get test ID.
        private int? GetTestId()
        {
            Test test = testCombo.SelectedItem as Test;

            return test == null
                ? (int?)null
                : test.TestId;
        }

        // Get section ID.
        private int? GetSectionId()
        {
            Section section =
                sectionCombo.SelectedItem as Section;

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
                testCombo.DataSource = null;
                testCombo.Items.Clear();

                testCombo.DisplayMember = "Title";
                testCombo.ValueMember = "TestId";

                testCombo.DataSource =
                    AppServices.Tests.GetAll();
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
                sectionCombo.DataSource = null;
                sectionCombo.Items.Clear();

                sectionCombo.DisplayMember =
                    "SectionName";

                sectionCombo.Items.Add("All Sections");

                int? testId = GetTestId();

                if (testId.HasValue)
                {
                    foreach (Section section in
                        AppServices.Tests.GetSections(
                        testId.Value))
                    {
                        sectionCombo.Items.Add(section);
                    }
                }

                sectionCombo.SelectedIndex = 0;
            }
            // Handle the error.
            catch (Exception ex)
            {
                sectionCombo.Items.Clear();

                ClearPerformance();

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

            LoadPerformance();
        }

        // Load performance.
        private void LoadPerformance()
        {
            loading = true;

            // Run the operation and handle any error.
            try
            {
                ClearPerformance();

                int? testId = GetTestId();

                if (!testId.HasValue)
                    return;

                int? sectionId = GetSectionId();

                // Existing Joenard backend
                ClassPerformanceView performance =
                    AppServices.ClassPerformance.Load(
                    testId.Value,
                    sectionId,
                    75);

                if (performance.StudentCount == 0)
                    return;

                UpdateStats(performance);

                LoadHistogram(performance);

                LoadPercentiles(performance);

                LoadTopPerformers(performance);

                LoadIntervention(performance);

                LoadQuestionDifficulty(
                    testId.Value,
                    sectionId, performance);

                UpdateCardTitle(
                    histogramCard,
                    "Score Distribution",
                    "Score Distribution " +
                    "(Passing Threshold: 75% - N = " +
                    performance.StudentCount + ")");

                UpdateCardTitle(
                    interventionCard,
                    "Students Needing Intervention",
                    "Students Needing Intervention (" +
                    performance.NeedIntervention.Count +
                    " Students)");
            }
            // Handle the error.
            catch (Exception ex)
            {
                ClearPerformance();

                MessageBox.Show(
                    "Unable to load class performance.\n\n" +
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
        }

        // Update stats.
        private void UpdateStats(
            ClassPerformanceView performance)
        {
            // Repeat while the condition is true.
            while (statsContainer.Controls.Count > 0)
            {
                statsContainer.Controls[0].Dispose();
            }

            bool hasResults =
                performance.StudentCount > 0;

            string mode = !hasResults
                ? "-"
                : performance.Modes.Count == 0
                ? "No Mode"
                : string.Join(", ",
                performance.Modes.Select(
                m => m.ToString("0.##")));

            Control stats = UiFactory.Stats(
                UiFactory.Stat(
                "Mean",
                hasResults
                ? performance.Mean.ToString("0.##")
                : "-"),

                UiFactory.Stat(
                "Median",
                hasResults
                ? performance.Median.ToString("0.##")
                : "-"),

                UiFactory.Stat(
                "Mode",
                mode),

                UiFactory.Stat(
                "Standard Deviation",
                hasResults
                ? performance.StandardDeviation
                .ToString("0.##")
                : "-",
                "Score spread across " +
                performance.StudentCount +
                " students"));

            stats.Dock = DockStyle.Fill;

            statsContainer.Controls.Add(stats);
        }

        // Load histogram.
        private void LoadHistogram(
            ClassPerformanceView performance)
        {
            bars.Points.Clear();

            foreach (HistogramBin bin in
                performance.Histogram)
            {
                int index = bars.Points.AddXY(
                    bin.Label,
                    bin.Count);

                bars.Points[index].Color =
                    bin.Min < 75
                    ? Theme.DangerText
                    : bin.Min >= 90
                    ? Theme.SuccessText
                    : Theme.Primary;
            }
        }

        // Load percentiles.
        private void LoadPercentiles(
            ClassPerformanceView performance)
        {
            percentilesGrid.Rows.Clear();

            foreach (PercentileRow row in
                performance.Percentiles)
            {
                percentilesGrid.Rows.Add(
                    row.Label,
                    row.Score.ToString("0.##") + "%",
                    row.Grade);
            }
        }

        // Load top performers.
        private void LoadTopPerformers(
            ClassPerformanceView performance)
        {
            topGrid.Rows.Clear();

            int rank = 1;

            foreach (TestResult student in
                performance.TopPerformers)
            {
                topGrid.Rows.Add(
                    rank++,
                    student.StudentName,
                    student.Percentage.ToString("0.##") +
                    "% (" +
                    student.RawScore.ToString("0.##") +
                    "/" +
                    student.TotalPoints.ToString("0.##") +
                    ")");
            }
        }

        // Load intervention.
        private void LoadIntervention(
            ClassPerformanceView performance)
        {
            interventionGrid.Rows.Clear();

            foreach (TestResult student in
                performance.NeedIntervention)
            {
                int index = interventionGrid.Rows.Add(
                    student.StudentName,
                    GetTopic(performance.WeakestTopics, student.StudentId),
                    student.Percentage.ToString("0.##") +
                    "%");

                interventionGrid.Rows[index]
                    .DefaultCellStyle.ForeColor =
                    Theme.DangerText;
            }
        }

        // Load question difficulty.
        private void LoadQuestionDifficulty(
            int testId,
            int? sectionId,
            ClassPerformanceView performance)
        {
            difficultGrid.Rows.Clear();
            easyGrid.Rows.Clear();

            ItemAnalysisResult analysis =
                AppServices.ItemAnalysis.Analyze(
                testId,
                sectionId);

            if (analysis.StudentCount == 0)
                return;

            // Lowest difficulty index first
            foreach (ItemStatistic item in
                analysis.Items
                .OrderBy(i => i.Difficulty)
                .ThenBy(i => i.ItemNumber)
                .Take(3))
            {
                difficultGrid.Rows.Add(
                    "Item " + item.ItemNumber,
                    GetTopic(performance.QuestionTopics, item.QuestionId),
                    (item.Difficulty * 100)
                    .ToString("0.##") +
                    "% (" +
                    item.Difficulty.ToString("0.00") +
                    ")");
            }

            // Highest difficulty index first
            foreach (ItemStatistic item in
                analysis.Items
                .OrderByDescending(i => i.Difficulty)
                .ThenBy(i => i.ItemNumber)
                .Take(3))
            {
                easyGrid.Rows.Add(
                    "Item " + item.ItemNumber,
                    GetTopic(performance.QuestionTopics, item.QuestionId),
                    (item.Difficulty * 100)
                    .ToString("0.##") +
                    "% (" +
                    item.Difficulty.ToString("0.00") +
                    ")");
            }
        }

        // Get topic.
        private static string GetTopic(
            System.Collections.Generic.Dictionary<int, string> topics, int id)
        {
            string name;
            return topics.TryGetValue(id, out name) &&
                !string.IsNullOrWhiteSpace(name) ? name : "Not available";
        }

        // Clear performance.
        private void ClearPerformance()
        {
            bars.Points.Clear();

            percentilesGrid.Rows.Clear();
            topGrid.Rows.Clear();
            interventionGrid.Rows.Clear();
            difficultGrid.Rows.Clear();
            easyGrid.Rows.Clear();

            UpdateStats(new ClassPerformanceView());

            UpdateCardTitle(
                histogramCard,
                "Score Distribution",
                "Score Distribution (N = 0)");

            UpdateCardTitle(
                interventionCard,
                "Students Needing Intervention",
                "Students Needing Intervention (0 Students)");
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

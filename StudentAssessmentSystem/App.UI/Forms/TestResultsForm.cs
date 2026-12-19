using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.Models.Results;
using App.Models.Tests;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the test results screen.
    public class TestResultsForm : PageForm
    {
        // Keep the controls and form state.
        private readonly DataGridView scoresGrid;

        private readonly ComboBox testComboBox;
        private readonly ComboBox sectionComboBox;

        private readonly Label detailsLabel;
        private readonly Label pageLabel;

        private readonly Control statsContainer;
        private readonly Control scoresCard;

        private readonly Button previousButton;
        private readonly Button nextButton;

        private List<TestResult> currentResults =
            new List<TestResult>();

        private bool loading;

        private int currentPage = 1;

        private const int PageSize = 10;

        // Set up the test results.
        public TestResultsForm()
        {
            SetHeader(
                "Test Results",
                "IT 13 - Computer Programming 2 (C#)",
                UiFactory.Button(
                "Export",
                ButtonKind.Secondary,
                delegate
                {
                    ExportCsv();
                }),
                UiFactory.NavButton(
                "View Item Analysis",
                "ItemAnalysisViewerForm",
                ButtonKind.Primary));

            // Assessment and section filters
            testComboBox =
                UiFactory.Combo("Select Assessment");

            sectionComboBox =
                UiFactory.Combo("All Sections");

            detailsLabel =
                UiFactory.Label("Select an assessment", true);

            AddBody(UiFactory.Card(
                "Filters",
                UiFactory.Row(
                testComboBox,
                sectionComboBox,
                detailsLabel),
                100));

            // Statistical cards
            statsContainer = new Panel
            {
                Height = 110,
                Dock = DockStyle.Top
            };

            AddBody(statsContainer);

            // Student scores table
            scoresGrid = UiFactory.Grid(new[]
            {
                "Student No.",
                "Name",
                "Raw Score",
                "Percentage",
                "Letter Grade",
                "Status",
                "Submitted At"
            });

            scoresGrid.AllowUserToAddRows = false;
            scoresGrid.ReadOnly = true;
            scoresGrid.MultiSelect = false;

            scoresGrid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            foreach (DataGridViewColumn column
                in scoresGrid.Columns)
            {
                column.SortMode =
                    DataGridViewColumnSortMode.NotSortable;
            }

            // Result status colors
            scoresGrid.RowPrePaint += delegate (
                object sender,
                DataGridViewRowPrePaintEventArgs e)
            {
                DataGridViewRow row =
                    scoresGrid.Rows[e.RowIndex];

                string status =
                    Convert.ToString(row.Cells[5].Value);

                if (status == "Passed")
                {
                    row.Cells[5].Style.ForeColor =
                        Theme.SuccessText;
                }
                else if (status == "Failed")
                {
                    row.Cells[5].Style.ForeColor =
                        Theme.DangerText;
                }
            };

            // Pagination controls
            previousButton = UiFactory.Button(
                "Previous",
                ButtonKind.Secondary,
                delegate
                {
                    if (currentPage > 1)
                    {
                        currentPage--;
                        DisplayPage();
                    }
                });

            nextButton = UiFactory.Button(
                "Next",
                ButtonKind.Secondary,
                delegate
                {
                    if (currentPage < GetTotalPages())
                    {
                        currentPage++;
                        DisplayPage();
                    }
                });

            pageLabel = UiFactory.Label(
                "Page 1 of 1",
                false,
                Theme.Muted);

            scoresCard = UiFactory.Card(
                "Student Scores",
                UiFactory.GridStack(
                scoresGrid,
                UiFactory.Label(
                "Grading Scale: A (90-100), " +
                "B (85-89), C (80-84), " +
                "D (75-79), F (<75)",
                false,
                Theme.Muted),
                UiFactory.Row(
                previousButton,
                pageLabel,
                nextButton)),
                470);

            AddBody(scoresCard);

            // Filter events
            testComboBox.SelectedIndexChanged += delegate
            {
                if (!loading)
                    LoadSections();
            };

            // Handle the section combo box selected index changed event.
            sectionComboBox.SelectedIndexChanged += delegate
            {
                if (!loading)
                    LoadResults();
            };

            // Initial state
            ClearResults();

            // Load database records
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

        // Get section name.
        private string GetSectionName()
        {
            Section section =
                sectionComboBox.SelectedItem as Section;

            return section == null
                ? "All Sections"
                : section.SectionName;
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

                testComboBox.DataSource =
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

                ClearResults();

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

            LoadResults();
        }

        // Load results.
        private void LoadResults()
        {
            loading = true;

            // Run the operation and handle any error.
            try
            {
                ClearResults();

                int? testId = GetTestId();

                if (!testId.HasValue)
                    return;

                // Reuse Joenard's existing manager
                // and Jedmarr's attempt repository.
                currentResults =
                    AppServices.ClassPerformance
                    .GetResults(
                    testId.Value,
                    GetSectionId())
                    .OrderBy(r => r.StudentName)
                    .ThenBy(r => r.StudentNumber)
                    .ThenBy(r => r.ResultId)
                    .ToList();

                currentPage = 1;

                detailsLabel.Text =
                    currentResults.Count +
                    " submitted results";

                UpdateCardTitle(
                    scoresCard,
                    "Student Scores",
                    "Student Scores - " +
                    GetSectionName());

                UpdateStats();

                DisplayPage();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ClearResults();

                MessageBox.Show(
                    "Unable to load test results.\n\n" +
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
        }

        // Update stats.
        private void UpdateStats()
        {
            int submitted = currentResults.Count;

            double average = submitted == 0
                ? 0
                : currentResults.Average(
                r => r.Percentage);

            double highest = submitted == 0
                ? 0
                : currentResults.Max(
                r => r.Percentage);

            double lowest = submitted == 0
                ? 0
                : currentResults.Min(
                r => r.Percentage);

            int passed = currentResults.Count(
                r => r.Passed);

            int failed = submitted - passed;

            double passRate = submitted == 0
                ? 0
                : passed * 100.0 / submitted;

            string averageText = submitted == 0
                ? "-"
                : average.ToString("0.0") + "%";

            string highestText = submitted == 0
                ? "-"
                : highest.ToString("0.##") + "%";

            string lowestText = submitted == 0
                ? "-"
                : lowest.ToString("0.##") + "%";

            string passRateText = submitted == 0
                ? "-"
                : passRate.ToString("0.0") + "%";

            // Repeat while the condition is true.
            while (statsContainer.Controls.Count > 0)
            {
                statsContainer.Controls[0].Dispose();
            }

            Control stats = UiFactory.Stats(
                UiFactory.Stat(
                "Submitted",
                submitted.ToString()),

                UiFactory.Stat(
                "Average",
                averageText),

                UiFactory.Stat(
                "Highest",
                highestText,
                "Top score",
                Theme.SuccessText),

                UiFactory.Stat(
                "Lowest",
                lowestText,
                "Needs intervention",
                Theme.DangerText),

                UiFactory.Stat(
                "Pass Rate",
                passRateText,
                passed + " Passed - " +
                failed + " Failed"));

            stats.Dock = DockStyle.Fill;

            statsContainer.Controls.Add(stats);
        }

        // Get total pages.
        private int GetTotalPages()
        {
            return Math.Max(
                1,
                (int)Math.Ceiling(
                currentResults.Count /
                (double)PageSize));
        }

        // Get row values.
        private object[] GetRowValues(TestResult result)
        {
            return new object[]
            {
                result.StudentNumber,

                result.StudentName,

                result.RawScore.ToString("0.##") +
                " / " +
                result.TotalPoints.ToString("0.##"),

                result.Percentage.ToString("0.##") + "%",

                result.LetterGrade,

                result.Passed
                    ? "Passed"
                    : "Failed",

                result.SubmittedAt.ToString(
                    "MMM dd, yyyy hh:mm tt")
            };
        }

        // Handle display page.
        private void DisplayPage()
        {
            scoresGrid.Rows.Clear();

            int totalPages = GetTotalPages();

            currentPage = Math.Max(
                1,
                Math.Min(currentPage, totalPages));

            IEnumerable<TestResult> pageResults =
                currentResults
                .Skip((currentPage - 1) * PageSize)
                .Take(PageSize);

            // Process each result.
            foreach (TestResult result in pageResults)
            {
                scoresGrid.Rows.Add(
                    GetRowValues(result));
            }

            pageLabel.Text =
                "Page " + currentPage +
                " of " + totalPages;

            previousButton.Enabled =
                currentPage > 1;

            nextButton.Enabled =
                currentPage < totalPages;
        }

        // Clear results.
        private void ClearResults()
        {
            currentResults.Clear();

            currentPage = 1;

            detailsLabel.Text = "0 submitted results";

            UpdateStats();

            DisplayPage();

            UpdateCardTitle(
                scoresCard,
                "Student Scores",
                "Student Scores");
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

        // Handle escape CSV.
        private string EscapeCsv(object value)
        {
            string text =
                Convert.ToString(value) ?? "";

            // Prevent spreadsheet formula injection.
            string trimmed = text.TrimStart();

            if (trimmed.StartsWith("=") ||
                trimmed.StartsWith("+") ||
                trimmed.StartsWith("-") ||
                trimmed.StartsWith("@") ||
                text.StartsWith("\t") ||
                text.StartsWith("\r") ||
                text.StartsWith("\n"))
            {
                text = "'" + text;
            }

            return "\"" +
                text.Replace("\"", "\"\"") +
                "\"";
        }

        // Export CSV.
        private void ExportCsv()
        {
            // Handle an empty list.
            if (currentResults.Count == 0)
            {
                MessageBox.Show(
                    "There are no results to export.",
                    "Export Results",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            // Use the dialog.
            using (SaveFileDialog dialog =
                new SaveFileDialog
                {
                    Filter = "CSV file (*.csv)|*.csv",
                    FileName = "test-results.csv"
                })
            {
                if (dialog.ShowDialog(this) !=
                    DialogResult.OK)
                    return;

                // Run the operation and handle any error.
                try
                {
                    StringBuilder csv =
                        new StringBuilder();

                    // Export column headers.
                    csv.AppendLine(
                        string.Join(
                        ",",
                        scoresGrid.Columns
                        .Cast<DataGridViewColumn>()
                        .Select(c =>
                        EscapeCsv(c.HeaderText))));

                    // Export all filtered results,
                    // not just the current page.
                    foreach (TestResult result
                        in currentResults)
                    {
                        csv.AppendLine(
                            string.Join(
                            ",",
                            GetRowValues(result)
                            .Select(v =>
                            EscapeCsv(v))));
                    }

                    File.WriteAllText(
                        dialog.FileName,
                        csv.ToString(),
                        new UTF8Encoding(true));

                    ShowInfo(
                        "Results exported successfully.");
                }
                // Handle the error.
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to export results.\n\n" +
                        ex.Message,
                        "Export Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
    }
}

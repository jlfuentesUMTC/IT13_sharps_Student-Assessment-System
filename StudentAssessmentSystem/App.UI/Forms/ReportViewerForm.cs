using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.Models.Results;
using App.Models.Tests;
using App.UI.Controls;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the report viewer screen.
    public class ReportViewerForm : PageForm
    {
        // Define report choice.
        private sealed class ReportChoice
        {
            // Keep the controls and form state.
            public int Id { get; set; }
            public string Text { get; set; }
            public object Data { get; set; }

            // Return the display text.
            public override string ToString()
            {
                return Text;
            }
        }

        private readonly ComboBox reportType = UiFactory.Combo();
        private readonly ComboBox termCombo = UiFactory.Combo();
        private readonly ComboBox subjectCombo = UiFactory.Combo();
        private readonly ComboBox sectionCombo = UiFactory.Combo();
        private readonly ComboBox testCombo = UiFactory.Combo();
        private readonly CardPanel paper = new CardPanel
        {
            Width = 760,
            Height = 900,
            Padding = new Padding(36),
            BackColor = Color.White
        };
        private readonly Label zoomLabel = UiFactory.Label("100%", true);

        private DataGridView reportGrid;
        private int zoomPercent = 100;
        private bool loading;

        // Handle report viewer form.
        public ReportViewerForm()
        {
            Text = "Reports";
            Controls.Clear();

            // Check the user role.
            if (AppSession.Instance.Role == UserRole.Student)
                reportType.Items.AddRange(new object[] { "Individual Score Report", "Detailed Answer Sheet", "Performance by Topic", "Progress Report" });
            else
                reportType.Items.AddRange(new object[] { "Class Performance Summary", "Item Analysis Report", "Test Quality Report" });
            reportType.SelectedIndex = 0;

            Button generate = UiFactory.Button("Generate", ButtonKind.Primary, delegate
            {
                GenerateReport();
            });
            Panel parameters = new Panel { Dock = DockStyle.Left, Width = 270, BackColor = Color.White, Padding = new Padding(18) };
            Label parametersTitle = UiFactory.Label("Report Parameters", true);
            parametersTitle.Font = Theme.CardTitle;
            parameters.Controls.Add(UiFactory.Stack(
                parametersTitle,
                UiFactory.Label("Choose filters and generate a preview.", false, Theme.Muted),
                UiFactory.Field("Report type", reportType),
                UiFactory.Field("Term", termCombo),
                UiFactory.Field("Subject", subjectCombo),
                UiFactory.Field("Section", sectionCombo),
                UiFactory.Field("Test", testCombo),
                generate));

            Button print = UiFactory.Button("Print", ButtonKind.Secondary, delegate
            {
                PrintReport(false);
            });
            Button pdf = UiFactory.Button("Export PDF", ButtonKind.Secondary, delegate
            {
                PrintReport(true);
            });
            Button csv = UiFactory.Button("Export CSV", ButtonKind.Secondary, delegate
            {
                ExportCsv();
            });
            Button zoomOut = UiFactory.Button("-", ButtonKind.Secondary, delegate
            {
                SetZoom(zoomPercent - 10);
            });
            Button zoomIn = UiFactory.Button("+", ButtonKind.Secondary, delegate
            {
                SetZoom(zoomPercent + 10);
            });

            Panel right = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background, Padding = new Padding(18) };
            FlowLayoutPanel toolbar = UiFactory.Row(print, pdf, csv, zoomOut, zoomLabel, zoomIn);
            toolbar.Dock = DockStyle.Top;
            toolbar.Height = 42;
            toolbar.BackColor = Theme.Background;

            Panel preview = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(30), BackColor = Theme.Subtle };
            preview.Controls.Add(paper);
            // Handle the preview resize event.
            preview.Resize += delegate
            {
                CenterPaper(preview);
            };
            paper.Controls.Add(BuildMessage("Select report parameters, then click Generate."));

            right.Controls.Add(preview);
            right.Controls.Add(toolbar);
            Controls.Add(right);
            Controls.Add(parameters);

            // Handle the subject combo selected index changed event.
            subjectCombo.SelectedIndexChanged += delegate
            {
                if (!loading)
                {
                    // Check the user role.
                    if (AppSession.Instance.Role == UserRole.Student)
                        LoadStudentResults();
                    else
                        LoadTeacherTests();
                }
            };
            // Handle the test combo selected index changed event.
            testCombo.SelectedIndexChanged += delegate
            {
                // Check the user role.
                if (!loading && AppSession.Instance.Role != UserRole.Student)
                    LoadSections();
            };
            // Handle the load event.
            Load += delegate
            {
                LoadParameters();
            };
        }

        // Load parameters.
        private void LoadParameters()
        {
            loading = true;
            // Run the operation and handle any error.
            try
            {
                termCombo.Items.Clear();
                // Process each term.
                foreach (AcademicTerm term in AppServices.Academic.GetTerms())
                    termCombo.Items.Add(term);
                if (termCombo.Items.Count == 0)
                    termCombo.Items.Add(AppSession.Instance.Term);
                termCombo.SelectedIndex = 0;

                subjectCombo.Items.Clear();
                // Check the user role.
                if (AppSession.Instance.Role == UserRole.Student)
                {
                    LoadStudentSubjects();
                    sectionCombo.Items.Clear();
                    sectionCombo.Items.Add("My enrolled section");
                    sectionCombo.SelectedIndex = 0;
                    sectionCombo.Enabled = false;
                    LoadStudentResults();
                }
                else
                {
                    // Process each subject.
                    foreach (LookupItem subject in AppServices.Tests.GetSubjects())
                        subjectCombo.Items.Add(new ReportChoice { Id = subject.Id, Text = subject.Name, Data = subject });
                    if (subjectCombo.Items.Count > 0)
                        subjectCombo.SelectedIndex = 0;
                    LoadTeacherTests();
                }
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to load report parameters.\n\n" + ex.Message);
            }
            // Clean up after the operation.
            finally
            {
                loading = false;
            }
        }

        // Load student subjects.
        private void LoadStudentSubjects()
        {
            int studentId = AppSession.Instance.StudentId.GetValueOrDefault();
            List<TestResult> results = AppServices.Scoring.GetStudentResults(studentId);
            subjectCombo.Items.Add(new ReportChoice { Id = 0, Text = "All Subjects" });
            // Process each code.
            foreach (string code in results.Select(r => r.SubjectCode).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().OrderBy(s => s))
                subjectCombo.Items.Add(new ReportChoice { Id = 0, Text = code, Data = code });
            subjectCombo.SelectedIndex = 0;
        }

        // Load student results.
        private void LoadStudentResults()
        {
            int studentId = AppSession.Instance.StudentId.GetValueOrDefault();
            ReportChoice subjectChoice = SelectedChoice(subjectCombo);
            string subject = subjectChoice == null ? null : subjectChoice.Data as string;
            List<TestResult> results = AppServices.Scoring.GetStudentResults(studentId)
                .Where(r => string.IsNullOrEmpty(subject) || r.SubjectCode == subject)
                .OrderByDescending(r => r.SubmittedAt).ToList();
            testCombo.Items.Clear();
            // Process each result.
            foreach (TestResult result in results)
                testCombo.Items.Add(new ReportChoice { Id = result.ResultId, Text = result.TestTitle + " - " + result.SubmittedAt.ToString("MMM dd, yyyy"), Data = result });
            if (testCombo.Items.Count > 0)
                testCombo.SelectedIndex = 0;
        }

        // Load teacher tests.
        private void LoadTeacherTests()
        {
            ReportChoice subject = SelectedChoice(subjectCombo);
            List<Test> tests = AppServices.Tests.GetAll()
                .Where(t => subject == null || t.SubjectId == subject.Id)
                .OrderBy(t => t.Title).ToList();
            testCombo.Items.Clear();
            // Process each test.
            foreach (Test test in tests)
                testCombo.Items.Add(new ReportChoice { Id = test.TestId, Text = test.Title, Data = test });
            if (testCombo.Items.Count > 0)
                testCombo.SelectedIndex = 0;
            LoadSections();
        }

        // Load sections.
        private void LoadSections()
        {
            ReportChoice test = SelectedChoice(testCombo);
            sectionCombo.Items.Clear();
            sectionCombo.Items.Add(new ReportChoice { Id = 0, Text = "All Sections" });
            if (test != null)
                // Process each section.
                foreach (Section section in AppServices.Tests.GetSections(test.Id))
                    sectionCombo.Items.Add(new ReportChoice { Id = section.SectionId, Text = section.SectionName, Data = section });
            sectionCombo.SelectedIndex = 0;
        }

        // Generate report.
        private void GenerateReport()
        {
            // Run the operation and handle any error.
            try
            {
                Control report = AppSession.Instance.Role == UserRole.Student ? BuildStudentReport() : BuildTeacherReport();
                report.Dock = DockStyle.Fill;
                paper.Controls.Clear();
                paper.Controls.Add(report);
                paper.PerformLayout();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to generate the report.\n\n" + ex.Message);
            }
        }

        // Build teacher report.
        private Control BuildTeacherReport()
        {
            ReportChoice selected = SelectedChoice(testCombo);
            // Handle a missing selected.
            if (selected == null)
                return BuildMessage("No assessment is available for the selected subject.");
            Test test = selected.Data as Test;
            ReportChoice section = SelectedChoice(sectionCombo);
            int? sectionId = section == null || section.Id == 0 ? (int?)null : section.Id;
            string type = Convert.ToString(reportType.SelectedItem);

            if (type == "Class Performance Summary")
            {
                List<TestResult> results = AppServices.ClassPerformance.GetResults(test.TestId, sectionId);
                ClassPerformanceView performance = AppServices.ClassPerformance.Load(test.TestId, sectionId, test.PassingScore);
                reportGrid = UiFactory.Grid(new[] { "Student No.", "Student", "Raw Score", "Percentage", "Grade", "Status" });
                // Process each result.
                foreach (TestResult result in results.OrderByDescending(r => r.Percentage))
                    reportGrid.Rows.Add(result.StudentNumber, result.StudentName,
                    result.RawScore.ToString("0.##") + " / " + result.TotalPoints.ToString("0.##"),
                    result.Percentage.ToString("0.##") + "%", result.LetterGrade, result.Passed ? "Passed" : "Failed");
                PrepareGrid(reportGrid, 470);
                return UiFactory.GridStack(
                    ReportHeader("CLASS PERFORMANCE SUMMARY", test.Title),
                    UiFactory.Label("Students: " + performance.StudentCount + "    Mean: " + performance.Mean.ToString("0.##") + "%    Median: " + performance.Median.ToString("0.##") + "%    Standard deviation: " + performance.StandardDeviation.ToString("0.##"), true),
                    reportGrid,
                    UiFactory.Label("Prepared by: " + DisplayUser() + "    Generated: " + DateTime.Now.ToString("MMM dd, yyyy h:mm tt"), false, Theme.Muted));
            }

            ItemAnalysisResult analysis = AppServices.ItemAnalysis.Analyze(test.TestId, sectionId);
            reportGrid = UiFactory.Grid(new[] { "Item", "P Index", "Difficulty", "D Index", "Recommendation" });
            // Process each item.
            foreach (ItemStatistic item in analysis.Items)
                reportGrid.Rows.Add("Item " + item.ItemNumber, item.Difficulty.ToString("0.000"), item.DifficultyLevel,
                item.Discrimination.ToString("0.000"), Recommendation(item));
            PrepareGrid(reportGrid, 470);
            string heading = type == "Test Quality Report" ? "TEST QUALITY REPORT" : "ITEM ANALYSIS REPORT";
            return UiFactory.GridStack(
                ReportHeader(heading, test.Title),
                UiFactory.Label("Responses: " + analysis.StudentCount + "    Easy: " + analysis.EasyCount + "    Average: " + analysis.AverageCount + "    Difficult: " + analysis.DifficultCount + "    Flagged: " + analysis.FlaggedCount, true),
                UiFactory.Label(analysis.IsReliable ? "Analysis meets the minimum response requirement." : "Caution: analysis has too few responses for reliable interpretation.", false, analysis.IsReliable ? Theme.SuccessText : Theme.DangerText),
                reportGrid,
                UiFactory.Label("Prepared by: " + DisplayUser() + "    Generated: " + DateTime.Now.ToString("MMM dd, yyyy h:mm tt"), false, Theme.Muted));
        }

        // Build student report.
        private Control BuildStudentReport()
        {
            int studentId = AppSession.Instance.StudentId.GetValueOrDefault();
            ReportChoice selected = SelectedChoice(testCombo);
            TestResult result = selected == null ? null : selected.Data as TestResult;
            string type = Convert.ToString(reportType.SelectedItem);

            if (type == "Progress Report")
            {
                List<TestResult> results = AppServices.Scoring.GetStudentResults(studentId).OrderByDescending(r => r.SubmittedAt).ToList();
                reportGrid = UiFactory.Grid(new[] { "Test", "Subject", "Date", "Score", "Percentage", "Grade", "Status" });
                // Process each row.
                foreach (TestResult row in results)
                    reportGrid.Rows.Add(row.TestTitle, row.SubjectCode, row.SubmittedAt.ToString("MMM dd, yyyy"),
                    row.RawScore.ToString("0.##") + " / " + row.TotalPoints.ToString("0.##"), row.Percentage.ToString("0.##") + "%",
                    row.LetterGrade, row.Passed ? "Passed" : "Failed");
                PrepareGrid(reportGrid, 510);
                double average = results.Count == 0 ? 0 : results.Average(r => r.Percentage);
                return UiFactory.GridStack(ReportHeader("STUDENT PROGRESS REPORT", "All submitted assessments"),
                    UiFactory.Label("Student: " + DisplayUser() + "    Tests taken: " + results.Count + "    Average: " + average.ToString("0.##") + "%", true),
                    reportGrid, UiFactory.Label("Generated: " + DateTime.Now.ToString("MMM dd, yyyy h:mm tt"), false, Theme.Muted));
            }

            if (type == "Performance by Topic")
            {
                List<TopicPerformance> topics = AppServices.Scoring.GetTopicPerformance(studentId);
                reportGrid = UiFactory.Grid(new[] { "Topic / Competency", "Mastery", "Interpretation" });
                // Process each topic.
                foreach (TopicPerformance topic in topics.OrderByDescending(t => t.Percentage))
                    reportGrid.Rows.Add(topic.TopicName, topic.Percentage.ToString("0.##") + "%", TopicInterpretation(topic.Percentage));
                PrepareGrid(reportGrid, 510);
                return UiFactory.GridStack(ReportHeader("PERFORMANCE BY TOPIC", "Cumulative submitted assessments"),
                    UiFactory.Label("Student: " + DisplayUser(), true), reportGrid,
                    UiFactory.Label("Generated: " + DateTime.Now.ToString("MMM dd, yyyy h:mm tt"), false, Theme.Muted));
            }

            // Handle a missing result.
            if (result == null)
                return BuildMessage("No submitted assessment is available for the selected subject.");

            if (type == "Detailed Answer Sheet")
            {
                List<StudentAnswer> answers = AppServices.Scoring.GetReviewAnswers(studentId, result.ResultId);
                reportGrid = UiFactory.Grid(new[] { "Item", "Selected Choice ID", "Result", "Points Earned" });
                int item = 1;
                // Process each answer.
                foreach (StudentAnswer answer in answers)
                    reportGrid.Rows.Add(item++, answer.ChoiceId.HasValue ? answer.ChoiceId.Value.ToString() : "No answer",
                    answer.IsCorrect ? "Correct" : "Incorrect", answer.PointsEarned.ToString("0.##"));
                PrepareGrid(reportGrid, 500);
                return UiFactory.GridStack(ReportHeader("DETAILED ANSWER SHEET", result.TestTitle),
                    StudentSummary(result), reportGrid,
                    UiFactory.Label("Generated: " + DateTime.Now.ToString("MMM dd, yyyy h:mm tt"), false, Theme.Muted));
            }

            List<TopicPerformance> mastery = AppServices.Scoring.GetTopicPerformance(studentId);
            reportGrid = UiFactory.Grid(new[] { "Topic / Competency", "Mastery", "Interpretation" });
            // Process each topic.
            foreach (TopicPerformance topic in mastery.OrderByDescending(t => t.Percentage))
                reportGrid.Rows.Add(topic.TopicName, topic.Percentage.ToString("0.##") + "%", TopicInterpretation(topic.Percentage));
            PrepareGrid(reportGrid, 430);
            return UiFactory.GridStack(ReportHeader("INDIVIDUAL SCORE REPORT", result.TestTitle), StudentSummary(result), reportGrid,
                UiFactory.Label("Generated: " + DateTime.Now.ToString("MMM dd, yyyy h:mm tt"), false, Theme.Muted));
        }

        // Handle report header.
        private Control ReportHeader(string title, string subtitle)
        {
            return UiFactory.Stack(
                UiFactory.Label("UM Tagum College - UM Visayan Campus", true),
                UiFactory.Label("Tagum City, Davao del Norte - College of Computing Education"),
                UiFactory.Label(title, true),
                UiFactory.Label(subtitle, false, Theme.Muted));
        }

        // Handle student summary.
        private Control StudentSummary(TestResult result)
        {
            return UiFactory.Stack(
                UiFactory.Label("Student: " + DisplayUser() + (string.IsNullOrWhiteSpace(result.StudentNumber) ? "" : "    No.: " + result.StudentNumber), true),
                UiFactory.Label("Raw score: " + result.RawScore.ToString("0.##") + " / " + result.TotalPoints.ToString("0.##") + "    Percentage: " + result.Percentage.ToString("0.##") + "%    Grade: " + result.LetterGrade + "    Status: " + (result.Passed ? "Passed" : "Failed"), true));
        }

        // Handle prepare grid.
        private void PrepareGrid(DataGridView grid, int height)
        {
            grid.Height = height;
            grid.Dock = DockStyle.Top;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Build message.
        private Control BuildMessage(string message)
        {
            return UiFactory.Stack(UiFactory.Label("Report Preview", true), UiFactory.Label(message, false, Theme.Muted));
        }

        // Print report.
        private void PrintReport(bool exportPdf)
        {
            // Handle a missing report grid.
            if (reportGrid == null)
            {
                MessageBox.Show("Generate a report first.", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (Bitmap image = CapturePaper())
                using (PrintDocument document = new PrintDocument())
                {
                    document.DocumentName = "Student Assessment System Report";
                    document.DefaultPageSettings.Landscape = false;
                    // Handle the document print page event.
                    document.PrintPage += delegate(object sender, PrintPageEventArgs e)
                    {
                        float ratio = Math.Min((float)e.MarginBounds.Width / image.Width, (float)e.MarginBounds.Height / image.Height);
                        int width = Convert.ToInt32(image.Width * ratio);
                        int height = Convert.ToInt32(image.Height * ratio);
                        e.Graphics.DrawImage(image, e.MarginBounds.Left, e.MarginBounds.Top, width, height);
                        e.HasMorePages = false;
                    };

                    if (!exportPdf)
                    {
                        // Use the dialog.
                        using (PrintPreviewDialog dialog = new PrintPreviewDialog { Document = document, Width = 1100, Height = 750 })
                            dialog.ShowDialog(this);
                        return;
                    }

                    string printer = PrinterSettings.InstalledPrinters.Cast<string>()
                        .FirstOrDefault(p => string.Equals(p, "Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase));
                    // Handle a missing printer.
                    if (printer == null)
                    {
                        ShowError("Microsoft Print to PDF is not installed. Enable it in Windows Features, or use Print and select another PDF printer.");
                        return;
                    }
                    // Use the dialog.
                    using (SaveFileDialog save = new SaveFileDialog { Filter = "PDF file (*.pdf)|*.pdf", FileName = "Assessment_Report.pdf" })
                    {
                        // Continue after confirmation.
                        if (save.ShowDialog(this) != DialogResult.OK)
                            return;
                        document.PrinterSettings.PrinterName = printer;
                        document.PrinterSettings.PrintToFile = true;
                        document.PrinterSettings.PrintFileName = save.FileName;
                        document.Print();
                        MessageBox.Show("PDF exported successfully.", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
        }

        // Handle capture paper.
        private Bitmap CapturePaper()
        {
            paper.PerformLayout();
            Bitmap image = new Bitmap(paper.Width, paper.Height);
            paper.DrawToBitmap(image, new Rectangle(Point.Empty, paper.Size));
            return image;
        }

        // Export CSV.
        private void ExportCsv()
        {
            // Handle a missing report grid.
            if (reportGrid == null)
            {
                MessageBox.Show("Generate a report first.", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // Use the dialog.
            using (SaveFileDialog save = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = "Assessment_Report.csv" })
            {
                // Continue after confirmation.
                if (save.ShowDialog(this) != DialogResult.OK)
                    return;
                StringBuilder csv = new StringBuilder();
                csv.AppendLine(string.Join(",", reportGrid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).Select(c => Csv(c.HeaderText))));
                // Process each row.
                foreach (DataGridViewRow row in reportGrid.Rows)
                {
                    if (row.IsNewRow)
                        continue;
                    csv.AppendLine(string.Join(",", reportGrid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible)
                        .Select(c => Csv(Convert.ToString(row.Cells[c.Index].Value)))));
                }
                File.WriteAllText(save.FileName, csv.ToString(), new UTF8Encoding(true));
                MessageBox.Show("CSV exported successfully.", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Handle csv.
        private static string Csv(string value)
        {
            string text = value ?? string.Empty;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        // Set zoom.
        private void SetZoom(int value)
        {
            int previous = zoomPercent;
            zoomPercent = Math.Max(60, Math.Min(140, value));
            float factor = (float)zoomPercent / previous;
            paper.Scale(new SizeF(factor, factor));
            zoomLabel.Text = zoomPercent + "%";
        }

        // Handle selected choice.
        private static ReportChoice SelectedChoice(ComboBox combo)
        {
            return combo.SelectedItem as ReportChoice;
        }

        // Handle recommendation.
        private static string Recommendation(ItemStatistic item)
        {
            if (item.Discrimination >= 0.40)
                return "Retain (Very Good)";
            if (item.Discrimination >= 0.30)
                return "Retain (Good)";
            if (item.Discrimination >= 0.20)
                return "Revise (Marginal)";
            return "Discard (Poor)";
        }

        // Handle topic interpretation.
        private static string TopicInterpretation(double percentage)
        {
            if (percentage >= 80)
                return "Strength";
            if (percentage >= 75)
                return "Proficient";
            return "Needs Work";
        }

        // Handle display user.
        private static string DisplayUser()
        {
            return string.IsNullOrWhiteSpace(AppSession.Instance.FullName) ? AppSession.Instance.Username : AppSession.Instance.FullName;
        }

        // Handle center paper.
        private static void CenterPaper(Panel preview)
        {
            // Process each control.
            foreach (Control control in preview.Controls)
                control.Left = Math.Max(10, (preview.ClientSize.Width - control.Width) / 2);
        }
    }
}

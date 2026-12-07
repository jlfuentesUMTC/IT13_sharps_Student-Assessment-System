using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Tests;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class AvailableTestsForm : PageForm
    {
        private readonly DataGridView grid;
        private readonly ComboBox statusFilter;
        private readonly Label countLabel;

        private List<AvailableTest> availableTests =
            new List<AvailableTest>();

        public AvailableTestsForm()
        {
            AppSession session = AppSession.Instance;

            SetHeader(
                "Assigned Tests",
                session.FullName + " - " + session.Username);

            statusFilter = UiFactory.Combo(
                "All Status",
                "Open",
                "Upcoming",
                "Completed",
                "Missed",
                "Unavailable");

            statusFilter.SelectedIndex = 0;

            countLabel = UiFactory.Label("Loading tests...");

            Button refreshButton = new Button
            {
                Text = "Refresh",
                Width = 90,
                Height = 32,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            grid = UiFactory.Grid(new[]
            {
                "Title",
                "Subject",
                "Section",
                "Type",
                "Schedule",
                "Duration",
                "Status",
                "Action"
            });

            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.RowTemplate.Height = 36;

            grid.CellDoubleClick += GridCellDoubleClick;

            grid.CellClick += delegate (
                object sender,
                DataGridViewCellEventArgs e)
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;

                if (e.ColumnIndex == grid.Columns.Count - 1)
                    OpenSelectedTest(e.RowIndex);
            };

            statusFilter.SelectedIndexChanged += delegate
            {
                RenderTests();
            };

            refreshButton.Click += delegate
            {
                LoadTests();
            };

            AddBody(
                UiFactory.Card(
                    "Available Tests",
                    UiFactory.Stack(
                        UiFactory.Row(
                            statusFilter,
                            refreshButton,
                            countLabel),
                        grid),
                    520));

            LoadTests();
        }

        private void LoadTests()
        {
            AppSession session = AppSession.Instance;

            availableTests.Clear();
            grid.Rows.Clear();

            if (session.Role != UserRole.Student ||
                !session.StudentId.HasValue)
            {
                countLabel.Text = "No authenticated student.";

                MessageBox.Show(
                    "Please log in using a student account.",
                    "Student Authentication",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                availableTests =
                    AppServices.Tests.GetAvailableTests(
                        session.StudentId.Value);

                RenderTests();
            }
            catch (Exception)
            {
                countLabel.Text = "Unable to load tests.";

                MessageBox.Show(
                    "Unable to retrieve assigned tests. " +
                    "Please check your database connection.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RenderTests()
        {
            grid.Rows.Clear();

            string selectedStatus =
                Convert.ToString(statusFilter.SelectedItem);

            foreach (AvailableTest test in availableTests)
            {
                string status =
                    AppServices.Tests.GetAvailabilityStatus(test);

                if (selectedStatus != "All Status" &&
                    selectedStatus != status)
                {
                    continue;
                }

                string action = "-";

                if (status == "Open")
                    action = "Start";

                else if (status == "Completed")
                    action = "View Result";

                int rowIndex = grid.Rows.Add(
                    test.Title,
                    test.SubjectCode,
                    test.SectionName,
                    test.TestType,
                    test.StartTime.ToString(
                        "MMM dd, yyyy hh:mm tt"),
                    test.DurationMinutes + " min",
                    status,
                    action);

                DataGridViewRow row = grid.Rows[rowIndex];

                row.Tag = test;

                ApplyStatusColor(row, status);
            }

            countLabel.Text =
                grid.Rows.Count + " assigned test(s)";

            grid.ClearSelection();
        }

        private void ApplyStatusColor(
            DataGridViewRow row,
            string status)
        {
            Color color = Theme.Text;

            switch (status)
            {
                case "Open":
                    color = Theme.SuccessText;
                    break;

                case "Completed":
                    color = Theme.Primary;
                    break;

                case "Upcoming":
                    color = Theme.WarningText;
                    break;

                case "Missed":
                    color = Theme.DangerText;
                    break;

                case "Unavailable":
                    color = Color.Gray;
                    break;
            }

            row.Cells[6].Style.ForeColor = color;
            row.Cells[7].Style.ForeColor = color;
        }

        private void GridCellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // Avoid opening twice when the Action cell
            // already handles a single click.
            if (e.ColumnIndex == grid.Columns.Count - 1)
                return;

            OpenSelectedTest(e.RowIndex);
        }

        private void OpenSelectedTest(int rowIndex)
        {
            if (rowIndex < 0 ||
                rowIndex >= grid.Rows.Count)
            {
                return;
            }

            AvailableTest selected =
                grid.Rows[rowIndex].Tag as AvailableTest;

            AppSession session = AppSession.Instance;

            if (selected == null ||
                session.Role != UserRole.Student ||
                !session.StudentId.HasValue)
            {
                return;
            }

            try
            {
                // Retrieve fresh data before opening the test.
                AvailableTest latest =
                    AppServices.Tests.GetAvailableTest(
                        session.StudentId.Value,
                        selected.InstanceId);

                if (latest == null)
                {
                    MessageBox.Show(
                        "This test is no longer available.");

                    LoadTests();
                    return;
                }

                string status =
                    AppServices.Tests.GetAvailabilityStatus(
                        latest);

                if (status == "Open")
                {
                    session.ClearTestSelection();

                    session.SelectedTest = latest;

                    MainForm.Current.ShowPage(
                        "TestInstructionsForm");

                    return;
                }

                if (status == "Completed")
                {
                    if (!latest.ResultId.HasValue || latest.ResultId.Value <= 0)
                    {
                        MessageBox.Show("The examination result is unavailable.");
                        return;
                    }

                    session.ClearTestSelection();
                    session.SelectedTest = latest;
                    session.SelectedResultId = latest.ResultId.Value;

                    MainForm.Current.ShowPage("ResultSummaryForm");
                    return;
                }

                MessageBox.Show(
                    "You cannot start this test. " +
                    "Current status: " + status,
                    "Test Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                LoadTests();
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Unable to verify test availability. " +
                    "Please try again.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}

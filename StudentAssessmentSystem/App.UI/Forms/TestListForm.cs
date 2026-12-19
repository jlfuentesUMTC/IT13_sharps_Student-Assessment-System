using System;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Tests;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the test list screen.
    public class TestListForm : PageForm
    {
        // Keep the controls and form state.
        private readonly DataGridView grid = UiFactory.Grid(new[] { "Title", "Type", "Items", "Total Points", "Time Limit", "Status", "Last Modified" });

        // Set up the test list.
        public TestListForm()
        {
            SetHeader("Tests & Assessments", "Create, duplicate, and assign tests to BSIT sections.");
            FlowLayoutPanel actions = UiFactory.Row(UiFactory.NavButton("Create Test", "TestCreationWizardForm", ButtonKind.Primary),
                UiFactory.Button("Assign", ButtonKind.Secondary, delegate
                {
                    AssignSelected();
                }));
            AddBody(UiFactory.Card("Assessment List", UiFactory.GridStack(actions, grid), 470));
            // Handle the grid cell double click event.
            grid.CellDoubleClick += delegate
            {
                AssignSelected();
            };
            // Handle the load event.
            Load += delegate
            {
                LoadTests();
            };
        }

        // Load tests.
        private void LoadTests()
        {
            // Run the operation and handle any error.
            try
            {
                grid.Rows.Clear();
                // Process each test.
                foreach (Test test in AppServices.Tests.GetAll())
                {
                    int row = grid.Rows.Add(test.Title, test.TestType, test.ItemCount, test.TotalPoints,
                        test.DurationMinutes + " min", test.Status, test.UpdatedAt.ToString("MMM dd, yyyy"));
                    grid.Rows[row].Tag = test.TestId;
                }
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to load tests.\n\n" + ex.Message);
            }
        }

        // Assign selected.
        private void AssignSelected()
        {
            if (grid.CurrentRow == null || grid.CurrentRow.Tag == null)
            {
                ShowError("Select a test to assign.");
                return;
            }
            AppSession.Instance.SelectedTestId = Convert.ToInt32(grid.CurrentRow.Tag);
            MainForm.Current.ShowPage("TestAssignmentSettingsForm");
        }
    }
}

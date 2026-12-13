using System;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Tests;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class TestListForm : PageForm
    {
        private readonly DataGridView grid = UiFactory.Grid(new[] { "Title", "Type", "Items", "Total Points", "Time Limit", "Status", "Last Modified" });
        public TestListForm()
        {
            SetHeader("Tests & Assessments", "Create, duplicate, and assign tests to BSIT sections.");
            FlowLayoutPanel actions = UiFactory.Row(UiFactory.NavButton("Create Test", "TestCreationWizardForm", ButtonKind.Primary),
                UiFactory.Button("Assign", ButtonKind.Secondary, delegate { AssignSelected(); }));
            AddBody(UiFactory.Card("Assessment List", UiFactory.Stack(actions, grid), 470));
            grid.CellDoubleClick += delegate { AssignSelected(); };
            Load += delegate { LoadTests(); };
        }

        private void LoadTests()
        {
            try
            {
                grid.Rows.Clear();
                foreach (Test test in AppServices.Tests.GetAll())
                {
                    int row = grid.Rows.Add(test.Title, test.TestType, test.ItemCount, test.TotalPoints,
                        test.DurationMinutes + " min", test.Status, test.UpdatedAt.ToString("MMM dd, yyyy"));
                    grid.Rows[row].Tag = test.TestId;
                }
            }
            catch (Exception ex) { ShowError("Unable to load tests.\n\n" + ex.Message); }
        }

        private void AssignSelected()
        {
            if (grid.CurrentRow == null || grid.CurrentRow.Tag == null) { ShowError("Select a test to assign."); return; }
            AppSession.Instance.SelectedTestId = Convert.ToInt32(grid.CurrentRow.Tag);
            MainForm.Current.ShowPage("TestAssignmentSettingsForm");
        }
    }
}

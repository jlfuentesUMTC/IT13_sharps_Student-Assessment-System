using System;
using System.Collections.Generic;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the academic term management screen.
    public class AcademicTermManagementForm : PageForm
    {
        // Keep the controls and form state.
        private readonly DataGridView terms = UiFactory.Grid(new[] { "Term Name", "Academic Year", "Start Date", "End Date", "Status" });
        private List<AcademicTerm> records = new List<AcademicTerm>();

        // Set up the academic term management.
        public AcademicTermManagementForm()
        {
            SetHeader("Academic Terms", "Define semester schedules and set the active term for UM Tagum College.");
            Control list = UiFactory.GridStack(UiFactory.Row(
                UiFactory.Button("Add", ButtonKind.Primary, delegate
                {
                    EditTerm(null);
                }),
                UiFactory.Button("Edit", ButtonKind.Secondary, delegate
                {
                    EditSelected();
                }),
                UiFactory.Button("Set as Current", ButtonKind.Primary, delegate
                {
                    SetCurrent();
                })), terms);
            AddBody(UiFactory.Card("Term List", list, 470));
            // Handle the terms cell double click event.
            terms.CellDoubleClick += delegate
            {
                EditSelected();
            };
            // Handle the load event.
            Load += delegate
            {
                LoadTerms();
            };
        }

        // Load terms.
        private void LoadTerms()
        {
            // Run the operation and handle any error.
            try
            {
                records = AppServices.Academic.GetTerms();
                terms.Rows.Clear();
                // Process each term.
                foreach (AcademicTerm term in records)
                {
                    int row = terms.Rows.Add(term.Name, term.AcademicYear, term.StartDate.ToString("MMM dd, yyyy"), term.EndDate.ToString("MMM dd, yyyy"), term.IsCurrent ? "Current" : (term.EndDate < DateTime.Today ? "Ended" : "Upcoming"));
                    terms.Rows[row].Tag = term.TermId;
                }
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to load terms.\n\n" + ex.Message);
            }
        }

        // Get the selected record.
        private AcademicTerm Selected()
        {
            return terms.CurrentRow == null ? null : records.Find(t => t.TermId == Convert.ToInt32(terms.CurrentRow.Tag));
        }

        // Edit the selected record.
        private void EditSelected()
        {
            AcademicTerm term = Selected();
            // Handle a missing term.
            if (term == null)
            {
                ShowError("Select a term.");
                return;
            }
            EditTerm(term);
        }

        // Edit term.
        private void EditTerm(AcademicTerm term)
        {
            // Use the dialog.
            using (var dialog = new AcademicTermEditDialog(term))
                // Continue after confirmation.
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    // Run the operation and handle any error.
                    try
                    {
                        AppServices.Academic.SaveTerm(dialog.Edited);
                        // Refresh the header after saving an academic term.
                        MainForm.Current?.RefreshAcademicTerm();
                        ShowInfo("Academic term saved.");
                        LoadTerms();
                    }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to save term.\n\n" + ex.Message);
            }
        }

        // Set current.
        private void SetCurrent()
        {
            AcademicTerm term = Selected();
            // Handle a missing term.
            if (term == null)
            {
                ShowError("Select a term.");
                return;
            }
            if (!Confirm("Set " + term.Name + " as the current academic term?"))
                return;
            // Run the operation and handle any error.
            try
            {
                AppServices.Academic.SetCurrentTerm(term.TermId);
                // Show the new current term without requiring another login.
                MainForm.Current?.RefreshAcademicTerm();
                ShowInfo("Current term updated.");
                LoadTerms();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to update current term.\n\n" + ex.Message);
            }
        }
    }
}

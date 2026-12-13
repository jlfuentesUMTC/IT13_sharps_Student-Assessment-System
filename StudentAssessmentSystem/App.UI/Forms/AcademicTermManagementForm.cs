using System;
using System.Collections.Generic;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class AcademicTermManagementForm : PageForm
    {
        private readonly DataGridView terms = UiFactory.Grid(new[] { "Term Name", "Academic Year", "Start Date", "End Date", "Status" });
        private List<AcademicTerm> records = new List<AcademicTerm>();
        public AcademicTermManagementForm()
        {
            SetHeader("Academic Terms", "Define semester schedules and set the active term for UM Tagum College.");
            Control list = UiFactory.Stack(UiFactory.Row(
                UiFactory.Button("Add", ButtonKind.Primary, delegate { EditTerm(null); }),
                UiFactory.Button("Edit", ButtonKind.Secondary, delegate { EditSelected(); }),
                UiFactory.Button("Set as Current", ButtonKind.Primary, delegate { SetCurrent(); })), terms);
            AddBody(UiFactory.Card("Term List", list, 470));
            terms.CellDoubleClick += delegate { EditSelected(); }; Load += delegate { LoadTerms(); };
        }

        private void LoadTerms()
        {
            try { records = AppServices.Academic.GetTerms(); terms.Rows.Clear(); foreach (AcademicTerm term in records)
                { int row = terms.Rows.Add(term.Name, term.AcademicYear, term.StartDate.ToString("MMM dd, yyyy"), term.EndDate.ToString("MMM dd, yyyy"), term.IsCurrent ? "Current" : (term.EndDate < DateTime.Today ? "Ended" : "Upcoming")); terms.Rows[row].Tag = term.TermId; } }
            catch (Exception ex) { ShowError("Unable to load terms.\n\n" + ex.Message); }
        }
        private AcademicTerm Selected() { return terms.CurrentRow == null ? null : records.Find(t => t.TermId == Convert.ToInt32(terms.CurrentRow.Tag)); }
        private void EditSelected() { AcademicTerm term = Selected(); if (term == null) { ShowError("Select a term."); return; } EditTerm(term); }
        private void EditTerm(AcademicTerm term)
        {
            using (var dialog = new AcademicTermEditDialog(term)) if (dialog.ShowDialog(this) == DialogResult.OK)
                try { AppServices.Academic.SaveTerm(dialog.Edited); ShowInfo("Academic term saved."); LoadTerms(); }
                catch (Exception ex) { ShowError("Unable to save term.\n\n" + ex.Message); }
        }
        private void SetCurrent()
        {
            AcademicTerm term = Selected(); if (term == null) { ShowError("Select a term."); return; }
            if (!Confirm("Set " + term.Name + " as the current academic term?")) return;
            try { AppServices.Academic.SetCurrentTerm(term.TermId); ShowInfo("Current term updated."); LoadTerms(); }
            catch (Exception ex) { ShowError("Unable to update current term.\n\n" + ex.Message); }
        }
    }
}

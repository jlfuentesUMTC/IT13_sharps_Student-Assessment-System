using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class SectionManagementForm : PageForm
    {
        private readonly DataGridView sections = UiFactory.Grid(
            new[] { "Section", "Subject", "Term", "Teacher", "Enrolled" });
        private List<Section> records = new List<Section>();
        public SectionManagementForm()
        {
            SetHeader("Sections & Enrollment", "Manage subject sections and their academic terms.");
            AddBody(UiFactory.Card("Sections", UiFactory.Stack(
                UiFactory.Row(UiFactory.Button("Add Section", ButtonKind.Primary, delegate { EditSection(null); }),
                    UiFactory.Button("Edit", ButtonKind.Secondary, delegate { EditSelected(); }),
                    UiFactory.Button("Delete", ButtonKind.Danger, delegate { DeleteSelected(); })), sections), 500));
            sections.CellDoubleClick += delegate { EditSelected(); };
            Load += delegate { LoadSections(); };
        }

        private void LoadSections()
        {
            try
            {
                records = AppServices.Academic.GetSections(); sections.Rows.Clear();
                foreach (Section section in records)
                {
                    int row = sections.Rows.Add(section.SectionName, section.SubjectName,
                        section.TermName, section.TeacherName, section.StudentCount);
                    sections.Rows[row].Tag = section.SectionId;
                }
            }
            catch (Exception ex) { ShowError("Unable to load sections.\n\n" + ex.Message); }
        }
        private Section Selected() { return sections.CurrentRow == null ? null : records.Find(s => s.SectionId == Convert.ToInt32(sections.CurrentRow.Tag)); }
        private void EditSelected() { Section section = Selected(); if (section == null) { ShowError("Select a section."); return; } EditSection(section); }
        private void EditSection(Section section)
        {
            try
            {
                using (var dialog = new SectionEditDialog(section,
                    AppServices.Academic.GetSubjects().ToArray(), AppServices.Academic.GetTerms().ToArray()))
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    { AppServices.Academic.SaveSection(dialog.Edited); ShowInfo("Section saved."); LoadSections(); }
            }
            catch (Exception ex) { ShowError("Unable to save section.\n\n" + ex.Message); }
        }
        private void DeleteSelected()
        {
            Section section = Selected(); if (section == null) { ShowError("Select a section."); return; }
            if (!Confirm("Delete " + section.SectionName + "?")) return;
            try { AppServices.Academic.DeleteSection(section.SectionId); ShowInfo("Section deleted."); LoadSections(); }
            catch (Exception ex) { ShowError("Unable to delete section.\n\n" + ex.Message); }
        }
    }
}

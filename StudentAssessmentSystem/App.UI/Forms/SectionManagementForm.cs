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
        private readonly ListBox availableStudents = new ListBox { Width = 360, Height = 180 };
        private readonly ListBox enrolledStudents = new ListBox { Width = 360, Height = 180 };
        private List<Section> records = new List<Section>();
        public SectionManagementForm()
        {
            SetHeader("Sections & Enrollment", "Manage subject sections and their academic terms.");
            AddBody(UiFactory.Card("Sections", UiFactory.Stack(
                UiFactory.Row(UiFactory.Button("Add Section", ButtonKind.Primary, delegate { EditSection(null); }),
                    UiFactory.Button("Edit", ButtonKind.Secondary, delegate { EditSelected(); }),
                    UiFactory.Button("Delete", ButtonKind.Danger, delegate { DeleteSelected(); })), sections), 500));
            AddBody(UiFactory.Card("Enrollment", UiFactory.Row(
                UiFactory.Stack(UiFactory.Label("Available Students", true), availableStudents),
                UiFactory.Stack(UiFactory.Button("Enroll ->", ButtonKind.Primary, delegate { Enroll(); }),
                    UiFactory.Button("<- Remove", ButtonKind.Secondary, delegate { Unenroll(); })),
                UiFactory.Stack(UiFactory.Label("Enrolled Students", true), enrolledStudents)), 260));
            sections.CellDoubleClick += delegate { EditSelected(); };
            sections.SelectionChanged += delegate { LoadEnrollment(); };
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
                LoadEnrollment();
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
        private void LoadEnrollment()
        {
            Section section = Selected();
            availableStudents.Items.Clear(); enrolledStudents.Items.Clear();
            if (section == null) return;
            try
            {
                foreach (StudentRecord student in AppServices.Academic.GetAvailableStudents(section.SectionId)) availableStudents.Items.Add(student);
                foreach (StudentRecord student in AppServices.Academic.GetEnrolledStudents(section.SectionId)) enrolledStudents.Items.Add(student);
            }
            catch (Exception ex) { ShowError("Unable to load enrollment.\n\n" + ex.Message); }
        }
        private void Enroll()
        {
            Section section = Selected(); StudentRecord student = availableStudents.SelectedItem as StudentRecord;
            if (section == null || student == null) { ShowError("Select a section and an available student."); return; }
            try { AppServices.Academic.EnrollStudent(section.SectionId, student.StudentId); LoadSections(); }
            catch (Exception ex) { ShowError("Unable to enroll student.\n\n" + ex.Message); }
        }
        private void Unenroll()
        {
            Section section = Selected(); StudentRecord student = enrolledStudents.SelectedItem as StudentRecord;
            if (section == null || student == null) { ShowError("Select a section and an enrolled student."); return; }
            if (!Confirm("Remove " + student.StudentNumber + " from " + section.SectionName + "?")) return;
            try { AppServices.Academic.UnenrollStudent(section.SectionId, student.StudentId); LoadSections(); }
            catch (Exception ex) { ShowError("Unable to remove student.\n\n" + ex.Message); }
        }
    }
}

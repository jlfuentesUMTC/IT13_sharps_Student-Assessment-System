using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the section management screen.
    public class SectionManagementForm : PageForm
    {
        // Keep the controls and form state.
        private readonly DataGridView sections = UiFactory.Grid(
            new[] { "Section", "Subject", "Term", "Teacher", "Enrolled" });
        private readonly ListBox availableStudents = new ListBox { Width = 360, Height = 180 };
        private readonly ListBox enrolledStudents = new ListBox { Width = 360, Height = 180 };
        private List<Section> records = new List<Section>();

        // Set up the section management.
        public SectionManagementForm()
        {
            SetHeader("Sections & Enrollment", "Manage subject sections and their academic terms.");
            AddBody(UiFactory.Card("Sections", UiFactory.GridStack(
                UiFactory.Row(UiFactory.Button("Add Section", ButtonKind.Primary, delegate
                {
                    EditSection(null);
                }),
                UiFactory.Button("Edit", ButtonKind.Secondary, delegate
                {
                    EditSelected();
                }),
                UiFactory.Button("Delete", ButtonKind.Danger, delegate
                {
                    DeleteSelected();
                })), sections), 500));
            AddBody(UiFactory.Card("Enrollment", UiFactory.Row(
                UiFactory.Stack(UiFactory.Label("Available Students", true), availableStudents),
                UiFactory.Stack(UiFactory.Button("Enroll ->", ButtonKind.Primary, delegate
                {
                    Enroll();
                }),
                UiFactory.Button("<- Remove", ButtonKind.Secondary, delegate
                {
                    Unenroll();
                })),
                UiFactory.Stack(UiFactory.Label("Enrolled Students", true), enrolledStudents)), 260));
            // Handle the sections cell double click event.
            sections.CellDoubleClick += delegate
            {
                EditSelected();
            };
            // Handle the sections selection changed event.
            sections.SelectionChanged += delegate
            {
                LoadEnrollment();
            };
            // Handle the load event.
            Load += delegate
            {
                LoadSections();
            };
        }

        // Load sections.
        private void LoadSections()
        {
            // Run the operation and handle any error.
            try
            {
                records = AppServices.Academic.GetSections();
                sections.Rows.Clear();
                // Process each section.
                foreach (Section section in records)
                {
                    int row = sections.Rows.Add(section.SectionName, section.SubjectName,
                        section.TermName, section.TeacherName, section.StudentCount);
                    sections.Rows[row].Tag = section.SectionId;
                }
                LoadEnrollment();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to load sections.\n\n" + ex.Message);
            }
        }

        // Get the selected record.
        private Section Selected()
        {
            return sections.CurrentRow == null ? null : records.Find(s => s.SectionId == Convert.ToInt32(sections.CurrentRow.Tag));
        }

        // Edit the selected record.
        private void EditSelected()
        {
            Section section = Selected();
            // Handle a missing section.
            if (section == null)
            {
                ShowError("Select a section.");
                return;
            }
            EditSection(section);
        }

        // Edit section.
        private void EditSection(Section section)
        {
            // Run the operation and handle any error.
            try
            {
                // Only the current academic term is available for new sections.
                List<AcademicTerm> academicTerms = AppServices.Academic.GetTerms();
                if (section == null)
                {
                    academicTerms = academicTerms.FindAll(term => term.IsCurrent);
                    if (academicTerms.Count != 1)
                    {
                        ShowError("Set one academic term as Current before adding a section.");
                        return;
                    }
                }

                // Keep all terms available when editing an existing section.
                using (var dialog = new SectionEditDialog(section,
                    AppServices.Academic.GetSubjects().ToArray(), academicTerms.ToArray()))
                    // Continue after confirmation.
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    {
                        AppServices.Academic.SaveSection(dialog.Edited);
                        ShowInfo("Section saved.");
                        LoadSections();
                    }
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to save section.\n\n" + ex.Message);
            }
        }

        // Delete selected.
        private void DeleteSelected()
        {
            Section section = Selected();
            // Handle a missing section.
            if (section == null)
            {
                ShowError("Select a section.");
                return;
            }
            if (!Confirm("Delete " + section.SectionName + "?"))
                return;
            // Run the operation and handle any error.
            try
            {
                AppServices.Academic.DeleteSection(section.SectionId);
                ShowInfo("Section deleted.");
                LoadSections();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to delete section.\n\n" + ex.Message);
            }
        }

        // Load enrollment.
        private void LoadEnrollment()
        {
            Section section = Selected();
            availableStudents.Items.Clear();
            enrolledStudents.Items.Clear();
            // Handle a missing section.
            if (section == null)
                return;
            // Run the operation and handle any error.
            try
            {
                // Process each student.
                foreach (StudentRecord student in AppServices.Academic.GetAvailableStudents(section.SectionId))
                    availableStudents.Items.Add(student);
                // Process each student.
                foreach (StudentRecord student in AppServices.Academic.GetEnrolledStudents(section.SectionId))
                    enrolledStudents.Items.Add(student);
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to load enrollment.\n\n" + ex.Message);
            }
        }

        // Enroll the data.
        private void Enroll()
        {
            Section section = Selected();
            StudentRecord student = availableStudents.SelectedItem as StudentRecord;
            if (section == null || student == null)
            {
                ShowError("Select a section and an available student.");
                return;
            }
            // Run the operation and handle any error.
            try
            {
                AppServices.Academic.EnrollStudent(section.SectionId, student.StudentId);
                LoadSections();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to enroll student.\n\n" + ex.Message);
            }
        }

        // Remove the data.
        private void Unenroll()
        {
            Section section = Selected();
            StudentRecord student = enrolledStudents.SelectedItem as StudentRecord;
            if (section == null || student == null)
            {
                ShowError("Select a section and an enrolled student.");
                return;
            }
            if (!Confirm("Remove " + student.StudentNumber + " from " + section.SectionName + "?"))
                return;
            // Run the operation and handle any error.
            try
            {
                AppServices.Academic.UnenrollStudent(section.SectionId, student.StudentId);
                LoadSections();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to remove student.\n\n" + ex.Message);
            }
        }
    }
}

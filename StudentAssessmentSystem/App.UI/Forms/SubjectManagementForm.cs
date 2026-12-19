using System;
using System.Collections.Generic;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the subject management screen.
    public class SubjectManagementForm : PageForm
    {
        // Keep the controls and form state.
        private readonly DataGridView subjects = UiFactory.Grid(
            new[] { "Subject Code", "Title", "Description", "Units" });
        private readonly TextBox search = UiFactory.TextBox("", 220);
        private List<Subject> records = new List<Subject>();

        // Set up the subject management.
        public SubjectManagementForm()
        {
            SetHeader("Subjects & Courses", "Manage course catalog entries and unit credits.");
            Control list = UiFactory.GridStack(
                UiFactory.Row(search,
                UiFactory.Button("Add", ButtonKind.Primary,
                delegate
                {
                    EditSubject(null);
                }),
                UiFactory.Button("Edit", ButtonKind.Secondary,
                delegate
                {
                    EditSelected();
                }),
                UiFactory.Button("Delete", ButtonKind.Danger,
                delegate
                {
                    DeleteSelected();
                })),
                subjects);
            AddBody(UiFactory.Card("Course Catalog", list, 490));
            // Handle the search text changed event.
            search.TextChanged += delegate
            {
                FillGrid();
            };
            // Handle the subjects cell double click event.
            subjects.CellDoubleClick += delegate
            {
                EditSelected();
            };
            // Handle the load event.
            Load += delegate
            {
                LoadSubjects();
            };
        }

        // Load subjects.
        private void LoadSubjects()
        {
            // Run the operation and handle any error.
            try
            {
                records = AppServices.Academic.GetSubjects();
                FillGrid();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to load subjects.\n\n" + ex.Message);
            }
        }

        // Fill the table with matching records.
        private void FillGrid()
        {
            string value = search.Text.Trim();
            subjects.Rows.Clear();
            // Process each subject.
            foreach (Subject subject in records)
            {
                if (value.Length > 0 &&
                    subject.Code.IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0 &&
                    subject.Title.IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;

                int row = subjects.Rows.Add(subject.Code, subject.Title,
                    subject.Description, subject.Units);
                subjects.Rows[row].Tag = subject.SubjectId;
            }
        }

        // Handle selected subject.
        private Subject SelectedSubject()
        {
            if (subjects.CurrentRow == null || subjects.CurrentRow.Tag == null)
                return null;
            return records.Find(s => s.SubjectId == Convert.ToInt32(subjects.CurrentRow.Tag));
        }

        // Edit the selected record.
        private void EditSelected()
        {
            Subject subject = SelectedSubject();
            // Handle a missing subject.
            if (subject == null)
            {
                ShowError("Select a subject.");
                return;
            }
            EditSubject(subject);
        }

        // Edit subject.
        private void EditSubject(Subject subject)
        {
            // Use the dialog.
            using (var dialog = new SubjectEditDialog(subject))
            {
                // Continue after confirmation.
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                // Run the operation and handle any error.
                try
                {
                    AppServices.Academic.SaveSubject(dialog.Edited);
                    ShowInfo("Subject saved.");
                    LoadSubjects();
                }
                // Handle the error.
                catch (Exception ex)
                {
                    ShowError("Unable to save subject.\n\n" + ex.Message);
                }
            }
        }

        // Delete selected.
        private void DeleteSelected()
        {
            Subject subject = SelectedSubject();
            // Handle a missing subject.
            if (subject == null)
            {
                ShowError("Select a subject.");
                return;
            }
            if (!Confirm("Delete " + subject.Code + "?"))
                return;
            // Run the operation and handle any error.
            try
            {
                AppServices.Academic.DeleteSubject(subject.SubjectId);
                ShowInfo("Subject deleted.");
                LoadSubjects();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to delete subject.\n\n" + ex.Message);
            }
        }
    }
}

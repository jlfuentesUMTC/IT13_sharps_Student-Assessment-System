using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the student information screen.
    public class StudentInformationForm : PageForm
    {
        // Keep the controls and form state.
        private readonly DataGridView students = UiFactory.Grid(new[] { "Student No.", "Last Name", "First Name", "M.I.", "Sections", "Email", "Contact No.", "Linked Account" });
        private readonly TextBox search = UiFactory.TextBox("", 220);
        private List<StudentRecord> records = new List<StudentRecord>();

        // Set up the student information.
        public StudentInformationForm()
        {
            SetHeader("Student Directory", "Manage active student records and linked accounts. Inactive accounts can be reactivated in User Management.");
            AddBody(UiFactory.Card("Students", UiFactory.GridStack(UiFactory.Row(search,
                UiFactory.Button("Add", ButtonKind.Primary, delegate
                {
                    EditStudent(null);
                }),
                UiFactory.Button("Edit", ButtonKind.Secondary, delegate
                {
                    EditSelected();
                })), students), 520));
            // Handle the search text changed event.
            search.TextChanged += delegate
            {
                FillGrid();
            };
            // Handle the students cell double click event.
            students.CellDoubleClick += delegate
            {
                EditSelected();
            };
            // Handle the load event.
            Load += delegate
            {
                LoadStudents();
            };
        }

        // Load students.
        private void LoadStudents()
        {
            // Run the operation and handle any error.
            try
            {
                records = AppServices.Academic.GetStudents();
                FillGrid();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to load students.\n\n" + ex.Message);
            }
        }

        // Fill the table with matching records.
        private void FillGrid()
        {
            // Read the search text and clear the old rows.
            string value = search.Text.Trim();
            students.Rows.Clear();
            // Process each student.
            foreach (StudentRecord student in records.Where(s => value.Length == 0 ||
                s.StudentNumber.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0 ||
                s.FullName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0))
            {
                int row = students.Rows.Add(student.StudentNumber, student.LastName, student.FirstName, student.MiddleInitial,
                    student.SectionName, student.Email, student.ContactNo, student.Username);
                students.Rows[row].Tag = student.StudentId;
            }
        }

        // Get the selected record.
        private StudentRecord Selected()
        {
            return students.CurrentRow == null ? null : records.Find(s => s.StudentId == Convert.ToInt32(students.CurrentRow.Tag));
        }

        // Edit the selected record.
        private void EditSelected()
        {
            StudentRecord student = Selected();
            // Handle a missing student.
            if (student == null)
            {
                ShowError("Select a student.");
                return;
            }
            EditStudent(student);
        }

        // Edit student.
        private void EditStudent(StudentRecord student)
        {
            // Run the operation and handle any error.
            try
            {
                // Use the dialog.
                using (var dialog = new StudentEditDialog(student, AppServices.Academic.GetAvailableStudentUsers(student == null ? (int?)null : student.StudentId).ToArray()))
                    // Continue after confirmation.
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    {
                        AppServices.Academic.SaveStudent(dialog.Edited);
                        ShowInfo("Student saved.\nStudent ID: " + dialog.Edited.StudentNumber);
                        LoadStudents();
                    }
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to save student.\n\n" + ex.Message);
            }
        }
    }
}

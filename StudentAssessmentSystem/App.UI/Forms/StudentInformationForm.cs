using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class StudentInformationForm : PageForm
    {
        private readonly DataGridView students = UiFactory.Grid(new[] { "Student No.", "Last Name", "First Name", "Sections", "Email", "Contact No.", "Linked Account" });
        private readonly TextBox search = UiFactory.TextBox("", 220);
        private List<StudentRecord> records = new List<StudentRecord>();
        public StudentInformationForm()
        {
            SetHeader("Student Directory", "Maintain student records, contact information, and linked user accounts.");
            AddBody(UiFactory.Card("Students", UiFactory.Stack(UiFactory.Row(search,
                UiFactory.Button("Add", ButtonKind.Primary, delegate { EditStudent(null); }),
                UiFactory.Button("Edit", ButtonKind.Secondary, delegate { EditSelected(); })), students), 520));
            search.TextChanged += delegate { FillGrid(); }; students.CellDoubleClick += delegate { EditSelected(); };
            Load += delegate { LoadStudents(); };
        }

        private void LoadStudents()
        {
            try { records = AppServices.Academic.GetStudents(); FillGrid(); }
            catch (Exception ex) { ShowError("Unable to load students.\n\n" + ex.Message); }
        }
        private void FillGrid()
        {
            string value = search.Text.Trim(); students.Rows.Clear();
            foreach (StudentRecord student in records.Where(s => value.Length == 0 ||
                s.StudentNumber.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0 ||
                s.FullName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0))
            { int row = students.Rows.Add(student.StudentNumber, student.LastName, student.FirstName,
                student.SectionName, student.Email, student.ContactNo, student.Username); students.Rows[row].Tag = student.StudentId; }
        }
        private StudentRecord Selected() { return students.CurrentRow == null ? null : records.Find(s => s.StudentId == Convert.ToInt32(students.CurrentRow.Tag)); }
        private void EditSelected() { StudentRecord student = Selected(); if (student == null) { ShowError("Select a student."); return; } EditStudent(student); }
        private void EditStudent(StudentRecord student)
        {
            try
            {
                using (var dialog = new StudentEditDialog(student, AppServices.Academic.GetAvailableStudentUsers(student == null ? (int?)null : student.StudentId).ToArray()))
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    { AppServices.Academic.SaveStudent(dialog.Edited); ShowInfo("Student saved."); LoadStudents(); }
            }
            catch (Exception ex) { ShowError("Unable to save student.\n\n" + ex.Message); }
        }
    }
}

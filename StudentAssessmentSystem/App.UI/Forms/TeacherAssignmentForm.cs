using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.UI.Controls;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the teacher assignment screen.
    public class TeacherAssignmentForm : PageForm
    {
        // Keep the controls and form state.
        private readonly DataGridView teachers = UiFactory.Grid(new[] { "Name", "Employee No.", "Department", "Email", "Assigned" });
        private readonly DataGridView sections = UiFactory.Grid(new[] { "Section", "Subject", "Assigned Teacher" });
        private List<TeacherRecord> teacherRecords = new List<TeacherRecord>();
        private List<Section> sectionRecords = new List<Section>();

        // Set up the teacher assignment.
        public TeacherAssignmentForm()
        {
            SetHeader("Assign Teachers to Sections", "Manage teacher information and save one teacher assignment per section.",
                UiFactory.Button("Add Teacher", ButtonKind.Primary, delegate
                {
                    EditTeacher(null);
                }),
                UiFactory.Button("Edit Teacher", ButtonKind.Secondary, delegate
                {
                    EditSelectedTeacher();
                }));

            teachers.ScrollBars = ScrollBars.Both;
            teachers.Columns[0].FillWeight = 44;
            teachers.Columns[1].FillWeight = 34;
            teachers.Columns[2].FillWeight = 22;
            sections.ScrollBars = ScrollBars.Both;
            sections.Columns[0].FillWeight = 28;
            sections.Columns[1].FillWeight = 22;
            sections.Columns[2].FillWeight = 50;

            Button assignButton = UiFactory.Button("Assign ->", ButtonKind.Primary, delegate
            {
                Assign();
            });
            Button unassignButton = UiFactory.Button("<- Unassign", ButtonKind.Secondary, delegate
            {
                Unassign();
            });
            assignButton.AutoSize = false;
            unassignButton.AutoSize = false;
            assignButton.Dock = DockStyle.Fill;
            unassignButton.Dock = DockStyle.Fill;
            assignButton.Margin = new Padding(8, 0, 8, 8);
            unassignButton.Margin = new Padding(8, 0, 8, 0);

            TableLayoutPanel middle = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 4,
                Dock = DockStyle.Fill,
                Margin = new Padding(8, 0, 8, 0),
                Padding = Padding.Empty
            };
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            middle.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            middle.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            middle.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            middle.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            middle.Controls.Add(assignButton, 0, 1);
            middle.Controls.Add(unassignButton, 0, 2);

            CardPanel teachersCard = UiFactory.Card("Teachers", teachers);
            CardPanel sectionsCard = UiFactory.Card("Sections", sections);
            teachersCard.Dock = DockStyle.Fill;
            sectionsCard.Dock = DockStyle.Fill;
            teachersCard.Margin = new Padding(0, 0, 8, 0);
            sectionsCard.Margin = new Padding(8, 0, 0, 0);

            TableLayoutPanel assignment = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 1,
                Height = 390,
                Margin = new Padding(0, 0, 0, 16),
                Padding = Padding.Empty
            };
            assignment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42.5F));
            assignment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            assignment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42.5F));
            assignment.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            assignment.Controls.Add(teachersCard, 0, 0);
            assignment.Controls.Add(middle, 1, 0);
            assignment.Controls.Add(sectionsCard, 2, 0);
            AddBody(assignment);
            AddBody(UiFactory.Card("Current Assignments Summary", UiFactory.Row(
                UiFactory.Label("Select a teacher and a section, then use Assign or Unassign.", true)), 100));
            // Handle the teachers cell double click event.
            teachers.CellDoubleClick += delegate
            {
                EditSelectedTeacher();
            };
            // Handle the load event.
            Load += delegate
            {
                LoadData();
            };
        }

        // Load data.
        private void LoadData()
        {
            // Run the operation and handle any error.
            try
            {
                teacherRecords = AppServices.Academic.GetTeachers();
                sectionRecords = AppServices.Academic.GetSections();
                teachers.Rows.Clear();
                sections.Rows.Clear();
                // Process each teacher.
                foreach (TeacherRecord teacher in teacherRecords)
                {
                    int row = teachers.Rows.Add(teacher.FullName, teacher.EmployeeNo, teacher.Department, teacher.Email, teacher.AssignedSections);
                    teachers.Rows[row].Tag = teacher.TeacherId;
                }
                // Process each section.
                foreach (Section section in sectionRecords)
                {
                    int row = sections.Rows.Add(section.SectionName, section.SubjectName, section.TeacherName);
                    sections.Rows[row].Tag = section.SectionId;
                }
            }
            // Handle the error.
            catch (Exception ex)
            {
                string message = ex.Message.IndexOf("EmployeeNo", StringComparison.OrdinalIgnoreCase) >= 0
                    ? "Run database/04_feedback_revisions.sql against the development database first."
                    : ex.Message;
                ShowError("Unable to load teacher management.\n\n" + message);
            }
        }

        // Handle selected teacher.
        private TeacherRecord SelectedTeacher()
        {
            if (teachers.CurrentRow == null || teachers.CurrentRow.Tag == null)
                return null;
            return teacherRecords.Find(t => t.TeacherId == Convert.ToInt32(teachers.CurrentRow.Tag));
        }

        // Handle selected section.
        private Section SelectedSection()
        {
            if (sections.CurrentRow == null || sections.CurrentRow.Tag == null)
                return null;
            return sectionRecords.Find(s => s.SectionId == Convert.ToInt32(sections.CurrentRow.Tag));
        }

        // Edit selected teacher.
        private void EditSelectedTeacher()
        {
            TeacherRecord teacher = SelectedTeacher();
            // Handle a missing teacher.
            if (teacher == null)
            {
                ShowError("Select a teacher.");
                return;
            }
            EditTeacher(teacher);
        }

        // Edit teacher.
        private void EditTeacher(TeacherRecord teacher)
        {
            // Run the operation and handle any error.
            try
            {
                // Use the dialog.
                using (var dialog = new TeacherEditDialog(teacher,
                    AppServices.Academic.GetAvailableTeacherUsers(teacher == null ? (int?)null : teacher.TeacherId).ToArray()))
                    // Continue after confirmation.
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    {
                        AppServices.Academic.SaveTeacher(dialog.Edited);
                        ShowInfo("Teacher saved.\nEmployee number: " + dialog.Edited.EmployeeNo);
                        LoadData();
                    }
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to save teacher.\n\n" + ex.Message);
            }
        }

        // Assign the data.
        private void Assign()
        {
            TeacherRecord teacher = SelectedTeacher();
            Section section = SelectedSection();
            if (teacher == null || section == null)
            {
                ShowError("Select a teacher and section.");
                return;
            }
            // Run the operation and handle any error.
            try
            {
                AppServices.Academic.AssignTeacher(section.SectionId, teacher.TeacherId);
                ShowInfo("Teacher assigned.");
                LoadData();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to assign teacher.\n\n" + ex.Message);
            }
        }

        // Unassign the data.
        private void Unassign()
        {
            Section section = SelectedSection();
            // Handle a missing section.
            if (section == null)
            {
                ShowError("Select a section.");
                return;
            }
            if (!Confirm("Remove the teacher assignment from " + section.SectionName + "?"))
                return;
            // Run the operation and handle any error.
            try
            {
                AppServices.Academic.UnassignTeacher(section.SectionId);
                ShowInfo("Teacher unassigned.");
                LoadData();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to unassign teacher.\n\n" + ex.Message);
            }
        }
    }
}

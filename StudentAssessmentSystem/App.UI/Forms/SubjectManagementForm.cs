using System;
using System.Collections.Generic;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class SubjectManagementForm : PageForm
    {
        private readonly DataGridView subjects = UiFactory.Grid(
            new[] { "Subject Code", "Title", "Description", "Units" });
        private readonly TextBox search = UiFactory.TextBox("", 220);
        private List<Subject> records = new List<Subject>();

        public SubjectManagementForm()
        {
            SetHeader("Subjects & Courses", "Manage course catalog entries and unit credits.");
            Control list = UiFactory.Stack(
                UiFactory.Row(search,
                    UiFactory.Button("Add", ButtonKind.Primary,
                        delegate { EditSubject(null); }),
                    UiFactory.Button("Edit", ButtonKind.Secondary,
                        delegate { EditSelected(); }),
                    UiFactory.Button("Delete", ButtonKind.Danger,
                        delegate { DeleteSelected(); })),
                subjects);
            AddBody(UiFactory.Card("Course Catalog", list, 490));
            search.TextChanged += delegate { FillGrid(); };
            subjects.CellDoubleClick += delegate { EditSelected(); };
            Load += delegate { LoadSubjects(); };
        }

        private void LoadSubjects()
        {
            try
            {
                records = AppServices.Academic.GetSubjects();
                FillGrid();
            }
            catch (Exception ex)
            {
                ShowError("Unable to load subjects.\n\n" + ex.Message);
            }
        }

        private void FillGrid()
        {
            string value = search.Text.Trim();
            subjects.Rows.Clear();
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

        private Subject SelectedSubject()
        {
            if (subjects.CurrentRow == null || subjects.CurrentRow.Tag == null)
                return null;
            return records.Find(s => s.SubjectId == Convert.ToInt32(subjects.CurrentRow.Tag));
        }

        private void EditSelected()
        {
            Subject subject = SelectedSubject();
            if (subject == null) { ShowError("Select a subject."); return; }
            EditSubject(subject);
        }

        private void EditSubject(Subject subject)
        {
            using (var dialog = new SubjectEditDialog(subject))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    AppServices.Academic.SaveSubject(dialog.Edited);
                    ShowInfo("Subject saved.");
                    LoadSubjects();
                }
                catch (Exception ex)
                {
                    ShowError("Unable to save subject.\n\n" + ex.Message);
                }
            }
        }

        private void DeleteSelected()
        {
            Subject subject = SelectedSubject();
            if (subject == null) { ShowError("Select a subject."); return; }
            if (!Confirm("Delete " + subject.Code + "?")) return;
            try
            {
                AppServices.Academic.DeleteSubject(subject.SubjectId);
                ShowInfo("Subject deleted.");
                LoadSubjects();
            }
            catch (Exception ex)
            {
                ShowError("Unable to delete subject.\n\n" + ex.Message);
            }
        }
    }
}

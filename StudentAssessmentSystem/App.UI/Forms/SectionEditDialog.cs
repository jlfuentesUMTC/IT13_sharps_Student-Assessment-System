using System.Windows.Forms;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the section edit dialog.
    public class SectionEditDialog : BaseForm
    {
        // Keep the controls and form state.
        private readonly TextBox name = UiFactory.TextBox("", 260);
        private readonly ComboBox subject = UiFactory.Combo();
        private readonly ComboBox term = UiFactory.Combo();
        private readonly int id;

        public Section Edited { get; private set; }

        // Set up the section edit.
        public SectionEditDialog(Section section, object[] subjects, object[] terms)
        {
            Text = section == null ? "Add Section" : "Edit Section";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new System.Drawing.Size(420, 330);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            subject.Items.AddRange(subjects);
            term.Items.AddRange(terms);
            if (subject.Items.Count > 0)
                subject.SelectedIndex = 0;
            if (term.Items.Count > 0)
                term.SelectedIndex = 0;

            // Lock the automatically selected term for new sections.
            term.Enabled = section != null;
            term.AccessibleName = section == null ? "Current academic term" : "Academic term";

            Control content = UiFactory.Stack(UiFactory.Field("Section name", name),
                UiFactory.Field("Subject", subject),
                UiFactory.Field(section == null ? "Academic term (current)" : "Academic term", term),
                UiFactory.Row(UiFactory.Button("Cancel", ButtonKind.Secondary,
                delegate
                {
                    DialogResult = DialogResult.Cancel;
                }),
                UiFactory.Button("Save", ButtonKind.Primary,
                delegate
                {
                    AcceptSection();
                })));
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(24);
            Controls.Add(content);

            if (section != null)
            {
                id = section.SectionId;
                name.Text = section.SectionName;
                SelectSubject(section.SubjectId);
                SelectTerm(section.TermId);
            }
        }

        // Select subject.
        private void SelectSubject(int id)
        {
            // Process each item.
            foreach (object item in subject.Items)
                if (((Subject)item).SubjectId == id)
                {
                    subject.SelectedItem = item;
                    return;
                }
        }

        // Select term.
        private void SelectTerm(int id)
        {
            // Process each item.
            foreach (object item in term.Items)
                if (((AcademicTerm)item).TermId == id)
                {
                    term.SelectedItem = item;
                    return;
                }
        }

        // Accept section.
        private void AcceptSection()
        {
            Subject selectedSubject = subject.SelectedItem as Subject;
            AcademicTerm selectedTerm = term.SelectedItem as AcademicTerm;
            // Require the current term before accepting a new section.
            if (id == 0 && (selectedTerm == null || !selectedTerm.IsCurrent))
            {
                ShowError("Set a current academic term before adding a section.");
                return;
            }
            Edited = new Section { SectionId = id, SectionName = name.Text.Trim(),
                SubjectId = selectedSubject == null ? 0 : selectedSubject.SubjectId,
                TermId = selectedTerm == null ? 0 : selectedTerm.TermId };
            DialogResult = DialogResult.OK;
        }
    }
}

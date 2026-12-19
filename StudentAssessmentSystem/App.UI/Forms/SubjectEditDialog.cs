using System.Windows.Forms;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the subject edit dialog.
    public class SubjectEditDialog : BaseForm
    {
        // Keep the controls and form state.
        private readonly TextBox code = UiFactory.TextBox("", 280);
        private readonly TextBox title = UiFactory.TextBox("", 280);
        private readonly TextBox description = UiFactory.TextBox("", 280, true);
        private readonly NumericUpDown units = new NumericUpDown
        {
            Minimum = 1,
            Maximum = 6,
            Value = 3,
            Width = 100
        };
        private readonly int id;

        public Subject Edited { get; private set; }

        // Set up the subject edit.
        public SubjectEditDialog(Subject subject)
        {
            Text = subject == null ? "Add Subject" : "Edit Subject";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new System.Drawing.Size(420, 400);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            Control content = UiFactory.Stack(
                UiFactory.Field("Subject code", code),
                UiFactory.Field("Title", title),
                UiFactory.Field("Description", description),
                UiFactory.Field("Units", units),
                UiFactory.Row(
                UiFactory.Button("Cancel", ButtonKind.Secondary,
                delegate
                {
                    DialogResult = DialogResult.Cancel;
                }),
                UiFactory.Button("Save", ButtonKind.Primary,
                delegate
                {
                    AcceptSubject();
                })));
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(24);
            Controls.Add(content);

            if (subject != null)
            {
                id = subject.SubjectId;
                code.Text = subject.Code;
                title.Text = subject.Title;
                description.Text = subject.Description;
                units.Value = subject.Units;
            }
        }

        // Accept subject.
        private void AcceptSubject()
        {
            Edited = new Subject
            {
                SubjectId = id,
                Code = code.Text.Trim(),
                Title = title.Text.Trim(),
                Description = description.Text.Trim(),
                Units = (int)units.Value
            };
            DialogResult = DialogResult.OK;
        }
    }
}

using System;
using System.Windows.Forms;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class AcademicTermEditDialog : BaseForm
    {
        private readonly TextBox name = UiFactory.TextBox("", 250);
        private readonly TextBox year = UiFactory.TextBox("", 250);
        private readonly DateTimePicker start = new DateTimePicker();
        private readonly DateTimePicker end = new DateTimePicker();
        private readonly int id;
        public AcademicTerm Edited { get; private set; }

        public AcademicTermEditDialog(AcademicTerm term)
        {
            Text = term == null ? "Add Academic Term" : "Edit Academic Term";
            StartPosition = FormStartPosition.CenterParent; ClientSize = new System.Drawing.Size(390, 360);
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
            Controls.Add(UiFactory.Stack(UiFactory.Field("Term name", name), UiFactory.Field("Academic year", year),
                UiFactory.Field("Start date", start), UiFactory.Field("End date", end),
                UiFactory.Row(UiFactory.Button("Cancel", ButtonKind.Secondary, delegate { DialogResult = DialogResult.Cancel; }),
                    UiFactory.Button("Save", ButtonKind.Primary, delegate { Accept(); }))));
            Controls[0].Dock = DockStyle.Fill; Controls[0].Padding = new Padding(24);
            if (term != null) { id = term.TermId; name.Text = term.Name; year.Text = term.AcademicYear; start.Value = term.StartDate; end.Value = term.EndDate; }
            else { start.Value = DateTime.Today; end.Value = DateTime.Today.AddMonths(4); }
        }

        private void Accept()
        {
            Edited = new AcademicTerm { TermId = id, Name = name.Text.Trim(), AcademicYear = year.Text.Trim(), StartDate = start.Value.Date, EndDate = end.Value.Date };
            DialogResult = DialogResult.OK;
        }
    }
}

using System.Windows.Forms;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class StudentEditDialog : BaseForm
    {
        private readonly TextBox number = UiFactory.TextBox("", 250);
        private readonly TextBox first = UiFactory.TextBox("", 250);
        private readonly TextBox middle = UiFactory.TextBox("", 250);
        private readonly TextBox last = UiFactory.TextBox("", 250);
        private readonly TextBox email = UiFactory.TextBox("", 250);
        private readonly TextBox contact = UiFactory.TextBox("", 250);
        private readonly TextBox address = UiFactory.TextBox("", 250, true);
        private readonly ComboBox account = UiFactory.Combo();
        private readonly int id;
        public StudentRecord Edited { get; private set; }

        public StudentEditDialog(StudentRecord student, object[] accounts)
        {
            Text = student == null ? "Add Student" : "Edit Student";
            StartPosition = FormStartPosition.CenterParent; ClientSize = new System.Drawing.Size(470, 610);
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
            account.Items.AddRange(accounts); if (account.Items.Count > 0) account.SelectedIndex = 0;
            FlowLayoutPanel content = UiFactory.Stack(UiFactory.Field("Student number", number),
                UiFactory.Field("Linked Student account", account), UiFactory.Field("First name", first),
                UiFactory.Field("Middle name", middle), UiFactory.Field("Last name", last),
                UiFactory.Field("Email", email), UiFactory.Field("Contact number", contact),
                UiFactory.Field("Address", address), UiFactory.Row(
                    UiFactory.Button("Cancel", ButtonKind.Secondary, delegate { DialogResult = DialogResult.Cancel; }),
                    UiFactory.Button("Save", ButtonKind.Primary, delegate { AcceptStudent(); })));
            content.Dock = DockStyle.Fill; content.Padding = new Padding(24); content.AutoScroll = true; Controls.Add(content);
            if (student != null)
            {
                id = student.StudentId; number.Text = student.StudentNumber; first.Text = student.FirstName;
                middle.Text = student.MiddleName; last.Text = student.LastName; email.Text = student.Email;
                contact.Text = student.ContactNo; address.Text = student.Address;
                foreach (object value in account.Items) if (((LookupItem)value).Id == student.UserId) account.SelectedItem = value;
            }
        }

        private void AcceptStudent()
        {
            LookupItem linked = account.SelectedItem as LookupItem;
            Edited = new StudentRecord { StudentId = id, UserId = linked == null ? 0 : linked.Id,
                StudentNumber = number.Text.Trim(), FirstName = first.Text.Trim(), MiddleName = middle.Text.Trim(),
                LastName = last.Text.Trim(), Email = email.Text.Trim(), ContactNo = contact.Text.Trim(), Address = address.Text.Trim() };
            DialogResult = DialogResult.OK;
        }
    }
}

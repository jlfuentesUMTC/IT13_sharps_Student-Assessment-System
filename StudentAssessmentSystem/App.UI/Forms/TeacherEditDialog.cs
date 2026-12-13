using System.Windows.Forms;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class TeacherEditDialog : BaseForm
    {
        private readonly ComboBox account = UiFactory.Combo();
        private readonly TextBox employeeNo = UiFactory.TextBox("", 260);
        private readonly ComboBox department = UiFactory.Combo("IT Department", "CS Department");
        private readonly TextBox email = UiFactory.TextBox("", 260);
        private readonly TextBox contact = UiFactory.TextBox("", 260);
        private readonly int id;
        public TeacherRecord Edited { get; private set; }

        public TeacherEditDialog(TeacherRecord teacher, object[] accounts)
        {
            Text = teacher == null ? "Add Teacher" : "Edit Teacher";
            StartPosition = FormStartPosition.CenterParent; ClientSize = new System.Drawing.Size(430, 430);
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
            account.Items.AddRange(accounts); if (account.Items.Count > 0) account.SelectedIndex = 0;
            Control content = UiFactory.Stack(UiFactory.Field("Linked Teacher account", account),
                UiFactory.Field("Employee number", employeeNo), UiFactory.Field("Department", department),
                UiFactory.Field("Email", email), UiFactory.Field("Contact number", contact),
                UiFactory.Row(UiFactory.Button("Cancel", ButtonKind.Secondary, delegate { DialogResult = DialogResult.Cancel; }),
                    UiFactory.Button("Save", ButtonKind.Primary, delegate { AcceptTeacher(); })));
            content.Dock = DockStyle.Fill; content.Padding = new Padding(24); Controls.Add(content);
            if (teacher != null)
            {
                id = teacher.TeacherId; employeeNo.Text = teacher.EmployeeNo; department.SelectedItem = teacher.Department;
                email.Text = teacher.Email; contact.Text = teacher.ContactNo;
                foreach (object value in account.Items) if (((LookupItem)value).Id == teacher.UserId) account.SelectedItem = value;
            }
        }
        private void AcceptTeacher()
        {
            LookupItem linked = account.SelectedItem as LookupItem;
            Edited = new TeacherRecord { TeacherId = id, UserId = linked == null ? 0 : linked.Id,
                EmployeeNo = employeeNo.Text.Trim(), Department = System.Convert.ToString(department.SelectedItem),
                Email = email.Text.Trim(), ContactNo = contact.Text.Trim() };
            DialogResult = DialogResult.OK;
        }
    }
}

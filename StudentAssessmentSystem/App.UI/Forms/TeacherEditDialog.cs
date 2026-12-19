using System;
using System.Drawing;
using System.Windows.Forms;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the teacher edit dialog.
    public class TeacherEditDialog : BaseForm
    {
        // Keep the controls and form state.
        private readonly ComboBox account = UiFactory.Combo();
        private readonly TextBox employeeNo = UiFactory.TextBox("", 280);
        private readonly ComboBox department = UiFactory.Combo("IT Department", "CS Department", "Department of Computing Education");
        private readonly TextBox email = UiFactory.TextBox("", 280);
        private readonly TextBox contact = UiFactory.TextBox("", 280);
        private readonly Label employeeHint = UiFactory.Label("Employee number is assigned automatically when you save.", false, Theme.Muted);
        private readonly Button save;
        private readonly int id;
        public TeacherRecord Edited { get; private set; }

        // Set up the teacher edit.
        public TeacherEditDialog(TeacherRecord teacher, object[] accounts)
        {
            Text = teacher == null ? "Add Teacher" : "Edit Teacher";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(455, 490);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            employeeNo.ReadOnly = true;
            employeeNo.TabStop = false;
            employeeNo.AccessibleName = "Automatically assigned employee number";
            employeeNo.Text = "EMP-" + DateTime.UtcNow.AddHours(8).Year.ToString() + "-###";
            employeeHint.MaximumSize = new Size(365, 0);
            account.Width = 310;
            department.Width = 310;
            account.Items.AddRange(accounts);
            if (teacher == null && account.Items.Count > 0)
                account.SelectedIndex = 0;
            email.MaxLength = 100;
            contact.MaxLength = 20;
            save = UiFactory.Button("Save", ButtonKind.Primary, delegate
            {
                AcceptTeacher();
            });

            FlowLayoutPanel content = UiFactory.Stack(
                UiFactory.Field("Linked Teacher account", account),
                UiFactory.Field("Employee number (automatic)", employeeNo),
                employeeHint,
                UiFactory.Field("Department", department),
                UiFactory.Field("Email", email),
                UiFactory.Field("Contact number", contact),
                UiFactory.Row(
                UiFactory.Button("Cancel", ButtonKind.Secondary, delegate
                {
                    DialogResult = DialogResult.Cancel;
                }),
                save));
            employeeNo.BackColor = Theme.Subtle;
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(24);
            content.AutoScroll = true;
            content.AutoSize = false;
            Controls.Add(content);

            if (teacher != null)
            {
                id = teacher.TeacherId;
                // Check for missing input.
                if (!string.IsNullOrWhiteSpace(teacher.EmployeeNo))
                {
                    employeeNo.Text = teacher.EmployeeNo;
                    employeeHint.Text = "Existing employee number is retained.";
                }
                // Check for missing input.
                if (!string.IsNullOrWhiteSpace(teacher.Department))
                {
                    // Keep legacy department names in edit mode.
                    if (!department.Items.Contains(teacher.Department))
                        department.Items.Add(teacher.Department);
                    department.SelectedItem = teacher.Department;
                }
                email.Text = teacher.Email;
                contact.Text = teacher.ContactNo;
                // Process each value.
                foreach (object value in account.Items)
                    if (((LookupItem)value).Id == teacher.UserId)
                        account.SelectedItem = value;
            }
            // Handle the account selected index changed event.
            account.SelectedIndexChanged += delegate
            {
                UpdateSaveState();
            };
            // Handle the department selected index changed event.
            department.SelectedIndexChanged += delegate
            {
                UpdateSaveState();
            };
            UpdateSaveState();
        }

        // Update save state.
        private void UpdateSaveState()
        {
            save.Enabled = account.SelectedItem is LookupItem && department.SelectedItem != null;
        }

        // Accept teacher.
        private void AcceptTeacher()
        {
            LookupItem linked = account.SelectedItem as LookupItem;
            // Handle a missing linked.
            if (linked == null)
            {
                ShowError("Select an active Teacher account.");
                return;
            }
            // Handle a missing selected item.
            if (department.SelectedItem == null)
            {
                ShowError("Select a department.");
                return;
            }
            Edited = new TeacherRecord
            {
                TeacherId = id, UserId = linked.Id,
                // The repository always reads/allocates the authoritative number.
                EmployeeNo = null, Department = Convert.ToString(department.SelectedItem),
                Email = email.Text.Trim(), ContactNo = contact.Text.Trim()
            };
            DialogResult = DialogResult.OK;
        }
    }
}

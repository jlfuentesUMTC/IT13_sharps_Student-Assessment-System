using System;
using System.Drawing;
using System.Windows.Forms;
using App.Models.Academic;
using App.Models.Users;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the student edit dialog.
    public class StudentEditDialog : BaseForm
    {
        // Keep the controls and form state.
        private readonly TextBox number = UiFactory.TextBox("", 270);
        private readonly TextBox first = UiFactory.TextBox("", 270);
        private readonly TextBox middle = UiFactory.TextBox("", 90);
        private readonly TextBox last = UiFactory.TextBox("", 270);
        private readonly TextBox email = UiFactory.TextBox("", 270);
        private readonly TextBox contact = UiFactory.TextBox("", 270);
        private readonly TextBox address = UiFactory.TextBox("", 270, true);
        private readonly ComboBox account = UiFactory.Combo();
        private readonly Label verificationHint = UiFactory.Label("Complete the required name fields to link an account.", false, Theme.Muted);
        private readonly Button save;
        private readonly int id;
        public StudentRecord Edited { get; private set; }

        // Set up the student edit.
        public StudentEditDialog(StudentRecord student, object[] accounts)
        {
            Text = student == null ? "Add Student" : "Edit Student";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(510, 690);
            MinimumSize = new Size(450, 540);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            number.ReadOnly = true;
            number.TabStop = false;
            number.Text = DateTime.UtcNow.AddHours(8).Year.ToString() + "-#####";
            number.AccessibleName = "Automatically assigned student ID number";
            last.MaxLength = first.MaxLength = 50;
            middle.MaxLength = 1;
            middle.CharacterCasing = CharacterCasing.Upper;
            email.MaxLength = 100;
            contact.MaxLength = 20;
            address.MaxLength = 200;
            account.Width = 330;
            account.Enabled = false;
            account.Items.AddRange(accounts);
            verificationHint.MaximumSize = new Size(410, 0);
            save = UiFactory.Button("Save", ButtonKind.Primary, delegate
            {
                AcceptStudent();
            });
            FlowLayoutPanel content = UiFactory.Stack(
                UiFactory.Field("Student ID Number", number),
                UiFactory.Field("Last Name", last), UiFactory.Field("First Name", first),
                UiFactory.Field("Middle Initial (optional)", middle),
                UiFactory.Field("Verify / Linked Student account", account), verificationHint,
                UiFactory.Field("Email (optional)", email),
                UiFactory.Field("Contact number (optional)", contact),
                UiFactory.Field("Address (optional)", address),
                UiFactory.Row(UiFactory.Button("Cancel", ButtonKind.Secondary, delegate
                {
                    DialogResult = DialogResult.Cancel;
                }), save));
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(24);
            content.AutoScroll = true;
            content.AutoSize = false;
            Controls.Add(content);
            if (student != null)
            {
                id = student.StudentId;
                number.Text = student.StudentNumber;
                first.Text = student.FirstName;
                middle.Text = student.MiddleInitial;
                last.Text = student.LastName;
                email.Text = student.Email;
                contact.Text = student.ContactNo;
                address.Text = student.Address;
                // Process each value.
                foreach (object value in account.Items)
                    if (((LookupItem)value).Id == student.UserId)
                        account.SelectedItem = value;
            }
            // Handle the first text changed event.
            first.TextChanged += delegate
            {
                UpdateVerification();
            };
            // Handle the last text changed event.
            last.TextChanged += delegate
            {
                UpdateVerification();
            };
            // Handle the middle text changed event.
            middle.TextChanged += delegate
            {
                UpdateVerification();
            };
            // Handle the account selected index changed event.
            account.SelectedIndexChanged += delegate
            {
                UpdateVerification();
            };
            UpdateVerification();
        }

        // Update verification.
        private void UpdateVerification()
        {
            bool ready = false;
            // Run the operation and handle any error.
            try
            {
                PersonName.Format(first.Text, last.Text, middle.Text);
                ready = true;
            }
            // Handle the error.
            catch (InvalidOperationException)
            {
            }
            account.Enabled = ready;
            LookupItem linked = account.SelectedItem as LookupItem;
            save.Enabled = ready && linked != null;
            if (id == 0)
            {
                // Display the actual reserved account ID whenever one exists.
                // Older ten-digit reservations are preserved, never shortened.
                string reserved = linked == null ? null : linked.AccountUsername;
                number.Text = !string.IsNullOrWhiteSpace(reserved) &&
                    System.Text.RegularExpressions.Regex.IsMatch(reserved, @"^[0-9]{4}-([0-9]{5}|[0-9]{10})$")
                    ? reserved : DateTime.UtcNow.AddHours(8).Year.ToString() + "-#####";
            }
            verificationHint.Text = !ready ? "Complete the required name fields to link an account."
                : account.Items.Count == 0 ? "Create an active Student account in User Management first."
                : linked == null ? "Select the Student account to verify the record."
                : id == 0 && number.Text.EndsWith("#####", StringComparison.Ordinal)
                ? "A unique five-digit student number will be assigned when you save."
                : "Student account selected. Student number is read-only.";
        }

        // Accept student.
        private void AcceptStudent()
        {
            // Run the operation and handle any error.
            try
            {
                string display = PersonName.Format(first.Text, last.Text, middle.Text);
                LookupItem linked = account.SelectedItem as LookupItem;
                // Handle a missing linked.
                if (linked == null)
                    throw new InvalidOperationException("Select a linked Student account.");
                Edited = new StudentRecord { StudentId = id, UserId = linked.Id,
                    StudentNumber = id == 0 ? null : number.Text, FirstName = first.Text.Trim(),
                    MiddleInitial = PersonName.NormalizeInitial(middle.Text), LastName = last.Text.Trim(),
                    FullName = display, Email = email.Text.Trim(), ContactNo = contact.Text.Trim(), Address = address.Text.Trim() };
                DialogResult = DialogResult.OK;
            }
            // Handle the error.
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}

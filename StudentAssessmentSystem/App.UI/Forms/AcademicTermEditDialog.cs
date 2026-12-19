using System;
using System.Drawing;
using System.Windows.Forms;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the academic term edit dialog.
    public class AcademicTermEditDialog : BaseForm
    {
        // Keep the controls and form state.
        private readonly ComboBox name = UiFactory.Combo("1st Semester", "2nd Semester", "Summer");
        private readonly TextBox year = UiFactory.TextBox("", 280);
        private readonly DateTimePicker start = new DateTimePicker();
        private readonly DateTimePicker end = new DateTimePicker();
        private readonly Label dateHint = UiFactory.Label("", false, Theme.Muted);
        private readonly Button save;
        private readonly int id;
        private bool updatingDates;
        public AcademicTerm Edited { get; private set; }

        // Set up the academic term edit.
        public AcademicTermEditDialog(AcademicTerm term)
        {
            Text = term == null ? "Add Academic Term" : "Edit Academic Term";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(440, 455);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            name.Width = 280;
            year.ReadOnly = true;
            year.TabStop = false;
            year.AccessibleName = "Automatically calculated academic year";
            start.Width = end.Width = 280;
            start.Format = end.Format = DateTimePickerFormat.Custom;
            start.CustomFormat = end.CustomFormat = "MMM dd, yyyy";
            dateHint.MaximumSize = new Size(365, 0);
            save = UiFactory.Button("Save", ButtonKind.Primary, delegate
            {
                Accept();
            });

            FlowLayoutPanel content = UiFactory.Stack(
                UiFactory.Field("Term name", name),
                UiFactory.Field("Start date", start),
                UiFactory.Field("End date", end),
                UiFactory.Field("Academic year (automatic)", year),
                dateHint,
                UiFactory.Row(
                UiFactory.Button("Cancel", ButtonKind.Secondary, delegate
                {
                    DialogResult = DialogResult.Cancel;
                }),
                save));
            year.BackColor = Theme.Subtle;
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(24);
            content.AutoSize = false;
            content.AutoScroll = true;
            Controls.Add(content);

            if (term != null)
            {
                id = term.TermId;
                start.Value = term.StartDate.Date;
                end.Value = term.EndDate.Date;
                string termName = term.Name == "Summer Term" ? "Summer" : term.Name;
                name.SelectedItem = termName;
                if (!name.Items.Contains(termName))
                    name.SelectedIndex = -1;
            }
            else
            {
                DateTime today = DateTime.Today;
                // If today is the final day of an academic year, a new term
                // cannot start today and still end within that year.
                if (today == AcademicTerm.AcademicYearEndFor(today))
                    today = today.AddDays(1);
                start.Value = today;
                DateTime proposedEnd = today.AddMonths(4);
                DateTime latestEnd = AcademicTerm.AcademicYearEndFor(today);
                end.Value = proposedEnd > latestEnd ? latestEnd : proposedEnd;
                name.SelectedIndex = today.Month >= 8 ? 0 : today.Month >= 6 ? 2 : 1;
            }

            // Handle the start value changed event.
            start.ValueChanged += delegate
            {
                UpdateEndDateBounds();
            };
            // Handle the end value changed event.
            end.ValueChanged += delegate
            {
                if (!updatingDates)
                    ValidateDates(null);
            };
            // Handle the name selected index changed event.
            name.SelectedIndexChanged += delegate
            {
                if (!updatingDates)
                    ValidateDates(null);
            };
            UpdateEndDateBounds();
        }

        // Update end date bounds.
        private void UpdateEndDateBounds()
        {
            if (updatingDates)
                return;
            updatingDates = true;
            string adjustment = null;
            // Run the operation and handle any error.
            try
            {
                DateTime selectedStart = start.Value.Date;
                DateTime earliestEnd = selectedStart.AddDays(1);
                DateTime latestEnd = AcademicTerm.AcademicYearEndFor(selectedStart);
                if (latestEnd > DateTimePicker.MaximumDateTime.Date)
                    latestEnd = DateTimePicker.MaximumDateTime.Date;

                // July 31 is the last available end date, not a valid start
                // for a positive-duration term in the same academic year.
                if (earliestEnd > latestEnd)
                {
                    end.Enabled = false;
                }
                else
                {
                    DateTime oldEnd = end.Value.Date;
                    DateTime newEnd = oldEnd < earliestEnd ? earliestEnd :
                    oldEnd > latestEnd ? latestEnd : oldEnd;

                    // Reset existing constraints first, then set the new value
                    // before restricting the picker to the new valid interval.
                    end.MinDate = DateTimePicker.MinimumDateTime;
                    end.MaxDate = DateTimePicker.MaximumDateTime;
                    end.Value = newEnd;
                    end.MinDate = earliestEnd;
                    end.MaxDate = latestEnd;
                    end.Enabled = true;
                    if (oldEnd != newEnd)
                        adjustment = "End date adjusted to " + newEnd.ToString("MMM dd, yyyy") + ". Please review. ";
                }
            }
            // Clean up after the operation.
            finally
            {
                updatingDates = false;
            }
            ValidateDates(adjustment);
        }

        // Validate dates.
        private void ValidateDates(string adjustment)
        {
            year.Clear();
            save.Enabled = false;
            if (!end.Enabled)
            {
                dateHint.ForeColor = Theme.DangerText;
                dateHint.Text = "No later end date is available in this academic year. Choose an earlier start date or the next academic year.";
                return;
            }

            // Run the operation and handle any error.
            try
            {
                year.Text = AcademicTerm.AcademicYearFor(start.Value, end.Value);
                save.Enabled = AcademicTerm.IsValidTermName(Convert.ToString(name.SelectedItem));
                dateHint.ForeColor = adjustment == null ? Theme.Muted : Theme.WarningText;
                dateHint.Text = (adjustment ?? "") + "End date must be between " +
                    end.MinDate.ToString("MMM dd, yyyy") + " and " + end.MaxDate.ToString("MMM dd, yyyy") + ".";
                if (!save.Enabled)
                    dateHint.Text += " Select a term name.";
            }
            // Handle the error.
            catch (InvalidOperationException ex)
            {
                dateHint.ForeColor = Theme.DangerText;
                dateHint.Text = ex.Message;
            }
        }

        // Accept the data.
        private void Accept()
        {
            if (!AcademicTerm.IsValidTermName(Convert.ToString(name.SelectedItem)))
            {
                ShowError("Select a term name.");
                return;
            }
            if (!end.Enabled)
            {
                ShowError("Choose a valid date range in one academic year.");
                return;
            }
            // Run the operation and handle any error.
            try
            {
                string academicYear = AcademicTerm.AcademicYearFor(start.Value, end.Value);
                Edited = new AcademicTerm { TermId = id, Name = Convert.ToString(name.SelectedItem),
                    AcademicYear = academicYear, StartDate = start.Value.Date, EndDate = end.Value.Date };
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

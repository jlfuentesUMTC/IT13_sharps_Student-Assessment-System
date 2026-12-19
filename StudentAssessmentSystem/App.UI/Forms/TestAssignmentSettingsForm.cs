using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.Models.Tests;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the test assignment settings screen.
    public class TestAssignmentSettingsForm : PageForm
    {
        public override string NavKey
        {
            get
            {
                return "TestListForm";
            }
        }
        private readonly CheckedListBox sections = new CheckedListBox { Height = 140, Dock = DockStyle.Fill };
        private readonly DateTimePicker start = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "MM/dd/yyyy, hh:mm tt", Width = 220 };
        private readonly DateTimePicker end = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "MM/dd/yyyy, hh:mm tt", Width = 220 };
        private readonly CheckBox randomQuestions = new CheckBox { Text = "Randomize questions", Checked = true, AutoSize = true };
        private readonly CheckBox randomChoices = new CheckBox { Text = "Randomize choices", Checked = true, AutoSize = true };
        private readonly CheckBox showAnswers = new CheckBox { Text = "Show correct answers after submission", AutoSize = true };
        private readonly CheckBox allowReview = new CheckBox { Text = "Allow answer review", Checked = true, AutoSize = true };
        private Test test;

        // Set up the test assignment settings.
        public TestAssignmentSettingsForm()
        {
            SetHeader("Assign Test", "Choose sections, schedule, and delivery settings.");
            start.Value = DateTime.Now.AddHours(1);
            end.Value = DateTime.Now.AddHours(2);
            Control schedule = UiFactory.Stack(UiFactory.Field("Start", start), UiFactory.Field("End", end));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Sections", sections, 220), UiFactory.Card("Schedule", schedule, 220), 55F, 240));
            Control settings = UiFactory.Stack(randomQuestions, randomChoices, showAnswers, allowReview);
            AddBody(UiFactory.Card("Test Settings", settings, 180));
            AddBody(UiFactory.Row(UiFactory.NavButton("Cancel", "TestListForm"), UiFactory.Button("Assign Test", ButtonKind.Primary, delegate
            {
                SaveAssignment();
            })));
            // Handle the load event.
            Load += delegate
            {
                LoadAssignment();
            };
        }

        // Load assignment.
        private void LoadAssignment()
        {
            // Run the operation and handle any error.
            try
            {
                test = AppServices.Tests.GetAll().FirstOrDefault(t => t.TestId == AppSession.Instance.SelectedTestId);
                // Handle a missing test.
                if (test == null)
                    throw new InvalidOperationException("Select a test from the test list.");
                Text = "Assign " + test.Title;
                sections.Items.Clear();
                // Process each section.
                foreach (Section section in AppServices.Tests.GetSectionsBySubject(test.SubjectId))
                    sections.Items.Add(section);
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to load assignment details.\n\n" + ex.Message);
            }
        }

        // Save assignment.
        private void SaveAssignment()
        {
            // Run the operation and handle any error.
            try
            {
                var instances = new List<TestInstance>();
                // Process each value.
                foreach (object value in sections.CheckedItems)
                {
                    Section section = (Section)value;
                    instances.Add(new TestInstance { TestId = test.TestId, SectionId = section.SectionId,
                        StartTime = start.Value, EndTime = end.Value, RandomizeQuestions = randomQuestions.Checked,
                        RandomizeChoices = randomChoices.Checked, ShowCorrectAnswers = showAnswers.Checked,
                        AllowReview = allowReview.Checked, Status = start.Value <= DateTime.Now ? "Open" : "Scheduled" });
                }
                AppServices.Tests.Assign(test.TestId, instances);
                ShowInfo("Test assigned.");
                MainForm.Current.ShowPage("TestListForm");
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to assign the test.\n\n" + ex.Message);
            }
        }
    }
}

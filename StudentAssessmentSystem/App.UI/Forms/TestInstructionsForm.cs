using System;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Tests;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the test instructions screen.
    public class TestInstructionsForm : PageForm
    {
        // Keep the controls and form state.
        private AvailableTest selectedTest;

        public override string NavKey
        {
            get
            {
                return "AvailableTestsForm";
            }
        }

        // Set up the test instructions.
        public TestInstructionsForm()
        {
            SetHeader(
                "Test Instructions",
                "Review all instructions before beginning.");

            AppSession session = AppSession.Instance;

            selectedTest = session.SelectedTest;

            // Check the user role.
            if (session.Role != UserRole.Student ||
                !session.StudentId.HasValue ||
                selectedTest == null)
            {
                ShowUnavailable(
                    "Please select an available test first.");

                return;
            }

            // Run the operation and handle any error.
            try
            {
                LoadInstructions();
            }
            // Handle the error.
            catch (Exception)
            {
                ShowUnavailable(
                    "Unable to retrieve test instructions. " +
                    "Please check your database connection.");
            }
        }

        // Load instructions.
        private void LoadInstructions()
        {
            AppSession session = AppSession.Instance;

            AvailableTest latest =
                AppServices.Tests.GetAvailableTest(
                session.StudentId.Value,
                selectedTest.InstanceId);

            if (latest == null ||
                AppServices.Tests.GetAvailabilityStatus(latest)
                != "Open")
            {
                ShowUnavailable(
                    "This examination is no longer available.");

                return;
            }

            selectedTest = latest;
            session.SelectedTest = latest;

            Test test = AppServices.Tests.GetAll()
                .FirstOrDefault(
                t => t.TestId == selectedTest.TestId);

            // Handle a missing test.
            if (test == null)
            {
                ShowUnavailable(
                    "Examination details could not be found.");

                return;
            }

            if (test.ItemCount <= 0 ||
                test.TotalPoints <= 0 ||
                test.DurationMinutes <= 0)
            {
                ShowUnavailable(
                    "This examination has an invalid configuration.");

                return;
            }

            string instructions =
                string.IsNullOrWhiteSpace(test.Instructions)
                ? "No additional instructions provided."
                : test.Instructions;

            Label warning = UiFactory.Label(
                "The timer starts when you click Begin Test. " +
                "The examination is subject to its scheduled time limit.",
                true,
                Theme.WarningText);

            warning.BackColor = Theme.WarningBack;
            warning.Padding = new Padding(10);

            CheckBox read = new CheckBox
            {
                Text = "I have read the instructions.",
                AutoSize = true,
                Font = Theme.Bold
            };

            Button begin = UiFactory.Button(
                "Begin Test",
                ButtonKind.Primary,
                delegate
                {
                    BeginTest();
                });

            begin.Enabled = false;

            // Handle the read checked changed event.
            read.CheckedChanged += delegate
            {
                begin.Enabled = read.Checked;
            };

            Control details = UiFactory.Stack(

                UiFactory.Label(test.Title, true),

                UiFactory.Label(
                selectedTest.SubjectCode + " - " +
                selectedTest.SectionName,
                false,
                Theme.Muted),

                UiFactory.Row(

                UiFactory.Label(
                "Items: " + test.ItemCount,
                true),

                UiFactory.Label(
                "Time Limit: " +
                test.DurationMinutes + " minutes",
                true),

                UiFactory.Label(
                "Passing Score: " +
                test.PassingScore.ToString("0.##") + "%",
                true),

                UiFactory.Label(
                "Total Points: " +
                test.TotalPoints.ToString("0.##"),
                true)
            ),

                UiFactory.Label(
                "Schedule",
                true),

                UiFactory.Label(
                selectedTest.StartTime.ToString(
                "MMM dd, yyyy hh:mm tt") +
                " - " +
                selectedTest.EndTime.ToString(
                "MMM dd, yyyy hh:mm tt")),

                UiFactory.Label(
                "Instructions",
                true),

                UiFactory.Label(instructions),

                warning,

                read,

                UiFactory.Row(

                UiFactory.NavButton(
                "Back",
                "AvailableTestsForm"),

                begin
            )
            );

            AddBody(
                UiFactory.Card(
                "Before You Begin",
                details,
                480));
        }

        // Handle begin test.
        private void BeginTest()
        {
            AppSession session = AppSession.Instance;

            // Check the user role.
            if (session.Role != UserRole.Student ||
                !session.StudentId.HasValue ||
                selectedTest == null)
            {
                MessageBox.Show(
                    "Invalid student session.");

                return;
            }

            // Run the operation and handle any error.
            try
            {
                AvailableTest latest =
                    AppServices.Tests.GetAvailableTest(
                    session.StudentId.Value,
                    selectedTest.InstanceId);

                if (latest == null ||
                    AppServices.Tests.GetAvailabilityStatus(latest)
                    != "Open")
                {
                    MessageBox.Show(
                        "This examination is no longer open.",
                        "Test Unavailable",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    MainForm.Current.ShowPage(
                        "AvailableTestsForm");

                    return;
                }

                session.SelectedTest = latest;
                session.SelectedResultId = null;

                MainForm.Current.ShowDialogByName(
                    "TestTakingForm");
            }
            // Handle the error.
            catch (Exception)
            {
                MessageBox.Show(
                    "Unable to start the examination. " +
                    "Please try again.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Show unavailable.
        private void ShowUnavailable(string message)
        {
            AddBody(
                UiFactory.Card(
                "Test Unavailable",
                UiFactory.Stack(

                UiFactory.Label(
                message,
                true,
                Theme.DangerText),

                UiFactory.NavButton(
                "Back to Available Tests",
                "AvailableTestsForm")
            ),
                180));
        }
    }
}

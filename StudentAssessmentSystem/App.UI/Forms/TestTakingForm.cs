using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Results;
using App.Models.Tests;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the test taking screen.
    public class TestTakingForm : BaseForm
    {
        // Keep the controls and form state.
        private readonly Label timerLabel = new Label();
        private readonly Label progressLabel = new Label();
        private readonly Label warningLabel = new Label();

        // Keep confirmation inside the exam instead of opening a dialog.
        private readonly FlowLayoutPanel confirmationPanel =
            new FlowLayoutPanel();

        private readonly Label confirmationPrompt = new Label();

        private readonly RichTextBox questionLabel =
            new RichTextBox();

        private readonly PictureBox questionImage =
            new PictureBox();

        private readonly FlowLayoutPanel choices =
            new FlowLayoutPanel();

        private readonly FlowLayoutPanel navigator =
            new FlowLayoutPanel();

        private readonly Timer examTimer =
            new Timer { Interval = 1000 };

        private readonly Dictionary<int, int> chosen =
            new Dictionary<int, int>();

        private readonly Random random = new Random();

        private List<MultipleChoiceQuestion> questions =
            new List<MultipleChoiceQuestion>();

        private AvailableTest selectedTest;

        private Button previousButton;
        private Button nextButton;
        private Button submitButton;

        private int studentId;
        private int currentIndex;

        private DateTime startedAt;
        private DateTime deadline;

        private TimeSpan remaining;

        private bool initialized;
        private bool submitting;
        private bool submitted;
        private bool rendering;
        private bool expired;
        private bool warning;
        private bool confirmingSubmission;
        private bool securityLimitReached;
        private int leaveCount;

        // Keep security and save messages visible without stacking pop-ups.
        private string securityStatus = string.Empty;
        private string operationStatus = string.Empty;

        // Set up the test taking.
        public TestTakingForm()
        {
            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;
            TopMost = true;
            ShowInTaskbar = false;
            ControlBox = false;
            KeyPreview = true;

            // Handle the shown event.
            Shown += delegate
            {
                InitializeTest();
            };

            FormClosing += HandleFormClosing;
            Deactivate += HandleDeactivate;

            // Handle the form closed event.
            FormClosed += delegate
            {
                KeyboardLock.Disable();
                examTimer.Stop();
                examTimer.Dispose();
            };
        }

        // Initialize test.
        private void InitializeTest()
        {
            AppSession session = AppSession.Instance;

            // Check the user role.
            if (session.Role != UserRole.Student ||
                !session.StudentId.HasValue ||
                session.SelectedTest == null)
            {
                ShowInfo("Invalid student or examination session.");
                Close();
                return;
            }

            // Run the operation and handle any error.
            try
            {
                studentId = session.StudentId.Value;

                selectedTest =
                    AppServices.Tests.GetAvailableTest(
                    studentId,
                    session.SelectedTest.InstanceId);

                if (selectedTest == null ||
                    AppServices.Tests.GetAvailabilityStatus(
                    selectedTest) != "Open")
                {
                    ShowInfo("This examination is no longer open.");
                    Close();
                    return;
                }

                questions = AppServices.Tests.GetQuestions(
                    selectedTest.TestId);

                if (questions == null ||
                    questions.Count == 0)
                {
                    ShowInfo("No examination questions were found.");
                    Close();
                    return;
                }

                if (questions.Any(q =>
                    q.Choices == null ||
                    q.Choices.Count == 0))
                {
                    ShowInfo("The examination contains invalid questions.");
                    Close();
                    return;
                }

                if (selectedTest.RandomizeQuestions)
                    Shuffle(questions);

                foreach (MultipleChoiceQuestion question
                    in questions)
                {
                    List<QuestionChoice> ordered =
                        question.Choices
                        .OrderBy(c => c.DisplayOrder)
                        .ToList();

                    if (selectedTest.RandomizeChoices)
                        Shuffle(ordered);

                    question.Choices.Clear();
                    question.Choices.AddRange(ordered);
                }

                session.SelectedTest = selectedTest;
                session.SelectedResultId = null;

                Text = selectedTest.Title;

                BuildLayout();

                startedAt = DateTime.Now;

                DateTime durationDeadline =
                    startedAt.AddMinutes(
                    selectedTest.DurationMinutes);

                deadline =
                    durationDeadline < selectedTest.EndTime
                    ? durationDeadline
                    : selectedTest.EndTime;

                if (deadline <= startedAt)
                {
                    ShowInfo("The examination schedule has ended.");
                    Close();
                    return;
                }

                remaining = deadline - startedAt;

                initialized = true;
                KeyboardLock.Enable(QueueShortcutWarning);

                ShowQuestion(0);

                examTimer.Tick += TimerTick;
                examTimer.Start();
            }
            // Handle the error.
            catch (Exception ex)
            {
                // Stop security checks before reporting an initialization error.
                initialized = false;
                KeyboardLock.Disable();
                MessageBox.Show(
                    this,
                    "Unable to load the examination.\n\n" +
                    ex.Message,
                    "Examination Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Close();
            }
        }

        private void Shuffle<T>(IList<T> items)
        {
            // Process the items in order.
            for (int i = items.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);

                T temporary = items[i];
                items[i] = items[j];
                items[j] = temporary;
            }
        }

        // Build layout.
        private void BuildLayout()
        {
            Panel top = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Theme.PrimaryDark,
                Padding = new Padding(18)
            };

            Label title =
                UiFactory.Label(selectedTest.Title, true);

            title.Dock = DockStyle.Left;
            title.ForeColor = Color.White;
            title.Font = Theme.CardTitle;

            timerLabel.Font = Theme.Timer;
            timerLabel.ForeColor = Color.White;
            timerLabel.TextAlign =
                ContentAlignment.MiddleCenter;
            timerLabel.Dock = DockStyle.Fill;

            progressLabel.Dock = DockStyle.Right;
            progressLabel.Width = 180;
            progressLabel.ForeColor = Theme.OnNavy;
            progressLabel.TextAlign =
                ContentAlignment.MiddleRight;

            top.Controls.Add(timerLabel);
            top.Controls.Add(progressLabel);
            top.Controls.Add(title);

            warningLabel.Dock = DockStyle.Top;
            warningLabel.Height = 42;
            warningLabel.BackColor = Theme.WarningBack;
            warningLabel.ForeColor = Theme.WarningText;
            warningLabel.Font = Theme.Bold;
            warningLabel.Padding = new Padding(12, 4, 12, 4);
            warningLabel.AutoEllipsis = true;
            warningLabel.Text = string.Empty;
            warningLabel.TextAlign =
                ContentAlignment.MiddleCenter;
            warningLabel.Visible = false;

            Panel left = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Surface,
                Padding = new Padding(28)
            };

            questionLabel.Dock = DockStyle.Top;
            questionLabel.Height = 160;
            questionLabel.Font = Theme.Title;
            questionLabel.ReadOnly = true;
            questionLabel.BorderStyle = BorderStyle.None;
            questionLabel.BackColor = left.BackColor;
            questionLabel.DetectUrls = false;
            questionLabel.TabStop = false;

            questionImage.Dock = DockStyle.Top;
            questionImage.Height = 160;
            questionImage.SizeMode = PictureBoxSizeMode.Zoom;
            questionImage.Visible = false;

            choices.Dock = DockStyle.Fill;
            choices.FlowDirection =
                FlowDirection.TopDown;
            choices.WrapContents = false;
            choices.AutoScroll = true;

            previousButton = UiFactory.Button(
                "Previous",
                ButtonKind.Secondary,
                delegate
                {
                    ShowQuestion(currentIndex - 1);
                });

            nextButton = UiFactory.Button(
                "Next",
                ButtonKind.Secondary,
                delegate
                {
                    ShowQuestion(currentIndex + 1);
                });

            submitButton = UiFactory.Button(
                "Submit Test",
                ButtonKind.Primary,
                delegate
                {
                    SubmitTest();
                });

            FlowLayoutPanel actions = UiFactory.Row(
                previousButton,
                nextButton,
                submitButton);

            actions.Dock = DockStyle.Bottom;

            // Show a single in-page confirmation with the original exam timer running.
            confirmationPanel.Dock = DockStyle.Bottom;
            confirmationPanel.AutoSize = true;
            confirmationPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            confirmationPanel.FlowDirection = FlowDirection.TopDown;
            confirmationPanel.WrapContents = false;
            confirmationPanel.BackColor = Theme.Subtle;
            confirmationPanel.Padding = new Padding(12);
            confirmationPanel.Visible = false;

            confirmationPrompt.AutoSize = true;
            confirmationPrompt.Font = Theme.CardTitle;
            confirmationPrompt.ForeColor = Theme.Text;
            confirmationPrompt.Margin = new Padding(0, 0, 0, 8);

            Button continueButton = UiFactory.Button(
                "Continue Test",
                ButtonKind.Secondary,
                delegate { CancelSubmission(); });

            Button confirmButton = UiFactory.Button(
                "Submit Now",
                ButtonKind.Primary,
                delegate { Finish(); });

            confirmationPanel.Controls.Add(confirmationPrompt);
            confirmationPanel.Controls.Add(UiFactory.Row(
                continueButton, confirmButton));

            confirmationPanel.SizeChanged += delegate
            {
                int width = confirmationPanel.ClientSize.Width -
                    confirmationPanel.Padding.Horizontal;
                if (width > 0 && confirmationPrompt.MaximumSize.Width != width)
                    confirmationPrompt.MaximumSize = new Size(width, 0);
            };

            left.Controls.Add(choices);
            left.Controls.Add(questionImage);
            left.Controls.Add(questionLabel);
            left.Controls.Add(confirmationPanel);
            left.Controls.Add(actions);

            Panel right = new Panel
            {
                Dock = DockStyle.Right,
                Width = 330,
                BackColor = Theme.Subtle,
                Padding = new Padding(18)
            };

            Label navTitle =
                UiFactory.Label(
                "Question Navigator", true);

            navTitle.Dock = DockStyle.Top;
            navTitle.Height = 32;
            navTitle.Font = Theme.CardTitle;

            navigator.Dock = DockStyle.Fill;
            navigator.AutoScroll = true;

            // Process the items in order.
            for (int i = 0; i < questions.Count; i++)
            {
                int index = i;

                Button button = new Button
                {
                    Text = (i + 1).ToString(),
                    Size = new Size(42, 34),
                    Margin = new Padding(4),
                    FlatStyle = FlatStyle.Flat,
                    Font = Theme.Bold,
                    UseVisualStyleBackColor = false,
                    FlatAppearance = { BorderColor = Theme.Border, BorderSize = 1 }
                };
                UiHelper.RoundButton(button);

                // Handle the button click event.
                button.Click += delegate
                {
                    ShowQuestion(index);
                };

                navigator.Controls.Add(button);
            }

            right.Controls.Add(navigator);
            right.Controls.Add(navTitle);

            Controls.Add(left);
            Controls.Add(right);
            Controls.Add(warningLabel);
            Controls.Add(top);
        }

        // Show question.
        private void ShowQuestion(int index)
        {
            if (!initialized ||
                submitting ||
                submitted ||
                expired ||
                confirmingSubmission ||
                securityLimitReached ||
                index < 0 ||
                index >= questions.Count)
            {
                return;
            }

            if (DateTime.Now >= deadline)
            {
                TimerTick(this, EventArgs.Empty);
                return;
            }

            currentIndex = index;

            MultipleChoiceQuestion question =
                questions[index];

            string heading =
                "Question " + (index + 1) +
                " of " + questions.Count +
                "     " +
                question.Points.ToString("0.##") +
                " point(s)\n\n";

            questionLabel.Clear();

            string questionText =
                question.QuestionText ?? string.Empty;

            if (questionText.TrimStart().StartsWith(
                @"{\rtf",
                StringComparison.OrdinalIgnoreCase))
            {
                // Run the operation and handle any error.
                try
                {
                    questionLabel.Rtf = questionText;

                    questionLabel.Select(0, 0);
                    questionLabel.SelectedText = heading;
                }
                // Handle the error.
                catch (ArgumentException)
                {
                    questionLabel.Text =
                        heading + questionText;
                }
            }
            else
            {
                questionLabel.Text =
                    heading + questionText;
            }

            questionLabel.Select(0, 0);

            string imageFile = string.IsNullOrWhiteSpace(question.ImagePath)
                ? null
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                "QuestionImages", question.ImagePath);
            questionImage.ImageLocation = imageFile != null && File.Exists(imageFile)
                ? imageFile : null;
            questionImage.Visible = questionImage.ImageLocation != null;

            rendering = true;

            // Run the operation and handle any error.
            try
            {
                // Repeat while the condition is true.
                while (choices.Controls.Count > 0)
                {
                    Control control = choices.Controls[0];

                    choices.Controls.RemoveAt(0);
                    control.Dispose();
                }

                int selectedChoice;

                bool hasAnswer = chosen.TryGetValue(
                    question.QuestionId,
                    out selectedChoice);

                for (int i = 0;
                    i < question.Choices.Count;
                    i++)
                {
                    QuestionChoice choice =
                        question.Choices[i];

                    string letter =
                        ((char)('A' + i)).ToString();

                    RadioButton radio = new RadioButton
                    {
                        Text = letter + ". " +
                        ToPlainText(choice.ChoiceText),

                        AutoSize = true,

                        MaximumSize = new Size(
                            Math.Max(200, choices.Width - 40),
                            0),

                        Font = Theme.CardTitle,
                        ForeColor = Theme.Text,
                        Margin = new Padding(8, 12, 8, 12),

                        Tag = choice.ChoiceId,

                        Checked = hasAnswer &&
                        selectedChoice == choice.ChoiceId
                    };

                    // Handle the radio checked changed event.
                    radio.CheckedChanged += delegate
                    {
                        if (rendering ||
                            !radio.Checked ||
                            submitting ||
                            submitted ||
                            expired ||
                            confirmingSubmission ||
                            securityLimitReached)
                        {
                            return;
                        }

                        if (DateTime.Now >= deadline)
                        {
                            TimerTick(this, EventArgs.Empty);
                            return;
                        }

                        chosen[question.QuestionId] =
                            (int)radio.Tag;

                        RefreshStatus();
                    };

                    choices.Controls.Add(radio);
                }
            }
            // Clean up after the operation.
            finally
            {
                rendering = false;
            }

            RefreshStatus();
        }

        // Handle to plain text.
        private string ToPlainText(string value)
        {
            // Check for missing input.
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            if (!value.TrimStart().StartsWith(
                @"{\rtf",
                StringComparison.OrdinalIgnoreCase))
            {
                return value;
            }

            using (RichTextBox converter = new RichTextBox())
            {
                // Run the operation and handle any error.
                try
                {
                    converter.Rtf = value;
                    return converter.Text;
                }
                // Handle the error.
                catch (ArgumentException)
                {
                    return value;
                }
            }
        }

        // Refresh status.
        private void RefreshStatus()
        {
            progressLabel.Text =
                chosen.Count + " of " +
                questions.Count + " answered";

            remaining = deadline - DateTime.Now;

            if (remaining < TimeSpan.Zero)
                remaining = TimeSpan.Zero;

            int totalSeconds =
                (int)Math.Ceiling(remaining.TotalSeconds);

            timerLabel.Text = string.Format(
                "{0:00}:{1:00}:{2:00}",
                totalSeconds / 3600,
                (totalSeconds / 60) % 60,
                totalSeconds % 60);

            RefreshWarningBanner();

            timerLabel.ForeColor =
                remaining <= TimeSpan.FromMinutes(5)
                ? Theme.WarningBack
                : Color.White;

            for (int i = 0;
                i < navigator.Controls.Count;
                i++)
            {
                Button button =
                    (Button)navigator.Controls[i];

                bool answered = chosen.ContainsKey(
                    questions[i].QuestionId);

                button.BackColor =
                    i == currentIndex
                    ? Theme.PrimaryLight
                    : answered
                    ? Theme.Primary
                    : Color.White;

                button.ForeColor =
                    answered && i != currentIndex
                    ? Color.White
                    : Theme.Text;
            }

            bool canAnswer = !expired && !submitting &&
                !submitted && !confirmingSubmission &&
                !securityLimitReached;

            previousButton.Enabled =
                canAnswer && currentIndex > 0;

            nextButton.Enabled =
                canAnswer && currentIndex < questions.Count - 1;
        }

        // Update one warning banner without interrupting window focus.
        private void RefreshWarningBanner()
        {
            List<string> messages = new List<string>();
            if (!string.IsNullOrEmpty(securityStatus))
                messages.Add(securityStatus);
            if (!string.IsNullOrEmpty(operationStatus))
                messages.Add(operationStatus);
            if (!expired && !securityLimitReached &&
                remaining > TimeSpan.Zero &&
                remaining <= TimeSpan.FromMinutes(5))
            {
                messages.Add("5 minutes remaining or less.");
            }

            warningLabel.Text = string.Join("\n", messages);
            warningLabel.Visible = messages.Count > 0;

            if (messages.Count > 0)
            {
                Size textSize = TextRenderer.MeasureText(
                    warningLabel.Text, warningLabel.Font,
                    new Size(Math.Max(1, ClientSize.Width -
                        warningLabel.Padding.Horizontal - 10), int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                warningLabel.Height = Math.Max(42,
                    Math.Min(Math.Max(100, ClientSize.Height / 3),
                        textSize.Height + warningLabel.Padding.Vertical + 10));
            }
        }

        // Handle timer tick.
        private void TimerTick(
            object sender,
            EventArgs e)
        {
            if (!initialized ||
                submitting ||
                submitted ||
                securityLimitReached)
            {
                return;
            }

            RefreshStatus();

            if (remaining <= TimeSpan.Zero)
            {
                expired = true;

                examTimer.Stop();

                operationStatus =
                    "Time expired. Submitting answers...";
                RefreshWarningBanner();

                SetAnswerControlsEnabled(false);

                Finish();
            }
        }

        // Submit test.
        private void SubmitTest()
        {
            if (!initialized ||
                submitting ||
                submitted ||
                confirmingSubmission)
            {
                return;
            }

            // A forced submission can only be retried, not cancelled.
            if (securityLimitReached)
            {
                Finish();
                return;
            }

            if (expired || DateTime.Now >= deadline)
            {
                expired = true;
                Finish();
                return;
            }

            int unanswered =
                questions.Count - chosen.Count;

            confirmationPrompt.Text = unanswered > 0
                ? "You have " + unanswered +
                " unanswered questions. Submit anyway?"
                : "Submit your test now?";

            confirmingSubmission = true;
            confirmationPanel.Visible = true;
            SetAnswerControlsEnabled(false);
            submitButton.Enabled = false;
        }

        // Return to the test unless a deadline or security limit was reached.
        private void CancelSubmission()
        {
            if (!confirmingSubmission || submitting || submitted)
                return;

            confirmingSubmission = false;
            confirmationPanel.Visible = false;

            if (expired || securityLimitReached || DateTime.Now >= deadline)
            {
                expired = expired || DateTime.Now >= deadline;
                Finish();
                return;
            }

            SetAnswerControlsEnabled(true);
            submitButton.Enabled = true;
            RefreshStatus();
        }

        // Set answer controls enabled.
        private void SetAnswerControlsEnabled(bool enabled)
        {
            choices.Enabled = enabled;
            navigator.Enabled = enabled;

            previousButton.Enabled =
                enabled && currentIndex > 0;

            nextButton.Enabled =
                enabled &&
                currentIndex < questions.Count - 1;
        }

        // Finish the data.
        private void Finish()
        {
            if (submitting || submitted)
                return;

            submitting = true;
            confirmingSubmission = false;
            confirmationPanel.Visible = false;
            expired = expired || DateTime.Now >= deadline;

            examTimer.Stop();

            SetAnswerControlsEnabled(false);
            submitButton.Enabled = false;

            // Run the operation and handle any error.
            try
            {
                AppSession session = AppSession.Instance;

                // Check the user role.
                if (session.Role != UserRole.Student ||
                    session.StudentId != studentId)
                {
                    throw new InvalidOperationException(
                        "The student session has changed.");
                }

                AvailableTest latest =
                    AppServices.Tests.GetAvailableTest(
                    studentId,
                    selectedTest.InstanceId);

                // Handle a missing latest.
                if (latest == null)
                {
                    throw new InvalidOperationException(
                        "The assigned examination could not be found.");
                }

                if (latest.IsCompleted)
                {
                    session.SelectedTest = latest;
                    session.SelectedResultId = latest.ResultId;
                }
                else
                {
                    TestResult result =
                        AppServices.Scoring.SubmitAttempt(
                        selectedTest.TestId,
                        selectedTest.InstanceId,
                        studentId,
                        chosen,
                        startedAt,
                        selectedTest.PassingScore);

                    session.SelectedResultId =
                        result.ResultId;
                }

                submitted = true;
                KeyboardLock.Disable();
            }
            // Handle the error.
            catch (Exception ex)
            {
                submitting = false;

                expired =
                    expired || DateTime.Now >= deadline;

                // Keep answers locked after a forced submission; allow a save retry.
                bool forced = expired || securityLimitReached;
                SetAnswerControlsEnabled(!forced);

                submitButton.Enabled = true;
                submitButton.Text =
                    forced ? "Retry Submission" : "Submit Test";

                operationStatus =
                    "Unable to save your examination. Your answers are retained. " +
                    "Please retry submission.\n" + ex.Message;
                RefreshStatus();

                // Keep the original deadline if the test can still continue.
                if (!forced)
                    examTimer.Start();

                return;
            }

            submitting = false;

            // The exam is already submitted; this message cannot count as a violation.
            MessageBox.Show(this,
                "Your examination has been submitted.",
                "Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            Close();

            if (MainForm.Current != null)
            {
                MainForm.Current.ShowPage(
                    "ResultSummaryForm");
            }
        }

        // Handle form closing.
        private void HandleFormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (!initialized || submitted)
                return;

            if (e.CloseReason == CloseReason.WindowsShutDown ||
                e.CloseReason == CloseReason.TaskManagerClosing)
            {
                return;
            }

            e.Cancel = true;

            if (submitting)
                return;

            operationStatus =
                "Please submit your examination before closing.";
            RefreshWarningBanner();
        }

        // Report actual loss of focus, not the exam's own confirmation controls.
        private void HandleDeactivate(
            object sender,
            EventArgs e)
        {
            RegisterSecurityWarning();
        }

        // Queue blocked keyboard shortcuts outside the native keyboard hook.
        private void QueueShortcutWarning()
        {
            if (!initialized || submitted || submitting || expired ||
                securityLimitReached || IsDisposed || Disposing ||
                !IsHandleCreated)
            {
                return;
            }

            try
            {
                BeginInvoke(new MethodInvoker(RegisterSecurityWarning));
            }
            catch (InvalidOperationException)
            {
                // The exam window is closing; no warning is needed.
            }
        }

        // Count one real violation and auto-submit on the third.
        private void RegisterSecurityWarning()
        {
            if (!initialized || submitted || submitting || expired ||
                warning || securityLimitReached || !Visible ||
                IsDisposed || Disposing)
            {
                return;
            }

            // Time expiration takes priority over a new security warning.
            if (DateTime.Now >= deadline)
            {
                TimerTick(this, EventArgs.Empty);
                return;
            }

            warning = true;
            try
            {
                leaveCount++;
                securityStatus =
                    "Leaving the examination window is not allowed. " +
                    "Warning " + leaveCount + " of 3.";

                if (leaveCount >= 3)
                {
                    securityLimitReached = true;
                    operationStatus =
                        "Security limit reached. Submitting answers...";
                    RefreshWarningBanner();
                    Finish();
                }
                else
                {
                    RefreshWarningBanner();
                    if (!ContainsFocus)
                        Activate();
                }
            }
            finally
            {
                warning = false;
            }
        }
    }
}

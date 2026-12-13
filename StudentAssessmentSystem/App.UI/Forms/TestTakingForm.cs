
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
    public class TestTakingForm : BaseForm
    {
        private readonly Label timerLabel = new Label();
        private readonly Label progressLabel = new Label();
        private readonly Label warningLabel = new Label();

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
        private int leaveCount;

        public TestTakingForm()
        {
            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;
            TopMost = true;
            ShowInTaskbar = false;
            ControlBox = false;
            KeyPreview = true;

            Shown += delegate
            {
                InitializeTest();
            };

            FormClosing += HandleFormClosing;
            Deactivate += HandleDeactivate;

            FormClosed += delegate
            {
                KeyboardLock.Disable();
                examTimer.Stop();
                examTimer.Dispose();
            };
        }

        private void InitializeTest()
        {
            AppSession session = AppSession.Instance;

            if (session.Role != UserRole.Student ||
                !session.StudentId.HasValue ||
                session.SelectedTest == null)
            {
                ShowInfo("Invalid student or examination session.");
                Close();
                return;
            }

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
                KeyboardLock.Enable();

                ShowQuestion(0);

                examTimer.Tick += TimerTick;
                examTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load the examination.\n\n" +
                    ex.Message,
                    "Examination Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                initialized = false;
                Close();
            }
        }

        private void Shuffle<T>(IList<T> items)
        {
            for (int i = items.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);

                T temporary = items[i];
                items[i] = items[j];
                items[j] = temporary;
            }
        }

        private void BuildLayout()
        {
            Panel top = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.White,
                Padding = new Padding(18)
            };

            Label title =
                UiFactory.Label(selectedTest.Title, true);

            title.Dock = DockStyle.Left;

            timerLabel.Font = Theme.Mono;
            timerLabel.TextAlign =
                ContentAlignment.MiddleCenter;
            timerLabel.Dock = DockStyle.Fill;

            progressLabel.Dock = DockStyle.Right;
            progressLabel.Width = 180;
            progressLabel.TextAlign =
                ContentAlignment.MiddleRight;

            top.Controls.Add(timerLabel);
            top.Controls.Add(progressLabel);
            top.Controls.Add(title);

            warningLabel.Dock = DockStyle.Top;
            warningLabel.Height = 42;
            warningLabel.BackColor = Theme.WarningBack;
            warningLabel.ForeColor = Theme.WarningText;
            warningLabel.Text = "5 minutes remaining.";
            warningLabel.TextAlign =
                ContentAlignment.MiddleCenter;
            warningLabel.Visible = false;

            Panel left = new Panel
            {
                Dock = DockStyle.Fill,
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

            left.Controls.Add(choices);
            left.Controls.Add(questionImage);
            left.Controls.Add(questionLabel);
            left.Controls.Add(actions);

            Panel right = new Panel
            {
                Dock = DockStyle.Right,
                Width = 330,
                BackColor = Color.White,
                Padding = new Padding(18)
            };

            Label navTitle =
                UiFactory.Label(
                    "Question Navigator", true);

            navTitle.Dock = DockStyle.Top;
            navTitle.Height = 32;

            navigator.Dock = DockStyle.Fill;
            navigator.AutoScroll = true;

            for (int i = 0; i < questions.Count; i++)
            {
                int index = i;

                Button button = new Button
                {
                    Text = (i + 1).ToString(),
                    Size = new Size(42, 34),
                    Margin = new Padding(4),
                    FlatStyle = FlatStyle.Flat
                };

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

        private void ShowQuestion(int index)
        {
            if (!initialized ||
                submitting ||
                submitted ||
                expired ||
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
                try
                {
                    questionLabel.Rtf = questionText;

                    questionLabel.Select(0, 0);
                    questionLabel.SelectedText = heading;
                }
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

            try
            {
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

                        Margin = new Padding(8, 12, 8, 12),

                        Tag = choice.ChoiceId,

                        Checked = hasAnswer &&
                            selectedChoice == choice.ChoiceId
                    };

                    radio.CheckedChanged += delegate
                    {
                        if (rendering ||
                            !radio.Checked ||
                            submitting ||
                            submitted ||
                            expired)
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
            finally
            {
                rendering = false;
            }

            RefreshStatus();
        }

        private string ToPlainText(string value)
        {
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
                try
                {
                    converter.Rtf = value;
                    return converter.Text;
                }
                catch (ArgumentException)
                {
                    return value;
                }
            }
        }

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

            warningLabel.Visible =
                remaining <= TimeSpan.FromMinutes(5);

            timerLabel.ForeColor =
                warningLabel.Visible
                ? Theme.WarningText
                : Theme.Text;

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

            previousButton.Enabled =
                !expired && !submitting &&
                currentIndex > 0;

            nextButton.Enabled =
                !expired && !submitting &&
                currentIndex < questions.Count - 1;
        }

        private void TimerTick(
            object sender,
            EventArgs e)
        {
            if (!initialized ||
                submitting ||
                submitted)
            {
                return;
            }

            RefreshStatus();

            if (remaining <= TimeSpan.Zero)
            {
                expired = true;

                examTimer.Stop();

                warningLabel.Text =
                    "Time expired. Submitting answers...";

                SetAnswerControlsEnabled(false);

                Finish();
            }
        }

        private void SubmitTest()
        {
            if (!initialized ||
                submitting ||
                submitted)
            {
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

            string message = unanswered > 0
                ? "You have " + unanswered +
                    " unanswered questions. Submit anyway?"
                : "Submit your test now?";

            if (!Confirm(message))
                return;

            if (submitted || submitting || IsDisposed)
                return;

            Finish();
        }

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

        private void Finish()
        {
            if (submitting || submitted)
                return;

            submitting = true;

            examTimer.Stop();

            SetAnswerControlsEnabled(false);
            submitButton.Enabled = false;

            try
            {
                AppSession session = AppSession.Instance;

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
            catch (Exception ex)
            {
                submitting = false;

                expired =
                    expired || DateTime.Now >= deadline;

                SetAnswerControlsEnabled(!expired);

                submitButton.Enabled = true;

                submitButton.Text =
                    expired
                    ? "Retry Submission"
                    : "Submit Test";

                if (expired)
                {
                    warningLabel.Visible = true;
                    warningLabel.Text =
                        "Time expired. Please retry submission.";
                }
                else
                {
                    examTimer.Start();
                }

                MessageBox.Show(
                    "Unable to save your examination.\n\n" +
                    ex.Message +
                    "\n\nYour answers are still retained. " +
                    "Please retry submission.",
                    "Submission Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            submitting = false;

            ShowInfo("Your examination has been submitted.");

            Close();

            if (MainForm.Current != null)
            {
                MainForm.Current.ShowPage(
                    "ResultSummaryForm");
            }
        }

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

            MessageBox.Show(
                "Please submit your examination before closing.",
                "Examination In Progress",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void HandleDeactivate(
            object sender,
            EventArgs e)
        {
            if (!initialized || submitted || submitting ||
                warning || !Visible)
            {
                return;
            }

            warning = true;
            leaveCount++;

            Activate();

            MessageBox.Show(
                this,
                "Leaving the examination window is not allowed. " +
                "Warning " + leaveCount + " of 3.",
                "Examination Security",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            warning = false;

            if (leaveCount < 3 || submitted || submitting)
                return;

            warningLabel.Visible = true;
            warningLabel.Text =
                "Security limit reached. Submitting answers...";

            Finish();
        }
    }
}

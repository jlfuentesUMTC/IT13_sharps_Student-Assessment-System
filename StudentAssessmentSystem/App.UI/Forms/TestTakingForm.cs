using System;
using System.Drawing;
using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class TestTakingForm : BaseForm
    {
        private readonly Label timerLabel = new Label();
        private readonly Label progressLabel = new Label();
        private readonly Label questionLabel = new Label();
        private readonly Label warningLabel = new Label();
        private readonly FlowLayoutPanel choices = new FlowLayoutPanel();
        private readonly FlowLayoutPanel navigator = new FlowLayoutPanel();
        private readonly Timer examTimer = new Timer { Interval = 1000 };
        private readonly int[] answers = new int[40];
        private int currentIndex;
        private TimeSpan remaining = TimeSpan.FromMinutes(60);

        public TestTakingForm()
        {
            Text = "Midterm Exam - Control Structures";
            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;
            KeyPreview = true;
            BuildLayout();
            ShowQuestion(0);
            examTimer.Tick += TimerTick;
            examTimer.Start();
            FormClosed += delegate { examTimer.Stop(); };
        }

        private void BuildLayout()
        {
            Panel top = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.White, Padding = new Padding(18) };
            Label title = UiFactory.Label("Midterm Exam - Control Structures", true); title.Dock = DockStyle.Left;
            timerLabel.Font = Theme.Mono; timerLabel.TextAlign = ContentAlignment.MiddleCenter; timerLabel.Dock = DockStyle.Fill;
            progressLabel.Dock = DockStyle.Right; progressLabel.Width = 180; progressLabel.TextAlign = ContentAlignment.MiddleRight;
            top.Controls.Add(timerLabel); top.Controls.Add(progressLabel); top.Controls.Add(title);

            warningLabel.Dock = DockStyle.Top; warningLabel.Height = 42; warningLabel.BackColor = Theme.WarningBack;
            warningLabel.ForeColor = Theme.WarningText; warningLabel.Text = "5 minutes remaining."; warningLabel.TextAlign = ContentAlignment.MiddleCenter; warningLabel.Visible = false;

            Panel left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28) };
            questionLabel.Dock = DockStyle.Top; questionLabel.Height = 100; questionLabel.Font = Theme.Title;
            choices.Dock = DockStyle.Fill; choices.FlowDirection = FlowDirection.TopDown; choices.WrapContents = false;
            Button previous = UiFactory.Button("Previous", ButtonKind.Secondary, delegate { ShowQuestion(Math.Max(0, currentIndex - 1)); });
            Button next = UiFactory.Button("Next", ButtonKind.Secondary, delegate { ShowQuestion(Math.Min(39, currentIndex + 1)); });
            Button submit = UiFactory.Button("Submit Test", ButtonKind.Primary, delegate { SubmitTest(); });
            FlowLayoutPanel actions = UiFactory.Row(previous, next, submit); actions.Dock = DockStyle.Bottom;
            left.Controls.Add(choices); left.Controls.Add(questionLabel); left.Controls.Add(actions);

            Panel right = new Panel { Dock = DockStyle.Right, Width = 330, BackColor = Color.White, Padding = new Padding(18) };
            Label navTitle = UiFactory.Label("Question Navigator", true); navTitle.Dock = DockStyle.Top; navTitle.Height = 32;
            navigator.Dock = DockStyle.Fill; navigator.AutoScroll = true;
            for (int i = 0; i < 40; i++)
            {
                int index = i;
                Button button = new Button { Text = (i + 1).ToString(), Size = new Size(42, 34), Margin = new Padding(4), FlatStyle = FlatStyle.Flat };
                button.Click += delegate { ShowQuestion(index); };
                navigator.Controls.Add(button);
            }
            right.Controls.Add(navigator); right.Controls.Add(navTitle);
            Controls.Add(left); Controls.Add(right); Controls.Add(warningLabel); Controls.Add(top);
        }

        private void ShowQuestion(int index)
        {
            SaveAnswer(); currentIndex = index;
            questionLabel.Text = "Question " + (index + 1) + " of 40     " + (index % 3 == 0 ? "2 points" : "1 point") + "\n" + SampleQuestion(index);
            choices.Controls.Clear();
            string[] options = { "A. The first possible answer", "B. The best answer for this sample question", "C. A related but incorrect answer", "D. None of the above" };
            for (int i = 0; i < options.Length; i++)
            {
                RadioButton radio = new RadioButton { Text = options[i], AutoSize = true, Width = 700, Height = 42, Tag = i + 1, Checked = answers[index] == i + 1 };
                choices.Controls.Add(radio);
            }
            RefreshStatus();
        }

        private string SampleQuestion(int index)
        {
            if (index == 0) return "Which statement correctly describes an if/else control structure?";
            if (index == 4) return "What value is produced when the switch expression matches case 3?";
            if (index == 11) return "Trace the nested loop and choose the final output.";
            return "Sample control-structures question " + (index + 1) + ". Select the best answer.";
        }

        private void SaveAnswer()
        {
            foreach (Control control in choices.Controls)
                if (control is RadioButton && ((RadioButton)control).Checked) answers[currentIndex] = (int)control.Tag;
        }

        private void RefreshStatus()
        {
            int answered = 0; foreach (int answer in answers) if (answer > 0) answered++;
            progressLabel.Text = answered + " of 40 answered";
            timerLabel.Text = remaining.ToString(@"mm\:ss");
            for (int i = 0; i < navigator.Controls.Count; i++)
            {
                Button button = (Button)navigator.Controls[i];
                button.BackColor = i == currentIndex ? Theme.PrimaryLight : answers[i] > 0 ? Theme.Primary : Color.White;
                button.ForeColor = answers[i] > 0 && i != currentIndex ? Color.White : Theme.Text;
            }
        }

        private void TimerTick(object sender, EventArgs e)
        {
            remaining = remaining.Subtract(TimeSpan.FromSeconds(1));
            warningLabel.Visible = remaining <= TimeSpan.FromMinutes(5);
            timerLabel.ForeColor = warningLabel.Visible ? Theme.WarningText : Theme.Text;
            RefreshStatus();
            if (remaining <= TimeSpan.Zero) { examTimer.Stop(); ShowInfo("Time expired. Your answers have been submitted automatically."); Finish(); }
        }

        private void SubmitTest()
        {
            SaveAnswer(); int unanswered = 0; foreach (int answer in answers) if (answer == 0) unanswered++;
            if (!Confirm(unanswered > 0 ? "You have " + unanswered + " unanswered questions. Submit anyway?" : "Submit your test now?")) return;
            examTimer.Stop(); Finish();
        }

        private void Finish()
        {
            Close(); if (MainForm.Current != null) MainForm.Current.ShowPage("ResultSummaryForm");
        }
    }
}

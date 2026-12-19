using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Academic;
using App.Models.Tests;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the question editor screen.
    public class QuestionEditorForm : PageForm
    {
        public override string NavKey
        {
            get
            {
                return "QuestionBankForm";
            }
        }
        private readonly RichTextBox questionText = new RichTextBox { Height = 120, Width = 600 };
        private readonly TextBox[] choiceText = new TextBox[4];
        private readonly RadioButton[] correct = new RadioButton[4];
        private readonly ComboBox subject = UiFactory.Combo();
        private int originalTopicId;
        private int originalSubjectId;
        private readonly ComboBox difficulty = UiFactory.Combo("Easy", "Average", "Difficult");
        private readonly ComboBox cognitive = UiFactory.Combo("Remember", "Understand", "Apply", "Analyze", "Evaluate", "Create");
        private readonly NumericUpDown points = new NumericUpDown { Minimum = 1, Maximum = 100, Value = 1, DecimalPlaces = 2 };
        private readonly PictureBox preview = new PictureBox { Width = 300, Height = 130, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };
        private readonly Label imageLabel = UiFactory.Label("No image attached (optional)", false, Theme.Muted);
        private readonly Label error = UiFactory.Label("", true, Theme.DangerText);
        private string imagePath;

        // Set up the question editor.
        public QuestionEditorForm()
        {
            SetHeader(AppSession.Instance.SelectedQuestionId.HasValue ? "Edit Question" : "Add Question",
                "Enter the question, optional image, and four multiple-choice options.");
            FlowLayoutPanel choices = UiFactory.Stack();
            choices.Dock = DockStyle.None;
            choices.Margin = Padding.Empty;
            choices.WrapContents = false;
            choices.AutoSize = true;
            // Process the items in order.
            for (int i = 0; i < 4; i++)
            {
                choiceText[i] = UiFactory.TextBox("", 430, true);
                choiceText[i].Height = 76;
                choiceText[i].MaxLength = 500;
                choiceText[i].ScrollBars = ScrollBars.Vertical;
                choiceText[i].WordWrap = true;
                correct[i] = new RadioButton { Text = "Correct", AutoSize = true };
                int index = i;
                Button expand = UiFactory.Button("Expand", ButtonKind.Secondary, delegate
                {
                    ExpandChoice(index);
                });
                FlowLayoutPanel option = UiFactory.Stack(
                    UiFactory.Row(UiFactory.Label(((char)('A' + i)) + ".", true), correct[i], expand), choiceText[i]);
                option.Dock = DockStyle.None;
                choiceText[i].Anchor = AnchorStyles.Left | AnchorStyles.Right;
                choices.Controls.Add(option);
            }
            // RadioButton choices are in separate visual rows, so enforce one selection explicitly.
            for (int i = 0; i < correct.Length; i++)
            {
                int index = i;
                // Handle the  checked changed event.
                correct[i].CheckedChanged += delegate
                {
                    if (!correct[index].Checked)
                        return;
                    // Process the items in order.
                    for (int j = 0; j < correct.Length; j++)
                        if (j != index)
                            correct[j].Checked = false;
                };
            }
            FlowLayoutPanel left = UiFactory.Stack(UiFactory.Label("Question Text", true),
                questionText, UiFactory.Row(UiFactory.Button("Attach Image", ButtonKind.Secondary, delegate
                {
                    AttachImage();
                }),
                UiFactory.Button("Remove Image", ButtonKind.Secondary, delegate
                {
                    RemoveImage();
                }), imageLabel), preview,
                UiFactory.Label("Answer Choices (select exactly one correct answer)", true), choices, error);
            // Handle the left size changed event.
            left.SizeChanged += delegate
            {
                int width = Math.Max(180, left.ClientSize.Width - left.Padding.Horizontal - 20);
                choices.Width = width;
                questionText.Width = width;
                // Process the items in order.
                for (int i = 0; i < choiceText.Length; i++)
                {
                    choices.Controls[i].Width = width;
                    choiceText[i].Width = Math.Max(100, width - choiceText[i].Margin.Horizontal);
                }
            };
            subject.Width = 250;
            Control right = UiFactory.Stack(UiFactory.Field("Subject", subject),
                UiFactory.Field("Difficulty", difficulty), UiFactory.Field("Cognitive Level", cognitive),
                UiFactory.Field("Points", points));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Question", left, 820), UiFactory.Card("Question Properties", right, 820), 68F, 840));
            AddBody(UiFactory.Row(UiFactory.NavButton("Cancel", "QuestionBankForm"),
                UiFactory.Button("Save", ButtonKind.Primary, delegate
                {
                    SaveQuestion();
                })));
            // Handle the load event.
            Load += delegate
            {
                LoadEditor();
            };
        }

        // Load editor.
        private void LoadEditor()
        {
            // Run the operation and handle any error.
            try
            {
                // Process each item.
                foreach (Subject item in AppServices.Academic.GetSubjects())
                    subject.Items.Add(item);
                if (subject.Items.Count > 0)
                    subject.SelectedIndex = 0;
                if (!AppSession.Instance.SelectedQuestionId.HasValue)
                    return;
                MultipleChoiceQuestion question = AppServices.Questions.GetById(AppSession.Instance.SelectedQuestionId.Value);
                // Handle a missing question.
                if (question == null)
                    throw new InvalidOperationException("The selected question was not found.");
                questionText.Text = question.QuestionText;
                originalTopicId = question.TopicId;
                originalSubjectId = question.SubjectId;
                // Process each item.
                foreach (object item in subject.Items)
                    if (((Subject)item).SubjectId == question.SubjectId)
                        subject.SelectedItem = item;
                difficulty.SelectedItem = question.Difficulty;
                cognitive.SelectedItem = question.CognitiveLevel;
                points.Value = Convert.ToDecimal(question.Points);
                imagePath = question.ImagePath;
                ShowImage();
                // Process the items in order.
                for (int i = 0; i < question.Choices.Count && i < 4; i++)
                {
                    choiceText[i].Text = question.Choices[i].ChoiceText;
                    correct[i].Checked = question.Choices[i].IsCorrect;
                }
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to load the question.\n\n" + ex.Message);
            }
        }

        // Handle expand choice.
        private void ExpandChoice(int index)
        {
            // Use the dialog.
            using (Form dialog = new BaseForm())
            {
                dialog.Text = "Edit answer choice " + ((char)('A' + index));
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.ClientSize = new Size(560, 350);
                dialog.MinimumSize = new Size(360, 240);
                dialog.Padding = new Padding(16);
                TextBox expanded = UiFactory.TextBox(choiceText[index].Text, 500, true);
                expanded.Dock = DockStyle.Fill;
                expanded.MaxLength = 500;
                expanded.ScrollBars = ScrollBars.Vertical;
                FlowLayoutPanel actions = UiFactory.Row(
                    UiFactory.Button("Cancel", ButtonKind.Secondary, delegate
                    {
                        dialog.DialogResult = DialogResult.Cancel;
                    }),
                    UiFactory.Button("Apply", ButtonKind.Primary, delegate
                    {
                        dialog.DialogResult = DialogResult.OK;
                    }));
                actions.AutoSize = false;
                actions.Height = 42;
                actions.Dock = DockStyle.Bottom;
                dialog.Controls.Add(expanded);
                dialog.Controls.Add(actions);
                // Continue after confirmation.
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    choiceText[index].Text = expanded.Text;
            }
        }

        // Attach image.
        private void AttachImage()
        {
            // Use the dialog.
            using (var dialog = new OpenFileDialog { Filter = "Image files|*.png;*.jpg;*.jpeg;*.gif;*.bmp" })
            {
                // Continue after confirmation.
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "QuestionImages");
                Directory.CreateDirectory(folder);
                imagePath = Guid.NewGuid().ToString("N") + Path.GetExtension(dialog.FileName);
                File.Copy(dialog.FileName, Path.Combine(folder, imagePath), false);
                ShowImage();
            }
        }

        // Remove image.
        private void RemoveImage()
        {
            imagePath = null;
            preview.ImageLocation = null;
            imageLabel.Text = "No image attached (optional)";
        }

        // Show image.
        private void ShowImage()
        {
            // Check for missing input.
            if (string.IsNullOrWhiteSpace(imagePath))
                return;
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "QuestionImages", imagePath);
            imageLabel.Text = imagePath;
            preview.ImageLocation = File.Exists(path) ? path : null;
        }

        // Save question.
        private void SaveQuestion()
        {
            error.Text = "";
            // Run the operation and handle any error.
            try
            {
                Subject selected = subject.SelectedItem as Subject;
                var question = new MultipleChoiceQuestion
                {
                    QuestionId = AppSession.Instance.SelectedQuestionId ?? 0,
                    SubjectId = selected == null ? 0 : selected.SubjectId,
                    TopicId = selected != null && selected.SubjectId == originalSubjectId ? originalTopicId : 0,
                    QuestionText = questionText.Text.Trim(), Difficulty = Convert.ToString(difficulty.SelectedItem),
                    CognitiveLevel = Convert.ToString(cognitive.SelectedItem), Points = Convert.ToDouble(points.Value), ImagePath = imagePath
                };
                // Process the items in order.
                for (int i = 0; i < 4; i++)
                    question.Choices.Add(new QuestionChoice
                    { ChoiceText = choiceText[i].Text.Trim(), IsCorrect = correct[i].Checked, DisplayOrder = i + 1 });
                AppServices.Questions.Save(question, AppSession.Instance.UserId);
                AppSession.Instance.SelectedQuestionId = null;
                ShowInfo("Question saved.");
                MainForm.Current.ShowPage("QuestionBankForm");
            }
            // Handle the error.
            catch (Exception ex)
            {
                error.Text = ex.Message;
            }
        }
    }
}

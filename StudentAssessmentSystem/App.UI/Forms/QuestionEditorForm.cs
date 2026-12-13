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
    public class QuestionEditorForm : PageForm
    {
        public override string NavKey { get { return "QuestionBankForm"; } }
        private readonly RichTextBox questionText = new RichTextBox { Height = 120, Width = 600 };
        private readonly TextBox[] choiceText = new TextBox[4];
        private readonly RadioButton[] correct = new RadioButton[4];
        private readonly ComboBox topic = UiFactory.Combo();
        private readonly ComboBox difficulty = UiFactory.Combo("Easy", "Average", "Difficult");
        private readonly ComboBox cognitive = UiFactory.Combo("Remember", "Understand", "Apply", "Analyze", "Evaluate", "Create");
        private readonly NumericUpDown points = new NumericUpDown { Minimum = 1, Maximum = 100, Value = 1, DecimalPlaces = 2 };
        private readonly PictureBox preview = new PictureBox { Width = 300, Height = 130, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };
        private readonly Label imageLabel = UiFactory.Label("No image attached (optional)", false, Theme.Muted);
        private readonly Label error = UiFactory.Label("", true, Theme.DangerText);
        private string imagePath;

        public QuestionEditorForm()
        {
            SetHeader(AppSession.Instance.SelectedQuestionId.HasValue ? "Edit Question" : "Add Question",
                "Enter the question, optional image, and four multiple-choice options.");
            FlowLayoutPanel choices = UiFactory.Stack();
            for (int i = 0; i < 4; i++)
            {
                choiceText[i] = UiFactory.TextBox("", 430);
                correct[i] = new RadioButton { Text = "Correct", AutoSize = true };
                choices.Controls.Add(UiFactory.Row(UiFactory.Label(((char)('A' + i)) + ".", true), choiceText[i], correct[i]));
            }
            Control left = UiFactory.Stack(UiFactory.Label("Question Text", true),
                questionText, UiFactory.Row(UiFactory.Button("Attach Image", ButtonKind.Secondary, delegate { AttachImage(); }),
                    UiFactory.Button("Remove Image", ButtonKind.Secondary, delegate { RemoveImage(); }), imageLabel), preview,
                UiFactory.Label("Answer Choices (select exactly one correct answer)", true), choices, error);
            Control right = UiFactory.Stack(UiFactory.Field("Topic", topic),
                UiFactory.Field("Difficulty", difficulty), UiFactory.Field("Cognitive Level", cognitive),
                UiFactory.Field("Points", points));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Question", left, 600), UiFactory.Card("Question Properties", right, 600), 68F, 620));
            AddBody(UiFactory.Row(UiFactory.NavButton("Cancel", "QuestionBankForm"),
                UiFactory.Button("Save", ButtonKind.Primary, delegate { SaveQuestion(); })));
            Load += delegate { LoadEditor(); };
        }

        private void LoadEditor()
        {
            try
            {
                foreach (LookupItem item in AppServices.Questions.GetTopics()) topic.Items.Add(item);
                if (topic.Items.Count > 0) topic.SelectedIndex = 0;
                if (!AppSession.Instance.SelectedQuestionId.HasValue) return;
                MultipleChoiceQuestion question = AppServices.Questions.GetById(AppSession.Instance.SelectedQuestionId.Value);
                if (question == null) throw new InvalidOperationException("The selected question was not found.");
                questionText.Text = question.QuestionText;
                foreach (object item in topic.Items) if (((LookupItem)item).Id == question.TopicId) topic.SelectedItem = item;
                difficulty.SelectedItem = question.Difficulty;
                cognitive.SelectedItem = question.CognitiveLevel;
                points.Value = Convert.ToDecimal(question.Points);
                imagePath = question.ImagePath; ShowImage();
                for (int i = 0; i < question.Choices.Count && i < 4; i++)
                { choiceText[i].Text = question.Choices[i].ChoiceText; correct[i].Checked = question.Choices[i].IsCorrect; }
            }
            catch (Exception ex) { ShowError("Unable to load the question.\n\n" + ex.Message); }
        }

        private void AttachImage()
        {
            using (var dialog = new OpenFileDialog { Filter = "Image files|*.png;*.jpg;*.jpeg;*.gif;*.bmp" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "QuestionImages");
                Directory.CreateDirectory(folder);
                imagePath = Guid.NewGuid().ToString("N") + Path.GetExtension(dialog.FileName);
                File.Copy(dialog.FileName, Path.Combine(folder, imagePath), false);
                ShowImage();
            }
        }

        private void RemoveImage()
        {
            imagePath = null; preview.ImageLocation = null; imageLabel.Text = "No image attached (optional)";
        }

        private void ShowImage()
        {
            if (string.IsNullOrWhiteSpace(imagePath)) return;
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "QuestionImages", imagePath);
            imageLabel.Text = imagePath; preview.ImageLocation = File.Exists(path) ? path : null;
        }

        private void SaveQuestion()
        {
            error.Text = "";
            try
            {
                var question = new MultipleChoiceQuestion
                {
                    QuestionId = AppSession.Instance.SelectedQuestionId ?? 0,
                    TopicId = topic.SelectedItem == null ? 0 : ((LookupItem)topic.SelectedItem).Id,
                    QuestionText = questionText.Text.Trim(), Difficulty = Convert.ToString(difficulty.SelectedItem),
                    CognitiveLevel = Convert.ToString(cognitive.SelectedItem), Points = Convert.ToDouble(points.Value), ImagePath = imagePath
                };
                for (int i = 0; i < 4; i++) question.Choices.Add(new QuestionChoice
                { ChoiceText = choiceText[i].Text.Trim(), IsCorrect = correct[i].Checked, DisplayOrder = i + 1 });
                AppServices.Questions.Save(question, AppSession.Instance.UserId);
                AppSession.Instance.SelectedQuestionId = null;
                ShowInfo("Question saved."); MainForm.Current.ShowPage("QuestionBankForm");
            }
            catch (Exception ex) { error.Text = ex.Message; }
        }
    }
}

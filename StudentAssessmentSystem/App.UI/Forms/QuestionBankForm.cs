using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Tests;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class QuestionBankForm : PageForm
    {
        private readonly DataGridView grid = UiFactory.Grid(
            new[] { "ID", "Question", "Topic", "Difficulty", "Cognitive Level", "Points" });
        private readonly TextBox search = UiFactory.TextBox("", 240);
        private readonly ComboBox topic = UiFactory.Combo("All Topics");
        private readonly ComboBox difficulty = UiFactory.Combo("All Difficulties", "Easy", "Average", "Difficult");
        private readonly ComboBox cognitive = UiFactory.Combo("All Cognitive Levels", "Remember", "Understand", "Apply", "Analyze", "Evaluate", "Create");
        private List<MultipleChoiceQuestion> questions = new List<MultipleChoiceQuestion>();

        public QuestionBankForm()
        {
            SetHeader("Question Bank", "Manage real questions by topic, difficulty, and cognitive level.");
            Button add = UiFactory.Button("Add Question", ButtonKind.Primary, delegate
            {
                AppSession.Instance.SelectedQuestionId = null;
                MainForm.Current.ShowPage("QuestionEditorForm");
            });
            Button edit = UiFactory.Button("Edit", ButtonKind.Secondary, delegate { EditSelected(); });
            Button deactivate = UiFactory.Button("Deactivate", ButtonKind.Danger, delegate { DeactivateSelected(); });
            Button clear = UiFactory.Button("Clear Filters", ButtonKind.Secondary, delegate
            {
                search.Text = ""; topic.SelectedIndex = 0; difficulty.SelectedIndex = 0; cognitive.SelectedIndex = 0; ApplyFilters();
            });
            search.TextChanged += delegate { ApplyFilters(); };
            topic.SelectedIndexChanged += delegate { ApplyFilters(); };
            difficulty.SelectedIndexChanged += delegate { ApplyFilters(); };
            cognitive.SelectedIndexChanged += delegate { ApplyFilters(); };
            grid.CellDoubleClick += delegate { EditSelected(); };
            AddBody(UiFactory.Card("Questions", UiFactory.Stack(
                UiFactory.Row(search, topic, difficulty, cognitive, clear),
                UiFactory.Row(add, edit, deactivate), grid), 520));
            Load += delegate { LoadQuestions(); };
        }

        private void LoadQuestions()
        {
            try
            {
                questions = AppServices.Questions.GetAll();
                string selected = Convert.ToString(topic.SelectedItem);
                topic.Items.Clear(); topic.Items.Add("All Topics");
                foreach (string name in questions.Select(q => q.TopicName).Distinct().OrderBy(n => n)) topic.Items.Add(name);
                topic.SelectedItem = topic.Items.Contains(selected) ? selected : "All Topics";
                ApplyFilters();
            }
            catch (Exception ex) { ShowError("Unable to load the question bank.\n\n" + ex.Message); }
        }

        private void ApplyFilters()
        {
            IEnumerable<MultipleChoiceQuestion> filtered = questions;
            string text = search.Text.Trim();
            string topicName = Convert.ToString(topic.SelectedItem);
            string difficultyName = Convert.ToString(difficulty.SelectedItem);
            string cognitiveName = Convert.ToString(cognitive.SelectedItem);
            if (text.Length > 0) filtered = filtered.Where(q => q.QuestionText.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
            if (!string.IsNullOrEmpty(topicName) && topicName != "All Topics") filtered = filtered.Where(q => q.TopicName == topicName);
            if (!string.IsNullOrEmpty(difficultyName) && difficultyName != "All Difficulties") filtered = filtered.Where(q => q.Difficulty == difficultyName);
            if (!string.IsNullOrEmpty(cognitiveName) && cognitiveName != "All Cognitive Levels") filtered = filtered.Where(q => q.CognitiveLevel == cognitiveName);
            grid.Rows.Clear();
            foreach (MultipleChoiceQuestion question in filtered)
            {
                int index = grid.Rows.Add("Q-" + question.QuestionId.ToString("000"), question.QuestionText,
                    question.TopicName, question.Difficulty, question.CognitiveLevel, question.Points);
                grid.Rows[index].Tag = question.QuestionId;
            }
        }

        private int SelectedId()
        {
            return grid.CurrentRow == null || grid.CurrentRow.Tag == null ? 0 : Convert.ToInt32(grid.CurrentRow.Tag);
        }

        private void EditSelected()
        {
            int id = SelectedId();
            if (id <= 0) { ShowError("Select a question to edit."); return; }
            AppSession.Instance.SelectedQuestionId = id;
            MainForm.Current.ShowPage("QuestionEditorForm");
        }

        private void DeactivateSelected()
        {
            int id = SelectedId();
            if (id <= 0) { ShowError("Select a question to deactivate."); return; }
            if (!Confirm("Deactivate this question? Existing test records will be preserved.")) return;
            try { AppServices.Questions.Deactivate(id); ShowInfo("Question deactivated."); LoadQuestions(); }
            catch (Exception ex) { ShowError("Unable to deactivate the question.\n\n" + ex.Message); }
        }
    }
}

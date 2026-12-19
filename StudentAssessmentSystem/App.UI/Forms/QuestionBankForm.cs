using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Tests;
using App.Models.Academic;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the question bank screen.
    public class QuestionBankForm : PageForm
    {
        // Keep the controls and form state.
        private readonly DataGridView grid = UiFactory.Grid(
            new[] { "ID", "Question", "Subject", "Difficulty", "Cognitive Level", "Points" });
        private readonly TextBox search = UiFactory.TextBox("", 240);
        private readonly ComboBox subject = UiFactory.Combo("All Subjects");
        private readonly ComboBox difficulty = UiFactory.Combo("All Difficulties", "Easy", "Average", "Difficult");
        private readonly ComboBox cognitive = UiFactory.Combo("All Cognitive Levels", "Remember", "Understand", "Apply", "Analyze", "Evaluate", "Create");
        private List<MultipleChoiceQuestion> questions = new List<MultipleChoiceQuestion>();

        // Set up the question bank.
        public QuestionBankForm()
        {
            SetHeader("Question Bank", "Manage real questions by subject, difficulty, and cognitive level.");
            Button add = UiFactory.Button("Add Question", ButtonKind.Primary, delegate
            {
                AppSession.Instance.SelectedQuestionId = null;
                MainForm.Current.ShowPage("QuestionEditorForm");
            });
            Button edit = UiFactory.Button("Edit", ButtonKind.Secondary, delegate
            {
                EditSelected();
            });
            Button deactivate = UiFactory.Button("Deactivate", ButtonKind.Danger, delegate
            {
                DeactivateSelected();
            });
            Button clear = UiFactory.Button("Clear Filters", ButtonKind.Secondary, delegate
            {
                search.Text = "";
                subject.SelectedIndex = 0;
                difficulty.SelectedIndex = 0;
                cognitive.SelectedIndex = 0;
                ApplyFilters();
            });
            // Handle the search text changed event.
            search.TextChanged += delegate
            {
                ApplyFilters();
            };
            // Handle the subject selected index changed event.
            subject.SelectedIndexChanged += delegate
            {
                ApplyFilters();
            };
            // Handle the difficulty selected index changed event.
            difficulty.SelectedIndexChanged += delegate
            {
                ApplyFilters();
            };
            // Handle the cognitive selected index changed event.
            cognitive.SelectedIndexChanged += delegate
            {
                ApplyFilters();
            };
            // Handle the grid cell double click event.
            grid.CellDoubleClick += delegate
            {
                EditSelected();
            };
            AddBody(UiFactory.Card("Questions", UiFactory.GridStack(
                UiFactory.Row(search, subject, difficulty, cognitive, clear),
                UiFactory.Row(add, edit, deactivate), grid), 520));
            // Handle the load event.
            Load += delegate
            {
                LoadQuestions();
            };
        }

        // Load questions.
        private void LoadQuestions()
        {
            // Run the operation and handle any error.
            try
            {
                questions = AppServices.Questions.GetAll();
                int previous = (subject.SelectedItem as Subject)?.SubjectId ?? 0;
                subject.Items.Clear();
                subject.Items.Add("All Subjects");
                // Process each item.
                foreach (Subject item in AppServices.Academic.GetSubjects())
                    subject.Items.Add(item);
                subject.SelectedIndex = 0;
                // Process each item.
                foreach (object item in subject.Items)
                    if (item is Subject && ((Subject)item).SubjectId == previous)
                        subject.SelectedItem = item;
                ApplyFilters();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to load the question bank.\n\n" + ex.Message);
            }
        }

        // Apply filters.
        private void ApplyFilters()
        {
            IEnumerable<MultipleChoiceQuestion> filtered = questions;
            string text = search.Text.Trim();
            Subject selectedSubject = subject.SelectedItem as Subject;
            string difficultyName = Convert.ToString(difficulty.SelectedItem);
            string cognitiveName = Convert.ToString(cognitive.SelectedItem);
            if (text.Length > 0)
                filtered = filtered.Where(q => q.QuestionText.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
            if (selectedSubject != null)
                filtered = filtered.Where(q => q.SubjectId == selectedSubject.SubjectId);
            // Check for missing input.
            if (!string.IsNullOrEmpty(difficultyName) && difficultyName != "All Difficulties")
                filtered = filtered.Where(q => q.Difficulty == difficultyName);
            // Check for missing input.
            if (!string.IsNullOrEmpty(cognitiveName) && cognitiveName != "All Cognitive Levels")
                filtered = filtered.Where(q => q.CognitiveLevel == cognitiveName);
            grid.Rows.Clear();
            // Process each question.
            foreach (MultipleChoiceQuestion question in filtered)
            {
                int index = grid.Rows.Add("Q-" + question.QuestionId.ToString("000"), question.QuestionText,
                    question.SubjectName, question.Difficulty, question.CognitiveLevel, question.Points);
                grid.Rows[index].Tag = question.QuestionId;
            }
        }

        // Handle selected ID.
        private int SelectedId()
        {
            return grid.CurrentRow == null || grid.CurrentRow.Tag == null ? 0 : Convert.ToInt32(grid.CurrentRow.Tag);
        }

        // Edit the selected record.
        private void EditSelected()
        {
            int id = SelectedId();
            if (id <= 0)
            {
                ShowError("Select a question to edit.");
                return;
            }
            AppSession.Instance.SelectedQuestionId = id;
            MainForm.Current.ShowPage("QuestionEditorForm");
        }

        // Deactivate selected.
        private void DeactivateSelected()
        {
            int id = SelectedId();
            if (id <= 0)
            {
                ShowError("Select a question to deactivate.");
                return;
            }
            if (!Confirm("Deactivate this question? Existing test records will be preserved."))
                return;
            // Run the operation and handle any error.
            try
            {
                AppServices.Questions.Deactivate(id);
                ShowInfo("Question deactivated.");
                LoadQuestions();
            }
            // Handle the error.
            catch (Exception ex)
            {
                ShowError("Unable to deactivate the question.\n\n" + ex.Message);
            }
        }
    }
}

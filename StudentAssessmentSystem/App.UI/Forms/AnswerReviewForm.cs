using System;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class AnswerReviewForm : PageForm
    {
        public override string NavKey { get { return "PerformanceHistoryForm"; } }
        public AnswerReviewForm()
        {
            SetHeader("Answer Review", "Submitted examination",
                UiFactory.NavButton("Back to Results", "ResultSummaryForm"));
            try { LoadReview(); }
            catch (Exception) { AddBody(UiFactory.Label("Unable to load answer review.")); }
        }

        private void LoadReview()
        {
            var session = AppSession.Instance;
            if (session.Role != UserRole.Student || !session.StudentId.HasValue || !session.SelectedResultId.HasValue)
            { AddBody(UiFactory.Label("Select a completed examination first.")); return; }
            int studentId = session.StudentId.Value;
            int resultId = session.SelectedResultId.Value;
            var result = AppServices.Scoring.GetStudentResult(studentId, resultId);
            if (result == null) { AddBody(UiFactory.Label("Result unavailable.")); return; }
            var test = AppServices.Tests.GetAvailableTest(studentId, result.InstanceId);
            if (test == null || !test.AllowReview || test.ResultId != resultId)
            { AddBody(UiFactory.Label("Answer review is not permitted by your teacher.")); return; }
            var answers = AppServices.Scoring.GetReviewAnswers(studentId, resultId);
            if (answers.Count == 0) { AddBody(UiFactory.Label("No review answers available.")); return; }
            var questions = AppServices.Tests.GetQuestions(test.TestId);
            AddBody(UiFactory.Label(test.Title, true));
            AddBody(UiFactory.Label(string.Format("Score: {0:0.##} / {1:0.##} ({2:0.##}%)", result.RawScore, result.TotalPoints, result.Percentage), true));
            AddBody(UiFactory.Label(string.Format("Correct: {0}   Incorrect: {1}   Unanswered: {2}",
                answers.Count(a => a.IsCorrect), answers.Count(a => a.ChoiceId.HasValue && !a.IsCorrect), answers.Count(a => !a.ChoiceId.HasValue))));
            int number = 0;
            foreach (var question in questions)
            {
                number++;
                var answer = answers.FirstOrDefault(a => a.QuestionId == question.QuestionId);
                if (answer == null) continue;
                var selected = question.Choices.FirstOrDefault(c => c.ChoiceId == answer.ChoiceId);
                string state = !answer.ChoiceId.HasValue ? "Unanswered" : answer.IsCorrect ? "Correct" : "Incorrect";
                string feedback = "Correct answer hidden by teacher.";
                if (test.ShowCorrectAnswers)
                    feedback = "Correct answer: " + (question.CorrectChoice == null ? "Unavailable" : PlainText(question.CorrectChoice.ChoiceText));
                AddBody(UiFactory.Card("Question " + number + " - " + state,
                    UiFactory.Stack(UiFactory.Label(PlainText(question.QuestionText)),
                        UiFactory.Label("Your answer: " + (selected == null ? (answer.ChoiceId.HasValue ? "Choice unavailable" : "Unanswered") : PlainText(selected.ChoiceText))),
                        UiFactory.Label(string.Format("Points: {0:0.##} / {1:0.##}", answer.PointsEarned, question.Points)),
                        UiFactory.Label(feedback)), 190));
            }
        }

        private static string PlainText(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (!value.TrimStart().StartsWith(@"{\rtf", StringComparison.OrdinalIgnoreCase)) return value;
            using (var box = new RichTextBox())
            {
                try { box.Rtf = value; return box.Text; }
                catch (ArgumentException) { return value; }
            }
        }
    }
}

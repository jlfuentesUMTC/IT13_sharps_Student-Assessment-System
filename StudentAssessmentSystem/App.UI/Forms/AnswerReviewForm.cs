using System;
using System.Linq;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.UI.Helpers;

namespace App.UI.Forms
{
    // Show the answer review screen.
    public class AnswerReviewForm : PageForm
    {
        public override string NavKey
        {
            get
            {
                return "PerformanceHistoryForm";
            }
        }

        // Set up the answer review.
        public AnswerReviewForm()
        {
            SetHeader("Answer Review", "Submitted examination",
                UiFactory.NavButton("Back to Results", "ResultSummaryForm"));
            // Run the operation and handle any error.
            try
            {
                LoadReview();
            }
            // Handle the error.
            catch (Exception)
            {
                AddBody(UiFactory.Label("Unable to load answer review."));
            }
        }

        // Load the submitted exam and display the answers.
        private void LoadReview()
        {
            var session = AppSession.Instance;
            // Allow review only for the signed-in student with a selected result.
            if (session.Role != UserRole.Student || !session.StudentId.HasValue || !session.SelectedResultId.HasValue)
            {
                AddBody(UiFactory.Label("Select a completed examination first."));
                return;
            }

            // Read the selected student and result IDs.
            int studentId = session.StudentId.Value;
            int resultId = session.SelectedResultId.Value;
            var result = AppServices.Scoring.GetStudentResult(studentId, resultId);
            // Handle a missing result.
            if (result == null)
            {
                AddBody(UiFactory.Label("Result unavailable."));
                return;
            }
            // Check the teacher's review permissions.
            var test = AppServices.Tests.GetAvailableTest(studentId, result.InstanceId);
            if (test == null || !test.AllowReview || test.ResultId != resultId)
            {
                AddBody(UiFactory.Label("Answer review is not permitted by your teacher."));
                return;
            }
            // Load the student's submitted answers.
            var answers = AppServices.Scoring.GetReviewAnswers(studentId, resultId);
            // Handle an empty list.
            if (answers.Count == 0)
            {
                AddBody(UiFactory.Label("No review answers available."));
                return;
            }
            // Load the questions and display the overall score.
            var questions = AppServices.Tests.GetQuestions(test.TestId);
            AddBody(UiFactory.Label(test.Title, true));
            AddBody(UiFactory.Label(string.Format("Score: {0:0.##} / {1:0.##} ({2:0.##}%)", result.RawScore, result.TotalPoints, result.Percentage), true));
            AddBody(UiFactory.Label(string.Format("Correct: {0}   Incorrect: {1}   Unanswered: {2}",
                answers.Count(a => a.IsCorrect), answers.Count(a => a.ChoiceId.HasValue && !a.IsCorrect), answers.Count(a => !a.ChoiceId.HasValue))));
            // Start numbering each reviewed question.
            int number = 0;
            // Process each question.
            foreach (var question in questions)
            {
                number++;
                var answer = answers.FirstOrDefault(a => a.QuestionId == question.QuestionId);
                // Handle a missing answer.
                if (answer == null)
                    continue;
                var selected = question.Choices.FirstOrDefault(c => c.ChoiceId == answer.ChoiceId);
                string state = !answer.ChoiceId.HasValue ? "Unanswered" : answer.IsCorrect ? "Correct" : "Incorrect";
                string feedback = "Correct answer hidden by teacher.";
                // Show the correct answer only when allowed.
                if (test.ShowCorrectAnswers)
                    feedback = "Correct answer: " + (question.CorrectChoice == null ? "Unavailable" : PlainText(question.CorrectChoice.ChoiceText));
                AddBody(UiFactory.Card("Question " + number + " - " + state,
                    UiFactory.Stack(UiFactory.Label(PlainText(question.QuestionText)),
                    UiFactory.Label("Your answer: " + (selected == null ? (answer.ChoiceId.HasValue ? "Choice unavailable" : "Unanswered") : PlainText(selected.ChoiceText))),
                    UiFactory.Label(string.Format("Points: {0:0.##} / {1:0.##}", answer.PointsEarned, question.Points)),
                    UiFactory.Label(feedback)), 190));
            }
        }

        // Convert rich text to plain text for review.
        private static string PlainText(string value)
        {
            // Check for missing input.
            if (string.IsNullOrEmpty(value))
                return "";
            // Leave ordinary text unchanged.
            if (!value.TrimStart().StartsWith(@"{\rtf", StringComparison.OrdinalIgnoreCase))
                return value;
            // Use a rich text box to read formatted text.
            using (var box = new RichTextBox())
            {
                // Run the operation and handle any error.
                try
                {
                    box.Rtf = value;
                    return box.Text;
                }
                // Handle the error.
                catch (ArgumentException)
                {
                    return value;
                }
            }
        }
    }
}

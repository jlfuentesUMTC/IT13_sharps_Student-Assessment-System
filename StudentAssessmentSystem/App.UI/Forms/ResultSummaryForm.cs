using System;
using System.Windows.Forms;
using App.BLL.Infrastructure;
using App.Models.Results;
using App.Models.Tests;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class ResultSummaryForm : PageForm
    {
        public override string NavKey
        {
            get { return "PerformanceHistoryForm"; }
        }

        public ResultSummaryForm()
        {
            LoadResult();
        }

        private void LoadResult()
        {
            AppSession session = AppSession.Instance;

            AvailableTest test = session.SelectedTest;

            SetHeader(
                "Test Result",
                test != null
                    ? test.Title + " - " +
                      test.SubjectCode + " - " +
                      test.SectionName
                    : "Examination Result");

            if (session.Role != UserRole.Student ||
                !session.StudentId.HasValue ||
                !session.SelectedResultId.HasValue)
            {
                ShowUnavailable(
                    "Please select a completed examination.");

                return;
            }

            try
            {
                TestResult result =
                    AppServices.Scoring.GetStudentResult(
                        session.StudentId.Value,
                        session.SelectedResultId.Value);

                if (result == null)
                {
                    ShowUnavailable(
                        "The selected examination result " +
                        "could not be found.");

                    return;
                }

                if (test != null &&
                    test.InstanceId != result.InstanceId)
                {
                    ShowUnavailable(
                        "The selected examination does not " +
                        "match this result.");

                    return;
                }

                DisplayResult(result);
            }
            catch (Exception)
            {
                ShowUnavailable(
                    "Unable to load your examination result. " +
                    "Please check your database connection.");
            }
        }

        private void DisplayResult(TestResult result)
        {
            Label status = new Label();

            UiHelper.Pill(
                status,
                result.Passed ? "Passed" : "Failed",
                result.Passed
                    ? PillKind.Success
                    : PillKind.Danger);

            TimeSpan elapsed =
                result.SubmittedAt - result.StartedAt;

            if (elapsed < TimeSpan.Zero)
                elapsed = TimeSpan.Zero;

            string timeSpent = string.Format(
                "{0} min {1} sec",
                (int)elapsed.TotalMinutes,
                elapsed.Seconds);

            string studentName =
                string.IsNullOrWhiteSpace(result.StudentName)
                    ? AppSession.Instance.FullName
                    : result.StudentName;

            AvailableTest current = AppServices.Tests.GetAvailableTest(
                result.StudentId, result.InstanceId);
            Button review = UiFactory.NavButton("Review Answers", "AnswerReviewForm", ButtonKind.Primary);
            review.Visible = current != null && current.AllowReview && current.ResultId == result.ResultId;

            Control summary = UiFactory.Stack(

                UiFactory.Label(
                    studentName,
                    true),

                UiFactory.Label(
                    "Student No. " + result.StudentNumber,
                    false,
                    Theme.Muted),

                UiFactory.Label(
                    "FINAL SCORE",
                    true,
                    Theme.Muted),

                UiFactory.Label(
                    result.RawScore.ToString("0.##") +
                    " / " +
                    result.TotalPoints.ToString("0.##"),
                    true,
                    result.Passed
                        ? Theme.SuccessText
                        : Theme.DangerText),

                status,

                UiFactory.Row(

                    UiFactory.Label(
                        "Percentage: " +
                        result.Percentage.ToString("0.##") +
                        "%",
                        true),

                    UiFactory.Label(
                        "Letter Grade: " +
                        result.LetterGrade,
                        true)
                ),

                UiFactory.Label(
                    "Started: " +
                    result.StartedAt.ToString(
                        "MMM dd, yyyy hh:mm tt"),
                    false,
                    Theme.Muted),

                UiFactory.Label(
                    "Submitted: " +
                    result.SubmittedAt.ToString(
                        "MMM dd, yyyy hh:mm tt"),
                    false,
                    Theme.Muted),

                UiFactory.Label(
                    "Time Spent: " + timeSpent,
                    true),

                UiFactory.Row(

                    UiFactory.NavButton(
                        "Back to Dashboard",
                        "StudentDashboardForm"),

                    UiFactory.NavButton(
                        "Available Tests",
                        "AvailableTestsForm"),
                    review
                )
            );

            AddBody(
                UiFactory.Card(
                    "Your Result",
                    summary,
                    440));
        }

        private void ShowUnavailable(string message)
        {
            AddBody(
                UiFactory.Card(
                    "Result Unavailable",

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

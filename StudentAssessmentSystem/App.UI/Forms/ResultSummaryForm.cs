using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class ResultSummaryForm : PageForm
    {
        public override string NavKey { get { return "PerformanceHistoryForm"; } }
        public ResultSummaryForm()
        {
            SetHeader("Test Result", "Midterm Exam - Control Structures - IT 13 - BSIT 1-A");
            Label passed = new Label(); UiHelper.Pill(passed, "Passed", PillKind.Success);
            Control summary = UiFactory.Stack(UiFactory.Label("FINAL SCORE", true, Theme.Muted),
                UiFactory.Label("41 / 50", true, Theme.SuccessText), passed,
                UiFactory.Row(UiFactory.Label("Percentage: 82%", true), UiFactory.Label("Letter Grade: C", true)),
                UiFactory.Label("Submitted on Nov 27, 2026 at 10:42 AM", false, Theme.Muted),
                UiFactory.Row(UiFactory.NavButton("Back to Dashboard", "StudentDashboardForm"),
                    UiFactory.NavButton("Review Answers", "AnswerReviewForm", ButtonKind.Primary)));
            AddBody(UiFactory.Card("Your Result", summary, 310));
        }
    }
}

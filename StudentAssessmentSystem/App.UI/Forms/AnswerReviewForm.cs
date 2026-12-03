using System.Drawing;
using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class AnswerReviewForm : PageForm
    {
        public override string NavKey { get { return "PerformanceHistoryForm"; } }
        public AnswerReviewForm()
        {
            SetHeader("Answer Review", "Midterm Exam - Control Structures",
                UiFactory.NavButton("Back to Results", "ResultSummaryForm"));
            AddBody(UiFactory.Row(UiFactory.Label("Score: 41 / 50 (82%)", true),
                UiFactory.Label("Correct: 32", true, Theme.SuccessText), UiFactory.Label("Incorrect: 8", true, Theme.DangerText),
                UiFactory.Combo("All (40)", "Correct", "Incorrect")));
            AddQuestion(1, "Which keyword begins a conditional statement?", "A. if", true, "Correct answer. The if keyword evaluates a Boolean expression.");
            AddQuestion(5, "What happens when no switch case matches?", "C. It binds to the outermost if", false, "Correct answer: the default branch executes.");
            AddQuestion(12, "How many times does the nested loop execute?", "B. 8 times", false, "Correct answer hidden by teacher.");
        }

        private void AddQuestion(int number, string question, string answer, bool correct, string feedback)
        {
            Label state = new Label(); UiHelper.Pill(state, correct ? "Correct" : "Incorrect", correct ? PillKind.Success : PillKind.Danger);
            Control body = UiFactory.Stack(UiFactory.Row(UiFactory.Label("Question " + number + " (1 pt)", true), state),
                UiFactory.Label(question), UiFactory.Label("Your answer: " + answer, true, correct ? Theme.SuccessText : Theme.DangerText),
                UiFactory.Label(feedback, false, Theme.Muted));
            App.UI.Controls.CardPanel card = UiFactory.Card("", body, 170);
            if (!correct) card.BackColor = Theme.DangerBack;
            AddBody(card);
        }
    }
}

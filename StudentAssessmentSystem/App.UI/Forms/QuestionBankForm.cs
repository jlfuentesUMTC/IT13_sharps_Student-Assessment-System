using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class QuestionBankForm : PageForm
    {
        public QuestionBankForm()
        {
            SetHeader("IT 13 Question Bank", "Manage questions by topic, difficulty, and cognitive level.",
                UiFactory.NavButton("Add Question", "QuestionEditorForm", ButtonKind.Primary));
            FlowLayoutPanel filters = UiFactory.Row(UiFactory.TextBox("Search questions...", 240),
                UiFactory.Combo("All Topics", "Variables and Data Types", "Control Structures", "Loops", "Methods", "Arrays", "OOP Basics"),
                UiFactory.Combo("All Difficulties", "Easy", "Average", "Difficult"),
                UiFactory.Combo("All Cognitive Levels", "Remember", "Understand", "Apply", "Analyze", "Evaluate", "Create"),
                UiFactory.Button("Clear Filters"));
            DataGridView grid = UiFactory.Grid(new[] { "ID", "Question", "Topic", "Difficulty", "Cognitive Level", "Points", "Times Used" },
                new object[] { "Q-001", "Which type stores a whole number?", "Variables and Data Types", "Easy", "Remember", 1, 6 },
                new object[] { "Q-005", "Trace the switch statement output.", "Control Structures", "Average", "Apply", 1, 4 },
                new object[] { "Q-012", "Trace the nested for-loop.", "Loops", "Difficult", "Analyze", 2, 3 },
                new object[] { "Q-019", "Identify the valid default case.", "Control Structures", "Easy", "Understand", 1, 5 },
                new object[] { "Q-028", "Evaluate a do-while condition.", "Loops", "Average", "Apply", 1, 2 },
                new object[] { "Q-034", "Choose the correct method signature.", "Methods", "Average", "Understand", 1, 1 });
            AddBody(UiFactory.Card("Questions 1-15 of 214", UiFactory.Stack(filters, grid,
                UiFactory.Row(UiFactory.Button("Edit", ButtonKind.Secondary, delegate { MainForm.Current.ShowPage("QuestionEditorForm"); }),
                    UiFactory.Button("Delete", ButtonKind.Danger), UiFactory.Button("Previous"), UiFactory.Button("Next"))), 470));
        }
    }
}

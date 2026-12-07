using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class TopicManagementForm : PageForm
    {
        public TopicManagementForm()
        {
            SetHeader("Subject Topics & Competencies", "Maintain the topic catalog used to classify assessment questions.",
                UiFactory.Combo("IT 13 - Computer Programming 2"));
            DataGridView grid = UiFactory.Grid(new[] { "Topic / Competency", "Description", "Question Count" },
                new object[] { "Variables and Data Types", "Types, declarations, and conversions", 34 },
                new object[] { "Control Structures", "Conditional and selection statements", 48 },
                new object[] { "Loops", "Iteration and loop control", 38 },
                new object[] { "Methods", "Parameters, return values, and scope", 32 },
                new object[] { "Arrays", "One- and multi-dimensional arrays", 31 },
                new object[] { "OOP Basics", "Classes, objects, and encapsulation", 31 });
            Control left = UiFactory.Stack(UiFactory.Row(UiFactory.Button("Add", ButtonKind.Primary), UiFactory.Button("Edit"), UiFactory.Button("Delete", ButtonKind.Danger)), grid);
            Control right = UiFactory.Stack(UiFactory.Field("Topic name", UiFactory.TextBox("Control Structures")),
                UiFactory.Field("Description", UiFactory.TextBox("Conditional and selection statements", 260, true)),
                UiFactory.Row(UiFactory.Button("Cancel"), UiFactory.Button("Save", ButtonKind.Primary)));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Topics (6)", left), UiFactory.Card("Edit Topic", right), 66F, 400));
        }
    }
}

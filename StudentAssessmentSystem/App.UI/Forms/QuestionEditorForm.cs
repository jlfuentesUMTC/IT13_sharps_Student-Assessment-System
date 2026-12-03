using System.Drawing;
using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class QuestionEditorForm : PageForm
    {
        public override string NavKey { get { return "QuestionBankForm"; } }
        public QuestionEditorForm()
        {
            SetHeader("Edit Question Q-005", "Enter the question stem, optional attachment, and four multiple-choice options.");
            RichTextBox question = new RichTextBox { Height = 120, Width = 600, Text = "What is the output of the following switch statement?" };
            FlowLayoutPanel choices = UiFactory.Stack();
            RadioButton[] correct = new RadioButton[4];
            for (int i = 0; i < 4; i++)
            {
                correct[i] = new RadioButton { Text = "Correct", AutoSize = true };
                choices.Controls.Add(UiFactory.Row(UiFactory.Label(((char)('A' + i)) + ".", true), UiFactory.TextBox("Option " + (i + 1), 430), correct[i]));
            }
            Label error = UiFactory.Label("", true, Theme.DangerText);
            Control left = UiFactory.Stack(UiFactory.Label("Question Text", true),
                UiFactory.Row(UiFactory.Button("B"), UiFactory.Button("I"), UiFactory.Button("U"), UiFactory.Button("Bullets")), question,
                UiFactory.Row(UiFactory.Label("No image attached (optional)", false, Theme.Muted), UiFactory.Button("Attach Image")),
                UiFactory.Label("Answer Choices (select exactly one correct answer)", true), choices, error);
            NumericUpDown points = new NumericUpDown { Minimum = 1, Maximum = 10, Value = 1 };
            Control right = UiFactory.Stack(UiFactory.Field("Subject", UiFactory.Combo("IT 13 - Computer Programming 2")),
                UiFactory.Field("Topic", UiFactory.Combo("Control Structures", "Variables and Data Types", "Loops", "Methods")),
                UiFactory.Field("Difficulty", UiFactory.Combo("Average", "Easy", "Difficult")),
                UiFactory.Field("Cognitive Level", UiFactory.Combo("Apply", "Remember", "Understand", "Analyze", "Evaluate", "Create")),
                UiFactory.Field("Points", points));
            AddBody(UiFactory.TwoColumns(UiFactory.Card("Question", left, 520), UiFactory.Card("Question Properties", right, 520), 68F, 540));
            AddBody(UiFactory.Row(UiFactory.NavButton("Cancel", "QuestionBankForm"), UiFactory.Button("Save and New"),
                UiFactory.Button("Save", ButtonKind.Primary, delegate
                {
                    bool selected = false; foreach (RadioButton radio in correct) if (radio.Checked) selected = true;
                    if (!selected) { error.Text = "Select exactly one correct answer."; return; }
                    ShowInfo("Question saved (sample)." ); MainForm.Current.ShowPage("QuestionBankForm");
                })));
        }
    }
}

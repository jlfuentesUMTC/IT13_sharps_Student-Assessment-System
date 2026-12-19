using System.Collections.Generic;
using System.Linq;

namespace App.Models.Tests
{
    // Define multiple choice question.
    public class MultipleChoiceQuestion : Question
    {
        // Store the record details.
        public List<QuestionChoice> Choices { get; } = new List<QuestionChoice>();

        public QuestionChoice CorrectChoice
        {
            get
            {
                return Choices.FirstOrDefault(c => c.IsCorrect);
            }
        }

        // Check whether the selected answer is correct.
        public override bool IsCorrect(int? choiceId)
        {
            QuestionChoice correct = CorrectChoice;
            return correct != null && choiceId.HasValue && correct.ChoiceId == choiceId.Value;
        }
    }
}

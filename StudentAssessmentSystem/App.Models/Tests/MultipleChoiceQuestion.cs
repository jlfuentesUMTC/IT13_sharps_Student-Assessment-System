using System.Collections.Generic;
using System.Linq;

namespace App.Models.Tests
{
    public class MultipleChoiceQuestion : Question
    {
        public List<QuestionChoice> Choices { get; } = new List<QuestionChoice>();

         public QuestionChoice CorrectChoice
         {
             get { return Choices.FirstOrDefault(c => c.IsCorrect); }
         }

         public override bool IsCorrect(int? choiceId)
         {
             QuestionChoice correct = CorrectChoice;
             return correct != null && choiceId.HasValue && correct.ChoiceId == choiceId.Value;
         }
     }
}

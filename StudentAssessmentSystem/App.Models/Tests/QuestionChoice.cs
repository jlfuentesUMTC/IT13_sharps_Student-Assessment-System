namespace App.Models.Tests
{
    // Define question choice.
    public class QuestionChoice
    {
        // Store the record details.
        public int ChoiceId { get; set; }
        public int QuestionId { get; set; }
        public string ChoiceText { get; set; }
        public bool IsCorrect { get; set; }
        public int DisplayOrder { get; set; }        // 1 = A, 2 = B, 3 = C, 4 = D
    }
}

namespace App.Models.Results
{
    // Define student answer.
    public class StudentAnswer
    {
        // Store the record details.
        public int AnswerId { get; set; }
        public int ResultId { get; set; }
        public int QuestionId { get; set; }
        public int? ChoiceId { get; set; }       // null = left blank
        public bool IsCorrect { get; set; }
        public double PointsEarned { get; set; }
    }
}

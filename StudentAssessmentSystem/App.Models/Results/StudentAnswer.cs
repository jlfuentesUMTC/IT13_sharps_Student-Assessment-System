namespace App.Models.Results
{
    public class StudentAnswer
    {
        public int AnswerId { get; set; }
        public int ResultId { get; set; }
        public int QuestionId { get; set; }
        public int? ChoiceId { get; set; }       // null = left blank
        public bool IsCorrect { get; set; }
        public double PointsEarned { get; set; }
    }
}

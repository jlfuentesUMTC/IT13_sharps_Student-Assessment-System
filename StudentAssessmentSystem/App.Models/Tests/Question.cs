namespace App.Models.Tests
{
    // Define question.
    public abstract class Question
    {
        // Store the record details.
        public int QuestionId { get; set; }
        public int TopicId { get; set; } // Zero represents no legacy topic.
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public string TopicName { get; set; }
        public string QuestionText { get; set; }       // RTF text from the editor
        public string Difficulty { get; set; }         // Easy, Average, Difficult
        public string CognitiveLevel { get; set; }     // Remember ... Create
        public double Points { get; set; }
        public string ImagePath { get; set; }
        public int CreatedBy { get; set; }

        // Check whether the selected answer is correct.
        public abstract bool IsCorrect(int? choiceId);
    }
}

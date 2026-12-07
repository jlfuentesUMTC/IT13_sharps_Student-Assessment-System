using System;

namespace App.Models.Tests
{
    public class TestInstance
    {
        public int InstanceId { get; set; }
        public int TestId { get; set; }
        public int SectionId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool RandomizeQuestions { get; set; }
        public bool RandomizeChoices { get; set; }
        public bool ShowCorrectAnswers { get; set; }
        public bool AllowReview { get; set; }
        public string Status { get; set; }
    }
}

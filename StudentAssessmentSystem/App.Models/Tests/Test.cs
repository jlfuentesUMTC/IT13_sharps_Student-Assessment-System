using System;

namespace App.Models.Tests
{
    // Define test.
    public class Test
    {
        // Store the record details.
        public int TestId { get; set; }
        public int SubjectId { get; set; }
        public int CreatedBy { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string TestType { get; set; }           // Quiz, Exam, Diagnostic, Practice
        public int DurationMinutes { get; set; }
        public double PassingScore { get; set; }       // percent
        public string Instructions { get; set; }
        public string Status { get; set; }             // Draft, Scheduled, Open, Closed
        public int ItemCount { get; set; }             // calculated by the repository
        public double TotalPoints { get; set; }        // calculated by the repository
        public DateTime UpdatedAt { get; set; }
    }
}

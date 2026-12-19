using System;

namespace App.Models.Tests
{
    // Define available test.
    public class AvailableTest
    {
        // Store the record details.
        public int TestId { get; set; }
        public int InstanceId { get; set; }
        public int SectionId { get; set; }

        public string Title { get; set; }
        public string SubjectCode { get; set; }
        public string SectionName { get; set; }
        public string TestType { get; set; }
        public string Instructions { get; set; }

        public int DurationMinutes { get; set; }
        public int ItemCount { get; set; }

        public double TotalPoints { get; set; }
        public double PassingScore { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public bool RandomizeQuestions { get; set; }
        public bool RandomizeChoices { get; set; }
        public bool ShowCorrectAnswers { get; set; }
        public bool AllowReview { get; set; }

        public string Status { get; set; }

        public int? ResultId { get; set; }

        public bool IsCompleted
        {
            get
            {
                return ResultId.HasValue;
            }
        }

        public bool CanStart
        {
            get
            {
                return !IsCompleted &&
                    Status == "Open" &&
                    ItemCount > 0 &&
                    DurationMinutes > 0 &&
                    DateTime.Now >= StartTime &&
                    DateTime.Now < EndTime;
            }
        }
    }
}

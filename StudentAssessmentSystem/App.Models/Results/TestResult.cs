using System;

namespace App.Models.Results
{
    // Define test result.
    public class TestResult
    {
        // Store the record details.
        public int ResultId { get; set; }
        public int InstanceId { get; set; }
        public int StudentId { get; set; }
        public string StudentNumber { get; set; }      // display only
        public string StudentName { get; set; }        // display only
        public string TestTitle { get; set; }
        public string SubjectCode { get; set; }
        public string TestType { get; set; }
        public double RawScore { get; set; }
        public double TotalPoints { get; set; }
        public double Percentage { get; set; }
        public string LetterGrade { get; set; }
        public bool Passed { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime SubmittedAt { get; set; }
    }
}

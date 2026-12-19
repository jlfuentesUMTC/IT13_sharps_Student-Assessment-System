using System;

namespace App.Models.Tests
{
    // Define test session student.
    public class TestSessionStudent
    {
        // Store the record details.
        public string StudentNumber { get; set; }
        public string StudentName { get; set; }
        public string Status { get; set; }
        public int AnsweredItems { get; set; }
        public int TotalItems { get; set; }
        public DateTime? SubmittedAt { get; set; }
    }
}

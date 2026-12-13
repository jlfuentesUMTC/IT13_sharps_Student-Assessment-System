using System;

namespace App.Models.Tests
{
    public class TestSessionStudent
    {
        public string StudentNumber { get; set; }
        public string StudentName { get; set; }
        public string Status { get; set; }
        public int AnsweredItems { get; set; }
        public int TotalItems { get; set; }
        public DateTime? SubmittedAt { get; set; }
    }
}

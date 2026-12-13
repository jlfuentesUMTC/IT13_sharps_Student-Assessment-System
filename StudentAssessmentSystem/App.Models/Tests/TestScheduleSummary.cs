using System;

namespace App.Models.Tests
{
    public class TestScheduleSummary
    {
        public int TestId { get; set; }
        public string Title { get; set; }
        public string SectionName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; }
    }
}

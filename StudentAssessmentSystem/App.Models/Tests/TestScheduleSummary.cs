using System;

namespace App.Models.Tests
{
    // Define test schedule summary.
    public class TestScheduleSummary
    {
        // Store the record details.
        public int InstanceId { get; set; }
        public int TestId { get; set; }
        public int SectionId { get; set; }
        public string Title { get; set; }
        public string SectionName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; }
        public int ItemCount { get; set; }
        public int StudentCount { get; set; }
        public int ResultCount { get; set; }

        // Return the display text.
        public override string ToString()
        {
            return Title + " - " + SectionName + " (" + StartTime.ToString("MMM dd, h:mm tt") + ")";
        }
    }
}

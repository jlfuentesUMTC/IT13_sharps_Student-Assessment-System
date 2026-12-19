namespace App.Models.Academic
{
    // Define student record.
    public class StudentRecord
    {
        // Store the record details.
        public int StudentId { get; set; }
        public int UserId { get; set; }
        public string StudentNumber { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; } // Legacy full middle name retained.
        public string MiddleInitial { get; set; }
        public string Email { get; set; }
        public string ContactNo { get; set; }
        public string Address { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string SectionName { get; set; }

        // Return the display text.
        public override string ToString()
        {
            return StudentNumber + " - " + LastName + ", " + FirstName;
        }
    }
}

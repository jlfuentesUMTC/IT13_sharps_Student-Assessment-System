namespace App.Models.Academic
{
    // Define teacher record.
    public class TeacherRecord
    {
        // Store the record details.
        public int TeacherId { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string EmployeeNo { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }
        public string ContactNo { get; set; }
        public int AssignedSections { get; set; }

        // Return the display text.
        public override string ToString()
        {
            return FullName;
        }
    }
}

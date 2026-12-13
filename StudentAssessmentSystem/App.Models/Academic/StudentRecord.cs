namespace App.Models.Academic
{
    public class StudentRecord
    {
        public int StudentId { get; set; }
        public int UserId { get; set; }
        public string StudentNumber { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Email { get; set; }
        public string ContactNo { get; set; }
        public string Address { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string SectionName { get; set; }

        public override string ToString()
        {
            return StudentNumber + " - " + LastName + ", " + FirstName;
        }
    }
}

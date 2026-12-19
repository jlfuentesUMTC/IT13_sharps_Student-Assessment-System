namespace App.Models.Academic
{
    // Define subject.
    public class Subject
    {
        // Store the record details.
        public int SubjectId { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Units { get; set; }

        // Return the display text.
        public override string ToString()
        {
            return Code + " - " + Title;
        }
    }
}

namespace App.Models.Academic
{
    // Define topic record.
    public class TopicRecord
    {
        // Store the record details.
        public int TopicId { get; set; }
        public int SubjectId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int QuestionCount { get; set; }

        // Return the display text.
        public override string ToString()
        {
            return Name;
        }
    }
}

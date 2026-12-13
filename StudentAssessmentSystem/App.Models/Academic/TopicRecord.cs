namespace App.Models.Academic
{
    public class TopicRecord
    {
        public int TopicId { get; set; }
        public int SubjectId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int QuestionCount { get; set; }

        public override string ToString() { return Name; }
    }
}

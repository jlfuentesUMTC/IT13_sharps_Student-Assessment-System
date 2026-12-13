namespace App.Models.Academic
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Units { get; set; }

        public override string ToString()
        {
            return Code + " - " + Title;
        }
    }
}

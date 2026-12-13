namespace App.Models.Academic
{
    public class Section
    {
        public int SectionId { get; set; }
        public string SectionName { get; set; }
        public int StudentCount { get; set; }
        public override string ToString() { return SectionName + " (" + StudentCount + " students)"; }
    }
}

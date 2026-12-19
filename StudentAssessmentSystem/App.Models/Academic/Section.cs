namespace App.Models.Academic
{
    // Define section.
    public class Section
    {
        // Store the record details.
        public int SectionId { get; set; }
        public int SubjectId { get; set; }
        public int TermId { get; set; }
        public string SectionName { get; set; }
        public int StudentCount { get; set; }
        public string SubjectName { get; set; }
        public string TermName { get; set; }
        public string TeacherName { get; set; }

        // Return the display text.
        public override string ToString()
        {
            return SectionName + " (" + StudentCount + " students)";
        }
    }
}

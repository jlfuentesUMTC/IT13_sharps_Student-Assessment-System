namespace App.Models.Academic
{
    public class Section
    {
        public int SectionId { get; set; }
        public int SubjectId { get; set; }
        public int TermId { get; set; }
        public string SectionName { get; set; }
        public int StudentCount { get; set; }
        public string SubjectName { get; set; }
        public string TermName { get; set; }
        public string TeacherName { get; set; }
        public override string ToString() { return SectionName + " (" + StudentCount + " students)"; }
    }
}

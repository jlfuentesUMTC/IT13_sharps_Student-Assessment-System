using System;

namespace App.Models.Academic
{
    public class AcademicTerm
    {
        public int TermId { get; set; }
        public string Name { get; set; }
        public string AcademicYear { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsCurrent { get; set; }
        public override string ToString() { return Name + ", " + AcademicYear; }
    }
}

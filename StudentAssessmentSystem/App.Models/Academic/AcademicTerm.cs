using System;

namespace App.Models.Academic
{
    // Define academic term.
    public class AcademicTerm
    {
        // Store the record details.
        public int TermId { get; set; }
        public string Name { get; set; }
        public string AcademicYear { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsCurrent { get; set; }

        // Philippine school-year convention: August starts the new academic year.
        public static string AcademicYearFor(DateTime startDate)
        {
            int firstYear = startDate.Month >= 8 ? startDate.Year : startDate.Year - 1;
            return firstYear.ToString("0000") + "-" + (firstYear + 1).ToString("0000");
        }

        // Handle academic year end for.
        public static DateTime AcademicYearEndFor(DateTime date)
        {
            int lastYear = date.Month >= 8 ? date.Year + 1 : date.Year;
            // DateTimePicker has a lower maximum, but keep this helper safe for
            // the full DateTime input range used by other callers.
            return lastYear > 9999 ? DateTime.MaxValue.Date : new DateTime(lastYear, 7, 31);
        }

        // Authoritative academic-year calculation for an entire term, not just
        // its start date. The same rule is reused by the form, BLL and DAL.
        public static string AcademicYearFor(DateTime startDate, DateTime endDate)
        {
            if (endDate.Date <= startDate.Date)
                throw new InvalidOperationException("End date must be after start date.");
            string academicYear = AcademicYearFor(startDate);
            if (!string.Equals(academicYear, AcademicYearFor(endDate), StringComparison.Ordinal))
                throw new InvalidOperationException("Start and end dates must be within one academic year (August 1 to July 31).");
            return academicYear;
        }

        // Check valid term name.
        public static bool IsValidTermName(string name)
        {
            return name == "1st Semester" || name == "2nd Semester" || name == "Summer";
        }

        // Return the display text.
        public override string ToString()
        {
            return Name + ", " + AcademicYear;
        }
    }
}

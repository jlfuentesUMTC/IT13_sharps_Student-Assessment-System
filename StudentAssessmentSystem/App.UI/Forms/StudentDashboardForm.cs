using System.Windows.Forms;
using App.UI.Helpers;

namespace App.UI.Forms
{
    public class StudentDashboardForm : PageForm
    {
        public StudentDashboardForm()
        {
            SetHeader("Good morning, Miguel!", "Student No. 2026-01452 - BSIT 1-A - IT 13 - Computer Programming 2 (C#)");
            DataGridView tests = UiFactory.Grid(new[] { "Test", "Status", "Schedule", "Action" },
                new object[] { "Midterm Exam - Control Structures", "Open", "Nov 27, 10:00 AM", "Start" },
                new object[] { "Quiz 3 - Loops", "Upcoming", "Nov 30, 1:30 PM", "-" },
                new object[] { "Quiz 2 - Variables and Data Types", "Completed", "Oct 18, 10:00 AM", "View" });
            AddBody(UiFactory.Card("Upcoming Assigned Tests", UiFactory.Stack(tests,
                UiFactory.NavButton("View All Available Tests", "AvailableTestsForm", ButtonKind.Primary)), 280));
            AddBody(UiFactory.Stats(UiFactory.Stat("Average", "81.5%"), UiFactory.Stat("Tests Taken", "6"),
                UiFactory.Stat("Pass Rate", "83%", "Passing score: 75%", Theme.SuccessText)));
            DataGridView scores = UiFactory.Grid(new[] { "Test", "Score", "Percentage", "Grade", "Status" },
                new object[] { "Midterm Exam", "41 / 50", "82%", "C", "Passed" },
                new object[] { "Prelim Exam", "44 / 50", "89%", "B", "Passed" },
                new object[] { "Quiz 2", "28 / 30", "94%", "A", "Passed" },
                new object[] { "Lab Assessment 1", "22 / 30", "74%", "F", "Failed" });
            AddBody(UiFactory.Card("Recent Scores", UiFactory.Stack(scores,
                UiFactory.NavButton("View Full History", "PerformanceHistoryForm")), 290));
        }
    }
}

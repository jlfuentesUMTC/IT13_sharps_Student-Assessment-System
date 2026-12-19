using App.BLL.Infrastructure;
using App.Models.Academic;
using App.Models.Tests;

namespace App.UI.Helpers
{
    // List the user role values.
    public enum UserRole
    {
        Admin,
            Teacher,
            Student
    }

    // Define app session.
    public sealed class AppSession
    {
        // Keep the controls and form state.
        private static readonly AppSession instance =
            new AppSession();

        public static AppSession Instance
        {
            get
            {
                return instance;
            }
        }

        // Set up the app session.
        private AppSession()
        {
        }

        public int UserId { get; private set; }
        public int? StudentId { get; private set; }
        public string Username { get; private set; }
        public string FullName { get; private set; }
        public UserRole Role { get; private set; }

        public AvailableTest SelectedTest { get; set; }

        public int? SelectedResultId { get; set; }
        public int? SelectedQuestionId { get; set; }
        public int? SelectedTestId { get; set; }

        public string Term
        {
            get
            {
                // Read the current term selected by the administrator.
                AcademicTerm current = AppServices.Academic.GetTerms().Find(term => term.IsCurrent);
                return current == null
                    ? "No current academic term"
                    : current.Name + ", AY " + current.AcademicYear;
            }
        }

        // Check the credentials and sign in the user.
        public void Login(
            string username,
            string fullName,
            UserRole role)
        {
            UserId = 0;
            StudentId = null;
            Username = username;
            FullName = fullName;
            Role = role;
            AppServices.SetTeacherScope(role == UserRole.Teacher ? (int?)0 : null);

            ClearTestSelection();
        }

        // Check the credentials and sign in the user.
        public void Login(
            int userId,
            int? studentId,
            string username,
            string fullName,
            UserRole role)
        {
            Login(username, fullName, role);

            UserId = userId;
            StudentId = studentId;
            AppServices.SetTeacherScope(role == UserRole.Teacher ? (int?)userId : null);
        }

        // Clear test selection.
        public void ClearTestSelection()
        {
            SelectedTest = null;
            SelectedResultId = null;
            SelectedQuestionId = null;
            SelectedTestId = null;
        }

        // Handle logout.
        public void Logout()
        {
            UserId = 0;
            StudentId = null;
            Username = null;
            FullName = null;
            Role = UserRole.Student;
            AppServices.SetTeacherScope(null);

            ClearTestSelection();
        }
    }
}

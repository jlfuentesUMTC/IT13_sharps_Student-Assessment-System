using App.Models.Tests;

namespace App.UI.Helpers
{
    public enum UserRole
    {
        Admin,
        Teacher,
        Student
    }

    public sealed class AppSession
    {
        private static readonly AppSession instance =
            new AppSession();

        public static AppSession Instance
        {
            get { return instance; }
        }

        private AppSession() { }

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
            get { return "1st Semester, AY 2026-2027"; }
        }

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

            ClearTestSelection();
        }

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
        }

        public void ClearTestSelection()
        {
            SelectedTest = null;
            SelectedResultId = null;
            SelectedQuestionId = null;
            SelectedTestId = null;
        }

        public void Logout()
        {
            UserId = 0;
            StudentId = null;
            Username = null;
            FullName = null;
            Role = UserRole.Student;

            ClearTestSelection();
        }
    }
}

namespace App.UI.Helpers
{
    public enum UserRole { Admin, Teacher, Student }

    public sealed class AppSession
    {
        private static readonly AppSession instance = new AppSession();
        public static AppSession Instance { get { return instance; } }
        private AppSession() { }

        public string Username { get; private set; }
        public string FullName { get; private set; }
        public UserRole Role { get; private set; }
        public string Term { get { return "1st Semester, AY 2026-2027"; } }

        public void Login(string username, string fullName, UserRole role)
        {
            Username = username;
            FullName = fullName;
            Role = role;
        }

        public void Logout()
        {
            Username = null;
            FullName = null;
            Role = UserRole.Student;
        }
    }
}

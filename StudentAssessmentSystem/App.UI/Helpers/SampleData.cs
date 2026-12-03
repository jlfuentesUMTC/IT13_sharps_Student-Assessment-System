using System.Collections.Generic;

namespace App.UI.Helpers
{
    public class SampleUser
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public UserRole Role { get; set; }
    }

    public static class SampleData
    {
        public static readonly List<SampleUser> Users = new List<SampleUser>
        {
            new SampleUser { Username = "carlo.reyes", Password = "Admin@123", FullName = "Carlo Reyes", Role = UserRole.Admin },
            new SampleUser { Username = "andrea.santos", Password = "Teacher@123", FullName = "Ms. Andrea Santos", Role = UserRole.Teacher },
            new SampleUser { Username = "2026-01452", Password = "Student@123", FullName = "Miguel Torres", Role = UserRole.Student }
        };

        public static SampleUser FindUser(string username, string password)
        {
            return Users.Find(u => u.Username == (username ?? string.Empty).Trim() && u.Password == password);
        }
    }
}

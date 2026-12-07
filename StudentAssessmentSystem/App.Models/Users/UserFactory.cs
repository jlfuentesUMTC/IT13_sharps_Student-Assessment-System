using System;

namespace App.Models.Users
{
    public static class UserFactory
    {
        public static User Create(string role)
        {
            switch (role)
            {
                case "Admin": return new Admin();
                case "Teacher": return new Teacher();
                case "Student": return new Student();
                default: throw new ArgumentException("Unknown role: " + role);
            }
        }
    }
}

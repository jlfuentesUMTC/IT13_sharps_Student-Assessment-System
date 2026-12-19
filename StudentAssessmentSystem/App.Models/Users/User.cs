namespace App.Models.Users
{
    using System;

    // Define person name.
    public static class PersonName
    {
        // Normalize initial.
        public static string NormalizeInitial(string value)
        {
            string initial = (value ?? string.Empty).Trim().TrimEnd('.').ToUpperInvariant();
            if (initial.Length > 1 || (initial.Length == 1 && !char.IsLetter(initial[0])))
                throw new InvalidOperationException("Middle initial must be one letter or blank.");
            return initial;
        }

        // Build the formatted value.
        public static string Format(string firstName, string lastName, string middleInitial)
        {
            string first = (firstName ?? string.Empty).Trim();
            string last = (lastName ?? string.Empty).Trim();
            if (first.Length == 0 || last.Length == 0)
                throw new InvalidOperationException("First and last names are required.");
            if (first.Length > 50 || last.Length > 50)
                throw new InvalidOperationException("Each name must be 50 characters or fewer.");
            string initial = NormalizeInitial(middleInitial);
            string display = first + (initial.Length == 0 ? " " : " " + initial + ". ") + last;
            if (display.Length > 100)
                throw new InvalidOperationException("The combined name must be 100 characters or fewer.");
            return display;
        }
    }

    // Define user.
    public abstract class User
    {
        // Store the record details.
        public int UserId { get; set; }
        public string Username { get; set; }
        // Populated for linked student accounts in the user directory.
        public string StudentNumber { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleInitial { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastLogin { get; set; }

        // "Admin", "Teacher" or "Student" (the UI maps this to its own role enum)
        public abstract string RoleName { get; }
    }

    // Define admin.
    public class Admin : User
    {
        public override string RoleName
        {
            get
            {
                return "Admin";
            }
        }
    }

    // Define teacher.
    public class Teacher : User
    {
        public override string RoleName
        {
            get
            {
                return "Teacher";
            }
        }
    }

    // Define student.
    public class Student : User
    {
        public override string RoleName
        {
            get
            {
                return "Student";
            }
        }
    }
}

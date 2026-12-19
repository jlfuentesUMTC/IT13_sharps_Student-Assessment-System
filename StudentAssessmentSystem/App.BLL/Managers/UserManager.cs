using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using App.DAL.Interfaces;
using App.Models.Users;

namespace App.BLL.Managers
{
    // Manage user operations.
    public class UserManager
    {
        // Keep the required values and services.
        private readonly IUserRepository repository;

        // Set up the user manager.
        public UserManager(IUserRepository repository)
        {
            this.repository = repository;
        }

        // Load all records.
        public List<User> GetAll()
        {
            return repository.GetAll();
        }

        // Used for the live read-only preview and again for new accounts at save.
        public static string StaffUsername(string firstName, string lastName)
        {
            string first = UsernamePart(firstName);
            string last = UsernamePart(lastName);
            if (first.Length == 0 || last.Length == 0)
                throw new InvalidOperationException("First and last names must contain letters or numbers.");
            return first + "." + last;
        }

        // Clean a name for username generation.
        private static string UsernamePart(string name)
        {
            var result = new StringBuilder();
            // Process each ch.
            foreach (char ch in (name ?? string.Empty).Normalize(NormalizationForm.FormD).ToLowerInvariant())
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
                    continue;
                if (char.IsLetterOrDigit(ch))
                    result.Append(ch);
                if (result.Length >= 24)
                    break;
            }
            return result.ToString();
        }

        // Validate and save the record.
        public int Save(User user, string newPassword)
        {
            // Handle a missing user.
            if (user == null)
                throw new ArgumentNullException("user");
            // Check for missing input.
            if (user.UserId != 0 && string.IsNullOrWhiteSpace(user.Username))
                throw new InvalidOperationException("Username is required.");
            user.FullName = PersonName.Format(user.FirstName, user.LastName, user.MiddleInitial);
            user.FirstName = user.FirstName.Trim();
            user.LastName = user.LastName.Trim();
            user.MiddleInitial = PersonName.NormalizeInitial(user.MiddleInitial);
            // Check for missing input.
            if (user.UserId == 0 && string.IsNullOrWhiteSpace(newPassword))
                throw new InvalidOperationException("Password is required for a new user.");
            if (user.UserId == 0)
            {
                // SQL allocates StudentNumberSequence and resolves staff duplicates
                // in the same transaction as the INSERT.
                user.Username = user.RoleName == "Student" ? string.Empty : StaffUsername(user.FirstName, user.LastName);
            }
            user.PasswordHash = string.IsNullOrWhiteSpace(newPassword) ? null : BCrypt.Net.BCrypt.HashPassword(newPassword);
            user.UserId = repository.Save(user);
            return user.UserId;
        }

        // Deactivate the selected record.
        public void Deactivate(int userId)
        {
            if (userId <= 0)
                throw new InvalidOperationException("Select a user.");
            repository.Deactivate(userId);
        }

        // Change password.
        public void ChangePassword(int userId, string username, string currentPassword, string newPassword)
        {
            // Check for missing input.
            if (userId <= 0 || string.IsNullOrWhiteSpace(username))
                throw new InvalidOperationException("A valid signed-in user is required.");
            // Check for missing input.
            if (string.IsNullOrEmpty(currentPassword))
                throw new InvalidOperationException("Enter your current password.");
            // Check for missing input.
            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 8)
                throw new InvalidOperationException("New password must be at least 8 characters.");

            User user = repository.GetByUsername(username);
            if (user == null || user.UserId != userId || !BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
                throw new InvalidOperationException("Current password is incorrect.");

            repository.UpdatePassword(userId, BCrypt.Net.BCrypt.HashPassword(newPassword));
        }
    }
}

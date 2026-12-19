using System;
using App.BLL.Infrastructure;
using App.DAL.Interfaces;
using App.Models.Users;

namespace App.BLL.Managers
{
    // Define auth result.
    public class AuthResult
    {
        // Keep the required values and services.
        public bool Success { get; set; }
        public string Message { get; set; }
        public User User { get; set; }
        public int? StudentId { get; set; }
    }

    // Manage auth operations.
    public class AuthManager
    {
        // Keep the required values and services.
        private readonly IUserRepository users;

        // Set up the auth manager.
        public AuthManager(IUserRepository users)
        {
            this.users = users;
        }

        // The caller must explicitly select a role. No unrestricted login overload.
        public AuthResult Login(string identifier, string password, string expectedRole)
        {
            // Run the operation and handle any error.
            try
            {
                if (expectedRole != "Admin" && expectedRole != "Teacher" && expectedRole != "Student")
                    return Fail("Select a valid account type.");

                const string invalidLogin = "Invalid credentials for the selected account type.";
                // Check for missing input.
                if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrEmpty(password))
                    return Fail(invalidLogin);

                // Find the account using the selected role.
                User user = expectedRole == "Student"
                    ? users.GetByStudentNumber(identifier.Trim())
                    : users.GetByUsername(identifier.Trim());

                // Verify the database account role before authenticating or recording a login.
                // The selected button can never grant a role or override the stored role.
                if (user == null || !user.IsActive ||
                    !string.Equals(user.RoleName, expectedRole, StringComparison.Ordinal) ||
                    !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                    return Fail(invalidLogin);

                // Find the linked record for a student account.
                int? studentId = null;
                if (expectedRole == "Student")
                {
                    studentId = users.GetStudentId(user.UserId);
                    if (!studentId.HasValue || studentId.Value <= 0)
                        return Fail(invalidLogin);
                }

                users.UpdateLastLogin(user.UserId);
                return new AuthResult { Success = true, User = user, StudentId = studentId };
            }
            // Handle the error.
            catch (Exception ex)
            {
                FileLogger.Instance.Error("Login failed", ex);
                return Fail("Cannot reach the database. Please try again.");
            }
        }

        // Return a failed sign-in result.
        private static AuthResult Fail(string message)
        {
            return new AuthResult { Success = false, Message = message };
        }
    }
}

using App.Models.Users;

namespace App.DAL.Interfaces
{
    using System.Collections.Generic;

    // Define the user repository operations.
    public interface IUserRepository
    {
        // Find a user by username.
        User GetByUsername(string username);
        // Find a user by student number.
        User GetByStudentNumber(string studentNumber);
        // Get student ID.
        int? GetStudentId(int userId);
        // Update last login.
        void UpdateLastLogin(int userId);
        // Load all records.
        List<User> GetAll();
        // Validate and save the record.
        int Save(User user);
        // Deactivate the selected record.
        void Deactivate(int userId);
        // Update password.
        void UpdatePassword(int userId, string passwordHash);
    }
}

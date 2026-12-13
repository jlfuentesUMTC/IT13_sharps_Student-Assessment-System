using System;
using System.Collections.Generic;
using App.DAL.Interfaces;
using App.Models.Users;

namespace App.BLL.Managers
{
    public class UserManager
    {
        private readonly IUserRepository repository;
        public UserManager(IUserRepository repository) { this.repository = repository; }
        public List<User> GetAll() { return repository.GetAll(); }

        public int Save(User user, string newPassword)
        {
            if (user == null) throw new ArgumentNullException("user");
            if (string.IsNullOrWhiteSpace(user.Username)) throw new InvalidOperationException("Username is required.");
            if (string.IsNullOrWhiteSpace(user.FullName)) throw new InvalidOperationException("Full name is required.");
            if (user.UserId == 0 && string.IsNullOrWhiteSpace(newPassword)) throw new InvalidOperationException("Password is required for a new user.");
            user.PasswordHash = string.IsNullOrWhiteSpace(newPassword) ? null : BCrypt.Net.BCrypt.HashPassword(newPassword);
            return repository.Save(user);
        }

        public void Deactivate(int userId)
        {
            if (userId <= 0) throw new InvalidOperationException("Select a user.");
            repository.Deactivate(userId);
        }

        public void ChangePassword(int userId, string username, string currentPassword, string newPassword)
        {
            if (userId <= 0 || string.IsNullOrWhiteSpace(username))
                throw new InvalidOperationException("A valid signed-in user is required.");
            if (string.IsNullOrEmpty(currentPassword))
                throw new InvalidOperationException("Enter your current password.");
            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 8)
                throw new InvalidOperationException("New password must be at least 8 characters.");

            User user = repository.GetByUsername(username);
            if (user == null || user.UserId != userId || !BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
                throw new InvalidOperationException("Current password is incorrect.");

            repository.UpdatePassword(userId, BCrypt.Net.BCrypt.HashPassword(newPassword));
        }
    }
}

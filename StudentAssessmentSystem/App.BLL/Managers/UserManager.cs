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
    }
}

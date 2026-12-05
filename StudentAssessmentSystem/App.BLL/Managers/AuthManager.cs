using System;
using App.BLL.Infrastructure;
using App.DAL.Interfaces;
using App.Models.Users;

namespace App.BLL.Managers
{
    public class AuthResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public User User { get; set; }
        public int? StudentId { get; set; }
    }

     public class AuthManager
     {
         private readonly IUserRepository users;

         public AuthManager(IUserRepository users)
         {
             this.users = users;
         }

         public AuthResult Login(string username, string password)
         {
             try
             {
                 if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                     return Fail("Invalid username or password.");

                  User user = users.GetByUsername(username.Trim());
                  if (user == null || !user.IsActive ||
                      !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                      return Fail("Invalid username or password.");

                  users.UpdateLastLogin(user.UserId);
                  int? studentId = user.RoleName == "Student" ? users.GetStudentId(user.UserId) : null;
                  return new AuthResult { Success = true, User = user, StudentId = studentId };
              }
              catch (Exception ex)
              {
                  FileLogger.Instance.Error("Login failed", ex);
                  return Fail("Cannot reach the database. Please try again.");
              }
         }

         private static AuthResult Fail(string message)
         {
             return new AuthResult { Success = false, Message = message };
         }
     }
}

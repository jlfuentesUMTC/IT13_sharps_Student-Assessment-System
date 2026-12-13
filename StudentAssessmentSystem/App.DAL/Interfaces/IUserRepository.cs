using App.Models.Users;

namespace App.DAL.Interfaces
{
    using System.Collections.Generic;
    public interface IUserRepository
    {
        User GetByUsername(string username);
        int? GetStudentId(int userId);
        void UpdateLastLogin(int userId);
        List<User> GetAll();
        int Save(User user);
        void Deactivate(int userId);
        void UpdatePassword(int userId, string passwordHash);
    }
}

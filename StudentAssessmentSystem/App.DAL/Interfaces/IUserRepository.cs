using App.Models.Users;

namespace App.DAL.Interfaces
{
    public interface IUserRepository
    {
        User GetByUsername(string username);
        int? GetStudentId(int userId);
        void UpdateLastLogin(int userId);
    }
}

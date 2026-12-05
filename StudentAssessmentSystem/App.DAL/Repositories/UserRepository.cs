using System;
using System.Data;
using System.Data.SqlClient;
using App.DAL.Infrastructure;
using App.DAL.Interfaces;
using App.Models.Users;

namespace App.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        public User GetByUsername(string username)
        {
            DataTable t = Db.Query(
                "SELECT UserId, Username, PasswordHash, FullName, Role, IsActive " +
                "FROM Users WHERE Username = @username",
                new SqlParameter("@username", (object)username ?? DBNull.Value));
            if (t.Rows.Count == 0) return null;

              DataRow r = t.Rows[0];
              User user = UserFactory.Create(Convert.ToString(r["Role"]));
              user.UserId = Convert.ToInt32(r["UserId"]);
              user.Username = Convert.ToString(r["Username"]);
              user.PasswordHash = Convert.ToString(r["PasswordHash"]);
              user.FullName = Convert.ToString(r["FullName"]);
              user.IsActive = Convert.ToBoolean(r["IsActive"]);
              return user;
         }

         public int? GetStudentId(int userId)
         {
             DataTable t = Db.Query("SELECT StudentId FROM Students WHERE UserId = @id",
                                    new SqlParameter("@id", userId));
             if (t.Rows.Count == 0) return null;
             return Convert.ToInt32(t.Rows[0]["StudentId"]);
         }

         public void UpdateLastLogin(int userId)
         {
             Db.Execute("UPDATE Users SET LastLogin = SYSDATETIME() WHERE UserId = @id",
                        new SqlParameter("@id", userId));
         }
     }
}

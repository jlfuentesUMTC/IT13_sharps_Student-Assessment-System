using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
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

         public List<User> GetAll()
         {
             DataTable table = Db.Query(
                 "SELECT UserId,Username,PasswordHash,FullName,Role,IsActive,LastLogin FROM Users ORDER BY FullName");
             var list = new List<User>();
             foreach (DataRow row in table.Rows)
             {
                 User user = UserFactory.Create(Convert.ToString(row["Role"]));
                 user.UserId = Convert.ToInt32(row["UserId"]);
                 user.Username = Convert.ToString(row["Username"]);
                 user.PasswordHash = Convert.ToString(row["PasswordHash"]);
                 user.FullName = Convert.ToString(row["FullName"]);
                 user.IsActive = Convert.ToBoolean(row["IsActive"]);
                 user.LastLogin = row["LastLogin"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["LastLogin"]);
                 list.Add(user);
             }
             return list;
         }

         public int Save(User user)
         {
             if (user.UserId == 0)
             {
                 DataTable result = Db.Query(
                     "INSERT INTO Users (Username,PasswordHash,FullName,Role,IsActive) OUTPUT INSERTED.UserId " +
                     "VALUES (@username,@password,@name,@role,@active)", UserParameters(user));
                 return Convert.ToInt32(result.Rows[0][0]);
             }

             string passwordSql = string.IsNullOrEmpty(user.PasswordHash) ? "" : ", PasswordHash=@password";
             var parameters = new List<SqlParameter>
             {
                 new SqlParameter("@username", user.Username), new SqlParameter("@name", user.FullName),
                 new SqlParameter("@role", user.RoleName), new SqlParameter("@active", user.IsActive),
                 new SqlParameter("@id", user.UserId)
             };
             if (!string.IsNullOrEmpty(user.PasswordHash)) parameters.Add(new SqlParameter("@password", user.PasswordHash));
             Db.Execute("UPDATE Users SET Username=@username,FullName=@name,Role=@role,IsActive=@active" + passwordSql + " WHERE UserId=@id", parameters.ToArray());
             return user.UserId;
         }

         public void Deactivate(int userId)
         {
             Db.Execute("UPDATE Users SET IsActive=0 WHERE UserId=@id", new SqlParameter("@id", userId));
         }

         public void UpdatePassword(int userId, string passwordHash)
         {
             Db.Execute(
                 "UPDATE Users SET PasswordHash=@password WHERE UserId=@id AND IsActive=1",
                 new SqlParameter("@password", passwordHash),
                 new SqlParameter("@id", userId));
         }

         private static SqlParameter[] UserParameters(User user)
         {
             return new[] { new SqlParameter("@username", user.Username), new SqlParameter("@password", user.PasswordHash),
                 new SqlParameter("@name", user.FullName), new SqlParameter("@role", user.RoleName),
                 new SqlParameter("@active", user.IsActive) };
         }
     }
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using App.DAL.Infrastructure;
using App.DAL.Interfaces;
using App.Models.Users;

namespace App.DAL.Repositories
{
    // Read and save user data.
    public class UserRepository : IUserRepository
    {
        // Find a user by username.
        public User GetByUsername(string username)
        {
            DataTable t = Db.Query(
                "SELECT UserId, Username, PasswordHash, FullName, FirstName, LastName, MiddleInitial, Role, IsActive " +
                "FROM Users WHERE Username = @username",
                new SqlParameter("@username", (object)username ?? DBNull.Value));
            return ReadUser(t);
        }

        // Student IDs are looked up through the linked student record, not the
        // username. This also supports newly generated IDs with a different username.
        public User GetByStudentNumber(string studentNumber)
        {
            DataTable t = Db.Query(
                "SELECT u.UserId, u.Username, u.PasswordHash, u.FullName, u.FirstName, u.LastName, u.MiddleInitial, u.Role, u.IsActive " +
                "FROM Students s INNER JOIN Users u ON u.UserId = s.UserId " +
                "WHERE s.StudentNumber = @studentNumber AND u.Role = 'Student'",
                new SqlParameter("@studentNumber", (object)studentNumber ?? DBNull.Value));
            return ReadUser(t);
        }

        // Read a user record from the query results.
        private static User ReadUser(DataTable t)
        {
            if (t.Rows.Count == 0)
                return null;

            DataRow r = t.Rows[0];
            User user = UserFactory.Create(Convert.ToString(r["Role"]));
            user.UserId = Convert.ToInt32(r["UserId"]);
            user.Username = Convert.ToString(r["Username"]);
            user.PasswordHash = Convert.ToString(r["PasswordHash"]);
            user.FullName = Convert.ToString(r["FullName"]);
            user.FirstName = Convert.ToString(r["FirstName"]);
            user.LastName = Convert.ToString(r["LastName"]);
            user.MiddleInitial = Convert.ToString(r["MiddleInitial"]);
            user.IsActive = Convert.ToBoolean(r["IsActive"]);
            return user;
        }

        // Get student ID.
        public int? GetStudentId(int userId)
        {
            DataTable t = Db.Query("SELECT StudentId FROM Students WHERE UserId = @id",
                new SqlParameter("@id", userId));
            if (t.Rows.Count == 0)
                return null;
            return Convert.ToInt32(t.Rows[0]["StudentId"]);
        }

        // Update last login.
        public void UpdateLastLogin(int userId)
        {
            Db.Execute("UPDATE Users SET LastLogin = SYSDATETIME() WHERE UserId = @id",
                new SqlParameter("@id", userId));
        }

        // Load all records.
        public List<User> GetAll()
        {
            DataTable table = Db.Query(
                "SELECT u.UserId,u.Username,u.PasswordHash,u.FullName,u.FirstName,u.LastName,u.MiddleInitial,u.Role,u.IsActive,u.LastLogin,s.StudentNumber " +
                "FROM Users u LEFT JOIN Students s ON s.UserId=u.UserId ORDER BY u.FullName");
            var list = new List<User>();
            // Process each row.
            foreach (DataRow row in table.Rows)
            {
                User user = UserFactory.Create(Convert.ToString(row["Role"]));
                user.UserId = Convert.ToInt32(row["UserId"]);
                user.Username = Convert.ToString(row["Username"]);
                user.StudentNumber = row["StudentNumber"] == DBNull.Value ? null : Convert.ToString(row["StudentNumber"]);
                user.PasswordHash = Convert.ToString(row["PasswordHash"]);
                user.FullName = Convert.ToString(row["FullName"]);
                user.FirstName = Convert.ToString(row["FirstName"]);
                user.LastName = Convert.ToString(row["LastName"]);
                user.MiddleInitial = Convert.ToString(row["MiddleInitial"]);
                user.IsActive = Convert.ToBoolean(row["IsActive"]);
                user.LastLogin = row["LastLogin"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["LastLogin"]);
                list.Add(user);
            }
            return list;
        }

        // Share the same transaction-owned SQL Server application lock across
        // the user account reservation and Student Information allocation paths.
        internal const string StudentNumberLockSql =
            "DECLARE @studentNumberLock int; " +
            "EXEC @studentNumberLock=sys.sp_getapplock @Resource=N'IT13.StudentNumberAllocation', " +
            "@LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=10000; " +
            "IF @studentNumberLock<0 THROW 50016, 'Unable to allocate a student ID. Please try again.', 1; ";

        // Continue the current year's five-digit numbers, considering both
        // reserved user names and linked student records. Keep the existing
        // database sequence active, but never truncate or wrap its serial.
        internal const string StudentNumberAllocationSql =
            "DECLARE @studentYear char(4)=CONVERT(char(4),YEAR(DATEADD(HOUR,8,SYSUTCDATETIME()))), " +
            "@studentPattern nvarchar(50), @highestStudentSerial int=0, @sequenceSerial bigint, " +
            "@nextStudentSerial int, @allocatedStudentNumber nvarchar(20); " +
            "SET @studentPattern=@studentYear+'-[0-9][0-9][0-9][0-9][0-9]'; " +
            "SELECT @highestStudentSerial=COALESCE(MAX(TRY_CONVERT(int,RIGHT(Identifier,5))),0) FROM (" +
            "SELECT Username AS Identifier FROM dbo.Users WITH (UPDLOCK,HOLDLOCK) " +
            "WHERE LEN(Username)=10 AND Username COLLATE Latin1_General_100_BIN2 LIKE @studentPattern " +
            "UNION ALL SELECT StudentNumber FROM dbo.Students WITH (UPDLOCK,HOLDLOCK) " +
            "WHERE LEN(StudentNumber)=10 AND StudentNumber COLLATE Latin1_General_100_BIN2 LIKE @studentPattern) AS UsedNumbers; " +
            "SET @sequenceSerial=NEXT VALUE FOR dbo.StudentNumberSequence; " +
            "SET @nextStudentSerial=@highestStudentSerial+1; " +
            "IF @sequenceSerial BETWEEN @nextStudentSerial AND 99999 SET @nextStudentSerial=CONVERT(int,@sequenceSerial); " +
            "IF @nextStudentSerial>99999 THROW 50017, 'No more five-digit student IDs available for this year.', 1; " +
            "SET @allocatedStudentNumber=CONCAT(@studentYear,'-',RIGHT('00000'+CONVERT(varchar(5),@nextStudentSerial),5)); ";

        // Validate and save the record.
        public int Save(User user)
        {
            if (user.UserId == 0)
            {
                // The existing unique Username constraint is the final safeguard.
                // Reserve a student number at account creation, then reuse it
                // when the account is linked in Student Information.
                DataTable result = Db.Query(
                    "SET XACT_ABORT ON; SET NOCOUNT ON; BEGIN TRANSACTION; " +
                    "DECLARE @candidate nvarchar(50)=@username, @suffix int=1, @suffixText varchar(10); " +
                    "IF @role='Student' BEGIN " +
                    StudentNumberLockSql + StudentNumberAllocationSql +
                    "SET @candidate=@allocatedStudentNumber; END " +
                    "ELSE BEGIN " +
                    "WHILE EXISTS (SELECT 1 FROM Users WITH (UPDLOCK,HOLDLOCK) WHERE Username=@candidate) BEGIN " +
                    "SET @suffix=@suffix+1; SET @suffixText=CONVERT(varchar(10),@suffix); " +
                    "SET @candidate=LEFT(@username,50-LEN(@suffixText))+@suffixText; END; END; " +
                    "INSERT INTO Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive) " +
                    "OUTPUT INSERTED.UserId,INSERTED.Username " +
                    "VALUES (@candidate,@password,@name,@first,@last,@initial,@role,@active); COMMIT TRANSACTION;", UserParameters(user));
                user.Username = Convert.ToString(result.Rows[0]["Username"]);
                return Convert.ToInt32(result.Rows[0]["UserId"]);
            }

            string passwordSql = string.IsNullOrEmpty(user.PasswordHash) ? "" : ", PasswordHash=@password";
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@username", user.Username), new SqlParameter("@name", user.FullName),
                new SqlParameter("@first", user.FirstName), new SqlParameter("@last", user.LastName),
                new SqlParameter("@initial", string.IsNullOrEmpty(user.MiddleInitial) ? (object)DBNull.Value : user.MiddleInitial),
                new SqlParameter("@role", user.RoleName), new SqlParameter("@active", user.IsActive),
                new SqlParameter("@id", user.UserId)
            };
            // Check for missing input.
            if (!string.IsNullOrEmpty(user.PasswordHash))
                parameters.Add(new SqlParameter("@password", user.PasswordHash));
            Db.Execute("SET XACT_ABORT ON; BEGIN TRANSACTION; " +
                "UPDATE Users SET Username=@username,FullName=@name,FirstName=@first,LastName=@last,MiddleInitial=@initial,Role=@role,IsActive=@active" +
                passwordSql + " WHERE UserId=@id; " +
                "IF @@ROWCOUNT<>1 THROW 50011, 'User not found.', 1; " +
                "UPDATE Students SET FirstName=@first,LastName=@last,MiddleInitial=@initial WHERE UserId=@id; COMMIT TRANSACTION;", parameters.ToArray());
            return user.UserId;
        }

        // Deactivate the selected record.
        public void Deactivate(int userId)
        {
            Db.Execute("UPDATE Users SET IsActive=0 WHERE UserId=@id", new SqlParameter("@id", userId));
        }

        // Update password.
        public void UpdatePassword(int userId, string passwordHash)
        {
            Db.Execute(
                "UPDATE Users SET PasswordHash=@password WHERE UserId=@id AND IsActive=1",
                new SqlParameter("@password", passwordHash),
                new SqlParameter("@id", userId));
        }

        // Handle user parameters.
        private static SqlParameter[] UserParameters(User user)
        {
            return new[] { new SqlParameter("@username", user.Username), new SqlParameter("@password", user.PasswordHash),
                new SqlParameter("@name", user.FullName), new SqlParameter("@first", user.FirstName),
                new SqlParameter("@last", user.LastName),
                new SqlParameter("@initial", string.IsNullOrEmpty(user.MiddleInitial) ? (object)DBNull.Value : user.MiddleInitial),
                new SqlParameter("@role", user.RoleName),
                new SqlParameter("@active", user.IsActive) };
        }
    }
}

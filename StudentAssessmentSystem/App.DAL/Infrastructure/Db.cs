using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace App.DAL.Infrastructure
{
    // A null scope is unrestricted (Admin/Student). A Teacher scope is a
    // Users.UserId, never Teachers.TeacherId, and is resolved on every query.
    internal static class TeacherScopeSql
    {
        internal static SqlParameter Parameter(int? userId)
        {
            return new SqlParameter("@teacherUser", SqlDbType.Int)
            {
                Value = (object)userId ?? DBNull.Value
            };
        }

        internal static string Section(string sectionExpression)
        {
            return "( @teacherUser IS NULL OR EXISTS (SELECT 1 FROM TeacherAssignments scopeTa " +
                "JOIN Teachers scopeT ON scopeT.TeacherId=scopeTa.TeacherId " +
                "JOIN Users scopeU ON scopeU.UserId=scopeT.UserId " +
                "WHERE scopeTa.SectionId=" + sectionExpression +
                " AND scopeT.UserId=@teacherUser AND scopeU.Role='Teacher' AND scopeU.IsActive=1))";
        }

        internal static string Subject(string subjectExpression)
        {
            return "(@teacherUser IS NULL OR EXISTS (SELECT 1 FROM Sections scopeS " +
                "JOIN TeacherAssignments scopeTa ON scopeTa.SectionId=scopeS.SectionId " +
                "JOIN Teachers scopeT ON scopeT.TeacherId=scopeTa.TeacherId " +
                "JOIN Users scopeU ON scopeU.UserId=scopeT.UserId " +
                "WHERE scopeS.SubjectId=" + subjectExpression +
                " AND scopeT.UserId=@teacherUser AND scopeU.Role='Teacher' AND scopeU.IsActive=1))";
        }

        // Teacher-owned work in an assigned subject, or a test already
        // scheduled for one of the teacher's assigned sections.
        internal static string Test(string testAlias)
        {
            return "(@teacherUser IS NULL OR (" + Subject(testAlias + ".SubjectId") +
                " AND (" + testAlias + ".CreatedBy=@teacherUser OR EXISTS " +
                "(SELECT 1 FROM TestInstances scopeTi WHERE scopeTi.TestId=" + testAlias + ".TestId AND " +
                Section("scopeTi.SectionId") + "))))";
        }

        internal static void RequireSubject(int subjectId, int? userId)
        {
            if (!userId.HasValue)
                return;
            DataTable result = Db.Query("SELECT s.SubjectId FROM Subjects s WHERE s.SubjectId=@scopeSubject AND " +
                Subject("s.SubjectId"), new SqlParameter("@scopeSubject", subjectId), Parameter(userId));
            if (result.Rows.Count != 1)
                throw new InvalidOperationException("This subject is no longer assigned to your teacher account. Refresh and try again.");
        }
    }

    // Define db.
    public static class Db
    {
        // Run a query and return the results.
        public static DataTable Query(
            string sql, params SqlParameter[] parameters)
        {
            // Use a database connection.
            using (SqlConnection conn = DbConnectionFactory.Create())
                // Prepare the database command.
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(parameters);

                    var table = new DataTable();

                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(table);
                    }

                    return table;
                }
        }

        // Run the database command.
        public static int Execute(
            string sql, params SqlParameter[] parameters)
        {
            // Use a database connection.
            using (SqlConnection conn = DbConnectionFactory.Create())
                // Prepare the database command.
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(parameters);

                    conn.Open();

                    return cmd.ExecuteNonQuery();
                }
        }
    }
}

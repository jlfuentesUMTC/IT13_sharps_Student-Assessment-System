using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using App.DAL.Infrastructure;
using App.DAL.Interfaces;
using App.Models.Academic;
using App.Models.Tests;

namespace App.DAL.Repositories
{
    // Read and save test data.
    public class TestRepository : ITestRepository
    {
        private readonly Func<int?> teacherUserId;

        public TestRepository(Func<int?> teacherUserId = null)
        {
            this.teacherUserId = teacherUserId ?? (() => null);
        }

        private SqlParameter TeacherParameter()
        {
            return TeacherScopeSql.Parameter(teacherUserId());
        }

        // Load all records.
        public List<Test> GetAll()
        {
            DataTable t = Db.Query(
                "SELECT t.TestId, t.SubjectId, t.CreatedBy, t.Title, " +
                "t.Description, t.TestType, " +
                "t.DurationMinutes, t.PassingScore, " +
                "t.Instructions, t.Status, t.UpdatedAt, " +
                "(SELECT COUNT(*) FROM TestQuestions " +
                "WHERE TestId = t.TestId) AS ItemCount, " +
                "(SELECT ISNULL(SUM(Points), 0) " +
                "FROM TestQuestions " +
                "WHERE TestId = t.TestId) AS TotalPoints " +
                "FROM Tests t WHERE " + TeacherScopeSql.Test("t") + " ORDER BY t.UpdatedAt DESC", TeacherParameter());

            var list = new List<Test>();

            // Process each r.
            foreach (DataRow r in t.Rows)
            {
                list.Add(new Test
                {
                    TestId = Convert.ToInt32(r["TestId"]),
                    SubjectId = Convert.ToInt32(r["SubjectId"]),
                    CreatedBy = Convert.ToInt32(r["CreatedBy"]),
                    Title = Convert.ToString(r["Title"]),
                    Description = Convert.ToString(r["Description"]),
                    TestType = Convert.ToString(r["TestType"]),
                    DurationMinutes = Convert.ToInt32(r["DurationMinutes"]),
                    PassingScore = Convert.ToDouble(r["PassingScore"]),
                    Instructions = Convert.ToString(r["Instructions"]),
                    Status = Convert.ToString(r["Status"]),
                    UpdatedAt = Convert.ToDateTime(r["UpdatedAt"]),
                    ItemCount = Convert.ToInt32(r["ItemCount"]),
                    TotalPoints = Convert.ToDouble(r["TotalPoints"])
                });
            }

            return list;
        }

        // Get sections for test.
        public List<Section> GetSectionsForTest(int testId)
        {
            DataTable t = Db.Query(
                "SELECT DISTINCT sec.SectionId, sec.SectionName, " +
                "(SELECT COUNT(*) FROM SectionStudents ss " +
                "WHERE ss.SectionId = sec.SectionId) AS StudentCount " +
                "FROM TestInstances ti " +
                "JOIN Sections sec ON sec.SectionId = ti.SectionId " +
                "WHERE ti.TestId = @testId AND " + TeacherScopeSql.Section("ti.SectionId") + " " +
                "ORDER BY sec.SectionName",
                new SqlParameter("@testId", testId), TeacherParameter());

            var list = new List<Section>();

            // Process each r.
            foreach (DataRow r in t.Rows)
            {
                list.Add(new Section
                {
                    SectionId = Convert.ToInt32(r["SectionId"]),
                    SectionName = Convert.ToString(r["SectionName"]),
                    StudentCount = Convert.ToInt32(r["StudentCount"])
                });
            }

            return list;
        }

        // Get available for student.
        public List<AvailableTest> GetAvailableForStudent(int studentId)
        {
            return GetAvailableTests(studentId);
        }

        // Get available tests.
        public List<AvailableTest> GetAvailableTests(int studentId)
        {
            var list = new List<AvailableTest>();

            if (studentId <= 0)
                return list;

            const string sql = @"
                SELECT
                    t.TestId,
                    ti.InstanceId,
                    ti.SectionId,
                    t.Title,
                    sub.Code AS SubjectCode,
                    sec.SectionName,
                    t.TestType,
                    t.Instructions,
                    t.DurationMinutes,
                    t.PassingScore,

                    (SELECT COUNT(*)
                     FROM TestQuestions tq
                     WHERE tq.TestId = t.TestId) AS ItemCount,

                    (SELECT ISNULL(SUM(tq.Points), 0)
                     FROM TestQuestions tq
                     WHERE tq.TestId = t.TestId) AS TotalPoints,

                    ti.StartTime,
                    ti.EndTime,
                    ti.RandomizeQuestions,
                    ti.RandomizeChoices,
                    ti.ShowCorrectAnswers,
                    ti.AllowReview,

                    CASE
                        WHEN t.Status = 'Closed'
                            THEN 'Closed'
                        ELSE ti.Status
                    END AS Status,

                    tr.ResultId

                FROM TestInstances ti

                INNER JOIN Tests t
                    ON t.TestId = ti.TestId

                INNER JOIN Subjects sub
                    ON sub.SubjectId = t.SubjectId

                INNER JOIN Sections sec
                    ON sec.SectionId = ti.SectionId

                INNER JOIN SectionStudents ss
                    ON ss.SectionId = ti.SectionId

                INNER JOIN Students st
                    ON st.StudentId = ss.StudentId

                INNER JOIN Users u
                    ON u.UserId = st.UserId

                LEFT JOIN TestResults tr
                    ON tr.InstanceId = ti.InstanceId
                    AND tr.StudentId = ss.StudentId

                WHERE ss.StudentId = @studentId
                    AND u.IsActive = 1
                    AND u.Role = 'Student'
                    AND t.Status <> 'Draft'
                    AND ti.Status <> 'Draft'

                ORDER BY ti.StartTime DESC,
                         ti.InstanceId DESC";

            DataTable table = Db.Query(
                sql,
                new SqlParameter("@studentId", studentId));

            // Process each row.
            foreach (DataRow row in table.Rows)
            {
                list.Add(new AvailableTest
                {
                    TestId = Convert.ToInt32(row["TestId"]),
                    InstanceId = Convert.ToInt32(row["InstanceId"]),
                    SectionId = Convert.ToInt32(row["SectionId"]),

                    Title = Convert.ToString(row["Title"]),
                    SubjectCode = Convert.ToString(row["SubjectCode"]),
                    SectionName = Convert.ToString(row["SectionName"]),
                    TestType = Convert.ToString(row["TestType"]),
                    Instructions = Convert.ToString(row["Instructions"]),

                    DurationMinutes =
                    Convert.ToInt32(row["DurationMinutes"]),

                    ItemCount =
                    Convert.ToInt32(row["ItemCount"]),

                    TotalPoints =
                    Convert.ToDouble(row["TotalPoints"]),

                    PassingScore =
                    Convert.ToDouble(row["PassingScore"]),

                    StartTime =
                    Convert.ToDateTime(row["StartTime"]),

                    EndTime =
                    Convert.ToDateTime(row["EndTime"]),

                    RandomizeQuestions =
                    Convert.ToBoolean(row["RandomizeQuestions"]),

                    RandomizeChoices =
                    Convert.ToBoolean(row["RandomizeChoices"]),

                    ShowCorrectAnswers =
                    Convert.ToBoolean(row["ShowCorrectAnswers"]),

                    AllowReview =
                    Convert.ToBoolean(row["AllowReview"]),

                    Status = Convert.ToString(row["Status"]),

                    ResultId = row["ResultId"] == DBNull.Value
                        ? (int?)null
                        : Convert.ToInt32(row["ResultId"])
                });
            }

            return list;
        }

        // Get subjects.
        public List<LookupItem> GetSubjects()
        {
            DataTable table = Db.Query("SELECT SubjectId, Code + ' - ' + Title AS Name FROM Subjects s WHERE " +
                TeacherScopeSql.Subject("s.SubjectId") + " ORDER BY Code", TeacherParameter());
            var list = new List<LookupItem>();
            // Process each row.
            foreach (DataRow row in table.Rows)
                list.Add(new LookupItem { Id = Convert.ToInt32(row["SubjectId"]), Name = Convert.ToString(row["Name"]) });
            return list;
        }

        // Get sections by subject.
        public List<Section> GetSectionsBySubject(int subjectId)
        {
            DataTable table = Db.Query(
                "SELECT s.SectionId, s.SectionName, COUNT(ss.StudentId) AS StudentCount FROM Sections s " +
                "LEFT JOIN SectionStudents ss ON ss.SectionId=s.SectionId WHERE s.SubjectId=@subject AND " +
                TeacherScopeSql.Section("s.SectionId") + " " +
                "GROUP BY s.SectionId, s.SectionName ORDER BY s.SectionName",
                new SqlParameter("@subject", subjectId), TeacherParameter());
            var list = new List<Section>();
            // Process each row.
            foreach (DataRow row in table.Rows)
                list.Add(new Section { SectionId = Convert.ToInt32(row["SectionId"]), SectionName = Convert.ToString(row["SectionName"]), StudentCount = Convert.ToInt32(row["StudentCount"]) });
            return list;
        }

        // Validate and save the record.
        public int Save(Test test, IList<int> questionIds, int createdBy)
        {
            // Use a database connection.
            using (SqlConnection connection = DbConnectionFactory.Create())
            {
                connection.Open();
                // Use a database transaction.
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    // Run the operation and handle any error.
                    try
                    {
                        int testId = test.TestId;
                        // Recheck access in the write transaction, not only when the page opened.
                        using (var guard = new SqlCommand(
                            "SELECT COUNT(*) FROM Subjects s WHERE s.SubjectId=@subject AND " +
                            TeacherScopeSql.Subject("s.SubjectId"), connection, transaction))
                        {
                            guard.Parameters.AddWithValue("@subject", test.SubjectId);
                            guard.Parameters.Add(TeacherParameter());
                            if (Convert.ToInt32(guard.ExecuteScalar()) != 1)
                                throw new InvalidOperationException("This subject is no longer assigned to you.");
                        }
                        if (testId != 0 && teacherUserId().HasValue)
                        {
                            using (var guard = new SqlCommand(
                                "SELECT COUNT(*) FROM Tests t WHERE t.TestId=@id AND t.CreatedBy=@teacherUser AND " +
                                TeacherScopeSql.Subject("t.SubjectId"), connection, transaction))
                            {
                                guard.Parameters.AddWithValue("@id", testId);
                                guard.Parameters.Add(TeacherParameter());
                                if (Convert.ToInt32(guard.ExecuteScalar()) != 1)
                                    throw new InvalidOperationException("You cannot edit this test.");
                            }
                        }
                        if (testId == 0)
                        {
                            // Prepare the database command.
                            using (var command = new SqlCommand(
                                "INSERT INTO Tests (SubjectId, CreatedBy, Title, Description, TestType, DurationMinutes, PassingScore, Instructions, Status) " +
                                "OUTPUT INSERTED.TestId VALUES (@subject,@createdBy,@title,@description,@type,@minutes,@passing,@instructions,'Draft')",
                                connection, transaction))
                            {
                                AddTestParameters(command, test, createdBy);
                                testId = Convert.ToInt32(command.ExecuteScalar());
                            }
                        }
                        else
                        {
                            // Prepare the database command.
                            using (var command = new SqlCommand(
                                "UPDATE Tests SET SubjectId=@subject, Title=@title, Description=@description, TestType=@type, DurationMinutes=@minutes, PassingScore=@passing, Instructions=@instructions, UpdatedAt=SYSDATETIME() WHERE TestId=@id",
                                connection, transaction))
                            {
                                AddTestParameters(command, test, createdBy);
                                command.Parameters.AddWithValue("@id", testId);
                                command.ExecuteNonQuery();
                            }
                            // Prepare the database command.
                            using (var command = new SqlCommand("DELETE FROM TestQuestions WHERE TestId=@id", connection, transaction))
                            {
                                command.Parameters.AddWithValue("@id", testId);
                                command.ExecuteNonQuery();
                            }
                        }

                        int order = 1;
                        // Process each question ID.
                        foreach (int questionId in questionIds.Distinct())
                        {
                            // Prepare the database command.
                            using (var command = new SqlCommand(
                                "INSERT INTO TestQuestions (TestId,QuestionId,Points,DisplayOrder) " +
                                "SELECT @test,QuestionId,Points,@order FROM Questions WHERE QuestionId=@question AND IsActive=1",
                                connection, transaction))
                            {
                                command.Parameters.AddWithValue("@test", testId);
                                command.Parameters.AddWithValue("@question", questionId);
                                command.Parameters.AddWithValue("@order", order++);
                                command.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                        return testId;
                    }
                    // Handle the error.
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Assign the data.
        public void Assign(int testId, IList<TestInstance> instances)
        {
            // Use a database connection.
            using (SqlConnection connection = DbConnectionFactory.Create())
            {
                connection.Open();
                // Use a database transaction.
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    // Run the operation and handle any error.
                    try
                    {
                        // Recheck the test and each selected section at save time.
                        using (var guard = new SqlCommand(
                            "SELECT COUNT(*) FROM Tests t WHERE t.TestId=@test AND " + TeacherScopeSql.Test("t"),
                            connection, transaction))
                        {
                            guard.Parameters.AddWithValue("@test", testId);
                            guard.Parameters.Add(TeacherParameter());
                            if (Convert.ToInt32(guard.ExecuteScalar()) != 1)
                                throw new InvalidOperationException("This assessment is no longer available to your account.");
                        }

                        // Process each instance.
                        foreach (TestInstance instance in instances)
                        {
                            // Check the matching section under the same section lock used by admin assignment.
                            using (var guard = new SqlCommand(
                                "SELECT COUNT(*) FROM Sections s WITH (UPDLOCK,HOLDLOCK) JOIN Tests t ON t.SubjectId=s.SubjectId " +
                                "WHERE t.TestId=@test AND s.SectionId=@section AND " + TeacherScopeSql.Section("s.SectionId"),
                                connection, transaction))
                            {
                                guard.Parameters.AddWithValue("@test", testId);
                                guard.Parameters.AddWithValue("@section", instance.SectionId);
                                guard.Parameters.Add(TeacherParameter());
                                if (Convert.ToInt32(guard.ExecuteScalar()) != 1)
                                    throw new InvalidOperationException("A selected section is no longer assigned to you or does not match the test subject.");
                            }
                            // Prepare the database command.
                            using (var command = new SqlCommand(
                                "INSERT INTO TestInstances (TestId,SectionId,StartTime,EndTime,RandomizeQuestions,RandomizeChoices,ShowCorrectAnswers,AllowReview,Status) " +
                                "VALUES (@test,@section,@start,@end,@rq,@rc,@show,@review,@status)", connection, transaction))
                            {
                                command.Parameters.AddWithValue("@test", testId);
                                command.Parameters.AddWithValue("@section", instance.SectionId);
                                command.Parameters.AddWithValue("@start", instance.StartTime);
                                command.Parameters.AddWithValue("@end", instance.EndTime);
                                command.Parameters.AddWithValue("@rq", instance.RandomizeQuestions);
                                command.Parameters.AddWithValue("@rc", instance.RandomizeChoices);
                                command.Parameters.AddWithValue("@show", instance.ShowCorrectAnswers);
                                command.Parameters.AddWithValue("@review", instance.AllowReview);
                                command.Parameters.AddWithValue("@status", instance.Status);
                                command.ExecuteNonQuery();
                            }
                        }
                        // Prepare the database command.
                        using (var command = new SqlCommand("UPDATE Tests SET Status='Scheduled', UpdatedAt=SYSDATETIME() WHERE TestId=@id", connection, transaction))
                        {
                            command.Parameters.AddWithValue("@id", testId);
                            command.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                    // Handle the error.
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Add test parameters.
        private static void AddTestParameters(SqlCommand command, Test test, int createdBy)
        {
            command.Parameters.AddWithValue("@subject", test.SubjectId);
            command.Parameters.AddWithValue("@createdBy", createdBy);
            command.Parameters.AddWithValue("@title", test.Title);
            command.Parameters.AddWithValue("@description", (object)test.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@type", test.TestType);
            command.Parameters.AddWithValue("@minutes", test.DurationMinutes);
            command.Parameters.AddWithValue("@passing", test.PassingScore);
            command.Parameters.AddWithValue("@instructions", (object)test.Instructions ?? DBNull.Value);
        }

        // Get schedules for creator.
        public List<TestScheduleSummary> GetSchedulesForCreator(int userId)
        {
            DataTable table = Db.Query(
                "SELECT ti.InstanceId,t.TestId,ti.SectionId,t.Title,s.SectionName,ti.StartTime,ti.EndTime,ti.Status, " +
                "(SELECT COUNT(*) FROM TestQuestions tq WHERE tq.TestId=t.TestId) AS ItemCount, " +
                "(SELECT COUNT(*) FROM SectionStudents ss WHERE ss.SectionId=ti.SectionId) AS StudentCount, " +
                "(SELECT COUNT(*) FROM TestResults tr WHERE tr.InstanceId=ti.InstanceId) AS ResultCount " +
                "FROM TestInstances ti JOIN Tests t ON t.TestId=ti.TestId " +
                "JOIN Sections s ON s.SectionId=ti.SectionId WHERE " +
                "((@teacherUser IS NULL AND (@user=0 OR t.CreatedBy=@user)) OR " +
                "(@teacherUser IS NOT NULL AND " + TeacherScopeSql.Section("ti.SectionId") + ")) " +
                "ORDER BY ti.StartTime DESC",
                new SqlParameter("@user", userId), TeacherParameter());
            var list = new List<TestScheduleSummary>();
            // Process each row.
            foreach (DataRow row in table.Rows)
                list.Add(new TestScheduleSummary
                {
                    InstanceId = Convert.ToInt32(row["InstanceId"]), TestId = Convert.ToInt32(row["TestId"]),
                    SectionId = Convert.ToInt32(row["SectionId"]), Title = Convert.ToString(row["Title"]),
                    SectionName = Convert.ToString(row["SectionName"]), StartTime = Convert.ToDateTime(row["StartTime"]),
                    EndTime = Convert.ToDateTime(row["EndTime"]), Status = Convert.ToString(row["Status"]),
                    ItemCount = Convert.ToInt32(row["ItemCount"]), StudentCount = Convert.ToInt32(row["StudentCount"]),
                    ResultCount = Convert.ToInt32(row["ResultCount"])
                });
            return list;
        }

        // Get session students.
        public List<TestSessionStudent> GetSessionStudents(int instanceId)
        {
            DataTable table = Db.Query(
                "SELECT st.StudentNumber,u.FullName,CASE WHEN tr.ResultId IS NULL THEN 'Not Started' ELSE 'Submitted' END AS Status, " +
                "CASE WHEN tr.ResultId IS NULL THEN 0 ELSE (SELECT COUNT(*) FROM StudentAnswers a WHERE a.ResultId=tr.ResultId AND a.ChoiceId IS NOT NULL) END AS AnsweredItems, " +
                "(SELECT COUNT(*) FROM TestQuestions tq WHERE tq.TestId=ti.TestId) AS TotalItems,tr.SubmittedAt " +
                "FROM TestInstances ti JOIN SectionStudents ss ON ss.SectionId=ti.SectionId " +
                "JOIN Students st ON st.StudentId=ss.StudentId JOIN Users u ON u.UserId=st.UserId " +
                "LEFT JOIN TestResults tr ON tr.InstanceId=ti.InstanceId AND tr.StudentId=st.StudentId " +
                "WHERE ti.InstanceId=@instance AND " + TeacherScopeSql.Section("ti.SectionId") + " ORDER BY u.FullName",
                new SqlParameter("@instance", instanceId), TeacherParameter());
            var list = new List<TestSessionStudent>();
            // Process each row.
            foreach (DataRow row in table.Rows)
                list.Add(new TestSessionStudent
                {
                    StudentNumber = Convert.ToString(row["StudentNumber"]),
                    StudentName = Convert.ToString(row["FullName"]),
                    Status = Convert.ToString(row["Status"]),
                    AnsweredItems = Convert.ToInt32(row["AnsweredItems"]),
                    TotalItems = Convert.ToInt32(row["TotalItems"]),
                    SubmittedAt = row["SubmittedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["SubmittedAt"])
                });
            return list;
        }

        // Set instance status.
        public void SetInstanceStatus(int instanceId, string status)
        {
            int affected = Db.Execute("UPDATE ti SET Status=@status FROM TestInstances ti " +
                "WHERE ti.InstanceId=@instance AND " + TeacherScopeSql.Section("ti.SectionId"),
                new SqlParameter("@status", status), new SqlParameter("@instance", instanceId), TeacherParameter());
            if (affected != 1)
                throw new InvalidOperationException("The selected session is unavailable or is no longer assigned to you.");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using App.DAL.Infrastructure;
using App.DAL.Interfaces;
using App.Models.Results;

namespace App.DAL.Repositories
{
    // Read and save attempt data.
    public class AttemptRepository : IAttemptRepository
    {
        private readonly Func<int?> teacherUserId;

        public AttemptRepository(Func<int?> teacherUserId = null)
        {
            this.teacherUserId = teacherUserId ?? (() => null);
        }

        private SqlParameter TeacherParameter()
        {
            return TeacherScopeSql.Parameter(teacherUserId());
        }

        // Get review answers.
        public List<StudentAnswer> GetReviewAnswers(int studentId, int resultId)
        {
            DataTable table = Db.Query(
                "SELECT a.AnswerId, a.ResultId, a.QuestionId, a.ChoiceId, a.IsCorrect, a.PointsEarned " +
                "FROM StudentAnswers a JOIN TestResults tr ON tr.ResultId = a.ResultId " +
                "JOIN TestInstances ti ON ti.InstanceId = tr.InstanceId " +
                "WHERE tr.StudentId = @studentId AND tr.ResultId = @resultId AND ti.AllowReview = 1",
                new SqlParameter("@studentId", studentId), new SqlParameter("@resultId", resultId));
            var answers = new List<StudentAnswer>();
            // Process each row.
            foreach (DataRow row in table.Rows)
                answers.Add(new StudentAnswer
                {
                    AnswerId = Convert.ToInt32(row["AnswerId"]),
                    ResultId = Convert.ToInt32(row["ResultId"]),
                    QuestionId = Convert.ToInt32(row["QuestionId"]),
                    ChoiceId = row["ChoiceId"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["ChoiceId"]),
                    IsCorrect = Convert.ToBoolean(row["IsCorrect"]),
                    PointsEarned = Convert.ToDouble(row["PointsEarned"])
                });
            return answers;
        }

        // Save attempt.
        public int SaveAttempt(TestResult result, IList<StudentAnswer> answers)
        {
            // Use a database connection.
            using (SqlConnection conn = DbConnectionFactory.Create())
            {
                conn.Open();
                // Use a database transaction.
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    // Run the operation and handle any error.
                    try
                    {
                        int resultId;
                        // Prepare the database command.
                        using (var cmd = new SqlCommand(
                            "INSERT INTO TestResults (InstanceId, StudentId, RawScore, TotalPoints, " +
                            "Percentage, LetterGrade, Passed, StartedAt, SubmittedAt) " +
                            "OUTPUT INSERTED.ResultId " +
                            "VALUES (@instance, @student, @raw, @total, @pct, @grade, @passed, " +
                            "@started, @submitted)", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@instance", result.InstanceId);
                            cmd.Parameters.AddWithValue("@student", result.StudentId);
                            cmd.Parameters.AddWithValue("@raw", result.RawScore);
                            cmd.Parameters.AddWithValue("@total", result.TotalPoints);
                            cmd.Parameters.AddWithValue("@pct", result.Percentage);
                            cmd.Parameters.AddWithValue("@grade", result.LetterGrade);
                            cmd.Parameters.AddWithValue("@passed", result.Passed);
                            cmd.Parameters.AddWithValue("@started", result.StartedAt);
                            cmd.Parameters.AddWithValue("@submitted", result.SubmittedAt);
                            resultId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Process each a.
                        foreach (StudentAnswer a in answers)
                        {
                            // Prepare the database command.
                            using (var cmd = new SqlCommand(
                                "INSERT INTO StudentAnswers (ResultId, QuestionId, " +
                                "ChoiceId, IsCorrect, " +
                                "PointsEarned) VALUES (@result, @question, @choice, @correct, @points)",
                                conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@result", resultId);
                                cmd.Parameters.AddWithValue("@question", a.QuestionId);
                                object choice = (object)a.ChoiceId ?? DBNull.Value;
                                cmd.Parameters.AddWithValue("@choice", choice);
                                cmd.Parameters.AddWithValue("@correct", a.IsCorrect);
                                cmd.Parameters.AddWithValue("@points", a.PointsEarned);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return resultId;
                    }
                    // Handle the error.
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // Get responses.
        public List<ItemResponse> GetResponses(int testId, int? sectionId)
        {
            DataTable t = Db.Query(
                "SELECT tr.StudentId, a.QuestionId, a.ChoiceId, a.IsCorrect, a.PointsEarned " +
                "FROM StudentAnswers a " +
                "JOIN TestResults tr ON tr.ResultId = a.ResultId " +
                "JOIN TestInstances ti ON ti.InstanceId = tr.InstanceId " +

                "WHERE ti.TestId = @testId AND (@sectionId IS NULL OR ti.SectionId = @sectionId) AND " +
                TeacherScopeSql.Section("ti.SectionId"),
                new SqlParameter("@testId", testId),
                SectionParameter(sectionId), TeacherParameter());
            var list = new List<ItemResponse>();
            // Process each r.
            foreach (DataRow r in t.Rows)
            {
                list.Add(new ItemResponse
                {
                    StudentId = Convert.ToInt32(r["StudentId"]),
                    QuestionId = Convert.ToInt32(r["QuestionId"]),
                    ChoiceId = r["ChoiceId"] == DBNull.Value ? (int?)null
                        : Convert.ToInt32(r["ChoiceId"]),
                    IsCorrect = Convert.ToBoolean(r["IsCorrect"]),
                    PointsEarned = Convert.ToDouble(r["PointsEarned"])
                });
            }
            return list;
        }

        // Get results.
        public List<TestResult> GetResults(int testId, int? sectionId)
        {
            DataTable t = Db.Query(ResultSelect +
                "WHERE ti.TestId = @testId AND (@sectionId IS NULL OR ti.SectionId = @sectionId) AND " +
                TeacherScopeSql.Section("ti.SectionId") + " " +
                "ORDER BY tr.Percentage DESC, tr.StudentId",
                new SqlParameter("@testId", testId),
                SectionParameter(sectionId), TeacherParameter());
            return ToResults(t);
        }

        // Get results for student.
        public List<TestResult> GetResultsForStudent(int studentId)
        {
            DataTable t = Db.Query(ResultSelect +
                "WHERE tr.StudentId = @studentId ORDER BY tr.SubmittedAt DESC",
                new SqlParameter("@studentId", studentId));
            return ToResults(t);
        }

        // Get topic performance for student.
        public List<TopicPerformance> GetTopicPerformanceForStudent(int studentId)
        {
            DataTable table = Db.Query(
                "SELECT COALESCE(tp.Name,s.Code + ' - ' + s.Title) AS TopicName, " +
                "CASE WHEN SUM(tq.Points)=0 THEN 0 ELSE SUM(a.PointsEarned)*100.0/SUM(tq.Points) END AS Percentage " +
                "FROM StudentAnswers a JOIN TestResults tr ON tr.ResultId=a.ResultId " +
                "JOIN TestInstances ti ON ti.InstanceId=tr.InstanceId " +
                "JOIN TestQuestions tq ON tq.TestId=ti.TestId AND tq.QuestionId=a.QuestionId " +
                "JOIN Questions q ON q.QuestionId=a.QuestionId JOIN Subjects s ON s.SubjectId=q.SubjectId LEFT JOIN Topics tp ON tp.TopicId=q.TopicId " +
                "WHERE tr.StudentId=@student GROUP BY q.SubjectId,tp.TopicId,tp.Name,s.Code,s.Title ORDER BY TopicName",
                new SqlParameter("@student", studentId));
            var list = new List<TopicPerformance>();
            // Process each row.
            foreach (DataRow row in table.Rows)
                list.Add(new TopicPerformance
                { TopicName = Convert.ToString(row["TopicName"]), Percentage = Convert.ToDouble(row["Percentage"]) });
            return list;
        }

        private const string ResultSelect =
            "SELECT tr.ResultId, tr.InstanceId, tr.StudentId, st.StudentNumber, " +
            "u.FullName AS StudentName, t.Title AS TestTitle, sub.Code AS SubjectCode, t.TestType, " +
            "tr.RawScore, tr.TotalPoints, tr.Percentage, tr.LetterGrade, tr.Passed, tr.StartedAt, " +
            "tr.SubmittedAt FROM TestResults tr " +
            "JOIN TestInstances ti ON ti.InstanceId = tr.InstanceId " +
            "JOIN Tests t ON t.TestId=ti.TestId JOIN Subjects sub ON sub.SubjectId=t.SubjectId " +
            "JOIN Students st ON st.StudentId = tr.StudentId " +
            "JOIN Users u ON u.UserId = st.UserId ";

        // Handle section parameter.
        private static SqlParameter SectionParameter(int? sectionId)
        {
            return new SqlParameter("@sectionId", SqlDbType.Int)
            {
                Value = (object)sectionId ?? DBNull.Value
            };
        }

        // Handle to results.
        private static List<TestResult> ToResults(DataTable t)
        {
            var list = new List<TestResult>();
            // Process each r.
            foreach (DataRow r in t.Rows)
            {
                list.Add(new TestResult
                {
                    ResultId = Convert.ToInt32(r["ResultId"]),
                    InstanceId = Convert.ToInt32(r["InstanceId"]),
                    StudentId = Convert.ToInt32(r["StudentId"]),
                    StudentNumber = Convert.ToString(r["StudentNumber"]),
                    StudentName = Convert.ToString(r["StudentName"]),
                    TestTitle = Convert.ToString(r["TestTitle"]),
                    SubjectCode = Convert.ToString(r["SubjectCode"]),
                    TestType = Convert.ToString(r["TestType"]),
                    RawScore = Convert.ToDouble(r["RawScore"]),
                    TotalPoints = Convert.ToDouble(r["TotalPoints"]),
                    Percentage = Convert.ToDouble(r["Percentage"]),
                    LetterGrade = Convert.ToString(r["LetterGrade"]),
                    Passed = Convert.ToBoolean(r["Passed"]),
                    StartedAt = Convert.ToDateTime(r["StartedAt"]),
                    SubmittedAt = Convert.ToDateTime(r["SubmittedAt"])
                });
            }
            return list;
        }
    }
}

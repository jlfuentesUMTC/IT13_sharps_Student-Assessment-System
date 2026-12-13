using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using App.DAL.Infrastructure;
using App.DAL.Interfaces;
using App.Models.Results;

namespace App.DAL.Repositories
{
    public class AttemptRepository : IAttemptRepository
    {
        public List<StudentAnswer> GetReviewAnswers(int studentId, int resultId)
        {
            DataTable table = Db.Query(
                "SELECT a.AnswerId, a.ResultId, a.QuestionId, a.ChoiceId, a.IsCorrect, a.PointsEarned " +
                "FROM StudentAnswers a JOIN TestResults tr ON tr.ResultId = a.ResultId " +
                "JOIN TestInstances ti ON ti.InstanceId = tr.InstanceId " +
                "WHERE tr.StudentId = @studentId AND tr.ResultId = @resultId AND ti.AllowReview = 1",
                new SqlParameter("@studentId", studentId), new SqlParameter("@resultId", resultId));
            var answers = new List<StudentAnswer>();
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

        public int SaveAttempt(TestResult result, IList<StudentAnswer> answers)
        {
            using (SqlConnection conn = DbConnectionFactory.Create())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        int resultId;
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

                        foreach (StudentAnswer a in answers)
                        {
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
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<ItemResponse> GetResponses(int testId, int? sectionId)
        {
            DataTable t = Db.Query(
                "SELECT tr.StudentId, a.QuestionId, a.ChoiceId, a.IsCorrect, a.PointsEarned " +
                "FROM StudentAnswers a " +
                "JOIN TestResults tr ON tr.ResultId = a.ResultId " +
                "JOIN TestInstances ti ON ti.InstanceId = tr.InstanceId " +





                 "WHERE ti.TestId = @testId AND (@sectionId IS NULL OR ti.SectionId = @sectionId)",
                 new SqlParameter("@testId", testId),
                 SectionParameter(sectionId));
            var list = new List<ItemResponse>();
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

        public List<TestResult> GetResults(int testId, int? sectionId)
        {
            DataTable t = Db.Query(ResultSelect +
                "WHERE ti.TestId = @testId AND (@sectionId IS NULL OR ti.SectionId = @sectionId) " +
                "ORDER BY tr.Percentage DESC, tr.StudentId",
                new SqlParameter("@testId", testId),
                SectionParameter(sectionId));
            return ToResults(t);
        }

        public List<TestResult> GetResultsForStudent(int studentId)
        {
            DataTable t = Db.Query(ResultSelect +
                "WHERE tr.StudentId = @studentId ORDER BY tr.SubmittedAt DESC",
                new SqlParameter("@studentId", studentId));
            return ToResults(t);
        }

        public List<TopicPerformance> GetTopicPerformanceForStudent(int studentId)
        {
            DataTable table = Db.Query(
                "SELECT tp.Name AS TopicName, " +
                "CASE WHEN SUM(tq.Points)=0 THEN 0 ELSE SUM(a.PointsEarned)*100.0/SUM(tq.Points) END AS Percentage " +
                "FROM StudentAnswers a JOIN TestResults tr ON tr.ResultId=a.ResultId " +
                "JOIN TestInstances ti ON ti.InstanceId=tr.InstanceId " +
                "JOIN TestQuestions tq ON tq.TestId=ti.TestId AND tq.QuestionId=a.QuestionId " +
                "JOIN Questions q ON q.QuestionId=a.QuestionId JOIN Topics tp ON tp.TopicId=q.TopicId " +
                "WHERE tr.StudentId=@student GROUP BY tp.TopicId,tp.Name ORDER BY tp.Name",
                new SqlParameter("@student", studentId));
            var list = new List<TopicPerformance>();
            foreach (DataRow row in table.Rows) list.Add(new TopicPerformance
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

        private static SqlParameter SectionParameter(int? sectionId)
        {
            return new SqlParameter("@sectionId", SqlDbType.Int)
            {
                Value = (object)sectionId ?? DBNull.Value
            };
        }

        private static List<TestResult> ToResults(DataTable t)
        {
            var list = new List<TestResult>();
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

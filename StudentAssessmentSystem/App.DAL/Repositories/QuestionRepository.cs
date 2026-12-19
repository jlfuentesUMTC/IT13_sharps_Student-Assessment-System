using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using App.DAL.Infrastructure;
using App.DAL.Interfaces;
using App.Models.Tests;
using App.Models.Academic;

namespace App.DAL.Repositories
{
    // Read and save question data.
    public class QuestionRepository : IQuestionRepository
    {
        private readonly Func<int?> teacherUserId;

        public QuestionRepository(Func<int?> teacherUserId = null)
        {
            this.teacherUserId = teacherUserId ?? (() => null);
        }

        private SqlParameter TeacherParameter()
        {
            return TeacherScopeSql.Parameter(teacherUserId());
        }

        // Keep the required values and services.
        private const string QuestionColumns =
            "q.QuestionId, q.TopicId, q.SubjectId, s.Code + ' - ' + s.Title AS SubjectName, COALESCE(tp.Name, s.Code + ' - ' + s.Title) AS TopicName, q.QuestionText, q.Difficulty, " +
            "q.CognitiveLevel, q.ImagePath, q.CreatedBy";

        // Load all records.
        public List<MultipleChoiceQuestion> GetAll()
        {
            DataTable questions = Db.Query(
                "SELECT " + QuestionColumns + ", q.Points FROM Questions q " +
                "JOIN Subjects s ON s.SubjectId=q.SubjectId LEFT JOIN Topics tp ON tp.TopicId = q.TopicId WHERE q.IsActive = 1 AND " +
                TeacherScopeSql.Subject("q.SubjectId") + " ORDER BY q.QuestionId", TeacherParameter());
            DataTable choices = Db.Query(
                "SELECT c.ChoiceId, c.QuestionId, c.ChoiceText, c.IsCorrect, c.DisplayOrder " +
                "FROM QuestionChoices c JOIN Questions q ON q.QuestionId=c.QuestionId WHERE " +
                TeacherScopeSql.Subject("q.SubjectId") + " ORDER BY c.QuestionId, c.DisplayOrder", TeacherParameter());
            return Build(questions, choices);
        }

        // Get by test.
        public List<MultipleChoiceQuestion> GetByTest(int testId)
        {
            DataTable questions = Db.Query(
                "SELECT " + QuestionColumns + ", tq.Points FROM TestQuestions tq " +
                "JOIN Questions q ON q.QuestionId = tq.QuestionId " +
                "JOIN Subjects s ON s.SubjectId=q.SubjectId LEFT JOIN Topics tp ON tp.TopicId = q.TopicId " +
                "JOIN Tests t ON t.TestId=tq.TestId WHERE tq.TestId = @testId AND " +
                TeacherScopeSql.Test("t") + " ORDER BY tq.DisplayOrder",
                new SqlParameter("@testId", testId), TeacherParameter());
            DataTable choices = Db.Query(
                "SELECT c.ChoiceId, c.QuestionId, c.ChoiceText, c.IsCorrect, c.DisplayOrder " +
                "FROM QuestionChoices c JOIN TestQuestions tq ON tq.QuestionId = c.QuestionId " +
                "JOIN Tests t ON t.TestId=tq.TestId WHERE tq.TestId = @testId AND " +
                TeacherScopeSql.Test("t") + " ORDER BY c.QuestionId, c.DisplayOrder",
                new SqlParameter("@testId", testId), TeacherParameter());
            return Build(questions, choices);
        }

        // Find the record by ID.
        public MultipleChoiceQuestion GetById(int questionId)
        {
            DataTable questions = Db.Query(
                "SELECT " + QuestionColumns + ", q.Points FROM Questions q " +
                "JOIN Subjects s ON s.SubjectId=q.SubjectId LEFT JOIN Topics tp ON tp.TopicId = q.TopicId " +
                "WHERE q.QuestionId = @id AND q.IsActive = 1 AND " + TeacherScopeSql.Subject("q.SubjectId"),
                new SqlParameter("@id", questionId), TeacherParameter());
            DataTable choices = Db.Query(
                "SELECT c.ChoiceId,c.QuestionId,c.ChoiceText,c.IsCorrect,c.DisplayOrder " +
                "FROM QuestionChoices c JOIN Questions q ON q.QuestionId=c.QuestionId WHERE c.QuestionId=@id AND " +
                TeacherScopeSql.Subject("q.SubjectId") + " ORDER BY c.DisplayOrder",
                new SqlParameter("@id", questionId), TeacherParameter());
            return Build(questions, choices).FirstOrDefault();
        }

        // Get topics.
        public List<LookupItem> GetTopics()
        {
            DataTable table = Db.Query("SELECT TopicId, Name FROM Topics t WHERE " + TeacherScopeSql.Subject("t.SubjectId") + " ORDER BY Name", TeacherParameter());
            var list = new List<LookupItem>();
            // Process each row.
            foreach (DataRow row in table.Rows)
                list.Add(new LookupItem
                {
                    Id = Convert.ToInt32(row["TopicId"]),
                    Name = Convert.ToString(row["Name"])
                });
            return list;
        }

        // Get topics.
        public List<TopicRecord> GetTopics(int subjectId)
        {
            DataTable table = Db.Query(
                "SELECT t.TopicId,t.SubjectId,t.Name,t.Description,COUNT(q.QuestionId) AS QuestionCount " +
                "FROM Topics t LEFT JOIN Questions q ON q.TopicId=t.TopicId " +
                "WHERE t.SubjectId=@subject AND " + TeacherScopeSql.Subject("t.SubjectId") + " GROUP BY t.TopicId,t.SubjectId,t.Name,t.Description ORDER BY t.Name",
                new SqlParameter("@subject", subjectId), TeacherParameter());
            var list = new List<TopicRecord>();
            // Process each row.
            foreach (DataRow row in table.Rows)
                list.Add(new TopicRecord
                {
                    TopicId = Convert.ToInt32(row["TopicId"]),
                    SubjectId = Convert.ToInt32(row["SubjectId"]),
                    Name = Convert.ToString(row["Name"]),
                    Description = Convert.ToString(row["Description"]),
                    QuestionCount = Convert.ToInt32(row["QuestionCount"])
                });
            return list;
        }

        // Save topic.
        public int SaveTopic(TopicRecord topic)
        {
            TeacherScopeSql.RequireSubject(topic.SubjectId, teacherUserId());
            if (topic.TopicId == 0)
            {
                DataTable result = Db.Query(
                    "INSERT INTO Topics (SubjectId,Name,Description) OUTPUT INSERTED.TopicId " +
                    "SELECT s.SubjectId,@name,@description FROM Subjects s WHERE s.SubjectId=@subject AND " +
                    TeacherScopeSql.Subject("s.SubjectId"),
                    new SqlParameter("@subject", topic.SubjectId),
                    new SqlParameter("@name", topic.Name.Trim()),
                    new SqlParameter("@description", (object)topic.Description ?? DBNull.Value), TeacherParameter());
                if (result.Rows.Count != 1)
                    throw new InvalidOperationException("This subject is no longer assigned to you.");
                return Convert.ToInt32(result.Rows[0][0]);
            }
            int affected = Db.Execute(
                "UPDATE t SET SubjectId=@subject,Name=@name,Description=@description FROM Topics t WHERE TopicId=@id AND " +
                TeacherScopeSql.Subject("t.SubjectId") + " AND " + TeacherScopeSql.Subject("@subject"),
                new SqlParameter("@subject", topic.SubjectId),
                new SqlParameter("@name", topic.Name.Trim()),
                new SqlParameter("@description", (object)topic.Description ?? DBNull.Value),
                new SqlParameter("@id", topic.TopicId), TeacherParameter());
            if (affected != 1)
                throw new InvalidOperationException("This topic is no longer available.");
            return topic.TopicId;
        }

        // Delete topic.
        public void DeleteTopic(int topicId)
        {
            DataTable references = Db.Query("SELECT COUNT(*) FROM Questions WHERE TopicId=@id", new SqlParameter("@id", topicId));
            if (Convert.ToInt32(references.Rows[0][0]) > 0)
                throw new InvalidOperationException("This topic cannot be deleted because questions already use it.");
            if (Db.Execute("DELETE t FROM Topics t WHERE t.TopicId=@id AND " + TeacherScopeSql.Subject("t.SubjectId"),
                new SqlParameter("@id", topicId), TeacherParameter()) != 1)
                throw new InvalidOperationException("This topic is no longer available.");
        }

        // Validate and save the record.
        public int Save(MultipleChoiceQuestion question, int createdBy)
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
                        int questionId = question.QuestionId;
                        using (var guard = new SqlCommand(
                            "SELECT COUNT(*) FROM Subjects s WHERE s.SubjectId=@subject AND " +
                            TeacherScopeSql.Subject("s.SubjectId"), connection, transaction))
                        {
                            guard.Parameters.AddWithValue("@subject", question.SubjectId);
                            guard.Parameters.Add(TeacherParameter());
                            if (Convert.ToInt32(guard.ExecuteScalar()) != 1)
                                throw new InvalidOperationException("This subject is no longer assigned to you.");
                        }
                        if (questionId == 0)
                        {
                            // Prepare the database command.
                            using (var command = new SqlCommand(
                                "INSERT INTO Questions (SubjectId, TopicId, CreatedBy, QuestionText, QuestionType, Difficulty, CognitiveLevel, Points, ImagePath, IsActive) " +
                                "OUTPUT INSERTED.QuestionId VALUES (@subject, @topic, @createdBy, @text, 'MultipleChoice', @difficulty, @cognitive, @points, @image, 1)",
                                connection, transaction))
                            {
                                AddQuestionParameters(command, question, createdBy);
                                questionId = Convert.ToInt32(command.ExecuteScalar());
                            }
                        }
                        else
                        {
                            // Prepare the database command.
                            using (var guard = new SqlCommand(
                                "SELECT COUNT(*) FROM TestQuestions tq JOIN Tests t ON t.TestId=tq.TestId WHERE tq.QuestionId=@id AND t.SubjectId<>@subject", connection, transaction))
                            {
                                guard.Parameters.AddWithValue("@id", questionId);
                                guard.Parameters.AddWithValue("@subject", question.SubjectId);
                                if (Convert.ToInt32(guard.ExecuteScalar()) > 0)
                                    throw new InvalidOperationException("The subject cannot be changed while this question is used by a test of another subject.");
                            }
                            // Prepare the database command.
                            using (var command = new SqlCommand(
                                "UPDATE q SET SubjectId=@subject, TopicId=@topic, QuestionText=@text, Difficulty=@difficulty, CognitiveLevel=@cognitive, Points=@points, ImagePath=@image " +
                                "FROM Questions q WHERE q.QuestionId=@id AND q.IsActive=1 AND " +
                                TeacherScopeSql.Subject("q.SubjectId"), connection, transaction))
                            {
                                AddQuestionParameters(command, question, createdBy);
                                command.Parameters.AddWithValue("@id", questionId);
                                command.Parameters.Add(TeacherParameter());
                                if (command.ExecuteNonQuery() != 1)
                                    throw new InvalidOperationException("The question was not found.");
                            }

                            // Prepare the database command.
                            using (var command = new SqlCommand(
                                "DELETE FROM QuestionChoices WHERE QuestionId=@id",
                                connection, transaction))
                            {
                                command.Parameters.AddWithValue("@id", questionId);
                                command.ExecuteNonQuery();
                            }
                        }

                        // Process each choice.
                        foreach (QuestionChoice choice in question.Choices)
                        {
                            // Prepare the database command.
                            using (var command = new SqlCommand(
                                "INSERT INTO QuestionChoices (QuestionId, ChoiceText, IsCorrect, DisplayOrder) VALUES (@question, @text, @correct, @order)",
                                connection, transaction))
                            {
                                command.Parameters.AddWithValue("@question", questionId);
                                command.Parameters.AddWithValue("@text", choice.ChoiceText);
                                command.Parameters.AddWithValue("@correct", choice.IsCorrect);
                                command.Parameters.AddWithValue("@order", choice.DisplayOrder);
                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return questionId;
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

        // Deactivate the selected record.
        public void Deactivate(int questionId)
        {
            if (Db.Execute(
                "UPDATE q SET IsActive=0 FROM Questions q WHERE q.QuestionId=@id AND " + TeacherScopeSql.Subject("q.SubjectId"),
                new SqlParameter("@id", questionId), TeacherParameter()) != 1)
                throw new InvalidOperationException("This question is no longer available.");
        }

        // Add question parameters.
        private static void AddQuestionParameters(
            SqlCommand command,
            MultipleChoiceQuestion question,
            int createdBy)
        {
            command.Parameters.AddWithValue("@subject", question.SubjectId);
            command.Parameters.Add("@topic", SqlDbType.Int).Value = question.TopicId > 0 ? (object)question.TopicId : DBNull.Value;
            command.Parameters.AddWithValue("@createdBy", createdBy);
            command.Parameters.AddWithValue("@text", question.QuestionText);
            command.Parameters.AddWithValue("@difficulty", question.Difficulty);
            command.Parameters.AddWithValue("@cognitive", question.CognitiveLevel);
            command.Parameters.AddWithValue("@points", question.Points);
            command.Parameters.AddWithValue(
                "@image",
                (object)question.ImagePath ?? DBNull.Value);
        }

        // Build the data.
        private static List<MultipleChoiceQuestion> Build(DataTable questions, DataTable choices)
        {
            var list = new List<MultipleChoiceQuestion>();
            // Process each r.
            foreach (DataRow r in questions.Rows)
            {
                var q = new MultipleChoiceQuestion
                {
                    QuestionId = Convert.ToInt32(r["QuestionId"]),
                    TopicId = r["TopicId"] == DBNull.Value ? 0 : Convert.ToInt32(r["TopicId"]),
                    SubjectId = Convert.ToInt32(r["SubjectId"]),
                    SubjectName = Convert.ToString(r["SubjectName"]),
                    TopicName = Convert.ToString(r["TopicName"]),
                    QuestionText = Convert.ToString(r["QuestionText"]),
                    Difficulty = Convert.ToString(r["Difficulty"]),
                    CognitiveLevel = Convert.ToString(r["CognitiveLevel"]),
                    Points = Convert.ToDouble(r["Points"])
                    , ImagePath = r["ImagePath"] == DBNull.Value
                        ? null : Convert.ToString(r["ImagePath"])
                    , CreatedBy = Convert.ToInt32(r["CreatedBy"])
                };
                // Process each c.
                foreach (DataRow c in choices.Select("QuestionId = " + q.QuestionId))
                {
                    q.Choices.Add(new QuestionChoice
                    {
                        ChoiceId = Convert.ToInt32(c["ChoiceId"]),
                        QuestionId = q.QuestionId,
                        ChoiceText = Convert.ToString(c["ChoiceText"]),
                        IsCorrect = Convert.ToBoolean(c["IsCorrect"]),
                        DisplayOrder = Convert.ToInt32(c["DisplayOrder"])
                    });
                }
                list.Add(q);
            }
            return list;
        }
    }
}

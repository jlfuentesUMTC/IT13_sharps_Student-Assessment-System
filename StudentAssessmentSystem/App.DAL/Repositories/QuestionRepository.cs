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
    public class QuestionRepository : IQuestionRepository
    {
        private const string QuestionColumns =
            "q.QuestionId, q.TopicId, tp.SubjectId, tp.Name AS TopicName, q.QuestionText, q.Difficulty, " +
            "q.CognitiveLevel, q.ImagePath, q.CreatedBy";

         public List<MultipleChoiceQuestion> GetAll()
         {
             DataTable questions = Db.Query(
                 "SELECT " + QuestionColumns + ", q.Points FROM Questions q " +
                 "JOIN Topics tp ON tp.TopicId = q.TopicId WHERE q.IsActive = 1 ORDER BY q.QuestionId");
             DataTable choices = Db.Query(
                 "SELECT c.ChoiceId, c.QuestionId, c.ChoiceText, c.IsCorrect, c.DisplayOrder " +
                 "FROM QuestionChoices c ORDER BY c.QuestionId, c.DisplayOrder");
             return Build(questions, choices);
         }

         public List<MultipleChoiceQuestion> GetByTest(int testId)
         {
             DataTable questions = Db.Query(
                 "SELECT " + QuestionColumns + ", tq.Points FROM TestQuestions tq " +
                 "JOIN Questions q ON q.QuestionId = tq.QuestionId " +
                 "JOIN Topics tp ON tp.TopicId = q.TopicId " +
                 "WHERE tq.TestId = @testId ORDER BY tq.DisplayOrder",
                 new SqlParameter("@testId", testId));
             DataTable choices = Db.Query(
                 "SELECT c.ChoiceId, c.QuestionId, c.ChoiceText, c.IsCorrect, c.DisplayOrder " +
                 "FROM QuestionChoices c JOIN TestQuestions tq ON tq.QuestionId = c.QuestionId " +
                 "WHERE tq.TestId = @testId ORDER BY c.QuestionId, c.DisplayOrder",
                 new SqlParameter("@testId", testId));
             return Build(questions, choices);
         }

         public MultipleChoiceQuestion GetById(int questionId)
         {
             DataTable questions = Db.Query(
                 "SELECT " + QuestionColumns + ", q.Points FROM Questions q " +
                 "JOIN Topics tp ON tp.TopicId = q.TopicId " +
                 "WHERE q.QuestionId = @id AND q.IsActive = 1",
                 new SqlParameter("@id", questionId));
             DataTable choices = Db.Query(
                 "SELECT ChoiceId, QuestionId, ChoiceText, IsCorrect, DisplayOrder " +
                 "FROM QuestionChoices WHERE QuestionId = @id ORDER BY DisplayOrder",
                 new SqlParameter("@id", questionId));
             return Build(questions, choices).FirstOrDefault();
         }

         public List<LookupItem> GetTopics()
         {
             DataTable table = Db.Query(
                 "SELECT TopicId, Name FROM Topics ORDER BY Name");
             var list = new List<LookupItem>();
             foreach (DataRow row in table.Rows)
                 list.Add(new LookupItem
                 {
                     Id = Convert.ToInt32(row["TopicId"]),
                     Name = Convert.ToString(row["Name"])
                 });
             return list;
         }

         public List<TopicRecord> GetTopics(int subjectId)
         {
             DataTable table = Db.Query(
                 "SELECT t.TopicId,t.SubjectId,t.Name,t.Description,COUNT(q.QuestionId) AS QuestionCount " +
                 "FROM Topics t LEFT JOIN Questions q ON q.TopicId=t.TopicId " +
                 "WHERE t.SubjectId=@subject GROUP BY t.TopicId,t.SubjectId,t.Name,t.Description ORDER BY t.Name",
                 new SqlParameter("@subject", subjectId));
             var list = new List<TopicRecord>();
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

         public int SaveTopic(TopicRecord topic)
         {
             if (topic.TopicId == 0)
             {
                 DataTable result = Db.Query(
                     "INSERT INTO Topics (SubjectId,Name,Description) OUTPUT INSERTED.TopicId VALUES (@subject,@name,@description)",
                     new SqlParameter("@subject", topic.SubjectId),
                     new SqlParameter("@name", topic.Name.Trim()),
                     new SqlParameter("@description", (object)topic.Description ?? DBNull.Value));
                 return Convert.ToInt32(result.Rows[0][0]);
             }
             Db.Execute(
                 "UPDATE Topics SET SubjectId=@subject,Name=@name,Description=@description WHERE TopicId=@id",
                 new SqlParameter("@subject", topic.SubjectId),
                 new SqlParameter("@name", topic.Name.Trim()),
                 new SqlParameter("@description", (object)topic.Description ?? DBNull.Value),
                 new SqlParameter("@id", topic.TopicId));
             return topic.TopicId;
         }

         public void DeleteTopic(int topicId)
         {
             DataTable references = Db.Query("SELECT COUNT(*) FROM Questions WHERE TopicId=@id", new SqlParameter("@id", topicId));
             if (Convert.ToInt32(references.Rows[0][0]) > 0)
                 throw new InvalidOperationException("This topic cannot be deleted because questions already use it.");
             Db.Execute("DELETE FROM Topics WHERE TopicId=@id", new SqlParameter("@id", topicId));
         }

         public int Save(MultipleChoiceQuestion question, int createdBy)
         {
             using (SqlConnection connection = DbConnectionFactory.Create())
             {
                 connection.Open();
                 using (SqlTransaction transaction = connection.BeginTransaction())
                 {
                     try
                     {
                         int questionId = question.QuestionId;
                         if (questionId == 0)
                         {
                             using (var command = new SqlCommand(
                                 "INSERT INTO Questions (TopicId, CreatedBy, QuestionText, QuestionType, Difficulty, CognitiveLevel, Points, ImagePath, IsActive) " +
                                 "OUTPUT INSERTED.QuestionId VALUES (@topic, @createdBy, @text, 'MultipleChoice', @difficulty, @cognitive, @points, @image, 1)",
                                 connection, transaction))
                             {
                                 AddQuestionParameters(command, question, createdBy);
                                 questionId = Convert.ToInt32(command.ExecuteScalar());
                             }
                         }
                         else
                         {
                             using (var command = new SqlCommand(
                                 "UPDATE Questions SET TopicId=@topic, QuestionText=@text, Difficulty=@difficulty, CognitiveLevel=@cognitive, Points=@points, ImagePath=@image " +
                                 "WHERE QuestionId=@id AND IsActive=1", connection, transaction))
                             {
                                 AddQuestionParameters(command, question, createdBy);
                                 command.Parameters.AddWithValue("@id", questionId);
                                 if (command.ExecuteNonQuery() != 1)
                                     throw new InvalidOperationException("The question was not found.");
                             }

                             using (var command = new SqlCommand(
                                 "DELETE FROM QuestionChoices WHERE QuestionId=@id",
                                 connection, transaction))
                             {
                                 command.Parameters.AddWithValue("@id", questionId);
                                 command.ExecuteNonQuery();
                             }
                         }

                         foreach (QuestionChoice choice in question.Choices)
                         {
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
                     catch
                     {
                         transaction.Rollback();
                         throw;
                     }
                 }
             }
         }

         public void Deactivate(int questionId)
         {
             Db.Execute(
                 "UPDATE Questions SET IsActive=0 WHERE QuestionId=@id",
                 new SqlParameter("@id", questionId));
         }

         private static void AddQuestionParameters(
             SqlCommand command,
             MultipleChoiceQuestion question,
             int createdBy)
         {
             command.Parameters.AddWithValue("@topic", question.TopicId);
             command.Parameters.AddWithValue("@createdBy", createdBy);
             command.Parameters.AddWithValue("@text", question.QuestionText);
             command.Parameters.AddWithValue("@difficulty", question.Difficulty);
             command.Parameters.AddWithValue("@cognitive", question.CognitiveLevel);
             command.Parameters.AddWithValue("@points", question.Points);
             command.Parameters.AddWithValue(
                 "@image",
                 (object)question.ImagePath ?? DBNull.Value);
         }

         private static List<MultipleChoiceQuestion> Build(DataTable questions, DataTable choices)
         {
             var list = new List<MultipleChoiceQuestion>();
             foreach (DataRow r in questions.Rows)
             {
                 var q = new MultipleChoiceQuestion
                 {
                     QuestionId = Convert.ToInt32(r["QuestionId"]),
                     TopicId = Convert.ToInt32(r["TopicId"]),
                     SubjectId = Convert.ToInt32(r["SubjectId"]),
                     TopicName = Convert.ToString(r["TopicName"]),
                     QuestionText = Convert.ToString(r["QuestionText"]),
                     Difficulty = Convert.ToString(r["Difficulty"]),
                     CognitiveLevel = Convert.ToString(r["CognitiveLevel"]),
                     Points = Convert.ToDouble(r["Points"])
                     ,ImagePath = r["ImagePath"] == DBNull.Value
                         ? null : Convert.ToString(r["ImagePath"])
                     ,CreatedBy = Convert.ToInt32(r["CreatedBy"])
                 };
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

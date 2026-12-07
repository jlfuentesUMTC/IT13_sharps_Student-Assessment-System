using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using App.DAL.Infrastructure;
using App.DAL.Interfaces;
using App.Models.Tests;

namespace App.DAL.Repositories
{
    public class QuestionRepository : IQuestionRepository
    {
        private const string QuestionColumns =
            "q.QuestionId, q.TopicId, tp.Name AS TopicName, q.QuestionText, q.Difficulty, " +
            "q.CognitiveLevel";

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

         private static List<MultipleChoiceQuestion> Build(DataTable questions, DataTable choices)
         {
             var list = new List<MultipleChoiceQuestion>();
             foreach (DataRow r in questions.Rows)
             {
                 var q = new MultipleChoiceQuestion
                 {
                     QuestionId = Convert.ToInt32(r["QuestionId"]),
                     TopicId = Convert.ToInt32(r["TopicId"]),
                     TopicName = Convert.ToString(r["TopicName"]),
                     QuestionText = Convert.ToString(r["QuestionText"]),
                     Difficulty = Convert.ToString(r["Difficulty"]),
                     CognitiveLevel = Convert.ToString(r["CognitiveLevel"]),
                     Points = Convert.ToDouble(r["Points"])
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

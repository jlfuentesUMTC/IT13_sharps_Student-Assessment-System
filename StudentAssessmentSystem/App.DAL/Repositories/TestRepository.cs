using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using App.DAL.Infrastructure;
using App.DAL.Interfaces;
using App.Models.Academic;
using App.Models.Tests;

namespace App.DAL.Repositories
{
    public class TestRepository : ITestRepository
    {
        public List<Test> GetAll()
        {
            DataTable t = Db.Query(
                "SELECT t.TestId, t.SubjectId, t.Title, t.Description, t.TestType, " +
                "t.DurationMinutes, t.PassingScore, t.Instructions, t.Status, t.UpdatedAt, " +
                "(SELECT COUNT(*) FROM TestQuestions WHERE TestId = t.TestId) AS ItemCount, " +
                "(SELECT ISNULL(SUM(Points), 0) FROM TestQuestions " +
                "WHERE TestId = t.TestId) AS TotalPoints " +
                "FROM Tests t ORDER BY t.UpdatedAt DESC");
            var list = new List<Test>();
            foreach (DataRow r in t.Rows)
            {
                list.Add(new Test
                {
                    TestId = Convert.ToInt32(r["TestId"]),
                    SubjectId = Convert.ToInt32(r["SubjectId"]),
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

         public List<Section> GetSectionsForTest(int testId)
         {
             DataTable t = Db.Query(
                 "SELECT sec.SectionId, sec.SectionName, " +
                 "(SELECT COUNT(*) FROM SectionStudents ss " +
                 "WHERE ss.SectionId = sec.SectionId) AS StudentCount " +
                 "FROM TestInstances ti JOIN Sections sec ON sec.SectionId = ti.SectionId " +
                 "WHERE ti.TestId = @testId ORDER BY sec.SectionName",
                 new SqlParameter("@testId", testId));
             var list = new List<Section>();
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
     }
}

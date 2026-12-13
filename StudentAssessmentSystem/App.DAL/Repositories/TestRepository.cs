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
                "SELECT t.TestId, t.SubjectId, t.Title, " +
                "t.Description, t.TestType, " +
                "t.DurationMinutes, t.PassingScore, " +
                "t.Instructions, t.Status, t.UpdatedAt, " +
                "(SELECT COUNT(*) FROM TestQuestions " +
                "WHERE TestId = t.TestId) AS ItemCount, " +
                "(SELECT ISNULL(SUM(Points), 0) " +
                "FROM TestQuestions " +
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
                "SELECT DISTINCT sec.SectionId, sec.SectionName, " +
                "(SELECT COUNT(*) FROM SectionStudents ss " +
                "WHERE ss.SectionId = sec.SectionId) AS StudentCount " +
                "FROM TestInstances ti " +
                "JOIN Sections sec ON sec.SectionId = ti.SectionId " +
                "WHERE ti.TestId = @testId " +
                "ORDER BY sec.SectionName",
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

        public List<AvailableTest> GetAvailableForStudent(int studentId)
        {
            return GetAvailableTests(studentId);
        }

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
    }
}

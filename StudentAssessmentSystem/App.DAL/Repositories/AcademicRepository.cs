using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using App.DAL.Infrastructure;
using App.DAL.Interfaces;
using App.Models.Academic;

namespace App.DAL.Repositories
{
    public class AcademicRepository : IAcademicRepository
    {
        public List<AcademicTerm> GetTerms()
        {
            DataTable table = Db.Query("SELECT TermId,Name,AcademicYear,StartDate,EndDate,IsCurrent FROM AcademicTerms ORDER BY StartDate DESC");
            var list = new List<AcademicTerm>();
            foreach (DataRow row in table.Rows) list.Add(new AcademicTerm
            {
                TermId = Convert.ToInt32(row["TermId"]), Name = Convert.ToString(row["Name"]),
                AcademicYear = Convert.ToString(row["AcademicYear"]), StartDate = Convert.ToDateTime(row["StartDate"]),
                EndDate = Convert.ToDateTime(row["EndDate"]), IsCurrent = Convert.ToBoolean(row["IsCurrent"])
            });
            return list;
        }

        public int SaveTerm(AcademicTerm term)
        {
            if (term.TermId == 0)
            {
                DataTable table = Db.Query("INSERT INTO AcademicTerms (Name,AcademicYear,StartDate,EndDate,IsCurrent) OUTPUT INSERTED.TermId VALUES (@name,@year,@start,@end,0)", Parameters(term));
                return Convert.ToInt32(table.Rows[0][0]);
            }
            var values = new List<SqlParameter>(Parameters(term)) { new SqlParameter("@id", term.TermId) };
            Db.Execute("UPDATE AcademicTerms SET Name=@name,AcademicYear=@year,StartDate=@start,EndDate=@end WHERE TermId=@id", values.ToArray());
            return term.TermId;
        }

        public void SetCurrentTerm(int termId)
        {
            using (SqlConnection connection = DbConnectionFactory.Create())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        new SqlCommand("UPDATE AcademicTerms SET IsCurrent=0", connection, transaction).ExecuteNonQuery();
                        using (var command = new SqlCommand("UPDATE AcademicTerms SET IsCurrent=1 WHERE TermId=@id", connection, transaction))
                        { command.Parameters.AddWithValue("@id", termId); if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("Term not found."); }
                        transaction.Commit();
                    }
                    catch { transaction.Rollback(); throw; }
                }
            }
        }

        private static SqlParameter[] Parameters(AcademicTerm term)
        {
            return new[] { new SqlParameter("@name", term.Name), new SqlParameter("@year", term.AcademicYear),
                new SqlParameter("@start", term.StartDate.Date), new SqlParameter("@end", term.EndDate.Date) };
        }

        public List<Subject> GetSubjects()
        {
            DataTable table = Db.Query(
                "SELECT SubjectId,Code,Title,Description,Units FROM Subjects ORDER BY Code");
            var list = new List<Subject>();
            foreach (DataRow row in table.Rows)
                list.Add(new Subject
                {
                    SubjectId = Convert.ToInt32(row["SubjectId"]),
                    Code = Convert.ToString(row["Code"]),
                    Title = Convert.ToString(row["Title"]),
                    Description = row["Description"] == DBNull.Value
                        ? null : Convert.ToString(row["Description"]),
                    Units = Convert.ToInt32(row["Units"])
                });
            return list;
        }

        public int SaveSubject(Subject subject)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@code", subject.Code),
                new SqlParameter("@title", subject.Title),
                new SqlParameter("@description", (object)subject.Description ?? DBNull.Value),
                new SqlParameter("@units", subject.Units)
            };

            if (subject.SubjectId == 0)
            {
                DataTable table = Db.Query(
                    "INSERT INTO Subjects (Code,Title,Description,Units) " +
                    "OUTPUT INSERTED.SubjectId VALUES (@code,@title,@description,@units)",
                    parameters);
                return Convert.ToInt32(table.Rows[0][0]);
            }

            var values = new List<SqlParameter>(parameters)
            {
                new SqlParameter("@id", subject.SubjectId)
            };
            Db.Execute(
                "UPDATE Subjects SET Code=@code,Title=@title,Description=@description,Units=@units " +
                "WHERE SubjectId=@id",
                values.ToArray());
            return subject.SubjectId;
        }

        public void DeleteSubject(int subjectId)
        {
            DataTable references = Db.Query(
                "SELECT " +
                "(SELECT COUNT(*) FROM Sections WHERE SubjectId=@id) + " +
                "(SELECT COUNT(*) FROM Topics WHERE SubjectId=@id) + " +
                "(SELECT COUNT(*) FROM Tests WHERE SubjectId=@id) AS ReferenceCount",
                new SqlParameter("@id", subjectId));
            if (Convert.ToInt32(references.Rows[0]["ReferenceCount"]) > 0)
                throw new InvalidOperationException(
                    "This subject is already used by sections, topics, or tests and cannot be deleted.");
            Db.Execute("DELETE FROM Subjects WHERE SubjectId=@id",
                new SqlParameter("@id", subjectId));
        }
    }
}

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

        public List<Section> GetSections()
        {
            DataTable table = Db.Query(
                "SELECT s.SectionId,s.SubjectId,s.TermId,s.SectionName,sub.Code + ' - ' + sub.Title AS SubjectName," +
                "term.Name + ', ' + term.AcademicYear AS TermName,u.FullName AS TeacherName," +
                "COUNT(DISTINCT ss.StudentId) AS StudentCount FROM Sections s " +
                "JOIN Subjects sub ON sub.SubjectId=s.SubjectId " +
                "JOIN AcademicTerms term ON term.TermId=s.TermId " +
                "LEFT JOIN TeacherAssignments ta ON ta.SectionId=s.SectionId " +
                "LEFT JOIN Teachers t ON t.TeacherId=ta.TeacherId " +
                "LEFT JOIN Users u ON u.UserId=t.UserId " +
                "LEFT JOIN SectionStudents ss ON ss.SectionId=s.SectionId " +
                "GROUP BY s.SectionId,s.SubjectId,s.TermId,s.SectionName,sub.Code,sub.Title,term.Name,term.AcademicYear,u.FullName " +
                "ORDER BY term.AcademicYear DESC,term.Name,s.SectionName");
            var list = new List<Section>();
            foreach (DataRow row in table.Rows)
                list.Add(new Section
                {
                    SectionId = Convert.ToInt32(row["SectionId"]),
                    SubjectId = Convert.ToInt32(row["SubjectId"]),
                    TermId = Convert.ToInt32(row["TermId"]),
                    SectionName = Convert.ToString(row["SectionName"]),
                    SubjectName = Convert.ToString(row["SubjectName"]),
                    TermName = Convert.ToString(row["TermName"]),
                    TeacherName = row["TeacherName"] == DBNull.Value ? "Unassigned" : Convert.ToString(row["TeacherName"]),
                    StudentCount = Convert.ToInt32(row["StudentCount"])
                });
            return list;
        }

        public int SaveSection(Section section)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@subject", section.SubjectId),
                new SqlParameter("@term", section.TermId),
                new SqlParameter("@name", section.SectionName)
            };
            if (section.SectionId == 0)
            {
                DataTable table = Db.Query(
                    "INSERT INTO Sections (SubjectId,TermId,SectionName) OUTPUT INSERTED.SectionId " +
                    "VALUES (@subject,@term,@name)", parameters);
                return Convert.ToInt32(table.Rows[0][0]);
            }
            var values = new List<SqlParameter>(parameters) { new SqlParameter("@id", section.SectionId) };
            Db.Execute("UPDATE Sections SET SubjectId=@subject,TermId=@term,SectionName=@name WHERE SectionId=@id", values.ToArray());
            return section.SectionId;
        }

        public void DeleteSection(int sectionId)
        {
            DataTable references = Db.Query(
                "SELECT (SELECT COUNT(*) FROM SectionStudents WHERE SectionId=@id) + " +
                "(SELECT COUNT(*) FROM TeacherAssignments WHERE SectionId=@id) + " +
                "(SELECT COUNT(*) FROM TestInstances WHERE SectionId=@id) AS ReferenceCount",
                new SqlParameter("@id", sectionId));
            if (Convert.ToInt32(references.Rows[0]["ReferenceCount"]) > 0)
                throw new InvalidOperationException(
                    "This section has students, a teacher, or assigned tests and cannot be deleted.");
            Db.Execute("DELETE FROM Sections WHERE SectionId=@id", new SqlParameter("@id", sectionId));
        }
    }
}

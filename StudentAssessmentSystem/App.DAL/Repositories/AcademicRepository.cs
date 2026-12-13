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

        public List<StudentRecord> GetStudents()
        {
            DataTable table = Db.Query(
                "SELECT st.StudentId,st.UserId,st.StudentNumber,st.LastName,st.FirstName,st.MiddleName," +
                "st.Email,st.ContactNo,st.Address,u.Username,u.FullName," +
                "STUFF((SELECT ', ' + sec.SectionName FROM SectionStudents ss " +
                "JOIN Sections sec ON sec.SectionId=ss.SectionId WHERE ss.StudentId=st.StudentId " +
                "ORDER BY sec.SectionName FOR XML PATH('')),1,2,'') AS SectionName " +
                "FROM Students st JOIN Users u ON u.UserId=st.UserId ORDER BY st.LastName,st.FirstName");
            return ToStudents(table);
        }

        public List<LookupItem> GetAvailableStudentUsers(int? studentId)
        {
            DataTable table = Db.Query(
                "SELECT u.UserId,u.Username + ' - ' + u.FullName AS Name FROM Users u " +
                "LEFT JOIN Students st ON st.UserId=u.UserId " +
                "WHERE u.Role='Student' AND u.IsActive=1 AND (st.StudentId IS NULL OR st.StudentId=@student) " +
                "ORDER BY u.FullName",
                new SqlParameter("@student", (object)studentId ?? DBNull.Value));
            var list = new List<LookupItem>();
            foreach (DataRow row in table.Rows)
                list.Add(new LookupItem { Id = Convert.ToInt32(row["UserId"]), Name = Convert.ToString(row["Name"]) });
            return list;
        }

        public int SaveStudent(StudentRecord student)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@user", student.UserId), new SqlParameter("@number", student.StudentNumber),
                new SqlParameter("@last", student.LastName), new SqlParameter("@first", student.FirstName),
                new SqlParameter("@middle", (object)student.MiddleName ?? DBNull.Value),
                new SqlParameter("@email", (object)student.Email ?? DBNull.Value),
                new SqlParameter("@contact", (object)student.ContactNo ?? DBNull.Value),
                new SqlParameter("@address", (object)student.Address ?? DBNull.Value)
            };
            if (student.StudentId == 0)
            {
                DataTable table = Db.Query(
                    "INSERT INTO Students (UserId,StudentNumber,LastName,FirstName,MiddleName,Email,ContactNo,Address) " +
                    "OUTPUT INSERTED.StudentId VALUES (@user,@number,@last,@first,@middle,@email,@contact,@address)", parameters);
                return Convert.ToInt32(table.Rows[0][0]);
            }
            var values = new List<SqlParameter>(parameters) { new SqlParameter("@id", student.StudentId) };
            Db.Execute("UPDATE Students SET UserId=@user,StudentNumber=@number,LastName=@last,FirstName=@first," +
                "MiddleName=@middle,Email=@email,ContactNo=@contact,Address=@address WHERE StudentId=@id", values.ToArray());
            return student.StudentId;
        }

        public List<StudentRecord> GetEnrolledStudents(int sectionId)
        {
            DataTable table = Db.Query(StudentSelect +
                "JOIN SectionStudents selected ON selected.StudentId=st.StudentId " +
                "WHERE selected.SectionId=@section ORDER BY st.LastName,st.FirstName",
                new SqlParameter("@section", sectionId));
            return ToStudents(table);
        }

        public List<StudentRecord> GetAvailableStudents(int sectionId)
        {
            DataTable table = Db.Query(StudentSelect +
                "WHERE NOT EXISTS (SELECT 1 FROM SectionStudents selected " +
                "WHERE selected.StudentId=st.StudentId AND selected.SectionId=@section) " +
                "ORDER BY st.LastName,st.FirstName",
                new SqlParameter("@section", sectionId));
            return ToStudents(table);
        }

        public void EnrollStudent(int sectionId, int studentId)
        {
            Db.Execute("IF NOT EXISTS (SELECT 1 FROM SectionStudents WHERE SectionId=@section AND StudentId=@student) " +
                "INSERT INTO SectionStudents (SectionId,StudentId) VALUES (@section,@student)",
                new SqlParameter("@section", sectionId), new SqlParameter("@student", studentId));
        }

        public void UnenrollStudent(int sectionId, int studentId)
        {
            Db.Execute("DELETE FROM SectionStudents WHERE SectionId=@section AND StudentId=@student",
                new SqlParameter("@section", sectionId), new SqlParameter("@student", studentId));
        }

        private const string StudentSelect =
            "SELECT st.StudentId,st.UserId,st.StudentNumber,st.LastName,st.FirstName,st.MiddleName," +
            "st.Email,st.ContactNo,st.Address,u.Username,u.FullName,NULL AS SectionName " +
            "FROM Students st JOIN Users u ON u.UserId=st.UserId ";

        private static List<StudentRecord> ToStudents(DataTable table)
        {
            var list = new List<StudentRecord>();
            foreach (DataRow row in table.Rows)
                list.Add(new StudentRecord
                {
                    StudentId = Convert.ToInt32(row["StudentId"]), UserId = Convert.ToInt32(row["UserId"]),
                    StudentNumber = Convert.ToString(row["StudentNumber"]), LastName = Convert.ToString(row["LastName"]),
                    FirstName = Convert.ToString(row["FirstName"]), MiddleName = row["MiddleName"] == DBNull.Value ? null : Convert.ToString(row["MiddleName"]),
                    Email = row["Email"] == DBNull.Value ? null : Convert.ToString(row["Email"]),
                    ContactNo = row["ContactNo"] == DBNull.Value ? null : Convert.ToString(row["ContactNo"]),
                    Address = row["Address"] == DBNull.Value ? null : Convert.ToString(row["Address"]),
                    Username = Convert.ToString(row["Username"]), FullName = Convert.ToString(row["FullName"]),
                    SectionName = row["SectionName"] == DBNull.Value ? null : Convert.ToString(row["SectionName"])
                });
            return list;
        }

        public List<TeacherRecord> GetTeachers()
        {
            DataTable table = Db.Query(
                "SELECT t.TeacherId,t.UserId,u.FullName,u.Username,t.EmployeeNo,t.Department,t.Email,t.ContactNo," +
                "COUNT(ta.SectionId) AS AssignedSections FROM Teachers t JOIN Users u ON u.UserId=t.UserId " +
                "LEFT JOIN TeacherAssignments ta ON ta.TeacherId=t.TeacherId " +
                "GROUP BY t.TeacherId,t.UserId,u.FullName,u.Username,t.EmployeeNo,t.Department,t.Email,t.ContactNo " +
                "ORDER BY u.FullName");
            var list = new List<TeacherRecord>();
            foreach (DataRow row in table.Rows)
                list.Add(new TeacherRecord
                {
                    TeacherId = Convert.ToInt32(row["TeacherId"]), UserId = Convert.ToInt32(row["UserId"]),
                    FullName = Convert.ToString(row["FullName"]), Username = Convert.ToString(row["Username"]),
                    EmployeeNo = row["EmployeeNo"] == DBNull.Value ? null : Convert.ToString(row["EmployeeNo"]),
                    Department = row["Department"] == DBNull.Value ? null : Convert.ToString(row["Department"]),
                    Email = row["Email"] == DBNull.Value ? null : Convert.ToString(row["Email"]),
                    ContactNo = row["ContactNo"] == DBNull.Value ? null : Convert.ToString(row["ContactNo"]),
                    AssignedSections = Convert.ToInt32(row["AssignedSections"])
                });
            return list;
        }

        public List<LookupItem> GetAvailableTeacherUsers(int? teacherId)
        {
            DataTable table = Db.Query(
                "SELECT u.UserId,u.Username + ' - ' + u.FullName AS Name FROM Users u " +
                "LEFT JOIN Teachers t ON t.UserId=u.UserId " +
                "WHERE u.Role='Teacher' AND u.IsActive=1 AND (t.TeacherId IS NULL OR t.TeacherId=@teacher) ORDER BY u.FullName",
                new SqlParameter("@teacher", (object)teacherId ?? DBNull.Value));
            var list = new List<LookupItem>();
            foreach (DataRow row in table.Rows) list.Add(new LookupItem
            { Id = Convert.ToInt32(row["UserId"]), Name = Convert.ToString(row["Name"]) });
            return list;
        }

        public int SaveTeacher(TeacherRecord teacher)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@user", teacher.UserId),
                new SqlParameter("@employee", (object)teacher.EmployeeNo ?? DBNull.Value),
                new SqlParameter("@department", (object)teacher.Department ?? DBNull.Value),
                new SqlParameter("@email", (object)teacher.Email ?? DBNull.Value),
                new SqlParameter("@contact", (object)teacher.ContactNo ?? DBNull.Value)
            };
            if (teacher.TeacherId == 0)
            {
                DataTable table = Db.Query(
                    "INSERT INTO Teachers (UserId,EmployeeNo,Department,Email,ContactNo) OUTPUT INSERTED.TeacherId " +
                    "VALUES (@user,@employee,@department,@email,@contact)", parameters);
                return Convert.ToInt32(table.Rows[0][0]);
            }
            var values = new List<SqlParameter>(parameters) { new SqlParameter("@id", teacher.TeacherId) };
            Db.Execute("UPDATE Teachers SET UserId=@user,EmployeeNo=@employee,Department=@department,Email=@email,ContactNo=@contact " +
                "WHERE TeacherId=@id", values.ToArray());
            return teacher.TeacherId;
        }

        public void AssignTeacher(int sectionId, int teacherId)
        {
            Db.Execute("DELETE FROM TeacherAssignments WHERE SectionId=@section; " +
                "INSERT INTO TeacherAssignments (SectionId,TeacherId) VALUES (@section,@teacher)",
                new SqlParameter("@section", sectionId), new SqlParameter("@teacher", teacherId));
        }

        public void UnassignTeacher(int sectionId)
        {
            Db.Execute("DELETE FROM TeacherAssignments WHERE SectionId=@section",
                new SqlParameter("@section", sectionId));
        }
    }
}

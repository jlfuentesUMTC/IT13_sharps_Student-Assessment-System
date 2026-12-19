using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using App.DAL.Infrastructure;
using App.DAL.Interfaces;
using App.Models.Academic;

namespace App.DAL.Repositories
{
    // Read and save academic data.
    public class AcademicRepository : IAcademicRepository
    {
        private readonly Func<int?> teacherUserId;

        public AcademicRepository(Func<int?> teacherUserId = null)
        {
            this.teacherUserId = teacherUserId ?? (() => null);
        }

        private SqlParameter TeacherParameter()
        {
            return TeacherScopeSql.Parameter(teacherUserId());
        }

        // Get terms.
        public List<AcademicTerm> GetTerms()
        {
            DataTable table = Db.Query("SELECT TermId,Name,AcademicYear,StartDate,EndDate,IsCurrent FROM AcademicTerms ORDER BY StartDate DESC");
            var list = new List<AcademicTerm>();
            // Process each row.
            foreach (DataRow row in table.Rows)
                list.Add(new AcademicTerm
                {
                    TermId = Convert.ToInt32(row["TermId"]), Name = Convert.ToString(row["Name"]),
                    AcademicYear = Convert.ToString(row["AcademicYear"]), StartDate = Convert.ToDateTime(row["StartDate"]),
                    EndDate = Convert.ToDateTime(row["EndDate"]), IsCurrent = Convert.ToBoolean(row["IsCurrent"])
                });
            return list;
        }

        // Save term.
        public int SaveTerm(AcademicTerm term)
        {
            // Handle a missing term.
            if (term == null)
                throw new ArgumentNullException("term");
            // Protect direct repository callers as well; never accept a typed
            // academic year or a date range spanning two academic years.
            term.AcademicYear = AcademicTerm.AcademicYearFor(term.StartDate, term.EndDate);
            if (term.TermId == 0)
            {
                DataTable table = Db.Query("INSERT INTO AcademicTerms (Name,AcademicYear,StartDate,EndDate,IsCurrent) OUTPUT INSERTED.TermId VALUES (@name,@year,@start,@end,0)", Parameters(term));
                return Convert.ToInt32(table.Rows[0][0]);
            }
            var values = new List<SqlParameter>(Parameters(term)) { new SqlParameter("@id", term.TermId) };
            Db.Execute("UPDATE AcademicTerms SET Name=@name,AcademicYear=@year,StartDate=@start,EndDate=@end WHERE TermId=@id", values.ToArray());
            return term.TermId;
        }

        // Set current term.
        public void SetCurrentTerm(int termId)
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
                        new SqlCommand("UPDATE AcademicTerms SET IsCurrent=0", connection, transaction).ExecuteNonQuery();
                        // Prepare the database command.
                        using (var command = new SqlCommand("UPDATE AcademicTerms SET IsCurrent=1 WHERE TermId=@id", connection, transaction))
                        {
                            command.Parameters.AddWithValue("@id", termId);
                            if (command.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("Term not found.");
                        }
                        transaction.Commit();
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

        // Handle parameters.
        private static SqlParameter[] Parameters(AcademicTerm term)
        {
            return new[] { new SqlParameter("@name", term.Name), new SqlParameter("@year", term.AcademicYear),
                new SqlParameter("@start", term.StartDate.Date), new SqlParameter("@end", term.EndDate.Date) };
        }

        // Get subjects.
        public List<Subject> GetSubjects()
        {
            DataTable table = Db.Query(
                "SELECT SubjectId,Code,Title,Description,Units FROM Subjects s WHERE " +
                TeacherScopeSql.Subject("s.SubjectId") + " ORDER BY Code", TeacherParameter());
            var list = new List<Subject>();
            // Process each row.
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

        // Save subject.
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

        // Delete subject.
        public void DeleteSubject(int subjectId)
        {
            DataTable references = Db.Query(
                "SELECT " +
                "(SELECT COUNT(*) FROM Sections WHERE SubjectId=@id) + " +
                "(SELECT COUNT(*) FROM Topics WHERE SubjectId=@id) + " +
                "(SELECT COUNT(*) FROM Tests WHERE SubjectId=@id) + (SELECT COUNT(*) FROM Questions WHERE SubjectId=@id) AS ReferenceCount",
                new SqlParameter("@id", subjectId));
            if (Convert.ToInt32(references.Rows[0]["ReferenceCount"]) > 0)
                throw new InvalidOperationException(
                "This subject is already used by sections, topics, questions, or tests and cannot be deleted.");
            Db.Execute("DELETE FROM Subjects WHERE SubjectId=@id",
                new SqlParameter("@id", subjectId));
        }

        // Get sections.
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
                "WHERE " + TeacherScopeSql.Section("s.SectionId") + " " +
                "GROUP BY s.SectionId,s.SubjectId,s.TermId,s.SectionName,sub.Code,sub.Title,term.Name,term.AcademicYear,u.FullName " +
                "ORDER BY term.AcademicYear DESC,term.Name,s.SectionName", TeacherParameter());
            var list = new List<Section>();
            // Process each row.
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

        // Save section.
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
                // Check the selected term again in the same insert statement.
                DataTable table = Db.Query(
                    "INSERT INTO Sections (SubjectId,TermId,SectionName) OUTPUT INSERTED.SectionId " +
                    "SELECT @subject,TermId,@name FROM AcademicTerms WITH (UPDLOCK,HOLDLOCK) " +
                    "WHERE TermId=@term AND IsCurrent=1", parameters);
                if (table.Rows.Count != 1)
                    throw new InvalidOperationException("The academic term has changed. Reopen Add Section and try again.");
                return Convert.ToInt32(table.Rows[0][0]);
            }
            var values = new List<SqlParameter>(parameters) { new SqlParameter("@id", section.SectionId) };
            Db.Execute("UPDATE Sections SET SubjectId=@subject,TermId=@term,SectionName=@name WHERE SectionId=@id", values.ToArray());
            return section.SectionId;
        }

        // Delete section.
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

        // Get students.
        public List<StudentRecord> GetStudents()
        {
            DataTable table = Db.Query(
                "SELECT st.StudentId,st.UserId,st.StudentNumber,st.LastName,st.FirstName,st.MiddleName,st.MiddleInitial," +
                "st.Email,st.ContactNo,st.Address,u.Username,u.FullName," +
                "STUFF((SELECT ', ' + sec.SectionName FROM SectionStudents ss " +
                "JOIN Sections sec ON sec.SectionId=ss.SectionId WHERE ss.StudentId=st.StudentId " +
                "ORDER BY sec.SectionName FOR XML PATH('')),1,2,'') AS SectionName " +
                "FROM Students st JOIN Users u ON u.UserId=st.UserId " +
                "WHERE u.Role='Student' AND u.IsActive=1 ORDER BY st.LastName,st.FirstName");
            return ToStudents(table);
        }

        // Get available student users.
        public List<LookupItem> GetAvailableStudentUsers(int? studentId)
        {
            DataTable table = Db.Query(
                "SELECT u.UserId,u.Username,u.Username + ' - ' + u.FullName AS Name FROM Users u " +
                "LEFT JOIN Students st ON st.UserId=u.UserId " +
                "WHERE u.Role='Student' AND u.IsActive=1 AND (st.StudentId IS NULL OR st.StudentId=@student) " +
                "ORDER BY u.FullName",
                new SqlParameter("@student", (object)studentId ?? DBNull.Value));
            var list = new List<LookupItem>();
            // Process each row.
            foreach (DataRow row in table.Rows)
                list.Add(new LookupItem { Id = Convert.ToInt32(row["UserId"]), Name = Convert.ToString(row["Name"]),
                    AccountUsername = Convert.ToString(row["Username"]) });
            return list;
        }

        // Save student.
        public int SaveStudent(StudentRecord student)
        {
            var parameters = new[]
            {
                new SqlParameter("@id", student.StudentId), new SqlParameter("@user", student.UserId),
                new SqlParameter("@last", student.LastName), new SqlParameter("@first", student.FirstName),
                new SqlParameter("@initial", string.IsNullOrEmpty(student.MiddleInitial) ? (object)DBNull.Value : student.MiddleInitial),
                new SqlParameter("@name", student.FullName),
                new SqlParameter("@email", (object)student.Email ?? DBNull.Value),
                new SqlParameter("@contact", (object)student.ContactNo ?? DBNull.Value),
                new SqlParameter("@address", (object)student.Address ?? DBNull.Value)
            };
            // Reserve or allocate on SQL Server under a transaction-owned lock.
            // Existing identifiers are immutable and the original UNIQUE constraint stays in place.
            DataTable result = Db.Query(
                "SET XACT_ABORT ON; SET NOCOUNT ON; BEGIN TRANSACTION; " +
                UserRepository.StudentNumberLockSql +
                "IF NOT EXISTS (SELECT 1 FROM Users WITH (UPDLOCK,HOLDLOCK) WHERE UserId=@user AND Role='Student' AND IsActive=1) " +
                "THROW 50012, 'Select an active Student account.', 1; " +
                "DECLARE @savedId int=@id, @number nvarchar(20), @account nvarchar(50), @reserved bit=0; " +
                "SELECT @account=Username FROM Users WHERE UserId=@user; " +
                // Accept both the new five-digit format and the earlier ten-digit format.
                // This preserves any long IDs already reserved before the update.
                "IF LEN(@account) IN (10,15) AND SUBSTRING(@account,5,1)='-' " +
                "AND LEFT(@account,4) COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%' " +
                "AND SUBSTRING(@account,6,50) COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%' SET @reserved=1; " +
                "IF @id=0 BEGIN " +
                "IF @reserved=1 BEGIN SET @number=@account; " +
                "IF EXISTS (SELECT 1 FROM Students WHERE StudentNumber=@number) THROW 50014, 'This student ID is already linked.', 1; END " +
                "ELSE BEGIN " +
                UserRepository.StudentNumberAllocationSql +
                "SET @number=@allocatedStudentNumber; END; " +
                "INSERT INTO Students (UserId,StudentNumber,LastName,FirstName,MiddleInitial,Email,ContactNo,Address) " +
                "VALUES (@user,@number,@last,@first,@initial,@email,@contact,@address); SET @savedId=CONVERT(int,SCOPE_IDENTITY()); END " +
                "ELSE BEGIN " +
                "IF @reserved=1 AND EXISTS (SELECT 1 FROM Students WHERE StudentId=@id AND UserId<>@user AND StudentNumber<>@account) " +
                "THROW 50015, 'The selected account has a different reserved student ID. Keep the original linked account.', 1; " +
                "UPDATE Students SET UserId=@user,LastName=@last,FirstName=@first,MiddleInitial=@initial,Email=@email,ContactNo=@contact,Address=@address WHERE StudentId=@id; " +
                "IF @@ROWCOUNT<>1 THROW 50013, 'Student not found.', 1; END; " +
                "UPDATE Users SET FirstName=@first,LastName=@last,MiddleInitial=@initial,FullName=@name WHERE UserId=@user; " +
                "SELECT @number=StudentNumber FROM Students WHERE StudentId=@savedId; COMMIT TRANSACTION; " +
                "SELECT @savedId AS StudentId,@number AS StudentNumber;", parameters);
            student.StudentId = Convert.ToInt32(result.Rows[0]["StudentId"]);
            student.StudentNumber = Convert.ToString(result.Rows[0]["StudentNumber"]);
            return student.StudentId;
        }

        // Get enrolled students.
        public List<StudentRecord> GetEnrolledStudents(int sectionId)
        {
            DataTable table = Db.Query(StudentSelect +
                "JOIN SectionStudents selected ON selected.StudentId=st.StudentId " +
                "WHERE selected.SectionId=@section ORDER BY st.LastName,st.FirstName",
                new SqlParameter("@section", sectionId));
            return ToStudents(table);
        }

        // Get available students.
        public List<StudentRecord> GetAvailableStudents(int sectionId)
        {
            DataTable table = Db.Query(StudentSelect +
                "WHERE NOT EXISTS (SELECT 1 FROM SectionStudents selected " +
                "WHERE selected.StudentId=st.StudentId AND selected.SectionId=@section) " +
                "ORDER BY st.LastName,st.FirstName",
                new SqlParameter("@section", sectionId));
            return ToStudents(table);
        }

        // Enroll student.
        public void EnrollStudent(int sectionId, int studentId)
        {
            Db.Execute("IF NOT EXISTS (SELECT 1 FROM SectionStudents WHERE SectionId=@section AND StudentId=@student) " +
                "INSERT INTO SectionStudents (SectionId,StudentId) VALUES (@section,@student)",
                new SqlParameter("@section", sectionId), new SqlParameter("@student", studentId));
        }

        // Remove student.
        public void UnenrollStudent(int sectionId, int studentId)
        {
            Db.Execute("DELETE FROM SectionStudents WHERE SectionId=@section AND StudentId=@student",
                new SqlParameter("@section", sectionId), new SqlParameter("@student", studentId));
        }

        private const string StudentSelect =
            "SELECT st.StudentId,st.UserId,st.StudentNumber,st.LastName,st.FirstName,st.MiddleName,st.MiddleInitial," +
            "st.Email,st.ContactNo,st.Address,u.Username,u.FullName,NULL AS SectionName " +
            "FROM Students st JOIN Users u ON u.UserId=st.UserId ";

        // Handle to students.
        private static List<StudentRecord> ToStudents(DataTable table)
        {
            var list = new List<StudentRecord>();
            // Process each row.
            foreach (DataRow row in table.Rows)
                list.Add(new StudentRecord
                {
                    StudentId = Convert.ToInt32(row["StudentId"]), UserId = Convert.ToInt32(row["UserId"]),
                    StudentNumber = Convert.ToString(row["StudentNumber"]), LastName = Convert.ToString(row["LastName"]),
                    FirstName = Convert.ToString(row["FirstName"]), MiddleName = row["MiddleName"] == DBNull.Value ? null : Convert.ToString(row["MiddleName"]),
                    MiddleInitial = Convert.ToString(row["MiddleInitial"]),
                    Email = row["Email"] == DBNull.Value ? null : Convert.ToString(row["Email"]),
                    ContactNo = row["ContactNo"] == DBNull.Value ? null : Convert.ToString(row["ContactNo"]),
                    Address = row["Address"] == DBNull.Value ? null : Convert.ToString(row["Address"]),
                    Username = Convert.ToString(row["Username"]), FullName = Convert.ToString(row["FullName"]),
                    SectionName = row["SectionName"] == DBNull.Value ? null : Convert.ToString(row["SectionName"])
                });
            return list;
        }

        // Get teachers.
        public List<TeacherRecord> GetTeachers()
        {
            DataTable table = Db.Query(
                "SELECT t.TeacherId,t.UserId,u.FullName,u.Username,t.EmployeeNo,t.Department,t.Email,t.ContactNo," +
                "COUNT(ta.SectionId) AS AssignedSections FROM Teachers t JOIN Users u ON u.UserId=t.UserId " +
                "LEFT JOIN TeacherAssignments ta ON ta.TeacherId=t.TeacherId " +
                "GROUP BY t.TeacherId,t.UserId,u.FullName,u.Username,t.EmployeeNo,t.Department,t.Email,t.ContactNo " +
                "ORDER BY u.FullName");
            var list = new List<TeacherRecord>();
            // Process each row.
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

        // Get available teacher users.
        public List<LookupItem> GetAvailableTeacherUsers(int? teacherId)
        {
            DataTable table = Db.Query(
                "SELECT u.UserId,u.Username + ' - ' + u.FullName AS Name FROM Users u " +
                "LEFT JOIN Teachers t ON t.UserId=u.UserId " +
                "WHERE u.Role='Teacher' AND u.IsActive=1 AND (t.TeacherId IS NULL OR t.TeacherId=@teacher) ORDER BY u.FullName",
                new SqlParameter("@teacher", (object)teacherId ?? DBNull.Value));
            var list = new List<LookupItem>();
            // Process each row.
            foreach (DataRow row in table.Rows)
                list.Add(new LookupItem
                { Id = Convert.ToInt32(row["UserId"]), Name = Convert.ToString(row["Name"]) });
            return list;
        }

        // Save teacher.
        public int SaveTeacher(TeacherRecord teacher)
        {
            // Handle a missing teacher.
            if (teacher == null)
                throw new ArgumentNullException("teacher");
            // Employee numbers are database-assigned; ignore any value supplied
            // by an editor. Old nonempty employee numbers remain immutable.
            SqlParameter[] parameters =
            {
                new SqlParameter("@id", teacher.TeacherId),
                new SqlParameter("@user", teacher.UserId),
                new SqlParameter("@department", (object)teacher.Department ?? DBNull.Value),
                new SqlParameter("@email", (object)teacher.Email ?? DBNull.Value),
                new SqlParameter("@contact", (object)teacher.ContactNo ?? DBNull.Value)
            };
            DataTable result = Db.Query(
                "SET XACT_ABORT ON; SET NOCOUNT ON; BEGIN TRANSACTION; " +
                "DECLARE @employeeLock int; " +
                "EXEC @employeeLock=sys.sp_getapplock @Resource=N'IT13.EmployeeNumberAllocation', " +
                "@LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=10000; " +
                "IF @employeeLock<0 THROW 50020, 'Unable to allocate an employee number. Please try again.', 1; " +
                "IF NOT EXISTS (SELECT 1 FROM dbo.Users WITH (UPDLOCK,HOLDLOCK) WHERE UserId=@user AND Role='Teacher' AND IsActive=1) " +
                "THROW 50021, 'Select an active Teacher account.', 1; " +
                "DECLARE @employee nvarchar(20), @employeePrefix nvarchar(9), @employeePattern nvarchar(50), @serial int; " +
                "IF @id<>0 BEGIN " +
                "SELECT @employee=EmployeeNo FROM dbo.Teachers WITH (UPDLOCK,HOLDLOCK) WHERE TeacherId=@id; " +
                "IF @@ROWCOUNT<>1 THROW 50022, 'Teacher not found.', 1; END; " +
                "IF NULLIF(LTRIM(RTRIM(@employee)),N'') IS NULL BEGIN " +
                "SET @employeePrefix=CONCAT(N'EMP-',YEAR(DATEADD(HOUR,8,SYSUTCDATETIME())),N'-'); " +
                "SET @employeePattern=@employeePrefix+N'[0-9][0-9][0-9]'; " +
                "SELECT @serial=COALESCE(MAX(TRY_CONVERT(int,RIGHT(LTRIM(RTRIM(EmployeeNo)),3))),0)+1 " +
                "FROM dbo.Teachers WITH (UPDLOCK,HOLDLOCK) " +
                "WHERE LEN(LTRIM(RTRIM(EmployeeNo)))=12 AND UPPER(LTRIM(RTRIM(EmployeeNo))) COLLATE Latin1_General_100_BIN2 LIKE @employeePattern; " +
                "IF @serial>999 THROW 50023, 'No more three-digit employee numbers available for this year.', 1; " +
                "SET @employee=CONCAT(@employeePrefix,RIGHT(N'000'+CONVERT(nvarchar(3),@serial),3)); END; " +
                "IF @id=0 BEGIN " +
                "INSERT INTO dbo.Teachers (UserId,EmployeeNo,Department,Email,ContactNo) " +
                "VALUES (@user,@employee,@department,@email,@contact); SET @id=CONVERT(int,SCOPE_IDENTITY()); END " +
                "ELSE UPDATE dbo.Teachers SET UserId=@user,EmployeeNo=@employee,Department=@department,Email=@email,ContactNo=@contact " +
                "WHERE TeacherId=@id; " +
                "COMMIT TRANSACTION; SELECT @id AS TeacherId,@employee AS EmployeeNo;", parameters);
            teacher.TeacherId = Convert.ToInt32(result.Rows[0]["TeacherId"]);
            teacher.EmployeeNo = Convert.ToString(result.Rows[0]["EmployeeNo"]);
            return teacher.TeacherId;
        }

        // Assign teacher.
        public void AssignTeacher(int sectionId, int teacherId)
        {
            if (teacherUserId().HasValue)
                throw new InvalidOperationException("Only administrators may change teacher assignments.");

            // Serialize concurrent admin changes for the same section.
            // An invalid teacher must never remove the existing assignment.
            Db.Execute("SET XACT_ABORT ON; BEGIN TRY BEGIN TRANSACTION; " +
                "IF NOT EXISTS(SELECT 1 FROM Sections WITH (UPDLOCK,HOLDLOCK) WHERE SectionId=@section) " +
                "THROW 50001, 'Section not found.', 1; " +
                "IF NOT EXISTS(SELECT 1 FROM Teachers t JOIN Users u ON u.UserId=t.UserId " +
                "WHERE t.TeacherId=@teacher AND u.Role='Teacher' AND u.IsActive=1) " +
                "THROW 50002, 'Select an active linked teacher account.', 1; " +
                "UPDATE TeacherAssignments SET TeacherId=@teacher WHERE SectionId=@section; " +
                "IF @@ROWCOUNT=0 INSERT INTO TeacherAssignments (SectionId,TeacherId) VALUES (@section,@teacher); " +
                "COMMIT TRANSACTION; END TRY BEGIN CATCH IF @@TRANCOUNT>0 ROLLBACK TRANSACTION; THROW; END CATCH;",
                new SqlParameter("@section", sectionId), new SqlParameter("@teacher", teacherId));
        }

        // Unassign teacher.
        public void UnassignTeacher(int sectionId)
        {
            if (teacherUserId().HasValue)
                throw new InvalidOperationException("Only administrators may change teacher assignments.");
            Db.Execute("SET XACT_ABORT ON; BEGIN TRY BEGIN TRANSACTION; " +
                "IF NOT EXISTS(SELECT 1 FROM Sections WITH (UPDLOCK,HOLDLOCK) WHERE SectionId=@section) " +
                "THROW 50001, 'Section not found.', 1; " +
                "DELETE FROM TeacherAssignments WHERE SectionId=@section; " +
                "COMMIT TRANSACTION; END TRY BEGIN CATCH IF @@TRANCOUNT>0 ROLLBACK TRANSACTION; THROW; END CATCH;",
                new SqlParameter("@section", sectionId));
        }
    }
}

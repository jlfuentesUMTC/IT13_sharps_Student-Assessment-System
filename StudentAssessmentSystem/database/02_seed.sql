-- Student Assessment System
-- 02_seed.sql: fresh database only. Do not run against existing cloud data.

USE AssessmentDB;
GO

SET XACT_ABORT ON;
IF EXISTS (SELECT 1 FROM Users) OR EXISTS (SELECT 1 FROM GradingScales) OR EXISTS (SELECT 1 FROM Subjects)
    THROW 50001, 'Seed requires an empty database. Do not reset existing data without a backup.', 1;
BEGIN TRANSACTION;

DECLARE @AdminHash   NVARCHAR(100) = '$2a$11$.BN2rQ93zz9DR0DTwYLG.e5uz5Qek0FaP8hK2dX8pfzTyT95k5/Cy';
DECLARE @TeacherHash NVARCHAR(100) = '$2a$11$LfJMoYb9T7AVEclAAICequKhQ.m9jlxQzBVF7NDhkpQEZ9b2Tty0.';
DECLARE @StudentHash NVARCHAR(100) = '$2a$11$Lwidak0tDhLAFU/CC6zQWOTLUl7KpjC41xufgbhhnWPX6XqgWGl2a';

-- ===== settings, grading scale =====
INSERT INTO GradingScales (Letter, MinPercent, MaxPercent) VALUES
('A', 90, 100), ('B', 85, 89.99), ('C', 80, 84.99), ('D', 75, 79.99), ('F', 0, 74.99);
INSERT INTO SystemSettings (SettingKey, SettingValue) VALUES
('PassingScore', '75'), ('UpperLowerFraction', '0.27'), ('MinResponses', '30');

-- ===== term, subjects, topics =====
INSERT INTO AcademicTerms (Name, AcademicYear, StartDate, EndDate, IsCurrent) VALUES
('1st Semester', 'AY 2026-2027', '2026-08-11', '2026-12-19', 1),
('2nd Semester', 'AY 2026-2027', '2027-01-11', '2027-05-22', 0),
('Summer Term', 'AY 2025-2026', '2026-06-01', '2026-07-24', 0);

INSERT INTO Subjects (Code, Title, Description, Units) VALUES
('IT 13', 'Computer Programming 2 (C#)', 'Control structures, loops, methods, arrays, OOP basics.', 3),
('IT 11', 'Computer Programming 1', 'Structured programming fundamentals and problem solving.', 3),
('IT 12', 'Data Structures and Algorithms', 'Linear and non-linear structures, sorting, searching.', 3);

INSERT INTO Topics (SubjectId, Name, Description)
SELECT s.SubjectId, t.Name, t.Descr
FROM Subjects s
CROSS JOIN (VALUES
    ('Variables and Data Types', 'Primitive types, constants, type casting, string formatting'),
    ('Control Structures', 'if-else, nested if, switch statements'),
    ('Loops', 'for, while, do-while, break, continue'),
    ('Methods', 'Signatures, return values, parameters, overloading'),
    ('Arrays', 'Single and multidimensional arrays, traversal, sorting'),
    ('OOP Basics', 'Classes, objects, properties, constructors, encapsulation')
) AS t(Name, Descr)
WHERE s.Code = 'IT 13';

-- ===== staff accounts =====
INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES
('carlo.reyes',    @AdminHash,   'Carlo Reyes', 'Admin'),
('andrea.santos', @TeacherHash, 'Ms. Andrea Santos', 'Teacher'),
('paolo.bautista', @TeacherHash, 'Engr. Paolo Bautista', 'Teacher');

INSERT INTO Teachers (UserId, Department)
SELECT UserId, 'IT Department' FROM Users WHERE Role = 'Teacher';

-- ===== 60 students =====
SELECT i,
    CHOOSE((i - 1) % 12 + 1, 'Kevin', 'Clarisse', 'Joshua', 'Miguel', 'Patricia', 'Daniel',
           'Samantha', 'Rafael', 'Denise', 'Marco', 'Bea', 'Ryan') AS FirstName,
    CHOOSE((i * 7) % 15 + 1, 'Alcantara', 'Bautista', 'Castillo', 'Delos Reyes', 'Torres',
           'Mendoza', 'Aquino', 'Abad', 'Navarro', 'Ramos', 'Villanueva', 'Lim', 'Ocampo',
           'Evangelista', 'Del Rosario') AS LastName
INTO #Pool
FROM (SELECT TOP (60) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS i
      FROM sys.all_objects) AS n;

INSERT INTO Users (Username, PasswordHash, FullName, Role)
SELECT CONCAT('2026-0', 1400 + i), @StudentHash, CONCAT(FirstName, ' ', LastName), 'Student'
FROM #Pool;

INSERT INTO Students (UserId, StudentNumber, LastName, FirstName, Email, ContactNo)
SELECT u.UserId, u.Username, p.LastName, p.FirstName,
       LOWER(LEFT(p.FirstName, 1)) + '.' + LOWER(REPLACE(p.LastName, ' ', '')) + '@umtagum.edu.ph',
       CONCAT('0917-000-', RIGHT('0000' + CAST(p.i AS VARCHAR(4)), 4))
FROM #Pool p
JOIN Users u ON u.Username = CONCAT('2026-0', 1400 + p.i);

-- ===== sections and enrollment (student 2026-01452 is Miguel Torres in BSIT 1-A) =====
INSERT INTO Sections (SubjectId, TermId, SectionName)
SELECT s.SubjectId, t.TermId, x.Name
FROM Subjects s
JOIN AcademicTerms t ON t.IsCurrent = 1
CROSS JOIN (VALUES ('BSIT 1-A'), ('BSIT 1-B')) AS x(Name)
WHERE s.Code = 'IT 13';

INSERT INTO SectionStudents (SectionId, StudentId)
SELECT sec.SectionId, st.StudentId

FROM Students st
JOIN #Pool p ON CONCAT('2026-0', 1400 + p.i) = st.StudentNumber
JOIN Sections sec ON sec.SectionName = CASE WHEN p.i >= 25 THEN 'BSIT 1-A' ELSE 'BSIT 1-B' END;

INSERT INTO TeacherAssignments (SectionId, TeacherId)
SELECT sec.SectionId, t.TeacherId
FROM Sections sec
CROSS JOIN Teachers t
JOIN Users u ON u.UserId = t.UserId
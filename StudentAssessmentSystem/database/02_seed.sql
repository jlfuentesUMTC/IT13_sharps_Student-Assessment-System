-- Student Assessment System
-- Fresh database only. Do not run against existing cloud data.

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
WHERE u.Username = 'andrea.santos';

-- ===== 20 questions. E = easiness (0-100), S = discrimination (-10 to 10) =====
CREATE TABLE #Q (
    QNo INT PRIMARY KEY, TopicName NVARCHAR(60), QText NVARCHAR(300), Diff NVARCHAR(10),
    Cog NVARCHAR(15), A NVARCHAR(100), B NVARCHAR(100), C NVARCHAR(100), D NVARCHAR(100),
    Correct CHAR(1), E INT, S INT, QuestionId INT NULL
);

INSERT INTO #Q (QNo, TopicName, QText, Diff, Cog, A, B, C, D, Correct, E, S) VALUES
(1, 'Variables and Data Types', 'Which keyword declares a variable whose type is inferred?',
    'Easy', 'Remember', 'var', 'dyn', 'auto', 'let', 'A', 88, 6),
(2, 'Variables and Data Types', 'What is the result of 7 / 2 when both operands are int?',
    'Easy', 'Understand', '3.5', '3', '4', '3.0', 'B', 85, 5),
(3, 'Variables and Data Types', 'Which type stores money values exactly?',
    'Average', 'Remember', 'float', 'double', 'decimal', 'int', 'C', 60, 8),
(4, 'Variables and Data Types', 'What does int.Parse("abc") do?',
    'Average', 'Understand', 'Returns 0', 'Returns null', 'Throws FormatException',
    'Returns -1', 'C', 55, 8),
(5, 'Control Structures', 'Which keyword exits a switch section immediately?',
    'Easy', 'Remember', 'exit', 'break', 'stop', 'halt', 'B', 92, 3),
(6, 'Control Structures', 'What prints when x = 10: if (x > 5 && x < 10) A else B?',
    'Average', 'Analyze', 'A', 'B', 'AB', 'Compilation error', 'B', 68, 3),
(7, 'Control Structures', 'Which operator is true only if both operands are true?',
    'Easy', 'Remember', '||', '&&', '!', '^', 'B', 90, 4),
(8, 'Control Structures', 'When does the default branch of a switch run?',
    'Average', 'Understand', 'Always first', 'When no case matches', 'After every case',
    'Never', 'B', 58, 7),
(9, 'Loops', 'Which loop always runs its body at least once?',
    'Easy', 'Remember', 'for', 'while', 'do-while', 'foreach', 'C', 95, 0),
(10, 'Loops', 'How many times does for (int i = 0; i < 5; i++) run its body?',
    'Easy', 'Apply', '4', '5', '6', '0', 'B', 80, 6),
(11, 'Loops', 'What does continue do inside a loop?',
    'Average', 'Understand', 'Ends the loop', 'Skips to the next iteration',
    'Restarts the program', 'Exits the method', 'B', 55, 9),
(12, 'Loops', 'How many times does the inner body run in a 4 x 3 nested for loop?',
    'Difficult', 'Apply', '7', '12', '3', '4', 'B', 22, 0),
(13, 'Methods', 'Which keyword returns a value from a method?',
    'Easy', 'Remember', 'give', 'return', 'out', 'send', 'B', 90, 4),
(14, 'Methods', 'What is method overloading?',
    'Average', 'Understand', 'Same name, different parameters',
    'Same name, different return type only', 'Calling a method twice', 'Hiding a base method',
    'A', 50, 10),
(15, 'Methods', 'Which keyword passes an argument by reference?',
    'Average', 'Remember', 'ref', 'val', 'const', 'static', 'A', 62, 7),
(16, 'Arrays', 'What is the valid index range of int[] a = new int[10]?',
    'Easy', 'Understand', '1 to 10', '0 to 9', '0 to 10', '1 to 9', 'B', 78, 6),
(17, 'Arrays', 'Which property gives the number of elements in an array?',
    'Easy', 'Remember', 'Count', 'Size', 'Length', 'Items', 'C', 84, 5),
(18, 'Arrays', 'What does a[a.Length] cause for an int array a?',
    'Average', 'Analyze', 'Returns 0', 'IndexOutOfRangeException', 'Compilation error',
    'Returns null', 'B', 50, -8),
(19, 'OOP Basics', 'Which access modifier limits a member to its own class?',
    'Easy', 'Remember', 'public', 'protected', 'private', 'internal', 'C', 88, 4),
(20, 'OOP Basics', 'What is the purpose of a constructor?',
    'Average', 'Understand', 'Initialize a new object', 'Destroy an object',
    'Declare a namespace', 'Import a library', 'A', 60, 9);

INSERT INTO Questions (TopicId, CreatedBy, QuestionText, Difficulty, CognitiveLevel, Points)
SELECT t.TopicId, (SELECT UserId FROM Users WHERE Username = 'andrea.santos'),
       q.QText, q.Diff, q.Cog, 1
FROM #Q q
JOIN Topics t ON t.Name = q.TopicName
ORDER BY q.QNo;

UPDATE q SET QuestionId = qq.QuestionId
FROM #Q q JOIN Questions qq ON qq.QuestionText = q.QText;

INSERT INTO QuestionChoices (QuestionId, ChoiceText, IsCorrect, DisplayOrder)
SELECT q.QuestionId, v.Txt, CASE WHEN v.Letter = q.Correct THEN 1 ELSE 0 END, v.Ord

FROM #Q q
CROSS APPLY (VALUES ('A', q.A, 1), ('B', q.B, 2), ('C', q.C, 3), ('D', q.D, 4)) AS v(Letter, Txt, Ord);

-- ===== one finished test, given to both sections =====
INSERT INTO Tests (SubjectId, CreatedBy, Title, Description, TestType, DurationMinutes,
                   PassingScore, Instructions, Status)
SELECT s.SubjectId, u.UserId, 'Midterm Exam - C# Fundamentals',
       'Variables, control structures, loops, methods, arrays and OOP basics.', 'Exam', 60, 75,
       'Read each question carefully and choose the single best answer.', 'Closed'
FROM Subjects s, Users u
WHERE s.Code = 'IT 13' AND u.Username = 'andrea.santos';

INSERT INTO TestQuestions (TestId, QuestionId, Points, DisplayOrder)
SELECT (SELECT TestId FROM Tests), q.QuestionId, 1, q.QNo FROM #Q q;

INSERT INTO TestInstances (TestId, SectionId, StartTime, EndTime, RandomizeQuestions,
                           RandomizeChoices, ShowCorrectAnswers, AllowReview, Status)
SELECT t.TestId, sec.SectionId, '2026-11-20T10:00:00', '2026-11-20T11:30:00', 1, 1, 0, 1, 'Closed'
FROM Tests t CROSS JOIN Sections sec;

-- ===== answers made by a fixed formula =====
SELECT st.StudentId,
       CAST(SUBSTRING(st.StudentNumber, 6, 5) AS INT) - 1400 AS i,
       ss.SectionId,
       25 + ((CAST(SUBSTRING(st.StudentNumber, 6, 5) AS INT) - 1400) * 29) % 71 AS Ability
INTO #Roster
FROM Students st
JOIN SectionStudents ss ON ss.StudentId = st.StudentId;

INSERT INTO TestResults (InstanceId, StudentId, RawScore, TotalPoints, Percentage, LetterGrade,
                         Passed, StartedAt, SubmittedAt)
SELECT ti.InstanceId, ro.StudentId, 0, (SELECT SUM(Points) FROM TestQuestions), 0, 'F', 0,
       ti.StartTime, DATEADD(MINUTE, 25 + ro.i % 30, ti.StartTime)
FROM #Roster ro
JOIN TestInstances ti ON ti.SectionId = ro.SectionId;

INSERT INTO StudentAnswers (ResultId, QuestionId, ChoiceId, IsCorrect, PointsEarned)
SELECT x.ResultId, x.QuestionId,
       CASE WHEN x.IsCorrect = 1 THEN x.CorrectChoiceId ELSE w.ChoiceId END,
       x.IsCorrect, CASE WHEN x.IsCorrect = 1 THEN 1.00 ELSE 0.00 END
FROM (
    SELECT tr.ResultId, q.QuestionId,
            (SELECT c.ChoiceId FROM QuestionChoices c
             WHERE c.QuestionId = q.QuestionId AND c.IsCorrect = 1) AS CorrectChoiceId,
            CASE WHEN ABS(CHECKSUM(ro.i, q.QNo, 17)) % 100 <
                      CASE WHEN p.Prob < 3 THEN 3 WHEN p.Prob > 97 THEN 97 ELSE p.Prob END
                 THEN 1 ELSE 0 END AS IsCorrect,
            ABS(CHECKSUM(ro.i, q.QNo, 91)) % 3 + 1 AS WrongRank
    FROM TestResults tr
    JOIN #Roster ro ON ro.StudentId = tr.StudentId
    CROSS JOIN #Q q
    CROSS APPLY (SELECT q.E + q.S * (ro.Ability - 60) / 10 AS Prob) AS p
) AS x
LEFT JOIN (
    SELECT QuestionId, ChoiceId,
            ROW_NUMBER() OVER (PARTITION BY QuestionId ORDER BY DisplayOrder) AS rn
    FROM QuestionChoices WHERE IsCorrect = 0
) AS w ON w.QuestionId = x.QuestionId AND w.rn = x.WrongRank;

UPDATE tr
SET RawScore = a.Score, Percentage = ROUND(a.Score / tr.TotalPoints * 100, 2)
FROM TestResults tr
JOIN (SELECT ResultId, SUM(PointsEarned) AS Score FROM StudentAnswers GROUP BY ResultId) AS a
     ON a.ResultId = tr.ResultId;

UPDATE TestResults
SET LetterGrade = CASE WHEN Percentage >= 90 THEN 'A' WHEN Percentage >= 85 THEN 'B'
                       WHEN Percentage >= 80 THEN 'C' WHEN Percentage >= 75 THEN 'D' ELSE 'F' END,
    Passed = CASE WHEN Percentage >= 75 THEN 1 ELSE 0 END;

-- ===== Quiz - Live Demo =====
-- Open quiz for manual submission and scoring verification.
-- No automatic student results are generated for this quiz.

DECLARE @LiveTestId INT;
DECLARE @LiveStartTime DATETIME2;

SET @LiveStartTime = DATEADD(HOUR, 8, SYSUTCDATETIME());

INSERT INTO Tests (
    SubjectId,
    CreatedBy,
    Title,
    Description,
    TestType,
    DurationMinutes,
    PassingScore,
    Instructions,
    Status
)
SELECT
    s.SubjectId,
    u.UserId,
    'Quiz - Live Demo',
    'Live assessment for submission and scoring verification.',
    'Quiz',
    15,
    75,
    'Answer all five questions and submit your quiz.',
    'Open'
FROM Subjects s
CROSS JOIN Users u
WHERE s.Code = 'IT 13'
  AND u.Username = 'andrea.santos';

SET @LiveTestId = SCOPE_IDENTITY();

-- Assign the first five existing questions.

INSERT INTO TestQuestions (
    TestId,
    QuestionId,
    Points,
    DisplayOrder
)
SELECT
    @LiveTestId,
    q.QuestionId,
    1,
    q.QNo
FROM #Q q
WHERE q.QNo BETWEEN 1 AND 5;

-- Assign the quiz to BSIT 1-A.

INSERT INTO TestInstances (
    TestId,
    SectionId,
    StartTime,
    EndTime,
    RandomizeQuestions,
    RandomizeChoices,
    ShowCorrectAnswers,
    AllowReview,
    Status
)
SELECT
    @LiveTestId,
    sec.SectionId,
    DATEADD(MINUTE, -10, @LiveStartTime),
    DATEADD(DAY, 7, @LiveStartTime),
    0,
    0,
    1,
    1,
    'Open'
FROM Sections sec
JOIN Subjects s
    ON s.SubjectId = sec.SubjectId
JOIN AcademicTerms t
    ON t.TermId = sec.TermId
WHERE sec.SectionName = 'BSIT 1-A'
  AND s.Code = 'IT 13'
  AND t.IsCurrent = 1;

DROP TABLE #Roster;
DROP TABLE #Q;
DROP TABLE #Pool;

COMMIT TRANSACTION;

SELECT (SELECT COUNT(*) FROM Students) AS Students, (SELECT COUNT(*) FROM Questions) AS Questions,
       (SELECT COUNT(*) FROM TestResults) AS Results, (SELECT COUNT(*) FROM StudentAnswers) AS Answers;
GO

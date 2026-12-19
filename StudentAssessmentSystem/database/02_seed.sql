-- Student Assessment System
-- Fresh database only. Do not run against existing cloud data.


SET XACT_ABORT ON;
IF DB_NAME() IN ('master','model','msdb','tempdb')
    THROW 50002, 'Select a dedicated empty application database.', 1;
IF EXISTS (SELECT 1 FROM Users) OR EXISTS (SELECT 1 FROM GradingScales) OR EXISTS (SELECT 1 FROM Subjects)
   OR EXISTS (SELECT 1 FROM SystemSettings) OR EXISTS (SELECT 1 FROM AcademicTerms)
    THROW 50001, 'Seed requires an empty database. Do not reset existing data without a backup.', 1;
BEGIN TRANSACTION;

DECLARE @Today DATE = CONVERT(DATE,DATEADD(HOUR,8,SYSUTCDATETIME()));
DECLARE @StartYear INT = YEAR(@Today) - CASE WHEN MONTH(@Today)<8 THEN 1 ELSE 0 END;
DECLARE @AcademicYear NVARCHAR(20)=CONCAT(@StartYear,'-',@StartYear+1);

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
('1st Semester', @AcademicYear, DATEFROMPARTS(@StartYear,8,11), DATEFROMPARTS(@StartYear,12,19), CASE WHEN MONTH(@Today)>=8 THEN 1 ELSE 0 END),
('2nd Semester', @AcademicYear, DATEFROMPARTS(@StartYear+1,1,11), DATEFROMPARTS(@StartYear+1,5,22), CASE WHEN MONTH(@Today) BETWEEN 1 AND 5 THEN 1 ELSE 0 END),
('Summer', @AcademicYear, DATEFROMPARTS(@StartYear+1,6,1), DATEFROMPARTS(@StartYear+1,7,24), CASE WHEN MONTH(@Today) BETWEEN 6 AND 7 THEN 1 ELSE 0 END);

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
INSERT INTO Users (Username, PasswordHash, FullName, FirstName, LastName, MiddleInitial, Role) VALUES
('carlo.reyes', @AdminHash, 'Carlo Reyes', 'Carlo','Reyes', NULL,'Admin'),
('andrea.santos', @TeacherHash, 'Andrea Santos', 'Andrea','Santos',NULL,'Teacher'),
('paolo.bautista', @TeacherHash, 'Paolo Bautista', 'Paolo','Bautista',NULL,'Teacher'),
('maria.cruz', @TeacherHash, 'Maria L. Cruz', 'Maria','Cruz','L','Teacher'),
('james.delacruz', @TeacherHash, 'James R. Dela Cruz', 'James','Dela Cruz','R','Teacher'),
('lyka.mendoza', @TeacherHash, 'Lyka A. Mendoza', 'Lyka','Mendoza','A','Teacher');

INSERT INTO Teachers (UserId, EmployeeNo, Department, Email)
SELECT UserId, CONCAT('FAC-', RIGHT('0000'+CONVERT(varchar(4),UserId),4)), 'IT Department',
       CONCAT(Username,'@example.invalid') FROM Users WHERE Role='Teacher';

-- Exactly 40 fictional students. Retain existing sample login 2026-01452.
SELECT CASE WHEN i=40 THEN 52 ELSE i END AS i,
    CHOOSE((i - 1) % 12 + 1, 'Kevin', 'Clarisse', 'Joshua', 'Miguel', 'Patricia', 'Daniel',
           'Samantha', 'Rafael', 'Denise', 'Marco', 'Bea', 'Ryan') AS FirstName,
    CHOOSE((i * 7) % 15 + 1, 'Alcantara', 'Bautista', 'Castillo', 'Delos Reyes', 'Torres',
           'Mendoza', 'Aquino', 'Abad', 'Navarro', 'Ramos', 'Villanueva', 'Lim', 'Ocampo',
           'Evangelista', 'Del Rosario') AS LastName,
    CHOOSE((i-1)%8+1,'A','B','C','D','L','M','R','S') AS MiddleInitial
INTO #Pool
FROM (SELECT TOP (40) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS i FROM sys.all_objects) AS n;

UPDATE #Pool SET FirstName='Miguel',LastName='Torres' WHERE i=52;

INSERT INTO Users (Username, PasswordHash, FullName, FirstName, LastName, MiddleInitial, Role)
SELECT CONCAT('2026-0', 1400 + i), @StudentHash, CONCAT(FirstName,' ',MiddleInitial,'. ',LastName),
       FirstName,LastName,MiddleInitial,'Student' FROM #Pool;

INSERT INTO Students (UserId, StudentNumber, LastName, FirstName, MiddleInitial, Email)
SELECT u.UserId, u.Username, p.LastName, p.FirstName, p.MiddleInitial,
       CONCAT(u.Username,'@example.invalid')
FROM #Pool p JOIN Users u ON u.Username = CONCAT('2026-0',1400+p.i);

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

INSERT INTO Questions (SubjectId, TopicId, CreatedBy, QuestionText, Difficulty, CognitiveLevel, Points)
SELECT t.SubjectId,t.TopicId, (SELECT UserId FROM Users WHERE Username = 'andrea.santos'),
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
SELECT t.TestId, sec.SectionId, DATEADD(HOUR,10,CONVERT(datetime2,DATEADD(DAY,-7,@Today))),
       DATEADD(MINUTE,690,CONVERT(datetime2,DATEADD(DAY,-7,@Today))), 1, 1, 0, 1, 'Closed'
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

-- Additional subject-only MCQs (10 in IT 11, 10 in IT 12).
CREATE TABLE #ExtraQuestions (SubjectCode nvarchar(20), QText nvarchar(500),
    A nvarchar(500), B nvarchar(500), C nvarchar(500), D nvarchar(500), Correct int);
INSERT INTO #ExtraQuestions VALUES
(N'IT 11', N'What is an algorithm?', N'A step-by-step solution to a problem', N'A physical memory chip', N'A type of computer monitor', N'A syntax error', 1),
(N'IT 11', N'Which construct repeats instructions while a condition is true?', N'Sequence', N'Loop', N'Comment', N'Constant', 2),
(N'IT 11', N'What is the purpose of a variable?', N'To permanently delete a file', N'To display a comment', N'To store a value that may change', N'To start a computer', 3),
(N'IT 11', N'Which data type represents true or false?', N'String', N'Integer', N'Character', N'Boolean', 4),
(N'IT 11', N'What is an input in a program?', N'Data provided to the program', N'The final result only', N'A compiler error', N'The source-code filename', 1),
(N'IT 11', N'If x is 4 and x becomes x + 3, what is x?', N'3', N'7', N'12', N'4', 2),
(N'IT 11', N'Which symbol is usually used to test equality in C-like languages?', N'=', N'<=', N'==', N'!=', 3),
(N'IT 11', N'Why are comments used in source code?', N'To change the processor speed', N'To prevent every runtime error', N'To store secret passwords', N'To explain the code to readers', 4),
(N'IT 11', N'What does a conditional statement do?', N'Chooses an action based on a condition', N'Repeats forever automatically', N'Allocates every array', N'Deletes the program', 1),
(N'IT 11', N'What does debugging mean?', N'Converting all text to uppercase', N'Finding and correcting errors', N'Installing an operating system', N'Writing only comments', 2),
(N'IT 12', N'Which data structure follows last-in, first-out?', N'Stack', N'Queue', N'Graph', N'Heap', 1),
(N'IT 12', N'What is the typical time complexity of binary search on a sorted array?', N'O(n squared)', N'O(log n)', N'O(n)', N'O(1) for every input', 2),
(N'IT 12', N'Which structure follows first-in, first-out?', N'Binary tree', N'Stack', N'Queue', N'Set', 3),
(N'IT 12', N'Which sorting algorithm repeatedly exchanges adjacent out-of-order elements?', N'Binary search', N'Depth-first search', N'Hashing', N'Bubble sort', 4),
(N'IT 12', N'What is the time complexity of linear search in the worst case?', N'O(n)', N'O(log n)', N'O(1)', N'O(n squared)', 1),
(N'IT 12', N'What does a node in a linked list usually contain?', N'Only the list length', N'A value and a link to another node', N'A fixed array of all values', N'A sorting rule', 2),
(N'IT 12', N'What is the maximum number of children of a binary tree node?', N'Zero', N'One', N'Two', N'Three', 3),
(N'IT 12', N'Which operation removes the top item from a stack?', N'Enqueue', N'Peek', N'Push', N'Pop', 4),
(N'IT 12', N'What is a hash collision?', N'Two keys mapping to the same hash location', N'Deleting the final list node', N'A sorted array becoming empty', N'The same recursive call returning twice', 1),
(N'IT 12', N'Which traversal explores a graph level by level?', N'Depth-first search', N'Breadth-first search', N'Insertion sort', N'Binary search', 2);
INSERT INTO Questions (SubjectId,TopicId,CreatedBy,QuestionText,Difficulty,CognitiveLevel,Points)
SELECT s.SubjectId,NULL,u.UserId,e.QText,'Easy','Understand',1
FROM #ExtraQuestions e JOIN Subjects s ON s.Code=e.SubjectCode
JOIN Users u ON u.Username=CASE WHEN e.SubjectCode='IT 11' THEN 'paolo.bautista' ELSE 'maria.cruz' END;
INSERT INTO QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder)
SELECT q.QuestionId,v.ChoiceText,CASE WHEN v.Ord=e.Correct THEN 1 ELSE 0 END,v.Ord
FROM #ExtraQuestions e JOIN Subjects s ON s.Code=e.SubjectCode
JOIN Questions q ON q.SubjectId=s.SubjectId AND q.QuestionText=e.QText
CROSS APPLY (VALUES (1,e.A),(2,e.B),(3,e.C),(4,e.D)) v(Ord,ChoiceText);
DROP TABLE #ExtraQuestions;

-- Enroll demo students in the other two subjects as well.
INSERT INTO Sections (SubjectId,TermId,SectionName)
SELECT s.SubjectId,t.TermId,'BSIT 1-A' FROM Subjects s CROSS JOIN AcademicTerms t
WHERE s.Code IN ('IT 11','IT 12') AND t.IsCurrent=1;
INSERT INTO SectionStudents (SectionId,StudentId)
SELECT sec.SectionId,st.StudentId FROM Sections sec JOIN Subjects s ON s.SubjectId=sec.SubjectId
CROSS JOIN Students st WHERE s.Code IN ('IT 11','IT 12');
INSERT INTO TeacherAssignments (SectionId,TeacherId)
SELECT sec.SectionId,teacher.TeacherId FROM Sections sec JOIN Subjects s ON s.SubjectId=sec.SubjectId
JOIN Users u ON u.Username=CASE WHEN s.Code='IT 11' THEN 'paolo.bautista' ELSE 'maria.cruz' END
JOIN Teachers teacher ON teacher.UserId=u.UserId WHERE s.Code IN ('IT 11','IT 12');

IF (SELECT COUNT(*) FROM Teachers)<>5 OR (SELECT COUNT(*) FROM Students)<>40
   OR (SELECT COUNT(*) FROM Subjects)<>3 OR (SELECT COUNT(*) FROM Questions)<>40
    THROW 50006, 'Unexpected demo data counts. Seed stopped.', 1;

DROP TABLE #Roster;
DROP TABLE #Q;
DROP TABLE #Pool;

COMMIT TRANSACTION;

SELECT (SELECT COUNT(*) FROM Teachers) AS Teachers, (SELECT COUNT(*) FROM Students) AS Students,
       (SELECT COUNT(*) FROM Subjects) AS Subjects, (SELECT COUNT(*) FROM Questions) AS Questions,
       (SELECT COUNT(*) FROM TestResults) AS Results, (SELECT COUNT(*) FROM StudentAnswers) AS Answers;
SELECT s.Code,s.Title,COUNT(q.QuestionId) AS Questions
FROM Subjects s LEFT JOIN Questions q ON q.SubjectId=s.SubjectId GROUP BY s.Code,s.Title ORDER BY s.Code;
GO

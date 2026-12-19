-- Isolated reference demo only. Never execute against another application database.
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() <> N'AssessmentDB_ReferenceDemo' OR ISNULL(CONVERT(int,SERVERPROPERTY('IsLocalDB')),0) <> 1
    THROW 51000, 'Only the dedicated LocalDB AssessmentDB_ReferenceDemo is permitted.', 1;


-- First-run verification only, before adding new manual test records.
IF (SELECT COUNT(*) FROM dbo.Users)<>46 OR (SELECT COUNT(*) FROM dbo.Teachers)<>5
 OR (SELECT COUNT(*) FROM dbo.Students)<>40 OR (SELECT COUNT(*) FROM dbo.Subjects)<>3
 OR (SELECT COUNT(*) FROM dbo.AcademicTerms)<>1 OR (SELECT COUNT(*) FROM dbo.Topics)<>9
 OR (SELECT COUNT(*) FROM dbo.Sections)<>4 OR (SELECT COUNT(*) FROM dbo.SectionStudents)<>120
 OR (SELECT COUNT(*) FROM dbo.TeacherAssignments)<>4 OR (SELECT COUNT(*) FROM dbo.Questions)<>30
 OR (SELECT COUNT(*) FROM dbo.QuestionChoices)<>120 OR (SELECT COUNT(*) FROM dbo.Tests)<>4
 OR (SELECT COUNT(*) FROM dbo.TestQuestions)<>35 OR (SELECT COUNT(*) FROM dbo.TestInstances)<>6
 OR (SELECT COUNT(*) FROM dbo.TestResults)<>120 OR (SELECT COUNT(*) FROM dbo.StudentAnswers)<>1200
 THROW 51004,'Reference record counts do not match.',1;

IF EXISTS (SELECT 1 FROM dbo.Students WHERE StudentNumber NOT LIKE '2026-014[0-9][0-9]'
    OR TRY_CONVERT(int,RIGHT(StudentNumber,5)) NOT BETWEEN 1401 AND 1440)
 OR EXISTS (SELECT 1 FROM dbo.Students s JOIN dbo.Users u ON u.UserId=s.UserId
    WHERE u.Username<>s.StudentNumber OR u.Role<>'Student' OR u.FirstName<>s.FirstName
       OR u.LastName<>s.LastName OR ISNULL(u.MiddleInitial,'')<>ISNULL(s.MiddleInitial,''))
 THROW 51005,'Incorrect reference Student IDs or name mappings.',1;
IF OBJECT_ID(N'dbo.StudentNumberSequence',N'SO') IS NULL
 THROW 51006,'Student ID sequence missing.',1;
IF EXISTS (SELECT 1 FROM dbo.Questions WHERE TopicId IS NOT NULL)
 OR EXISTS (SELECT s.SubjectId FROM dbo.Subjects s LEFT JOIN dbo.Questions q ON q.SubjectId=s.SubjectId
    GROUP BY s.SubjectId HAVING COUNT(q.QuestionId)<>10)
 OR EXISTS (SELECT q.QuestionId FROM dbo.Questions q LEFT JOIN dbo.QuestionChoices c ON c.QuestionId=q.QuestionId
    GROUP BY q.QuestionId HAVING COUNT(c.ChoiceId)<>4 OR SUM(CONVERT(int,c.IsCorrect))<>1
       OR COUNT(DISTINCT c.DisplayOrder)<>4 OR MIN(c.DisplayOrder)<>1 OR MAX(c.DisplayOrder)<>4)
 THROW 51007,'Subject mapping or answer-key validation failed.',1;

IF EXISTS (SELECT 1 FROM dbo.TestQuestions tq JOIN dbo.Tests t ON t.TestId=tq.TestId
    JOIN dbo.Questions q ON q.QuestionId=tq.QuestionId
    WHERE q.SubjectId<>t.SubjectId OR tq.Points<>q.Points)
 OR EXISTS (SELECT 1 FROM dbo.TestInstances ti JOIN dbo.Tests t ON t.TestId=ti.TestId
    JOIN dbo.Sections s ON s.SectionId=ti.SectionId WHERE s.SubjectId<>t.SubjectId)
 OR EXISTS (SELECT 1 FROM dbo.TestResults tr JOIN dbo.TestInstances ti ON ti.InstanceId=tr.InstanceId
    LEFT JOIN dbo.SectionStudents ss ON ss.SectionId=ti.SectionId AND ss.StudentId=tr.StudentId
    WHERE ss.StudentId IS NULL OR tr.StartedAt<ti.StartTime OR tr.SubmittedAt>ti.EndTime OR tr.SubmittedAt<tr.StartedAt)
 THROW 51008,'Test subject, enrollment or timing validation failed.',1;
IF EXISTS (SELECT 1 FROM dbo.StudentAnswers a JOIN dbo.TestResults tr ON tr.ResultId=a.ResultId
    JOIN dbo.TestInstances ti ON ti.InstanceId=tr.InstanceId
    LEFT JOIN dbo.TestQuestions tq ON tq.TestId=ti.TestId AND tq.QuestionId=a.QuestionId
    LEFT JOIN dbo.QuestionChoices ch ON ch.ChoiceId=a.ChoiceId AND ch.QuestionId=a.QuestionId
    WHERE tq.QuestionId IS NULL OR ch.ChoiceId IS NULL OR a.IsCorrect<>ch.IsCorrect
       OR a.PointsEarned<>CASE WHEN ch.IsCorrect=1 THEN tq.Points ELSE 0 END)
 THROW 51009,'Answer choice does not belong to question or calculated points are wrong.',1;

IF EXISTS (
    SELECT 1 FROM dbo.TestResults tr
    JOIN dbo.TestInstances ti ON ti.InstanceId=tr.InstanceId
    CROSS APPLY (SELECT COUNT(*) ItemCount,SUM(Points) TotalPoints FROM dbo.TestQuestions WHERE TestId=ti.TestId) t
    CROSS APPLY (SELECT COUNT(*) AnswerCount,ISNULL(SUM(PointsEarned),0) RawScore FROM dbo.StudentAnswers WHERE ResultId=tr.ResultId) a
    WHERE a.AnswerCount<>t.ItemCount OR a.RawScore<>tr.RawScore OR t.TotalPoints<>tr.TotalPoints
      OR tr.Percentage<>CONVERT(decimal(5,2),ROUND(100.0*a.RawScore/t.TotalPoints,2))
      OR tr.Passed<>CASE WHEN tr.Percentage>=75 THEN 1 ELSE 0 END
      OR tr.LetterGrade<>CASE WHEN tr.Percentage>=90 THEN 'A' WHEN tr.Percentage>=85 THEN 'B'
          WHEN tr.Percentage>=80 THEN 'C' WHEN tr.Percentage>=75 THEN 'D' ELSE 'F' END
)
 THROW 51010,'Stored result and actual answer scores do not agree.',1;

IF EXISTS (SELECT t.TestId FROM dbo.Tests t JOIN dbo.TestInstances ti ON ti.TestId=t.TestId
    LEFT JOIN dbo.TestResults r ON r.InstanceId=ti.InstanceId WHERE t.Status='Closed'
    GROUP BY t.TestId HAVING COUNT(r.ResultId)<>40 OR COUNT(DISTINCT r.StudentId)<>40)
 OR EXISTS(SELECT 1 FROM dbo.Tests t JOIN dbo.TestInstances i ON i.TestId=t.TestId
    JOIN dbo.TestResults r ON r.InstanceId=i.InstanceId WHERE t.Status='Open')
 THROW 51011,'Mock assessment should have 40 unique respondents and live quiz zero.',1;

IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE is_disabled=1 OR is_not_trusted=1)
 THROW 51012,'Disabled or untrusted foreign keys.',1;

-- Independent answer-position and distractor-count expectations from generator.
DECLARE @Expected TABLE(SubjectCode nvarchar(20),ItemNo int,DisplayOrder int,IsCorrect bit,Total int,UpperCount int,LowerCount int,
 PRIMARY KEY(SubjectCode,ItemNo,DisplayOrder));
INSERT INTO @Expected VALUES
(N'IT 11',1,1,0,7,1,4),
(N'IT 11',1,2,1,27,9,4),
(N'IT 11',1,3,0,3,1,1),
(N'IT 11',1,4,0,3,0,2),
(N'IT 11',2,1,0,5,1,2),
(N'IT 11',2,2,0,2,0,1),
(N'IT 11',2,3,0,2,0,1),
(N'IT 11',2,4,1,31,10,7),
(N'IT 11',3,1,1,28,11,4),
(N'IT 11',3,2,0,7,0,4),
(N'IT 11',3,3,0,3,0,1),
(N'IT 11',3,4,0,2,0,2),
(N'IT 11',4,1,0,11,1,5),
(N'IT 11',4,2,0,1,0,0),
(N'IT 11',4,3,1,26,9,5),
(N'IT 11',4,4,0,2,1,1),
(N'IT 11',5,1,1,29,10,5),
(N'IT 11',5,2,0,5,1,2),
(N'IT 11',5,3,0,4,0,2),
(N'IT 11',5,4,0,2,0,2),
(N'IT 11',6,1,0,7,1,3),
(N'IT 11',6,2,1,24,9,3),
(N'IT 11',6,3,0,7,0,5),
(N'IT 11',6,4,0,2,1,0),
(N'IT 11',7,1,0,9,2,3),
(N'IT 11',7,2,1,18,4,6),
(N'IT 11',7,3,0,8,3,2),
(N'IT 11',7,4,0,5,2,0),
(N'IT 11',8,1,1,19,9,0),
(N'IT 11',8,2,0,8,2,4),
(N'IT 11',8,3,0,8,0,3),
(N'IT 11',8,4,0,5,0,4),
(N'IT 11',9,1,0,5,0,3),
(N'IT 11',9,2,0,4,0,3),
(N'IT 11',9,3,0,7,0,3),
(N'IT 11',9,4,1,24,11,2),
(N'IT 11',10,1,0,22,3,8),
(N'IT 11',10,2,0,6,2,0),
(N'IT 11',10,3,1,6,6,0),
(N'IT 11',10,4,0,6,0,3),
(N'IT 12',1,1,0,5,0,3),
(N'IT 12',1,2,1,30,10,5),
(N'IT 12',1,3,0,3,0,2),
(N'IT 12',1,4,0,2,1,1),
(N'IT 12',2,1,1,36,11,9),
(N'IT 12',2,2,0,1,0,1),
(N'IT 12',2,3,0,2,0,1),
(N'IT 12',2,4,0,1,0,0),
(N'IT 12',3,1,0,14,0,8),
(N'IT 12',3,2,0,5,1,1),
(N'IT 12',3,3,1,18,10,1),
(N'IT 12',3,4,0,3,0,1),
(N'IT 12',4,1,1,24,9,6),
(N'IT 12',4,2,0,6,1,1),
(N'IT 12',4,3,0,3,1,0),
(N'IT 12',4,4,0,7,0,4),
(N'IT 12',5,1,0,3,0,2),
(N'IT 12',5,2,0,4,0,3),
(N'IT 12',5,3,0,1,0,1),
(N'IT 12',5,4,1,32,11,5),
(N'IT 12',6,1,0,4,0,3),
(N'IT 12',6,2,0,5,0,3),
(N'IT 12',6,3,0,4,1,2),
(N'IT 12',6,4,1,27,10,3),
(N'IT 12',7,1,0,5,2,1),
(N'IT 12',7,2,0,7,4,1),
(N'IT 12',7,3,1,24,5,8),
(N'IT 12',7,4,0,4,0,1),
(N'IT 12',8,1,0,8,1,4),
(N'IT 12',8,2,0,6,0,4),
(N'IT 12',8,3,0,6,1,3),
(N'IT 12',8,4,1,20,9,0),
(N'IT 12',9,1,0,8,1,4),
(N'IT 12',9,2,1,22,9,1),
(N'IT 12',9,3,0,4,0,3),
(N'IT 12',9,4,0,6,1,3),
(N'IT 12',10,1,0,15,1,3),
(N'IT 12',10,2,0,10,3,3),
(N'IT 12',10,3,1,8,7,0),
(N'IT 12',10,4,0,7,0,5),
(N'IT 13',1,1,0,3,0,2),
(N'IT 13',1,2,0,3,0,3),
(N'IT 13',1,3,1,32,11,6),
(N'IT 13',1,4,0,2,0,0),
(N'IT 13',2,1,0,5,0,2),
(N'IT 13',2,2,0,3,0,2),
(N'IT 13',2,3,1,28,10,5),
(N'IT 13',2,4,0,4,1,2),
(N'IT 13',3,1,0,11,1,4),
(N'IT 13',3,2,1,22,10,2),
(N'IT 13',3,3,0,2,0,2),
(N'IT 13',3,4,0,5,0,3),
(N'IT 13',4,1,0,13,0,4),
(N'IT 13',4,2,0,4,0,2),
(N'IT 13',4,3,0,4,0,2),
(N'IT 13',4,4,1,19,11,3),
(N'IT 13',5,1,0,4,0,2),
(N'IT 13',5,2,0,6,0,5),
(N'IT 13',5,3,0,4,0,1),
(N'IT 13',5,4,1,26,11,3),
(N'IT 13',6,1,0,6,0,4),
(N'IT 13',6,2,1,26,10,2),
(N'IT 13',6,3,0,5,0,4),
(N'IT 13',6,4,0,3,1,1),
(N'IT 13',7,1,1,23,6,8),
(N'IT 13',7,2,0,10,4,2),
(N'IT 13',7,3,0,3,0,1),
(N'IT 13',7,4,0,4,1,0),
(N'IT 13',8,1,1,18,9,1),
(N'IT 13',8,2,0,10,1,5),
(N'IT 13',8,3,0,5,0,1),
(N'IT 13',8,4,0,7,1,4),
(N'IT 13',9,1,1,26,11,1),
(N'IT 13',9,2,0,7,0,5),
(N'IT 13',9,3,0,3,0,2),
(N'IT 13',9,4,0,4,0,3),
(N'IT 13',10,1,0,19,4,5),
(N'IT 13',10,2,1,3,3,0),
(N'IT 13',10,3,0,10,1,4),
(N'IT 13',10,4,0,8,3,2);

DECLARE @Actual TABLE(SubjectCode nvarchar(20),ItemNo int,DisplayOrder int,IsCorrect bit,Total int,UpperCount int,LowerCount int,
 PRIMARY KEY(SubjectCode,ItemNo,DisplayOrder));
-- App ranks by SUM(points earned) DESC then StudentId ASC; N=40, groups=11.
;WITH Ranked AS (
 SELECT ti.TestId,tr.ResultId,tr.StudentId,
  ROW_NUMBER() OVER(PARTITION BY ti.TestId ORDER BY tr.RawScore DESC,tr.StudentId) AS Rn,
  COUNT(*) OVER(PARTITION BY ti.TestId) AS N
 FROM dbo.TestResults tr JOIN dbo.TestInstances ti ON ti.InstanceId=tr.InstanceId
)
INSERT INTO @Actual
SELECT s.Code,tq.DisplayOrder,ch.DisplayOrder,ch.IsCorrect,
 COUNT(a.AnswerId),
 SUM(CASE WHEN a.AnswerId IS NOT NULL AND r.Rn<=ROUND(r.N*0.27,0) THEN 1 ELSE 0 END),
 SUM(CASE WHEN a.AnswerId IS NOT NULL AND r.Rn>r.N-ROUND(r.N*0.27,0) THEN 1 ELSE 0 END)
FROM dbo.Tests t JOIN dbo.Subjects s ON s.SubjectId=t.SubjectId
JOIN dbo.TestQuestions tq ON tq.TestId=t.TestId
JOIN dbo.QuestionChoices ch ON ch.QuestionId=tq.QuestionId
JOIN Ranked r ON r.TestId=t.TestId
LEFT JOIN dbo.StudentAnswers a ON a.ResultId=r.ResultId AND a.QuestionId=tq.QuestionId AND a.ChoiceId=ch.ChoiceId
WHERE t.Status='Closed'
GROUP BY s.Code,tq.DisplayOrder,ch.DisplayOrder,ch.IsCorrect;
IF EXISTS (SELECT * FROM @Expected EXCEPT SELECT * FROM @Actual)
 OR EXISTS (SELECT * FROM @Actual EXCEPT SELECT * FROM @Expected)
 THROW 51013,'Actual simulated choice distribution differs from independently computed expected counts.',1;

SELECT DB_NAME() AS DatabaseName, 'PASS' AS ReferenceChecks,
 (SELECT COUNT(*) FROM dbo.Teachers) Teachers,(SELECT COUNT(*) FROM dbo.Students) Students,
 (SELECT COUNT(*) FROM dbo.Subjects) Subjects,(SELECT COUNT(*) FROM dbo.Questions) Questions,
 (SELECT COUNT(*) FROM dbo.QuestionChoices) Choices,(SELECT COUNT(*) FROM dbo.TestResults) MockResults,
 (SELECT COUNT(*) FROM dbo.StudentAnswers) MockAnswers;
SELECT CHAR(64+DisplayOrder) CorrectOption,COUNT(*) QuestionCount FROM dbo.QuestionChoices
 WHERE IsCorrect=1 GROUP BY DisplayOrder ORDER BY DisplayOrder;
SELECT s.Code,t.Title,COUNT(DISTINCT r.StudentId) Respondents,COUNT(r.ResultId) Submissions
 FROM dbo.Tests t JOIN dbo.Subjects s ON s.SubjectId=t.SubjectId
 JOIN dbo.TestInstances ti ON ti.TestId=t.TestId LEFT JOIN dbo.TestResults r ON r.InstanceId=ti.InstanceId
 GROUP BY s.Code,t.Title ORDER BY s.Code,t.Title;
SELECT SubjectCode,ItemNo,CHAR(64+DisplayOrder) CorrectOption,Total CorrectResponses,
 CONVERT(decimal(6,3),Total/40.0) P, CONVERT(decimal(6,3),(UpperCount-LowerCount)/11.0) D,
 UpperCount,LowerCount FROM @Actual WHERE IsCorrect=1 ORDER BY SubjectCode,ItemNo;


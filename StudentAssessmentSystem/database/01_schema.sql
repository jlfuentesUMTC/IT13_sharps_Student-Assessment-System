-- Student Assessment System: fresh schema only.
-- Create/select an EMPTY database explicitly using sqlcmd -d <database>.
-- Never use this script as a migration on an existing database.
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() IN ('master','model','msdb','tempdb')
    THROW 50001, 'Select a dedicated empty application database.', 1;
IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped=0)
    THROW 50002, 'Schema requires an empty database. Use migration 05 for existing records.', 1;
BEGIN TRANSACTION;

CREATE SEQUENCE dbo.StudentNumberSequence AS BIGINT
    START WITH 1 INCREMENT BY 1 MINVALUE 1 MAXVALUE 9999999999 NO CYCLE CACHE 20;

-- 1. Users
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    MiddleInitial NVARCHAR(1) NULL,
    Role NVARCHAR(20) NOT NULL
        CHECK (Role IN ('Admin', 'Teacher', 'Student')),
    IsActive BIT NOT NULL DEFAULT 1,
    LastLogin DATETIME2 NULL
);

-- 2. Students
CREATE TABLE Students (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL UNIQUE REFERENCES Users(UserId),
    StudentNumber NVARCHAR(20) NOT NULL UNIQUE,
    LastName NVARCHAR(50) NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    MiddleName NVARCHAR(50) NULL, -- retained for legacy full middle names
    MiddleInitial NVARCHAR(1) NULL,
    Email NVARCHAR(100) NULL,
    ContactNo NVARCHAR(20) NULL,
    Address NVARCHAR(200) NULL
);

-- 3. Teachers
CREATE TABLE Teachers (
    TeacherId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL UNIQUE REFERENCES Users(UserId),
    EmployeeNo NVARCHAR(20) NULL,
    Department NVARCHAR(50) NULL,
    Email NVARCHAR(100) NULL,
    ContactNo NVARCHAR(20) NULL
);

-- 4. Academic Terms
CREATE TABLE AcademicTerms (
    TermId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL,
    AcademicYear NVARCHAR(20) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    IsCurrent BIT NOT NULL DEFAULT 0,
    CONSTRAINT CK_AcademicTerms_Name CHECK (Name IN ('1st Semester','2nd Semester','Summer')),
    CONSTRAINT CK_AcademicTerms_Dates CHECK (EndDate > StartDate),
    CONSTRAINT CK_AcademicTerms_AcademicYear CHECK (
        AcademicYear=CONCAT(YEAR(StartDate)-CASE WHEN MONTH(StartDate)<8 THEN 1 ELSE 0 END,
            '-',YEAR(StartDate)+CASE WHEN MONTH(StartDate)>=8 THEN 1 ELSE 0 END)),
    CONSTRAINT CK_AcademicTerms_SingleAcademicYear CHECK (
        EndDate > StartDate
        AND AcademicYear=CONCAT(YEAR(StartDate)-CASE WHEN MONTH(StartDate)<8 THEN 1 ELSE 0 END,
            '-',YEAR(StartDate)+CASE WHEN MONTH(StartDate)>=8 THEN 1 ELSE 0 END)
        AND YEAR(StartDate)-CASE WHEN MONTH(StartDate)<8 THEN 1 ELSE 0 END
          = YEAR(EndDate)-CASE WHEN MONTH(EndDate)<8 THEN 1 ELSE 0 END)
);

-- 5. Subjects
CREATE TABLE Subjects (
    SubjectId INT IDENTITY(1,1) PRIMARY KEY,
    Code NVARCHAR(20) NOT NULL UNIQUE,
    Title NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300) NULL,
    Units INT NOT NULL DEFAULT 3
);

-- 6. Sections
CREATE TABLE Sections (
    SectionId INT IDENTITY(1,1) PRIMARY KEY,
    SubjectId INT NOT NULL REFERENCES Subjects(SubjectId),
    TermId INT NOT NULL REFERENCES AcademicTerms(TermId),
    SectionName NVARCHAR(30) NOT NULL,
    CONSTRAINT UQ_Sections
        UNIQUE (SubjectId, TermId, SectionName)
);

-- 7. Section Students
CREATE TABLE SectionStudents (
    SectionId INT NOT NULL REFERENCES Sections(SectionId),
    StudentId INT NOT NULL REFERENCES Students(StudentId),
    PRIMARY KEY (SectionId, StudentId)
);

-- 8. Teacher Assignments
CREATE TABLE TeacherAssignments (
    SectionId INT NOT NULL PRIMARY KEY
        REFERENCES Sections(SectionId),
    TeacherId INT NOT NULL REFERENCES Teachers(TeacherId)
);

-- 9. Topics
CREATE TABLE Topics (
    TopicId INT IDENTITY(1,1) PRIMARY KEY,
    SubjectId INT NOT NULL REFERENCES Subjects(SubjectId),
    Name NVARCHAR(60) NOT NULL,
    Description NVARCHAR(200) NULL,
    CONSTRAINT UQ_Topics_TopicSubject UNIQUE (TopicId,SubjectId)
);

-- 10. Questions
CREATE TABLE Questions (
    QuestionId INT IDENTITY(1,1) PRIMARY KEY,
    SubjectId INT NOT NULL CONSTRAINT FK_Questions_Subject REFERENCES Subjects(SubjectId),
    TopicId INT NULL REFERENCES Topics(TopicId),
    CreatedBy INT NOT NULL REFERENCES Users(UserId),
    QuestionText NVARCHAR(MAX) NOT NULL,
    QuestionType NVARCHAR(30) NOT NULL
        DEFAULT 'MultipleChoice',
    Difficulty NVARCHAR(10) NOT NULL
        CHECK (Difficulty IN ('Easy', 'Average', 'Difficult')),
    CognitiveLevel NVARCHAR(15) NOT NULL
        CHECK (CognitiveLevel IN (
            'Remember',
            'Understand',
            'Apply',
            'Analyze',
            'Evaluate',
            'Create'
        )),
    Points DECIMAL(5,2) NOT NULL DEFAULT 1,
    ImagePath NVARCHAR(260) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Questions_TopicSubject FOREIGN KEY (TopicId,SubjectId) REFERENCES Topics(TopicId,SubjectId)
);

-- 11. Question Choices
CREATE TABLE QuestionChoices (
    ChoiceId INT IDENTITY(1,1) PRIMARY KEY,
    QuestionId INT NOT NULL
        REFERENCES Questions(QuestionId) ON DELETE CASCADE,
    ChoiceText NVARCHAR(500) NOT NULL,
    IsCorrect BIT NOT NULL DEFAULT 0,
    DisplayOrder TINYINT NOT NULL
);

-- 12. Tests
CREATE TABLE Tests (
    TestId INT IDENTITY(1,1) PRIMARY KEY,
    SubjectId INT NOT NULL REFERENCES Subjects(SubjectId),
    CreatedBy INT NOT NULL REFERENCES Users(UserId),
    Title NVARCHAR(150) NOT NULL,
    Description NVARCHAR(300) NULL,
    TestType NVARCHAR(15) NOT NULL
        CHECK (TestType IN (
            'Quiz', 'Exam', 'Diagnostic', 'Practice'
        )),
    DurationMinutes INT NOT NULL,
    PassingScore DECIMAL(5,2) NOT NULL DEFAULT 75,
    Instructions NVARCHAR(MAX) NULL,
    Status NVARCHAR(15) NOT NULL DEFAULT 'Draft'
        CHECK (Status IN (
            'Draft', 'Scheduled', 'Open', 'Closed'
        )),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);

-- 13. Test Questions
CREATE TABLE TestQuestions (
    TestId INT NOT NULL
        REFERENCES Tests(TestId) ON DELETE CASCADE,
    QuestionId INT NOT NULL REFERENCES Questions(QuestionId),
    Points DECIMAL(5,2) NOT NULL DEFAULT 1,
    DisplayOrder INT NOT NULL,
    PRIMARY KEY (TestId, QuestionId)
);

-- 14. Test Instances
CREATE TABLE TestInstances (
    InstanceId INT IDENTITY(1,1) PRIMARY KEY,
    TestId INT NOT NULL REFERENCES Tests(TestId),
    SectionId INT NOT NULL REFERENCES Sections(SectionId),
    StartTime DATETIME2 NOT NULL,
    EndTime DATETIME2 NOT NULL,
    RandomizeQuestions BIT NOT NULL DEFAULT 0,
    RandomizeChoices BIT NOT NULL DEFAULT 0,
    ShowCorrectAnswers BIT NOT NULL DEFAULT 0,
    AllowReview BIT NOT NULL DEFAULT 1,
    Status NVARCHAR(15) NOT NULL DEFAULT 'Scheduled'
);

-- 15. Test Results
CREATE TABLE TestResults (
    ResultId INT IDENTITY(1,1) PRIMARY KEY,
    InstanceId INT NOT NULL REFERENCES TestInstances(InstanceId),
    StudentId INT NOT NULL REFERENCES Students(StudentId),
    RawScore DECIMAL(7,2) NOT NULL,
    TotalPoints DECIMAL(7,2) NOT NULL,
    Percentage DECIMAL(5,2) NOT NULL,
    LetterGrade NVARCHAR(2) NOT NULL,
    Passed BIT NOT NULL,
    StartedAt DATETIME2 NOT NULL,
    SubmittedAt DATETIME2 NOT NULL,
    CONSTRAINT UQ_TestResults
        UNIQUE (InstanceId, StudentId)
);

-- 16. Student Answers
CREATE TABLE StudentAnswers (
    AnswerId INT IDENTITY(1,1) PRIMARY KEY,
    ResultId INT NOT NULL
        REFERENCES TestResults(ResultId) ON DELETE CASCADE,
    QuestionId INT NOT NULL REFERENCES Questions(QuestionId),
    ChoiceId INT NULL REFERENCES QuestionChoices(ChoiceId),
    IsCorrect BIT NOT NULL,
    PointsEarned DECIMAL(5,2) NOT NULL,
    CONSTRAINT UQ_StudentAnswers
        UNIQUE (ResultId, QuestionId)
);

-- 17. Question Statistics
CREATE TABLE QuestionStatistics (
    StatId INT IDENTITY(1,1) PRIMARY KEY,
    TestId INT NOT NULL REFERENCES Tests(TestId),
    QuestionId INT NOT NULL REFERENCES Questions(QuestionId),
    ResponseCount INT NOT NULL,
    DifficultyIndex DECIMAL(6,4) NOT NULL,
    DiscriminationIndex DECIMAL(6,4) NOT NULL,
    Interpretation NVARCHAR(30) NULL,
    ComputedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);

-- 18. Grading Scales
CREATE TABLE GradingScales (
    ScaleId INT IDENTITY(1,1) PRIMARY KEY,
    Letter NVARCHAR(2) NOT NULL,
    MinPercent DECIMAL(5,2) NOT NULL,
    MaxPercent DECIMAL(5,2) NOT NULL
);

-- 19. System Settings
CREATE TABLE SystemSettings (
    SettingKey NVARCHAR(50) NOT NULL PRIMARY KEY,
    SettingValue NVARCHAR(100) NOT NULL
);

-- Indexes for faster item analysis queries
CREATE INDEX IX_StudentAnswers_Question
ON StudentAnswers (QuestionId, ResultId);

CREATE INDEX IX_TestResults_Instance
ON TestResults (InstanceId);

CREATE INDEX IX_Questions_Subject ON Questions (SubjectId);
COMMIT TRANSACTION;
GO

-- Verify the number of tables
SELECT COUNT(*) AS TotalTables
FROM sys.tables;
GO

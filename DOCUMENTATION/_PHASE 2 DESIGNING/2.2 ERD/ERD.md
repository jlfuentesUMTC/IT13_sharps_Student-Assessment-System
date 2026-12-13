# Student Assessment System

## Entity Relationship Diagram (ERD)

### Database Information

- Database Name: AssessmentDB

- DBMS: Microsoft SQL Server 2022

- Total Tables: 19

- Database Hosting: Somee

- Source: database/01_schema.sql

### Complete Entity Relationship Diagram

```mermaid
erDiagram
    Users {
        INT UserId PK
        NVARCHAR50 Username UK
        NVARCHAR100 PasswordHash
        NVARCHAR100 FullName
        NVARCHAR20 Role
        BIT IsActive
        DATETIME2 LastLogin
    }
    Students {
        INT StudentId PK
        INT UserId FK,UK
        NVARCHAR20 StudentNumber UK
        NVARCHAR50 LastName
        NVARCHAR50 FirstName
        NVARCHAR50 MiddleName
        NVARCHAR100 Email
        NVARCHAR20 ContactNo
        NVARCHAR200 Address
    }
    Teachers {
        INT TeacherId PK
        INT UserId FK,UK
        NVARCHAR50 Department
    }
    AcademicTerms {
        INT TermId PK
        NVARCHAR50 Name
        NVARCHAR20 AcademicYear
        DATE StartDate
        DATE EndDate
        BIT IsCurrent
    }
    Subjects {
        INT SubjectId PK
        NVARCHAR20 Code UK
        NVARCHAR100 Title
        NVARCHAR300 Description
        INT Units
    }
    Sections {
        INT SectionId PK
        INT SubjectId FK
        INT TermId FK
        NVARCHAR30 SectionName
    }
    SectionStudents {
        INT SectionId PK,FK
        INT StudentId PK,FK
    }
    TeacherAssignments {
        INT SectionId PK,FK
        INT TeacherId FK
    }
    Topics {
        INT TopicId PK
        INT SubjectId FK
        NVARCHAR60 Name
        NVARCHAR200 Description
    }
    Questions {
        INT QuestionId PK
        INT TopicId FK
        INT CreatedBy FK
        NVARCHAR_MAX QuestionText
        NVARCHAR30 QuestionType
        NVARCHAR10 Difficulty
        NVARCHAR15 CognitiveLevel
        DECIMAL Points
        NVARCHAR260 ImagePath
        BIT IsActive
    }
    QuestionChoices {
        INT ChoiceId PK
        INT QuestionId FK
        NVARCHAR500 ChoiceText
        BIT IsCorrect
        TINYINT DisplayOrder
    }
    Tests {
        INT TestId PK
        INT SubjectId FK
        INT CreatedBy FK
        NVARCHAR150 Title
        NVARCHAR300 Description
        NVARCHAR15 TestType
        INT DurationMinutes
        DECIMAL PassingScore
        NVARCHAR_MAX Instructions
        NVARCHAR15 Status
        DATETIME2 UpdatedAt
    }
    TestQuestions {
        INT TestId PK,FK
        INT QuestionId PK,FK
        DECIMAL Points
        INT DisplayOrder
    }
    TestInstances {
        INT InstanceId PK
        INT TestId FK
        INT SectionId FK
        DATETIME2 StartTime
        DATETIME2 EndTime
        BIT RandomizeQuestions
        BIT RandomizeChoices
        BIT ShowCorrectAnswers
        BIT AllowReview
        NVARCHAR15 Status
    }
    TestResults {
        INT ResultId PK
        INT InstanceId FK
        INT StudentId FK
        DECIMAL RawScore
        DECIMAL TotalPoints
        DECIMAL Percentage
        NVARCHAR2 LetterGrade
        BIT Passed
        DATETIME2 StartedAt
        DATETIME2 SubmittedAt
    }
    StudentAnswers {
        INT AnswerId PK
        INT ResultId FK
        INT QuestionId FK
        INT ChoiceId FK
        BIT IsCorrect
        DECIMAL PointsEarned
    }
    QuestionStatistics {
        INT StatId PK
        INT TestId FK
        INT QuestionId FK
        INT ResponseCount
        DECIMAL DifficultyIndex
        DECIMAL DiscriminationIndex
        NVARCHAR30 Interpretation
        DATETIME2 ComputedAt
    }
    GradingScales {
        INT ScaleId PK
        NVARCHAR2 Letter
        DECIMAL MinPercent
        DECIMAL MaxPercent
    }
    SystemSettings {
        NVARCHAR50 SettingKey PK
        NVARCHAR100 SettingValue
    }
    Users ||--o| Students : has
    Users ||--o| Teachers : has
    Users ||--o{ Questions : creates
    Users ||--o{ Tests : creates
    AcademicTerms ||--o{ Sections : contains
    Subjects ||--o{ Sections : contains
    Subjects ||--o{ Topics : contains
    Subjects ||--o{ Tests : includes
    Sections ||--o{ SectionStudents : enrolls
    Students ||--o{ SectionStudents : belongs_to
    Sections ||--o| TeacherAssignments : assigned
    Teachers ||--o{ TeacherAssignments : teaches
    Topics ||--o{ Questions : contains
    Questions ||--o{ QuestionChoices : provides
    Tests ||--o{ TestQuestions : contains
    Questions ||--o{ TestQuestions : included_in
    Tests ||--o{ TestInstances : schedules
    Sections ||--o{ TestInstances : receives
    TestInstances ||--o{ TestResults : produces
    Students ||--o{ TestResults : submits
    TestResults ||--o{ StudentAnswers : contains
    Questions ||--o{ StudentAnswers : answered
    QuestionChoices |o--o{ StudentAnswers : selected
    Tests ||--o{ QuestionStatistics : analyzes
    Questions ||--o{ QuestionStatistics : measured
```

### Database Modules

| Module | Tables | Count |
|---|---|---:|
| User Management | Users, Students, Teachers | 3 |
| Academic Management | AcademicTerms, Subjects, Sections, SectionStudents, TeacherAssignments | 5 |
| Question Bank | Topics, Questions, QuestionChoices | 3 |
| Assessment Management | Tests, TestQuestions, TestInstances, TestResults, StudentAnswers, QuestionStatistics | 6 |
| System Configuration | GradingScales, SystemSettings | 2 |
| Total | | 19 |

### Key Legend

- PK: Primary Key

- FK: Foreign Key

- UK: Unique Key

- One-to-one: One record is associated with at most one related record.

- One-to-many: One record may have multiple related records.

- Many-to-many: Implemented through junction tables.

### Composite Primary Keys

| Table | Composite Primary Key |
|---|---|
| SectionStudents | SectionId, StudentId |
| TestQuestions | TestId, QuestionId |

### Composite Unique Constraints

| Table | Unique Columns |
|---|---|
| Sections | SubjectId, TermId, SectionName |
| TestResults | InstanceId, StudentId |
| StudentAnswers | ResultId, QuestionId |

### Nullable Attributes

| Table | Nullable Columns |
|---|---|
| Users | LastLogin |
| Students | MiddleName, Email, ContactNo, Address |
| Teachers | Department |
| Subjects | Description |
| Topics | Description |
| Questions | ImagePath |
| Tests | Description, Instructions |
| StudentAnswers | ChoiceId |
| QuestionStatistics | Interpretation |

A nullable ChoiceId allows the system to record unanswered questions.

### Decimal Precision

| Table | Columns | SQL Data Type |
|---|---|---|
| Questions | Points | DECIMAL(5,2) |
| Tests | PassingScore | DECIMAL(5,2) |
| TestQuestions | Points | DECIMAL(5,2) |
| TestResults | RawScore, TotalPoints | DECIMAL(7,2) |
| TestResults | Percentage | DECIMAL(5,2) |
| StudentAnswers | PointsEarned | DECIMAL(5,2) |
| QuestionStatistics | DifficultyIndex, DiscriminationIndex | DECIMAL(6,4) |
| GradingScales | MinPercent, MaxPercent | DECIMAL(5,2) |

### Cascade Deletion Rules

| Parent Table | Child Table |
|---|---|
| Questions | QuestionChoices |
| Tests | TestQuestions |
| TestResults | StudentAnswers |

All other foreign keys use the default SQL Server

NO ACTION behavior.

### Database Indexes

| Index | Table | Columns |
|---|---|---|
| IX_StudentAnswers_Question | StudentAnswers | QuestionId, ResultId |
| IX_TestResults_Instance | TestResults | InstanceId |

These indexes support efficient retrieval of assessment

results and item analysis records.

### Database Normalization

The database is designed around Third Normal Form (3NF)

principles by separating user accounts, academic records,

questions, assessments, student responses, and system

configuration into related tables.

Junction tables resolve many-to-many relationships and

reduce unnecessary duplication.

Stored assessment totals and question statistics are

derived values retained for assessment processing and

reporting.

### System Configuration Tables

GradingScales and SystemSettings are independent

configuration tables.

They are accessed by application logic and do not have

direct foreign key relationships with other tables.

### Implementation Reference

This ERD represents the 19 tables defined in the current

01_schema.sql implementation.

The SQL schema remains the authoritative source for

data types, constraints, default values, and relationships.

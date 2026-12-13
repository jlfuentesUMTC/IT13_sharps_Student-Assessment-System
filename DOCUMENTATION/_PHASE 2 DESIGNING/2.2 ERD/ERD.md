\# Student Assessment System

\## Entity Relationship Diagram (ERD)



\### Database Information



\- Database Name: AssessmentDB

\- DBMS: Microsoft SQL Server 2022

\- Total Tables: 19

\- Database Hosting: Somee

\- Source: database/01\_schema.sql



\### Complete Entity Relationship Diagram



```mermaid

erDiagram



&#x20;   Users {

&#x20;       INT UserId PK

&#x20;       NVARCHAR50 Username UK

&#x20;       NVARCHAR100 PasswordHash

&#x20;       NVARCHAR100 FullName

&#x20;       NVARCHAR20 Role

&#x20;       BIT IsActive

&#x20;       DATETIME2 LastLogin

&#x20;   }



&#x20;   Students {

&#x20;       INT StudentId PK

&#x20;       INT UserId FK,UK

&#x20;       NVARCHAR20 StudentNumber UK

&#x20;       NVARCHAR50 LastName

&#x20;       NVARCHAR50 FirstName

&#x20;       NVARCHAR50 MiddleName

&#x20;       NVARCHAR100 Email

&#x20;       NVARCHAR20 ContactNo

&#x20;       NVARCHAR200 Address

&#x20;   }



&#x20;   Teachers {

&#x20;       INT TeacherId PK

&#x20;       INT UserId FK,UK

&#x20;       NVARCHAR50 Department

&#x20;   }



&#x20;   AcademicTerms {

&#x20;       INT TermId PK

&#x20;       NVARCHAR50 Name

&#x20;       NVARCHAR20 AcademicYear

&#x20;       DATE StartDate

&#x20;       DATE EndDate

&#x20;       BIT IsCurrent

&#x20;   }



&#x20;   Subjects {

&#x20;       INT SubjectId PK

&#x20;       NVARCHAR20 Code UK

&#x20;       NVARCHAR100 Title

&#x20;       NVARCHAR300 Description

&#x20;       INT Units

&#x20;   }



&#x20;   Sections {

&#x20;       INT SectionId PK

&#x20;       INT SubjectId FK

&#x20;       INT TermId FK

&#x20;       NVARCHAR30 SectionName

&#x20;   }



&#x20;   SectionStudents {

&#x20;       INT SectionId PK,FK

&#x20;       INT StudentId PK,FK

&#x20;   }



&#x20;   TeacherAssignments {

&#x20;       INT SectionId PK,FK

&#x20;       INT TeacherId FK

&#x20;   }



&#x20;   Topics {

&#x20;       INT TopicId PK

&#x20;       INT SubjectId FK

&#x20;       NVARCHAR60 Name

&#x20;       NVARCHAR200 Description

&#x20;   }



&#x20;   Questions {

&#x20;       INT QuestionId PK

&#x20;       INT TopicId FK

&#x20;       INT CreatedBy FK

&#x20;       NVARCHAR\_MAX QuestionText

&#x20;       NVARCHAR30 QuestionType

&#x20;       NVARCHAR10 Difficulty

&#x20;       NVARCHAR15 CognitiveLevel

&#x20;       DECIMAL Points

&#x20;       NVARCHAR260 ImagePath

&#x20;       BIT IsActive

&#x20;   }



&#x20;   QuestionChoices {

&#x20;       INT ChoiceId PK

&#x20;       INT QuestionId FK

&#x20;       NVARCHAR500 ChoiceText

&#x20;       BIT IsCorrect

&#x20;       TINYINT DisplayOrder

&#x20;   }



&#x20;   Tests {

&#x20;       INT TestId PK

&#x20;       INT SubjectId FK

&#x20;       INT CreatedBy FK

&#x20;       NVARCHAR150 Title

&#x20;       NVARCHAR300 Description

&#x20;       NVARCHAR15 TestType

&#x20;       INT DurationMinutes

&#x20;       DECIMAL PassingScore

&#x20;       NVARCHAR\_MAX Instructions

&#x20;       NVARCHAR15 Status

&#x20;       DATETIME2 UpdatedAt

&#x20;   }



&#x20;   TestQuestions {

&#x20;       INT TestId PK,FK

&#x20;       INT QuestionId PK,FK

&#x20;       DECIMAL Points

&#x20;       INT DisplayOrder

&#x20;   }



&#x20;   TestInstances {

&#x20;       INT InstanceId PK

&#x20;       INT TestId FK

&#x20;       INT SectionId FK

&#x20;       DATETIME2 StartTime

&#x20;       DATETIME2 EndTime

&#x20;       BIT RandomizeQuestions

&#x20;       BIT RandomizeChoices

&#x20;       BIT ShowCorrectAnswers

&#x20;       BIT AllowReview

&#x20;       NVARCHAR15 Status

&#x20;   }



&#x20;   TestResults {

&#x20;       INT ResultId PK

&#x20;       INT InstanceId FK

&#x20;       INT StudentId FK

&#x20;       DECIMAL RawScore

&#x20;       DECIMAL TotalPoints

&#x20;       DECIMAL Percentage

&#x20;       NVARCHAR2 LetterGrade

&#x20;       BIT Passed

&#x20;       DATETIME2 StartedAt

&#x20;       DATETIME2 SubmittedAt

&#x20;   }



&#x20;   StudentAnswers {

&#x20;       INT AnswerId PK

&#x20;       INT ResultId FK

&#x20;       INT QuestionId FK

&#x20;       INT ChoiceId FK

&#x20;       BIT IsCorrect

&#x20;       DECIMAL PointsEarned

&#x20;   }



&#x20;   QuestionStatistics {

&#x20;       INT StatId PK

&#x20;       INT TestId FK

&#x20;       INT QuestionId FK

&#x20;       INT ResponseCount

&#x20;       DECIMAL DifficultyIndex

&#x20;       DECIMAL DiscriminationIndex

&#x20;       NVARCHAR30 Interpretation

&#x20;       DATETIME2 ComputedAt

&#x20;   }



&#x20;   GradingScales {

&#x20;       INT ScaleId PK

&#x20;       NVARCHAR2 Letter

&#x20;       DECIMAL MinPercent

&#x20;       DECIMAL MaxPercent

&#x20;   }



&#x20;   SystemSettings {

&#x20;       NVARCHAR50 SettingKey PK

&#x20;       NVARCHAR100 SettingValue

&#x20;   }



&#x20;   Users ||--o| Students : has

&#x20;   Users ||--o| Teachers : has

&#x20;   Users ||--o{ Questions : creates

&#x20;   Users ||--o{ Tests : creates



&#x20;   AcademicTerms ||--o{ Sections : contains

&#x20;   Subjects ||--o{ Sections : contains

&#x20;   Subjects ||--o{ Topics : contains

&#x20;   Subjects ||--o{ Tests : includes



&#x20;   Sections ||--o{ SectionStudents : enrolls

&#x20;   Students ||--o{ SectionStudents : belongs\_to



&#x20;   Sections ||--o| TeacherAssignments : assigned

&#x20;   Teachers ||--o{ TeacherAssignments : teaches



&#x20;   Topics ||--o{ Questions : contains

&#x20;   Questions ||--o{ QuestionChoices : provides



&#x20;   Tests ||--o{ TestQuestions : contains

&#x20;   Questions ||--o{ TestQuestions : included\_in



&#x20;   Tests ||--o{ TestInstances : schedules

&#x20;   Sections ||--o{ TestInstances : receives



&#x20;   TestInstances ||--o{ TestResults : produces

&#x20;   Students ||--o{ TestResults : submits



&#x20;   TestResults ||--o{ StudentAnswers : contains

&#x20;   Questions ||--o{ StudentAnswers : answered

&#x20;   QuestionChoices |o--o{ StudentAnswers : selected



&#x20;   Tests ||--o{ QuestionStatistics : analyzes

&#x20;   Questions ||--o{ QuestionStatistics : measured

```



\### Database Modules



| Module | Tables | Count |

|---|---|---:|

| User Management | Users, Students, Teachers | 3 |

| Academic Management | AcademicTerms, Subjects, Sections, SectionStudents, TeacherAssignments | 5 |

| Question Bank | Topics, Questions, QuestionChoices | 3 |

| Assessment Management | Tests, TestQuestions, TestInstances, TestResults, StudentAnswers, QuestionStatistics | 6 |

| System Configuration | GradingScales, SystemSettings | 2 |

| Total | | 19 |



\### Key Legend



\- PK: Primary Key

\- FK: Foreign Key

\- UK: Unique Key

\- One-to-one: One record is associated with at most one related record.

\- One-to-many: One record may have multiple related records.

\- Many-to-many: Implemented through junction tables.



\### Composite Primary Keys



| Table | Composite Primary Key |

|---|---|

| SectionStudents | SectionId, StudentId |

| TestQuestions | TestId, QuestionId |



\### Composite Unique Constraints



| Table | Unique Columns |

|---|---|

| Sections | SubjectId, TermId, SectionName |

| TestResults | InstanceId, StudentId |

| StudentAnswers | ResultId, QuestionId |



\### Nullable Attributes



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



\### Decimal Precision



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



\### Cascade Deletion Rules



| Parent Table | Child Table |

|---|---|

| Questions | QuestionChoices |

| Tests | TestQuestions |

| TestResults | StudentAnswers |



All other foreign keys use the default SQL Server

NO ACTION behavior.



\### Database Indexes



| Index | Table | Columns |

|---|---|---|

| IX\_StudentAnswers\_Question | StudentAnswers | QuestionId, ResultId |

| IX\_TestResults\_Instance | TestResults | InstanceId |



These indexes support efficient retrieval of assessment

results and item analysis records.



\### Database Normalization



The database is designed around Third Normal Form (3NF)

principles by separating user accounts, academic records,

questions, assessments, student responses, and system

configuration into related tables.



Junction tables resolve many-to-many relationships and

reduce unnecessary duplication.



Stored assessment totals and question statistics are

derived values retained for assessment processing and

reporting.



\### System Configuration Tables



GradingScales and SystemSettings are independent

configuration tables.



They are accessed by application logic and do not have

direct foreign key relationships with other tables.



\### Implementation Reference



This ERD represents the 19 tables defined in the current

01\_schema.sql implementation.



The SQL schema remains the authoritative source for

data types, constraints, default values, and relationships.


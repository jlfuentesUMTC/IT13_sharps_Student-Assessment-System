# Student Assessment System - Database Documentation

## 1. Database Overview

| Property | Details |
|---|---|
| Database Name | AssessmentDB |
| Database Engine | Microsoft SQL Server 2022 |
| Hosting Provider | Somee |
| Total Tables | 19 |
| Database Model | Relational |
| Design Approach | Third Normal Form (3NF) principles |
| Database Access | ADO.NET |

## 2. Database Scripts

The database scripts are located in:

StudentAssessmentSystem/database/

| File | Purpose |
|---|---|
| 01_schema.sql | Creates the database tables, constraints, and indexes |
| 02_seed.sql | Populates the database with demonstration data |
| 03_checks.sql | Verifies database records, assessment results, and item statistics |

## 3. Database Tables

### User Management

- Users

- Students

- Teachers

### Academic Management

- AcademicTerms

- Subjects

- Sections

- SectionStudents

- TeacherAssignments

### Question Bank

- Topics

- Questions

- QuestionChoices

### Assessment Management

- Tests

- TestQuestions

- TestInstances

- TestResults

- StudentAnswers

- QuestionStatistics

### System Configuration

- GradingScales

- SystemSettings

## 4. Seed Dataset

| Record | Quantity |
|---|---:|
| Users | 63 |
| Administrators | 1 |
| Teachers | 2 |
| Students | 60 |
| Sections | 2 |
| Questions | 20 |
| Question Choices | 80 |
| Tests | 2 |
| Test Instances | 3 |
| Seeded Test Results | 60 |
| Seeded Student Answers | 1200 |

### Section Distribution

| Section | Students |
|---|---:|
| BSIT 1-A | 36 |
| BSIT 1-B | 24 |
| Total | 60 |

## 5. Live Demo Quiz

| Setting | Value |
|---|---|
| Title | Quiz - Live Demo |
| Section | BSIT 1-A |
| Questions | 5 |
| Total Points | 5 |
| Duration | 15 minutes |
| Passing Score | 75% |
| Randomize Questions | No |
| Randomize Choices | No |
| Show Correct Answers | Yes |
| Allow Review | Yes |

The live demo quiz is intended for manual submission

and scoring verification.

No student submissions are automatically generated

for this quiz by the seed script.

## 6. Live Submission Verification

A live quiz submission was performed using the

student application on December 13, 2026.

| Measurement | Result |
|---|---|
| Raw Score | 4/5 |
| Percentage | 80% |
| Letter Grade | C |
| Passing Status | Passed |
| Correct Answers | 4 |
| Incorrect Answers | 1 |
| Unanswered | 0 |
| Database Score Verification | MATCH |

The application result matched the records stored

in TestResults and StudentAnswers.

### Database Counts After Live Testing

| Record | Quantity |
|---|---:|
| TestResults | 61 |
| StudentAnswers | 1205 |

## 7. Statistical Verification

The database verification script calculates:

- Item Difficulty Index (P)

- Item Discrimination Index (D)

- Upper and lower 27% groups

- Section respondent counts

- Minimum sample size classification

- Saved assessment score consistency

Statistical queries are filtered by examination

to prevent unrelated quiz results from affecting

the Midterm Exam analysis.

## 8. Sample Size Verification

| Section | Respondents | Reliability Warning |
|---|---:|---|
| BSIT 1-A | 36 | Hidden |
| BSIT 1-B | 24 | Visible |
| All Sections | 60 | Hidden |

The minimum recommended sample size is 30 respondents.

## 9. Database Security and Integrity

- Password hashes are stored instead of plain-text passwords.

- Primary keys uniquely identify database records.

- Foreign keys maintain referential integrity.

- Unique constraints prevent duplicate records.

- Composite keys support junction tables.

- Database indexes support assessment queries.

- Seed protection prevents accidental reseeding.

- Database credentials must not be committed to GitHub.

## 10. Database Installation

For a new, empty database only:

1. Execute 01_schema.sql.

2. Execute 02_seed.sql.

3. Execute 03_checks.sql.

4. Configure the application database connection.

5. Build and run the application.

WARNING:

Do not execute 01_schema.sql against the existing

cloud database because it drops existing tables.

Do not execute 02_seed.sql against a populated database.

The 03_checks.sql script is read-only and may be used

to verify existing database records.

## 11. Entity Relationship Diagram

The complete ERD is available here:

[Entity Relationship Diagram](../../2.2%20ERD/ERD.md)

## 12. Database Backup

A database backup should be prepared before any

destructive schema changes or database restoration.

Backup availability and restoration must be verified

before final project submission.

## 13. Verification Status

- Database connectivity: Verified

- Live quiz creation: Verified

- Live examination submission: Verified

- Student answer persistence: Verified

- Application and SQL score comparison: Verified

- Under-30 respondent warning: Verified

- Full 20-item statistical comparison: Pending

- Fresh database seed execution: Pending

- Database backup and restoration: Pending

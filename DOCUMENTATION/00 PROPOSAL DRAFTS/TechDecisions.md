# Technical Decisions

## 1. Project Information

| Property | Details |
|---|---|
| Project | Student Assessment System with Item Analysis |
| Course | IT 13 |
| Application Type | Desktop Application |
| Original Decision Date | November 23, 2026 |
| Documentation Update | December 13, 2026 |

## 2. Development Platform

| Component | Standard |
|---|---|
| IDE | Visual Studio 2022 Community |
| Framework | .NET Framework 4.8 |
| Programming Language | C# 7.3 |
| User Interface | Windows Forms |
| Platform Target | AnyCPU |
| Architecture | Layered Architecture |
| Version Control | Git and GitHub |

All members must use the agreed framework and package versions.
Upgrades require team approval.

## 3. Application Architecture

| Project | Responsibility |
|---|---|
| App.UI | Windows Forms and user interaction |
| App.BLL | Business logic, scoring, authentication and statistics |
| App.DAL | Database connections and repositories |
| App.Models | Domain models and data structures |
| App.Tests | Automated unit testing |

The application separates presentation, business logic,
data access, and domain models to improve maintainability.

## 4. Database Configuration

| Component | Decision |
|---|---|
| Database Engine | Microsoft SQL Server 2022 |
| Verified Cloud Version | RTM-CU28 (KB5125472) |
| Database Name | AssessmentDB |
| Cloud Hosting | Somee |
| Database Management | SQL Server Management Studio |
| Data Access | ADO.NET |
| Data Access Pattern | Repository Pattern |
| Total Tables | 19 |
| Foreign Key Relationships | 25 |
| Database Design | Third Normal Form principles |
| Configuration | App.config and ConnectionStrings.config |
| Backup Format | SQL scripts and SQL Server .bak |

SQL Server Express may be used for local development
and isolated database restoration testing.

Cloud database credentials must remain outside publicly
committed source files.

The actual cloud connection authentication configuration
must be verified without exposing credentials.

## 5. NuGet Package Versions

| Package | Version | Purpose |
|---|---|---|
| BCrypt.Net-Next | 4.2.0 | Password hashing |
| NUnit | 5.0.0 | Unit testing |
| NUnit3TestAdapter | 6.3.1 | Test discovery and execution |
| Microsoft.NET.Test.Sdk | 18.12.0 | Testing infrastructure |
| Microsoft.CodeCoverage | 18.12.0 | Code coverage |
| Microsoft.Testing.Platform | 2.4.1 | Testing platform |
| Microsoft.Testing.Platform.MSBuild | 2.4.1 | Build integration |
| Microsoft.Testing.Extensions.Telemetry | 2.4.1 | Test infrastructure |
| Microsoft.Testing.Extensions.TrxReport.Abstractions | 2.4.1 | Test reporting |
| Microsoft.Testing.Extensions.VSTestBridge | 2.4.1 | Test platform integration |
| Microsoft.TestPlatform.AdapterUtilities | 18.10.1 | Test adapter utilities |
| Microsoft.TestPlatform.ObjectModel | 18.9.0 | Test platform models |
| Microsoft.ApplicationInsights | 2.23.0 | Supporting dependency |
| System.Buffers | 4.6.1 | Buffer operations |
| System.Memory | 4.6.3 | Memory operations |
| System.Numerics.Vectors | 4.6.1 | Numeric operations |
| System.Runtime.CompilerServices.Unsafe | 6.1.2 | Runtime dependency |
| System.Collections.Immutable | 10.0.0 | Immutable collections |
| System.Diagnostics.DiagnosticSource | 6.0.0 | Diagnostics |
| System.Reflection.Metadata | 8.0.0 | Metadata operations |
| System.Threading.Tasks.Extensions | 4.6.3 | Task extensions |
| System.ValueTuple | 4.6.2 | Tuple support |

Package versions are based on the existing packages.config
files. No package upgrades are introduced by this document.

## 6. User Interface Decisions

- Use native Windows Forms controls.
- Use System.Windows.Forms.DataVisualization for charts.
- Use RichTextBox for rich text requirements.
- Avoid unnecessary third-party UI frameworks.
- Maintain consistent navigation and visual styling.
- PDF printing and CSV export remain optional features.

## 7. Statistical Rules

### 7.1 Difficulty Index (P)

P = Number of correct responses / Total responses

| Difficulty Index | Interpretation |
|---|---|
| P > 0.75 | Easy |
| 0.25 <= P <= 0.75 | Average |
| P < 0.25 | Difficult |

### 7.2 Upper and Lower Groups

- Use the highest-scoring 27% of respondents.
- Use the lowest-scoring 27% of respondents.
- Rank respondents according to their total assessment scores.
- Apply consistent rounding and tie-breaking rules.

### 7.3 Discrimination Index (D)

D = (Upper group correct / Group size)
    - (Lower group correct / Group size)

| Discrimination Index | Interpretation |
|---|---|
| D >= 0.40 | Very Good |
| 0.30 <= D < 0.40 | Good |
| 0.20 <= D < 0.30 | Marginal |
| D < 0.20 | Poor |

### 7.4 Item Recommendations

| Discrimination Index | Recommendation |
|---|---|
| D >= 0.30 | Retain |
| 0.20 <= D < 0.30 | Revise |
| D < 0.20 | Discard |

### 7.5 Standard Deviation

Use population standard deviation.

Population variance = Sum of squared deviations / N

Population standard deviation = Square root of population variance

The denominator is N, not N - 1, because the analysis
describes the available assessment respondent population.

### 7.6 Percentiles

- Percentile rank uses the number of scores below the target
  plus half the number of equal scores, divided by N.
- Multiply the result by 100.
- Percentile values use the nearest-rank method.

### 7.7 Sample Size and Precision

- Display a reliability warning when respondents are fewer than 30.
- Handle zero responses without division-by-zero errors.
- Display difficulty indices to two decimal places.
- Display discrimination indices to three decimal places.
- Preserve calculation precision before display formatting.

## 8. Grading Scale

| Grade | Percentage |
|---|---|
| A | 90.00 - 100.00 |
| B | 85.00 - 89.99 |
| C | 80.00 - 84.99 |
| D | 75.00 - 79.99 |
| F | 0.00 - 74.99 |

The default passing percentage is 75%.

## 9. Database Security and Coding Standards

- Store password hashes using BCrypt.
- Use parameterized SQL statements.
- Do not concatenate untrusted input into SQL queries.
- Do not commit database passwords or private connection strings.
- Use primary keys and foreign keys to maintain integrity.
- Use transactions for related database operations.
- Handle exceptions using friendly messages and logging.
- Use PascalCase for classes and methods.
- Use camelCase for local variables.
- Maintain one primary class per source file.

## 10. Database Scripts

| Script | Purpose |
|---|---|
| 01_schema.sql | Creates tables, constraints and indexes |
| 02_seed.sql | Populates a fresh database |
| 03_checks.sql | Performs read-only database verification |

The seed script includes:

- 60 students
- 2 teachers
- 1 administrator
- 20 questions
- 80 question choices
- 60 historical assessment results
- 1200 historical student answers
- One additional live demonstration quiz

The live quiz does not contain automatically generated
student submissions.

Never execute the schema or seed scripts against the
existing populated cloud database.

## 11. Git Collaboration

- Preserve individual feature branches.
- Integrate completed contributions through Git.
- Review changes before committing.
- Avoid force-pushing shared branches.
- Do not commit generated build files or private credentials.
- Submit integrated work through a pull request.

## 12. Laptop Verification

| Member | VS and .NET | SQL | DB Connection | BCrypt | Charts | NUnit | Git |
|---|---|---|---|---|---|---|---|
| JL | Pending | Pending | Pending | Pending | Pending | Pending | Pending |
| Jedmarr | Verified | Verified | Verified | Pending | Pending | Pending | Verified |
| Joenard | Pending | Pending | Pending | Pending | Pending | Pending | Pending |
| Harry | Pending | Pending | Pending | Pending | Pending | Pending | Pending |
| Mix | Pending | Pending | Pending | Pending | Pending | Pending | Pending |

Pending means that individual verification evidence has
not yet been recorded in this document.

## 13. Integration Verification

| Verification | Status |
|---|---|
| Database connectivity | Verified |
| Live quiz creation | Verified |
| Live student submission | Verified |
| Student answer persistence | Verified |
| Saved score consistency | Verified |
| Under-30 respondent warning | Verified |
| ERD entity count | Verified: 19 |
| ERD relationship count | Verified: 25 |
| Package version inspection | Verified |
| Complete seed script restoration | Verified by Git comparison |
| Full 20-item statistical comparison | Pending |
| Fresh database seed execution | Pending |
| Database backup and restoration | Pending |
| Final integration build | Pending |
| Final NUnit execution | Pending |
| Final pull request | Pending |

## 14. Team Reminders

- Use the agreed tools and versions.
- Keep C# at version 7.3.
- Restore the existing NuGet packages without unnecessary upgrades.
- Report development environment problems to the team.
- Protect database credentials.
- Verify all required functionality before final submission.

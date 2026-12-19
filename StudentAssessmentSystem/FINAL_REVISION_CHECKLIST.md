# IT13 Student Assessment System - Final Revision Checklist

## Revision scope completed

- Student test-taking security, violation tracking, automatic submission, results, review, and history.
- Database-backed Question Bank CRUD with choices, images, points, and validation.
- Database-backed test creation, question selection, assignment, schedules, and administration.
- Admin CRUD for users, terms, subjects, sections, students, teachers, enrollments, and assignments.
- Database-backed Admin, Teacher, and Student dashboards.
- Database-backed Topic Management and Global Assessment Rules.
- Item Analysis filtering, P/D statistics, distractor results, and class-performance analytics.
- Database-backed reports with Print Preview, Microsoft Print to PDF, and CSV export.
- Real password changes and SQL Server connection, backup, and restore workflows.
- Removal of fixed dashboard/report/test data, plaintext demo accounts, and fake success actions.

## Automated verification

Run from `StudentAssessmentSystem`:

```powershell
& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' `
  'StudentAssessmentSystem.slnx' /t:Build /p:Configuration=Debug /verbosity:minimal

& 'C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\Extensions\TestPlatform\vstest.console.exe' `
  'App.Tests\bin\Debug\App.Tests.dll'
```

Expected result at handover: the complete solution builds with no errors and all 49 NUnit tests pass.

## Database deployment checks

No production or Somee database script was executed while implementing these revisions.

Before demonstration or deployment:

1. Create and verify a current database backup.
2. Run `database/04_feedback_revisions.sql` once against the intended existing `AssessmentDB`.
3. Confirm the application connection string targets the intended server and database.
4. Run `database/03_checks.sql` in SQL Server Management Studio.
5. Confirm record counts, saved-score checks, and the P/D results return expected values.
6. Test backup and restore only with an account and SQL host that permit `BACKUP DATABASE` and `RESTORE DATABASE`.

## Manual UI acceptance checks

1. Sign in separately as Admin, Teacher, and Student using database accounts.
2. Admin: create/edit users and academic records, assign teachers/students, and save global rules.
3. Teacher: create questions, create and assign a test, open/close a session, and view reports.
4. Student: take and submit an assigned test, then review results and performance history.
5. Verify exam-security warnings and automatic submission after the configured violation limit.
6. Generate a teacher and student report; test Print Preview, PDF, and CSV output.
7. Resize major pages and confirm grids, cards, scrolling, and headers remain readable.

## Git handover

- Working branch: `codex/harry-ui-revisions`.
- Integration baseline: `origin/feature/jedmarr-final-integration` after merged PR #13.
- Do not add the nested clone `../IT13_sharps_Student-Assessment-System/` or generated `App.UI/output/` files.
- Review commits and open a pull request into the team-selected integration branch only after manual database/UI acceptance.

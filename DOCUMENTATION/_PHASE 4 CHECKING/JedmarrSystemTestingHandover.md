# Student Assessment System - Final Testing Handover

## 1. Testing Information

- Date: December 14, 2026
- Prepared by: Jedmarr Forro
- Branch: feature/jedmarr-final-system-test
- Integration baseline: b8c2be1
- Framework: .NET Framework 4.8
- Development environment: Visual Studio 2026
- Testing database: AssessmentDB_ManualTest
- Overall milestone progress: 9/14 (64.29%)

## 2. Completed Technical Verification

| Task | Result |
|---|---|
| Integrated source synchronization | Passed |
| Local SQL Server verification | Passed |
| Local database backup verification | Passed |
| Somee logical backup and local restoration | Passed |
| Local database migration | Passed |
| Migration repeatability testing | Passed |
| Somee database migration | Passed |
| Database record count preservation | Passed |
| Database foreign key verification | Passed |
| Integrated solution compilation | 5/5 projects passed |
| Automated NUnit testing - Joenard | 49/49 passed |
| Automated NUnit testing - Jedmarr | 49/49 passed |
| Runtime configuration verification | Passed |
| Application startup | Passed |

## 3. Database Migration Results

The Teachers table was extended with:

| Column | Data Type | Nullable |
|---|---|---|
| EmployeeNo | NVARCHAR(20) | Yes |
| Email | NVARCHAR(100) | Yes |
| ContactNo | NVARCHAR(20) | Yes |

Post-migration verification confirmed:

- 19 database tables.
- 25 foreign key constraints.
- 1,605 existing records across all tables.
- 63 users.
- 60 students.
- 2 teachers.
- 61 test results.
- 1,205 student answers.
- Existing teacher records preserved.
- No disabled or untrusted foreign keys.
- Existing record counts preserved.

The migration was successfully applied to Somee.

Native Somee backup was unavailable due to hosting
permissions. A logical SQL export was created and
successfully restored into an isolated local database.

Record count verification does not constitute a
field-by-field comparison of every existing record.

## 4. Automated Testing Results

- Test runner: VSTest 18.11.0
- NUnit Adapter: 6.3.1
- Total tests: 49
- Passed: 49
- Failed: 0
- Skipped: 0
- Execution time: 5.3982 seconds

Coverage includes:

- Class statistics
- Difficulty index
- Discrimination index
- Distractor analysis
- Item analysis
- Grade scale boundaries
- Score calculation
- Student answer scoring
- Password management logic
- Database maintenance input validation
- Assessment configuration validation

Actual SQL backup and restoration operations are not
covered by the automated maintenance validation tests.

## 5. Manual Testing Progress

| Batch | Coverage | Status |
|---|---|---|
| 1 | Student dashboard and navigation | User-reported passed |
| 2 | Teacher functionality | User-reported passed |
| 3 | Student test-taking | User-reported passed |
| 4 | Admin management and configuration | User-reported passed |
| 5 | Password and database maintenance | Pending |

Accelerated batch progress: 4/5 (80%).

Application startup, initial authentication validation,
admin login, teacher login, and dashboard navigation
were additionally verified through screenshots.

Admin dashboard shortcuts: 7/7 passed.
Teacher dashboard shortcuts: 4/4 passed.

Independent SQL persistence verification remains pending.

## 6. Known Issues and Observations

| ID | Description | Severity |
|---|---|---|
| UI-001 | Generic validation message for empty login credentials | Minor |
| UI-002 | Limited User Management table height | Minor |
| UI-003 | Limited grading scale table height | Minor |
| UI-004 | Clipped database restoration warning | Moderate |
| UI-005 | Unnecessary database maintenance panel scrollbars | Minor |
| UI-006 | Password visibility state retained after logout | Minor |
| LOGIC-001 | Discard recommendations displayed for insufficient samples | Moderate |
| LOGIC-002 | Upper and lower discrimination groups overlap with one response | Moderate |
| UI-007 | Needs intervention label displayed for a passing lowest score | Minor |
| UI-008 | Incorrect singular grammar in item analysis messages | Minor |
| UI-009 | Test duplication mentioned but corresponding action not visible | Minor |

Total observations: 11.

These observations require review before final release.
No blocking defects have been confirmed during testing.

## 7. Remaining Tasks

- [ ] Complete password management testing.
- [ ] Inspect database maintenance implementation.
- [ ] Test actual application-based database backup.
- [ ] Test restoration using a disposable local database.
- [ ] Independently verify new student submissions in SQL.
- [ ] Verify administrative record persistence in SQL.
- [ ] Verify backend role-based authorization.
- [ ] Review and resolve recorded observations.
- [ ] Verify all professor revision requirements.
- [ ] Update ERD with revised teacher attributes.
- [ ] Update Class Diagram with current application classes.
- [ ] Finalize technical documentation.
- [ ] Rebuild and rerun automated tests after corrections.
- [ ] Complete final GitHub integration.

## 8. Instructions for Continuing Testing

1. Fetch the feature/jedmarr-final-system-test branch.
2. Configure a separate local SQL Server testing database.
3. Use a private ConnectionStrings.config file.
4. Apply the required database migration if necessary.
5. Rebuild the solution.
6. Run all 49 automated tests.
7. Continue with the remaining testing tasks.
8. Document any new defects and their resolutions.
9. Push verified corrections to an appropriate feature branch.

## 9. Safety Precautions

- Do not perform destructive tests against Somee.
- Do not execute the destructive schema script against
  an existing database.
- Do not commit private connection configuration files.
- Do not commit database backups containing user records.
- Inspect restoration implementation before executing it.
- Use isolated local databases for destructive testing.
- Do not merge unfinished revisions directly into main.

## 10. Handover Conclusion

The integrated application has successfully compiled,
passed all 49 automated tests, and completed four of
five accelerated manual testing batches.

The remaining member should complete outstanding
verification, resolve identified issues, and finalize
documentation before release approval.

This handover does not represent final production
acceptance.

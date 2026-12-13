# Sample-data Screen Audit

Baseline: a971b88; static source review of App.UI/Forms. Sample means displayed records are hardcoded, not a claim that all navigation is nonfunctional.

| Form | Status | Evidence |
|---|---|---|
| `QuestionBankForm` | Sample | Hardcoded question rows and filters |
| `TestCreationWizardForm` | Sample | Hardcoded selection and totals; Save reports Test saved (sample) |
| `TestListForm` | Sample | Hardcoded test rows |
| `TopicManagementForm` | Sample | Hardcoded topics and counts |
| `UserManagementForm` | Sample | Hardcoded accounts |
| `AcademicTermManagementForm` | Sample | Hardcoded semester rows |
| `SubjectManagementForm` | Sample | Hardcoded course catalog |
| `SectionManagementForm` | Sample | Hardcoded sections and enrollment lists |
| `StudentInformationForm` | Sample | Hardcoded student directory |
| `TeacherAssignmentForm` | Sample | Hardcoded teachers and sections |
| `AdminDashboardForm` | Sample | Fixed totals and activity rows |
| `TeacherDashboardForm` | Sample | Fixed counts and test rows |
| `StudentDashboardForm` | Sample | Fixed student identity and scores |
| `PerformanceHistoryForm` | Sample | Fixed score trend and summary |

All 14 required screens contain sample data. The wizard explicitly displays a sample save message. This is an audit only; no CRUD integration or UI replacement is included.

## Existing test-taking contract
`AvailableTest` exists. `ITestRepository.GetAvailableTests(studentId)` and `TestManager.GetAvailableTests(studentId)` implement the requested availability operation under a different name. `ScoringManager.GetStudentResults`, `GetStudentResult`, `BuildAnswers`, and `SubmitAttempt` support the workflow. `GetReviewAnswers(studentId, resultId)` is the ownership-scoped equivalent of optional GetAnswers(resultId). The exact PDF method names are not present; retain existing API unless the instructor requires literal names. Existing test-taking evidence is recorded in phase 4.

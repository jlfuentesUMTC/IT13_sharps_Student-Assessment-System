# Class Diagram

Baseline: a971b88 with Joenard's final documentation and backend compatibility updates. Source-derived class inventory and selected direct relationships. Split into two views for readability; framework classes are external. Private nested helpers are omitted; selected public method signatures are included.

## Domain, repositories and business logic

```mermaid
classDiagram
    class AnalysisSettings
    class AppServices
    class AttemptRepository
    class AuthManager
    class AuthResult
    class AvailableTest
    class ChoiceStatistic
    class ClassPerformanceManager
    class ClassPerformanceView
    class ClassStatistics
    class DifficultyCalculator
    class DiscriminationCalculator
    class FileLogger
    class GradeRange
    class GradeScale
    class HistogramBin
    class IAttemptRepository {
        <<interface>>
    }
    class IQuestionRepository {
        <<interface>>
    }
    class ITestRepository {
        <<interface>>
        +GetAvailableForStudent(int studentId) List~AvailableTest~
        +GetAvailableTests(int studentId) List~AvailableTest~
    }
    class IUserRepository {
        <<interface>>
    }
    class ItemAnalysisManager
    class ItemAnalysisResult
    class ItemAnalyzer
    class ItemResponse
    class ItemStatistic
    class MultipleChoiceQuestion
    class PercentileRow
    class Question
    class QuestionChoice
    class QuestionRepository
    class ScoreCalculator
    class ScoreResult
    class ScoringManager {
        +GetReviewAnswers(int studentId, int resultId) List~StudentAnswer~
    }
    class Section
    class StudentAnswer
    class Test
    class TestInstance
    class TestManager {
        +GetAvailableForStudent(int studentId) List~AvailableTest~
        +GetAvailableTests(int studentId) List~AvailableTest~
    }
    class TestRepository {
        +GetAvailableForStudent(int studentId) List~AvailableTest~
        +GetAvailableTests(int studentId) List~AvailableTest~
    }
    class TestResult
    class User
    class UserFactory
    class UserRepository
    AppServices ..> AuthManager
    AppServices ..> ClassPerformanceManager
    AppServices ..> ItemAnalysisManager
    AppServices ..> ScoringManager
    AppServices ..> TestManager
    AuthManager ..> IUserRepository
    ClassPerformanceManager ..> ClassPerformanceView
    ClassPerformanceManager ..> ClassStatistics
    ClassPerformanceManager ..> IAttemptRepository
    ClassPerformanceManager ..> IQuestionRepository
    DifficultyCalculator ..> AnalysisSettings
    DiscriminationCalculator ..> AnalysisSettings
    GradeScale ..> GradeRange
    IAttemptRepository <|.. AttemptRepository
    IQuestionRepository <|.. QuestionRepository
    ITestRepository <|.. TestRepository
    IUserRepository <|.. UserRepository
    ItemAnalysisManager ..> IAttemptRepository
    ItemAnalysisManager ..> IQuestionRepository
    ItemAnalysisManager ..> ItemAnalyzer
    ItemAnalysisResult ..> ItemStatistic
    ItemAnalyzer ..> AnalysisSettings
    ItemAnalyzer ..> DifficultyCalculator
    ItemAnalyzer ..> DiscriminationCalculator
    ItemAnalyzer ..> ItemAnalysisResult
    ItemAnalyzer ..> ItemResponse
    Question <|-- MultipleChoiceQuestion
    ScoreCalculator ..> GradeScale
    ScoreCalculator ..> ScoreResult
    ScoringManager ..> IAttemptRepository
    ScoringManager ..> IQuestionRepository
    ScoringManager ..> ScoreCalculator
    ScoringManager ..> StudentAnswer
    ScoringManager ..> TestResult
    TestManager ..> AvailableTest
    TestManager ..> IQuestionRepository
    TestManager ..> ITestRepository
    UserFactory ..> User
```

## Presentation and session

```mermaid
classDiagram
    class AcademicTermManagementForm
    class AdminDashboardForm
    class AnswerReviewForm
    class AppServices
    class AppSession
    class AvailableTest
    class AvailableTestsForm
    class BaseForm
    class CardPanel
    class ChangePasswordForm
    class ClassPerformanceForm
    class DatabaseManagementForm
    class Form
    class ItemAnalysisViewerForm
    class LoginForm
    class MainForm
    class PageForm
    class Panel
    class PerformanceHistoryForm
    class QuestionBankForm
    class QuestionEditorForm
    class ReportViewerForm
    class ResultSummaryForm
    class SampleData
    class SampleUser
    class SectionManagementForm
    class StatCard
    class StudentDashboardForm
    class StudentInformationForm
    class SubjectManagementForm
    class SystemConfigurationForm
    class TeacherAssignmentForm
    class TeacherDashboardForm
    class TestAdministrationPanelForm
    class TestAssignmentSettingsForm
    class TestCreationWizardForm
    class TestInstructionsForm
    class TestListForm
    class TestResultsForm
    class TestTakingForm
    class Theme
    class TopicManagementForm
    class UiFactory
    class UiHelper
    class UserManagementForm
    AnswerReviewForm ..> AppServices
    AppSession ..> AvailableTest
    AvailableTestsForm ..> AppServices
    BaseForm <|-- ChangePasswordForm
    BaseForm <|-- LoginForm
    BaseForm <|-- MainForm
    BaseForm <|-- PageForm
    BaseForm <|-- TestTakingForm
    CardPanel <|-- StatCard
    ClassPerformanceForm ..> AppServices
    Form <|-- BaseForm
    ItemAnalysisViewerForm ..> AppServices
    PageForm <|-- AcademicTermManagementForm
    PageForm <|-- AdminDashboardForm
    PageForm <|-- AnswerReviewForm
    PageForm <|-- AvailableTestsForm
    PageForm <|-- ClassPerformanceForm
    PageForm <|-- DatabaseManagementForm
    PageForm <|-- ItemAnalysisViewerForm
    PageForm <|-- PerformanceHistoryForm
    PageForm <|-- QuestionBankForm
    PageForm <|-- QuestionEditorForm
    PageForm <|-- ReportViewerForm
    PageForm <|-- ResultSummaryForm
    PageForm <|-- SectionManagementForm
    PageForm <|-- StudentDashboardForm
    PageForm <|-- StudentInformationForm
    PageForm <|-- SubjectManagementForm
    PageForm <|-- SystemConfigurationForm
    PageForm <|-- TeacherAssignmentForm
    PageForm <|-- TeacherDashboardForm
    PageForm <|-- TestAdministrationPanelForm
    PageForm <|-- TestAssignmentSettingsForm
    PageForm <|-- TestCreationWizardForm
    PageForm <|-- TestInstructionsForm
    PageForm <|-- TestListForm
    PageForm <|-- TestResultsForm
    PageForm <|-- TopicManagementForm
    PageForm <|-- UserManagementForm
    Panel <|-- CardPanel
    ResultSummaryForm ..> AppServices
    TestInstructionsForm ..> AppServices
    TestTakingForm ..> AppServices
```

The export excludes connection infrastructure and designer files; this diagram does not assert exhaustive private members or database cardinalities. See ERD for relational schema.


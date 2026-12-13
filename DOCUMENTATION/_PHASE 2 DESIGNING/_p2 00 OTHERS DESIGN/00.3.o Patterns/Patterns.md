# Implemented Design Patterns

Baseline: a971b88. This describes actual source, not proposed features.

| Pattern / approach | Implementation | Purpose |
|---|---|---|
| Layered architecture | App.UI, App.BLL, App.DAL, App.Models | Separate presentation, business rules, persistence and shared models. |
| Repository | IUserRepository, IQuestionRepository, ITestRepository, IAttemptRepository and corresponding concrete repositories | Encapsulate data access behind interfaces. |
| Constructor dependency injection | AuthManager, TestManager, ScoringManager, ItemAnalysisManager, ClassPerformanceManager | Receive repository dependencies instead of constructing them inside managers. |
| Composition root / service locator | AppServices | Static initialization creates repositories and managers; forms access exposed services. |
| Singleton | AppSession, FileLogger | Shared session and logging instances via private constructors and static Instance properties. |
| Simple factory | UserFactory.Create(role) | Creates Admin, Teacher or Student according to role. |
| Inheritance and polymorphism | User subclasses; MultipleChoiceQuestion : Question; PageForm : BaseForm | Shared contracts and behavior. |
| Configurable scoring policy | GradeScale, ScoreCalculator, AnalysisSettings | Encapsulate grading and configurable analysis thresholds. Strategy-like separation, not a demonstrated interchangeable strategy interface. |
| UI factory helper | UiFactory | Reuses control creation and presentation conventions. |

## SOLID considerations
Calculators are independent of database and UI code. Repository interfaces support dependency inversion and testing. The current static service locator couples forms to AppServices; not all screens are connected to repositories. No claim is made that every SOLID principle is fully satisfied. Existing sample screens and UI layouts remain unchanged.

using App.BLL.Managers;
using App.DAL.Interfaces;
using App.DAL.Repositories;

namespace App.BLL.Infrastructure
{
    // Define app services.
    public static class AppServices
    {
        // Jedmarr's authentication service
        public static AuthManager Auth { get; private set; }

        // Joenard's services
        public static TestManager Tests { get; private set; }
        public static ScoringManager Scoring { get; private set; }
        public static ItemAnalysisManager ItemAnalysis { get; private set; }
        public static ClassPerformanceManager ClassPerformance { get; private set; }
        public static QuestionManager Questions { get; private set; }
        public static UserManager Users { get; private set; }
        public static AcademicManager Academic { get; private set; }
        public static DatabaseMaintenanceManager DatabaseMaintenance { get; private set; }
        public static AssessmentConfigurationManager Configuration { get; private set; }

        private static int? teacherUserId;

        public static void SetTeacherScope(int? signedInTeacherUserId)
        {
            teacherUserId = signedInTeacherUserId;
        }

        // Set up the app services.
        static AppServices()
        {
            IUserRepository users = new UserRepository();
            IQuestionRepository questions = new QuestionRepository(() => teacherUserId);
            ITestRepository tests = new TestRepository(() => teacherUserId);
            IAttemptRepository attempts = new AttemptRepository(() => teacherUserId);
            IConfigurationRepository configuration = new ConfigurationRepository();

            // Existing authentication
            Auth = new AuthManager(users);

            // Assessment and statistical services
            Tests = new TestManager(tests, questions);
            Configuration = new AssessmentConfigurationManager(configuration);
            Scoring = new ScoringManager(questions, attempts, Configuration);
            ItemAnalysis = new ItemAnalysisManager(attempts, questions, Configuration);
            ClassPerformance = new ClassPerformanceManager(attempts, questions, Configuration);
            Questions = new QuestionManager(questions);
            Users = new UserManager(users);
            Academic = new AcademicManager(new AcademicRepository(() => teacherUserId));
            DatabaseMaintenance = new DatabaseMaintenanceManager();
        }
    }
}

using System;
using System.Collections.Generic;
using App.BLL.Managers;
using App.DAL.Interfaces;
using App.Models.Academic;
using App.Models.Users;
using NUnit.Framework;

namespace App.Tests
{
    [TestFixture]
    // Define maintenance tests.
    public class MaintenanceTests
    {
        [Test]
        // Verify change password with current password updates hash.
        public void ChangePassword_WithCurrentPassword_UpdatesHash()
        {
            var repository = new FakeUserRepository();
            var manager = new UserManager(repository);
            var user = new Admin { Username = "admin", FirstName = "Admin", LastName = "User", IsActive = true };
            manager.Save(user, "Current123");

            manager.ChangePassword(user.UserId, user.Username, "Current123", "Replacement456");

            Assert.That(repository.UpdatedHash, Is.Not.Null.And.Not.Empty);
            repository.User.PasswordHash = repository.UpdatedHash;
            Assert.DoesNotThrow(delegate
            {
                manager.ChangePassword(user.UserId, user.Username, "Replacement456", "Another789");
            });
        }

        [Test]
        // Verify change password with wrong current password does not update hash.
        public void ChangePassword_WithWrongCurrentPassword_DoesNotUpdateHash()
        {
            var repository = new FakeUserRepository();
            var manager = new UserManager(repository);
            var user = new Admin { Username = "admin", FirstName = "Admin", LastName = "User", IsActive = true };
            manager.Save(user, "Current123");

            Assert.Throws<InvalidOperationException>(delegate
            {
                manager.ChangePassword(user.UserId, user.Username, "WrongPassword", "Replacement456");
            });
            Assert.That(repository.UpdatedHash, Is.Null);
        }

        [TestCase("Carlo", "Reyes", "carlo.reyes")]
        [TestCase(" Ana María ", "Dela Cruz", "anamaria.delacruz")]
        [TestCase("Jean-Luc", "O'Brien", "jeanluc.obrien")]
        // Verify staff username normalizes names.
        public void StaffUsername_NormalizesNames(string first, string last, string expected)
        {
            Assert.That(UserManager.StaffUsername(first, last), Is.EqualTo(expected));
        }

        [Test]
        // Verify staff username respects database length.
        public void StaffUsername_RespectsDatabaseLength()
        {
            Assert.That(UserManager.StaffUsername(new string('a', 50), new string('b', 50)).Length,
                Is.LessThanOrEqualTo(50));
            Assert.Throws<InvalidOperationException>(() => UserManager.StaffUsername("", "Reyes"));
        }

        [Test]
        // Verify save new staff account generates username existing account keeps username.
        public void Save_NewStaffAccountGeneratesUsername_ExistingAccountKeepsUsername()
        {
            var repository = new FakeUserRepository();
            var manager = new UserManager(repository);
            var user = new Teacher { FirstName = "Ana", LastName = "Dela Cruz", IsActive = true };
            manager.Save(user, "SamplePassword123");
            Assert.That(user.Username, Is.EqualTo("ana.delacruz"));
            user.FirstName = "Anna";
            manager.Save(user, "");
            Assert.That(user.Username, Is.EqualTo("ana.delacruz"));
        }

        [Test]
        // Verify person name formats and validates middle initial.
        public void PersonName_FormatsAndValidatesMiddleInitial()
        {
            Assert.That(PersonName.Format(" Ana ", "Dela Cruz", "m"), Is.EqualTo("Ana M. Dela Cruz"));
            Assert.That(PersonName.Format("Ana", "Dela Cruz", ""), Is.EqualTo("Ana Dela Cruz"));
            Assert.Throws<InvalidOperationException>(() => PersonName.Format("Ana", "", "M"));
            Assert.Throws<InvalidOperationException>(() => PersonName.NormalizeInitial("AB"));
        }

        [Test]
        // Verify academic year uses august boundary.
        public void AcademicYear_UsesAugustBoundary()
        {
            Assert.That(AcademicTerm.AcademicYearFor(new DateTime(2026, 8, 1)), Is.EqualTo("2026-2027"));
            Assert.That(AcademicTerm.AcademicYearFor(new DateTime(2027, 7, 31)), Is.EqualTo("2026-2027"));
            Assert.That(AcademicTerm.IsValidTermName("Summer"), Is.True);
            Assert.That(AcademicTerm.IsValidTermName("Custom term"), Is.False);
        }

        [TestCase(2026, 8, 1, 2027, 7, 31, "2026-2027")]
        [TestCase(2027, 1, 11, 2027, 5, 22, "2026-2027")]
        [TestCase(2027, 8, 1, 2028, 1, 12, "2027-2028")]
        // Verify academic year calculates from valid date pair.
        public void AcademicYear_CalculatesFromValidDatePair(int sy, int sm, int sd, int ey, int em, int ed, string expected)
        {
            var start = new DateTime(sy, sm, sd);
            var end = new DateTime(ey, em, ed);
            Assert.That(AcademicTerm.AcademicYearFor(start, end), Is.EqualTo(expected));
            Assert.That(end, Is.LessThanOrEqualTo(AcademicTerm.AcademicYearEndFor(start)));
        }

        [TestCase(2026, 8, 1, 2027, 8, 1)]
        [TestCase(2027, 7, 31, 2027, 8, 1)]
        [TestCase(2027, 1, 11, 2027, 1, 11)]
        [TestCase(2027, 1, 11, 2027, 1, 10)]
        // Verify academic year rejects cross year and non positive date ranges.
        public void AcademicYear_RejectsCrossYearAndNonPositiveDateRanges(int sy, int sm, int sd, int ey, int em, int ed)
        {
            var term = new AcademicTerm
            {
                Name = "1st Semester",
                AcademicYear = "2026-2027",
                StartDate = new DateTime(sy, sm, sd),
                EndDate = new DateTime(ey, em, ed)
            };
            Assert.Throws<InvalidOperationException>(() => AcademicTerm.AcademicYearFor(term.StartDate, term.EndDate));
            // Invalid date pairs must fail before the business layer reaches a
            // repository and before the repository attempts a database connection.
            Assert.Throws<InvalidOperationException>(() => new AcademicManager(null).SaveTerm(term));
            Assert.Throws<InvalidOperationException>(() => new App.DAL.Repositories.AcademicRepository().SaveTerm(term));
        }

        [Test]
        // Verify database backup requires folder.
        public void DatabaseBackup_RequiresFolder()
        {
            Assert.Throws<InvalidOperationException>(delegate
            {
                new DatabaseMaintenanceManager().CreateBackup(" ");
            });
        }

        [Test]
        // Verify database restore requires existing file.
        public void DatabaseRestore_RequiresExistingFile()
        {
            Assert.Throws<InvalidOperationException>(delegate
            {
                new DatabaseMaintenanceManager().RestoreBackup("missing-backup-file.bak");
            });
        }

        [Test]
        // Verify grade scale rejects overlapping ranges.
        public void GradeScale_RejectsOverlappingRanges()
        {
            var manager = new AssessmentConfigurationManager(new FakeConfigurationRepository());
            Assert.Throws<InvalidOperationException>(delegate
            {
                manager.SaveGradeScale(new List<GradeScaleRecord>
                {
                    new GradeScaleRecord { Letter = "A", MinPercent = 90, MaxPercent = 100 },
                    new GradeScaleRecord { Letter = "B", MinPercent = 80, MaxPercent = 95 },
                    new GradeScaleRecord { Letter = "F", MinPercent = 0, MaxPercent = 79.99 }
                });
            });
        }

        [Test]
        // Verify analysis settings reject invalid threshold order.
        public void AnalysisSettings_RejectInvalidThresholdOrder()
        {
            var manager = new AssessmentConfigurationManager(new FakeConfigurationRepository());
            Assert.Throws<InvalidOperationException>(delegate
            {
                manager.SaveSettings(new AssessmentRuleSettings
                {
                    PassingScore = 75,
                    GroupFraction = 0.27,
                    MinResponses = 30,
                    DifficultBelow = 0.25,
                    EasyAbove = 0.75,
                    VeryGoodFrom = 0.30,
                    GoodFrom = 0.40,
                    MarginalFrom = 0.20
                });
            });
        }

        [TestCase("Admin", "Admin", true)]
        [TestCase("Teacher", "Teacher", true)]
        [TestCase("Student", "Student", true)]
        [TestCase("Admin", "Teacher", false)]
        [TestCase("Admin", "Student", false)]
        [TestCase("Teacher", "Admin", false)]
        [TestCase("Teacher", "Student", false)]
        [TestCase("Student", "Admin", false)]
        [TestCase("Student", "Teacher", false)]
        // Verify login only matching account type succeeds.
        public void Login_OnlyMatchingAccountTypeSucceeds(string accountRole, string selectedRole, bool expected)
        {
            bool isStudent = accountRole == "Student";
            string identifier = isStudent ? "2026-01401" : "staff.user";
            var repository = CreateLoginRepository(accountRole, identifier, true,
                isStudent ? identifier : null, isStudent ? (int?)43 : null);
            AuthResult result = new AuthManager(repository).Login(identifier, "SamplePassword123", selectedRole);
            Assert.That(result.Success, Is.EqualTo(expected));
            Assert.That(repository.LoginUpdates, Is.EqualTo(expected ? 1 : 0));
            if (expected)
            {
                Assert.That(result.User.RoleName, Is.EqualTo(accountRole));
                Assert.That(result.StudentId, Is.EqualTo(isStudent ? (int?)43 : null));
            }
            else
            {
                Assert.That(result.User, Is.Null);
                Assert.That(result.StudentId, Is.Null);
            }
        }

        [Test]
        // Verify login student number can differ from username.
        public void Login_StudentNumberCanDifferFromUsername()
        {
            var repository = CreateLoginRepository("Student", "student.user", true, "2026-01401", 43);
            var manager = new AuthManager(repository);
            Assert.That(manager.Login("student.user", "SamplePassword123", "Student").Success, Is.False);
            Assert.That(manager.Login("2026-01401", "SamplePassword123", "Student").Success, Is.True);
            Assert.That(repository.LoginUpdates, Is.EqualTo(1));
        }

        [Test]
        // Verify login student without linked record is rejected.
        public void Login_StudentWithoutLinkedRecordIsRejected()
        {
            var repository = CreateLoginRepository("Student", "student.user", true, "2026-01401", null);
            var result = new AuthManager(repository).Login("2026-01401", "SamplePassword123", "Student");
            Assert.That(result.Success, Is.False);
            Assert.That(repository.LoginUpdates, Is.Zero);
        }

        [Test]
        // Verify login student number lookup cannot grant staff access.
        public void Login_StudentNumberLookupCannotGrantStaffAccess()
        {
            // Deliberately simulate an inconsistent repository result. The BLL
            // must reject it even when the credential and lookup both match.
            var repository = CreateLoginRepository("Teacher", "staff.user", true, "2026-01401", 43);
            var result = new AuthManager(repository).Login("2026-01401", "SamplePassword123", "Student");
            Assert.That(result.Success, Is.False);
            Assert.That(repository.LoginUpdates, Is.Zero);
        }

        [TestCase("WrongPassword", "Admin", true)]
        [TestCase("SamplePassword123", "Admin", false)]
        [TestCase("SamplePassword123", "", true)]
        [TestCase("SamplePassword123", "Unknown", true)]
        // Verify login invalid password inactive account or unknown role is rejected.
        public void Login_InvalidPasswordInactiveAccountOrUnknownRoleIsRejected(
            string password, string selectedRole, bool active)
        {
            var repository = CreateLoginRepository("Admin", "staff.user", active, null, null);
            var result = new AuthManager(repository).Login("staff.user", password, selectedRole);
            Assert.That(result.Success, Is.False);
            Assert.That(result.User, Is.Null);
            Assert.That(repository.LoginUpdates, Is.Zero);
        }

        // Create login repository.
        private static FakeUserRepository CreateLoginRepository(
            string role, string username, bool active, string studentNumber, int? studentId)
        {
            var repository = new FakeUserRepository { StudentNumber = studentNumber, LinkedStudentId = studentId };
            User user = UserFactory.Create(role);
            // Simulate an existing account with a stored username.
            user.UserId = 1;
            user.Username = username;
            user.FirstName = "Test";
            user.LastName = "Account";
            user.IsActive = active;
            new UserManager(repository).Save(user, "SamplePassword123");
            return repository;
        }

        // Read and save fake user data.
        private sealed class FakeUserRepository : IUserRepository
        {
            // Keep the required values and services.
            public User User { get; private set; }
            public string UpdatedHash { get; private set; }
            public string StudentNumber { get; set; }
            public int? LinkedStudentId { get; set; }
            public int LoginUpdates { get; private set; }

            // Find a user by username.
            public User GetByUsername(string username)
            {
                return User != null && User.Username == username ? User : null;
            }

            // Find a user by student number.
            public User GetByStudentNumber(string studentNumber)
            {
                return User != null && StudentNumber != null && StudentNumber == studentNumber ? User : null;
            }

            // Get student ID.
            public int? GetStudentId(int userId)
            {
                return User != null && User.UserId == userId ? LinkedStudentId : null;
            }

            // Update last login.
            public void UpdateLastLogin(int userId)
            {
                LoginUpdates++;
            }

            // Load all records.
            public List<User> GetAll()
            {
                return User == null ? new List<User>() : new List<User> { User };
            }

            // Validate and save the record.
            public int Save(User user)
            {
                if (user.UserId == 0)
                    user.UserId = 1;
                User = user;
                return user.UserId;
            }

            // Deactivate the selected record.
            public void Deactivate(int userId)
            {
            }

            // Update password.
            public void UpdatePassword(int userId, string passwordHash)
            {
                if (User == null || User.UserId != userId)
                    throw new InvalidOperationException();
                UpdatedHash = passwordHash;
            }
        }

        // Read and save fake configuration data.
        private sealed class FakeConfigurationRepository : IConfigurationRepository
        {
            // Get grade scale.
            public List<GradeScaleRecord> GetGradeScale()
            {
                return new List<GradeScaleRecord>();
            }

            // Get settings.
            public AssessmentRuleSettings GetSettings()
            {
                return new AssessmentRuleSettings();
            }

            // Save grade scale.
            public void SaveGradeScale(IList<GradeScaleRecord> ranges)
            {
            }

            // Save settings.
            public void SaveSettings(AssessmentRuleSettings settings)
            {
            }
        }
    }
}

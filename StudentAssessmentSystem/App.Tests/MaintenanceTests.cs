using System;
using System.Collections.Generic;
using App.BLL.Managers;
using App.DAL.Interfaces;
using App.Models.Users;
using NUnit.Framework;

namespace App.Tests
{
    [TestFixture]
    public class MaintenanceTests
    {
        [Test]
        public void ChangePassword_WithCurrentPassword_UpdatesHash()
        {
            var repository = new FakeUserRepository();
            var manager = new UserManager(repository);
            var user = new Admin { Username = "admin", FullName = "Admin User", IsActive = true };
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
        public void ChangePassword_WithWrongCurrentPassword_DoesNotUpdateHash()
        {
            var repository = new FakeUserRepository();
            var manager = new UserManager(repository);
            var user = new Admin { Username = "admin", FullName = "Admin User", IsActive = true };
            manager.Save(user, "Current123");

            Assert.Throws<InvalidOperationException>(delegate
            {
                manager.ChangePassword(user.UserId, user.Username, "WrongPassword", "Replacement456");
            });
            Assert.That(repository.UpdatedHash, Is.Null);
        }

        [Test]
        public void DatabaseBackup_RequiresFolder()
        {
            Assert.Throws<InvalidOperationException>(delegate
            {
                new DatabaseMaintenanceManager().CreateBackup(" ");
            });
        }

        [Test]
        public void DatabaseRestore_RequiresExistingFile()
        {
            Assert.Throws<InvalidOperationException>(delegate
            {
                new DatabaseMaintenanceManager().RestoreBackup("missing-backup-file.bak");
            });
        }

        private sealed class FakeUserRepository : IUserRepository
        {
            public User User { get; private set; }
            public string UpdatedHash { get; private set; }

            public User GetByUsername(string username)
            {
                return User != null && User.Username == username ? User : null;
            }

            public int? GetStudentId(int userId) { return null; }
            public void UpdateLastLogin(int userId) { }
            public List<User> GetAll() { return User == null ? new List<User>() : new List<User> { User }; }

            public int Save(User user)
            {
                if (user.UserId == 0) user.UserId = 1;
                User = user;
                return user.UserId;
            }

            public void Deactivate(int userId) { }

            public void UpdatePassword(int userId, string passwordHash)
            {
                if (User == null || User.UserId != userId) throw new InvalidOperationException();
                UpdatedHash = passwordHash;
            }
        }
    }
}

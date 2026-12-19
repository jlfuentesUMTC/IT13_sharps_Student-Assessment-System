using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NUnit.Framework;

namespace App.Tests
{
    [TestFixture]
    // Define hash generator.
    public class HashGenerator
    {
        [Test, Explicit("Run once to print the BCrypt hashes for the seed script")]
        // Print hashes.
        public void PrintHashes()
        {
            TestContext.WriteLine(
                "Admin   : " +
                BCrypt.Net.BCrypt.HashPassword("Admin@123"));

            TestContext.WriteLine(
                "Teacher : " +
                BCrypt.Net.BCrypt.HashPassword("Teacher@123"));

            TestContext.WriteLine(
                "Student : " +
                BCrypt.Net.BCrypt.HashPassword("Student@123"));
        }
    }
}

using System.Collections.Generic;
using App.Models.Academic;
using App.Models.Tests;

namespace App.DAL.Interfaces
{
    public interface ITestRepository
    {
        List<Test> GetAll();

        List<Section> GetSectionsForTest(int testId);

        List<AvailableTest> GetAvailableTests(int studentId);

        List<AvailableTest> GetAvailableForStudent(int studentId);
    }
}

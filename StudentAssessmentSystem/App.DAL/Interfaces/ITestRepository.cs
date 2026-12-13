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
        List<LookupItem> GetSubjects();
        List<Section> GetSectionsBySubject(int subjectId);
        int Save(Test test, IList<int> questionIds, int createdBy);
        void Assign(int testId, IList<TestInstance> instances);
        List<TestScheduleSummary> GetSchedulesForCreator(int userId);
        List<TestSessionStudent> GetSessionStudents(int instanceId);
        void SetInstanceStatus(int instanceId, string status);
    }
}

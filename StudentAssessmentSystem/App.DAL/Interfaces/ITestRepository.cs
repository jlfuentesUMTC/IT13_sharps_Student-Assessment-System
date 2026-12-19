using System.Collections.Generic;
using App.Models.Academic;
using App.Models.Tests;

namespace App.DAL.Interfaces
{
    // Define the test repository operations.
    public interface ITestRepository
    {
        // Load all records.
        List<Test> GetAll();

        // Get sections for test.
        List<Section> GetSectionsForTest(int testId);

        // Get available tests.
        List<AvailableTest> GetAvailableTests(int studentId);

        // Get available for student.
        List<AvailableTest> GetAvailableForStudent(int studentId);
        // Get subjects.
        List<LookupItem> GetSubjects();
        // Get sections by subject.
        List<Section> GetSectionsBySubject(int subjectId);
        // Validate and save the record.
        int Save(Test test, IList<int> questionIds, int createdBy);
        // Assign the data.
        void Assign(int testId, IList<TestInstance> instances);
        // Get schedules for creator.
        List<TestScheduleSummary> GetSchedulesForCreator(int userId);
        // Get session students.
        List<TestSessionStudent> GetSessionStudents(int instanceId);
        // Set instance status.
        void SetInstanceStatus(int instanceId, string status);
    }
}

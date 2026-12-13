using System;
using System.Collections.Generic;
using System.Linq;
using App.DAL.Interfaces;
using App.Models.Academic;
using App.Models.Tests;

namespace App.BLL.Managers
{
    public class TestManager
    {
        private readonly ITestRepository tests;
        private readonly IQuestionRepository questions;

        public TestManager(
            ITestRepository tests,
            IQuestionRepository questions)
        {
            this.tests = tests;
            this.questions = questions;
        }

        public List<Test> GetAll()
        {
            return tests.GetAll();
        }

        public List<Section> GetSections(int testId)
        {
            return tests.GetSectionsForTest(testId);
        }

        public List<MultipleChoiceQuestion> GetQuestions(int testId)
        {
            return questions.GetByTest(testId);
        }

        public List<AvailableTest> GetAvailableForStudent(int studentId)
        {
            if (studentId <= 0)
                return new List<AvailableTest>();

            return tests.GetAvailableForStudent(studentId);
        }

        public List<AvailableTest> GetAvailableTests(int studentId)
        {
            if (studentId <= 0)
                return new List<AvailableTest>();

            return tests.GetAvailableTests(studentId);
        }

        public AvailableTest GetAvailableTest(
            int studentId,
            int instanceId)
        {
            if (studentId <= 0 || instanceId <= 0)
                return null;

            return GetAvailableTests(studentId)
                .FirstOrDefault(t => t.InstanceId == instanceId);
        }

        public string GetAvailabilityStatus(AvailableTest test)
        {
            if (test == null)
                return "Unavailable";

            if (test.IsCompleted)
                return "Completed";

            DateTime now = DateTime.Now;

            if (test.Status == "Closed" || now >= test.EndTime)
                return "Missed";

            if (now < test.StartTime)
                return "Upcoming";

            if (test.ItemCount <= 0 ||
                test.DurationMinutes <= 0 ||
                test.TotalPoints <= 0)
            {
                return "Unavailable";
            }

            if (test.CanStart)
                return "Open";

            return "Unavailable";
        }

        public bool CanStartTest(int studentId, int instanceId)
        {
            AvailableTest test =
                GetAvailableTest(studentId, instanceId);

            return GetAvailabilityStatus(test) == "Open";
        }

        public List<LookupItem> GetSubjects() { return tests.GetSubjects(); }
        public List<Section> GetSectionsBySubject(int subjectId) { return tests.GetSectionsBySubject(subjectId); }

        public int Save(Test test, IList<int> questionIds, int createdBy)
        {
            if (test == null) throw new ArgumentNullException("test");
            if (createdBy <= 0) throw new InvalidOperationException("A valid signed-in user is required.");
            if (test.SubjectId <= 0) throw new InvalidOperationException("Select a subject.");
            if (string.IsNullOrWhiteSpace(test.Title)) throw new InvalidOperationException("Test title is required.");
            if (test.DurationMinutes <= 0) throw new InvalidOperationException("Time limit must be greater than zero.");
            if (test.PassingScore < 0 || test.PassingScore > 100) throw new InvalidOperationException("Passing score must be from 0 to 100.");
            if (questionIds == null || questionIds.Count == 0) throw new InvalidOperationException("Select at least one question.");
            return tests.Save(test, questionIds, createdBy);
        }

        public void Assign(int testId, IList<TestInstance> instances)
        {
            if (testId <= 0) throw new InvalidOperationException("Select a test.");
            if (instances == null || instances.Count == 0) throw new InvalidOperationException("Select at least one section.");
            if (instances.Any(i => i.EndTime <= i.StartTime)) throw new InvalidOperationException("End time must be after start time.");
            tests.Assign(testId, instances);
        }
        public List<TestScheduleSummary> GetSchedulesForCreator(int userId)
        {
            return userId < 0 ? new List<TestScheduleSummary>() : tests.GetSchedulesForCreator(userId);
        }

        public List<TestSessionStudent> GetSessionStudents(int instanceId)
        {
            return instanceId <= 0 ? new List<TestSessionStudent>() : tests.GetSessionStudents(instanceId);
        }

        public void SetInstanceStatus(int instanceId, string status)
        {
            if (instanceId <= 0) throw new InvalidOperationException("Select a scheduled test session.");
            if (status != "Open" && status != "Closed") throw new InvalidOperationException("The session status must be Open or Closed.");
            tests.SetInstanceStatus(instanceId, status);
        }
    }
}
